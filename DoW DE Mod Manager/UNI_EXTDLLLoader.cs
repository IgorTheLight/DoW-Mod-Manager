using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace DoW_DE_Nod_Manager
{
    /// <summary>
    /// Loads UNI_EXT.DLL into the already running 64-bit game process.
    ///
    /// This is the same technique the "DoW DE Mod Manager with DLL injector"
    /// build uses: create a remote thread in W40k.exe and let that thread call
    /// LoadLibraryW with the full path to UNI_EXT.DLL.
    /// </summary>
    public static class UNI_EXTDLLLoader
    {
        public const string DLL_FILE_NAME = "UNI_EXT.DLL";
        public const string LOG_FILE_NAME = "UNI_EXT_inject.log";

        const uint WAIT_OBJECT_0 = 0x00000000;
        const uint WAIT_TIMEOUT = 0x00000102;
        const uint WAIT_FAILED = 0xFFFFFFFF;

        const int INJECTION_TIMEOUT_MS = 5000;

        [Flags]
        enum ProcessAccessFlags : uint
        {
            Terminate = 0x00000001,
            CreateThread = 0x00000002,
            VirtualMemoryOperation = 0x00000008,
            VirtualMemoryRead = 0x00000010,
            VirtualMemoryWrite = 0x00000020,
            QueryInformation = 0x00000400,
            Synchronize = 0x00100000,
            All = 0x001F0FFF
        }

        [Flags]
        enum AllocationType : uint
        {
            Commit = 0x00001000,
            Reserve = 0x00002000,
            Release = 0x00008000
        }

        [Flags]
        enum MemoryProtection : uint
        {
            ExecuteReadWrite = 0x00000040
        }

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern IntPtr OpenProcess(ProcessAccessFlags dwDesiredAccess,
            [MarshalAs(UnmanagedType.Bool)] bool bInheritHandle, int dwProcessId);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern IntPtr VirtualAllocEx(IntPtr hProcess, IntPtr lpAddress,
            IntPtr dwSize, AllocationType flAllocationType, MemoryProtection flProtect);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool VirtualFreeEx(IntPtr hProcess, IntPtr lpAddress,
            IntPtr dwSize, AllocationType dwFreeType);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool WriteProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress,
            byte[] lpBuffer, IntPtr nSize, out IntPtr lpNumberOfBytesWritten);

        [DllImport("kernel32.dll", CharSet = CharSet.Ansi, SetLastError = true, ExactSpelling = true)]
        static extern IntPtr GetProcAddress(IntPtr hModule, string lpProcName);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        static extern IntPtr GetModuleHandle(string lpModuleName);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern IntPtr CreateRemoteThread(IntPtr hProcess, IntPtr lpThreadAttributes,
            uint dwStackSize, IntPtr lpStartAddress, IntPtr lpParameter,
            uint dwCreationFlags, out uint lpThreadId);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern uint WaitForSingleObject(IntPtr hHandle, uint dwMilliseconds);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool GetExitCodeThread(IntPtr hThread, out uint lpExitCode);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool CloseHandle(IntPtr hObject);

        /// <summary>
        /// Checks whether UNI_EXT.DLL can be injected by this build of the Mod Manager.
        /// </summary>
        /// <param name="dllPath">Full path to UNI_EXT.DLL.</param>
        /// <param name="reason">Human-readable reason when the DLL cannot be used.</param>
        public static bool IsAvailable(string dllPath, out string reason)
        {
            if (!File.Exists(dllPath))
            {
                reason = "File UNI_EXT.DLL is missing. Place UNI_EXT.dll in the game folder (next to W40k.exe).";
                return false;
            }

            if (IntPtr.Size != 8)
            {
                reason = "UNI_EXT.DLL is a 64-bit DLL. This Mod Manager is running as a 32-bit process, so it cannot load it into the 64-bit game.";
                return false;
            }

            if (!Is64BitPeImage(dllPath))
            {
                reason = "UNI_EXT.DLL is not a 64-bit DLL. Use the Definitive Edition version of UNI_EXT.";
                return false;
            }

            reason = null;
            return true;
        }

        /// <summary>
        /// Injects <paramref name="dllPath"/> into an already running process.
        /// Returns false and sets <paramref name="error"/> when injection fails.
        /// </summary>
        public static bool TryInject(Process process, string dllPath, out string error)
        {
            error = null;

            if (process == null)
            {
                error = "The game process is not available.";
                return false;
            }

            if (IntPtr.Size != 8)
            {
                error = "The Mod Manager is running as a 32-bit process and cannot inject a 64-bit DLL into the 64-bit game.";
                return false;
            }

            string fullDllPath;
            try
            {
                fullDllPath = Path.GetFullPath(dllPath);
            }
            catch (Exception ex)
            {
                error = "Invalid UNI_EXT.DLL path: " + ex.Message;
                return false;
            }

            if (!File.Exists(fullDllPath))
            {
                error = "File not found: " + fullDllPath;
                return false;
            }

            if (!Is64BitPeImage(fullDllPath))
            {
                error = "UNI_EXT.DLL is not a 64-bit DLL: " + fullDllPath;
                return false;
            }

            IntPtr hProcess = IntPtr.Zero;
            IntPtr remoteMemory = IntPtr.Zero;
            IntPtr hThread = IntPtr.Zero;
            bool remoteThreadCreated = false;
            bool remoteThreadFinished = false;

            try
            {
                int processId = process.Id;

                hProcess = OpenProcess(ProcessAccessFlags.All, false, processId);
                if (hProcess == IntPtr.Zero)
                {
                    error = LastError("OpenProcess") +
                            " Try running the Mod Manager as administrator if the game was started elevated.";
                    return false;
                }

                // LoadLibraryW expects a null-terminated UTF-16 string. Allocating
                // one extra character also keeps the string valid if the remote
                // allocation is zero-filled only up to the next page boundary.
                byte[] pathBytes = Encoding.Unicode.GetBytes(fullDllPath + "\0");

                remoteMemory = VirtualAllocEx(hProcess, IntPtr.Zero, (IntPtr)pathBytes.Length,
                    AllocationType.Commit | AllocationType.Reserve, MemoryProtection.ExecuteReadWrite);
                if (remoteMemory == IntPtr.Zero)
                {
                    error = LastError("VirtualAllocEx");
                    return false;
                }

                if (!WriteProcessMemory(hProcess, remoteMemory, pathBytes, (IntPtr)pathBytes.Length,
                        out IntPtr bytesWritten))
                {
                    error = LastError("WriteProcessMemory");
                    return false;
                }

                if (bytesWritten.ToInt64() != pathBytes.Length)
                {
                    error = $"WriteProcessMemory wrote {bytesWritten.ToInt64()} of {pathBytes.Length} bytes.";
                    return false;
                }

                IntPtr kernel32 = GetModuleHandle("kernel32.dll");
                if (kernel32 == IntPtr.Zero)
                {
                    error = LastError("GetModuleHandle(kernel32.dll)");
                    return false;
                }

                IntPtr loadLibraryW = GetProcAddress(kernel32, "LoadLibraryW");
                if (loadLibraryW == IntPtr.Zero)
                {
                    error = LastError("GetProcAddress(LoadLibraryW)");
                    return false;
                }

                hThread = CreateRemoteThread(hProcess, IntPtr.Zero, 0, loadLibraryW,
                    remoteMemory, 0, out _);
                if (hThread == IntPtr.Zero)
                {
                    error = LastError("CreateRemoteThread");
                    return false;
                }

                remoteThreadCreated = true;

                uint waitResult = WaitForSingleObject(hThread, INJECTION_TIMEOUT_MS);
                if (waitResult == WAIT_FAILED)
                {
                    error = LastError("WaitForSingleObject");
                    return false;
                }

                if (waitResult == WAIT_TIMEOUT)
                {
                    error = "Timed out waiting for LoadLibraryW to finish in the game process.";
                    return false;
                }

                if (waitResult != WAIT_OBJECT_0)
                {
                    error = $"Unexpected wait result 0x{waitResult:X8}.";
                    return false;
                }

                remoteThreadFinished = true;

                if (!GetExitCodeThread(hThread, out uint exitCode))
                {
                    error = LastError("GetExitCodeThread");
                    return false;
                }

                // LoadLibraryW returns the module handle as the thread exit code.
                // Zero means that Windows could not load the DLL.
                if (exitCode == 0)
                {
                    error = "LoadLibraryW returned NULL. The DLL could not be loaded " +
                            "into the game (wrong architecture, missing dependency or blocked file).";
                    return false;
                }

                AppendLog($"Injected \"{fullDllPath}\" into process {processId} (PID {processId}).");
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
            finally
            {
                // Only release the remote string after the remote thread has
                // finished. Releasing it while LoadLibraryW is still running
                // could crash the game.
                if (remoteMemory != IntPtr.Zero && (!remoteThreadCreated || remoteThreadFinished))
                    VirtualFreeEx(hProcess, remoteMemory, IntPtr.Zero, AllocationType.Release);

                if (hThread != IntPtr.Zero)
                    CloseHandle(hThread);

                if (hProcess != IntPtr.Zero)
                    CloseHandle(hProcess);
            }
        }

        /// <summary>
        /// Writes a line to UNI_EXT_inject.log next to the Mod Manager.
        /// Logging must never make the injection itself fail.
        /// </summary>
        public static void AppendLog(string message)
        {
            try
            {
                string logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, LOG_FILE_NAME);
                File.AppendAllText(logPath,
                    $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}{Environment.NewLine}");
            }
            catch
            {
                // Ignore logging errors.
            }
        }

        /// <summary>
        /// Validates that a PE file is an AMD64 image. This catches the common
        /// mistake of putting the 32-bit Soulstorm UNI_EXT.DLL next to W40k.exe.
        /// </summary>
        static bool Is64BitPeImage(string path)
        {
            try
            {
                using (FileStream stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                using (BinaryReader reader = new BinaryReader(stream))
                {
                    if (stream.Length < 0x40)
                        return false;

                    if (reader.ReadUInt16() != 0x5A4D)          // "MZ"
                        return false;

                    stream.Position = 0x3C;
                    int peOffset = reader.ReadInt32();
                    if (peOffset <= 0 || peOffset + 6 > stream.Length)
                        return false;

                    stream.Position = peOffset;
                    if (reader.ReadUInt32() != 0x00004550)      // "PE\0\0"
                        return false;

                    ushort machine = reader.ReadUInt16();
                    return machine == 0x8664;                   // IMAGE_FILE_MACHINE_AMD64
                }
            }
            catch
            {
                return false;
            }
        }

        static string LastError(string operation)
        {
            int code = Marshal.GetLastWin32Error();
            string message;

            try
            {
                message = new Win32Exception(code).Message;
            }
            catch
            {
                message = "Unknown error";
            }

            return $"{operation} failed (Win32 error {code}: {message}).";
        }
    }
}

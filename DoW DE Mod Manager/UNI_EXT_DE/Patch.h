// Patch.h - signature-based memory patches for Dawn of War: Definitive Edition (x64).
// Originally based on the slashdiablo-maphack patch class; rewritten for x64,
// signature scanning and verify-before-write.
#pragma once

#include <cstdint>
#include <string>
#include <vector>

// How the patch address is derived from the signature match.
enum class Target {
	// Patch the bytes at match + offset (e.g. an immediate inside an instruction).
	Code,
	// The instruction at match + offset references a global through a RIP-relative
	// displacement; patch the global it points to (e.g. a value in .data).
	RipRelativeData,
};

struct PatchDef {
	const char* name;                  // Shown in the log.
	const wchar_t* module;             // Module that contains the code, e.g. L"W40k.exe".
	const char* signature;             // IDA-style pattern; must match exactly once in .text.
	int offset;                        // Offset from the match start (see Target).
	Target target;
	int ripDispOffset;                 // RipRelativeData only: displacement offset within the instruction.
	int ripInsnLength;                 // RipRelativeData only: instruction length.
	std::vector<uint8_t> expected;     // Original bytes; the patch is skipped if they differ.
	std::vector<uint8_t> replacement;  // Bytes to write (same length as 'expected').
};

namespace Patcher {
	// Applies one patch. Returns true if it was written (or was already applied).
	bool Apply(const PatchDef& patch);

	// Waits until the module is loaded (or the timeout expires). Returns its base address or 0.
	uintptr_t WaitForModule(const wchar_t* module, unsigned timeoutMs);

	// Log helpers: written to UNI_EXT.log next to the DLL and to the debugger output.
	void LogInit(void* dllModule);
	void Log(const char* format, ...);

	// Folder containing UNI_EXT.dll, with a trailing backslash (set by LogInit).
	const wchar_t* DllDirectory();

	// Finds a signature that must match exactly once in the module's .text section.
	// Returns the address of the match, or 0 (and logs why) on zero or multiple matches.
	uintptr_t FindSignature(const wchar_t* module, const char* signature, const char* name);

	// Writes bytes to code or data, temporarily changing the page protection.
	bool WriteBytes(void* address, const void* bytes, size_t size);
}

// Little-endian bytes of a 32-bit value, for building patch data.
inline std::vector<uint8_t> U32(uint32_t v) {
	return { uint8_t(v), uint8_t(v >> 8), uint8_t(v >> 16), uint8_t(v >> 24) };
}

// Patch.cpp - applies signature-based patches inside the game process.
#include "Patch.h"
#include "SigScan.h"

#include <windows.h>
#include <cstdarg>
#include <cstdio>
#include <cstring>
#include <mutex>

namespace {
	std::mutex g_logMutex;
	wchar_t g_logPath[MAX_PATH] = {};
	wchar_t g_dllDir[MAX_PATH] = {};

	// Finds the .text section of a loaded module.
	bool GetTextSection(uintptr_t base, const uint8_t*& start, size_t& size) {
		auto dos = reinterpret_cast<const IMAGE_DOS_HEADER*>(base);
		if (dos->e_magic != IMAGE_DOS_SIGNATURE) return false;
		auto nt = reinterpret_cast<const IMAGE_NT_HEADERS*>(base + dos->e_lfanew);
		if (nt->Signature != IMAGE_NT_SIGNATURE) return false;

		auto section = IMAGE_FIRST_SECTION(nt);
		for (WORD i = 0; i < nt->FileHeader.NumberOfSections; ++i, ++section) {
			if (std::memcmp(section->Name, ".text", 5) == 0) {
				start = reinterpret_cast<const uint8_t*>(base + section->VirtualAddress);
				size = section->Misc.VirtualSize;
				return true;
			}
		}
		return false;
	}

	// Writes bytes regardless of the page protection, then restores it.
	bool WriteMemory(void* address, const std::vector<uint8_t>& bytes) {
		MEMORY_BASIC_INFORMATION mbi{};
		if (!VirtualQuery(address, &mbi, sizeof(mbi))) return false;

		const DWORD executable = PAGE_EXECUTE | PAGE_EXECUTE_READ | PAGE_EXECUTE_READWRITE | PAGE_EXECUTE_WRITECOPY;
		const DWORD writable = (mbi.Protect & executable) ? PAGE_EXECUTE_READWRITE : PAGE_READWRITE;

		DWORD oldProtect = 0;
		if (!VirtualProtect(address, bytes.size(), writable, &oldProtect)) return false;
		std::memcpy(address, bytes.data(), bytes.size());
		VirtualProtect(address, bytes.size(), oldProtect, &oldProtect);
		FlushInstructionCache(GetCurrentProcess(), address, bytes.size());
		return true;
	}

	std::string HexBytes(const uint8_t* p, size_t n) {
		std::string s;
		char buf[4];
		for (size_t i = 0; i < n; ++i) {
			std::snprintf(buf, sizeof(buf), i ? " %02X" : "%02X", p[i]);
			s += buf;
		}
		return s;
	}
}

void Patcher::LogInit(void* dllModule) {
	// UNI_EXT.log goes next to the DLL; the file is recreated on every injection.
	// If that folder isn't writable (e.g. a game folder under Program Files),
	// it falls back to %TEMP%\UNI_EXT.log.
	auto tryCreate = [](const wchar_t* path) {
		FILE* f = nullptr;
		if (_wfopen_s(&f, path, L"w") != 0 || !f) return false;
		fclose(f);
		wcscpy_s(g_logPath, path);
		return true;
	};

	wchar_t path[MAX_PATH];
	DWORD len = GetModuleFileNameW(static_cast<HMODULE>(dllModule), path, MAX_PATH);
	if (len > 0 && len < MAX_PATH) {
		if (wchar_t* slash = wcsrchr(path, L'\\')) {
			*(slash + 1) = L'\0';
			wcscpy_s(g_dllDir, path);
			if (wcslen(path) + wcslen(L"UNI_EXT.log") < MAX_PATH) {
				wcscat_s(path, L"UNI_EXT.log");
				if (tryCreate(path)) return;
			}
		}
	}

	len = GetTempPathW(MAX_PATH, path);
	if (len > 0 && len + wcslen(L"UNI_EXT.log") < MAX_PATH) {
		wcscat_s(path, L"UNI_EXT.log");
		tryCreate(path);
	}
}

void Patcher::Log(const char* format, ...) {
	char line[1024];
	va_list args;
	va_start(args, format);
	std::vsnprintf(line, sizeof(line), format, args);
	va_end(args);

	std::lock_guard<std::mutex> lock(g_logMutex);
	OutputDebugStringA("[UNI_EXT] ");
	OutputDebugStringA(line);
	OutputDebugStringA("\n");

	if (g_logPath[0]) {
		FILE* f = nullptr;
		if (_wfopen_s(&f, g_logPath, L"a") == 0 && f) {
			std::fprintf(f, "%s\n", line);
			fclose(f);
		}
	}
}

const wchar_t* Patcher::DllDirectory() {
	return g_dllDir;
}

uintptr_t Patcher::FindSignature(const wchar_t* module, const char* signature, const char* name) {
	uintptr_t base = reinterpret_cast<uintptr_t>(GetModuleHandleW(module));
	const uint8_t* text = nullptr;
	size_t textSize = 0;
	if (!base || !GetTextSection(base, text, textSize)) {
		Log("[%s] not found: module %ls is not loaded.", name, module);
		return 0;
	}
	auto hits = SigScan::FindAll(text, textSize, SigScan::Parse(signature));
	if (hits.size() != 1) {
		Log("[%s] not found: signature matched %zu times (expected exactly 1).", name, hits.size());
		return 0;
	}
	return reinterpret_cast<uintptr_t>(text + hits[0]);
}

bool Patcher::WriteBytes(void* address, const void* bytes, size_t size) {
	const uint8_t* p = static_cast<const uint8_t*>(bytes);
	return WriteMemory(address, std::vector<uint8_t>(p, p + size));
}

uintptr_t Patcher::WaitForModule(const wchar_t* module, unsigned timeoutMs) {
	// Never LoadLibrary the module ourselves: the game decides when its modules load.
	const unsigned step = 100;
	for (unsigned waited = 0;; waited += step) {
		if (HMODULE h = GetModuleHandleW(module)) return reinterpret_cast<uintptr_t>(h);
		if (waited >= timeoutMs) return 0;
		Sleep(step);
	}
}

bool Patcher::Apply(const PatchDef& patch) {
	if (patch.expected.size() != patch.replacement.size() || patch.expected.empty()) {
		Log("[%s] SKIPPED: patch definition is invalid (byte counts differ).", patch.name);
		return false;
	}

	uintptr_t base = reinterpret_cast<uintptr_t>(GetModuleHandleW(patch.module));
	if (!base) {
		Log("[%s] SKIPPED: module %ls is not loaded.", patch.name, patch.module);
		return false;
	}

	const uint8_t* text = nullptr;
	size_t textSize = 0;
	if (!GetTextSection(base, text, textSize)) {
		Log("[%s] SKIPPED: could not find the .text section of %ls.", patch.name, patch.module);
		return false;
	}

	auto sig = SigScan::Parse(patch.signature);
	if (sig.empty()) {
		Log("[%s] SKIPPED: signature is malformed.", patch.name);
		return false;
	}

	auto hits = SigScan::FindAll(text, textSize, sig);
	if (hits.size() != 1) {
		Log("[%s] SKIPPED: signature matched %zu times (expected exactly 1). "
			"Unsupported game version?", patch.name, hits.size());
		return false;
	}

	const uint8_t* match = text + hits[0];
	uint8_t* address = nullptr;
	if (patch.target == Target::Code) {
		address = const_cast<uint8_t*>(match + patch.offset);
	}
	else {
		const uint8_t* insn = match + patch.offset;
		address = const_cast<uint8_t*>(SigScan::ResolveRipRelative(insn, patch.ripDispOffset, patch.ripInsnLength));
	}

	const size_t n = patch.expected.size();
	const uintptr_t rva = reinterpret_cast<uintptr_t>(address) - base;

	if (std::memcmp(address, patch.replacement.data(), n) == 0) {
		Log("[%s] already applied at %ls+0x%llX.", patch.name, patch.module, (unsigned long long)rva);
		return true;
	}
	if (std::memcmp(address, patch.expected.data(), n) != 0) {
		Log("[%s] SKIPPED: unexpected bytes at %ls+0x%llX (found %s, expected %s).",
			patch.name, patch.module, (unsigned long long)rva,
			HexBytes(address, n).c_str(), HexBytes(patch.expected.data(), n).c_str());
		return false;
	}
	if (!WriteMemory(address, patch.replacement)) {
		Log("[%s] FAILED: could not write to %ls+0x%llX (error %lu).",
			patch.name, patch.module, (unsigned long long)rva, GetLastError());
		return false;
	}

	Log("[%s] applied at %ls+0x%llX: %s -> %s.", patch.name, patch.module, (unsigned long long)rva,
		HexBytes(patch.expected.data(), n).c_str(), HexBytes(patch.replacement.data(), n).c_str());
	return true;
}

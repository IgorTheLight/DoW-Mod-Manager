// UNI_EXT.cpp - campaign limit patches for Dawn of War: Definitive Edition (x64).
//
// Port of the original Soulstorm UNI_EXT.dll. The original patched three globals in
// Soulstorm.exe; in the Definitive Edition one of them is still a global and the
// honor guard limit became per-campaign immediates in three functions.
//
// The patch table (settings, signatures, expected bytes) lives in Patches.cpp.
#include "UNI_EXT.h"
#include "Patch.h"
#include "Patches.h"
#include "MetamapModels.h"

#include <windows.h>
#include <vector>

namespace {
	DWORD WINAPI PatchThread(LPVOID) {
		// All current patches are in W40k.exe, which is always loaded; the wait matters
		// once patches for game DLLs (e.g. DXP3Mod.dll) are added.
		if (!Patcher::WaitForModule(L"W40k.exe", 10000)) {
			Patcher::Log("W40k.exe not found in this process - is this the Definitive Edition?");
			return 0;
		}

		auto patches = BuildPatches();
		int applied = 0;
		for (const auto& patch : patches) {
			if (Patcher::Apply(patch)) ++applied;
		}
		Patcher::Log("Done: %d of %zu patches applied.", applied, patches.size());

		MetamapModels::Install();
		return 0;
	}
}

void UNI_EXT::Startup(HMODULE dllModule) {
	Patcher::LogInit(dllModule);
	Patcher::Log("UNI_EXT for Dawn of War: Definitive Edition loaded.");

	// Patching happens on a separate thread: DllMain runs under the loader lock,
	// where doing real work risks deadlocks.
	if (HANDLE thread = CreateThread(nullptr, 0, PatchThread, nullptr, 0, nullptr)) {
		CloseHandle(thread);
	}
	else {
		Patcher::Log("FAILED to start the patch thread (error %lu).", GetLastError());
	}
}

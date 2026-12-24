// dllmain.cpp - entry point of UNI_EXT.dll (Definitive Edition, x64).
#include <windows.h>
#include "UNI_EXT.h"

BOOL APIENTRY DllMain(HMODULE hModule, DWORD reason, LPVOID /*reserved*/)
{
	if (reason == DLL_PROCESS_ATTACH) {
		// We don't need per-thread notifications; the old DLL re-ran its startup
		// on every new game thread because it handled DLL_THREAD_ATTACH too.
		DisableThreadLibraryCalls(hModule);
		UNI_EXT::Startup(hModule);
	}
	// Patches are intentionally left in place on unload: the game may still be
	// running code that depends on the raised limits.
	return TRUE;
}

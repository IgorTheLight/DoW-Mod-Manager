// UNI_EXT.h
#pragma once

#include <windows.h>

namespace UNI_EXT {
	// Called once from DllMain on DLL_PROCESS_ATTACH.
	void Startup(HMODULE dllModule);
}

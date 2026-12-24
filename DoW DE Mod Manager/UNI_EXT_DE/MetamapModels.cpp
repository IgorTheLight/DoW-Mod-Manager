// MetamapModels.cpp - commander models on the Soulstorm campaign metamap (Dark Crusade style).
//
// x64 port of the metamap_model_experimental code (placeCommanderModelOnMarker).
// The Soulstorm metamap shows commanders as Flash icons. Dark Crusade instead moves a 3D
// army model onto the marker "mrkr_<territory>_cmd" in the metamap model. This feature does
// the same for Soulstorm: the models themselves are extra objects added to the campaign's
// map file (as in the old version); this code positions them whenever the game places a
// commander icon.
//
// Addresses below are W40k.exe 2.10.3.1 / DXP3Mod.dll; everything in W40k.exe is located by
// signature. Each piece is mapped from the old Soulstorm.exe code:
//
//   old Soulstorm.exe                          Definitive Edition
//   sub_96EAA0 / sub_96F440 (campaign)        GetApp 0x11C39A0 / GetCampaign 0x11C2410
//   placeCommanderIconOnMetamap  0x3773A0      PlaceCommanderIcon(widget, race) 0xC3A7A0  <- hooked
//   placeCommanderModelOnMarkerFunction_2      PositionSceneObject 0xC3D920
//   checkKeyNameInDictionaryFunction           MakeMarkerKey 0xDE17D0
//   findMarkerIDInDatamarkFunction             FindMarker 0xDE0660
//   readMarkerDataFunction                     ReadMarkerTransform 0xDECEB0
//   widget +0x138 / +0xEC / +0x160 / +0x164    +0x4B0 / +0x440 / +0x500 / +0x508
//   campaign vtable +0x288 / +0x114 / +0x118   +0x528 / +0x238 / +0x240
#include "MetamapModels.h"
#include "Patch.h"

#include <windows.h>
#include <cstdarg>
#include <cstdint>
#include <cstdio>
#include <cstring>
#include <string>
#include <unordered_map>
#include <unordered_set>

namespace {
	// ---------------------------------------------------------------------------------
	// Game functions (W40k.exe)
	// ---------------------------------------------------------------------------------
	using GetAppFn = void* (*)();
	using GetCampaignFn = void* (*)(void* app);
	using PlaceCommanderIconFn = uint64_t(*)(void* widget, uint64_t race);
	using PositionSceneObjectFn = void (*)(void* widget, uint64_t sceneIndex, const char* bone,
	                                       void* markerTransform, float scale);
	using MakeMarkerKeyFn = void* (*)(void* outKey, const char* name);
	using FindMarkerFn = int (*)(void* markerTable, void* key);
	using ReadMarkerTransformFn = void (*)(void* sceneEntry, int markerIndex, void* outTransform);

	constexpr const char* SIG_GET_APP =
		"48 8B 05 ?? ?? ?? ?? C3 CC CC CC CC CC CC CC CC 48 89 5C 24 18 55 56 57 41 54 41 55";
	constexpr const char* SIG_GET_CAMPAIGN =
		"48 8B 01 48 8B 48 38 48 8B 01 48 FF 60 38";
	constexpr const char* SIG_PLACE_COMMANDER_ICON =
		"48 89 5C 24 20 48 89 4C 24 08 56 57 41 54 41 55 41 57 48 83 EC 30";
	constexpr const char* SIG_POSITION_SCENE_OBJECT =
		"48 89 5C 24 18 55 56 57 41 56 41 57 48 81 EC F0 00 00 00";
	constexpr const char* SIG_MAKE_MARKER_KEY =
		"48 89 5C 24 08 57 48 83 EC 20 48 8B FA 48 8B D9 48 85 D2 74 ?? E8 ?? ?? ?? ??";
	constexpr const char* SIG_FIND_MARKER =
		"48 89 5C 24 08 48 89 74 24 10 48 89 7C 24 20 41 56 48 83 EC 20 4C 8B F2";
	constexpr const char* SIG_READ_MARKER_TRANSFORM =
		"48 8B C4 55 57 48 81 EC E8 00 00 00";

	// The hook replaces the first 14 bytes of PlaceCommanderIcon. They are five complete,
	// position-independent instructions, so they can run from the trampoline unchanged:
	// mov [rsp+20],rbx / mov [rsp+8],rcx / push rsi / push rdi / push r12
	constexpr size_t HOOK_SIZE = 14;
	const uint8_t EXPECTED_PROLOGUE[HOOK_SIZE] = {
		0x48, 0x89, 0x5C, 0x24, 0x20, 0x48, 0x89, 0x4C, 0x24, 0x08, 0x56, 0x57, 0x41, 0x54 };

	// ---------------------------------------------------------------------------------
	// Object layout (Soulstorm metamap widget) and campaign vtable slots (DXP3Mod.dll)
	// ---------------------------------------------------------------------------------
	constexpr size_t W_RACE_TERRITORY = 0x4B0;   // uint64[race] current territory
	constexpr size_t W_SCENE_BEGIN = 0x440;      // void*[] scene objects (begin)
	constexpr size_t W_SCENE_END = 0x448;        //                      (end)
	constexpr size_t W_METAMAP_MODEL = 0x500;    // scene index of the main metamap model
	constexpr size_t W_MAP_OBJECTS = 0x508;      // scene index where the map file's objects start
	constexpr size_t SCENE_MARKER_TABLE = 0x18;  // marker table inside a scene object

	constexpr size_t VT_RACE_COUNT = 0x160;        // uint64 ()
	constexpr size_t VT_RACE_NAME = 0x180;         // const char* (race)
	constexpr size_t VT_ARMY_MODEL_BONE = 0x238;   // const char* (race)
	constexpr size_t VT_ARMY_MODEL_SCALE = 0x240;  // float (race)
	constexpr size_t VT_TERRITORY_NAME = 0x528;    // const char* (territory)
	constexpr size_t VT_NO_TERRITORY = 0x4F8;      // uint64 () -> "no territory" value

	// ---------------------------------------------------------------------------------
	// State
	// ---------------------------------------------------------------------------------
	GetAppFn g_getApp = nullptr;
	GetCampaignFn g_getCampaign = nullptr;
	PlaceCommanderIconFn g_originalPlaceIcon = nullptr;  // trampoline
	PositionSceneObjectFn g_positionSceneObject = nullptr;
	MakeMarkerKeyFn g_makeMarkerKey = nullptr;
	FindMarkerFn g_findMarker = nullptr;
	ReadMarkerTransformFn g_readMarkerTransform = nullptr;

	volatile bool g_enabled = false;
	int g_objectOffset = 9;        // objects in the map file before the first commander model
	int g_markerScene = -1;        // -1 = main metamap model ([widget+0x500])
	int g_logLimit = 100;          // placement log lines before going quiet
	bool g_hideIcons = true;       // don't draw the Flash commander icons while models are active
	std::unordered_map<std::string, int> g_modelIndex;  // race name -> commander model number
	std::unordered_set<std::string> g_reportedRaces;

	template <typename T> T Member(void* object, size_t offset) {
		return *reinterpret_cast<T*>(static_cast<uint8_t*>(object) + offset);
	}

	template <typename Fn> Fn VirtualFn(void* object, size_t slotOffset) {
		void** vtable = *reinterpret_cast<void***>(object);
		return reinterpret_cast<Fn>(vtable[slotOffset / sizeof(void*)]);
	}

	void LogPlacement(const char* format, ...) {
		if (g_logLimit <= 0) return;
		if (--g_logLimit == 0) {
			Patcher::Log("[Metamap models] placement log limit reached; further placements are not logged.");
			return;
		}
		char line[768];
		va_list args;
		va_start(args, format);
		vsnprintf(line, sizeof(line), format, args);
		va_end(args);
		Patcher::Log("[Metamap models] %s", line);
	}

	// Moves the commander model of 'race' onto its territory's marker. A port of the old
	// placeCommanderModelOnMarker; Dark Crusade does the same in W40k.exe 0xC35620.
	void PlaceCommanderModel(void* widget, uint64_t race) {
		void* app = g_getApp();
		void* campaign = app ? g_getCampaign(app) : nullptr;
		if (!campaign) return;

		const uint64_t raceCount = VirtualFn<uint64_t(*)(void*)>(campaign, VT_RACE_COUNT)(campaign);
		auto* raceTerritory = Member<uint64_t*>(widget, W_RACE_TERRITORY);
		if (race >= raceCount || !raceTerritory) return;

		const uint64_t territory = raceTerritory[race];
		const uint64_t noTerritory = VirtualFn<uint64_t(*)(void*)>(campaign, VT_NO_TERRITORY)(campaign);
		if (territory == noTerritory || territory == 0xFFFFFFFFull) return;

		const char* raceName = VirtualFn<const char* (*)(void*, uint64_t)>(campaign, VT_RACE_NAME)(campaign, race);
		if (!raceName) return;
		auto model = g_modelIndex.find(raceName);
		if (model == g_modelIndex.end()) {
			if (g_reportedRaces.insert(raceName).second) {
				Patcher::Log("[Metamap models] no model number for race '%s' in UNI_EXT.ini; skipped.", raceName);
			}
			return;
		}

		void** scene = Member<void**>(widget, W_SCENE_BEGIN);
		void** sceneEnd = Member<void**>(widget, W_SCENE_END);
		if (!scene || sceneEnd <= scene) return;
		const uint64_t sceneSize = static_cast<uint64_t>(sceneEnd - scene);

		const uint64_t markerScene = g_markerScene >= 0 ? static_cast<uint64_t>(g_markerScene)
		                                                : Member<uint64_t>(widget, W_METAMAP_MODEL);
		const uint64_t objectsStart = Member<uint64_t>(widget, W_MAP_OBJECTS);
		const uint64_t sceneIndex = objectsStart + g_objectOffset + model->second;
		if (markerScene >= sceneSize || sceneIndex >= sceneSize) {
			LogPlacement("race '%s': scene index out of range (model %llu, marker model %llu, "
				"scene has %llu objects, map objects start at %llu). Check ObjectOffset / MarkerScene.",
				raceName, (unsigned long long)sceneIndex, (unsigned long long)markerScene,
				(unsigned long long)sceneSize, (unsigned long long)objectsStart);
			return;
		}

		const char* territoryName =
			VirtualFn<const char* (*)(void*, uint64_t)>(campaign, VT_TERRITORY_NAME)(campaign, territory);
		if (!territoryName) return;
		char markerName[256];
		snprintf(markerName, sizeof(markerName), "mrkr_%s_cmd", territoryName);

		void* markerEntry = scene[markerScene];
		void* markerModel = markerEntry ? *static_cast<void**>(markerEntry) : nullptr;
		void* markerTable = markerModel ? Member<void*>(markerModel, SCENE_MARKER_TABLE) : nullptr;
		if (!markerTable) return;

		alignas(16) uint8_t key[64] = {};
		void* keyPtr = g_makeMarkerKey(key, markerName);
		const int markerIndex = g_findMarker(markerTable, keyPtr);
		if (markerIndex == -1) {
			LogPlacement("race '%s': marker '%s' not found in scene object %llu.",
				raceName, markerName, (unsigned long long)markerScene);
			return;
		}

		alignas(16) uint8_t transform[128] = {};
		g_readMarkerTransform(markerEntry, markerIndex, transform);

		const char* bone = VirtualFn<const char* (*)(void*, uint64_t)>(campaign, VT_ARMY_MODEL_BONE)(campaign, race);
		const float scale = VirtualFn<float (*)(void*, uint64_t)>(campaign, VT_ARMY_MODEL_SCALE)(campaign, race);
		g_positionSceneObject(widget, sceneIndex, bone ? bone : "", transform, scale);

		LogPlacement("race '%s' -> '%s' (scene object %llu, bone '%s', scale %.2f).",
			raceName, markerName, (unsigned long long)sceneIndex, bone ? bone : "", scale);
	}

#ifdef _MSC_VER
	// Structured exception guard: if anything above is wrong for this game version, turn the
	// feature off instead of crashing the game. (MSVC only; must not contain C++ objects.)
	bool PlaceCommanderModelGuarded(void* widget, uint64_t race) {
		__try {
			PlaceCommanderModel(widget, race);
			return true;
		}
		__except (EXCEPTION_EXECUTE_HANDLER) {
			return false;
		}
	}
#else
	bool PlaceCommanderModelGuarded(void* widget, uint64_t race) {
		PlaceCommanderModel(widget, race);
		return true;
	}
#endif

	uint64_t HookedPlaceCommanderIcon(void* widget, uint64_t race) {
		// The original draws the race's Flash icon (_root.ClearCommanderIcon / SetCommanderIcon);
		// it is the only place the metamap draws commander icons. With HideCommanderIcons it is
		// skipped, so the icons don't cover the models - unless the model feature is off.
		uint64_t result = 0;
		if (!g_enabled || !g_hideIcons) {
			result = g_originalPlaceIcon(widget, race);
		}
		if (g_enabled && !PlaceCommanderModelGuarded(widget, race)) {
			g_enabled = false;
			Patcher::Log("[Metamap models] an exception occurred while placing a model; feature disabled "
				"for this session (commander icons are drawn again from the next update).");
		}
		return result;
	}

	// ---------------------------------------------------------------------------------
	// Setup
	// ---------------------------------------------------------------------------------
	std::wstring IniPath() {
		return std::wstring(Patcher::DllDirectory()) + L"UNI_EXT.ini";
	}

	bool LoadConfig() {
		const std::wstring ini = IniPath();
		if (GetFileAttributesW(ini.c_str()) == INVALID_FILE_ATTRIBUTES) {
			Patcher::Log("[Metamap models] off: UNI_EXT.ini not found next to the DLL.");
			return false;
		}
		if (!GetPrivateProfileIntW(L"MetamapModels", L"Enabled", 0, ini.c_str())) {
			Patcher::Log("[Metamap models] off: Enabled=0 in UNI_EXT.ini.");
			return false;
		}
		g_objectOffset = static_cast<int>(GetPrivateProfileIntW(L"MetamapModels", L"ObjectOffset", 9, ini.c_str()));
		g_markerScene = static_cast<int>(GetPrivateProfileIntW(L"MetamapModels", L"MarkerScene", -1, ini.c_str()));
		g_logLimit = static_cast<int>(GetPrivateProfileIntW(L"MetamapModels", L"LogLimit", 100, ini.c_str()));
		g_hideIcons = GetPrivateProfileIntW(L"MetamapModels", L"HideCommanderIcons", 1, ini.c_str()) != 0;

		// [MetamapModelIndex] race_name=model number
		wchar_t section[8192];
		DWORD n = GetPrivateProfileSectionW(L"MetamapModelIndex", section, 8192, ini.c_str());
		for (const wchar_t* p = section; p < section + n && *p; p += wcslen(p) + 1) {
			std::wstring line(p);
			const size_t first = line.find_first_not_of(L" \t");
			if (first == std::wstring::npos || line[first] == L';') continue;  // blank or comment
			line.erase(0, first);
			size_t eq = line.find(L'=');
			if (eq == std::wstring::npos) continue;
			std::string name;
			for (wchar_t c : line.substr(0, eq)) if (c != L' ' && c != L'\t') name += static_cast<char>(c);
			g_modelIndex[name] = _wtoi(line.c_str() + eq + 1);
		}
		Patcher::Log("[Metamap models] config: ObjectOffset=%d, MarkerScene=%d, HideCommanderIcons=%d, %zu races mapped.",
			g_objectOffset, g_markerScene, g_hideIcons ? 1 : 0, g_modelIndex.size());
		return !g_modelIndex.empty();
	}

	bool InstallHook(uint8_t* target) {
		if (std::memcmp(target, EXPECTED_PROLOGUE, HOOK_SIZE) != 0) {
			Patcher::Log("[Metamap models] off: unexpected bytes at the hook target.");
			return false;
		}
		// Trampoline: the original 14 bytes, then jmp [rip+0] -> target + 14.
		auto* trampoline = static_cast<uint8_t*>(
			VirtualAlloc(nullptr, 64, MEM_COMMIT | MEM_RESERVE, PAGE_EXECUTE_READWRITE));
		if (!trampoline) return false;
		std::memcpy(trampoline, target, HOOK_SIZE);
		const uint8_t jmpAbs[6] = { 0xFF, 0x25, 0x00, 0x00, 0x00, 0x00 };
		uintptr_t back = reinterpret_cast<uintptr_t>(target) + HOOK_SIZE;
		std::memcpy(trampoline + HOOK_SIZE, jmpAbs, 6);
		std::memcpy(trampoline + HOOK_SIZE + 6, &back, 8);
		FlushInstructionCache(GetCurrentProcess(), trampoline, 64);
		g_originalPlaceIcon = reinterpret_cast<PlaceCommanderIconFn>(trampoline);

		// Hook: jmp [rip+0] -> HookedPlaceCommanderIcon (exactly 14 bytes).
		uint8_t patch[HOOK_SIZE];
		uintptr_t hook = reinterpret_cast<uintptr_t>(&HookedPlaceCommanderIcon);
		std::memcpy(patch, jmpAbs, 6);
		std::memcpy(patch + 6, &hook, 8);
		return Patcher::WriteBytes(target, patch, HOOK_SIZE);
	}
}

void MetamapModels::Install() {
	if (!LoadConfig()) return;

	const wchar_t* exe = L"W40k.exe";
	g_getApp = reinterpret_cast<GetAppFn>(Patcher::FindSignature(exe, SIG_GET_APP, "Metamap models: GetApp"));
	g_getCampaign = reinterpret_cast<GetCampaignFn>(Patcher::FindSignature(exe, SIG_GET_CAMPAIGN, "Metamap models: GetCampaign"));
	auto* placeIcon = reinterpret_cast<uint8_t*>(Patcher::FindSignature(exe, SIG_PLACE_COMMANDER_ICON, "Metamap models: PlaceCommanderIcon"));
	g_positionSceneObject = reinterpret_cast<PositionSceneObjectFn>(Patcher::FindSignature(exe, SIG_POSITION_SCENE_OBJECT, "Metamap models: PositionSceneObject"));
	g_makeMarkerKey = reinterpret_cast<MakeMarkerKeyFn>(Patcher::FindSignature(exe, SIG_MAKE_MARKER_KEY, "Metamap models: MakeMarkerKey"));
	g_findMarker = reinterpret_cast<FindMarkerFn>(Patcher::FindSignature(exe, SIG_FIND_MARKER, "Metamap models: FindMarker"));
	g_readMarkerTransform = reinterpret_cast<ReadMarkerTransformFn>(Patcher::FindSignature(exe, SIG_READ_MARKER_TRANSFORM, "Metamap models: ReadMarkerTransform"));

	if (!g_getApp || !g_getCampaign || !placeIcon || !g_positionSceneObject ||
		!g_makeMarkerKey || !g_findMarker || !g_readMarkerTransform) {
		Patcher::Log("[Metamap models] off: not all game functions were found (unsupported game version?).");
		return;
	}
	if (!InstallHook(placeIcon)) {
		Patcher::Log("[Metamap models] off: could not install the hook.");
		return;
	}
	g_enabled = true;
	Patcher::Log("[Metamap models] hook installed at W40k.exe+0x%llX.",
		(unsigned long long)(reinterpret_cast<uintptr_t>(placeIcon) - reinterpret_cast<uintptr_t>(GetModuleHandleW(exe))));
}

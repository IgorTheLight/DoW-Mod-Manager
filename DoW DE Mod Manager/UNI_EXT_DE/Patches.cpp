// Patches.cpp - the patch table: settings, signatures and expected bytes.
// Kept free of Windows APIs so it can be tested against the game files offline.
//
// Verified against W40k.exe 2.10.3.1. Every patch locates its target by signature
// and checks the original bytes first, so on other versions patches are skipped
// (and logged to UNI_EXT.log) instead of writing to the wrong place.
#include "Patches.h"

namespace {
	// ---------------------------------------------------------------------------------
	// Settings
	// ---------------------------------------------------------------------------------

	// Race power slots for defeated races on the commander screen (game default: 8).
	constexpr uint32_t DEFEATED_RACES_MAX = 10;

	// Honor guard size limit for the Soulstorm campaign (game default: 16).
	constexpr uint32_t HONOR_GUARD_MAX_SOULSTORM = 18;

	// Honor guard size limit for the Dark Crusade campaign (game default: 12).
	// Left at the default: the original UNI_EXT never targeted Dark Crusade.
	constexpr uint32_t HONOR_GUARD_MAX_DARK_CRUSADE = 12;

	// Game defaults, used to verify the original bytes before patching.
	constexpr uint32_t DEFAULT_DEFEATED_RACES = 8;
	constexpr uint32_t DEFAULT_HONOR_GUARD_SOULSTORM = 16;
	constexpr uint32_t DEFAULT_HONOR_GUARD_DARK_CRUSADE = 12;

	// ---------------------------------------------------------------------------------
	// Signatures (W40k.exe)
	// ---------------------------------------------------------------------------------

	// Commander screen race power loop: mov eax,[rip+DefeatedRacesMax] / cmp r14,rax / jae ...
	constexpr const char* SIG_DEFEATED_RACES =
		"8B 05 ?? ?? ?? ?? 4C 3B F0 73 ?? 66 90 4D 8B CE";

	// The honor guard limit is chosen from the campaign type at [obj+0x9C8]
	// (type 2 -> 12, type 3 -> 16) in three places:

	// 1. Honor guard unit list (function referencing "BonusUnit").
	constexpr const char* SIG_HG_BONUSUNIT =
		"8B 90 C8 09 00 00 83 EA 02 74 10 83 FA 01 0F 85 ?? ?? ?? ?? B8 10 00 00 00 EB 05 B8 0C 00 00 00 44 3B F0";
	constexpr int HG_BONUSUNIT_SS = 21, HG_BONUSUNIT_DC = 28;

	// 2. Commander screen ("_root.HideStartingSquad" loop).
	constexpr const char* SIG_HG_COMMANDER =
		"8B 90 C8 09 00 00 83 EA 02 74 0C 83 FA 01 75 ?? B8 10 00 00 00 EB 05 B8 0C 00 00 00 3B D8";
	constexpr int HG_COMMANDER_SS = 17, HG_COMMANDER_DC = 24;

	// 3. Metamap army stats ("_root.HideArmyStatsSquadIcon" loop).
	constexpr const char* SIG_HG_METAMAP =
		"41 83 FF 02 75 08 41 BF 0C 00 00 00 EB 14 45 33 FF B8 10 00 00 00";
	constexpr int HG_METAMAP_SS = 18, HG_METAMAP_DC = 8;

	PatchDef CodeImm32(const char* name, const char* sig, int offset, uint32_t from, uint32_t to) {
		return { name, L"W40k.exe", sig, offset, Target::Code, 0, 0, U32(from), U32(to) };
	}
}

std::vector<PatchDef> BuildPatches() {
	std::vector<PatchDef> patches;

	if (DEFEATED_RACES_MAX != DEFAULT_DEFEATED_RACES) {
		patches.push_back({ "Defeated races max", L"W40k.exe", SIG_DEFEATED_RACES,
			0, Target::RipRelativeData, 2, 6,
			U32(DEFAULT_DEFEATED_RACES), U32(DEFEATED_RACES_MAX) });
	}

	if (HONOR_GUARD_MAX_SOULSTORM != DEFAULT_HONOR_GUARD_SOULSTORM) {
		const uint32_t from = DEFAULT_HONOR_GUARD_SOULSTORM, to = HONOR_GUARD_MAX_SOULSTORM;
		patches.push_back(CodeImm32("Honor guard max (SS, unit list)", SIG_HG_BONUSUNIT, HG_BONUSUNIT_SS, from, to));
		patches.push_back(CodeImm32("Honor guard max (SS, commander screen)", SIG_HG_COMMANDER, HG_COMMANDER_SS, from, to));
		patches.push_back(CodeImm32("Honor guard max (SS, metamap)", SIG_HG_METAMAP, HG_METAMAP_SS, from, to));
	}

	if (HONOR_GUARD_MAX_DARK_CRUSADE != DEFAULT_HONOR_GUARD_DARK_CRUSADE) {
		const uint32_t from = DEFAULT_HONOR_GUARD_DARK_CRUSADE, to = HONOR_GUARD_MAX_DARK_CRUSADE;
		patches.push_back(CodeImm32("Honor guard max (DC, unit list)", SIG_HG_BONUSUNIT, HG_BONUSUNIT_DC, from, to));
		patches.push_back(CodeImm32("Honor guard max (DC, commander screen)", SIG_HG_COMMANDER, HG_COMMANDER_DC, from, to));
		patches.push_back(CodeImm32("Honor guard max (DC, metamap)", SIG_HG_METAMAP, HG_METAMAP_DC, from, to));
	}

	return patches;
}

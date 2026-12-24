# UNI_EXT for Dawn of War: Definitive Edition (x64)

Port of the original Soulstorm `UNI_EXT.dll` to the Definitive Edition. It raises
campaign limits that are hardcoded in the game's code and can't be changed through
data files. The original 32-bit project (`../UNI_EXT`) is untouched and still
targets classic Soulstorm.

## What it patches

Verified against `W40k.exe` 2.10.3.1.

| Patch | Location | Default | UNI_EXT |
|---|---|---|---|
| Defeated races (commander screen race power slots) | global `W40k.exe+0x1714E64` | 8 | 10 |
| Honor guard max, Soulstorm campaign (unit list) | immediate `W40k.exe+0xC8BA06` | 16 | 18 |
| Honor guard max, Soulstorm campaign (commander screen) | immediate `W40k.exe+0xC8C304` | 16 | 18 |
| Honor guard max, Soulstorm campaign (metamap) | immediate `W40k.exe+0xC92C80` | 16 | 18 |
| Honor guard max, Dark Crusade campaign (3 sites) | `+0xC8BA0D`, `+0xC8C30B`, `+0xC92C76` | 12 | off |

In the original Soulstorm all three limits were globals. In the Definitive Edition the
honor guard limit is chosen per campaign type (`[campaign+0x9C8]`: 2 = 12, 3 = 16)
inside three functions, so the immediates are patched instead.

The values are set at the top of `Patches.cpp`. A patch whose value equals the game
default is not applied.

## Commander models on the Soulstorm metamap (experimental)

Port of the `metamap_model_experimental` branch: Dark Crusade-style commander models on the
Soulstorm metamap. Configured in `UNI_EXT.ini` (keep it next to the DLL; without it, or with
`Enabled=0`, the feature is off).

- As in the old version, the models themselves are extra objects in the campaign's map file;
  `[MetamapModelIndex]` maps each race name to its model's position among those objects.
- The DLL hooks `W40k.exe` `0xC3A7A0` (place commander icon, called from 7 places) and after
  each call moves that race's model onto the `mrkr_<territory>_cmd` marker, using the game's
  own functions (the ones Dark Crusade uses for its army models).
- Scene index of a model = `[widget+0x508]` + `ObjectOffset` + model number. The old version
  used an offset of 9; verify it for the Definitive Edition via the log.
- `HideCommanderIcons=1` (default) skips the original icon drawing, the only place the metamap
  draws commander icons, so they don't cover the models. If the model feature turns itself
  off, icons are drawn again.
- `UNI_EXT.log` lists each placement (race, marker, scene index) or why one was skipped
  (missing marker, index out of range, race not mapped).
- In MSVC builds a crash inside the placement code turns the feature off for the session
  instead of crashing the game.

| Old (Soulstorm.exe) | Definitive Edition |
|---|---|
| `placeCommanderIconOnMetamap` 0x3773A0 | `W40k.exe+0xC3A7A0` (hooked) |
| `placeCommanderModelOnMarkerFunction_2` 0x37B880 | `+0xC3D920` |
| `checkKeyNameInDictionaryFunction` 0x4F5020 | `+0xDE17D0` |
| `findMarkerIDInDatamarkFunction` 0x4DDA80 | `+0xDE0660` |
| `readMarkerDataFunction` 0x4F10B0 | `+0xDECEB0` |
| `sub_96EAA0` / `sub_96F440` | `+0x11C39A0` / `+0x11C2410` |
| widget `+0x138` / `+0xEC` / `+0x160` / `+0x164` | `+0x4B0` / `+0x440` / `+0x500` / `+0x508` |
| campaign vtable `+0x12C` / `+0x270` / `+0x288` | `+0x268` / `+0x4F8` / `+0x528` |
| campaign vtable `+0x114` / `+0x118` | `+0x238` / `+0x240` |

## Safety

- Each patch finds its location with a byte signature that must match **exactly once**,
  then checks the **original bytes** before writing. On another game version a patch is
  skipped and logged instead of writing to the wrong place. (The old DLL called `exit(0)`
  on unknown versions.)
- Nothing is done inside `DllMain` beyond starting a worker thread.
- The DLL never calls `LoadLibrary` on game modules.

## Building

Open `UNI_EXT_DE.vcxproj` in Visual Studio 2022 (workload "Desktop development with C++"),
select **Release | x64** and build. Output: `bin\Release\UNI_EXT.dll` (about 216 KB).
Debug builds go to `bin\Debug\UNI_EXT.dll`; object files and other intermediate
build files go to `obj\Release\` or `obj\Debug\`.

The Release configuration uses `/O2 /Oi /Gy /GL` with full `/LTCG` and `/Gw`; the C++
runtime is linked statically (`/MT`), so no redistributable is needed. It intentionally
does not generate a PDB. If you need symbols for crash analysis, set
`DebugInformationFormat` to `ProgramDatabase` and `GenerateDebugInformation` to `true`
in the Release configuration.

## Testing with x64dbg

1. Start the game, attach x64dbg to `W40k.exe`, press F9.
2. In the x64dbg command bar run: `loadlib C:\full\path\to\UNI_EXT.dll`
3. Check the result in either place:
   - x64dbg's **Log** tab (lines starting with `[UNI_EXT]`)
   - `UNI_EXT.log`, created next to the DLL (or in `%TEMP%` if that folder isn't writable)
4. Expected log for 2.10.3.1: `Done: 4 of 4 patches applied.`

Note: these limits only matter if the campaign UI has enough slots to show more entries
(e.g. a mod's modified commander screen). The patches lift the code limits only.

## Loading it normally (DoW DE Mod Manager)

The Mod Manager launches `W40k.exe` (or `W40k_gog.exe`) and, with "UNI EXT DLL"
ticked, injects `UNI_EXT.DLL` from the game folder about a second after launch
(`CreateRemoteThread` + `LoadLibraryW`). Place the DLL as `UNI_EXT.dll` in the game
folder (next to `W40k.exe`); the checkbox is disabled while that file is missing.

The Mod Manager project is built "AnyCPU" with `<Prefer32Bit>false</Prefer32Bit>`
(CLR flags `0x1`), so it runs as a 64-bit process and can inject into the 64-bit
game. If an old build has CLR flags `0x20003`, it runs as 32-bit and cannot inject;
clear those flags with `CorFlags.exe /32BITREQ- /32BITPREF-` or set
`<Prefer32Bit>false</Prefer32Bit>` in its project.

Injection failures are written to `UNI_EXT_inject.log` next to the Mod Manager and
shown in a message box; the game is left running.

## Removed from the original

The experimental `ToggleArmy` -> `deep_strike` button hook (`SoulstormIntercepts.cpp`)
is not ported: it was unfinished, used 32-bit inline assembly, and an x64 version needs
a hooking library such as MinHook. Its counterpart in the Definitive Edition is in
`W40k.exe` function `0xC91C00` (the only reference to `ToggleArmy`).

## Campaign race data (for reference)

- Race registry (all `racebps` races): `[[[<dxp3mod.dll>+477850]]]`, list of pointers
- Soulstorm campaign playable races: `[[[<dxp3mod.dll>+476EB8]]+1B8]`, list of pointers
  to 0x4C0-byte entries; first 4 bytes = registry index
- These come from `Data/Scenarios/SP/Kaurava.mmcamp` -> meta map file -> `Races` table,
  with per-race campaign files in `Data/Scenarios/SP/Races/`.

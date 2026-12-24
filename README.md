![image](https://media.moddb.com/cache/images/downloads/1/296/295652/thumb_620x2000/Screenshot_2025-08-23_123134.png)

# DoW DE Mod Manager v1.2.0.0

This application allows for an easy launch of mods and management of large collections of mods for Warhammer 40K Dawn of War series.

## INSTALLATION:

- In order to install the Mod Manager drop the "DoW DE Mod Manager v1.2.0.0.exe" into your primary game directory

  DO NOT put executable file into a subfolder or it won't work!

## MOD MANAGER USAGE:

1. Once everything is in place launch the "DoW DE Mod Manager v1.X.X.X.exe" by double-clicking on it (You may want to create a shortcut of the Mod Manager on your Desktop for convenience and faster access)

2. Select a Mod from the left listing and it will show if all necessary dependency Mods are installed and if that is given, lets you directly launch the desired Mod

3. You have the option to directly launch the un-modded vanilla Game by clicking the "START BASE GAME" button.

## MOD MANAGER FEATURE EXPLANATION:

- **Yopur current DE directory**: Shows the current location of the active Mod Manager executable. You can have multiple DE installations with their own Mod Manager
(Simply repeat the installation process inside the new DE install location)

- **Your Soustorm directory**: Shows the directory where Soulstorm is installed. That is needed if you want to load mods right from Soulstorm directory instead of moving them to DE directory

- **START BASE GAME**: Does what the name implies, starts a new Session of the unmodded Soulstorm base game.

- **START MOD**: Starts the Game with the selected Advanced Start Options and the selected Mod if all dependency mods are installed.

- **SETTINGS**: You could change game settings without launching the game. It also let's you change some HIDDEN game settings! From there you could also start System Performance Manager and Fonts Manager to make font in the game bigger!

- **Install DXVK** : Installs and enables the latest versiuon of DXVK that was tested and configured for Dawn of War for potentially better performance and less crashes! Button would change to "Remove DXVK" if you have the latest version or "Update DXVK" if your version is outdated (or if you are missing one of 4 files).

- **Install dgVoodoo2** : Installs and enables the latest versiuon of dgVoodoo2 that was tested and configured for Dawn of War for potentially better performance and less crashes! Button would change to "Delete dgVoodoo2" if you have the latest version or "Update dgVoodoo2" if your version is outdated (or if you are missing one of 4 files).
The difference with DXVK is that dgVoodoo2 is not translating DirectX calls to Vulkan but translates them to a newer DirectX calls (from DX9 to DX11)

- **Download Mod...**: This button will open the new Download Manager window where you could download one (or how much you like) of popular mods. If mod has a patch - it will be downloaded too! Wait 5 seconds and mod will start downloading.

- **Check for errors**: This button will start a search for any critical errors in warnings.log. All errors would be presented to user

- **Fix MISSING**: This button will start a Mod Downloader and send it a missing module name so user could download it just in one click!

- **About and Updates**: This will open "About" window so user could read some useful information (such as authors names, license and changelog). Also there is a "Update" button which makes updating DoW Mod Manager very easy!

- **Advanced Start Options:**

  - **-dev** : Starts the game in developers mode that provides helpful debug tools and enables execution of scripts (such as the autoexec.lua) in skirmish games, which are not available in the base game.
	(WARNING: Don't use this in multiplayer as it will not work.)

  - **-nomovies** : Skips all movies and directly launches the game with the loading screen for a faster startup (Is checked by default for convenience)

  - **-noprecachemodels** : This option improves performance but team colors will not be visable on models anymore (because they couldn't be precached)

  - **Disable Fog** : Doesn't work in DE because I don't know what values to change in memory ;-) It may be enabled someday...

  - **UNI EXT DLL** : - Enables support for Unification mod Campaign. Probably don't use it if you are planning to play vanilla Multiplayer!

## UNI_EXT.DLL (optional):

The Definitive Edition port of **UNI_EXT.DLL** raises campaign limits that are hardcoded in `W40k.exe` (defeated races and honor guard) and can place commander models on the Soulstorm metamap.

1. Put `UNI_EXT.dll` (and optionally `UNI_EXT.ini`) next to `W40k.exe`, in the same folder as the Mod Manager.
2. Tick **UNI EXT DLL: Load library to improve Unification Campaign** under Advanced Start Options.
3. Start the game normally. The Mod Manager waits about a second after launch, then injects the DLL with `CreateRemoteThread` + `LoadLibraryW`.

The checkbox is disabled when `UNI_EXT.DLL` is missing or when the Mod Manager is not running as a 64-bit process. The DLL is 64-bit; the old 32-bit Soulstorm version cannot be used with Definitive Edition. Injection failures are shown in a message box and written to `UNI_EXT_inject.log` next to the Mod Manager; the game is not terminated.

## MOD MERGER: (WARNING: This is an experimental feature that requires some user responsibility - use with caution.)

1. Pressing this button will open you another window where you have the opportunity to easily edit the Module file of any playable mod.

2. To use it you have to select the Mod first that you want to edit from the drop-down list.

3. Doing so will fill the upper Listbox with all the other Mods that your currently selected Mod will load upon launch.
The bottom list displays the Mods that are not currently loaded by your selected mod but are installed inside your Soulstorm directory.

4. You can select Mods from the bottom list and add them using the "+" Button. The selected Mod will be added to the top list and be set as "Active".

5. Using the Green/Red arrows allows you to change the load order of the selected Mod by moving it Up/Down in the list.

6. The Red "X" Button allows you to set a Mod to "Inactive" which means the the Mod will not be loaded into the Mod anymore but remain inside the Module file for later Reactivation if desired.

7. With the "-" you can remove an "Active/Inactive" Mod from the list of loaded mods and move it back to the bottom list of available but not yet added mods.

**HINT**: None of the operations so far remove or edit anything of the selected Mod. Reselecting the currently loaded Mod or any other from the top drop-down list will discard your changes.

If you want to save your changes click the "SAVE" button. This will create a copy of your loaded Mod with your new layout and generates a valid and launch-able file.

With the Mod Merger you can easily add, remove or change load orders of ANY desired Mod you want. You can quickly create large combiner Mods with many race mods merged into another Mod.

**For Example**:

Selecting *Unification_New_Races* from the drop-down list then adding any race Mod that you desire by selecting that race mod and hit "+" and then press "SAVE MERGE". This will create a new module file, with the exact same name as the original mod but with the postfix "MERGED" added to it. It will load your desired race into the Mod the next time you launch *Unification_New_Races_MERGED* from the Mod Manager now.

To restore the previous layout (If you want to rollback) you simply press the "DELETE MERGE" button. No original files will be harmed in this process.

## DISCLAIMER:

This application comes without guarantee! Developers tested it and could say that it's working as intended but it still may contain some... unexpected behaviors. So use it on your own risk!
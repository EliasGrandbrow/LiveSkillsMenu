# Live Skills Menu

A client-side BepInEx 5 plugin for Valheim. While the local player's Skills dialog is open, it reads the current skills every 200 ms of unscaled time. Passive XP, changes made by other mods through the game's skill state, effective levels, bonuses and the total use the same data sources as the vanilla dialog. The plugin only writes to the UI.

## Install

Close Valheim. Copy `dist/LiveSkillsMenu.dll` into `BepInEx/plugins/LiveSkillsMenu/` in the active client profile and start the game. Check the profile's `BepInEx/LogOutput.log` for the Live Skills Menu loading entry. Installation on the server is unnecessary.

## Build

Use PowerShell, .NET SDK 10, an installed copy of Valheim and BepInEx 5 for Valheim. The default paths in `GameReferences.props` target the standard Windows Steam library and the Default Thunderstore profile. For other installations set the environment variables `GamePath` (the folder containing valheim_Data) and `BepInExCore` (the folder containing BepInEx.dll and 0Harmony.dll) before running the scripts.

```powershell
./format.ps1
./format.ps1 -Check
./analyze.ps1 -Check
./build.ps1
```

The formatter restores the pinned CSharpier tool on first use. The analysis script builds with the configured .NET style diagnostics and treats warnings as errors. The build writes the plugin to `dist/LiveSkillsMenu.dll`. The Version property in LiveSkillsMenu.csproj supplies both assembly and plugin metadata.

## Verified integration

Inspected assembly_valheim.dll from Steam build 27032906. SkillsDialog.Setup(Player) reads Skills.GetSkillList(), binds pooled rows, sizes the content, formats the total and starts SelectFirstEntry(). SkillsDialog.Update() drives gamepad navigation using m_elements and m_selectionIndex and updates the scrollbar. The plugin refreshes existing row components from an Update postfix. When the skill list changes, it calls Setup again to populate the rows and restores the scroll position and selected skill. The XP bar reads Skill.GetLevelPercentage(), the base bar reads m_level and the effective bar reads Skills.GetSkillLevel().

## Manual play check

1. Use a world where simulation continues with the skills panel open. Arrange for summoned skeletons to attack a target, then open Skills with Blood Magic visible. Watch the XP bar advance between hits without reopening the panel.
2. Scroll away from the top and select a row with a gamepad. During another XP gain, check that the viewport and selected skill stay in place and the next directional input moves from that row.
3. Start near a level boundary. Let the skeletons earn the next level. Check the level label, base bar, next-level progress and displayed total against the values after closing and reopening Skills.
4. With a character that has never earned Blood Magic XP, arrange the summons' first qualifying hit while Skills is open. Alternatively, use a test mod to grant the first XP in an absent skill while the panel is open. Check that the added row appears once, has its name, icon and tooltip, and can be reached with the gamepad. Reopen Skills and compare.

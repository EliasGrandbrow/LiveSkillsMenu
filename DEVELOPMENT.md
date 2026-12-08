# Development

## Build and checks

Use PowerShell, the .NET 10 SDK, an installed copy of Valheim, and BepInEx 5 for Valheim. The default paths in `GameReferences.props` target the standard Windows Steam library and the Default Thunderstore profile. For other installations, set `GamePath` to the folder containing `valheim_Data` and `BepInExCore` to the folder containing `BepInEx.dll` and `0Harmony.dll`.

```powershell
./format.ps1
./format.ps1 -Check
./analyze.ps1 -Check
./check.ps1
./build.ps1
```

The formatter restores the pinned CSharpier tool on first use. The analysis script checks SDK style diagnostics using dotnet format style. The build invokes the installed Roslyn compiler directly against game assemblies. The build writes `dist/LiveSkillsMenu.dll`. The `Version` property in `LiveSkillsMenu.csproj` supplies both assembly and plugin metadata.

Copy the DLL to `BepInEx/plugins/LiveSkillsMenu/` in the active client profile. After starting the game, check `BepInEx/LogOutput.log` for the Live Skills Menu loading entry.

## Valheim integration

Inspected `assembly_valheim.dll` from Steam build 27032906. `SkillsDialog.Setup` reads `Skills.GetSkillList()`, fills pooled rows, sizes the content, formats the skill total, and starts `SelectFirstEntry`. `SkillsDialog.Update` drives gamepad navigation using `m_elements` and `m_selectionIndex` and updates the scrollbar.

The mod polls the local player's skills every 200 ms of unscaled time while the dialog is open. It reads XP progress from `Skill.GetLevelPercentage()`, the base level from `m_level`, and the effective level from `Skills.GetSkillLevel()`. Passive XP and changes made by other mods through the game's skill state are reflected in the existing rows.

When the skill list changes, the mod calls `Setup` to repopulate the rows, skips the automatic first-row selection, removes surplus pooled rows from navigation, and restores selection by skill type when possible. Unity handles the scroll position after the content changes. The mod also updates the vanilla total text, which is hidden by default in the inspected build.

See [Testing](TESTING.md) for manual checks.

## Shared tooling

The local format.ps1, analyze.ps1, and check.ps1 delegate to ../scripts. Keep that folder next to the repository. Formatting uses this repository's pinned CSharpier and configuration. Analysis uses the shared diagnostics and discovers this repository's root C# projects and projects in folders ending in Checks. The check runner executes only those check projects; if none exist, it reports that no automated checks are available. Build scripts remain local to each repository.

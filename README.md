# BossModRebornButBetter

An unofficial fork of [BossMod Reborn](https://github.com/FFXIV-CombatReborn/BossmodReborn) by The Combat Reborn
Team. All credit for the plugin goes to the original authors. This repo is not affiliated with or supported by them;
please don't report issues with this fork upstream.

## Why this fork exists

The official plugin only runs the boss modules built into it. This fork also loads boss module DLLs from
`%APPDATA%\XIVLauncher\pluginConfigs\BossModReborn\CustomModules\`, so you can add your own modules, or replace
built-in ones, without maintaining a fork of the whole plugin. Everything else is unchanged, and it is rebuilt from
every official release.

## Install

1. Uninstall the official BossMod Reborn (same internal name; settings are kept).
2. Dalamud Settings > Experimental > Custom Plugin Repositories, add
   `https://raw.githubusercontent.com/IndividualGather/BossModRebornButBetter/main/repo.json`.
3. Install "BossModRebornButBetter".

## Creating a custom module

You need this fork installed and the [.NET 10 SDK](https://dotnet.microsoft.com/download).

1. Copy the [`template`](template) folder somewhere and rename `MyCustomModules.csproj` (and `<AssemblyName>` in it)
   if you like. Every DLL in the CustomModules folder is loaded, whatever its name.
2. From the [release](../../releases) that matches your installed plugin version, download `BossMod.SourceGen.dll` and
   put it next to the `.csproj`.
3. Write your module in `Modules/`. `Modules/ExampleBoss.cs` is a minimal one to start from:
   - `OID.Boss` is the boss's object ID; the module starts when that actor appears. `AID` holds the IDs of the
     actions you draw. To find them, record a replay of the fight and open its analysis in BMR's replay browser
     ("Participant info" and "Ability info").
   - The built-in modules in the [BossMod Reborn source](https://github.com/FFXIV-CombatReborn/BossmodReborn/tree/main/BossMod/Modules)
     are the best reference for components, states and drawing.
   - To **replace a built-in module**, copy its folder from that source and change it, keeping its namespace and
     type names. Your version is used instead of the built-in one, and existing settings and plans keep working.
4. Build with `dotnet build -c Release`. This builds against the newest installed plugin and copies the DLL into the
   CustomModules folder. Then disable and re-enable BossModReborn in Dalamud to load it.

### Settings

A settings class needs a unique `[ConfigKey]`, otherwise its values aren't saved:

```csharp
[ConfigKey("custom.exampleboss")]
[ConfigDisplay(Name = "Example boss (custom)", Parent = typeof(Dawntrail.DawntrailConfig))]
sealed class ExampleBossConfig() : ConfigNode()
{
    [PropertyDisplay("Show extra hints")]
    public bool ExtraHints = true;
}
```

Read it with `Service.Config.Get<ExampleBossConfig>()`. When you replace a built-in module, keep the built-in settings
class's `[ConfigKey]`, so saved settings carry over.

### After a plugin update

Download the new `BossMod.SourceGen.dll` and rebuild. A DLL built for another version shows a warning in chat and may
fail mid-fight; one that no longer fits is ignored, and the built-in modules are used instead.

If the build fails with CS0759 or CS8795 errors in `*.g.cs` files, the plugin changed its generated-code declarations:
update `Generated/GeneratedStubs.cs` from the files listed at its top.

Custom DLLs can add boss modules, zone modules and their settings. Rotation modules aren't loaded from them.

# SAIN on SPT 5

This branch carries the solo 4.5.1 updates by OpenAI Codex on top of [PR 82](https://github.com/Chazut/SAIN/pull/82). Read the [change notes and test evidence](CHANGES.md) before upgrading. Keep the client and server from the same build and back up your presets first.

The SPT 5 projects target SPT 5.0.0 with EFT 1.3.5.1.48982. Install the .NET 10 SDK, run the matching SPT client once to generate its interop assemblies, and install [BigBrain 2.0.0](https://sp-mod.com/mod/902/bigbrain). The client also requires a Waypoints build for SPT 5 at runtime.

Set the PowerShell environment variable `SPT_ROOT` to the absolute path of that installation. From the repository root, run:

```powershell
dotnet build SPT5/SAIN.SPT5.csproj -c Release "-p:Spt5GameDir=$env:SPT_ROOT" -p:SptVersion=5.0.0
dotnet build SAINServerMod/SAINServerMod.csproj -c Release "-p:Spt5ServerRuntime=$env:SPT_ROOT/SPT_Runtime" -p:SptVersion=5.0.0
```

If BigBrain is stored elsewhere, set the MSBuild property `Spt5BigBrainDll` to its full path. Copy `SAIN.dll` and `SAIN.Preset.Shared.dll` from `SPT5/bin/Release/net10.0/` into `BepInEx/plugins/SAIN/` on the SPT 5 client. Copy `Build/SPT5/SPT_Runtime/user/mods/Solarint-SAIN-ServerMod/` into `SPT_Runtime/user/mods/` on the SPT 5 backend.

This branch has only been exercised in solo raids. Fika and headless hosts remain unverified.

Bot roles without settings in the active preset, including the tutorial Scavs, keep the game's AI on SPT 5.

# Biome Blocker

A Valheim mod that puts a force field around every biome you haven't unlocked yet. It works with BiomeLock, or on its own.

What it does and every setting are described in the [package README](BiomeBlocker/Package/README.md). Changes are in the [changelog](BiomeBlocker/Package/CHANGELOG.md).

Based on the idea of BiomeBarrier 1.0.0 by YouDied, with new code. Uses the [BiomeLock API](https://github.com/radamantho/BiomeLockAPI) by Radamanto.

## Requirements

- [BepInExPack Valheim](https://thunderstore.io/c/valheim/p/denikson/BepInExPack_Valheim/)
- [Jötunn](https://thunderstore.io/c/valheim/p/ValheimModding/Jotunn/)

## Building

You need Windows, Visual Studio with the .NET Framework 4.8.1 targeting pack, and Valheim with BepInEx and Jötunn installed.

1. Clone with the `Shared` submodule, which holds code used by several of my mods:

   ```
   git clone --recurse-submodules https://github.com/mike420/BiomeBlocker.git
   ```

2. Create `Environment.props` next to `BiomeBlocker.sln`, with your own paths. Git ignores it.

   ```xml
   <?xml version="1.0" encoding="utf-8"?>
   <Project ToolsVersion="Current" xmlns="http://schemas.microsoft.com/developer/msbuild/2003">
     <PropertyGroup>
       <VALHEIM_INSTALL>C:\Program Files (x86)\Steam\steamapps\common\Valheim</VALHEIM_INSTALL>
       <BEPINEX_PATH>$(VALHEIM_INSTALL)\BepInEx</BEPINEX_PATH>
       <MOD_DEPLOYPATH>$(BEPINEX_PATH)\plugins</MOD_DEPLOYPATH>
       <MOD_CONFIGPATH>$(BEPINEX_PATH)\config</MOD_CONFIGPATH>
     </PropertyGroup>
   </Project>
   ```

3. For the first build, and again after each game update, set `ExecutePrebuild` to `true` in `DoPrebuild.props`. Jötunn then makes the publicized game assemblies the project refers to.

4. Open `BiomeBlocker.sln` and build.

Every build copies the dll and translations to the two `MOD_` paths, so close the game first. A **Release** build also sets the version in `manifest.json` and makes the package zip in `BiomeBlocker/ThunderStore`.

The wall, ripple and map shaders, and the wall's sound, are in the asset bundle `BiomeBlocker/Resources/biomeblocker`. It is built in the BiomeBlocker Unity project with **Biome Blocker > Build AssetBundle**, which copies it here.

## Layout

| Part | What it holds |
| --- | --- |
| `Rules/` | Which biomes are sealed (from BiomeLock, or the boss order), and which of the game's biome cells that covers |
| `Barrier/` | Holding the player, mounts and ships; the wall, its ripples, sounds and messages |
| `Map/` | The sealed biomes on the map and minimap |
| `BiomeLock/` | The published BiomeLock API, unchanged |
| `Patches/` | The Harmony patches: player and mount movement, ships, and teleporting |
| `Resources/` | The asset bundle with the wall, ripple and map materials and the wall's sound |
| `Translations.cs` | The mod's words, from `Assets/Translations` |

## Help and suggestions

[Discord](https://discord.gg/mnr36G6J4x)

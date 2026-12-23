# BiomeBlocker: design and build plan (approved 2026-12-22)

**Intent.** A solid force field around sealed biomes, like BiomeBarrier's, but with BiomeLock deciding what is sealed. BiomeLock only penalises players inside a locked biome; this stops them at the edge.

## Approaches

1. **Works with and without BiomeLock (picked).** With BiomeLock, its API decides. Without it, the mod uses its own boss order. More settings, usable by anyone.
2. Require BiomeLock. Less code, but useless without it.
3. Patch or recompile BiomeBarrier. Rejected: no source or licence. New code, credited.

## Constraints

- net481, BepInEx 5.4.2360, Jotunn 2.30.3 (hard dependency), GUID `MagicMike.BiomeBlocker`, version 1.0.0.
- `EveryoneMustHaveMod`, minor version. Soft dependency `radamanto.BiomeLock`. Incompatible with `YouDied.BiomeBarrier`.
- BiomeLockAPI compiled in, no extra DLL. The original force-field shader and material are not changed.

## Decisions

- One source of truth: the game's 2048 x 2048 grid of 12 m cells (`AltBiomeWorldData`: `PointSectors`, `PointHeights`). Blocking, wall and map all ask `SealedCells`.
- Deep water (ground more than 4 m under water) stays open by default. The Ocean biome is sealed only if BiomeLock's own list includes it.
- Blocking removes only the part of the velocity that goes into a sealed cell, so you slide along the wall. Anything that still gets inside goes back to its last safe spot, or to the nearest open ground.
- A ridden mount is held like its rider. A ship is held when the local player owns it and is aboard.
- The map overlay is a UI shader that reads the game's own fog texture, so it is redrawn only when a lock changes.

## Files

| Part | Holds |
| --- | --- |
| `Rules/` | `LockRules` (which biomes are sealed, and the boss needed), `SealedCells` (the grid) |
| `BiomeLock/` | `BiomeLockAPI.cs` as published |
| `Barrier/` | `BarrierSlide` (pure maths), `BarrierGuard`, `BarrierWall`, `BarrierSounds`, `BarrierMessages`, `BarrierAssets` |
| `Map/` | `MapOverlay` |
| `Patches/` | Character, Ship, Player teleport |

## Checks

- `BarrierSlide` tested outside the game: head-on, slide, diagonal corner, fast movement, negative coordinates.
- Shaders rendered in Unity; built bundle loaded back.
- Every patched game method and every BiomeLock API member checked against the installed DLLs.
- Debug and Release builds, zip contents, a game start with and without BiomeLock if possible.

## Review focus

- Biome data not ready yet (joining a server): nothing is sealed.
- Admin bypass, or a boss killed while standing at the wall: it opens without a relog.
- Logging in, dying or teleporting inside a sealed biome.
- Dungeons (above 3000 m), the intro flight and debug fly are ignored.
- Dedicated server: no graphics, no wall, map or bundle.

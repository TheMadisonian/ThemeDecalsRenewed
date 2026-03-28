# Theme Decals Renewed

Theme Decals Renewed is a Cities: Skylines mod that applies terrain-based decal textures (cliff, grass, oil, ore, sand, gravel, ruined, pavement) to props via theme decals, improving visual integration with map themes.

## Features
- Applies theme decals through `ThemeDecals.ApplyTextures()` and `ApplyProperties()`.
- Caches terrain properties and decal prefabs for performance.
- Safe material and property guards in place (`HasProperty` checks, null checks).
- Enhances compatibility with Prop Control by integrating `DecalPropFix`:
  - auto-fixes decals that use a specific color marker (`Color(12/255,34/255,56/255,1)`)
  - adjusts `_DecalSize` and `_DecalTiling` on material, LOD material, and combined LOD material
  - skips when Prop Control is active (workshop ID 2956854293)
  - supports load modes: `LoadAsset`, `NewAsset`, `LoadGame`, `NewGame`, `LoadMap`, `NewMap`.
- Logging included:
  - Prop Control skip
  - load mode skip
  - per-decal fix message
  - fix completion count


## Notes
- `ThemeDecals` hooks into game load events via `ThemeDecalsLoading.OnLevelLoaded`.
- `DecalPropFix` is invoked every level load and new asset load, with robust checks to avoid Mod conflicts and crashes.

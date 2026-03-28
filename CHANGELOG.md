# Changelog

## [Theme Decals Renewed]
- Add defensive null checks in `ThemeDecals.ApplyProperties()` to avoid `NullReferenceException` when `PropInfo.m_mesh` is missing for some loaded prefabs.
- Implement decal prefab caching in `ThemeDecals.BuildDecalCache()` to avoid scanning all props repeatedly.
- Add level unload cleanup with `ThemeDecals.ClearCache()` and `ThemeDecalsLoading.OnLevelUnloading()`.
- Cache `TerrainProperties` reference once in `ThemeDecals.CachedTerrainProperties` instead of repeated `FindObjectOfType` calls.
- Add `DecalTextureMap` dictionary for mesh-name → terrain texture mapping (cliff/grass/oil/ore/sand/gravel/ruined/pavement).
- Use `MaterialPropertyBlock` on `Renderer` to avoid direct shared material mutation (`m_material.SetTexture` to preserve compatibility).
- Add property guard to `ThemeDecals.ApplyTextures()`: check `Material.HasProperty("_MainTex")` before texture assignment.
- Wrap material texture assignments in `try/catch` with `CODebugBase<LogChannel>.Error` log to prevent game crash on unsupported material state.
- Correct `UnityEngine.Object` usage and avoid ambiguous `object` alias.
- Switch initialization from `ThemeDecalsThreading.OnUpdate` polling to `ThemeDecalsLoading.OnLevelLoaded` event.
- Keep `ThemeDecalsThreading.OnUpdate()` minimal via `base.OnUpdate(...)` only.
- Integrate `DecalPropFix` (`DecalFix.Run(mode)`) into `ThemeDecalsLoading.OnLevelLoaded` for theme decal compatibility.
- Expand decal fix load-mode support to asset/editor/game/scenario flows (`LoadAsset`, `NewAsset`, `LoadGame`, `NewGame`, `LoadMap`, `NewMap`).
- Add logs for Prop Control disable path (`skipped because Prop Control is active`) and mode handling.


## [History]
- No previous changelog entries.

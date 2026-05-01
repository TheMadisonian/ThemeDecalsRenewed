using System;
using System.Collections.Generic;
using ColossalFramework;
using UnityEngine;

namespace ThemeDecals
{
	public class ThemeDecals
	{
		public static bool Loaded;
		private static TerrainProperties CachedTerrainProperties;
		private static bool ApplyQueued = true;
		private static readonly Func<TerrainProperties, Texture>[] TerrainTextureGetters =
		{
			tp => tp.m_cliffDiffuse,
			tp => tp.m_grassDiffuse,
			tp => tp.m_oilDiffuse,
			tp => tp.m_oreDiffuse,
			tp => tp.m_sandDiffuse,
			tp => tp.m_gravelDiffuse,
			tp => tp.m_ruinedDiffuse,
			tp => tp.m_pavementDiffuse
		};
		private static readonly Texture[] CachedTerrainTextures = new Texture[TerrainTextureGetters.Length];
		private static readonly HashSet<string> DecalMeshNames = new HashSet<string>(StringComparer.Ordinal)
		{
			"themedecal-cliff",
			"themedecal-grass",
			"themedecal-oil",
			"themedecal-ore",
			"themedecal-sand",
			"themedecal-gravel",
			"themedecal-ruined",
			"themedecal-pavement"
		};

		private static readonly Dictionary<string, Func<TerrainProperties, Texture>> DecalTextureMap = new Dictionary<string, Func<TerrainProperties, Texture>>(StringComparer.Ordinal)
		{
			["themedecal-cliff"] = tp => tp.m_cliffDiffuse,
			["themedecal-grass"] = tp => tp.m_grassDiffuse,
			["themedecal-oil"] = tp => tp.m_oilDiffuse,
			["themedecal-ore"] = tp => tp.m_oreDiffuse,
			["themedecal-sand"] = tp => tp.m_sandDiffuse,
			["themedecal-gravel"] = tp => tp.m_gravelDiffuse,
			["themedecal-ruined"] = tp => tp.m_ruinedDiffuse,
			["themedecal-pavement"] = tp => tp.m_pavementDiffuse
		};

		private static readonly List<PropInfo> DecalPrefabs = new List<PropInfo>();

		internal static void BuildDecalCache()
		{
			DecalPrefabs.Clear();
			for (uint num = 0u; num < PrefabCollection<PropInfo>.LoadedCount(); num++)
			{
				PropInfo loaded = PrefabCollection<PropInfo>.GetLoaded(num);
				if (loaded == null || loaded.m_mesh == null)
				{
					continue;
				}
				if (DecalMeshNames.Contains(loaded.m_mesh.name))
				{
					DecalPrefabs.Add(loaded);
				}
			}
		}

		internal static void ClearCache()
		{
			DecalPrefabs.Clear();
			CachedTerrainProperties = null;
			ApplyQueued = true;
			Array.Clear(CachedTerrainTextures, 0, CachedTerrainTextures.Length);
		}

		internal static void QueueApply()
		{
			ApplyQueued = true;
		}

		private static Texture GetTextureForMeshName(string meshName)
		{
			if (meshName == null || CachedTerrainProperties == null)
			{
				return null;
			}

			if (DecalTextureMap.TryGetValue(meshName, out Func<TerrainProperties, Texture> directGetter))
			{
				return directGetter(CachedTerrainProperties);
			}

			foreach (KeyValuePair<string, Func<TerrainProperties, Texture>> kvp in DecalTextureMap)
			{
				if (meshName.StartsWith(kvp.Key, StringComparison.OrdinalIgnoreCase))
				{
					return kvp.Value(CachedTerrainProperties);
				}
			}

			return null;
		}

		internal static bool NeedsApply()
		{
			if (!Loaded)
			{
				return false;
			}

			if (CachedTerrainProperties == null)
			{
				CachedTerrainProperties = UnityEngine.Object.FindObjectOfType<TerrainProperties>();
			}

			if (CachedTerrainProperties == null)
			{
				return false;
			}

			return ApplyQueued || HasTerrainTextureChanges();
		}

		private static bool HasTerrainTextureChanges()
		{
			for (int i = 0; i < TerrainTextureGetters.Length; i++)
			{
				if (CachedTerrainTextures[i] != TerrainTextureGetters[i](CachedTerrainProperties))
				{
					return true;
				}
			}

			return false;
		}

		private static void CaptureTerrainTextureSnapshot()
		{
			if (CachedTerrainProperties == null)
			{
				return;
			}

			for (int i = 0; i < TerrainTextureGetters.Length; i++)
			{
				CachedTerrainTextures[i] = TerrainTextureGetters[i](CachedTerrainProperties);
			}
		}

		internal static void ApplyTextures()
		{
			if (CachedTerrainProperties == null)
			{
				CachedTerrainProperties = UnityEngine.Object.FindObjectOfType<TerrainProperties>();
			}
			if (CachedTerrainProperties == null)
			{
				return;
			}

			BuildDecalCache();
			if (DecalPrefabs.Count == 0)
			{
				return;
			}

			foreach (PropInfo loaded in DecalPrefabs)
			{
				if (loaded == null || loaded.m_mesh == null || loaded.m_material == null)
				{
					continue;
				}

				Texture terrainTexture = GetTextureForMeshName(loaded.m_mesh.name);
				if (terrainTexture == null)
				{
					continue;
				}

				if (!loaded.m_material.HasProperty("_MainTex"))
				{
					continue;
				}

				try
				{
					// Apply to the material itself (old behavior) and renderer property block for instance safety.
					loaded.m_material.SetTexture("_MainTex", terrainTexture);
					if (loaded.m_lodMaterial != null && loaded.m_lodMaterial.HasProperty("_MainTex"))
					{
						loaded.m_lodMaterial.SetTexture("_MainTex", terrainTexture);
					}

					Renderer renderer = loaded.GetComponent<Renderer>();
					if (renderer != null)
					{
						MaterialPropertyBlock props = new MaterialPropertyBlock();
						renderer.GetPropertyBlock(props);
						props.SetTexture("_MainTex", terrainTexture);
						renderer.SetPropertyBlock(props);
					}

					if (loaded.m_lodMaterialCombined != null && loaded.m_lodMaterialCombined.HasProperty("_MainTex"))
					{
						loaded.m_lodMaterialCombined.SetTexture("_MainTex", terrainTexture);
					}
				}
				catch (Exception ex)
				{
					CODebugBase<LogChannel>.Error(LogChannel.Core, $"ThemeDecals: ApplyTextures material update failure for {loaded.name}: {ex}");
				}
			}

			// apply LOD/render properties once after textures updated
			ApplyProperties();
			CaptureTerrainTextureSnapshot();
			ApplyQueued = false;
		}

		internal static void ApplyProperties()
		{
			if (DecalPrefabs.Count == 0)
			{
				BuildDecalCache();
			}

			foreach (PropInfo loaded in DecalPrefabs)
			{
				if (loaded == null || loaded.m_mesh == null)
				{
					continue;
				}
				if (loaded.m_material == null)
				{
					continue;
				}
				if (!DecalMeshNames.Contains(loaded.m_mesh.name))
				{
					continue;
				}

				loaded.m_lodMaterial = loaded.m_material;
				loaded.m_lodRenderDistance = 18000f;
			}
		}
	}
}

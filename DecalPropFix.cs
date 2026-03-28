using System;
using System.Collections.Generic;
using ColossalFramework;
using ColossalFramework.Plugins;
using ICities;
using UnityEngine;

namespace DecalPropFix
{
    public static class DecalFix
    {
        public static string marker = new Color(12f / 255, 34f / 255, 56f / 255, 1f).ToString();

        public static void Run(LoadMode mode)
        {
            // Disable this fix when Prop Control (Workshop ID 2956854293) is active.
            if (IsModActive(2956854293ul))
            {
                Debug.Log("DecalPropFix: skipped because Prop Control is active.");
                return;
            }

            // Run on all relevant load modes for game + asset editor + scenario.
            if (mode != LoadMode.LoadAsset && mode != LoadMode.NewAsset && mode != LoadMode.LoadGame && mode != LoadMode.NewGame && mode != LoadMode.LoadMap && mode != LoadMode.NewMap)
            {
                Debug.Log($"DecalPropFix: skipped for load mode {mode}.");
                return;
            }

            // Reuse static marker field for consistency.
            string marker = DecalFix.marker;
            int fixedCount = 0;

            for (uint i = 0; i < PrefabCollection<PropInfo>.LoadedCount(); i++)
            {
                var prefab = PrefabCollection<PropInfo>.GetLoaded(i);

                if (prefab == null || !prefab.m_isDecal || prefab.m_material == null) continue;

                var material = prefab.m_material;

                // Need both input colors and output decal values.
                if (!material.HasProperty("_ColorV0") || !material.HasProperty("_ColorV1") || !material.HasProperty("_ColorV2"))
                    continue;

                if (!material.HasProperty("_DecalSize") || !material.HasProperty("_DecalTiling"))
                    continue;

                if (material.GetColor("_ColorV0").ToString() == marker)
                {
                    var color2 = material.GetColor("_ColorV1");
                    var color3 = material.GetColor("_ColorV2");

                    var size = new Vector4(color2.r * 255, color2.g * 255, color2.b * 255, 0);
                    var tiling = new Vector4(color3.r * 255, 0, color3.b * 255, 0);

                    material.SetVector("_DecalSize", size);
                    material.SetVector("_DecalTiling", tiling);

                    if (prefab.m_lodMaterial != null && prefab.m_lodMaterial.HasProperty("_DecalSize") && prefab.m_lodMaterial.HasProperty("_DecalTiling"))
                    {
                        prefab.m_lodMaterial.SetVector("_DecalSize", size);
                        prefab.m_lodMaterial.SetVector("_DecalTiling", tiling);
                    }

                    if (prefab.m_lodMaterialCombined != null && prefab.m_lodMaterialCombined.HasProperty("_DecalSize") && prefab.m_lodMaterialCombined.HasProperty("_DecalTiling"))
                    {
                        prefab.m_lodMaterialCombined.SetVector("_DecalSize", size);
                        prefab.m_lodMaterialCombined.SetVector("_DecalTiling", tiling);
                    }

                    Debug.Log($"DecalPropFix: fixed decal '{prefab.name}' (size={size}, tiling={tiling})");
                    fixedCount++;
                }
            }

            Debug.Log($"DecalPropFix: completed. Fixed decals: {fixedCount}.");
        }

        private static bool IsModActive(ulong workshopId)
        {
            try
            {
                foreach (PluginManager.PluginInfo pluginInfo in Singleton<PluginManager>.instance.GetPluginsInfo())
                {
                    if (pluginInfo != null && pluginInfo.isEnabled && pluginInfo.publishedFileID.AsUInt64 == workshopId)
                    {
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"DecalPropFix: mod detection failed for {workshopId}: {ex}");
                Debug.Log($"DecalPropFix: IsModActive check failed for {workshopId}");
            }
            return false;
        }
    }
}
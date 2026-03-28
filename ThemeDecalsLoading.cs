using ICities;
using DecalPropFix;

namespace ThemeDecals
{
	public class ThemeDecalsLoading : LoadingExtensionBase
	{
		public override void OnLevelLoaded(LoadMode mode)
		{
			base.OnLevelLoaded(mode);
			ThemeDecals.ApplyTextures();
			DecalFix.Run(mode);
			ThemeDecals.Loaded = true;
		}

		public override void OnLevelUnloading()
		{
			base.OnLevelUnloading();
			ThemeDecals.Loaded = false;
			ThemeDecals.ClearCache();
		}
	}
}

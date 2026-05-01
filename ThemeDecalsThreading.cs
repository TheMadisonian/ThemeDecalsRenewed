using ColossalFramework;
using ICities;

namespace ThemeDecals
{
	public class ThemeDecalsThreading : ThreadingExtensionBase
	{
		public override void OnUpdate(float realTimeDelta, float simulationTimeDelta)
		{
			base.OnUpdate(realTimeDelta, simulationTimeDelta);
			if (ThemeDecals.NeedsApply())
			{
				ThemeDecals.ApplyTextures();
			}
		}
	}
}

using ColossalFramework;
using ICities;

namespace ThemeDecals
{
	public class ThemeDecalsThreading : ThreadingExtensionBase
	{
		public override void OnUpdate(float realTimeDelta, float simulationTimeDelta)
		{
			base.OnUpdate(realTimeDelta, simulationTimeDelta);
			// Initialization is now done in LoadingExtension.OnLevelLoaded.
		}
	}
}

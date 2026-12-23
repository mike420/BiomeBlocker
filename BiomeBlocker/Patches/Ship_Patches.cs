using HarmonyLib;

namespace BiomeBlocker;

[HarmonyPatch(typeof(Ship), nameof(Ship.CustomFixedUpdate))]
internal static class Ship_CustomFixedUpdate_Barrier
{
	private static void Postfix(Ship __instance)
	{
		BarrierGuard.HoldShip(__instance);
	}
}

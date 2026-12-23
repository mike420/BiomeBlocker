using HarmonyLib;
using UnityEngine;

namespace BiomeBlocker;

[HarmonyPatch(typeof(Player), nameof(Player.TeleportTo))]
internal static class Player_TeleportTo_Barrier
{
	private static bool Prefix(Player __instance, Vector3 pos, ref bool __result)
	{
		if (__instance != Player.m_localPlayer || !BarrierGuard.RefusesTeleport(__instance, pos))
		{
			return true;
		}
		__result = false;
		return false;
	}
}

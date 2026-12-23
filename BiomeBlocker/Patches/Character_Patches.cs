using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace BiomeBlocker;

[HarmonyPatch(typeof(Character), nameof(Character.CustomFixedUpdate))]
internal static class Character_CustomFixedUpdate_Barrier
{
	private static void Postfix(Character __instance)
	{
		Player player = Player.m_localPlayer;
		if (player == null)
		{
			return;
		}
		if (__instance == player)
		{
			BarrierGuard.HoldPlayer(player);
		}
		else if (BarrierGuard.MountOf(player) == __instance && __instance.IsOwner())
		{
			BarrierGuard.HoldMount(player, __instance);
		}
	}
}

// Walking, swimming and flying push the body; the barrier has its say in that push
[HarmonyPatch]
internal static class Character_Move_Barrier
{
	private static IEnumerable<MethodBase> TargetMethods()
	{
		yield return AccessTools.Method(typeof(Character), nameof(Character.UpdateWalking));
		yield return AccessTools.Method(typeof(Character), nameof(Character.UpdateSwimming));
		yield return AccessTools.Method(typeof(Character), nameof(Character.UpdateFlying));
	}

	private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, MethodBase original)
	{
		MethodInfo addForce = AccessTools.Method(typeof(Rigidbody), nameof(Rigidbody.AddForce), new[] { typeof(Vector3), typeof(ForceMode) });
		MethodInfo push = AccessTools.Method(typeof(BarrierGuard), nameof(BarrierGuard.Push));
		bool found = false;
		foreach (CodeInstruction instruction in instructions)
		{
			if (instruction.Calls(addForce))
			{
				found = true;
				instruction.opcode = System.Reflection.Emit.OpCodes.Call;
				instruction.operand = push;
			}
			yield return instruction;
		}
		if (!found)
		{
			Jotunn.Logger.LogWarning($"Character.{original.Name} has changed: the barrier may not stop you smoothly there.");
		}
	}
}

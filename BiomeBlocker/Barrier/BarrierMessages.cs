using UnityEngine;

namespace BiomeBlocker;

// What the barrier says in the middle of the screen
internal static class BarrierMessages
{
	private const float Interval = 2.5f;

	private static float s_next;

	/// <summary>The barrier stopped you at the edge of this biome.</summary>
	public static void Blocked(Heightmap.Biome biome)
	{
		string boss = LockRules.BossFor(biome);
		Show(boss != null ? Translations.T("bb_sealed", BiomeName(biome), Localize(boss)) : Translations.T("bb_sealed_noboss", BiomeName(biome)));
	}

	/// <summary>The barrier moved you out of this biome.</summary>
	public static void MovedOut(Heightmap.Biome biome)
	{
		s_next = 0f;
		Show(Translations.T("bb_moved_out", BiomeName(biome)));
	}

	private static void Show(string text)
	{
		if (!MainConfig.showMessages.Value || Time.time < s_next || MessageHud.instance == null)
		{
			return;
		}
		s_next = Time.time + Interval;
		MessageHud.instance.ShowMessage(MessageHud.MessageType.Center, text, log: false);
	}

	private static string BiomeName(Heightmap.Biome biome) => Localize(BiomeSector.GetBiomeName(biome));

	private static string Localize(string token) => Localization.instance != null ? Localization.instance.Localize(token) : token;
}

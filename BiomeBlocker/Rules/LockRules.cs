using BiomeLockAPI;
using UnityEngine;

namespace BiomeBlocker;

/// <summary>
/// Which biomes are sealed for the local player, and which boss opens each. With BiomeLock installed it decides (its list of
/// biomes, private keys and admin bypass); without it, the boss order below and the "Rules Without BiomeLock" settings do.
/// </summary>
internal static class LockRules
{
	// The biomes in the order they open: each needs the boss of the one before it, and the first needs Eikthyr
	private static readonly Heightmap.Biome[] Order =
	{
		Heightmap.Biome.BlackForest, Heightmap.Biome.Swamp, Heightmap.Biome.Mountain, Heightmap.Biome.Plains,
		Heightmap.Biome.Mistlands, Heightmap.Biome.AshLands, Heightmap.Biome.DeepNorth
	};

	// For each of those: the key its boss leaves, and the boss's name in the game's translations
	private static readonly (string Key, string Name)[] Bosses =
	{
		("defeated_eikthyr", "$enemy_eikthyr"), ("defeated_gdking", "$enemy_gdking"), ("defeated_bonemass", "$enemy_bonemass"), ("defeated_dragon", "$enemy_dragon"),
		("defeated_goblinking", "$enemy_goblinking"), ("defeated_queen", "$enemy_seekerqueen"), ("defeated_fader", "$enemy_fader")
	};

	private const float CheckInterval = 0.5f;

	private static Heightmap.Biome s_sealed;
	private static float s_nextCheck;

	/// <summary>Goes up whenever the sealed biomes, or what counts as sealed in them, may have changed.</summary>
	public static int Revision { get; private set; }

	/// <summary>The biomes sealed for the local player (none while there is no player).</summary>
	public static Heightmap.Biome Sealed
	{
		get
		{
			// Looked at again now and then too: a world key, a server setting or admin rights can change without an event
			if (Time.unscaledTime >= s_nextCheck)
			{
				s_nextCheck = Time.unscaledTime + CheckInterval;
				Heightmap.Biome now = Find();
				if (now != s_sealed)
				{
					s_sealed = now;
					Revision++;
				}
			}
			return s_sealed;
		}
	}

	public static void Invalidate()
	{
		s_nextCheck = 0f;
		Revision++;
	}

	/// <summary>The name (a translation token) of the boss that opens the biome, or null.</summary>
	public static string BossFor(Heightmap.Biome biome)
	{
		// (Only BiomeLock can seal the Ocean, and it opens with the Black Forest)
		int index = System.Array.IndexOf(Order, biome == Heightmap.Biome.Ocean ? Heightmap.Biome.BlackForest : biome);
		if (!API.IsLoaded)
		{
			index -= MainConfig.biomesAhead.Value;
		}
		return index >= 0 ? Bosses[index].Name : null;
	}

	private static Heightmap.Biome Find()
	{
		Player player = Player.m_localPlayer;
		if (player == null || ZNet.instance == null || ZoneSystem.instance == null || !MainConfig.modEnabled.Value)
		{
			return Heightmap.Biome.None;
		}
		Heightmap.Biome found = Heightmap.Biome.None;
		if (API.IsLoaded)
		{
			if (!API.IsReady)
			{
				return Heightmap.Biome.None;
			}
			foreach (Heightmap.Biome biome in Order)
			{
				if (API.IsBiomeLocked(biome))
				{
					found |= biome;
				}
			}
			return API.IsBiomeLocked(Heightmap.Biome.Ocean) ? found | Heightmap.Biome.Ocean : found;
		}
		if (MainConfig.adminBypass.Value && ZNet.instance.LocalPlayerIsAdminOrHost())
		{
			return Heightmap.Biome.None;
		}
		for (int i = MainConfig.biomesAhead.Value; i < Order.Length; i++)
		{
			if (!Defeated(player, Bosses[i - MainConfig.biomesAhead.Value].Key))
			{
				found |= Order[i];
			}
		}
		return found;
	}

	private static bool Defeated(Player player, string key)
	{
		UnlockMode mode = MainConfig.unlockMode.Value;
		return mode != UnlockMode.Personal && ZoneSystem.instance.GetGlobalKey(key)
			|| mode != UnlockMode.World && player.HaveUniqueKey(key);
	}
}

using BepInEx.Configuration;
using Jotunn.Extensions;
using UnityEngine;

namespace BiomeBlocker;

// Which boss kills open a biome, when BiomeLock isn't there to say
internal enum UnlockMode
{
	Either,
	World,
	Personal
}

internal enum HitSound
{
	Ward,
	Shield,
	Off
}

internal static class MainConfig
{
	public static ConfigEntry<bool> modEnabled;
	public static ConfigEntry<bool> deepWaterOpen;

	public static ConfigEntry<UnlockMode> unlockMode;
	public static ConfigEntry<int> biomesAhead;
	public static ConfigEntry<bool> adminBypass;

	public static ConfigEntry<bool> showWall;
	public static ConfigEntry<float> viewDistance;
	public static ConfigEntry<float> wallHeight;
	public static ConfigEntry<Color> wallColor;
	public static ConfigEntry<float> wallBrightness;
	public static ConfigEntry<float> wallScrollSpeed;
	public static ConfigEntry<float> hitDistortion;

	public static ConfigEntry<bool> showOnMap;
	public static ConfigEntry<bool> showOnMinimap;
	public static ConfigEntry<bool> showUnexplored;
	public static ConfigEntry<Color> sealedColor;
	public static ConfigEntry<Color> lineColor;

	public static ConfigEntry<bool> showMessages;

	public static ConfigEntry<HitSound> hitSound;
	public static ConfigEntry<bool> hum;
	public static ConfigEntry<float> humVolume;

	public static void InitConfigs(ConfigFile config)
	{
		modEnabled = config.BindConfigInOrder("General Settings", "Enable Plugin", defaultValue: true, "Put a barrier around every biome you haven't unlocked yet.", synced: true, sectionOrder: true, settingOrder: true);
		deepWaterOpen = config.BindConfigInOrder("General Settings", "Deep Water Stays Open", defaultValue: true, "Deep water next to a sealed biome is never sealed, so you can sail past, but not land. The Ocean itself is only sealed if you add it to BiomeLock's list of blocked biomes.", synced: true, sectionOrder: true, settingOrder: true);

		unlockMode = config.BindConfigInOrder("Rules Without BiomeLock", "Unlock Mode", defaultValue: UnlockMode.Either, "Only used when BiomeLock is not installed.\nWorld: a boss killed in this world opens the biome for everyone. Personal: your character must have been there for the kill. Either: one of the two is enough.", synced: true, sectionOrder: true, settingOrder: true);
		biomesAhead = config.BindConfigInOrder("Rules Without BiomeLock", "Biomes Ahead", defaultValue: 0, "Only used when BiomeLock is not installed.\nHow many biomes past your progress stay open. 0: the Black Forest needs Eikthyr, the Swamp needs The Elder, and so on. 1: killing Eikthyr opens the Swamp too.", synced: true, sectionOrder: true, settingOrder: true, acceptableValues: new AcceptableValueRange<int>(0, 3));
		adminBypass = config.BindConfigInOrder("Rules Without BiomeLock", "Admin Bypass", defaultValue: false, "Only used when BiomeLock is not installed (it has its own).\nAdmins, and the host of a game, walk through the barrier.", synced: true, sectionOrder: true, settingOrder: true);

		showWall = config.BindConfigInOrder("Wall", "Show Wall", defaultValue: true, "Draw the force field. Off: it still stops you, but you can't see it. Local setting.", synced: false, sectionOrder: true, settingOrder: true);
		viewDistance = config.BindConfigInOrder("Wall", "View Distance", defaultValue: 24f, "How close you have to be (metres) before the wall starts to show. Local setting.", synced: false, sectionOrder: true, settingOrder: true, acceptableValues: new AcceptableValueRange<float>(8f, 60f));
		wallHeight = config.BindConfigInOrder("Wall", "Height", defaultValue: 14f, "How high the wall is drawn (metres). It stops you at any height. Local setting.", synced: false, sectionOrder: true, settingOrder: true, acceptableValues: new AcceptableValueRange<float>(4f, 40f));
		wallColor = config.BindConfigInOrder("Wall", "Color", defaultValue: new Color(0f, 0.4f, 0.8f, 1f), "Color of the wall. Local setting.", synced: false, sectionOrder: true, settingOrder: true);
		wallBrightness = config.BindConfigInOrder("Wall", "Brightness", defaultValue: 0.5f, "How bright the wall glows. Local setting.", synced: false, sectionOrder: true, settingOrder: true, acceptableValues: new AcceptableValueRange<float>(0.05f, 2f));
		wallScrollSpeed = config.BindConfigInOrder("Wall", "Scroll Speed", defaultValue: 0.5f, "How fast the hexagons move up the wall (metres per second). 0 keeps them still. Local setting.", synced: false, sectionOrder: true, settingOrder: true, acceptableValues: new AcceptableValueRange<float>(0f, 5f));
		hitDistortion = config.BindConfigInOrder("Wall", "Hit Distortion", defaultValue: 1f, "How strongly the wall ripples, bending the view through it, where a player, creature or ship hits it. 0 turns it off. Local setting.", synced: false, sectionOrder: true, settingOrder: true, acceptableValues: new AcceptableValueRange<float>(0f, 2f));

		showOnMap = config.BindConfigInOrder("Map", "Show On Map", defaultValue: true, "Mark sealed biomes on the large map. Local setting.", synced: false, sectionOrder: true, settingOrder: true);
		showOnMinimap = config.BindConfigInOrder("Map", "Show On Minimap", defaultValue: true, "Mark sealed biomes on the minimap. Local setting.", synced: false, sectionOrder: true, settingOrder: true);
		showUnexplored = config.BindConfigInOrder("Map", "Show Unexplored", defaultValue: false, "Mark sealed biomes where the map is not explored yet too. This gives away where they are.", synced: true, sectionOrder: true, settingOrder: true);
		sealedColor = config.BindConfigInOrder("Map", "Sealed Color", defaultValue: new Color(0.85f, 0.1f, 0.1f, 0.35f), "Color of sealed biomes on the map. Local setting.", synced: false, sectionOrder: true, settingOrder: true);
		lineColor = config.BindConfigInOrder("Map", "Barrier Color", defaultValue: new Color(0.2f, 0.7f, 1f, 0.95f), "Color of the barrier's line on the map. Local setting.", synced: false, sectionOrder: true, settingOrder: true);

		showMessages = config.BindConfigInOrder("Messages", "Show Messages", defaultValue: true, "Say which boss to defeat when the barrier stops you. Local setting.", synced: false, sectionOrder: true, settingOrder: true);

		hitSound = config.BindConfigInOrder("Sounds", "Hit Sound", defaultValue: HitSound.Ward, "Sound when the barrier stops you. Ward: the zap of a ward. Shield: a hit on a shield generator's dome. Local setting.", synced: false, sectionOrder: true, settingOrder: true);
		hum = config.BindConfigInOrder("Sounds", "Hum", defaultValue: true, "The wall hums with electricity when you are near it. Local setting.", synced: false, sectionOrder: true, settingOrder: true);
		humVolume = config.BindConfigInOrder("Sounds", "Hum Volume", defaultValue: 20f, "Volume (percent) of the hum; the game's own sound effects volume applies on top. Local setting.", synced: false, sectionOrder: true, settingOrder: true, acceptableValues: new AcceptableValueRange<float>(0f, 100f));

		// Decimal settings rounded (and kept in range) whichever editor sets them
		MagicMike.ModSettings.ConfigRounding.RoundAll(config);
	}
}

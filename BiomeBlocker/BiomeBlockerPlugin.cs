using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using BiomeLockAPI;
using HarmonyLib;
using Jotunn.Utils;
using UnityEngine;
using UnityEngine.Rendering;

namespace BiomeBlocker;

[BepInPlugin(PluginGUID, PluginName, PluginVersion)]
[BepInDependency("com.jotunn.jotunn", BepInDependency.DependencyFlags.HardDependency)]
// Loaded first when it is installed, so its API is there to ask (see LockRules)
[BepInDependency("radamanto.BiomeLock", BepInDependency.DependencyFlags.SoftDependency)]
// The mod this one was made after: both would hold the player at the same borders
[BepInIncompatibility("YouDied.BiomeBarrier")]
[NetworkCompatibility(CompatibilityLevel.EveryoneMustHaveMod, VersionStrictness.Minor)]
public class BiomeBlockerPlugin : BaseUnityPlugin
{
	public const string PluginName = "BiomeBlocker";
	public const string PluginVersion = "1.0.0";
	public const string PluginAuthor = "MagicMike";
	internal const string PluginGUID = "MagicMike.BiomeBlocker";
	internal const string PluginCopy = "Copyright © MagicMike 2026";
	public const string PluginLink = "https://discord.gg/mnr36G6J4x";

	internal static ConfigFileWatcher ConfigFileWatcher;

	private Harmony harmony;
	private GameObject barrier;

	public void Awake()
	{
		ConfigFileWatcher = new ConfigFileWatcher(Config, 1000L);
		Config.SaveOnConfigSet = false;
		MainConfig.InitConfigs(Config);

		MagicMike.ModSettings.ModSettings.Init(this);

		Config.Save();
		// Saved on every change from here on, so a setting changed in any config editor (Configuration Manager, ...) is kept
		Config.SaveOnConfigSet = true;

		// Nothing to show on a dedicated server (it has no graphics device); it only sends its settings to the players
		if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null)
		{
			return;
		}

		Translations.Load(this);
		BarrierAssets.Load();

		barrier = new GameObject(PluginName);
		DontDestroyOnLoad(barrier);
		barrier.AddComponent<BarrierWall>();
		barrier.AddComponent<BarrierSounds>();
		barrier.AddComponent<MapOverlay>();

		harmony = Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly(), PluginGUID);
	}

	public void Start()
	{
		Config.SettingChanged += OnSettingChanged;
		API.OnPrivateKeyAdded += OnKeyChanged;
		API.OnPrivateKeyRemoved += OnKeyChanged;
		API.OnPrivateKeysReset += LockRules.Invalidate;
		API.OnPrivateKeysLoaded += LockRules.Invalidate;
		Jotunn.Logger.LogInfo(API.IsLoaded ? "BiomeLock found: it decides which biomes are sealed." : "BiomeLock not found: using this mod's own rules.");
	}

	public void Update()
	{
		Translations.Tick();
	}

	private void OnDestroy()
	{
		Config.SettingChanged -= OnSettingChanged;
		API.OnPrivateKeyAdded -= OnKeyChanged;
		API.OnPrivateKeyRemoved -= OnKeyChanged;
		API.OnPrivateKeysReset -= LockRules.Invalidate;
		API.OnPrivateKeysLoaded -= LockRules.Invalidate;
		Translations.Unload();
		if (barrier != null)
		{
			Destroy(barrier);
		}
		harmony?.UnpatchSelf();
	}

	private static void OnSettingChanged(object sender, SettingChangedEventArgs args)
	{
		// Colors are read as they are drawn, and change every frame while one is dragged in the color picker
		if (args.ChangedSetting.SettingType != typeof(Color))
		{
			LockRules.Invalidate();
		}
	}

	private static void OnKeyChanged(string key) => LockRules.Invalidate();
}

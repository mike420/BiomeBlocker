using System;
using System.IO;
using System.Reflection;
using UnityEngine;

namespace BiomeBlocker;

// The materials of the wall, its ripples and the map, and the wall's sound, from the asset bundle built into the mod
internal static class BarrierAssets
{
	private const string BundleName = "biomeblocker";

	public static Material Wall { get; private set; }

	public static Material Ripple { get; private set; }

	public static Material Map { get; private set; }

	public static AudioClip Hum { get; private set; }

	public static void Load()
	{
		Assembly assembly = Assembly.GetExecutingAssembly();
		string resource = Array.Find(assembly.GetManifestResourceNames(), name => name.EndsWith("." + BundleName, StringComparison.Ordinal));
		AssetBundle bundle = null;
		if (resource != null)
		{
			using (Stream stream = assembly.GetManifestResourceStream(resource))
			using (MemoryStream memory = new MemoryStream())
			{
				stream.CopyTo(memory);
				bundle = AssetBundle.LoadFromMemory(memory.ToArray());
			}
		}
		if (bundle == null)
		{
			Jotunn.Logger.LogError("Failed to load asset bundle with name: " + BundleName);
			return;
		}
		Wall = LoadMaterial(bundle, "BiomeBlockerBarrier");
		Ripple = LoadMaterial(bundle, "BiomeBlockerRipple");
		Map = LoadMaterial(bundle, "BiomeBlockerMap");
		Hum = bundle.LoadAsset<AudioClip>("mixkit-electricity-intense-hum-2138");
		if (Hum == null)
		{
			Jotunn.Logger.LogWarning("The hum is missing from the asset bundle.");
		}
		bundle.Unload(unloadAllLoadedObjects: false);
	}

	// Null when it can't be drawn here: the barrier still works, without that part of its looks
	private static Material LoadMaterial(AssetBundle bundle, string name)
	{
		Material material = bundle.LoadAsset<Material>(name);
		if (material == null || material.shader == null || !material.shader.isSupported)
		{
			Jotunn.Logger.LogWarning(name + (material == null ? " is missing from the asset bundle." : " can't be drawn on this graphics device."));
			return null;
		}
		return material;
	}
}

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

namespace BiomeBlocker;

/// <summary>The barrier's sounds: the game's own zap of a ward (or a hit on a shield generator's dome), and the mod's own electric hum.</summary>
internal class BarrierSounds : MonoBehaviour
{
	private const float HitInterval = 1.2f;
	private const float HitLifetime = 6f;
	private const float HumFade = 0.8f;

	// Below 1 is deeper (and slower): 0.7 is about six semitones down
	private const float HumPitch = 0.7f;

	private static readonly List<GameObject> s_wardHit = new List<GameObject>();
	private static readonly List<GameObject> s_shieldHit = new List<GameObject>();

	// Whose prefabs the sounds were taken from (a new one for every world joined)
	private static ZNetScene s_from;
	// The mixer group of the shield generator's own hum, so the game's sound effects volume applies
	private static AudioMixerGroup s_humGroup;
	private static float s_nextHit;

	private AudioSource _hum;

	public static void PlayHit(Vector3 position)
	{
		HitSound sound = MainConfig.hitSound.Value;
		if (sound == HitSound.Off || Time.time < s_nextHit)
		{
			return;
		}
		s_nextHit = Time.time + HitInterval;
		FindSounds();
		// Only for the player who hit it, not sent to the others
		bool wasDisabled = ZNetView.m_forceDisableInit;
		ZNetView.m_forceDisableInit = true;
		try
		{
			foreach (GameObject prefab in sound == HitSound.Ward ? s_wardHit : s_shieldHit)
			{
				Destroy(Instantiate(prefab, position, Quaternion.identity), HitLifetime);
			}
		}
		finally
		{
			ZNetView.m_forceDisableInit = wasDisabled;
		}
	}

	private void Update()
	{
		float volume = 0f;
		BarrierWall wall = BarrierWall.Instance;
		if (MainConfig.hum.Value && wall != null && wall.IsNear)
		{
			FindSounds();
			if (_hum == null && s_from != null && BarrierAssets.Hum != null)
			{
				_hum = MakeHum();
			}
			volume = Mathf.Clamp01(1f - wall.NearestDistance / MainConfig.viewDistance.Value) * MainConfig.humVolume.Value / 100f;
		}
		if (_hum == null)
		{
			return;
		}
		if (volume > 0f)
		{
			_hum.transform.position = wall.Nearest;
		}
		_hum.volume = Mathf.MoveTowards(_hum.volume, volume, HumFade * Time.deltaTime);
		if (_hum.volume > 0f != _hum.isPlaying)
		{
			if (_hum.isPlaying)
			{
				_hum.Stop();
			}
			else
			{
				_hum.Play();
			}
		}
	}

	private AudioSource MakeHum()
	{
		GameObject source = new GameObject("BiomeBlocker Hum");
		source.transform.SetParent(transform);
		AudioSource hum = source.AddComponent<AudioSource>();
		hum.clip = BarrierAssets.Hum;
		hum.outputAudioMixerGroup = s_humGroup;
		hum.pitch = HumPitch;
		hum.loop = true;
		hum.playOnAwake = false;
		hum.volume = 0f;
		hum.spatialBlend = 1f;
		hum.dopplerLevel = 0f;
		// Loud enough to hear from where the wall starts to show; how near it is, is in the volume already
		hum.rolloffMode = AudioRolloffMode.Linear;
		hum.minDistance = 10f;
		hum.maxDistance = 80f;
		return hum;
	}

	private static void FindSounds()
	{
		if (ZNetScene.instance == null || s_from == ZNetScene.instance)
		{
			return;
		}
		s_from = ZNetScene.instance;
		s_wardHit.Clear();
		s_shieldHit.Clear();
		PrivateArea ward = null;
		ShieldGenerator shield = null;
		foreach (GameObject prefab in s_from.m_prefabs)
		{
			if (prefab == null)
			{
				continue;
			}
			ward = ward != null ? ward : prefab.GetComponent<PrivateArea>();
			shield = shield != null ? shield : prefab.GetComponent<ShieldGenerator>();
		}
		if (ward != null)
		{
			AddSounds(ward.m_flashEffect, s_wardHit);
		}
		if (shield != null)
		{
			AddSounds(shield.m_shieldHitEffects, s_shieldHit);
			foreach (AudioSource source in shield.GetComponentsInChildren<AudioSource>(includeInactive: true))
			{
				if (source.loop && source.outputAudioMixerGroup != null)
				{
					s_humGroup = source.outputAudioMixerGroup;
					break;
				}
			}
		}
		Jotunn.Logger.LogDebug($"Sounds found: {s_wardHit.Count} ward, {s_shieldHit.Count} shield, hum group {(s_humGroup != null ? s_humGroup.name : "none")}.");
	}

	// Only the effect's sounds: the ward's flash would light up the ward, which isn't here
	private static void AddSounds(EffectList effect, List<GameObject> sounds)
	{
		if (effect?.m_effectPrefabs == null)
		{
			return;
		}
		foreach (EffectList.EffectData data in effect.m_effectPrefabs)
		{
			if (data != null && data.m_enabled && data.m_prefab != null && data.m_prefab.GetComponentInChildren<AudioSource>(includeInactive: true) != null)
			{
				sounds.Add(data.m_prefab);
			}
		}
	}
}

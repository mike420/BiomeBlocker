using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace BiomeBlocker;

/// <summary>
/// The rings that spread over the wall, bending the view through it, from where something hit it. The guard reports what it
/// stops (the player, their mount and ship); everything else nearby (tames, creatures, other players and their ships) is not
/// stopped by this player's barrier, and is watched for here as it touches the wall.
/// </summary>
internal class BarrierRipples : MonoBehaviour
{
	// As many as the shader has room for
	private const int MaxHits = 8;

	private const float Lifetime = 1.3f;

	// Something held against the wall starts another ring this often
	private const float RepeatInterval = 0.45f;

	private const float WatchInterval = 0.1f;

	// This fast, or faster, is a hit at full strength
	private const float FullSpeed = 5f;

	private static readonly int s_color = Shader.PropertyToID("_Color");
	private static readonly int s_strength = Shader.PropertyToID("_Strength");
	private static readonly int s_hits = Shader.PropertyToID("_Hits");
	private static readonly int s_states = Shader.PropertyToID("_HitStates");

	private static BarrierRipples s_instance;

	// Where, and how far the ring gets (w)
	private readonly Vector4[] _hits = new Vector4[MaxHits];
	private readonly float[] _strengths = new float[MaxHits];
	private readonly float[] _started = new float[MaxHits];
	private readonly Vector4[] _states = new Vector4[MaxHits];

	// What was touching the wall when last looked at
	private HashSet<Object> _touching = new HashSet<Object>();
	private HashSet<Object> _touchingNow = new HashSet<Object>();

	private Material _material;
	private MeshRenderer _renderer;
	private float _nextWatch;

	private static bool IsShown => MainConfig.showWall.Value && MainConfig.hitDistortion.Value > 0f && BarrierWall.Instance != null && BarrierWall.Instance.IsNear;

	/// <summary>Draws the rings over the wall with this mesh.</summary>
	public void Init(Mesh wall)
	{
		if (BarrierAssets.Ripple == null)
		{
			return;
		}
		s_instance = this;
		GameObject ripples = new GameObject("BiomeBlocker Ripples");
		ripples.transform.SetParent(transform);
		ripples.AddComponent<MeshFilter>().sharedMesh = wall;
		_material = new Material(BarrierAssets.Ripple);
		_renderer = ripples.AddComponent<MeshRenderer>();
		_renderer.sharedMaterial = _material;
		_renderer.shadowCastingMode = ShadowCastingMode.Off;
		_renderer.receiveShadows = false;
		_renderer.enabled = false;
		for (int i = 0; i < MaxHits; i++)
		{
			_started[i] = float.MinValue;
		}
	}

	private void OnDestroy()
	{
		Destroy(_material);
		s_instance = null;
	}

	/// <summary>Something this big (its radius) hit the wall here, this fast.</summary>
	public static void Hit(Vector3 at, float radius, float speed)
	{
		if (s_instance != null && IsShown)
		{
			s_instance.Add(at, 2.5f + radius, Mathf.Clamp(speed / FullSpeed, 0.5f, 1f));
		}
	}

	private void Add(Vector3 at, float reach, float strength)
	{
		int oldest = 0;
		for (int i = 0; i < MaxHits; i++)
		{
			// (Being held against the wall is a hit in every physics step)
			if (Time.time - _started[i] < RepeatInterval && Vector3.Distance(at, _hits[i]) < reach * 0.5f)
			{
				return;
			}
			if (_started[i] < _started[oldest])
			{
				oldest = i;
			}
		}
		_hits[oldest] = new Vector4(at.x, at.y, at.z, reach);
		_strengths[oldest] = strength;
		_started[oldest] = Time.time;
	}

	private void LateUpdate()
	{
		if (_renderer == null)
		{
			return;
		}
		if (!IsShown)
		{
			_renderer.enabled = false;
			_touching.Clear();
			return;
		}
		if (Time.time >= _nextWatch)
		{
			_nextWatch = Time.time + WatchInterval;
			Watch();
		}

		bool any = false;
		for (int i = 0; i < MaxHits; i++)
		{
			float age = (Time.time - _started[i]) / Lifetime;
			bool live = age < 1f;
			_states[i] = live ? new Vector4(age, _strengths[i]) : Vector4.zero;
			any |= live;
		}
		_renderer.enabled = any;
		if (any)
		{
			_material.SetColor(s_color, MainConfig.wallColor.Value);
			_material.SetFloat(s_strength, MainConfig.hitDistortion.Value);
			_material.SetVectorArray(s_hits, _hits);
			_material.SetVectorArray(s_states, _states);
		}
	}

	private void Watch()
	{
		Player player = Player.m_localPlayer;
		if (player == null)
		{
			return;
		}
		Character mount = BarrierGuard.MountOf(player);
		_touchingNow.Clear();
		foreach (Character character in Character.GetAllCharacters())
		{
			if (character != null && character != player && character != mount && !character.IsDead())
			{
				Watch(character, character.transform.position, character.GetCenterPoint().y, Mathf.Clamp(character.GetRadius() + 0.2f, 0.5f, 3f), character.GetVelocity());
			}
		}
		foreach (IMonoUpdater updater in Ship.Instances)
		{
			if (updater is Ship ship && ship != null && ship.m_body != null)
			{
				Vector3 position = ship.transform.position;
				Watch(ship, position, position.y + 1f, BarrierGuard.ShipRadius, ship.m_body.linearVelocity);
			}
		}
		(_touching, _touchingNow) = (_touchingNow, _touching);
	}

	// A ring when it comes to touch the wall, from either side; the next one once it has been clear of it
	private void Watch(Object what, Vector3 position, float height, float radius, Vector3 velocity)
	{
		bool wasTouching = _touching.Contains(what);
		if (Character.InInterior(position) || !SealedCells.FindWall(position, wasTouching ? radius * 1.3f : radius, out Vector3 at))
		{
			return;
		}
		_touchingNow.Add(what);
		if (!wasTouching)
		{
			at.y = height;
			Hit(at, radius, velocity.magnitude);
		}
	}
}

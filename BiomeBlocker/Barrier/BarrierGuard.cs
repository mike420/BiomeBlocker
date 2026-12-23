using UnityEngine;

namespace BiomeBlocker;

/// <summary>
/// Keeps the local player, the mount they ride and the ship they steer out of sealed biomes. Each is stopped just before the
/// edge, sliding along it; one that gets in anyway (knocked back, a lag spike) is put back where it last was outside.
/// </summary>
internal static class BarrierGuard
{
	private const float PlayerRadius = 0.6f;
	private const float MountRadius = 1.5f;
	internal const float ShipRadius = 8f;

	// Slower than this into the wall is leaning on it: no zap, no message
	private const float HitSpeed = 0.5f;

	// Farther than this from the last place outside, something other than walking brought them in
	private const float PutBackDistance = 60f;

	private const float ShipPushSpeed = 4f;

	// The last place outside the barrier, of whichever of each there was last
	private sealed class LastOutside
	{
		private Object _of;
		private Vector3 _place;

		public void Set(Object of, Vector3 place)
		{
			_of = of;
			_place = place;
		}

		public void Forget() => _of = null;

		public bool TryGet(Object of, Vector3 near, out Vector3 place)
		{
			place = _place;
			// (It can have been sealed since: a boss's key taken away, a setting changed)
			return _of != null && _of == of && Vector3.Distance(near, _place) < PutBackDistance && !SealedCells.IsSealed(_place);
		}
	}

	private static readonly LastOutside s_player = new LastOutside();
	private static readonly LastOutside s_mount = new LastOutside();
	private static readonly LastOutside s_ship = new LastOutside();

	private static float s_nextMoveOut;

	/// <summary>Whether the barrier leaves this player alone for now: nothing is sealed, or they are not walking the world.</summary>
	public static bool Ignores(Player player)
	{
		return !SealedCells.Any || player.IsDead() || player.IsTeleporting() || player.InDebugFlyMode() || player.InIntro() || player.InInterior();
	}

	public static void HoldPlayer(Player player)
	{
		if (Ignores(player))
		{
			s_player.Forget();
			return;
		}
		// (The mount is held instead)
		if (player.IsRiding())
		{
			s_player.Forget();
			return;
		}
		Vector3 position = player.transform.position;
		bool inside = SealedCells.IsSealed(position);
		// Anywhere aboard a ship, also in mid-jump: the ship is held, and someone else's may pass where you can't
		if (player.InNumShipVolumes > 0 || player.IsAttachedToShip())
		{
			if (!inside)
			{
				s_player.Set(player, position);
			}
			return;
		}
		if (inside)
		{
			if (s_player.TryGet(player, position, out Vector3 outside))
			{
				Heightmap.Biome biome = SealedCells.BiomeAt(position);
				// (A chair or bed just past the edge can be reached from outside, and would hold them there)
				player.AttachStop();
				Place(player, outside);
				BarrierMessages.Blocked(biome);
				Struck(position, PlayerRadius, player.GetVelocity().magnitude);
			}
			else if (Time.time >= s_nextMoveOut)
			{
				s_nextMoveOut = Time.time + 1f;
				MoveOut(player, position);
			}
			return;
		}
		s_player.Set(player, position);
		Hold(player.m_body, position, PlayerRadius);
	}

	public static void HoldMount(Player rider, Character mount)
	{
		Vector3 position = mount.transform.position;
		if (Ignores(rider))
		{
			s_mount.Forget();
			return;
		}
		if (!SealedCells.IsSealed(position))
		{
			s_mount.Set(mount, position);
			Hold(mount.m_body, position, MountRadius);
		}
		else if (s_mount.TryGet(mount, position, out Vector3 outside))
		{
			Heightmap.Biome biome = SealedCells.BiomeAt(position);
			Place(mount, outside);
			BarrierMessages.Blocked(biome);
			Struck(position, MountRadius, mount.GetVelocity().magnitude);
		}
		else
		{
			// Ridden from inside: off it, and then the barrier moves the rider out
			rider.StopDoodadControl();
			rider.AttachStop();
		}
	}

	public static void HoldShip(Ship ship)
	{
		Player player = Player.m_localPlayer;
		if (player == null || !SealedCells.Any || !ship.IsOwner() || !ship.IsPlayerInBoat(player) || player.InDebugFlyMode())
		{
			return;
		}
		Vector3 position = ship.transform.position;
		if (!SealedCells.IsSealed(position))
		{
			s_ship.Set(ship, position);
			Hold(ship.m_body, position, ShipRadius);
			return;
		}
		// Pushed rather than put back: it is heavy, and there are people on it
		if (s_ship.TryGet(ship, position, out Vector3 outside) || SealedCells.FindOpen(position, out outside))
		{
			Vector3 way = outside - position;
			way.y = 0f;
			way = way.normalized * ShipPushSpeed;
			ship.m_body.linearVelocity = new Vector3(way.x, ship.m_body.linearVelocity.y, way.z);
		}
		BarrierMessages.Blocked(SealedCells.BiomeAt(position));
	}

	/// <summary>Whether the barrier refuses to let the local player teleport there; says so if it does.</summary>
	public static bool RefusesTeleport(Player player, Vector3 target)
	{
		// Out of a dungeon is always allowed, or a player who logged in inside one could never leave (the barrier then moves them on)
		if (Ignores(player) || !SealedCells.IsSealed(target))
		{
			return false;
		}
		BarrierMessages.Blocked(SealedCells.BiomeAt(target));
		BarrierSounds.PlayHit(player.transform.position + Vector3.up);
		return true;
	}

	/// <summary>
	/// What the game's own movement calls instead of the body's AddForce (see Character_Move_Barrier). That push only counts
	/// from the next physics step on, so stopping the body afterwards would come too late: the part of it that leads into the
	/// wall is taken out here.
	/// </summary>
	public static void Push(Rigidbody body, Vector3 change, ForceMode mode)
	{
		float radius = mode == ForceMode.VelocityChange ? HeldRadius(body) : 0f;
		if (radius > 0f)
		{
			Vector3 pushed = body.linearVelocity + change;
			Hold(body, body.transform.position, radius);
			Stop(body.transform.position, ref pushed, radius);
			change = pushed - body.linearVelocity;
		}
		body.AddForce(change, mode);
	}

	// How far from the wall this body is stopped; 0 when the barrier doesn't hold it (now)
	private static float HeldRadius(Rigidbody body)
	{
		Player player = Player.m_localPlayer;
		if (player == null)
		{
			return 0f;
		}
		float radius;
		if (body == player.m_body)
		{
			radius = player.IsRiding() || player.InNumShipVolumes > 0 || player.IsAttachedToShip() ? 0f : PlayerRadius;
		}
		else
		{
			radius = MountOf(player) is Character mount && body == mount.m_body ? MountRadius : 0f;
		}
		return radius > 0f && !Ignores(player) && !SealedCells.IsSealed(body.transform.position) ? radius : 0f;
	}

	/// <summary>The creature this player is riding, or null.</summary>
	public static Character MountOf(Player player)
	{
		return player.m_doodadController is Sadle saddle && saddle != null ? saddle.m_character : null;
	}

	private static void Hold(Rigidbody body, Vector3 position, float radius)
	{
		if (body == null || body.isKinematic)
		{
			return;
		}
		Vector3 velocity = body.linearVelocity;
		if (Stop(position, ref velocity, radius))
		{
			body.linearVelocity = velocity;
		}
	}

	private static bool Stop(Vector3 position, ref Vector3 velocity, float radius)
	{
		Vector3 before = velocity;
		if (!SealedCells.Slide(position, ref velocity, radius, out Vector3 hit))
		{
			return false;
		}
		if ((before - velocity).magnitude > HitSpeed)
		{
			BarrierMessages.Blocked(BiomeAhead(position, before, radius + 0.5f));
			Struck(hit, radius, (before - velocity).magnitude);
		}
		return true;
	}

	private static void Struck(Vector3 at, float radius, float speed)
	{
		BarrierSounds.PlayHit(at + Vector3.up);
		BarrierRipples.Hit(at + Vector3.up, radius, speed);
	}

	// The sealed biome in the way: straight ahead along either axis, or else past the corner between them
	private static Heightmap.Biome BiomeAhead(Vector3 position, Vector3 velocity, float reach)
	{
		Vector3 x = new Vector3(Mathf.Sign(velocity.x) * reach, 0f, 0f), z = new Vector3(0f, 0f, Mathf.Sign(velocity.z) * reach);
		if (SealedCells.IsSealed(position + x))
		{
			return SealedCells.BiomeAt(position + x);
		}
		return SealedCells.BiomeAt(SealedCells.IsSealed(position + z) ? position + z : position + x + z);
	}

	// Out to the nearest open place: logged in or respawned in a sealed biome, brought by another mod, off someone else's ship
	private static void MoveOut(Player player, Vector3 position)
	{
		if (!SealedCells.FindOpen(position, out Vector3 open))
		{
			return;
		}
		Heightmap.Biome biome = SealedCells.BiomeAt(position);
		player.AttachStop();
		if (Vector3.Distance(position, open) < PutBackDistance && ZNetScene.instance.IsAreaReady(open))
		{
			Place(player, open);
			s_player.Set(player, open);
		}
		// Farther away the ground isn't loaded yet: the game's own teleport waits for it (and is tried again if it can't start yet)
		else if (!player.TeleportTo(open, player.transform.rotation, distantTeleport: true))
		{
			return;
		}
		Jotunn.Logger.LogInfo($"Moved out of {biome} (sealed), from {position:F0} to {open:F0}.");
		BarrierMessages.MovedOut(biome);
		BarrierSounds.PlayHit(player.transform.position + Vector3.up);
	}

	private static void Place(Character character, Vector3 place)
	{
		character.m_body.position = place;
		character.transform.position = place;
		character.m_body.linearVelocity = Vector3.zero;
		// (Or the height it was put back from counts as a fall)
		character.m_maxAirAltitude = place.y;
	}
}

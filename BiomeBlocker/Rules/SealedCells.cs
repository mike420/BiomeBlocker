using System;
using UnityEngine;

namespace BiomeBlocker;

/// <summary>
/// The game keeps the world's biomes as a grid of 12 m cells, with the height of the ground in each. The barrier, the wall
/// and the map all ask here whether a cell is sealed, so they always agree.
/// </summary>
internal static class SealedCells
{
	public const int Size = AltBiomeWorldData.c_textureSize;
	public const float CellSize = AltBiomeWorldData.c_pixelSize;

	// Ground this far under water is deep: past wading, and far enough from the shore for a ship
	private const float DeepWater = 4f;

	// How far a player is moved to get to open ground, before open water will do instead
	private const float NearbyLand = 400f;

	private static readonly Func<int, int, bool> s_isSealed = IsSealed;
	private static readonly Func<float, int> s_cellOf = CellOf;

	/// <summary>The world's biome grid, or null while there is none (in the menu, or a world still loading).</summary>
	public static AltBiomeWorldData World
	{
		get
		{
			World world = WorldGenerator.instance?.m_world;
			AltBiomeWorldData data = world == null || world.m_menu ? null : world.m_biomeData;
			return data != null && data.IsReady ? data : null;
		}
	}

	/// <summary>Whether anything in this world is sealed for the local player.</summary>
	public static bool Any => LockRules.Sealed != Heightmap.Biome.None && World != null;

	public static float WaterLevel => ZoneSystem.instance != null ? ZoneSystem.instance.m_waterLevel : ZoneSystem.c_WaterLevel;

	public static int CellOf(float world) => Mathf.Clamp(AltBiomeWorldData.WorldSpaceToMapSpace(world), 0, Size - 1);

	/// <summary>Where a cell starts (its low edge); it ends where the next one starts.</summary>
	public static float EdgeOf(int cell) => AltBiomeWorldData.MapSpaceToWorldSpace((float)cell);

	public static Heightmap.Biome BiomeAt(Vector3 position)
	{
		return World?.PointSectors[CellOf(position.x), CellOf(position.z)]?.Biome ?? Heightmap.Biome.None;
	}

	public static bool IsSealed(int x, int z)
	{
		AltBiomeWorldData world = World;
		return world != null && x >= 0 && z >= 0 && x < Size && z < Size && IsSealed(world, LockRules.Sealed, MainConfig.deepWaterOpen.Value, WaterLevel, x, z);
	}

	/// <summary>The same for a caller that asks about many cells, and looks up what they have in common once.</summary>
	public static bool IsSealed(AltBiomeWorldData world, Heightmap.Biome sealedBiomes, bool deepWaterOpen, float waterLevel, int x, int z)
	{
		BiomeSector sector = world.PointSectors[x, z];
		if (sector == null || (sector.Biome & sealedBiomes) == 0)
		{
			return false;
		}
		return !deepWaterOpen || sector.Biome == Heightmap.Biome.Ocean || world.PointHeights[x, z] >= waterLevel - DeepWater;
	}

	/// <summary>Whether a place is behind the barrier. Dungeons (high above the world) never are.</summary>
	public static bool IsSealed(Vector3 position)
	{
		return !Character.InInterior(position) && IsSealed(CellOf(position.x), CellOf(position.z));
	}

	/// <summary>Takes the part of a velocity that leads into a sealed cell out of it. See <see cref="BarrierSlide"/>.</summary>
	public static bool Slide(Vector3 position, ref Vector3 velocity, float radius, out Vector3 hit)
	{
		bool stopped = BarrierSlide.Slide(position.x, position.z, ref velocity.x, ref velocity.z, Time.fixedDeltaTime, radius, s_isSealed, s_cellOf, out float hitX, out float hitZ);
		hit = new Vector3(hitX, position.y, hitZ);
		return stopped;
	}

	/// <summary>The nearest point of the barrier, when it is within the radius (at most a cell) of this place, on either side of it.</summary>
	public static bool FindWall(Vector3 position, float radius, out Vector3 wall)
	{
		wall = position;
		int x = CellOf(position.x), z = CellOf(position.z);
		bool isSealed = IsSealed(x, z);
		float nearest = radius;
		for (int side = 0; side <= 1; side++)
		{
			float edgeX = EdgeOf(x + side), edgeZ = EdgeOf(z + side);
			if (Mathf.Abs(edgeX - position.x) < nearest && IsSealed(x + side * 2 - 1, z) != isSealed)
			{
				nearest = Mathf.Abs(edgeX - position.x);
				wall = new Vector3(edgeX, position.y, position.z);
			}
			if (Mathf.Abs(edgeZ - position.z) < nearest && IsSealed(x, z + side * 2 - 1) != isSealed)
			{
				nearest = Mathf.Abs(edgeZ - position.z);
				wall = new Vector3(position.x, position.y, edgeZ);
			}
		}
		return nearest < radius;
	}

	/// <summary>
	/// The nearest place outside the barrier: land when there is some nearby, else water, else the nearest land there is.
	/// It is just inside the edge of its cell, at the height of the ground or the water.
	/// </summary>
	public static bool FindOpen(Vector3 from, out Vector3 found)
	{
		found = from;
		AltBiomeWorldData world = World;
		if (world == null)
		{
			return false;
		}
		int cx = CellOf(from.x), cz = CellOf(from.z);
		float water = WaterLevel, landDistance = float.MaxValue, waterDistance = float.MaxValue;
		Vector3 land = from, sea = from;
		for (int ring = 1; ring < Size; ring++)
		{
			// (Nothing in this ring, or any after it, is nearer than this)
			float nearest = (ring - 1) * CellSize;
			if (nearest > landDistance || nearest > NearbyLand && waterDistance <= NearbyLand)
			{
				break;
			}
			for (int x = cx - ring; x <= cx + ring; x++)
			{
				bool side = x == cx - ring || x == cx + ring;
				for (int z = cz - ring; z <= cz + ring; z += side ? 1 : ring * 2)
				{
					// The world ends 10500 m out; the ground is far below everything there
					if (x < 0 || z < 0 || x >= Size || z >= Size || world.PointHeights[x, z] < -500f || IsSealed(x, z))
					{
						continue;
					}
					Vector3 place = new Vector3(Into(from.x, x), 0f, Into(from.z, z));
					float distance = Utils.DistanceXZ(from, place);
					bool isLand = world.PointHeights[x, z] >= water;
					if (isLand && distance < landDistance)
					{
						landDistance = distance;
						land = place;
					}
					else if (!isLand && distance < waterDistance)
					{
						waterDistance = distance;
						sea = place;
					}
				}
			}
		}
		if (landDistance == float.MaxValue && waterDistance == float.MaxValue)
		{
			return false;
		}
		found = landDistance <= NearbyLand || waterDistance > NearbyLand && landDistance < float.MaxValue ? land : sea;
		found.y = Mathf.Max(GroundHeight(found.x, found.z), water) + 0.5f;
		return true;
	}

	/// <summary>The height of the ground: as it is now where it is loaded, else as the world was made.</summary>
	public static float GroundHeight(float x, float z)
	{
		if (ZoneSystem.instance != null && ZoneSystem.instance.GetGroundHeight(new Vector3(x, 0f, z), out float height))
		{
			return height;
		}
		return World?.PointHeights[CellOf(x), CellOf(z)] ?? WaterLevel;
	}

	// The coordinate in the cell nearest to this one, a step in from the cell's edges
	private static float Into(float from, int cell)
	{
		const float step = 1.5f;
		return Mathf.Clamp(from, EdgeOf(cell) + step, EdgeOf(cell + 1) - step);
	}
}

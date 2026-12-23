using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace BiomeBlocker;

/// <summary>Draws the force field along the edges of the sealed cells around the player, and knows its nearest point (for the hum).</summary>
internal class BarrierWall : MonoBehaviour
{
	// Built again after moving this far, or after this long (the ground loads in, and can be dug)
	private const float RebuildDistance = 3f;
	private const float RebuildInterval = 2f;

	// The wall follows the ground in pieces this long
	private const int PiecesPerCell = 4;

	private const float Underground = 4f;
	private const float TextureSize = 4f;

	private static readonly int s_color = Shader.PropertyToID("_Color");
	private static readonly int s_brightness = Shader.PropertyToID("_Brightness");
	private static readonly int s_center = Shader.PropertyToID("_BarrierCenter");
	private static readonly int s_range = Shader.PropertyToID("_BarrierRange");

	public static BarrierWall Instance { get; private set; }

	/// <summary>Whether part of the wall is within the view distance.</summary>
	public bool IsNear { get; private set; }

	public Vector3 Nearest { get; private set; }

	public float NearestDistance { get; private set; }

	private readonly List<(Vector2 From, Vector2 To)> _edges = new List<(Vector2, Vector2)>();
	private readonly List<Vector3> _vertices = new List<Vector3>();
	private readonly List<Vector3> _normals = new List<Vector3>();
	private readonly List<Vector2> _uvs = new List<Vector2>();
	private readonly List<Color> _colors = new List<Color>();
	private readonly List<int> _triangles = new List<int>();

	private Mesh _mesh;
	private Material _material;
	private MeshRenderer _renderer;

	private int _revision = -1;
	private Vector3 _builtAt;
	private float _scroll;
	private float _nextBuild;

	private void Awake()
	{
		Instance = this;
		if (BarrierAssets.Wall == null)
		{
			return;
		}
		GameObject wall = new GameObject("BiomeBlocker Wall");
		wall.transform.SetParent(transform);
		_mesh = new Mesh { name = "BiomeBlocker Wall" };
		_mesh.MarkDynamic();
		wall.AddComponent<MeshFilter>().sharedMesh = _mesh;
		_material = new Material(BarrierAssets.Wall);
		_renderer = wall.AddComponent<MeshRenderer>();
		_renderer.sharedMaterial = _material;
		_renderer.shadowCastingMode = ShadowCastingMode.Off;
		_renderer.receiveShadows = false;
		_renderer.enabled = false;
		gameObject.AddComponent<BarrierRipples>().Init(_mesh);
	}

	private void OnDestroy()
	{
		Destroy(_mesh);
		Destroy(_material);
		Instance = null;
	}

	// After everything has moved, so the wall fades around where the player is now
	private void LateUpdate()
	{
		Player player = Player.m_localPlayer;
		if (player == null || player.InInterior() || !SealedCells.Any)
		{
			IsNear = false;
			_revision = -1;
			if (_renderer != null)
			{
				_renderer.enabled = false;
			}
			return;
		}

		Vector3 position = player.transform.position;
		float range = MainConfig.viewDistance.Value;
		if (_revision != LockRules.Revision || Time.time >= _nextBuild || Utils.DistanceXZ(position, _builtAt) > RebuildDistance)
		{
			_revision = LockRules.Revision;
			_nextBuild = Time.time + RebuildInterval;
			_builtAt = position;
			FindEdges(position, range + RebuildDistance);
			if (_mesh != null)
			{
				BuildMesh();
			}
		}
		FindNearest(position, range);

		if (_renderer == null)
		{
			return;
		}
		_renderer.enabled = IsNear && MainConfig.showWall.Value;
		if (_renderer.enabled)
		{
			_material.SetColor(s_color, MainConfig.wallColor.Value);
			_material.SetFloat(s_brightness, MainConfig.wallBrightness.Value * (0.9f + 0.1f * Mathf.Sin(Time.time * 2f)));
			// (Kept within one repeat of the texture; added up, so changing the speed doesn't make it jump)
			_scroll = Mathf.Repeat(_scroll + MainConfig.wallScrollSpeed.Value * Time.deltaTime / TextureSize, 1f);
			_material.mainTextureOffset = new Vector2(0f, -_scroll);
			_material.SetVector(s_center, position);
			_material.SetFloat(s_range, range);
		}
	}

	// Every side between a sealed cell and an open one
	private void FindEdges(Vector3 center, float range)
	{
		_edges.Clear();
		int fromX = SealedCells.CellOf(center.x - range), toX = SealedCells.CellOf(center.x + range);
		int fromZ = SealedCells.CellOf(center.z - range), toZ = SealedCells.CellOf(center.z + range);
		for (int z = fromZ; z <= toZ; z++)
		{
			for (int x = fromX; x <= toX; x++)
			{
				bool isSealed = SealedCells.IsSealed(x, z);
				Vector2 low = new Vector2(SealedCells.EdgeOf(x), SealedCells.EdgeOf(z));
				if (isSealed != SealedCells.IsSealed(x - 1, z) && x > 0)
				{
					_edges.Add((low, low + new Vector2(0f, SealedCells.CellSize)));
				}
				if (isSealed != SealedCells.IsSealed(x, z - 1) && z > 0)
				{
					_edges.Add((low, low + new Vector2(SealedCells.CellSize, 0f)));
				}
			}
		}
	}

	private void FindNearest(Vector3 position, float range)
	{
		Vector2 player = new Vector2(position.x, position.z), nearest = player;
		float distance = float.MaxValue;
		foreach ((Vector2 from, Vector2 to) in _edges)
		{
			// (Each side lies along one axis, so its nearest point is found by keeping within its ends)
			Vector2 point = new Vector2(Mathf.Clamp(player.x, from.x, to.x), Mathf.Clamp(player.y, from.y, to.y));
			float away = Vector2.Distance(player, point);
			if (away < distance)
			{
				distance = away;
				nearest = point;
			}
		}
		IsNear = distance < range;
		NearestDistance = distance;
		Nearest = new Vector3(nearest.x, position.y + 1.5f, nearest.y);
	}

	private void BuildMesh()
	{
		_vertices.Clear();
		_normals.Clear();
		_uvs.Clear();
		_colors.Clear();
		_triangles.Clear();
		float height = MainConfig.wallHeight.Value, water = SealedCells.WaterLevel;
		foreach ((Vector2 from, Vector2 to) in _edges)
		{
			Vector3 normal = from.x == to.x ? Vector3.right : Vector3.forward;
			for (int i = 0; i <= PiecesPerCell; i++)
			{
				Vector2 at = Vector2.Lerp(from, to, i / (float)PiecesPerCell);
				float ground = SealedCells.GroundHeight(at.x, at.y);
				float top = Mathf.Max(ground, water) + height;
				int first = _vertices.Count;
				AddVertex(at, ground - Underground, normal, 1f);
				AddVertex(at, top - height * 0.5f, normal, 1f);
				AddVertex(at, top, normal, 0f);
				if (i == PiecesPerCell)
				{
					break;
				}
				for (int row = 0; row < 2; row++)
				{
					int a = first + row, b = a + 3;
					_triangles.Add(a);
					_triangles.Add(a + 1);
					_triangles.Add(b + 1);
					_triangles.Add(a);
					_triangles.Add(b + 1);
					_triangles.Add(b);
				}
			}
		}
		_mesh.Clear();
		_mesh.SetVertices(_vertices);
		_mesh.SetNormals(_normals);
		_mesh.SetUVs(0, _uvs);
		_mesh.SetColors(_colors);
		_mesh.SetTriangles(_triangles, 0);
	}

	private void AddVertex(Vector2 at, float y, Vector3 normal, float alpha)
	{
		_vertices.Add(new Vector3(at.x, y, at.y));
		_normals.Add(normal);
		// Fixed to the world, so the pattern stays put when the wall is built again
		_uvs.Add(new Vector2(at.x + at.y, y) / TextureSize);
		_colors.Add(new Color(1f, 1f, 1f, alpha));
	}
}

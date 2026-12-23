using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BiomeBlocker;

/// <summary>
/// Marks the sealed biomes on the map and the minimap. A texture holds which cells are sealed, and is filled in again only when
/// that changes; the shader does the rest, hiding what the map's own fog hides.
/// </summary>
internal class MapOverlay : MonoBehaviour
{
	// Rows of cells looked at each frame while filling in the texture
	private const int RowsPerFrame = 64;

	private static readonly int s_fog = Shader.PropertyToID("_FogTex");
	private static readonly int s_fill = Shader.PropertyToID("_FillColor");
	private static readonly int s_line = Shader.PropertyToID("_LineColor");
	private static readonly int s_unexplored = Shader.PropertyToID("_ShowUnexplored");
	private static readonly int s_shared = Shader.PropertyToID("_SharedFade");

	private Minimap _minimap;
	private RawImage _large;
	private RawImage _small;

	private Material _material;
	private Texture2D _texture;
	private byte[] _cells;

	// What the texture shows, or is being filled in with
	private AltBiomeWorldData _world;
	private int _revision = -1;
	private Coroutine _filling;
	private bool _ready;

	private void OnDestroy()
	{
		foreach (Object made in new Object[] { _large != null ? _large.gameObject : null, _small != null ? _small.gameObject : null, _material, _texture })
		{
			if (made != null)
			{
				Destroy(made);
			}
		}
	}

	// After the game has moved the map
	private void LateUpdate()
	{
		Minimap minimap = Minimap.instance;
		if (minimap == null || minimap.m_fogTexture == null || BarrierAssets.Map == null)
		{
			return;
		}
		bool onLarge = minimap.m_mode == Minimap.MapMode.Large && MainConfig.showOnMap.Value;
		bool onSmall = minimap.m_mode == Minimap.MapMode.Small && MainConfig.showOnMinimap.Value;
		bool show = (onLarge || onSmall) && SealedCells.Any;
		if (show)
		{
			if (_minimap != minimap)
			{
				_minimap = minimap;
				_large = MakeImage(minimap.m_mapImageLarge);
				_small = MakeImage(minimap.m_mapImageSmall);
			}
			if (_world != SealedCells.World || _revision != LockRules.Revision)
			{
				// (Still showing what it did for the few frames it takes, unless that was another world)
				_ready &= _world == SealedCells.World;
				_world = SealedCells.World;
				_revision = LockRules.Revision;
				if (_filling != null)
				{
					StopCoroutine(_filling);
				}
				_filling = StartCoroutine(Fill());
			}
		}
		Show(_large, minimap.m_mapImageLarge, show && _ready && onLarge);
		Show(_small, minimap.m_mapImageSmall, show && _ready && onSmall);
	}

	private void Show(RawImage image, RawImage map, bool show)
	{
		if (image == null)
		{
			return;
		}
		image.enabled = show;
		if (!show)
		{
			return;
		}
		image.uvRect = map.uvRect;
		// Under a mask, the interface draws with its own copy of the material
		Material material = image.materialForRendering;
		material.SetTexture(s_fog, _minimap.m_fogTexture);
		material.SetColor(s_fill, MainConfig.sealedColor.Value);
		material.SetColor(s_line, MainConfig.lineColor.Value);
		material.SetFloat(s_unexplored, MainConfig.showUnexplored.Value ? 1f : 0f);
		material.SetFloat(s_shared, _minimap.m_sharedMapDataFade);
	}

	private RawImage MakeImage(RawImage map)
	{
		if (_material == null)
		{
			_material = new Material(BarrierAssets.Map);
			_texture = new Texture2D(SealedCells.Size, SealedCells.Size, TextureFormat.R8, mipChain: false, linear: true)
			{
				name = "BiomeBlocker Map",
				filterMode = FilterMode.Point,
				wrapMode = TextureWrapMode.Clamp
			};
		}
		GameObject made = new GameObject("BiomeBlocker Map", typeof(RectTransform));
		RectTransform rect = (RectTransform)made.transform;
		rect.SetParent(map.transform, worldPositionStays: false);
		// Under the pins and names
		rect.SetAsFirstSibling();
		rect.anchorMin = Vector2.zero;
		rect.anchorMax = Vector2.one;
		rect.offsetMin = Vector2.zero;
		rect.offsetMax = Vector2.zero;
		RawImage image = made.AddComponent<RawImage>();
		image.texture = _texture;
		image.material = _material;
		image.raycastTarget = false;
		image.enabled = false;
		return image;
	}

	private IEnumerator Fill()
	{
		const int size = SealedCells.Size;
		AltBiomeWorldData world = _world;
		Heightmap.Biome sealedBiomes = LockRules.Sealed;
		bool deepWaterOpen = MainConfig.deepWaterOpen.Value;
		float waterLevel = SealedCells.WaterLevel;
		_cells ??= new byte[size * size];
		for (int z = 0; z < size; z++)
		{
			for (int x = 0; x < size; x++)
			{
				_cells[z * size + x] = SealedCells.IsSealed(world, sealedBiomes, deepWaterOpen, waterLevel, x, z) ? byte.MaxValue : (byte)0;
			}
			if (z % RowsPerFrame == RowsPerFrame - 1)
			{
				yield return null;
			}
		}
		_texture.LoadRawTextureData(_cells);
		_texture.Apply(updateMipmaps: false);
		_ready = true;
		_filling = null;
	}
}

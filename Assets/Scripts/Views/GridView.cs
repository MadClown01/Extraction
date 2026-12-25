using System.Collections.Generic;
using Domain;
using UnityEngine;

namespace Views
{
	public class GridView : MonoBehaviour
	{
		public GameObject TilePrefabAir;
		public GameObject TilePrefabRock;
		public GameObject TilePrefabOre;

		[SerializeField] private SpriteRenderer skyBackground;
		[SerializeField] private SpriteRenderer rockBackground;

		private readonly Dictionary<TileTypeEnum, Stack<TileView>> tilePools = new Dictionary<TileTypeEnum, Stack<TileView>>();
		private PhysicsMaterial2D boundaryMaterial;
		private Sprite skySprite;
		private Sprite rockSprite;
		private bool terrainCollisionDirty;

		public CompositeCollider2D TerrainCollider { get; private set; }

		public void ConfigureWorld(Rect bounds, float surfaceY)
		{
			var terrain = new GameObject("Terrain Collision");
			terrain.transform.SetParent(transform, false);
			terrain.AddComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Static;
			TerrainCollider = terrain.AddComponent<CompositeCollider2D>();
			TerrainCollider.geometryType = CompositeCollider2D.GeometryType.Outlines;
			TerrainCollider.generationType = CompositeCollider2D.GenerationType.Manual;

			const float thickness = 2f;
			float halfThickness = thickness * 0.5f;
			boundaryMaterial = new PhysicsMaterial2D("Mine Boundary") { friction = 0f, bounciness = 0f };
			var sideSize = new Vector2(thickness, bounds.height + 2f * thickness);
			var capSize = new Vector2(bounds.width, thickness);
			AddBoundary("Left Wall", new Vector2(bounds.xMin - halfThickness, bounds.center.y), sideSize);
			AddBoundary("Right Wall", new Vector2(bounds.xMax + halfThickness, bounds.center.y), sideSize);
			AddBoundary("Mine Floor", new Vector2(bounds.center.x, bounds.yMin - halfThickness), capSize);
			AddBoundary("Sky Ceiling", new Vector2(bounds.center.x, bounds.yMax + halfThickness), capSize);

			skySprite = FitBackground(skyBackground, Rect.MinMaxRect(bounds.xMin, surfaceY, bounds.xMax, bounds.yMax));
			rockSprite = FitBackground(rockBackground, Rect.MinMaxRect(bounds.xMin, bounds.yMin, bounds.xMax, surfaceY));
		}

		public TileView SpawnTile(TileTypeEnum type, GridPosition cell, Vector2 position, float drillProgress)
		{
			if (!tilePools.TryGetValue(type, out var pool))
			{
				pool = new Stack<TileView>();
				tilePools.Add(type, pool);
			}

			if (!pool.TryPop(out var tile))
			{
				var prefab = type switch
				{
					TileTypeEnum.Rock => TilePrefabRock,
					TileTypeEnum.Ore => TilePrefabOre,
					_ => TilePrefabAir
				};
				tile = Instantiate(prefab, position, Quaternion.identity, TerrainCollider.transform).GetComponent<TileView>();
				if (tile.TryGetComponent<Collider2D>(out var collider))
					collider.compositeOperation = Collider2D.CompositeOperation.Merge;
			}
			else
			{
				tile.transform.position = position;
			}

			tile.Bind(cell, drillProgress);
			tile.gameObject.SetActive(true);
			terrainCollisionDirty = true;
			return tile;
		}

		public void ReleaseTile(TileTypeEnum type, TileView tile)
		{
			tile.gameObject.SetActive(false);
			tilePools[type].Push(tile);
			terrainCollisionDirty = true;
		}

		public void RefreshTerrainCollision()
		{
			if (!terrainCollisionDirty)
				return;

			Physics2D.SyncTransforms();
			TerrainCollider.GenerateGeometry();
			terrainCollisionDirty = false;
		}

		private void AddBoundary(string objectName, Vector2 position, Vector2 size)
		{
			var boundary = new GameObject(objectName);
			boundary.transform.SetParent(transform);
			boundary.transform.position = position;
			var collider = boundary.AddComponent<BoxCollider2D>();
			collider.size = size;
			collider.sharedMaterial = boundaryMaterial;
		}

		private static Sprite FitBackground(SpriteRenderer background, Rect area)
		{
			var source = background.sprite;
			// Tiled renderers need a full-rectangle mesh. Preserve the existing sprite import settings.
			var sprite = Sprite.Create(source.texture, source.rect, source.pivot / source.rect.size,
				source.pixelsPerUnit, 0, SpriteMeshType.FullRect);
			background.sprite = sprite;
			background.drawMode = SpriteDrawMode.Tiled;
			background.tileMode = SpriteTileMode.Continuous;
			var scale = background.transform.lossyScale;
			background.size = new Vector2(area.width / Mathf.Abs(scale.x), area.height / Mathf.Abs(scale.y));
			Vector2 offset = area.center - (Vector2)background.bounds.center;
			background.transform.position += (Vector3)offset;
			return sprite;
		}

		private void OnDestroy()
		{
			Destroy(boundaryMaterial);
			Destroy(skySprite);
			Destroy(rockSprite);
		}
	}
}

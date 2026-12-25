using UnityEngine;

namespace Views
{
	public class GridView : MonoBehaviour
	{
		public GameObject TilePrefabAir;
		public GameObject TilePrefabRock;
		public GameObject TilePrefabOre;

		public TileView SpawnTile(GameObject prefab, Vector2 position)
		{
			return Instantiate(prefab, position, Quaternion.identity).GetComponent<TileView>();
		}

		public void RemoveTile(TileView tile)
		{
			tile.gameObject.SetActive(false);
			Destroy(tile.gameObject);
		}
	}
}

using UnityEngine;

namespace Views
{
	public class GridView : MonoBehaviour
	{
		public GameObject TilePrefabAir;
		public GameObject TilePrefabRock;
		public GameObject TilePrefabOre;

		public void Render(TileView[,] blocks)
		{
			foreach (TileView block in blocks)
			{
				Vector2 position = new Vector2(block.X, block.Y);
				GameObject tilePrefab = block.Y >= 5 ? TilePrefabAir : TilePrefabRock;
				Instantiate(tilePrefab, position, Quaternion.identity, transform);
			}
		}
	}
}

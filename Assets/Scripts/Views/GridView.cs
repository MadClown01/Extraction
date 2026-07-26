using UnityEngine;

namespace Views
{
	public class GridView : MonoBehaviour
	{
		public GameObject TilePrefabAir;
		public GameObject TilePrefabRock;

		public void Render(int width,  int height)
		{
			for (int x = 0; x < width; x++)
			{
				for (int y = 0; y < height; y++)
				{
					Vector3 position = new Vector3(x, y, 0);
					GameObject tilePrefab = y >= 5 ? TilePrefabAir : TilePrefabRock;

					Instantiate(tilePrefab, position, Quaternion.identity, transform);
				}
			}
		}
	}
}

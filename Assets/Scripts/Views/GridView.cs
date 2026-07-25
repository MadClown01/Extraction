using UnityEngine;

namespace Views
{
	public class GridView : MonoBehaviour
	{
		public GameObject BlockPrefab;

		public void Render(int width,  int height)
		{
			for (int x = 0; x < width; x++)
			{
				for (int y = 0; y < height; y++)
				{
					Vector3 position = new Vector3(x, y, 0);
					GameObject block = Instantiate(BlockPrefab, position, Quaternion.identity, transform);
				}
			}
		}
	}
}

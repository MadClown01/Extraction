using UnityEngine;

namespace Views
{
	public class GridView : MonoBehaviour
	{
		public GameObject BlockPrefab;

		public void Awake()
		{
			for (int x = 0; x < 10; x++)
			{
				for (int y = 0; y < 3; y++)
				{
					Vector3 position = new Vector3(x, y, 0);
					GameObject block = Instantiate(BlockPrefab, position, Quaternion.identity, transform);
				}
			}
		}
	}
}

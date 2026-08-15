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

			}
		}
	}
}

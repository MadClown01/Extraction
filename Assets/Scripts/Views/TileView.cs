using Models;
using UnityEngine;

namespace Views
{
	public class TileView : MonoBehaviour
	{
		public int X { get; private set; }
		public int Y { get; private set; }
		
		public TileView(int x, int y)
		{
			X = x;	
			Y = y;
		}
	}
}

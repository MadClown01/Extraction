using UnityEngine;

namespace Views
{
	public class TileView : MonoBehaviour
	{
		private SpriteRenderer spriteRenderer;
		private Color baseColor;

		public int X { get; private set; }
		public int Y { get; private set; }
		
		public TileView(int x, int y)
		{
			X = x;	
			Y = y;
		}

		private void Awake()
		{
			spriteRenderer = GetComponent<SpriteRenderer>();
			baseColor = spriteRenderer.color;
		}

		public void SetDrillProgress(float progress)
		{
			Color tint = Color.Lerp(Color.white, new Color(0.45f, 0.45f, 0.45f), progress);
			spriteRenderer.color = baseColor * tint;
		}
	}
}

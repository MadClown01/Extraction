using Domain;
using UnityEngine;

namespace Views
{
	public class TileView : MonoBehaviour
	{
		private SpriteRenderer spriteRenderer;
		private Color baseColor;

		public GridPosition Cell { get; private set; }

		private void Awake()
		{
			spriteRenderer = GetComponent<SpriteRenderer>();
			baseColor = spriteRenderer.color;
		}

		public void Bind(GridPosition cell, float progress)
		{
			Cell = cell;
			SetDrillProgress(progress);
		}

		public void SetDrillProgress(float progress)
		{
			Color tint = Color.Lerp(Color.white, new Color(0.45f, 0.45f, 0.45f), progress);
			spriteRenderer.color = baseColor * tint;
		}
	}
}

using System.Collections.Generic;
using UnityEngine;

namespace Views
{
	[RequireComponent(typeof(Rigidbody2D))]
	public class PlayerCollision : MonoBehaviour
	{
		private List<TileView> touchingTiles = new List<TileView>();

		private void OnCollisionEnter2D(Collision2D collision)
		{
			TileView tile = collision.gameObject.GetComponent<TileView>();

			if (tile != null && !touchingTiles.Contains(tile))
			{
				touchingTiles.Add(tile);
			}
		}

		private void OnCollisionExit2D(Collision2D collision)
		{
			TileView tile = collision.gameObject.GetComponent<TileView>();

			if (tile != null)
			{
				touchingTiles.Remove(tile);
				Destroy(tile.gameObject);
			}
		}
	}
}

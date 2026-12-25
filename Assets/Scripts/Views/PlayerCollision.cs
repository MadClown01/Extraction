using System;
using UnityEngine;

namespace Views
{
	[RequireComponent(typeof(Rigidbody2D))]
	public class PlayerCollision : MonoBehaviour
	{
		public event Action<TileView> OnCollisionEnter;
		public event Action<TileView> OnCollisionExit;

		private void OnCollisionEnter2D(Collision2D collision)
		{
			if (collision.gameObject.TryGetComponent<TileView>(out var tile))
			{
				OnCollisionEnter?.Invoke(tile);
			}
		}

		private void OnCollisionExit2D(Collision2D collision)
		{
			if (collision.gameObject.TryGetComponent<TileView>(out var tile))
			{
				OnCollisionExit?.Invoke(tile);
			}
		}
	}
}

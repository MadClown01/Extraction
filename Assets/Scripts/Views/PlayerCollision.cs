using System.Collections.Generic;
using UnityEngine;

namespace Views
{
	[RequireComponent(typeof(Rigidbody2D))]
	public class PlayerCollision : MonoBehaviour
	{
		private readonly List<ContactPoint2D> contacts = new List<ContactPoint2D>();
		private Rigidbody2D body;

		private void Awake()
		{
			body = GetComponent<Rigidbody2D>();
		}

		public TileView FindDrillTarget(Vector2 input, out bool isGrounded)
		{
			body.GetContacts(contacts);
			isGrounded = false;
			TileView target = null;
			float bestAlignment = 0f;
			float closestDistance = float.PositiveInfinity;

			foreach (var contact in contacts)
			{
				var otherCollider = contact.collider.attachedRigidbody == body
					? contact.otherCollider
					: contact.collider;
				// Orient the normal toward the player regardless of collider order.
				Vector2 normal = contact.normal;
				if (Vector2.Dot(normal, body.worldCenterOfMass - contact.point) < 0f)
					normal = -normal;

				isGrounded |= normal.y > 0.5f;
				float alignment = -Vector2.Dot(input, normal);
				if (normal.y < -0.5f || alignment <= 0f || alignment < bestAlignment ||
					!otherCollider.TryGetComponent<TileView>(out var tile))
					continue;

				float distance = ((Vector2)tile.transform.position - body.position).sqrMagnitude;
				if (alignment == bestAlignment && distance >= closestDistance)
					continue;

				target = tile;
				bestAlignment = alignment;
				closestDistance = distance;
			}

			return target;
		}
	}
}

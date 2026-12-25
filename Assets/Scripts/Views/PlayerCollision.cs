using System;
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

		public TileView FindDrillTarget(Vector2 input, Collider2D terrainCollider,
			Func<Vector2, TileView> getActiveTileAt, out bool isGrounded)
		{
			body.GetContacts(contacts);
			Vector2 bodyCenter = body.worldCenterOfMass;
			float contactInset = 2f * Physics2D.defaultContactOffset;
			isGrounded = false;
			TileView target = null;
			float bestAlignment = 0f;
			float closestDistance = float.PositiveInfinity;

			foreach (var contact in contacts)
			{
				bool playerIsFirst = contact.collider.attachedRigidbody == body;
				var playerCollider = playerIsFirst ? contact.collider : contact.otherCollider;
				var otherCollider = playerIsFirst ? contact.otherCollider : contact.collider;
				// Orient the normal toward the player regardless of collider order.
				Vector2 normal = contact.normal;
				if (Vector2.Dot(normal, bodyCenter - contact.point) < 0f)
					normal = -normal;

				bool isFloorContact = normal.y > 0.5f;
				isGrounded |= isFloorContact;
				float alignment = isFloorContact ? -input.y * normal.y : -input.x * normal.x;
				if (normal.y < -0.5f || alignment <= 0f || alignment < bestAlignment ||
					otherCollider != terrainCollider)
					continue;

				// Look just inside the contacted face. A composite contact describes the whole
				// surface, so the grid lookup picks the specific occupied cell.
				var hull = playerCollider.bounds;
				TileView tile;
				if (isFloorContact)
				{
					float y = contact.point.y - contactInset;
					float contactX = Mathf.Clamp(contact.point.x, hull.min.x + contactInset, hull.max.x - contactInset);
					tile = getActiveTileAt(new Vector2(hull.center.x, y)) ??
						getActiveTileAt(new Vector2(contactX, y));
				}
				else
				{
					float x = contact.point.x - Mathf.Sign(normal.x) * contactInset;
					tile = getActiveTileAt(new Vector2(x, hull.center.y));
				}

				if (tile == null)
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

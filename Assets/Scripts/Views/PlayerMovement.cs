using UnityEngine;
using UnityEngine.InputSystem;

namespace Views
{
	public class PlayerMovement : MonoBehaviour
	{
		[Header("Movement")]
		[SerializeField] private float thrust = 40f;
		[SerializeField] private float maxSpeed = 10f;

		[SerializeField] private Rigidbody2D rb;
		private Vector2 input;

		private void Update()
		{
			input = Vector2.zero;

			if (Keyboard.current.aKey.isPressed)
				input.x -= 1;

			if (Keyboard.current.dKey.isPressed)
				input.x += 1;

			if (Keyboard.current.wKey.isPressed)
				input.y += 1;

			if (Keyboard.current.sKey.isPressed)
				input.y -= 1;
		}

		private void FixedUpdate()
		{
			rb.AddForce(input * thrust);

			// Clamp the player's total velocity to one maximum speed.
			rb.linearVelocity = Vector2.ClampMagnitude(
				rb.linearVelocity,
				maxSpeed
			);
		}
	}
}

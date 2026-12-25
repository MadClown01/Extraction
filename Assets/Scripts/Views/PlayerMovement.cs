using System;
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
		public event Action<Vector2, float> PhysicsStep;
		public float SpeedMultiplier { private get; set; } = 1f;
		public Vector2 Position => rb.position;

		private void Update()
		{
			input = Vector2.zero;
			var keyboard = Keyboard.current;
			if (keyboard == null)
				return;

			if (keyboard.aKey.isPressed)
				input.x -= 1;

			if (keyboard.dKey.isPressed)
				input.x += 1;

			if (keyboard.wKey.isPressed)
				input.y += 1;

			if (keyboard.sKey.isPressed)
				input.y -= 1;
		}

		private void FixedUpdate()
		{
			rb.AddForce(input * (thrust * SpeedMultiplier));

			// Clamp the player's total velocity to one maximum speed.
			rb.linearVelocity = Vector2.ClampMagnitude(
				rb.linearVelocity,
				maxSpeed * SpeedMultiplier
			);
			PhysicsStep?.Invoke(input, Time.fixedDeltaTime);
		}
	}
}

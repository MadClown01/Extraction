using UnityEngine;

namespace Views
{
	[RequireComponent(typeof(Camera))]
	public class CameraFollow : MonoBehaviour
	{
		public Transform target;
		private Camera viewCamera;
		private Rect worldBounds;

		public void Configure(Rect bounds)
		{
			viewCamera = GetComponent<Camera>();
			worldBounds = bounds;
			LateUpdate();
		}

		public Rect GetViewport(Vector2 targetPosition)
		{
			float halfHeight = viewCamera.orthographicSize;
			float halfWidth = halfHeight * viewCamera.aspect;
			var center = new Vector2(
				ClampCenter(targetPosition.x, worldBounds.xMin, worldBounds.xMax, halfWidth),
				ClampCenter(targetPosition.y, worldBounds.yMin, worldBounds.yMax, halfHeight));
			var halfSize = new Vector2(halfWidth, halfHeight);
			return new Rect(center - halfSize, halfSize * 2f);
		}

		private void LateUpdate()
		{
			if (viewCamera == null)
				return;

			Vector2 center = GetViewport(target.position).center;
			transform.position = new Vector3(center.x, center.y, transform.position.z);
		}

		private static float ClampCenter(float position, float min, float max, float halfSize)
		{
			if (max - min <= halfSize * 2f)
				return (min + max) * 0.5f;

			return Mathf.Clamp(position, min + halfSize, max - halfSize);
		}
	}
}

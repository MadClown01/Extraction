using UnityEngine;

namespace Views
{
	public class PlayerView : MonoBehaviour
	{
		[SerializeField] private SpriteRenderer spriteRenderer;

		[SerializeField] private Sprite flyingSprite;
		[SerializeField] private Sprite landedSprite;
		public void SetFlying(bool isFlying)
		{
			spriteRenderer.sprite = isFlying
				? flyingSprite
				: landedSprite;
		}
	}
}

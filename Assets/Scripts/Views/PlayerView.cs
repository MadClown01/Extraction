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
			var sprite = isFlying ? flyingSprite : landedSprite;
			if (spriteRenderer.sprite != sprite)
				spriteRenderer.sprite = sprite;
		}
	}
}

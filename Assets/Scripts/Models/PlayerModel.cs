using System;

namespace Models
{
	public class PlayerModel
	{
		public event Action<bool> UpdateFlying;
		private bool isFlying;

		public void SetFlying(bool isFlying)
		{
			if (this.isFlying == isFlying)
				return;

			this.isFlying = isFlying;
			UpdateFlying?.Invoke(isFlying);
		}

		public bool Drill(TileModel tile, float deltaTime)
		{
			return !isFlying && tile.Mine(deltaTime);
		}
	}
}

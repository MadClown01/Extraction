using System;
using Domain;

namespace Models
{
	public class PlayerModel
	{
		public event Action<bool> UpdateFlying;
		public event Action<int> OreHaulChanged;
		private bool isFlying;

		public int OreHaul { get; private set; }

		public void SetFlying(bool isFlying)
		{
			if (this.isFlying == isFlying)
				return;

			this.isFlying = isFlying;
			UpdateFlying?.Invoke(isFlying);
		}

		public bool Drill(TileModel tile, float deltaTime)
		{
			if (isFlying || !tile.Mine(deltaTime))
				return false;

			if (tile.Type == TileTypeEnum.Ore)
			{
				OreHaul++;
				OreHaulChanged?.Invoke(OreHaul);
			}

			return true;
		}
	}
}

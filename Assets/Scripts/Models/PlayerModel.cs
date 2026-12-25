using System;
using Domain;

namespace Models
{
	public class PlayerModel
	{
		public event Action<int> OreHaulChanged;
		private readonly float drillSpeed;

		public int OreHaul { get; private set; }

		public PlayerModel(float drillSpeed = 1f)
		{
			this.drillSpeed = drillSpeed;
		}

		public bool Drill(TileModel tile, float deltaTime)
		{
			if (!tile.Mine(deltaTime * drillSpeed))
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

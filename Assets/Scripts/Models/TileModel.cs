using System;
using Domain;

namespace Models
{
	public class TileModel
	{
		public TileTypeEnum Type { get; }
		private readonly float drillTime;
		private float remainingDrillTime;
		public float DrillProgress => drillTime > 0f ? 1f - remainingDrillTime / drillTime : 0f;

		public TileModel(TileTypeEnum type)
		{
			Type = type;
			drillTime = type switch
			{
				TileTypeEnum.Rock => 0.75f,
				TileTypeEnum.Ore => 1.5f,
				_ => 0f
			};
			remainingDrillTime = drillTime;
		}

		public bool Mine(float deltaTime)
		{
			if (remainingDrillTime <= 0f)
				return false;

			remainingDrillTime = Math.Max(0f, remainingDrillTime - deltaTime);
			return remainingDrillTime == 0f;
		}
	}
}

using System;
using System.Collections.Generic;

namespace Models
{
	public class PlayerModel
	{
		public event Action<bool> UpdateFlying;
		private readonly List<TileModel> touchingTiles = new List<TileModel>();
		private bool isFlying = true;

		public void SetFlying(bool isFlying)
		{
			this.isFlying = isFlying;
			UpdateFlying?.Invoke(isFlying);
		}

		public void HandleOnCollisionEnter(TileModel tileModel)
		{
			if (tileModel != null && !touchingTiles.Contains(tileModel))
			{
				touchingTiles.Add(tileModel);
			}
		}

		public void HandleOnCollisionExit(TileModel tileModel)
		{
			if (tileModel != null)
			{
				touchingTiles.Remove(tileModel);
			}
		}
	}
}

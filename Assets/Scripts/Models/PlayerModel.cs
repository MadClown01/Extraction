using System;

namespace Models
{
	public class PlayerModel
	{		
		public event Action<bool> UpdateFlying;
		private bool isFlying = true;

		public void SetFlying(bool isFlying)
		{
			this.isFlying = isFlying;
			UpdateFlying?.Invoke(isFlying);
		}
	}
}
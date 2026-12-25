using System;

namespace Models
{
	public class GamestateModel
	{
		private bool wasAtShip = true;

		public int Balance { get; private set; }

		public GamestateModel(int savedBalance)
		{
			Balance = Math.Max(0, savedBalance);
		}

		public int CreditExtraction(int oreHaul)
		{
			int payout = Math.Clamp(oreHaul, 0, int.MaxValue - Balance);
			Balance += payout;
			return payout;
		}

		public bool UpdateShipProximity(bool isAtShip)
		{
			bool returnedToShip = isAtShip && !wasAtShip;
			wasAtShip = isAtShip;
			return returnedToShip;
		}
	}
}

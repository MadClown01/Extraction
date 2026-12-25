using System;

namespace Models
{
	public class GamestateModel
	{
		public const int DrillUpgradeCost = 5;
		public const int ShipHealthUpgradeCost = 8;
		public const float DrillUpgradeMultiplier = 1.5f;
		public const int ShipHealthUpgradeBonus = 25;

		private bool wasAtShip = true;

		public int Balance { get; private set; }
		public bool HasDrillUpgrade { get; private set; }
		public bool HasShipHealthUpgrade { get; private set; }
		public bool CanBuyDrillUpgrade => !HasDrillUpgrade && Balance >= DrillUpgradeCost;
		public bool CanBuyShipHealthUpgrade => !HasShipHealthUpgrade && Balance >= ShipHealthUpgradeCost;
		public float DrillSpeed => HasDrillUpgrade ? DrillUpgradeMultiplier : 1f;
		public int ShipHealthBonus => HasShipHealthUpgrade ? ShipHealthUpgradeBonus : 0;

		public GamestateModel(int savedBalance, bool hasDrillUpgrade = false, bool hasShipHealthUpgrade = false)
		{
			Balance = Math.Max(0, savedBalance);
			HasDrillUpgrade = hasDrillUpgrade;
			HasShipHealthUpgrade = hasShipHealthUpgrade;
		}

		public int CreditExtraction(int oreHaul)
		{
			int payout = Math.Clamp(oreHaul, 0, int.MaxValue - Balance);
			Balance += payout;
			return payout;
		}

		public bool TryBuyDrillUpgrade()
		{
			if (!CanBuyDrillUpgrade)
				return false;

			Balance -= DrillUpgradeCost;
			HasDrillUpgrade = true;
			return true;
		}

		public bool TryBuyShipHealthUpgrade()
		{
			if (!CanBuyShipHealthUpgrade)
				return false;

			Balance -= ShipHealthUpgradeCost;
			HasShipHealthUpgrade = true;
			return true;
		}

		public bool UpdateShipProximity(bool isAtShip)
		{
			bool returnedToShip = isAtShip && !wasAtShip;
			wasAtShip = isAtShip;
			return returnedToShip;
		}
	}
}

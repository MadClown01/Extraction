using System;
using Domain;

namespace Models
{
	public class GamestateModel
	{
		private bool wasAtShip = true;

		public int Balance { get; private set; }
		public TechUpgrade OwnedTech { get; private set; }
		public bool HasWon => HasTech(TechUpgrade.Ultimate);
		public float DrillSpeed => 1f + GetTechBonus(TechBranch.Drill) / 100f;
		public float MovementSpeed => 1f + GetTechBonus(TechBranch.Movement) / 100f;
		public int ShipHealthBonus => GetTechBonus(TechBranch.Ship);

		public GamestateModel(int balance, TechUpgrade ownedTech = TechUpgrade.None)
		{
			Balance = Math.Max(0, balance);
			OwnedTech = ownedTech;
		}

		public int CreditExtraction(int oreHaul)
		{
			int payout = Math.Clamp(oreHaul, 0, int.MaxValue - Balance);
			Balance += payout;
			return payout;
		}

		public bool HasTech(TechUpgrade upgrade)
		{
			return (OwnedTech & upgrade) == upgrade;
		}

		public bool TryBuyTech(TechUpgrade upgrade)
		{
			foreach (var node in TechTree.Nodes)
			{
				if (node.Upgrade != upgrade || HasTech(upgrade) || !HasTech(node.Prerequisites) || Balance < node.Cost)
					continue;

				Balance -= node.Cost;
				OwnedTech |= upgrade;
				return true;
			}

			return false;
		}

		private int GetTechBonus(TechBranch branch)
		{
			int bonus = 0;
			foreach (var node in TechTree.Nodes)
			{
				if (node.Branch == branch && HasTech(node.Upgrade))
					bonus += node.Bonus;
			}

			return bonus;
		}

		public bool UpdateShipProximity(bool isAtShip)
		{
			bool returnedToShip = isAtShip && !wasAtShip;
			wasAtShip = isAtShip;
			return returnedToShip;
		}
	}
}

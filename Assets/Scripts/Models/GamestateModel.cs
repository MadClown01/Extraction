using System;
using Domain;

namespace Models
{
	public class GamestateModel
	{
		private TechUpgrade ownedTech;

		public int Balance { get; private set; }
		public bool HasWon => HasTech(TechUpgrade.Ultimate);
		public float DrillSpeed => 1f + GetTechBonus(TechBranch.Drill) / 100f;
		public float MovementSpeed => 1f + GetTechBonus(TechBranch.Movement) / 100f;
		public int ShipHealthBonus => GetTechBonus(TechBranch.Ship);

		public int CreditMoney(int amount)
		{
			int credit = Math.Clamp(amount, 0, int.MaxValue - Balance);
			Balance += credit;
			return credit;
		}

		public bool HasTech(TechUpgrade upgrade)
		{
			return (ownedTech & upgrade) == upgrade;
		}

		public bool CanBuyTech(TechNode node)
		{
			return !HasTech(node.Upgrade) && HasTech(node.Prerequisites) && Balance >= node.Cost;
		}

		public bool TryBuyTech(TechUpgrade upgrade)
		{
			foreach (var node in TechTree.Nodes)
			{
				if (node.Upgrade != upgrade || !CanBuyTech(node))
					continue;

				Balance -= node.Cost;
				ownedTech |= upgrade;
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
	}
}

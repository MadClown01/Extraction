using System;
using System.Collections.Generic;

namespace Domain
{
	[Flags]
	public enum TechUpgrade
	{
		None = 0,
		DrillI = 1 << 0,
		DrillII = 1 << 1,
		DrillIII = 1 << 2,
		ShipI = 1 << 3,
		ShipII = 1 << 4,
		ShipIII = 1 << 5,
		MovementI = 1 << 6,
		MovementII = 1 << 7,
		MovementIII = 1 << 8,
		Ultimate = 1 << 9
	}

	public enum TechBranch
	{
		Drill,
		Ship,
		Movement,
		Ultimate
	}

	public readonly struct TechNode
	{
		public readonly TechUpgrade Upgrade;
		public readonly TechBranch Branch;
		public readonly int Tier;
		public readonly int Cost;
		public readonly int Bonus;
		public readonly TechUpgrade Prerequisites;

		public TechNode(TechUpgrade upgrade, TechBranch branch, int tier, int cost, int bonus,
			TechUpgrade prerequisites = TechUpgrade.None)
		{
			Upgrade = upgrade;
			Branch = branch;
			Tier = tier;
			Cost = cost;
			Bonus = bonus;
			Prerequisites = prerequisites;
		}
	}

	public static class TechTree
	{
		public static IReadOnlyList<TechNode> Nodes { get; } = Array.AsReadOnly(new[]
		{
			new TechNode(TechUpgrade.DrillI, TechBranch.Drill, 1, 5, 50),
			new TechNode(TechUpgrade.DrillII, TechBranch.Drill, 2, 12, 35, TechUpgrade.DrillI),
			new TechNode(TechUpgrade.DrillIII, TechBranch.Drill, 3, 24, 40, TechUpgrade.DrillII | TechUpgrade.MovementI),
			new TechNode(TechUpgrade.ShipI, TechBranch.Ship, 1, 8, 25),
			new TechNode(TechUpgrade.ShipII, TechBranch.Ship, 2, 16, 25, TechUpgrade.ShipI),
			new TechNode(TechUpgrade.ShipIII, TechBranch.Ship, 3, 30, 35, TechUpgrade.ShipII | TechUpgrade.MovementI),
			new TechNode(TechUpgrade.MovementI, TechBranch.Movement, 1, 6, 15),
			new TechNode(TechUpgrade.MovementII, TechBranch.Movement, 2, 14, 15, TechUpgrade.MovementI),
			new TechNode(TechUpgrade.MovementIII, TechBranch.Movement, 3, 26, 20, TechUpgrade.MovementII),
			new TechNode(TechUpgrade.Ultimate, TechBranch.Ultimate, 1, 50, 0,
				TechUpgrade.DrillIII | TechUpgrade.ShipIII | TechUpgrade.MovementIII)
		});
	}
}

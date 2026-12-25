using System;

namespace Models
{
	public class ShipHealthModel
	{
		private const double SecondWaveStart = 50;
		private const int FirstWaveDamagePerSecond = 1;
		private const int SecondWaveDamagePerSecond = 2;

		private double elapsedTime;

		public int MaxHealth { get; }
		public int CurrentHealth { get; private set; }
		public bool IsDestroyed => CurrentHealth == 0;
		public int HealthChangePerSecond
		{
			get
			{
				if (IsDestroyed)
					return 0;

				return elapsedTime < SecondWaveStart ? -FirstWaveDamagePerSecond : -SecondWaveDamagePerSecond;
			}
		}

		public ShipHealthModel(int maxHealth)
		{
			MaxHealth = maxHealth;
			CurrentHealth = maxHealth;
		}

		public bool AdvanceTime(float deltaTime)
		{
			if (IsDestroyed)
				return false;

			int previousHealth = CurrentHealth;
			int previousRate = HealthChangePerSecond;
			elapsedTime += deltaTime;
			double firstWaveTime = Math.Min(elapsedTime, SecondWaveStart);
			double secondWaveTime = Math.Max(0, elapsedTime - SecondWaveStart);
			double damage = firstWaveTime * FirstWaveDamagePerSecond + secondWaveTime * SecondWaveDamagePerSecond;
			CurrentHealth = MaxHealth - (int)Math.Min(MaxHealth, damage);
			return CurrentHealth != previousHealth || HealthChangePerSecond != previousRate;
		}
	}
}

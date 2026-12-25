using System;

namespace Models
{
	public class ShipHealthModel
	{
		private const double FirstWaveStart = 20;
		private const double SecondWaveStart = 50;
		private const int FirstWaveDamagePerSecond = 1;
		private const int SecondWaveDamagePerSecond = 2;

		private double elapsedTime;

		public int MaxHealth { get; }
		public int CurrentHealth { get; private set; }
		public int HealthChangePerSecond
		{
			get
			{
				if (CurrentHealth == 0 || elapsedTime < FirstWaveStart)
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
			if (CurrentHealth == 0)
				return false;

			int previousHealth = CurrentHealth;
			int previousRate = HealthChangePerSecond;
			elapsedTime += deltaTime;
			double firstWaveTime = Math.Clamp(elapsedTime - FirstWaveStart, 0, SecondWaveStart - FirstWaveStart);
			double secondWaveTime = Math.Max(0, elapsedTime - SecondWaveStart);
			double damage = firstWaveTime * FirstWaveDamagePerSecond + secondWaveTime * SecondWaveDamagePerSecond;
			CurrentHealth = MaxHealth - (int)Math.Min(MaxHealth, damage);
			return CurrentHealth != previousHealth || HealthChangePerSecond != previousRate;
		}
	}
}

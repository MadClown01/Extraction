namespace Models
{
	public class GamestateModel
	{
		public int money = 0;

		public GamestateModel()
		{
			money = 0;
		}

		public void Update()
		{
			money += 1;
		}
	}
}
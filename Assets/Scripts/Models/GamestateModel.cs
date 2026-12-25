namespace Models
{
	public class GamestateModel
	{
		public int money = 0;
		private bool wasAtShip = true;

		public GamestateModel()
		{
			money = 0;
		}

		public void Update()
		{
			money += 1;
		}

		public bool UpdateShipProximity(bool isAtShip)
		{
			bool returnedToShip = isAtShip && !wasAtShip;
			wasAtShip = isAtShip;
			return returnedToShip;
		}
	}
}

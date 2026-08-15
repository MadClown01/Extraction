using Domain;

namespace Models
{
	public class TileModel
	{
		public int X { get; private set; }
		public int Y { get; private set; }
		public TileTypeEnum Type { get; private set; }

		public TileModel(int x, int y, TileTypeEnum type)
		{
			X = x;
			Y = y;
			Type = type;
		}

		public void Mine()
		{
		}
	}
}

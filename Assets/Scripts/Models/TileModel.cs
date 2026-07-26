using Domain;

namespace Models
{
	public class TileModel
	{
		public TileTypeEnum Type { get; private set; }

		public TileModel(int x, int y, TileTypeEnum type)
		{
			Type = type;
		}

		public void Mine()
		{
			if (Type == TileTypeEnum.Rock)
			{
				Type = TileTypeEnum.Air;
			}
		}
	}
}

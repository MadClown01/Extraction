using Domain;

namespace Models
{
	public class TileModel
	{
		public GridPosition GridPosition { get; }
		public TileTypeEnum Type { get; }

		public TileModel(GridPosition gridPosition, TileTypeEnum type)
		{
			GridPosition = gridPosition;
			Type = type;
		}

		public void Mine()
		{
		}
	}
}

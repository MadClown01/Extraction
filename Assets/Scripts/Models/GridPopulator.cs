using Domain; 

namespace Models
{
	public class GridPopulator
	{
		public GridPopulator(GridModel gridModel, int width, int height)
		{
			TileModel[,] blocks = new TileModel[width, height];
			var random = new System.Random();

			for (int x = 0; x < width; x++)
			{
				for (int y = 0; y < height; y++)
				{
					var rng = random.Next(0, 100);
					TileTypeEnum tileType;
					if (rng < 10)
					{
						tileType = TileTypeEnum.Ore;
					}
					else
					{
						tileType = TileTypeEnum.Rock;
					}
					var gridPosition = new GridPosition(x, y);
					TileModel block = new TileModel(gridPosition, tileType);
					blocks[x, y] = block;
				}
			}

			gridModel.Blocks = blocks;
		}
	}
}

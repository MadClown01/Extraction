using Domain; 

namespace Models
{
	public class GridPopulator
	{
		public GridPopulator(GridModel gridModel, int width, int height)
		{
			TileModel[,] blocks = new TileModel[width, height];

			for (int x = 0; x < width; x++)
			{
				for (int y = 0; y < height; y++)
				{
					var rng = new System.Random().Next(0, 100);

					TileModel block;
					if (rng < 10)
					{
						block = new TileModel(x, y, TileTypeEnum.Ore);
						
					}
					else
					{
						block = new TileModel(x, y, TileTypeEnum.Rock);
					}
					blocks[x, y] = block;
				}
			}

			gridModel.Blocks = blocks;
		}
	}
}

using System;
using Domain;

namespace Models
{
	public static class GridPopulator
	{
		public static TileModel[,] CreateTiles(int width, int height)
		{
			TileModel[,] blocks = new TileModel[width, height];
			var random = new Random();

			for (int x = 0; x < width; x++)
			{
				for (int y = 0; y < height; y++)
				{
					var type = random.Next(100) < 10 ? TileTypeEnum.Ore : TileTypeEnum.Rock;
					blocks[x, y] = new TileModel(type);
				}
			}

			return blocks;
		}
	}
}

namespace Models
{
	public class GridModel
	{
		public TileModel[,] Blocks { get; }

		public GridModel(int width, int height)
		{
			Blocks = GridPopulator.CreateTiles(width, height);
		}
	}
}

namespace Models
{
	public class GridModel
	{
		public TileModel[,] Blocks { get; set; }

		public void ClearTile(TileModel tile)
		{
			var position = tile.GridPosition;
			Blocks[position.X, position.Y] = null;
		}
	}
}

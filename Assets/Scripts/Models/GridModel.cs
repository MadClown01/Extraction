namespace Models
{
    public class GridModel
    {
        public int Width { get; }
        public int Height { get; }

        private readonly TileModel[,] blocks;

        public GridModel(int width, int height)
        {
            Width = width;
            Height = height;
            blocks = new TileModel[width, height];

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    TileModel block = new TileModel(x, y, TileTypeEnum.Rock);
                    blocks[x, y] = block;
                }
            }
        }
    }
}

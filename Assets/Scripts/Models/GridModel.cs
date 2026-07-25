namespace Models
{
    public class GridModel
    {
        private readonly BlockModel[,] blocks;
        public GridModel(int width, int height)
        {
            blocks = new BlockModel[width, height];

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    BlockModel block = new BlockModel(x, y, BlockTypeEnum.Rock);
                    blocks[x, y] = block;
                }
            }
        }
    }
}

namespace Models
{
	public class BlockModel
	{
		public BlockTypeEnum Type { get; private set; }

		public BlockModel(int x, int y, BlockTypeEnum type)
		{
			Type = type;
		}
	}
}

using UnityEngine;

public class GridController : MonoBehaviour
{
	public int width = 10;
	public int height = 10;

	public Block BlockPrefab;

	private Block[,] blocks;

	public void Awake()
	{
		blocks = new Block[width, height];

		for (int x = 0; x < width; x++)
		{
			for (int y = 0; y < height; y++)
			{
                Vector3 position = new Vector3(x, y, 0);
                Block block = Instantiate(BlockPrefab, position, Quaternion.identity, transform);
                blocks[x, y] = block;
            }
		}
	}
}

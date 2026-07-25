using UnityEngine;

public class Block : MonoBehaviour
{
	public BlockTypeEnum Type { get; private set; }

	public Block(BlockTypeEnum type)
	{
		Type = type;
	}
}
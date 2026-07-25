using UnityEngine;

namespace Logic
{
    public class Block
    {
        public BlockTypeEnum Type { get; private set; }

        public Block(BlockTypeEnum type)
        {
            Type = type;
        }
    }
}
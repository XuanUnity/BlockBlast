using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName ="Block", fileName ="DataBlock")]
public class BlockData : ScriptableObject
{
    public List<BlockDataDetail> blocks = new List<BlockDataDetail>();
}

[System.Serializable]
public class BlockDataDetail
{
    public string idBlock;
    public Sprite sprite;
    public BlockType type;
}

public enum BlockType
{
    Yellow,
    Green,
    Blue,
    Red,
}

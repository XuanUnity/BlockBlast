using UnityEngine;

public class Block : MonoBehaviour
{
    [SerializeField] private Transform posStart;


    private string idBlock;
    BlockType type;

    [SerializeField] private bool[,] blockInfo = new bool[4, 4];

 
    public void InitData(BlockDataDetail blockDataDetail)
    {
        idBlock = blockDataDetail.idBlock;
        type = blockDataDetail.type;
    }

    public void SetPosition()
    {
        transform.position = posStart.position;
    }
    public void SetPosCell(Cell cell)
    {
        transform.position = cell.transform.position;
    }

}

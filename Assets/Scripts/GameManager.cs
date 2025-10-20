using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("Manager")]
    [SerializeField] private GridManager grid;
    [SerializeField] private BlockManager block;

    [Header("Block")]
    private Block blockCurrent;
    private Cell cellCurrent;
    private bool isBlockOnCell;
    private void Start()
    {
        StartGame();
    }

    private void Update()
    {
        InputBlock();
    }


    public void StartGame()
    {
        grid.GeneratorMap();
    }

    public void InputBlock()
    {
        if(Input.GetMouseButtonDown(0))
        {
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Vector2 mouse = new Vector2(mousePos.x, mousePos.y);
            RaycastHit2D hit = Physics2D.Raycast(mouse, Vector2.down);

            if(hit.collider != null)
            {
                blockCurrent = hit.collider.GetComponent<Block>();

                if(blockCurrent != null )
                {
                    blockCurrent.transform.localScale = new Vector3(0.6f, 0.6f, 1);
                    blockCurrent.transform.position = mouse;
                }

            }
        }

        if (Input.GetMouseButton(0))
        {
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Vector2 mouse = new Vector2(mousePos.x, mousePos.y);
            if (blockCurrent != null)
            {
                blockCurrent.transform.position = mouse;
                if(CheckOnCell(mouse))
                {
                    isBlockOnCell = true;
                }
            }
        }

        if(Input.GetMouseButtonUp(0))
        {
            if(blockCurrent != null && !isBlockOnCell)
            {
                blockCurrent.transform.localScale = new Vector3(0.3f, 0.3f, 1);
                blockCurrent.SetPosition();
                blockCurrent = null;
                isBlockOnCell = false;
            }
            if(isBlockOnCell && blockCurrent != null)
            {
                blockCurrent.SetPosCell(cellCurrent);
                cellCurrent = null;
                blockCurrent = null;
                isBlockOnCell = false;
            }
        }
    }

    public bool CheckOnCell(Vector2 mouse)
    {
        for(int r = 0;r<grid.Row;r++)
            for(int c = 0;c<grid.Col;c++)
            {
                if (Vector2.Distance(mouse, new Vector2(grid.GetCell[r, c].transform.position.x, grid.GetCell[r, c].transform.position.y)) <= 0.5f)
                {
                    if(cellCurrent != null)
                        cellCurrent.SetActiveBlock(false);
                    cellCurrent = grid.GetCell[r, c];
                    cellCurrent.SetActiveBlock(true);
                    return true;
                }
            }

        return false;
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.U2D.Aseprite;
using UnityEngine;
using UnityEngine.PlayerLoop;

public class GridManager : MonoBehaviour
{
    [Header("Cell")]
    [SerializeField] private Cell cellPrefabs;
    [SerializeField] private Transform cellParent;
    private Cell[,] cells;
    private int rowCurrent;
    private int colCurrent;
    private bool isRow;
    private bool isCol;
    [SerializeField] private float cellDistance;

    [Header("Level Data")]
    [SerializeField] private LevelData levelData;
    [SerializeField] private int indexCurrentLevel = 0;

    public Cell[,] GetCell => cells;
    public int Row => rowCurrent;
    public int Col => colCurrent;


    public void GeneratorMap()
    {
        rowCurrent = levelData.levels[indexCurrentLevel].row;
        colCurrent = levelData.levels[indexCurrentLevel].col;

        if (rowCurrent % 2 == 0) isRow = true;
        if (colCurrent % 2 == 0) isCol = true;

        cells = new Cell[rowCurrent,colCurrent];

        for(int i =0; i<rowCurrent ; i++)
            for(int j =0; j<colCurrent ; j++)
            {
                Cell newCell = PoolingManager.Spawn(cellPrefabs,Vector3.zero, Quaternion.identity, cellParent);
                newCell.transform.position = GetPosition(i, j);
                cells[i,j] = newCell;
            }
    }

    public Vector3 GetPosition(int row, int col)
    {
        Vector3 pos = Vector3.zero;
        int r = rowCurrent / 2;
        int c = colCurrent / 2;

        pos.x = (row - r)*cellDistance;
        if(isRow) pos.x = pos.x + cellDistance/2;

        pos.y = (col - c)*cellDistance;
        if(isCol) pos.y = pos.y + cellDistance/2;

        return pos;
    }
}

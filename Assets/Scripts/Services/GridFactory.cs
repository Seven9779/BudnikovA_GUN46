using System;
using UnityEngine;


public class GridFactory
{
    public CellModel[,] CreateGrid(int width, int height)
    {
        CellModel[,] cells = new CellModel[width, height];

        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                Vector2Int gridPosition = new Vector2Int(i, j);
                Vector3 worldPosition = new Vector3(i * 2, 0, j * 2);

                cells[i, j] = new CellModel(gridPosition, worldPosition);
            }
        }

        return cells;
    }
}
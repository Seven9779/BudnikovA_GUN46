using System;
using UnityEngine;


public class GridFactory
{
    public Cell[,] CreateGrid(int width, int height)
    {
        Cell[,] cells = new Cell[width, height];

        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                Vector3Int position = new Vector3Int(i * 2, 0, j * 2);

                cells[i, j] = new Cell(position);
            }
        }

        return cells;
    }
}
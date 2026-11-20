using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class GridManager
{
    private Cell[,] _cells;
    private int _gridWidth;
    private int _gridHeight;
    
    private GridFactory _gridFactory;

    [Inject]
    public void Construct(GridFactory gridFactory)
    {
       _gridFactory = gridFactory;
    }
    
    public Cell[,] CreateGrid(int width, int height)
    {
        _gridWidth = width;
        _gridHeight = height;
        _cells = _gridFactory.CreateGrid(width, height);
        
        return _cells;
    }
    
    private Vector3Int GetDirection(NeighbourType direction)
    {
        return direction switch
        {
            NeighbourType.Left  => new Vector3Int(-2, 0, 0),
            NeighbourType.Right => new Vector3Int(2, 0, 0),
            NeighbourType.Up    => new Vector3Int(0, 0, 2),
            NeighbourType.Down  => new Vector3Int(0, 0, -2),
            _ => Vector3Int.zero
        };
    }
    
    public List<Cell> Neighbours(Cell cell)
    {
        List<Cell> neighbours = new List<Cell>();

        foreach (NeighbourType direction in Enum.GetValues(typeof(NeighbourType)))
        {
            Vector3Int offset = GetDirection(direction);
            Vector3Int position = cell.Position + offset;
            Cell neighbour = _cells[position.x, position.z];

            if (neighbour.IsFreeToMove())
            {
                neighbours.Add(neighbour);
            }
        }
        
        return neighbours;
    }

    public bool Exist(Vector3Int position)
    {
        if (position.x < 0 || position.x > _gridWidth*2-2 || position.z < 0 || position.z > _gridHeight*2-2) return false;
        
        return true;
    }
    
}

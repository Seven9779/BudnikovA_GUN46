using System;
using UnityEngine;
using Zenject;

public class Cell
{
    GridManager _gridManager;
    public Unit Unit { get; set; }
    
    [Inject]
    public void Construct(GridManager gridManager)
    {
        _gridManager = gridManager;
    }
    
    public Vector3Int Position { get; }
    
    public Cell(Vector3Int position)
    {
       Position = position;
    }

    public bool IsFreeToMove()
    {
        return _gridManager.Exist(Position);
    }
    
    public Cell GetNeighbour(int biasX, int biasZ)
    {
        return new Cell(new Vector3Int(Position.x + biasX, Position.z + biasZ));
    }
 
}
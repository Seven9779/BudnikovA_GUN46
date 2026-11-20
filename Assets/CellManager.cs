using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CellManager : MonoBehaviour
{
    private readonly Vector3Int[] _directions =
    {
        new Vector3Int(-2, 0, 0), // Left
        new Vector3Int(2, 0, 0), // Right
        new Vector3Int(0, 0, 2), // Up
        new Vector3Int(0, 0, -2) // Down
    };


    private void Start()
    {
    }


    // public Dictionary<Cell, NeighbourType> GetNeighbours(Cell cell)
    // {
    //     Dictionary<Cell, NeighbourType> neighbours =
    //         new Dictionary<Cell, NeighbourType>();
    //     
    //     foreach (NeighbourType direction in Enum.GetValues(typeof(NeighbourType)))
    //     {
    //         neighbours.Add();
    //         cell.transform.position += _directions[(int)direction];
    //     }
    //
    //     return neighbours;
    // }
    
   
}
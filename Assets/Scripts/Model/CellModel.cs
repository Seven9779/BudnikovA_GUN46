using System;
using UnityEngine;
using Zenject;

public class CellModel
{
    public CheckerModel CheckerModel { get; set; }

    public Vector2Int GridPosition { get; private set; }
    public Vector3 WorldPosition { get; private set; }


    public CellModel(Vector2Int gridPosition, Vector3 worldPosition)
    {
        GridPosition = gridPosition;
        WorldPosition = worldPosition;
    }
    

    public void SetChecker(CheckerModel checkerModel)
    {
        CheckerModel = checkerModel;
    }

    public void RemoveChecker(CheckerModel checkerModel)
    {
        CheckerModel = null;
    }
    
    
}
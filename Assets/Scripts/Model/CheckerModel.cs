using System;
using UnityEngine;

public class CheckerModel
{
    public bool IsQueen { get; private set; }
    public PlayerType Type { get; }

    public CellModel CellModel { get; private set; }
    public Vector2Int GridPosition => CellModel.GridPosition;
    public Vector3 WorldPosition => CellModel.WorldPosition;

    public event Action<CellModel> OnCheckerMove;
    public event Action<CheckerModel> OnDestroyChecker; 
    
    public event Action<CheckerModel> Captured;
    public event Action<CheckerModel> Restored;

    public CheckerModel(PlayerType type)
    {
        Type = type;
        IsQueen = false;
    }

    public void UpgradeToQueen()
    {
        IsQueen = true;
    }

    public void SetCell(CellModel cellModel)
    {
        CellModel = cellModel;
    }

    public void DestroyChecker(CheckerModel checkerModel)
    {
        OnDestroyChecker?.Invoke(checkerModel);
    }

    public void MoveTo(CellModel newCellModel)
    {
        CellModel.SetChecker(null);    
        newCellModel.SetChecker(this); 

        SetCell(newCellModel);
        OnCheckerMove?.Invoke(newCellModel);
    }
    
    public void Capture()
    {
        CellModel.SetChecker(null);   
        Captured?.Invoke(this);     
    }

    public void Restore(CellModel cell)
    {
        cell.SetChecker(this);
        SetCell(cell);
        Restored?.Invoke(this);
    }
    
}
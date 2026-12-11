using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;
using System.Linq;
using Game.Zenject;

public class BoardController : IInitializable
{
    private CellModel[,] _cells;

    private GridFactory _gridFactory;
    private GridSettings _gridSettings;

    public CellModel[,] Cells => _cells;

    public BoardController(
        GridFactory gridFactory,
        GridSettings gridSettings)
    {
        _gridFactory = gridFactory;
        _gridSettings = gridSettings;
    }

    public void Initialize()
    {
        _cells = _gridFactory.CreateGrid(
            _gridSettings.Width,
            _gridSettings.Height);
    }

    private Vector2Int GetDirection(NeighbourType direction)
    {
        return direction switch
        {
            NeighbourType.LeftUp => new Vector2Int(-1, 1),
            NeighbourType.RightUp => new Vector2Int(1, 1),
            NeighbourType.LeftDown  => new Vector2Int(-1, -1),
            NeighbourType.RightDown => new Vector2Int( 1, -1),
            _ => Vector2Int.zero
        };
    }

    private NeighbourType[] GetDirectionByType(PlayerType playerType)
    {
        return playerType switch
        {
            PlayerType.PlayerOne => new[] { NeighbourType.LeftUp, NeighbourType.RightUp },
            PlayerType.PlayerTwo => new[] { NeighbourType.LeftDown, NeighbourType.RightDown },
            _ => Array.Empty<NeighbourType>()
        };
    }

    public List<CellModel> ForwardNeighbours(CellModel cellModel, PlayerType playerType)
    {
        List<CellModel> neighbours = new List<CellModel>();

        foreach (NeighbourType direction in GetDirectionByType(playerType))
        {
            Vector2Int position = cellModel.GridPosition + GetDirection(direction);

            if (Exist(position))
            {
                CellModel neighbour = _cells[position.x, position.y];
                neighbours.Add(neighbour);
            }
        }
        
        return neighbours;
    }
    
    public List<CellModel> CaptureNeighbours(CellModel cellModel)
    {
        List<CellModel> neighbours = new List<CellModel>();

        foreach (NeighbourType direction in Enum.GetValues(typeof(NeighbourType)))
        {
            Vector2Int position = cellModel.GridPosition + GetDirection(direction);
            if (Exist(position))
            {
                CellModel neighbour = _cells[position.x, position.y];
                neighbours.Add(neighbour);
            }
            
        }
        
        return neighbours;
    }
    
    public CellModel GetCell(Vector2Int position)
    {
        int x = position.x;
        int y = position.y;
        if (Exist(position))
        {
            return _cells[x, y];
        }
        
        return null;
    }

    public CellModel GetBehindCell(CellModel currentCellModel, CellModel neighbourCellModel)
    {
        Vector2Int direction = neighbourCellModel.GridPosition - currentCellModel.GridPosition;

        Vector2Int behindPosition = neighbourCellModel.GridPosition + direction;

        return GetCell(behindPosition);
    }

    public bool Exist(Vector2Int position)
    {
        return position.x >= 0 && position.x < _gridSettings.Width && position.y >= 0 &&
               position.y < _gridSettings.Height;
    }
}
using UnityEngine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using Zenject;

public class MoveGenerator
{
    private readonly BoardController _boardController;

    public MoveGenerator(BoardController boardController)
    {
        _boardController = boardController;
    }
    
    public List<List<Move>> GetMoves(CellModel cellModel)
    {
        var result = new List<List<Move>>();

        FindCaptureSequences(cellModel.CheckerModel, cellModel, new List<Move>(), new HashSet<CheckerModel>(), result);

        if (result.Count > 0)
            return result;
        
        return GetRegularMove(cellModel)
            .Select(move => new List<Move> { move })
            .ToList();
    }

   
    private void FindCaptureSequences(
        CheckerModel mover,                
        CellModel current,                  
        List<Move> sequence,           
        HashSet<CheckerModel> captured,     
        List<List<Move>> result)       
    {
        bool jumped = false;

        foreach (CellModel neighbour in _boardController.CaptureNeighbours(current))
        {
            CheckerModel enemy = neighbour.CheckerModel;

            if (enemy == null || enemy.Type == mover.Type || captured.Contains(enemy))
                continue;

            CellModel behind = _boardController.GetBehindCell(current, neighbour);

            if (behind == null)
                continue;

            if (behind.CheckerModel != null && behind.CheckerModel != mover)
                continue;

            jumped = true;

            sequence.Add(new Move(current.GridPosition, behind.GridPosition));   
            captured.Add(enemy);

            FindCaptureSequences(mover, behind, sequence, captured, result);     

            captured.Remove(enemy);                                             
            sequence.RemoveAt(sequence.Count - 1);
        }

        
        if (!jumped && sequence.Count > 0)
            result.Add(new List<Move>(sequence));   
    }

   
    private List<Move> GetRegularMove(CellModel currentCellModel)
    {
        List<CellModel> neighbours = _boardController.ForwardNeighbours(currentCellModel.CheckerModel.CellModel, currentCellModel.CheckerModel.Type);
        List<Move> moves = new();

        foreach (var neighbour in neighbours)
        {
            if (neighbour.CheckerModel == null)
                moves.Add(new Move(currentCellModel.GridPosition, neighbour.GridPosition));
        }

        return moves;
    }

}
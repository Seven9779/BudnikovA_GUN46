using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class MovesController
{
    private BoardController _boardController;

    public MovesController(BoardController boardController)
    {
        _boardController = boardController;
    }

    public void Apply(List<Move> chain)
    {
        CheckerModel checkerModel = _boardController.GetCell(chain[0].From).CheckerModel;

        foreach (Move move in chain)
        {
            Vector2Int diff = move.To - move.From;

           
            if (Mathf.Abs(diff.x) == 2)
            {
                CellModel middle = _boardController.GetCell(move.From + diff / 2);
                middle.CheckerModel.DestroyChecker(checkerModel);
                middle.SetChecker(null);
                
            }

            checkerModel.MoveTo(_boardController.GetCell(move.To));
        }
    }
}
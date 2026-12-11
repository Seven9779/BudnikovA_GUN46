using System.Collections.Generic;
using UnityEngine;

public class MoveCommand : Command
{
    private readonly BoardController _boardController;
    private readonly List<Move> _chain;

    
    private CheckerModel _checker;
    private CellModel _startCell;
    private readonly List<(CheckerModel checker, CellModel cell)> _captured = new();

    public MoveCommand(BoardController boardController, List<Move> chain)
    {
        _boardController = boardController;
        _chain = chain;
    }

    public override void Execute()
    {
        _checker = _boardController.GetCell(_chain[0].From).CheckerModel;
        _startCell = _checker.CellModel;
        _captured.Clear();

        foreach (Move move in _chain)
        {
            Vector2Int diff = move.To - move.From;

           
            if (Mathf.Abs(diff.x) == 2)
            {
                CellModel middle = _boardController.GetCell(move.From + diff / 2);
                CheckerModel victim = middle.CheckerModel;

                if (victim != null)
                {
                    _captured.Add((victim, middle));   
                    victim.Capture();
                }
            }

            _checker.MoveTo(_boardController.GetCell(move.To));
        }
    }

    public override void Undo()
    {
        _checker.MoveTo(_startCell);

        foreach (var (victim, cell) in _captured)
            victim.Restore(cell);
    }
}
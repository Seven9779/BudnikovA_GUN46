using System;
using System.Collections.Generic;
using Zenject;

public class GameController : IInitializable
{
    private List<List<Move>> _availableMoves = new();

    private readonly BoardView _boardView;
    private readonly MoveGenerator _moveGenerator;
    private readonly CheckersController _checkersController;
    private readonly InputManager _input;
    private readonly CommandFactory _commandFactory;
    private readonly CommandInvoker _invoker;

    public GameController(
        BoardView boardView,
        MoveGenerator moveGenerator,
        CheckersController checkersController,
        InputManager input,
        CommandFactory commandFactory,
        CommandInvoker invoker)
    {
        _boardView = boardView;
        _moveGenerator = moveGenerator;
        _checkersController = checkersController;
        _input = input;
        _commandFactory = commandFactory;
        _invoker = invoker;
    }

    public void Initialize()
    {
        _boardView.CellClicked += OnCellClicked;
        _checkersController.CheckerClicked += OnCheckerClicked;
        _input.UndoPressed += OnUndo;
        _input.RedoPressed += OnRedo;
    }
    
    private void OnUndo()
    {
        _invoker.Undo();
        _availableMoves.Clear();
        _boardView.ClearFocus();
    }

    private void OnRedo()
    {
        _invoker.Redo();
        _availableMoves.Clear();
        _boardView.ClearFocus();
    }

    private void OnCellClicked(CellModel cellModel)
    {
        List<Move> chain = FindChain(cellModel);

        if (chain != null)
            _invoker.Execute(_commandFactory.CreateMove(chain));

        _availableMoves.Clear();
        _boardView.ClearFocus();
    }

    private List<Move> FindChain(CellModel clickedCellModel)
    {
        foreach (List<Move> chain in _availableMoves)
        {
            if (chain[chain.Count - 1].To == clickedCellModel.GridPosition)
                return chain;
        }

        return null;
    }
    
    public void OnCheckerClicked(CheckerModel checkerModel)
    {
        ShowMoves(checkerModel.CellModel);
    }
    
    private void ShowMoves(CellModel selectedCellModel)
    {
        _availableMoves = _moveGenerator.GetMoves(selectedCellModel);
        _boardView.ClearFocus();
        _boardView.EnableFocus(selectedCellModel.GridPosition); 

        foreach (List<Move> chain in _availableMoves)
            _boardView.EnableFocus(chain[chain.Count - 1].To);
    }
}
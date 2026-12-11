using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CommandFactory
{

    private readonly BoardController _boardController;

    public CommandFactory(BoardController boardController)
    {
        _boardController = boardController;
    }

    public Command CreateMove(List<Move> chain)
    {
        return new MoveCommand(_boardController, chain);
    }
}

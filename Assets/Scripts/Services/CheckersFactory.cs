using System.Collections.Generic;
using System.Reflection.Emit;
using UnityEngine;
using Zenject;


public class CheckersFactory
{
    private BoardController _boardController;
    private GridSettings _gridSettings;
    private DiContainer _container;

    [Inject]
    public void Construct(BoardController boardController, GridSettings gridSettings, DiContainer container)
    {
        _boardController = boardController;
        _gridSettings = gridSettings;
        _container = container;
    }

    public List<CheckerView> CreateCheckers(
        Material materialPlayerOne,
        Material materialPlayerTwo,
        GameObject prefab, Transform parent)
    {
        List<CheckerView> checkersItem = new List<CheckerView>();
        for (int i = 0; i < _gridSettings.Width; i++)
        {
            for (int j = 0; j < _gridSettings.Height; j++)
            {
                if ((i + j) % 2 != 0)
                {
                    PlayerType type;
                    Material material;

                    if (j < 3)
                    {
                        type = PlayerType.PlayerOne;
                        material = materialPlayerOne;
                    }
                    else if (j >= _gridSettings.Height - 3)
                    {
                        type = PlayerType.PlayerTwo;
                        material = materialPlayerTwo;
                    }
                    else
                    {
                        continue;
                    }

                  CheckerModel checkerModel = new CheckerModel(type);
                    
                    _boardController.Cells[i, j].SetChecker(checkerModel);
                    checkerModel.SetCell(_boardController.Cells[i, j]);
                   

                    GameObject obj = _container.InstantiatePrefab(
                        prefab,
                        _boardController.Cells[i, j].WorldPosition + new Vector3(0,1.08f,0),
                        Quaternion.identity, parent
                    );
                    
                   
                    
                    CheckerView view = obj.GetComponent<CheckerView>();
                    checkersItem.Add(view);
                    view.Initialize(material, checkerModel);
                }
            }
        }

        return checkersItem;
    }
}
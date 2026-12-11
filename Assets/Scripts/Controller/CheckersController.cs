using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class CheckersController : MonoBehaviour
{
    private List<CheckerView> _checkersItems;
    public event Action<CheckerModel> CheckerClicked;
    public List<CheckerView> CheckerItems => _checkersItems;
    
    CheckersFactory _checkersFactory;
    CheckerPaletteSettings _checkerPaletteSettings;
    [SerializeField] GameObject _checkerPrefab;

    [Inject]
    public void Construct(CheckersFactory checkersFactory, CheckerPaletteSettings checkerPaletteSettings)
    {
        _checkersFactory = checkersFactory;
        _checkerPaletteSettings = checkerPaletteSettings;
    }

    private void Start()
    {
        _checkersItems = _checkersFactory.CreateCheckers(_checkerPaletteSettings.OnePlayer, _checkerPaletteSettings.TwoPlayer,
            _checkerPrefab, transform);
        foreach (CheckerView item in _checkersItems)
            item.CheckerClickedEvent += checker => CheckerClicked?.Invoke(checker);
    }
    

}
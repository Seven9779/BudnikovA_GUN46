using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using Zenject;

public class GridView : MonoBehaviour
{
    [SerializeField] private GameObject _cellPrefab;
    
    private CellPaletteSettings _cellPaletteSettings;
    private GridManager _gridManager;
    private InputCell _inputCell;

    [Inject]
    public void Construct(GridManager gridManager, CellPaletteSettings cellPaletteSettings
    , InputCell inputCell)
    {
        _gridManager = gridManager;
        _cellPaletteSettings = cellPaletteSettings;
        _inputCell = inputCell;

    }

    private void OnEnable()
    {
        _inputCell.OnPointerClickEvent += OnCellClicked;
    }

    private void OnDisable()
    {
        _inputCell.OnPointerClickEvent -= OnCellClicked;
    }

    private void Start()
    {
        Cell[,] cells = _gridManager.CreateGrid(8,8);
        for (int i = 0; i < cells.GetLength(0); i++)
        {
            for (int j = 0; j < cells.GetLength(1); j++)
            {
                GameObject cell = Instantiate(_cellPrefab, (Vector3)cells[i,j].Position, Quaternion.identity, transform);
                Material mat = (j + i) % 2 != 0 ? _cellPaletteSettings.PrimaryCellMat : _cellPaletteSettings.SecondaryCellMat;
                cell.GetComponent<Renderer>().material = mat;
            }
        }
       
    }
    
    private void OnCellClicked(InputCell  cell)
    {
        
    }
}
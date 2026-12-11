using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class BoardView : MonoBehaviour
{
    [SerializeField] private GameObject _cellPrefab;
    
    private CellPaletteSettings _cellPaletteSettings;
    private BoardController _boardController;
    public event Action<CellModel> CellClicked;
    private readonly List<CellView> _cellItems = new();
    public IReadOnlyList<CellView> CellItems => _cellItems;
    private readonly Dictionary<Vector2Int, CellView> _byPosition = new();

    [Inject]
    public void Construct(BoardController boardController, CellPaletteSettings cellPaletteSettings)
    {
        _boardController = boardController;
        _cellPaletteSettings = cellPaletteSettings;
    }
    
    private void Start()
    {
        for (int i = 0; i < _boardController.Cells.GetLength(0); i++)
        {
            for (int j = 0; j < _boardController.Cells.GetLength(1); j++)
            {
                CellModel cellModelModel = _boardController.Cells[i, j];

                GameObject obj = Instantiate(_cellPrefab, (Vector3)cellModelModel.WorldPosition, Quaternion.identity, transform);

                Material mat = (i + j) % 2 != 0 ? _cellPaletteSettings.PrimaryCellMat : _cellPaletteSettings.SecondaryCellMat;
                obj.GetComponent<Renderer>().material = mat;

                CellView view = obj.GetComponent<CellView>();
                view.Initialize(cellModelModel);

                _cellItems.Add(view);
                _byPosition[cellModelModel.GridPosition] = view;
                view.CellClickedEvent += cell => CellClicked?.Invoke(cell);
            }
        }
       
    }
    
    public Vector3 GetWorldPosition(Vector2Int gridPosition)
    {
        return _byPosition[gridPosition].transform.position;
    }
    
    public void EnableFocus(Vector2Int gridPosition)
    {
        _byPosition[gridPosition].SetFocus(true);
    }
    
    public void ClearFocus()
    {
        foreach (CellView item in _cellItems)
            item.SetFocus(false);
    }
   
}
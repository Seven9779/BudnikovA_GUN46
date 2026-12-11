using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using Zenject;

public class CheckerView : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler, IPointerExitHandler
{
    
    private CheckerModel _checkerModel;
    private BoardView _boardView;
    public event Action<CheckerModel> CheckerClickedEvent;
    
    [Inject]
    public void Construct(BoardView boardView)
    {
        _boardView = boardView;
    }

    public void Initialize(Material mat, CheckerModel checkerModel)
    {
        GetComponent<Renderer>().material = mat;
        _checkerModel = checkerModel;
        _checkerModel.OnCheckerMove += MoveTo;
        _checkerModel.OnDestroyChecker += DestroyGameObject;
        _checkerModel.Captured += OnCaptured; 
        _checkerModel.Restored += OnRestored; 
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        Debug.Log("Enter");
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        CheckerClickedEvent?.Invoke(_checkerModel);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Debug.Log("Exit");
    }

  
    public void SetChecker(CheckerModel checkerModel)
    {
        _checkerModel = checkerModel;
    }
    
    
    private void MoveTo(CellModel cellModel)
    {
        Vector3 target = _boardView.GetWorldPosition(cellModel.GridPosition);
        transform.position = target + new Vector3(0,1.08f,0);
    }
    
    private void OnCaptured(CheckerModel _) => gameObject.SetActive(false);
    private void OnRestored(CheckerModel _) => gameObject.SetActive(true);
    
    private void OnDestroy()
    {
        if (_checkerModel == null)
            return;

        _checkerModel.OnCheckerMove -= MoveTo;
        _checkerModel.Captured -= OnCaptured;    
        _checkerModel.Restored -= OnRestored;     
    }

    private void DestroyGameObject(CheckerModel checkerModel)
    {
        Destroy(gameObject);
    }
}
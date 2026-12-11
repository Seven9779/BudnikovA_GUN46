using System;
using System.Reflection.Emit;
using UnityEngine;
using UnityEngine.EventSystems;
using Zenject;

public class CellView : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler, IPointerExitHandler
{
    [SerializeField] private GameObject _focus;
    [SerializeField] private GameObject _select;
    private CellModel _cellModel;
    
    public CellModel CellModel => _cellModel;
    public event Action<CellModel> CellClickedEvent;


    public void Initialize(CellModel cellModel)
    {
        _cellModel = cellModel;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
       
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        CellClickedEvent?.Invoke(_cellModel);
        Debug.Log("Click Cell!");
    }

    public void OnPointerExit(PointerEventData eventData)
    {
       
    }

    public void SetFocus(bool value)
    {
        _focus.SetActive(value);
    }

    public void SetSelect(Material mat)
    {
        _select.SetActive(true);
    }

    public void ResetSelect()
    {
        _select.SetActive(false);
    }
}
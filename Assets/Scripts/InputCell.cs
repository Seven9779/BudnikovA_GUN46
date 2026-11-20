using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class InputCell : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler, IPointerExitHandler
{
    [SerializeField] private GameObject _focus;
    [SerializeField] private GameObject _select;
    public event Action<InputCell> OnPointerClickEvent;
    
    public void OnPointerEnter(PointerEventData eventData)
    {
        _focus.SetActive(true);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        OnPointerClickEvent?.Invoke(this);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _focus.SetActive(false);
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

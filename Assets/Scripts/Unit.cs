using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class Unit : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler, IPointerExitHandler
{
    Cell Cell { get; set; }
    public event Action OnMoveEndCallback;
    [SerializeField] private float speed = 1f;
    
    public void OnPointerEnter(PointerEventData eventData)
    {
        
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        
    }

    public void OnPointerExit(PointerEventData eventData)
    {

    }

    private void Update()
    {
       
    }

    private void Move(Cell cell)
    {
        //transform.position = Vector3.MoveTowards(transform.position, cell.transform.position,  speed * Time.deltaTime);
        
        OnMoveEndCallback?.Invoke();
    }

}

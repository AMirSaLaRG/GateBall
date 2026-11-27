using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
public class TouchHoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public Action OnPress;
    public Action OnRelease;

    public void OnPointerDown(PointerEventData eventData)
    {
        OnPress?.Invoke();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        OnRelease?.Invoke();
    }
}

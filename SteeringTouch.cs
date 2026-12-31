using UnityEngine;using UnityEngine.EventSystems;using System;
public class SteeringTouch:MonoBehaviour,IPointerDownHandler,IDragHandler,IPointerUpHandler{
 public Action<float> onValue; RectTransform rect;float start;
 void Awake(){rect=GetComponent<RectTransform>();}
 public void OnPointerDown(PointerEventData e){start=e.position.x;onValue(0);}
 public void OnDrag(PointerEventData e){onValue(Mathf.Clamp((e.position.x-start)/100f,-1,1));}
 public void OnPointerUp(PointerEventData e){onValue(0);}
}

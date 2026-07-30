// Decompiled with JetBrains decompiler
// Type: UITouchPass
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
public class UITouchPass : 
  MonoBehaviour,
  IPointerClickHandler,
  IEventSystemHandler,
  IMoveHandler,
  IPointerDownHandler,
  IPointerUpHandler,
  IPointerEnterHandler,
  ISelectHandler,
  IDeselectHandler,
  ISubmitHandler,
  IInitializePotentialDragHandler,
  IBeginDragHandler,
  IEndDragHandler,
  IDragHandler,
  IScrollHandler
{
  private GameObject CacheGameObject;
  private List<RaycastResult> result = new List<RaycastResult>();

  public virtual void OnPointerClick(PointerEventData eventData)
  {
    this.PassEvent<IPointerClickHandler>((BaseEventData) eventData, ExecuteEvents.pointerClickHandler);
  }

  public virtual void OnPointerDown(PointerEventData eventData)
  {
    this.PassEvent<IPointerDownHandler>((BaseEventData) eventData, ExecuteEvents.pointerDownHandler);
    if (!Input.GetButtonDown("Submit"))
      return;
    ExecuteEvents.Execute<ISubmitHandler>(eventData.pointerCurrentRaycast.gameObject, (BaseEventData) eventData, ExecuteEvents.submitHandler);
  }

  public virtual void OnPointerUp(PointerEventData eventData)
  {
    this.PassEvent<IPointerUpHandler>((BaseEventData) eventData, ExecuteEvents.pointerUpHandler);
  }

  public virtual void OnPointerEnter(PointerEventData eventData)
  {
    this.PassEvent<IPointerEnterHandler>((BaseEventData) eventData, ExecuteEvents.pointerEnterHandler);
  }

  public virtual void OnSelect(BaseEventData eventData)
  {
    this.PassEvent<ISelectHandler>(eventData, ExecuteEvents.selectHandler);
  }

  public virtual void OnDeselect(BaseEventData eventData)
  {
    this.PassEvent<IDeselectHandler>(eventData, ExecuteEvents.deselectHandler);
  }

  public virtual void OnSubmit(BaseEventData eventData)
  {
    this.PassEvent<ISubmitHandler>(eventData, ExecuteEvents.submitHandler);
  }

  public virtual void OnMove(AxisEventData eventData)
  {
    this.PassEvent<IMoveHandler>((BaseEventData) eventData, ExecuteEvents.moveHandler);
  }

  public virtual void OnInitializePotentialDrag(PointerEventData eventData)
  {
    this.CacheGameObject = this.PassEvent<IInitializePotentialDragHandler>((BaseEventData) eventData, ExecuteEvents.initializePotentialDrag);
  }

  public virtual void OnBeginDrag(PointerEventData eventData)
  {
    this.PassEvent<IBeginDragHandler>((BaseEventData) eventData, ExecuteEvents.beginDragHandler);
  }

  public virtual void OnDrag(PointerEventData eventData)
  {
    ExecuteEvents.Execute<IDragHandler>(this.CacheGameObject, (BaseEventData) eventData, ExecuteEvents.dragHandler);
  }

  public virtual void OnEndDrag(PointerEventData eventData)
  {
    ExecuteEvents.Execute<IEndDragHandler>(this.CacheGameObject, (BaseEventData) eventData, ExecuteEvents.endDragHandler);
    this.CacheGameObject = (GameObject) null;
  }

  public virtual void OnScroll(PointerEventData eventData)
  {
    ExecuteEvents.Execute<IScrollHandler>(this.CacheGameObject, (BaseEventData) eventData, ExecuteEvents.scrollHandler);
  }

  private GameObject PassEvent<T>(BaseEventData data, ExecuteEvents.EventFunction<T> function) where T : IEventSystemHandler
  {
    PointerEventData eventData = data as PointerEventData;
    GameObject gameObject1 = eventData.pointerCurrentRaycast.gameObject ?? eventData.pointerDrag;
    EventSystem.current.RaycastAll(eventData, this.result);
    foreach (RaycastResult raycastResult in this.result)
    {
      GameObject gameObject2 = raycastResult.gameObject;
      if ((Object) gameObject2 != (Object) null && (Object) gameObject2 != (Object) gameObject1)
      {
        GameObject eventHandler = ExecuteEvents.GetEventHandler<T>(gameObject2);
        if ((bool) (Object) eventHandler)
        {
          if (!eventHandler.TryGetComponent<UITouchPass>(out UITouchPass _))
          {
            ExecuteEvents.Execute<T>(eventHandler, data, function);
            return eventHandler;
          }
        }
        else
        {
          Graphic component;
          if (gameObject2.TryGetComponent<Graphic>(out component) && component.raycastTarget)
            return (GameObject) null;
        }
      }
    }
    return (GameObject) null;
  }
}

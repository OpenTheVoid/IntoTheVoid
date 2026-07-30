// Decompiled with JetBrains decompiler
// Type: UIPointerEventTranslate
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
public class UIPointerEventTranslate : 
  MonoBehaviour,
  IPointerClickHandler,
  IEventSystemHandler,
  IPointerDownHandler,
  IPointerUpHandler,
  IBeginDragHandler,
  IDragHandler,
  IEndDragHandler
{
  public UIPointerEventTranslate.TranslateType translateType;
  public ScrollRect scrollRect;
  public GameObject otherGraphic;

  public void OnBeginDrag(PointerEventData eventData)
  {
    this.PassEvent<IBeginDragHandler>(eventData, ExecuteEvents.beginDragHandler);
  }

  public void OnDrag(PointerEventData eventData)
  {
    this.PassEvent<IDragHandler>(eventData, ExecuteEvents.dragHandler);
  }

  public void OnEndDrag(PointerEventData eventData)
  {
    this.PassEvent<IEndDragHandler>(eventData, ExecuteEvents.endDragHandler);
  }

  public void OnPointerClick(PointerEventData eventData)
  {
    this.PassEvent<IPointerClickHandler>(eventData, ExecuteEvents.pointerClickHandler);
  }

  public void OnPointerUp(PointerEventData eventData)
  {
    this.PassEvent<IPointerUpHandler>(eventData, ExecuteEvents.pointerUpHandler);
  }

  public void OnPointerDown(PointerEventData eventData)
  {
    this.PassEvent<IPointerDownHandler>(eventData, ExecuteEvents.pointerDownHandler);
  }

  public void PassEvent<T>(PointerEventData data, ExecuteEvents.EventFunction<T> function) where T : IEventSystemHandler
  {
    List<RaycastResult> raycastResultList = IPool<RaycastResult>.Get();
    EventSystem.current.RaycastAll(data, raycastResultList);
    if ((this.translateType & UIPointerEventTranslate.TranslateType.ScrollRect) != (UIPointerEventTranslate.TranslateType) 0 && (bool) (UnityEngine.Object) this.scrollRect)
    {
      switch (function)
      {
        case ExecuteEvents.EventFunction<IBeginDragHandler> _:
        case ExecuteEvents.EventFunction<IDragHandler> _:
        case ExecuteEvents.EventFunction<IEndDragHandler> _:
          if ((bool) (UnityEngine.Object) this.scrollRect)
          {
            ExecuteEvents.Execute<T>(this.scrollRect.gameObject, (BaseEventData) data, function);
            break;
          }
          break;
      }
    }
    if ((this.translateType & UIPointerEventTranslate.TranslateType.OtherUI) != (UIPointerEventTranslate.TranslateType) 0)
    {
      for (int index = 0; index < raycastResultList.Count; ++index)
      {
        GameObject gameObject = raycastResultList[index].gameObject;
        if (!((UnityEngine.Object) this.gameObject == (UnityEngine.Object) gameObject) && (!((UnityEngine.Object) this.otherGraphic != (UnityEngine.Object) null) || !((UnityEngine.Object) this.otherGraphic != (UnityEngine.Object) gameObject)))
        {
          ExecuteEvents.Execute<T>(raycastResultList[index].gameObject, (BaseEventData) data, function);
          break;
        }
      }
    }
    IPool<RaycastResult>.Release(raycastResultList);
  }

  [Flags]
  public enum TranslateType
  {
    ScrollRect = 1,
    OtherUI = 2,
    All = OtherUI | ScrollRect, // 0x00000003
  }
}

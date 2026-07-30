// Decompiled with JetBrains decompiler
// Type: UIPassThrough
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

#nullable disable
public class UIPassThrough : 
  MonoBehaviour,
  IPointerClickHandler,
  IEventSystemHandler,
  IPointerDownHandler,
  IPointerUpHandler
{
  public void OnPointerClick(PointerEventData eventData)
  {
    this.PassEvent<IPointerClickHandler>(eventData, ExecuteEvents.pointerClickHandler);
  }

  public void OnPointerDown(PointerEventData eventData)
  {
    this.PassEvent<IPointerDownHandler>(eventData, ExecuteEvents.pointerDownHandler);
  }

  public void OnPointerUp(PointerEventData eventData)
  {
    this.PassEvent<IPointerUpHandler>(eventData, ExecuteEvents.pointerUpHandler);
  }

  private void PassEvent<T>(PointerEventData data, ExecuteEvents.EventFunction<T> function) where T : IEventSystemHandler
  {
    List<RaycastResult> raycastResults = new List<RaycastResult>();
    EventSystem.current.RaycastAll(data, raycastResults);
    foreach (RaycastResult raycastResult in raycastResults)
    {
      if (!raycastResult.gameObject.transform.IsChildOf(this.transform))
      {
        PointerEventData eventData = new PointerEventData(EventSystem.current)
        {
          pointerId = data.pointerId,
          position = data.position,
          delta = data.delta,
          pressPosition = data.pressPosition,
          clickTime = data.clickTime,
          clickCount = data.clickCount,
          scrollDelta = data.scrollDelta,
          useDragThreshold = data.useDragThreshold,
          dragging = data.dragging,
          button = data.button,
          pointerCurrentRaycast = raycastResult
        };
        ExecuteEvents.Execute<T>(raycastResult.gameObject, (BaseEventData) eventData, function);
        break;
      }
    }
  }
}

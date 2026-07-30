// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.ScrollRectEx
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine.EventSystems;

#nullable disable
namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/ScrollRectEx")]
public class ScrollRectEx : ScrollRect
{
  private bool routeToParent;

  private void DoForParents<T>(Action<T> action) where T : IEventSystemHandler
  {
    for (Transform parent = this.transform.parent; (UnityEngine.Object) parent != (UnityEngine.Object) null; parent = parent.parent)
    {
      foreach (Component component in parent.GetComponents<Component>())
      {
        if (component is T t)
          action(t);
      }
    }
  }

  public override void OnInitializePotentialDrag(PointerEventData eventData)
  {
    this.DoForParents<IInitializePotentialDragHandler>((Action<IInitializePotentialDragHandler>) (parent => parent.OnInitializePotentialDrag(eventData)));
    base.OnInitializePotentialDrag(eventData);
  }

  public override void OnDrag(PointerEventData eventData)
  {
    if (this.routeToParent)
      this.DoForParents<IDragHandler>((Action<IDragHandler>) (parent => parent.OnDrag(eventData)));
    else
      base.OnDrag(eventData);
  }

  public override void OnBeginDrag(PointerEventData eventData)
  {
    this.routeToParent = !this.horizontal && (double) Math.Abs(eventData.delta.x) > (double) Math.Abs(eventData.delta.y) || !this.vertical && (double) Math.Abs(eventData.delta.x) < (double) Math.Abs(eventData.delta.y);
    if (this.routeToParent)
      this.DoForParents<IBeginDragHandler>((Action<IBeginDragHandler>) (parent => parent.OnBeginDrag(eventData)));
    else
      base.OnBeginDrag(eventData);
  }

  public override void OnEndDrag(PointerEventData eventData)
  {
    if (this.routeToParent)
      this.DoForParents<IEndDragHandler>((Action<IEndDragHandler>) (parent => parent.OnEndDrag(eventData)));
    else
      base.OnEndDrag(eventData);
    this.routeToParent = false;
  }

  public override void OnScroll(PointerEventData eventData)
  {
    this.routeToParent = !this.horizontal && (double) Math.Abs(eventData.scrollDelta.x) > (double) Math.Abs(eventData.scrollDelta.y) || !this.vertical && (double) Math.Abs(eventData.scrollDelta.x) < (double) Math.Abs(eventData.scrollDelta.y);
    if (this.routeToParent)
      this.DoForParents<IScrollHandler>((Action<IScrollHandler>) (parent => parent.OnScroll(eventData)));
    else
      base.OnScroll(eventData);
  }
}

// Decompiled with JetBrains decompiler
// Type: MyScrollRect
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI.Extensions;
using XLua;

#nullable disable
[LuaCallCSharp(GenFlag.No)]
public class MyScrollRect : ScrollRectEx
{
  private Action beginDrag;
  private Action onDrag;
  private Action endDrag;
  private Action endMove;
  private bool scrolling;

  public void AddBeginDragEvent(Action act)
  {
    if (act == null)
      return;
    Delegate[] invocationList = this.beginDrag?.GetInvocationList();
    if (!LinqExtensions.IsNullOrEmpty<Delegate>((IList<Delegate>) invocationList) && ((IEnumerable<Delegate>) invocationList).Contains<Delegate>((Delegate) act))
      return;
    this.beginDrag += act;
  }

  public void AddOnDragEvent(Action act)
  {
    if (act == null)
      return;
    Delegate[] invocationList = this.onDrag?.GetInvocationList();
    if (!LinqExtensions.IsNullOrEmpty<Delegate>((IList<Delegate>) invocationList) && ((IEnumerable<Delegate>) invocationList).Contains<Delegate>((Delegate) act))
      return;
    this.onDrag += act;
  }

  public void AddEndDragEvent(Action act)
  {
    if (act == null)
      return;
    Delegate[] invocationList = this.endDrag?.GetInvocationList();
    if (!LinqExtensions.IsNullOrEmpty<Delegate>((IList<Delegate>) invocationList) && ((IEnumerable<Delegate>) invocationList).Contains<Delegate>((Delegate) act))
      return;
    this.endDrag += act;
  }

  public void AddEndMoveEvent(Action act)
  {
    if (act == null)
      return;
    Delegate[] invocationList = this.endMove?.GetInvocationList();
    if (!LinqExtensions.IsNullOrEmpty<Delegate>((IList<Delegate>) invocationList) && ((IEnumerable<Delegate>) invocationList).Contains<Delegate>((Delegate) act))
      return;
    this.endMove += act;
  }

  public void RemoveBeginDragEvent(Action act)
  {
    if (act == null)
      return;
    Delegate[] invocationList = this.beginDrag?.GetInvocationList();
    if (LinqExtensions.IsNullOrEmpty<Delegate>((IList<Delegate>) invocationList) || !((IEnumerable<Delegate>) invocationList).Contains<Delegate>((Delegate) act))
      return;
    this.beginDrag -= act;
  }

  public void RemoveOnDragEvent(Action act)
  {
    if (act == null)
      return;
    Delegate[] invocationList = this.onDrag?.GetInvocationList();
    if (LinqExtensions.IsNullOrEmpty<Delegate>((IList<Delegate>) invocationList) || !((IEnumerable<Delegate>) invocationList).Contains<Delegate>((Delegate) act))
      return;
    this.onDrag -= act;
  }

  public void RemoveEndDragEvent(Action act)
  {
    if (act == null)
      return;
    Delegate[] invocationList = this.endDrag?.GetInvocationList();
    if (LinqExtensions.IsNullOrEmpty<Delegate>((IList<Delegate>) invocationList) || !((IEnumerable<Delegate>) invocationList).Contains<Delegate>((Delegate) act))
      return;
    this.beginDrag -= act;
  }

  public void RemoveEndMoveEvent(Action act)
  {
    if (act == null)
      return;
    Delegate[] invocationList = this.endMove?.GetInvocationList();
    if (LinqExtensions.IsNullOrEmpty<Delegate>((IList<Delegate>) invocationList) || !((IEnumerable<Delegate>) invocationList).Contains<Delegate>((Delegate) act))
      return;
    this.endMove -= act;
  }

  public void RemoveAllDragEvent()
  {
    this.beginDrag = (Action) null;
    this.onDrag = (Action) null;
    this.endDrag = (Action) null;
    this.endMove = (Action) null;
  }

  public override void OnBeginDrag(PointerEventData eventData)
  {
    Action beginDrag = this.beginDrag;
    if (beginDrag != null)
      beginDrag();
    base.OnBeginDrag(eventData);
  }

  public override void OnDrag(PointerEventData eventData)
  {
    Action onDrag = this.onDrag;
    if (onDrag != null)
      onDrag();
    base.OnDrag(eventData);
  }

  public override void OnEndDrag(PointerEventData eventData)
  {
    this.scrolling = true;
    Action endDrag = this.endDrag;
    if (endDrag != null)
      endDrag();
    base.OnEndDrag(eventData);
  }

  protected override void LateUpdate()
  {
    if (this.scrolling && this.velocity == Vector2.zero)
    {
      Action endMove = this.endMove;
      if (endMove != null)
        endMove();
      this.scrolling = false;
    }
    base.LateUpdate();
  }
}

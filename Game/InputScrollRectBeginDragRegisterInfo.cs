// Decompiled with JetBrains decompiler
// Type: InputScrollRectBeginDragRegisterInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XLua;

#nullable disable
[LuaCallCSharp(GenFlag.No)]
public class InputScrollRectBeginDragRegisterInfo : InputEventRegisterInfo<InputUIOnBeginDragEvent>
{
  public ScrollRect m_scroll;
  public UnityAction<PointerEventData> m_OnBeginDrag;

  public override void AddListener()
  {
    base.AddListener();
    if (!((UnityEngine.Object) this.m_scroll != (UnityEngine.Object) null) || this.m_OnBeginDrag == null)
      return;
    EventTrigger eventTrigger = this.m_scroll.gameObject.SafeAddComponent<EventTrigger>();
    EventTrigger.Entry entry = new EventTrigger.Entry()
    {
      eventID = EventTriggerType.BeginDrag
    };
    entry.callback.AddListener((UnityAction<BaseEventData>) (data => this.m_OnBeginDrag(data as PointerEventData)));
    eventTrigger.triggers.Add(entry);
  }

  public override void RemoveListener()
  {
    base.RemoveListener();
    if ((UnityEngine.Object) this.m_scroll != (UnityEngine.Object) null)
    {
      EventTrigger component = this.m_scroll.GetComponent<EventTrigger>();
      if ((UnityEngine.Object) component != (UnityEngine.Object) null)
        component.triggers.RemoveAll((Predicate<EventTrigger.Entry>) (e => e.eventID == EventTriggerType.BeginDrag));
    }
    this.m_scroll = (ScrollRect) null;
    this.m_OnBeginDrag = (UnityAction<PointerEventData>) null;
  }
}

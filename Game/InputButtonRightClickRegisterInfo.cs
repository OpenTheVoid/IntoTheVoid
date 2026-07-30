// Decompiled with JetBrains decompiler
// Type: InputButtonRightClickRegisterInfo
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
public class InputButtonRightClickRegisterInfo : InputEventRegisterInfo<InputUIOnRightClickEvent>
{
  public Button m_button;
  public UnityAction m_OnRightClick;

  public override void RemoveListener()
  {
    base.RemoveListener();
    EventTrigger component = this.m_button.GetComponent<EventTrigger>();
    if ((UnityEngine.Object) component != (UnityEngine.Object) null)
      component.triggers.RemoveAll((Predicate<EventTrigger.Entry>) (e => e.eventID == EventTriggerType.PointerClick));
    this.m_button = (Button) null;
    this.m_OnRightClick = (UnityAction) null;
  }

  public override void AddListener()
  {
    base.AddListener();
    EventTrigger eventTrigger = this.m_button.gameObject.SafeAddComponent<EventTrigger>();
    EventTrigger.Entry entry = new EventTrigger.Entry();
    entry.eventID = EventTriggerType.PointerClick;
    entry.callback.AddListener((UnityAction<BaseEventData>) (data =>
    {
      if (((PointerEventData) data).button != PointerEventData.InputButton.Right)
        return;
      UnityAction onRightClick = this.m_OnRightClick;
      if (onRightClick == null)
        return;
      onRightClick();
    }));
    eventTrigger.triggers.Add(entry);
  }
}

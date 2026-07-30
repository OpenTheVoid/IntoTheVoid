// Decompiled with JetBrains decompiler
// Type: JahroConsole.View.ValueDraggerComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
namespace JahroConsole.View;

internal class ValueDraggerComponent : MonoBehaviour
{
  public InputField InputField;
  public Selectable Slider;
  public Action<float> OnDragValueChanged = (Action<float>) (_param1 => { });
  public Action OnDragValueApply = (Action) (() => { });

  public string Value
  {
    get => this.InputField.text;
    set => this.InputField.text = value;
  }

  private void Awake()
  {
    EventTrigger eventTrigger = this.Slider.gameObject.AddComponent<EventTrigger>();
    EventTrigger.Entry entry1 = new EventTrigger.Entry();
    entry1.eventID = EventTriggerType.PointerUp;
    entry1.callback.AddListener(new UnityAction<BaseEventData>(this.OnPointerUp));
    eventTrigger.triggers.Add(entry1);
    EventTrigger.Entry entry2 = new EventTrigger.Entry();
    entry2.eventID = EventTriggerType.PointerDown;
    entry2.callback.AddListener(new UnityAction<BaseEventData>(this.OnPointerDown));
    eventTrigger.triggers.Add(entry2);
    EventTrigger.Entry entry3 = new EventTrigger.Entry();
    entry3.eventID = EventTriggerType.Drag;
    entry3.callback.AddListener(new UnityAction<BaseEventData>(this.OnPointerDrag));
    eventTrigger.triggers.Add(entry3);
  }

  private void OnPointerDrag(BaseEventData arg0)
  {
    PointerEventData pointerEventData = (PointerEventData) arg0;
    this.OnDragValueChanged(pointerEventData.position.x - pointerEventData.pressPosition.x);
  }

  private void OnPointerDown(BaseEventData arg0) => this.OnDragValueApply();

  private void OnPointerUp(BaseEventData arg0) => this.OnDragValueApply();
}

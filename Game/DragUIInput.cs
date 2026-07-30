// Decompiled with JetBrains decompiler
// Type: DragUIInput
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using XLua;

#nullable disable
[LuaCallCSharp(GenFlag.No)]
public class DragUIInput : 
  MonoBehaviour,
  IBeginDragHandler,
  IEventSystemHandler,
  IDragHandler,
  IEndDragHandler,
  IPointerDownHandler,
  IPointerUpHandler,
  LuaUIComponent
{
  private string m_UIEventKey;
  public InputEventRegisterInfo<InputUIOnBeginDragEvent> m_begionDrag;
  public InputEventRegisterInfo<InputUIOnDragEvent> m_onDrag;
  public InputEventRegisterInfo<InputUIOnEndDragEvent> m_endDrag;
  public InputEventRegisterInfo<InputUIOnMouseEvent> inputUIOnMouseEventDown;
  public InputEventRegisterInfo<InputUIOnMouseEvent> inputUIOnMouseEventUp;
  private InputDragHandleEvent handleEvent;
  private Action<bool> triggerEvent;
  private long beginEventID;
  private long onDragEventID;
  private long onEndDragEventID;
  private long onMouseDownEventID;
  private long onMouseUpEventID;
  private bool isCheckOverlap;
  private UITriggerComponent triggerComp;

  public int triggerNum => !(bool) (UnityEngine.Object) this.triggerComp ? 0 : this.triggerComp.triggersNum;

  public virtual void InitEvent(
    long uIEventKey,
    InputDragHandleEvent dragEvent,
    bool checkOverlap = false,
    Action<bool> triggerEve = null)
  {
    if (dragEvent == null)
    {
      LogManager.LogError("DragEvent Is Null");
    }
    else
    {
      this.beginEventID = UIIdGenerater.GetUIComponentID(uIEventKey);
      this.onDragEventID = UIIdGenerater.GetUIComponentID(uIEventKey);
      this.onEndDragEventID = UIIdGenerater.GetUIComponentID(uIEventKey);
      this.onMouseDownEventID = UIIdGenerater.GetUIComponentID(uIEventKey);
      this.onMouseUpEventID = UIIdGenerater.GetUIComponentID(uIEventKey);
      this.handleEvent = dragEvent;
      this.m_begionDrag = InputUIEventProxy.GetOnBeginDragListener(this.beginEventID, new InputEventHandle<InputUIOnBeginDragEvent>(this.OnBeginDragEvent));
      this.m_onDrag = InputUIEventProxy.GetOnDragListener(this.onDragEventID, new InputEventHandle<InputUIOnDragEvent>(this.OnDragEvent));
      this.m_endDrag = InputUIEventProxy.GetOnEndDragListener(this.onEndDragEventID, new InputEventHandle<InputUIOnEndDragEvent>(this.OnEndDragEvent));
      this.inputUIOnMouseEventDown = InputUIEventProxy.GetOnMouseListener(this.onMouseDownEventID, true, new InputEventHandle<InputUIOnMouseEvent>(this.OnMouseDownEvent));
      this.inputUIOnMouseEventUp = InputUIEventProxy.GetOnMouseListener(this.onMouseUpEventID, false, new InputEventHandle<InputUIOnMouseEvent>(this.OnMouseUpEvent));
      this.isCheckOverlap = checkOverlap;
      if (!this.isCheckOverlap)
        return;
      this.triggerComp = this.gameObject.GetComponent<UITriggerComponent>();
      bool resetSize = (UnityEngine.Object) this.triggerComp == (UnityEngine.Object) null;
      if ((UnityEngine.Object) this.triggerComp == (UnityEngine.Object) null)
        this.triggerComp = this.gameObject.AddComponent<UITriggerComponent>();
      this.triggerComp.Init(new Action<bool>(this.TriggerEvents), resetSize);
      this.triggerEvent = triggerEve;
    }
  }

  private void TriggerEvents(bool triggerEnter)
  {
    Action<bool> triggerEvent = this.triggerEvent;
    if (triggerEvent == null)
      return;
    triggerEvent(triggerEnter);
  }

  public void RemoveListener()
  {
    if (this.m_begionDrag != null)
      this.m_begionDrag.RemoveListener();
    if (this.m_onDrag != null)
      this.m_onDrag.RemoveListener();
    if (this.m_endDrag != null)
      this.m_endDrag.RemoveListener();
    if (this.inputUIOnMouseEventDown != null)
      this.inputUIOnMouseEventDown.RemoveListener();
    if (this.inputUIOnMouseEventUp != null)
      this.inputUIOnMouseEventUp.RemoveListener();
    if ((bool) (UnityEngine.Object) this.triggerComp)
      this.triggerComp.Dispose();
    this.handleEvent = (InputDragHandleEvent) null;
    this.triggerEvent = (Action<bool>) null;
  }

  public void OnBeginDrag(PointerEventData eventData)
  {
    InputUIEventProxy.DispatchBeginDragEvent(this.beginEventID, eventData);
  }

  public void OnDrag(PointerEventData eventData)
  {
    InputUIEventProxy.DispatchDragEvent(this.onDragEventID, eventData);
  }

  public void OnEndDrag(PointerEventData eventData)
  {
    InputUIEventProxy.DispatchEndDragEvent(this.onEndDragEventID, eventData);
  }

  public void OnPointerDown(PointerEventData eventData)
  {
    InputUIEventProxy.DispatchMouseEvent(this.onMouseDownEventID, true);
  }

  public void OnPointerUp(PointerEventData eventData)
  {
    InputUIEventProxy.DispatchMouseEvent(this.onMouseUpEventID, false);
  }

  public virtual void OnMouseDownEvent(InputUIOnMouseEvent inputEvent)
  {
    InputDragHandleEvent handleEvent = this.handleEvent;
    if (handleEvent == null)
      return;
    handleEvent(inputEvent.m_type, 0.0f, 0.0f, 0.0f, 0.0f);
  }

  public virtual void OnMouseUpEvent(InputUIOnMouseEvent inputEvent)
  {
    InputDragHandleEvent handleEvent = this.handleEvent;
    if (handleEvent == null)
      return;
    handleEvent(inputEvent.m_type, 0.0f, 0.0f, 0.0f, 0.0f);
  }

  public virtual void OnEndDragEvent(InputUIOnEndDragEvent inputEvent)
  {
    InputDragHandleEvent handleEvent = this.handleEvent;
    if (handleEvent == null)
      return;
    handleEvent(inputEvent.m_type, inputEvent.m_dragPosition.x, inputEvent.m_dragPosition.y, inputEvent.m_delta.x, inputEvent.m_delta.y);
  }

  public virtual void OnDragEvent(InputUIOnDragEvent inputEvent)
  {
    InputDragHandleEvent handleEvent = this.handleEvent;
    if (handleEvent == null)
      return;
    handleEvent(inputEvent.m_type, inputEvent.m_dragPosition.x, inputEvent.m_dragPosition.y, inputEvent.m_delta.x, inputEvent.m_delta.y);
  }

  public virtual void OnBeginDragEvent(InputUIOnBeginDragEvent inputEvent)
  {
    InputDragHandleEvent handleEvent = this.handleEvent;
    if (handleEvent == null)
      return;
    handleEvent(inputEvent.m_type, inputEvent.m_dragPosition.x, inputEvent.m_dragPosition.y, inputEvent.m_delta.x, inputEvent.m_delta.y);
  }
}

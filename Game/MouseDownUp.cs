// Decompiled with JetBrains decompiler
// Type: MouseDownUp
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.UI;
using UnityEngine;

#nullable disable
public class MouseDownUp : MonoBehaviour
{
  private long m_mouseDownEventID;
  private long m_mouseUpEventID;
  private InputEventRegisterInfo<InputUIOnMouseEvent> inputUIOnMouseEventDown;
  private InputEventRegisterInfo<InputUIOnMouseEvent> inputUIOnMouseEventUp;

  public virtual void InitEvent(long UIEventKey)
  {
    this.m_mouseDownEventID = UIIdGenerater.GetUIComponentID(UIEventKey);
    this.m_mouseUpEventID = UIIdGenerater.GetUIComponentID(UIEventKey);
    this.inputUIOnMouseEventDown = InputUIEventProxy.GetOnMouseListener(this.m_mouseDownEventID, true, new InputEventHandle<InputUIOnMouseEvent>(this.OnMouseDownEvent));
    this.inputUIOnMouseEventUp = InputUIEventProxy.GetOnMouseListener(this.m_mouseUpEventID, false, new InputEventHandle<InputUIOnMouseEvent>(this.OnMouseUpEvent));
  }

  public virtual void OnMouseDownEvent(InputUIOnMouseEvent inputEvent)
  {
  }

  public virtual void OnMouseUpEvent(InputUIOnMouseEvent inputEvent)
  {
  }

  public void DisposeEvent()
  {
    this.inputUIOnMouseEventDown?.RemoveListener();
    this.inputUIOnMouseEventUp?.RemoveListener();
    this.inputUIOnMouseEventDown = (InputEventRegisterInfo<InputUIOnMouseEvent>) null;
    this.inputUIOnMouseEventUp = (InputEventRegisterInfo<InputUIOnMouseEvent>) null;
  }

  private void OnMouseDown() => InputUIEventProxy.DispatchMouseEvent(this.m_mouseDownEventID, true);

  private void OnMouseUp() => InputUIEventProxy.DispatchMouseEvent(this.m_mouseUpEventID, false);
}

// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Input.VirtualControls.VirtualAxis
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.EventSystems;

#nullable disable
namespace Opsive.UltimateCharacterController.Input.VirtualControls;

public abstract class VirtualAxis : 
  VirtualControl,
  IPointerDownHandler,
  IEventSystemHandler,
  IPointerUpHandler
{
  [Tooltip("The name of the horizontal input axis.")]
  [SerializeField]
  protected string m_HorizontalInputName = "Horizontal";
  [Tooltip("The name of the vertical input axis.")]
  [SerializeField]
  protected string m_VerticalInputName = "Vertical";
  protected bool m_Pressed;
  protected Vector2 m_DeltaPosition;

  protected override void Awake()
  {
    base.Awake();
    if (!((Object) this.m_VirtualControlsManager != (Object) null))
      return;
    this.m_VirtualControlsManager.RegisterVirtualControl(this.m_HorizontalInputName, (VirtualControl) this);
    this.m_VirtualControlsManager.RegisterVirtualControl(this.m_VerticalInputName, (VirtualControl) this);
  }

  public virtual void OnPointerDown(PointerEventData data)
  {
    if (this.m_Pressed)
      return;
    this.m_Pressed = true;
    this.m_DeltaPosition = Vector2.zero;
  }

  public virtual void OnPointerUp(PointerEventData data)
  {
    if (!this.m_Pressed)
      return;
    this.m_Pressed = false;
    this.m_DeltaPosition = Vector2.zero;
  }
}

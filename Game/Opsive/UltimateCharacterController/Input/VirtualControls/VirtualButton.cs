// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Input.VirtualControls.VirtualButton
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.EventSystems;

#nullable disable
namespace Opsive.UltimateCharacterController.Input.VirtualControls;

public class VirtualButton : 
  VirtualControl,
  IPointerDownHandler,
  IEventSystemHandler,
  IPointerUpHandler
{
  [Tooltip("The name of the input.")]
  [SerializeField]
  protected string m_ButtonName;
  private bool m_Pressed;
  private int m_Frame;

  protected override void Awake()
  {
    if (string.IsNullOrEmpty(this.m_ButtonName))
    {
      Debug.LogError((object) $"Error: The virtual button {this.gameObject.name} cannot have an empty input name.");
    }
    else
    {
      base.Awake();
      if (!((Object) this.m_VirtualControlsManager != (Object) null))
        return;
      this.m_VirtualControlsManager.RegisterVirtualControl(this.m_ButtonName, (VirtualControl) this);
    }
  }

  public void OnPointerDown(PointerEventData data)
  {
    if (this.m_Pressed)
      return;
    this.m_Pressed = true;
    this.m_Frame = Time.frameCount;
  }

  public void OnPointerUp(PointerEventData data)
  {
    if (!this.m_Pressed)
      return;
    this.m_Pressed = false;
    this.m_Frame = Time.frameCount;
  }

  public override bool GetButton(InputBase.ButtonAction action)
  {
    if (action == InputBase.ButtonAction.GetButton)
      return this.m_Pressed;
    if (Time.frameCount - this.m_Frame > 0)
      return false;
    return action != InputBase.ButtonAction.GetButtonDown ? !this.m_Pressed : this.m_Pressed;
  }

  private void OnDestroy()
  {
    if (!((Object) this.m_VirtualControlsManager != (Object) null))
      return;
    this.m_VirtualControlsManager.UnregisterVirtualControl(this.m_ButtonName);
  }
}

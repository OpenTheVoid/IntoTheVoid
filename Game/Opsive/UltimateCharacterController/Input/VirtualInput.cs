// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Input.VirtualInput
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Input.VirtualControls;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Input;

public class VirtualInput : InputBase
{
  private VirtualControlsManager m_VirtualControlsManager;

  public void RegisterVirtualControlsManager(VirtualControlsManager virtualControlsManager)
  {
    this.m_VirtualControlsManager = virtualControlsManager;
  }

  public void UnregisterVirtualControlsManager()
  {
    this.m_VirtualControlsManager = (VirtualControlsManager) null;
  }

  public override float GetAxis(string name)
  {
    return (Object) this.m_VirtualControlsManager == (Object) null ? 0.0f : this.m_VirtualControlsManager.GetAxis(name);
  }

  public override float GetAxisRaw(string axisName)
  {
    return (Object) this.m_VirtualControlsManager == (Object) null ? 0.0f : this.m_VirtualControlsManager.GetAxis(axisName);
  }

  public override bool GetButton(string name, InputBase.ButtonAction action)
  {
    return !((Object) this.m_VirtualControlsManager == (Object) null) && this.m_VirtualControlsManager.GetButton(name, action);
  }
}

// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Input.VirtualControls.VirtualControl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Input.VirtualControls;

public abstract class VirtualControl : MonoBehaviour
{
  protected VirtualControlsManager m_VirtualControlsManager;

  protected virtual void Awake()
  {
    this.m_VirtualControlsManager = this.GetComponentInParent<VirtualControlsManager>();
    if (!((Object) this.m_VirtualControlsManager == (Object) null))
      return;
    Debug.LogError((object) "Error: Unable to find the VirtualControlsManager. This component must be a parent to the virtual input monitors.");
  }

  public virtual bool GetButton(InputBase.ButtonAction action) => false;

  public virtual float GetAxis(string name) => 0.0f;
}

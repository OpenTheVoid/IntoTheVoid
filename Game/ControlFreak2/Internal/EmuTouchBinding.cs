// Decompiled with JetBrains decompiler
// Type: ControlFreak2.Internal.EmuTouchBinding
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace ControlFreak2.Internal;

[Serializable]
public class EmuTouchBinding : InputBindingBase
{
  private int emuTouchId;

  public EmuTouchBinding(InputBindingBase parent = null)
    : base(parent)
  {
    this.enabled = false;
    this.emuTouchId = -1;
  }

  public void CopyFrom(EmuTouchBinding b)
  {
    if (b == null || !(this.enabled = b.enabled))
      return;
    this.Enable();
  }

  public void SyncState(TouchGestureBasicState touchState, InputRig rig)
  {
    if (!this.enabled || (UnityEngine.Object) rig == (UnityEngine.Object) null)
      return;
    rig.SyncEmuTouch(touchState, ref this.emuTouchId);
  }

  protected override bool OnIsEmulatingTouches() => this.enabled;
}

// Decompiled with JetBrains decompiler
// Type: ControlFreak2.Internal.MousePositionBinding
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace ControlFreak2.Internal;

[Serializable]
public class MousePositionBinding : InputBindingBase
{
  public int priority;

  public MousePositionBinding(InputBindingBase parent = null)
    : base(parent)
  {
    this.enabled = false;
    this.priority = 0;
  }

  public MousePositionBinding(int prio, bool enabled, InputBindingBase parent = null)
    : base(parent)
  {
    this.enabled = enabled;
    this.priority = prio;
  }

  public void CopyFrom(MousePositionBinding b)
  {
    if (b == null || !(this.enabled = b.enabled))
      return;
    this.Enable();
    this.priority = b.priority;
  }

  public void SyncPos(Vector2 pos, InputRig rig)
  {
    if (!this.enabled || (UnityEngine.Object) rig == (UnityEngine.Object) null)
      return;
    rig.mouseConfig.SetPosition(pos, this.priority);
  }

  protected override bool OnIsEmulatingMousePosition() => this.enabled;
}

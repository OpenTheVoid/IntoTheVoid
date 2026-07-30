// Decompiled with JetBrains decompiler
// Type: ControlFreak2.Internal.JoystickStateBinding
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace ControlFreak2.Internal;

[Serializable]
public class JoystickStateBinding : InputBindingBase
{
  public AxisBinding horzAxisBinding;
  public AxisBinding vertAxisBinding;
  public DirectionBinding dirBinding;

  public JoystickStateBinding(InputBindingBase parent = null)
    : base(parent)
  {
    this.enabled = false;
    this.horzAxisBinding = new AxisBinding((InputBindingBase) this);
    this.vertAxisBinding = new AxisBinding((InputBindingBase) this);
    this.dirBinding = new DirectionBinding((InputBindingBase) this);
  }

  public void CopyFrom(JoystickStateBinding b)
  {
    if (!(this.enabled = b.enabled))
      return;
    this.Enable();
    this.dirBinding.CopyFrom(b.dirBinding);
    this.horzAxisBinding.CopyFrom(b.horzAxisBinding);
    this.vertAxisBinding.CopyFrom(b.vertAxisBinding);
  }

  public void SyncJoyState(JoystickState state, InputRig rig)
  {
    if (state == null || !this.enabled || (UnityEngine.Object) rig == (UnityEngine.Object) null)
      return;
    Vector2 vector = state.GetVector();
    this.horzAxisBinding.SyncFloat(vector.x, InputRig.InputSource.Analog, rig);
    this.vertAxisBinding.SyncFloat(vector.y, InputRig.InputSource.Analog, rig);
    this.dirBinding.SyncDirectionState(state.GetDirState(), rig);
  }

  protected override bool OnIsBoundToAxis(string axisName, InputRig rig)
  {
    if (!this.enabled)
      return false;
    return this.horzAxisBinding.IsBoundToAxis(axisName, rig) || this.vertAxisBinding.IsBoundToAxis(axisName, rig) || this.dirBinding.IsBoundToAxis(axisName, rig);
  }

  protected override bool OnIsBoundToKey(KeyCode keyCode, InputRig rig)
  {
    if (!this.enabled)
      return false;
    return this.horzAxisBinding.IsBoundToKey(keyCode, rig) || this.vertAxisBinding.IsBoundToKey(keyCode, rig) || this.dirBinding.IsBoundToKey(keyCode, rig);
  }

  protected override void OnGetSubBindingDescriptions(
    BindingDescriptionList descList,
    UnityEngine.Object undoObject,
    string parentMenuPath)
  {
    descList.Add(this.horzAxisBinding, InputRig.InputSource.Analog, "Horizontal", parentMenuPath, undoObject);
    descList.Add(this.vertAxisBinding, InputRig.InputSource.Analog, "Vertical", parentMenuPath, undoObject);
    descList.Add((InputBindingBase) this.dirBinding, "Direction", parentMenuPath, undoObject);
  }
}

// Decompiled with JetBrains decompiler
// Type: ControlFreak2.Internal.ScrollDeltaBinding
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace ControlFreak2.Internal;

[Serializable]
public class ScrollDeltaBinding : InputBindingBase
{
  public AxisBinding deltaBinding;
  public DigitalBinding positiveDigitalBinding;
  public DigitalBinding negativeDigitalBinding;

  public ScrollDeltaBinding(InputBindingBase parent = null)
    : base(parent)
  {
    this.deltaBinding = new AxisBinding("Mouse ScrollWheel", false, (InputBindingBase) this);
    this.positiveDigitalBinding = new DigitalBinding((InputBindingBase) this);
    this.negativeDigitalBinding = new DigitalBinding((InputBindingBase) this);
  }

  public ScrollDeltaBinding(string axisName, bool enabled = false, InputBindingBase parent = null)
    : base(parent)
  {
    this.enabled = enabled;
    this.deltaBinding = new AxisBinding(axisName, enabled, (InputBindingBase) this);
    this.positiveDigitalBinding = new DigitalBinding((InputBindingBase) this);
    this.negativeDigitalBinding = new DigitalBinding((InputBindingBase) this);
  }

  public void CopyFrom(ScrollDeltaBinding b)
  {
    if (!(this.enabled = b.enabled))
      return;
    this.Enable();
    this.deltaBinding.CopyFrom(b.deltaBinding);
    this.positiveDigitalBinding.CopyFrom(b.positiveDigitalBinding);
    this.negativeDigitalBinding.CopyFrom(b.negativeDigitalBinding);
  }

  protected override void OnGetSubBindingDescriptions(
    BindingDescriptionList descList,
    UnityEngine.Object undoObject,
    string parentMenuPath)
  {
    descList.Add(this.deltaBinding, InputRig.InputSource.Scroll, "Delta Binding", parentMenuPath, undoObject);
    descList.Add((InputBindingBase) this.positiveDigitalBinding, "Positive Digital", parentMenuPath, undoObject);
    descList.Add((InputBindingBase) this.negativeDigitalBinding, "Negative Digital", parentMenuPath, undoObject);
  }

  public void SyncScrollDelta(int delta, InputRig rig)
  {
    if ((UnityEngine.Object) rig == (UnityEngine.Object) null || !this.enabled)
      return;
    this.deltaBinding.SyncScroll(delta, rig);
    if (delta == 0)
      return;
    if (delta > 0)
      this.positiveDigitalBinding.Sync(true, rig);
    else
      this.negativeDigitalBinding.Sync(true, rig);
  }

  protected override bool OnIsBoundToAxis(string axisName, InputRig rig)
  {
    if (!this.enabled)
      return false;
    return this.deltaBinding.IsBoundToAxis(axisName, rig) || this.positiveDigitalBinding.IsBoundToAxis(axisName, rig) || this.negativeDigitalBinding.IsBoundToAxis(axisName, rig);
  }

  protected override bool OnIsBoundToKey(KeyCode keyCode, InputRig rig)
  {
    if (!this.enabled)
      return false;
    return this.deltaBinding.IsBoundToKey(keyCode, rig) || this.positiveDigitalBinding.IsBoundToKey(keyCode, rig) || this.negativeDigitalBinding.IsBoundToKey(keyCode, rig);
  }
}

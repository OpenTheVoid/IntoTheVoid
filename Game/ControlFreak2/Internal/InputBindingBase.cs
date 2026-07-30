// Decompiled with JetBrains decompiler
// Type: ControlFreak2.Internal.InputBindingBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace ControlFreak2.Internal;

[Serializable]
public abstract class InputBindingBase : IBindingContainer
{
  public bool enabled;
  [NonSerialized]
  private InputBindingBase parent;

  public InputBindingBase(InputBindingBase parent)
  {
    this.enabled = false;
    this.parent = parent;
  }

  public InputBindingBase GetParent() => this.parent;

  public void Enable()
  {
    for (InputBindingBase inputBindingBase = this; inputBindingBase != null; inputBindingBase = inputBindingBase.parent)
      inputBindingBase.enabled = true;
  }

  public bool IsEnabledInHierarchy()
  {
    InputBindingBase inputBindingBase = this;
    while (inputBindingBase.enabled)
    {
      if ((inputBindingBase = inputBindingBase.parent) == null)
        return true;
    }
    return false;
  }

  public void GetSubBindingDescriptions(
    BindingDescriptionList descList,
    UnityEngine.Object undoObject,
    string parentMenuPath)
  {
    this.OnGetSubBindingDescriptions(descList, undoObject, parentMenuPath);
  }

  protected virtual void OnGetSubBindingDescriptions(
    BindingDescriptionList descList,
    UnityEngine.Object undoObject,
    string parentMenuPath)
  {
  }

  public bool IsBoundToKey(KeyCode key, InputRig rig) => this.OnIsBoundToKey(key, rig);

  public bool IsBoundToAxis(string axisName, InputRig rig) => this.OnIsBoundToAxis(axisName, rig);

  public bool IsEmulatingTouches() => this.OnIsEmulatingTouches();

  public bool IsEmulatingMousePosition() => this.OnIsEmulatingMousePosition();

  protected virtual bool OnIsBoundToKey(KeyCode key, InputRig rig) => false;

  protected virtual bool OnIsBoundToAxis(string axisName, InputRig rig) => false;

  protected virtual bool OnIsEmulatingTouches() => false;

  protected virtual bool OnIsEmulatingMousePosition() => false;
}

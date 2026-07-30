// Decompiled with JetBrains decompiler
// Type: ControlFreak2.Internal.IBindingContainer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace ControlFreak2.Internal;

public interface IBindingContainer
{
  void GetSubBindingDescriptions(
    BindingDescriptionList descList,
    Object undoObject,
    string parentMenuPath);

  bool IsBoundToKey(KeyCode key, InputRig rig);

  bool IsBoundToAxis(string axisName, InputRig rig);

  bool IsEmulatingTouches();

  bool IsEmulatingMousePosition();
}

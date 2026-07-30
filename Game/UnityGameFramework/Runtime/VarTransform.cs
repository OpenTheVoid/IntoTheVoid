// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.VarTransform
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class VarTransform : Variable<Transform>
{
  public static implicit operator VarTransform(Transform value)
  {
    VarTransform varTransform = ReferencePool.Acquire<VarTransform>();
    varTransform.Value = value;
    return varTransform;
  }

  public static implicit operator Transform(VarTransform value) => value.Value;
}

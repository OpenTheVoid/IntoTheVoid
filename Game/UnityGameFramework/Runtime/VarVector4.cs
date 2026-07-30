// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.VarVector4
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class VarVector4 : Variable<Vector4>
{
  public static implicit operator VarVector4(Vector4 value)
  {
    VarVector4 varVector4 = ReferencePool.Acquire<VarVector4>();
    varVector4.Value = value;
    return varVector4;
  }

  public static implicit operator Vector4(VarVector4 value) => value.Value;
}

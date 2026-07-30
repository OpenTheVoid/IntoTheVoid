// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.VarVector3
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class VarVector3 : Variable<Vector3>
{
  public static implicit operator VarVector3(Vector3 value)
  {
    VarVector3 varVector3 = ReferencePool.Acquire<VarVector3>();
    varVector3.Value = value;
    return varVector3;
  }

  public static implicit operator Vector3(VarVector3 value) => value.Value;
}

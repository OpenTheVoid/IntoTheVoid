// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.VarVector2
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class VarVector2 : Variable<Vector2>
{
  public static implicit operator VarVector2(Vector2 value)
  {
    VarVector2 varVector2 = ReferencePool.Acquire<VarVector2>();
    varVector2.Value = value;
    return varVector2;
  }

  public static implicit operator Vector2(VarVector2 value) => value.Value;
}

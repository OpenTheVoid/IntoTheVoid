// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.VarQuaternion
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class VarQuaternion : Variable<Quaternion>
{
  public static implicit operator VarQuaternion(Quaternion value)
  {
    VarQuaternion varQuaternion = ReferencePool.Acquire<VarQuaternion>();
    varQuaternion.Value = value;
    return varQuaternion;
  }

  public static implicit operator Quaternion(VarQuaternion value) => value.Value;
}

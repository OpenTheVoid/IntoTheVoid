// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.VarMaterial
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class VarMaterial : Variable<Material>
{
  public static implicit operator VarMaterial(Material value)
  {
    VarMaterial varMaterial = ReferencePool.Acquire<VarMaterial>();
    varMaterial.Value = value;
    return varMaterial;
  }

  public static implicit operator Material(VarMaterial value) => value.Value;
}

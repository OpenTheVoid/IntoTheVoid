// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EntityGetZero
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class EntityGetZero : EntityGetStartRotFunc
{
  public override IEntityGetStartRotation Copy()
  {
    return (IEntityGetStartRotation) ReferencePool.Acquire<EntityGetZero>();
  }

  public override Quaternion GetRot() => Quaternion.Euler(Vector3.zero);
}

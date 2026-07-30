// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EntityGetDynamicEuler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class EntityGetDynamicEuler : EntityGetStartRotFunc
{
  public SharedPVector3 Euler;

  public override void SafeSetReferenceID(int uid)
  {
    base.SafeSetReferenceID(uid);
    this.Euler?.SafeSetReferenceID(uid);
  }

  public override IEntityGetStartRotation Copy()
  {
    EntityGetDynamicEuler entityGetDynamicEuler = ReferencePool.Acquire<EntityGetDynamicEuler>();
    entityGetDynamicEuler.Euler = this.Euler?.Copy();
    return (IEntityGetStartRotation) entityGetDynamicEuler;
  }

  public override void Clear()
  {
    base.Clear();
    SharedPVector3 euler = this.Euler;
    if (euler == null)
      return;
    ((IReference) euler).Release();
  }

  public override Quaternion GetRot()
  {
    return this.Euler != null ? Quaternion.Euler(this.Euler.Value) : Quaternion.identity;
  }
}

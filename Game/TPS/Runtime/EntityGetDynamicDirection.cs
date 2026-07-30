// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EntityGetDynamicDirection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class EntityGetDynamicDirection : EntityGetStartRotFunc
{
  public SharedPVector3 Direction;

  public override void SafeSetReferenceID(int uid)
  {
    base.SafeSetReferenceID(uid);
    this.Direction?.SafeSetReferenceID(uid);
  }

  public override IEntityGetStartRotation Copy()
  {
    EntityGetDynamicDirection dynamicDirection = ReferencePool.Acquire<EntityGetDynamicDirection>();
    dynamicDirection.Direction = this.Direction?.Copy();
    return (IEntityGetStartRotation) dynamicDirection;
  }

  public override void Clear()
  {
    base.Clear();
    SharedPVector3 direction = this.Direction;
    if (direction == null)
      return;
    ((IReference) direction).Release();
  }

  public override Quaternion GetRot()
  {
    if (this.Direction == null)
      return Quaternion.identity;
    return this.Direction.Value == Vector3.zero ? Quaternion.LookRotation(EntityGetStartRotFunc.ConstVector3Zero) : Quaternion.LookRotation(this.Direction.Value);
  }
}

// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EntityGetDynamicAngleAxis
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class EntityGetDynamicAngleAxis : EntityGetStartRotFunc
{
  public SharedPVector3 Axis;
  public SharedPFloat Angle;

  public override void SafeSetReferenceID(int uid)
  {
    base.SafeSetReferenceID(uid);
    this.Axis?.SafeSetReferenceID(uid);
    this.Angle?.SafeSetReferenceID(uid);
  }

  public override IEntityGetStartRotation Copy()
  {
    EntityGetDynamicAngleAxis dynamicAngleAxis = ReferencePool.Acquire<EntityGetDynamicAngleAxis>();
    dynamicAngleAxis.Axis = this.Axis?.Copy();
    dynamicAngleAxis.Angle = this.Angle?.Copy();
    return (IEntityGetStartRotation) dynamicAngleAxis;
  }

  public override void Clear()
  {
    base.Clear();
    SharedPVector3 axis = this.Axis;
    if (axis != null)
      ((IReference) axis).Release();
    SharedPFloat angle = this.Angle;
    if (angle == null)
      return;
    ((IReference) angle).Release();
  }

  public override Quaternion GetRot()
  {
    return this.Axis != null && this.Angle != null ? Quaternion.AngleAxis(this.Angle.Value, this.Axis.Value.normalized) : Quaternion.identity;
  }
}

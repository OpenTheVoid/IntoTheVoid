// Decompiled with JetBrains decompiler
// Type: GetBeUnitSpeedComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class GetBeUnitSpeedComponent : CommonComponentBase
{
  public SharedPBeUnit Target;
  public SharedPVector3 R_Vector;
  public SharedPFloat R_VectorMGT;

  public override void OnAwake(int uid)
  {
    this.Target?.SafeSetReferenceID(uid);
    this.R_Vector?.SafeSetReferenceID(uid);
    this.R_VectorMGT?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    GetBeUnitSpeedComponent unitSpeedComponent = ReferencePool.Acquire<GetBeUnitSpeedComponent>();
    unitSpeedComponent.Target = this.Target?.Copy();
    unitSpeedComponent.R_Vector = this.R_Vector?.Copy();
    unitSpeedComponent.R_VectorMGT = this.R_VectorMGT?.Copy();
    return (IComponent) unitSpeedComponent;
  }

  public override void Clear()
  {
    SharedPBeUnit target = this.Target;
    if (target != null)
      ((IReference) target).Release();
    SharedPVector3 rVector = this.R_Vector;
    if (rVector != null)
      ((IReference) rVector).Release();
    SharedPFloat rVectorMgt = this.R_VectorMGT;
    if (rVectorMgt == null)
      return;
    ((IReference) rVectorMgt).Release();
  }

  public override bool OnEnter()
  {
    BeUnit beUnit = this.Target == null ? this.Caster : this.Target.Value;
    if (beUnit != null && (Object) beUnit.beObject != (Object) null)
    {
      this.R_Vector?.SetValue(beUnit.beObject.VectorBuffer[0]);
      this.R_VectorMGT?.SetValue(beUnit.beObject.VectorBuffer[0].magnitude);
    }
    return true;
  }

  public override bool OnExit() => true;
}

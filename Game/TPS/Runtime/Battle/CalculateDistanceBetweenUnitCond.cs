// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.CalculateDistanceBetweenUnitCond
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Battle;

public class CalculateDistanceBetweenUnitCond : IGameObjectPredict
{
  public CalculateDistanceBetweenUnitCond.PosType unitAPosType;
  public SharedPBeUnit UnitA;
  public TPSData.PointType m_TargetPointA;
  public SharedPVector3 PosA;
  public SharedPBool IgnoreY;
  public CondFloatCheckerBase.Operator TheOperator = CondFloatCheckerBase.Operator.小于等于;
  public SharedPFloat DistanceCond;
  private float distance;

  public override void SafeSetReferenceID(int uid)
  {
    this.UnitA?.SafeSetReferenceID(uid);
    this.PosA?.SafeSetReferenceID(uid);
    this.IgnoreY?.SafeSetReferenceID(uid);
    this.DistanceCond?.SafeSetReferenceID(uid);
  }

  public override IGameObjectPredict Copy()
  {
    CalculateDistanceBetweenUnitCond distanceBetweenUnitCond = ReferencePool.Acquire<CalculateDistanceBetweenUnitCond>();
    distanceBetweenUnitCond.m_Reverse = this.m_Reverse;
    distanceBetweenUnitCond.UnitA = this.UnitA?.Copy();
    distanceBetweenUnitCond.PosA = this.PosA?.Copy();
    distanceBetweenUnitCond.IgnoreY = this.IgnoreY?.Copy();
    distanceBetweenUnitCond.DistanceCond = this.DistanceCond?.Copy();
    distanceBetweenUnitCond.TheOperator = this.TheOperator;
    distanceBetweenUnitCond.unitAPosType = this.unitAPosType;
    return (IGameObjectPredict) distanceBetweenUnitCond;
  }

  protected override bool _invoke(GameObject obj)
  {
    if ((Object) obj == (Object) null)
      return false;
    SharedPBool ignoreY = this.IgnoreY;
    bool flag = ignoreY != null && ignoreY.Value;
    BeUnit beUnit = this.UnitA?.Value ?? (BeUnit) null;
    if (beUnit == null && this.PosA == null)
      return false;
    Vector3? nullable1 = new Vector3?();
    Vector3? nullable2 = new Vector3?();
    if (this.unitAPosType == CalculateDistanceBetweenUnitCond.PosType.Unit)
    {
      if (beUnit == null || (Object) beUnit.beObject == (Object) null)
        return false;
      if (this.m_TargetPointA == TPSData.PointType.Null)
      {
        nullable1 = new Vector3?(beUnit.beObject.GetNormalPointPos());
      }
      else
      {
        GameObject pointGameObject = beUnit.beObject.GetPointGameObject(this.m_TargetPointA);
        if ((Object) obj == (Object) null)
          return false;
        nullable1 = new Vector3?(pointGameObject.transform.position);
      }
    }
    else
      nullable1 = this.PosA?.Value;
    nullable2 = new Vector3?(obj.transform.position);
    float num1 = flag ? Vector3.Distance(new Vector3(nullable1.Value.x, 0.0f, nullable1.Value.z), new Vector3(nullable2.Value.x, 0.0f, nullable2.Value.z)) : Vector3.Distance(nullable1.Value, nullable2.Value);
    SharedPFloat distanceCond = this.DistanceCond;
    float num2 = distanceCond != null ? distanceCond.Value : 0.0f;
    switch (this.TheOperator)
    {
      case CondFloatCheckerBase.Operator.大于:
        return (double) num1 > (double) num2;
      case CondFloatCheckerBase.Operator.大于等于:
        return (double) num1 >= (double) num2;
      case CondFloatCheckerBase.Operator.小于:
        return (double) num1 < (double) num2;
      case CondFloatCheckerBase.Operator.小于等于:
        return (double) num1 <= (double) num2;
      case CondFloatCheckerBase.Operator.等于:
        return (double) Mathf.Abs(num1 - num2) < 1.4012984643248171E-45;
      case CondFloatCheckerBase.Operator.不等于:
        return (double) num1 != (double) num2;
      default:
        return false;
    }
  }

  public override void Clear()
  {
    SharedPBeUnit unitA = this.UnitA;
    if (unitA != null)
      ((IReference) unitA).Release();
    SharedPVector3 posA = this.PosA;
    if (posA != null)
      ((IReference) posA).Release();
    SharedPBool ignoreY = this.IgnoreY;
    if (ignoreY != null)
      ((IReference) ignoreY).Release();
    SharedPFloat distanceCond = this.DistanceCond;
    if (distanceCond == null)
      return;
    ((IReference) distanceCond).Release();
  }

  public enum PosType
  {
    Unit,
    Pos,
  }
}

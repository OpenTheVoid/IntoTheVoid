// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.BeUnitInDistancePredict
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Battle;

public class BeUnitInDistancePredict : IBeUnitPredict
{
  public SharedPBeUnit UnitA;
  public SharedPBool IgnoreY;
  public BeUnitInDistancePredict.Operator TheOperator = BeUnitInDistancePredict.Operator.小于等于;
  public SharedPFloat CheckValue;

  protected override bool _invoke(BeUnit unit)
  {
    SharedPFloat checkValue = this.CheckValue;
    float num1 = checkValue != null ? checkValue.Value : 0.0f;
    float num2 = this._CheckerFloatTarget(unit);
    switch (this.TheOperator)
    {
      case BeUnitInDistancePredict.Operator.大于:
        return (double) num2 > (double) num1;
      case BeUnitInDistancePredict.Operator.大于等于:
        return (double) num2 >= (double) num1;
      case BeUnitInDistancePredict.Operator.小于:
        return (double) num2 < (double) num1;
      case BeUnitInDistancePredict.Operator.小于等于:
        return (double) num2 <= (double) num1;
      case BeUnitInDistancePredict.Operator.等于:
        return (double) Mathf.Abs(num2 - num1) < 1.4012984643248171E-45;
      default:
        return false;
    }
  }

  private float _CheckerFloatTarget(BeUnit unit)
  {
    SharedPBool ignoreY = this.IgnoreY;
    bool flag = ignoreY != null && ignoreY.Value;
    BeUnit beUnit1 = this.UnitA?.Value ?? (BeUnit) null;
    BeUnit beUnit2 = unit;
    if (beUnit1 == null || beUnit2 == null)
      return 0.0f;
    BeObject beObject1 = beUnit1.beObject;
    BeObject beObject2 = beUnit2.beObject;
    if ((Object) beObject1 == (Object) null || (Object) beObject2 == (Object) null)
      return 0.0f;
    Vector3 normalPointPos1 = beObject1.GetNormalPointPos();
    Vector3 normalPointPos2 = beObject2.GetNormalPointPos();
    return !flag ? Vector3.Distance(normalPointPos1, normalPointPos2) : Vector3.Distance(new Vector3(normalPointPos1.x, 0.0f, normalPointPos1.z), new Vector3(normalPointPos2.x, 0.0f, normalPointPos2.z));
  }

  public override void Clear()
  {
    SharedPFloat checkValue = this.CheckValue;
    if (checkValue != null)
      ((IReference) checkValue).Release();
    SharedPBeUnit unitA = this.UnitA;
    if (unitA != null)
      ((IReference) unitA).Release();
    SharedPBool ignoreY = this.IgnoreY;
    if (ignoreY == null)
      return;
    ((IReference) ignoreY).Release();
  }

  public override void SafeSetReferenceID(int UID)
  {
    this.CheckValue?.SafeSetReferenceID(UID);
    this.UnitA?.SafeSetReferenceID(UID);
    this.IgnoreY?.SafeSetReferenceID(UID);
  }

  public override IBeUnitPredict Copy()
  {
    BeUnitInDistancePredict inDistancePredict = ReferencePool.Acquire<BeUnitInDistancePredict>();
    inDistancePredict.m_Reverse = this.m_Reverse;
    inDistancePredict.CheckValue = this.CheckValue?.Copy();
    inDistancePredict.UnitA = this.UnitA?.Copy();
    inDistancePredict.IgnoreY = this.IgnoreY?.Copy();
    inDistancePredict.TheOperator = this.TheOperator;
    return (IBeUnitPredict) inDistancePredict;
  }

  public enum Operator
  {
    大于,
    大于等于,
    小于,
    小于等于,
    等于,
  }
}

// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.BeEntityAttrPredit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Battle;

public class BeEntityAttrPredit : IBeUnitPredict
{
  public EntityAttr.AttrType attributeType;
  public BeEntityAttrPredit.Operator TheOperator = BeEntityAttrPredit.Operator.小于等于;
  public SharedPFloat CheckValue;

  protected override bool _invoke(BeUnit unit)
  {
    SharedPFloat checkValue = this.CheckValue;
    float num1 = checkValue != null ? checkValue.Value : 0.0f;
    if (!(unit is EntityUnit entityUnit))
      return false;
    float num2 = entityUnit != null ? entityUnit.GetAttrValue(this.attributeType) : 0.0f;
    switch (this.TheOperator)
    {
      case BeEntityAttrPredit.Operator.大于:
        return (double) num2 > (double) num1;
      case BeEntityAttrPredit.Operator.大于等于:
        return (double) num2 >= (double) num1;
      case BeEntityAttrPredit.Operator.小于:
        return (double) num2 < (double) num1;
      case BeEntityAttrPredit.Operator.小于等于:
        return (double) num2 <= (double) num1;
      case BeEntityAttrPredit.Operator.等于:
        return (double) Mathf.Abs(num2 - num1) < 1.4012984643248171E-45;
      default:
        return false;
    }
  }

  public override void Clear()
  {
    SharedPFloat checkValue = this.CheckValue;
    if (checkValue == null)
      return;
    ((IReference) checkValue).Release();
  }

  public override void SafeSetReferenceID(int UID) => this.CheckValue?.SafeSetReferenceID(UID);

  public override IBeUnitPredict Copy()
  {
    BeEntityAttrPredit entityAttrPredit = ReferencePool.Acquire<BeEntityAttrPredit>();
    entityAttrPredit.m_Reverse = this.m_Reverse;
    entityAttrPredit.CheckValue = this.CheckValue?.Copy();
    entityAttrPredit.attributeType = this.attributeType;
    entityAttrPredit.TheOperator = this.TheOperator;
    return (IBeUnitPredict) entityAttrPredit;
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

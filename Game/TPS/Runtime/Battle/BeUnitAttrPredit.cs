// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.BeUnitAttrPredit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Battle;

public class BeUnitAttrPredit : IBeUnitPredict
{
  public AttributeType attributeType;
  public BeUnitAttrPredit.Operator TheOperator = BeUnitAttrPredit.Operator.小于等于;
  public BeUnitAttrPredit.ValueCondType valueCondType;
  public SharedPFloat CheckValue;
  public SharedPFloat CheckPercentage;

  protected override bool _invoke(BeUnit unit)
  {
    float num1 = this.valueCondType == BeUnitAttrPredit.ValueCondType.值 ? this.CheckValue.Value : this.CheckPercentage.Value;
    float attrValue1 = unit.GetAttrValue(this.attributeType, AttributeStateType.Final, false);
    float num2;
    if (this.valueCondType == BeUnitAttrPredit.ValueCondType.值)
    {
      num2 = attrValue1;
    }
    else
    {
      AttributeType relatedMaxAttr = BeUnitAttrExFunc.GetRelatedMaxAttr((int) this.attributeType);
      float attrValue2 = unit.GetAttrValue(relatedMaxAttr, AttributeStateType.Final, false);
      num2 = attrValue1 / attrValue2;
    }
    switch (this.TheOperator)
    {
      case BeUnitAttrPredit.Operator.大于:
        return (double) num2 > (double) num1;
      case BeUnitAttrPredit.Operator.大于等于:
        return (double) num2 >= (double) num1;
      case BeUnitAttrPredit.Operator.小于:
        return (double) num2 < (double) num1;
      case BeUnitAttrPredit.Operator.小于等于:
        return (double) num2 <= (double) num1;
      case BeUnitAttrPredit.Operator.等于:
        return (double) Mathf.Abs(num2 - num1) < 1.4012984643248171E-45;
      default:
        return false;
    }
  }

  public override void Clear()
  {
    SharedPFloat checkValue = this.CheckValue;
    if (checkValue != null)
      ((IReference) checkValue).Release();
    SharedPFloat checkPercentage = this.CheckPercentage;
    if (checkPercentage == null)
      return;
    ((IReference) checkPercentage).Release();
  }

  public override void SafeSetReferenceID(int UID)
  {
    this.CheckValue?.SafeSetReferenceID(UID);
    this.CheckPercentage?.SafeSetReferenceID(UID);
  }

  public override IBeUnitPredict Copy()
  {
    BeUnitAttrPredit beUnitAttrPredit = ReferencePool.Acquire<BeUnitAttrPredit>();
    beUnitAttrPredit.m_Reverse = this.m_Reverse;
    beUnitAttrPredit.CheckValue = this.CheckValue?.Copy();
    beUnitAttrPredit.CheckPercentage = this.CheckPercentage?.Copy();
    beUnitAttrPredit.attributeType = this.attributeType;
    beUnitAttrPredit.TheOperator = this.TheOperator;
    beUnitAttrPredit.valueCondType = this.valueCondType;
    return (IBeUnitPredict) beUnitAttrPredit;
  }

  public enum Operator
  {
    大于,
    大于等于,
    小于,
    小于等于,
    等于,
  }

  public enum ValueCondType
  {
    值,
    百分比,
  }
}

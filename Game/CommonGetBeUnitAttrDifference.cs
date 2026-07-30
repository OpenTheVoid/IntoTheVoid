// Decompiled with JetBrains decompiler
// Type: CommonGetBeUnitAttrDifference
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPSData;
using UnityEngine.Serialization;

#nullable disable
public class CommonGetBeUnitAttrDifference : CommonComponentBase
{
  [FormerlySerializedAs("Type")]
  public AttributeType m_Type;
  public SharedPFloat R_DiffVal;
  public SharedPFloat R_Ratio;
  public SharedPBool IsBase;
  public SharedPFloat R_Base;

  public override void OnAwake(int uid)
  {
    this.R_DiffVal?.SafeSetReferenceID(uid);
    this.R_Ratio?.SafeSetReferenceID(uid);
    this.IsBase?.SafeSetReferenceID(uid);
    this.R_Base?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonGetBeUnitAttrDifference unitAttrDifference = ReferencePool.Acquire<CommonGetBeUnitAttrDifference>();
    unitAttrDifference.m_Type = this.m_Type;
    unitAttrDifference.R_DiffVal = this.R_DiffVal?.Copy();
    unitAttrDifference.R_Ratio = this.R_Ratio?.Copy();
    unitAttrDifference.IsBase = this.IsBase?.Copy();
    unitAttrDifference.R_Base = this.R_Base?.Copy();
    return (IComponent) unitAttrDifference;
  }

  public override void Clear()
  {
    SharedPFloat rDiffVal = this.R_DiffVal;
    if (rDiffVal != null)
      ((IReference) rDiffVal).Release();
    SharedPFloat rRatio = this.R_Ratio;
    if (rRatio != null)
      ((IReference) rRatio).Release();
    SharedPBool isBase = this.IsBase;
    if (isBase != null)
      ((IReference) isBase).Release();
    SharedPFloat rBase = this.R_Base;
    if (rBase == null)
      return;
    ((IReference) rBase).Release();
  }

  public override bool OnEnter()
  {
    float num1 = this.Caster.GetAttrValue(this.m_Type, AttributeStateType.Final, false);
    SharedPBool isBase = this.IsBase;
    float num2 = (isBase != null ? (isBase.Value ? 1 : 0) : 0) != 0 ? this.Caster.GetAttrValue(this.m_Type, AttributeStateType.Const, false) : this.Caster.GetAttrValue(this.m_Type, AttributeStateType.Base, false);
    if (this.m_Type == AttributeType.AtkSpd)
      num1 = 1000f / num1;
    float num3 = num1 - num2;
    float num4 = (double) num2 == 0.0 ? ((double) num1 != 0.0 ? float.PositiveInfinity : 0.0f) : (num1 - num2) / num2;
    this.R_DiffVal?.SetValue(num3);
    this.R_Ratio?.SetValue(num4);
    this.R_Base?.SetValue(num2);
    return true;
  }

  public override bool OnExit() => true;
}

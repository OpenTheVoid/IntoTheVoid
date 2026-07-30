// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.CondBeUnitInDistance
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace TPS.RunTime.Battle;

public class CondBeUnitInDistance : CondFloatCheckerBase
{
  public SharedPFloat m_Value;
  public SharedPBeUnit UnitA;
  public SharedPBeUnit UnitB;
  public SharedPBool IgnoreY;
  public SharedPFloat R_Distance;
  public CondFloatCheckerBase.Operator TheOperator = CondFloatCheckerBase.Operator.小于等于;

  public override bool IsStateless => true;

  public override IConditionComponent Copy() => (IConditionComponent) this;

  protected override float GetCheckerFloatValue(BaseUnit unit)
  {
    int uid = unit.UID;
    SharedPFloat sharedPfloat = this.m_Value;
    return sharedPfloat == null ? 0.0f : sharedPfloat.GetValue(uid);
  }

  protected override CondFloatCheckerBase.Operator CheckerOperator => this.TheOperator;

  protected override float GetCheckerFloatTarget(int uid) => this._CheckerFloatTarget(uid);

  private float _CheckerFloatTarget(int uid)
  {
    SharedPBool ignoreY = this.IgnoreY;
    bool flag = ignoreY != null && ignoreY.GetValue(uid);
    BeUnit beUnit1 = this.UnitA?.GetValue(uid) ?? (BeUnit) null;
    BeUnit beUnit2 = this.UnitB?.GetValue(uid) ?? (BeUnit) null;
    this.R_Distance?.SetValue(uid, 0.0f);
    if (beUnit1 == null || beUnit2 == null)
      return 0.0f;
    BeObject beObject1 = beUnit1.beObject;
    BeObject beObject2 = beUnit2.beObject;
    if ((Object) beObject1 == (Object) null || (Object) beObject2 == (Object) null)
      return 0.0f;
    Vector3 normalPointPos1 = beObject1.GetNormalPointPos();
    Vector3 normalPointPos2 = beObject2.GetNormalPointPos();
    float num = flag ? Vector3.Distance(new Vector3(normalPointPos1.x, 0.0f, normalPointPos1.z), new Vector3(normalPointPos2.x, 0.0f, normalPointPos2.z)) : Vector3.Distance(normalPointPos1, normalPointPos2);
    this.R_Distance?.SetValue(uid, num);
    return num;
  }
}

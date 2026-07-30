// Decompiled with JetBrains decompiler
// Type: CommonCompareNumericalValuesComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using Unity.Profiling;
using UnityEngine;

#nullable disable
public class CommonCompareNumericalValuesComponent : CommonComponentBase
{
  public CommonCompareNumericalValuesComponent.NumberType m_NumberType = CommonCompareNumericalValuesComponent.NumberType.浮点数;
  public SharedPFloat R_ValueF;
  public SharedPInt R_ValueInt;
  public CommonCompareNumericalValuesComponent.Operator TheOperator = CommonCompareNumericalValuesComponent.Operator.小于等于;
  public SharedPFloat CheckValueF;
  public SharedPInt CheckValueInt;
  public SharedPBool R_IsTrue;
  private static readonly ProfilerMarker s_PreparePerfMarker = new ProfilerMarker(nameof (CommonCompareNumericalValuesComponent));

  public override void EditorInit()
  {
    this.R_ValueF = SharedPFloat.Acquire();
    this.R_ValueInt = SharedPInt.Acquire();
    this.CheckValueF = SharedPFloat.Acquire();
    this.CheckValueInt = SharedPInt.Acquire();
    this.R_IsTrue = SharedPBool.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.R_ValueF?.SafeSetReferenceID(uid);
    this.R_ValueInt?.SafeSetReferenceID(uid);
    this.CheckValueF?.SafeSetReferenceID(uid);
    this.CheckValueInt?.SafeSetReferenceID(uid);
    this.R_IsTrue?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonCompareNumericalValuesComponent numericalValuesComponent = ReferencePool.Acquire<CommonCompareNumericalValuesComponent>();
    numericalValuesComponent.R_ValueF = this.R_ValueF?.Copy();
    numericalValuesComponent.R_ValueInt = this.R_ValueInt?.Copy();
    numericalValuesComponent.CheckValueF = this.CheckValueF?.Copy();
    numericalValuesComponent.CheckValueInt = this.CheckValueInt?.Copy();
    numericalValuesComponent.R_IsTrue = this.R_IsTrue?.Copy();
    numericalValuesComponent.m_NumberType = this.m_NumberType;
    numericalValuesComponent.TheOperator = this.TheOperator;
    return (IComponent) numericalValuesComponent;
  }

  public override void Clear()
  {
    SharedPFloat rValueF = this.R_ValueF;
    if (rValueF != null)
      ((IReference) rValueF).Release();
    SharedPInt rValueInt = this.R_ValueInt;
    if (rValueInt != null)
      ((IReference) rValueInt).Release();
    SharedPFloat checkValueF = this.CheckValueF;
    if (checkValueF != null)
      ((IReference) checkValueF).Release();
    SharedPInt checkValueInt = this.CheckValueInt;
    if (checkValueInt != null)
      ((IReference) checkValueInt).Release();
    SharedPBool rIsTrue = this.R_IsTrue;
    if (rIsTrue == null)
      return;
    ((IReference) rIsTrue).Release();
  }

  public override bool OnEnter()
  {
    if (this.R_IsTrue == null)
    {
      LogManager.LogError("@策划 [通用比较数值大小] 组件 返回值Bool == null " + this.OwnerExcelID.ToString());
      return false;
    }
    using (CommonCompareNumericalValuesComponent.s_PreparePerfMarker.Auto())
    {
      switch (this.m_NumberType)
      {
        case CommonCompareNumericalValuesComponent.NumberType.整数:
          SharedPBool rIsTrue1 = this.R_IsTrue;
          SharedPInt rValueInt = this.R_ValueInt;
          int CheckerIntValue = rValueInt != null ? rValueInt.Value : 0;
          SharedPInt checkValueInt = this.CheckValueInt;
          int CheckerIntTarget = checkValueInt != null ? checkValueInt.Value : 0;
          int num1 = this.OnConditionInt(CheckerIntValue, CheckerIntTarget) ? 1 : 0;
          rIsTrue1.SetValue(num1 != 0);
          break;
        case CommonCompareNumericalValuesComponent.NumberType.浮点数:
          SharedPBool rIsTrue2 = this.R_IsTrue;
          SharedPFloat rValueF = this.R_ValueF;
          double CheckerFloatValue = rValueF != null ? (double) rValueF.Value : 0.0;
          SharedPFloat checkValueF = this.CheckValueF;
          double CheckerFloatTarget = checkValueF != null ? (double) checkValueF.Value : 0.0;
          int num2 = this.OnConditionF((float) CheckerFloatValue, (float) CheckerFloatTarget) ? 1 : 0;
          rIsTrue2.SetValue(num2 != 0);
          break;
      }
    }
    return base.OnEnter();
  }

  private bool OnConditionF(float CheckerFloatValue, float CheckerFloatTarget)
  {
    switch (this.TheOperator)
    {
      case CommonCompareNumericalValuesComponent.Operator.大于:
        return (double) CheckerFloatValue > (double) CheckerFloatTarget;
      case CommonCompareNumericalValuesComponent.Operator.大于等于:
        return (double) CheckerFloatValue >= (double) CheckerFloatTarget;
      case CommonCompareNumericalValuesComponent.Operator.小于:
        return (double) CheckerFloatValue < (double) CheckerFloatTarget;
      case CommonCompareNumericalValuesComponent.Operator.小于等于:
        return (double) CheckerFloatValue <= (double) CheckerFloatTarget;
      case CommonCompareNumericalValuesComponent.Operator.等于:
        return (double) Mathf.Abs(CheckerFloatValue - CheckerFloatTarget) < 1.4012984643248171E-45;
      case CommonCompareNumericalValuesComponent.Operator.不等于:
        return (double) CheckerFloatValue != (double) CheckerFloatTarget;
      default:
        return false;
    }
  }

  private bool OnConditionInt(int CheckerIntValue, int CheckerIntTarget)
  {
    switch (this.TheOperator)
    {
      case CommonCompareNumericalValuesComponent.Operator.大于:
        return CheckerIntValue > CheckerIntTarget;
      case CommonCompareNumericalValuesComponent.Operator.大于等于:
        return CheckerIntValue >= CheckerIntTarget;
      case CommonCompareNumericalValuesComponent.Operator.小于:
        return CheckerIntValue < CheckerIntTarget;
      case CommonCompareNumericalValuesComponent.Operator.小于等于:
        return CheckerIntValue <= CheckerIntTarget;
      case CommonCompareNumericalValuesComponent.Operator.等于:
        return CheckerIntValue == CheckerIntTarget;
      case CommonCompareNumericalValuesComponent.Operator.不等于:
        return CheckerIntValue != CheckerIntTarget;
      default:
        return false;
    }
  }

  public enum Operator
  {
    大于,
    大于等于,
    小于,
    小于等于,
    等于,
    不等于,
  }

  public enum NumberType : byte
  {
    整数,
    浮点数,
  }
}

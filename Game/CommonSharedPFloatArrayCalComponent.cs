// Decompiled with JetBrains decompiler
// Type: CommonSharedPFloatArrayCalComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CommonSharedPFloatArrayCalComponent : CommonComponentBase
{
  public SharedPFloatArray2 Value12;
  public SharedPFloat Value2;
  public SharedPFloatArray2 R_result2;
  public SharedPBool R_absResult;
  public SpecifyCalType _calType;

  public override void EditorInit()
  {
    this.Value12 = SharedPFloatArray2.Acquire();
    this.R_result2 = SharedPFloatArray2.Acquire();
    this.Value2 = SharedPFloat.Acquire();
    this.R_absResult = SharedPBool.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.Value12?.SafeSetReferenceID(uid);
    this.Value2?.SafeSetReferenceID(uid);
    this.R_result2?.SafeSetReferenceID(uid);
    this.R_absResult?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonSharedPFloatArrayCalComponent arrayCalComponent = ReferencePool.Acquire<CommonSharedPFloatArrayCalComponent>();
    arrayCalComponent.Value12 = this.Value12?.Copy();
    arrayCalComponent.Value2 = this.Value2?.Copy();
    arrayCalComponent.R_result2 = this.R_result2?.Copy();
    arrayCalComponent.R_absResult = this.R_absResult?.Copy();
    arrayCalComponent._calType = this._calType;
    return (IComponent) arrayCalComponent;
  }

  public override void Clear()
  {
    SharedPFloatArray2 reference1 = this.Value12;
    if (reference1 != null)
      ((IReference) reference1).Release();
    SharedPFloat reference2 = this.Value2;
    if (reference2 != null)
      ((IReference) reference2).Release();
    SharedPFloatArray2 rResult2 = this.R_result2;
    if (rResult2 != null)
      ((IReference) rResult2).Release();
    SharedPBool rAbsResult = this.R_absResult;
    if (rAbsResult == null)
      return;
    ((IReference) rAbsResult).Release();
  }

  public override bool OnEnter()
  {
    if (this.Value12 == null)
    {
      LogManager.LogError($"@策划 [通用FloatArray计算组件] 组件 Value1 == null @ID:{this.Self?.ExcelID}");
      return false;
    }
    if (this.Value2 == null)
    {
      LogManager.LogError($"@策划 [通用FloatArray计算组件] 组件 Value2 == null @ID:{this.Self?.ExcelID} ");
      return false;
    }
    float[] numArray1 = this.Value12.Value;
    float num1 = this.Value2.Value;
    if (numArray1 == null)
    {
      this.R_result2.SetValue(new float[0]);
      return true;
    }
    float[] numArray2 = new float[numArray1.Length];
    switch (this._calType)
    {
      case SpecifyCalType.Multi:
        for (int index = 0; index < numArray1.Length; ++index)
        {
          float num2 = numArray1[index] * num1;
          numArray2[index] = this.SetResultValue(num2);
        }
        this.R_result2.SetValue(numArray2);
        break;
      case SpecifyCalType.Add:
        for (int index = 0; index < numArray1.Length; ++index)
        {
          float num3 = numArray1[index] + num1;
          numArray2[index] = this.SetResultValue(num3);
        }
        this.R_result2.SetValue(numArray2);
        break;
      case SpecifyCalType.Subtract:
        for (int index = 0; index < numArray1.Length; ++index)
        {
          float num4 = numArray1[index] - num1;
          numArray2[index] = this.SetResultValue(num4);
        }
        this.R_result2.SetValue(numArray2);
        break;
      case SpecifyCalType.Divide:
        if ((double) num1 == 0.0)
        {
          LogManager.LogError($"@策划 @ID:{this.Self?.ExcelID}[通用floatArray数组计算组件] 组件 除数 Value2 == 0");
          return false;
        }
        for (int index = 0; index < numArray1.Length; ++index)
        {
          float num5 = numArray1[index] / num1;
          numArray2[index] = this.SetResultValue(num5);
        }
        this.R_result2.SetValue(numArray2);
        break;
      case SpecifyCalType.Additive:
        for (int index = 0; index < numArray1.Length; ++index)
        {
          float num6 = numArray1[index] * (1f + num1);
          numArray2[index] = this.SetResultValue(num6);
        }
        this.R_result2.SetValue(numArray2);
        break;
      case SpecifyCalType.Pow:
        for (int index = 0; index < numArray1.Length; ++index)
        {
          float y = num1;
          float num7 = (float) Math.Pow((double) numArray1[index], (double) y);
          numArray2[index] = this.SetResultValue(num7);
        }
        this.R_result2.SetValue(numArray2);
        break;
      default:
        LogManager.LogError($"未实现{this._calType}");
        break;
    }
    return base.OnEnter();
  }

  private float SetResultValue(float value)
  {
    SharedPBool rAbsResult = this.R_absResult;
    value = (rAbsResult != null ? (rAbsResult.Value ? 1 : 0) : 0) != 0 ? Mathf.Abs(value) : value;
    return value;
  }
}

// Decompiled with JetBrains decompiler
// Type: CommonSharedPFloatCalComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPS.RunTime;
using Unity.Profiling;
using UnityEngine;

#nullable disable
public class CommonSharedPFloatCalComponent : CommonComponentBase
{
  public SharedPFloat Value1;
  public SharedPFloat Value2;
  public SharedPFloat R_result;
  public SharedPBool R_absResult;
  public SpecifyCalType _calType;
  private static readonly ProfilerMarker s_PreparePerfMarker = new ProfilerMarker(nameof (CommonSharedPFloatCalComponent));

  public override void EditorInit()
  {
    this.Value1 = SharedPFloat.Acquire();
    this.Value2 = SharedPFloat.Acquire();
    this.R_result = SharedPFloat.Acquire();
    this.R_absResult = SharedPBool.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.Value1?.SafeSetReferenceID(uid);
    this.Value2?.SafeSetReferenceID(uid);
    this.R_result?.SafeSetReferenceID(uid);
    this.R_absResult?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonSharedPFloatCalComponent pfloatCalComponent = ReferencePool.Acquire<CommonSharedPFloatCalComponent>();
    pfloatCalComponent.Value1 = this.Value1?.Copy();
    pfloatCalComponent.Value2 = this.Value2?.Copy();
    pfloatCalComponent.R_result = this.R_result?.Copy();
    pfloatCalComponent.R_absResult = this.R_absResult?.Copy();
    pfloatCalComponent._calType = this._calType;
    return (IComponent) pfloatCalComponent;
  }

  public override void Clear()
  {
    SharedPFloat reference1 = this.Value1;
    if (reference1 != null)
      ((IReference) reference1).Release();
    SharedPFloat reference2 = this.Value2;
    if (reference2 != null)
      ((IReference) reference2).Release();
    SharedPFloat rResult = this.R_result;
    if (rResult != null)
      ((IReference) rResult).Release();
    SharedPBool rAbsResult = this.R_absResult;
    if (rAbsResult == null)
      return;
    ((IReference) rAbsResult).Release();
  }

  public override bool IsStateless => true;

  public override void OnEnter(BaseUnit context)
  {
    if (context == null)
      return;
    int uid = context.UID;
    using (CommonSharedPFloatCalComponent.s_PreparePerfMarker.Auto())
    {
      if (this.Value1 == null)
        LogManager.LogError("@策划 [CommonSharedPFloatCalComponent] 组件 Value1 == null" + this.OwnerExcelID.ToString());
      else if (this.Value2 == null)
      {
        LogManager.LogError("@策划 [CommonSharedPFloatCalComponent] 组件 Value2 == null" + this.OwnerExcelID.ToString());
      }
      else
      {
        float x = this.Value1.GetValue(uid);
        float y = this.Value2.GetValue(uid);
        switch (this._calType)
        {
          case SpecifyCalType.Multi:
            float f1 = x * y;
            SharedPBool rAbsResult1 = this.R_absResult;
            float num1 = (rAbsResult1 != null ? (rAbsResult1.GetValue(uid) ? 1 : 0) : 0) != 0 ? Mathf.Abs(f1) : f1;
            this.R_result.SetValue(uid, num1);
            break;
          case SpecifyCalType.Add:
            float f2 = x + y;
            SharedPBool rAbsResult2 = this.R_absResult;
            float num2 = (rAbsResult2 != null ? (rAbsResult2.GetValue(uid) ? 1 : 0) : 0) != 0 ? Mathf.Abs(f2) : f2;
            this.R_result.SetValue(uid, num2);
            break;
          case SpecifyCalType.Subtract:
            float f3 = x - y;
            SharedPBool rAbsResult3 = this.R_absResult;
            float num3 = (rAbsResult3 != null ? (rAbsResult3.GetValue(uid) ? 1 : 0) : 0) != 0 ? Mathf.Abs(f3) : f3;
            this.R_result.SetValue(uid, num3);
            break;
          case SpecifyCalType.Divide:
            if ((double) y == 0.0)
            {
              LogManager.LogError($"@策划 @ID:{context.ExcelID}[CommonSharedPFloatCalComponent] 组件 除数 Value2 == 0");
              break;
            }
            float f4 = x / y;
            SharedPBool rAbsResult4 = this.R_absResult;
            float num4 = (rAbsResult4 != null ? (rAbsResult4.GetValue(uid) ? 1 : 0) : 0) != 0 ? Mathf.Abs(f4) : f4;
            this.R_result.SetValue(uid, num4);
            break;
          case SpecifyCalType.Additive:
            float f5 = x * (1f + y);
            SharedPBool rAbsResult5 = this.R_absResult;
            float num5 = (rAbsResult5 != null ? (rAbsResult5.GetValue(uid) ? 1 : 0) : 0) != 0 ? Mathf.Abs(f5) : f5;
            this.R_result.SetValue(uid, num5);
            break;
          case SpecifyCalType.Pow:
            float f6 = (float) Math.Pow((double) x, (double) y);
            SharedPBool rAbsResult6 = this.R_absResult;
            float num6 = (rAbsResult6 != null ? (rAbsResult6.GetValue(uid) ? 1 : 0) : 0) != 0 ? Mathf.Abs(f6) : f6;
            this.R_result.SetValue(uid, num6);
            break;
          default:
            LogManager.LogError($"未实现{this._calType}");
            break;
        }
      }
    }
  }
}

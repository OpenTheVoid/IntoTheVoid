// Decompiled with JetBrains decompiler
// Type: CommonSharedPIntCalComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CommonSharedPIntCalComponent : CommonComponentBase
{
  public SharedPInt Value1;
  public SharedPInt Value2;
  public SharedPInt R_result;
  public SharedPBool R_absResult;
  public SpecifyCalType _calType;

  public override void EditorInit()
  {
    this.Value1 = SharedPInt.Acquire();
    this.Value2 = SharedPInt.Acquire();
    this.R_result = SharedPInt.Acquire();
    this.R_absResult = SharedPBool.Acquire();
  }

  public override bool IsStateless => true;

  public override void OnAwake(int uid)
  {
  }

  public override IComponent Copy() => (IComponent) this;

  public override void Clear()
  {
  }

  public override bool OnEnter()
  {
    this.OnEnter(this.Self);
    return true;
  }

  public override void OnEnter(BaseUnit context)
  {
    int uid = context.UID;
    if (this.Value1 == null)
      LogManager.LogError($"@策划 @ID:{context?.ExcelID}[CommonSharedPIntCalComponent] 组件 Value1 == null");
    else if (this.Value2 == null)
    {
      LogManager.LogError($"@策划 @ID:{context?.ExcelID}[CommonSharedPIntCalComponent] 组件 Value2 == null");
    }
    else
    {
      int x = this.Value1.GetValue(uid);
      int y = this.Value2.GetValue(uid);
      switch (this._calType)
      {
        case SpecifyCalType.Multi:
          int num1 = x * y;
          SharedPBool rAbsResult1 = this.R_absResult;
          int num2 = (rAbsResult1 != null ? (rAbsResult1.GetValue(uid) ? 1 : 0) : 0) != 0 ? Mathf.Abs(num1) : num1;
          this.R_result.SetValue(uid, num2);
          break;
        case SpecifyCalType.Add:
          int num3 = x + y;
          SharedPBool rAbsResult2 = this.R_absResult;
          int num4 = (rAbsResult2 != null ? (rAbsResult2.GetValue(uid) ? 1 : 0) : 0) != 0 ? Mathf.Abs(num3) : num3;
          this.R_result.SetValue(uid, num4);
          break;
        case SpecifyCalType.Subtract:
          int num5 = x - y;
          SharedPBool rAbsResult3 = this.R_absResult;
          int num6 = (rAbsResult3 != null ? (rAbsResult3.GetValue(uid) ? 1 : 0) : 0) != 0 ? Mathf.Abs(num5) : num5;
          this.R_result.SetValue(uid, num6);
          break;
        case SpecifyCalType.Divide:
          if (y == 0)
          {
            LogManager.LogError($"@策划 @ID:{context?.ExcelID}[CommonSharedPIntCalComponent] 组件 除数 Value2 == 0");
            break;
          }
          int num7 = x / y;
          SharedPBool rAbsResult4 = this.R_absResult;
          int num8 = (rAbsResult4 != null ? (rAbsResult4.GetValue(uid) ? 1 : 0) : 0) != 0 ? Mathf.Abs(num7) : num7;
          this.R_result.SetValue(uid, num8);
          break;
        case SpecifyCalType.Additive:
          int num9 = x * (1 + y);
          SharedPBool rAbsResult5 = this.R_absResult;
          int num10 = (rAbsResult5 != null ? (rAbsResult5.GetValue(uid) ? 1 : 0) : 0) != 0 ? Mathf.Abs(num9) : num9;
          this.R_result.SetValue(uid, num10);
          break;
        case SpecifyCalType.Pow:
          int num11 = (int) Math.Pow((double) x, (double) y);
          SharedPBool rAbsResult6 = this.R_absResult;
          int num12 = (rAbsResult6 != null ? (rAbsResult6.GetValue(uid) ? 1 : 0) : 0) != 0 ? Mathf.Abs(num11) : num11;
          this.R_result.SetValue(uid, num12);
          break;
        default:
          LogManager.LogError($"未实现{this._calType}");
          break;
      }
    }
  }
}

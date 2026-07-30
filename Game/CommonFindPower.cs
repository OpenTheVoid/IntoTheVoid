// Decompiled with JetBrains decompiler
// Type: CommonFindPower
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPS.RunTime;

#nullable disable
public class CommonFindPower : CommonComponentBase
{
  public SharedPInt Value1;
  public SharedPInt Value2;
  public SharedPFloat R_Float;

  public override void EditorInit()
  {
    this.Value1 = SharedPInt.Acquire();
    this.Value2 = SharedPInt.Acquire();
    this.R_Float = SharedPFloat.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.Value1?.SafeSetReferenceID(uid);
    this.Value2?.SafeSetReferenceID(uid);
    this.R_Float?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonFindPower commonFindPower = ReferencePool.Acquire<CommonFindPower>();
    commonFindPower.Value1 = this.Value1?.Copy();
    commonFindPower.Value2 = this.Value2?.Copy();
    commonFindPower.R_Float = this.R_Float?.Copy();
    return (IComponent) commonFindPower;
  }

  public override void Clear()
  {
    SharedPInt reference1 = this.Value1;
    if (reference1 != null)
      ((IReference) reference1).Release();
    SharedPInt reference2 = this.Value2;
    if (reference2 != null)
      ((IReference) reference2).Release();
    SharedPFloat rFloat = this.R_Float;
    if (rFloat == null)
      return;
    ((IReference) rFloat).Release();
  }

  public override bool OnEnter()
  {
    SharedPInt sharedPint1 = this.Value1;
    int target = sharedPint1 != null ? sharedPint1.Value : 0;
    SharedPInt sharedPint2 = this.Value2;
    int baseNumber = sharedPint2 != null ? sharedPint2.Value : 0;
    float power = CommonFindPower.FindPower(target, baseNumber);
    if (this.R_Float == null)
    {
      LogManager.LogError($"@策划 [通用次幂计算获取次方] 组件 返回次方 == null @ID:{this.Self?.ExcelID}");
      return false;
    }
    if ((double) power != -1.0)
      this.R_Float.Value = power;
    else
      this.R_Float.Value = 0.0f;
    return true;
  }

  private static float FindPower(int target, int baseNumber)
  {
    if (baseNumber == 1)
      return target != 1 ? -1f : 0.0f;
    if (target <= 0 || baseNumber <= 0)
      return -1f;
    for (float y = 0.0f; Math.Pow((double) baseNumber, (double) y) <= (double) target; ++y)
    {
      if (Math.Pow((double) baseNumber, (double) y) == (double) target)
        return y;
    }
    float num1 = 0.0f;
    float num2 = (float) Math.Log((double) target, (double) baseNumber);
    float num3 = 0.0001f;
    float power = -1f;
    while ((double) num2 - (double) num1 > (double) num3)
    {
      float y = (float) (((double) num1 + (double) num2) / 2.0);
      float num4 = (float) Math.Pow((double) baseNumber, (double) y);
      if ((double) Math.Abs(num4 - (float) target) < (double) num3)
        return y;
      if ((double) num4 < (double) target)
      {
        num1 = y;
        power = y;
      }
      else
        num2 = y;
    }
    return power;
  }

  public override bool OnExit() => true;
}

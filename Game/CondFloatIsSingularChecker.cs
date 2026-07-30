// Decompiled with JetBrains decompiler
// Type: CondFloatIsSingularChecker
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CondFloatIsSingularChecker : ConditionBase
{
  public SharedPFloat R_Value;
  public SharedPBool IsNot;

  public override void EditorInit()
  {
    this.R_Value = SharedPFloat.Acquire();
    this.IsNot = SharedPBool.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.R_Value?.SafeSetReferenceID(uid);
    this.IsNot?.SafeSetReferenceID(uid);
  }

  public override void Clear()
  {
    SharedPFloat rValue = this.R_Value;
    if (rValue != null)
      ((IReference) rValue).Release();
    SharedPBool isNot = this.IsNot;
    if (isNot == null)
      return;
    ((IReference) isNot).Release();
  }

  public override bool OnCondition()
  {
    SharedPBool isNot = this.IsNot;
    if ((isNot != null ? (isNot.Value ? 1 : 0) : 0) != 0)
    {
      SharedPFloat rValue = this.R_Value;
      return !this.IsOdd(rValue != null ? rValue.Value : 0.0f);
    }
    SharedPFloat rValue1 = this.R_Value;
    return this.IsOdd(rValue1 != null ? rValue1.Value : 0.0f);
  }

  private bool IsOdd(float number) => Mathf.FloorToInt(number) % 2 != 0;

  public override IConditionComponent Copy()
  {
    CondFloatIsSingularChecker isSingularChecker = ReferencePool.Acquire<CondFloatIsSingularChecker>();
    isSingularChecker.R_Value = this.R_Value?.Copy();
    isSingularChecker.IsNot = this.IsNot?.Copy();
    return (IConditionComponent) isSingularChecker;
  }
}

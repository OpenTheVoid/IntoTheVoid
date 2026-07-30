// Decompiled with JetBrains decompiler
// Type: CommonPowerCalculator
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPS.RunTime;

#nullable disable
public class CommonPowerCalculator : CommonComponentBase
{
  public SharedPFloat Value1;
  public SharedPFloat Value2;
  public SharedPFloat R_Float;

  public override void EditorInit()
  {
    this.Value1 = SharedPFloat.Acquire();
    this.Value2 = SharedPFloat.Acquire();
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
    CommonPowerCalculator commonPowerCalculator = ReferencePool.Acquire<CommonPowerCalculator>();
    commonPowerCalculator.Value1 = this.Value1?.Copy();
    commonPowerCalculator.Value2 = this.Value2?.Copy();
    commonPowerCalculator.R_Float = this.R_Float?.Copy();
    return (IComponent) commonPowerCalculator;
  }

  public override void Clear()
  {
    SharedPFloat reference1 = this.Value1;
    if (reference1 != null)
      ((IReference) reference1).Release();
    SharedPFloat reference2 = this.Value2;
    if (reference2 != null)
      ((IReference) reference2).Release();
    SharedPFloat rFloat = this.R_Float;
    if (rFloat == null)
      return;
    ((IReference) rFloat).Release();
  }

  public override bool OnEnter()
  {
    SharedPFloat sharedPfloat1 = this.Value1;
    double x = sharedPfloat1 != null ? (double) sharedPfloat1.GetValue() : 0.0;
    SharedPFloat sharedPfloat2 = this.Value2;
    float y = sharedPfloat2 != null ? sharedPfloat2.GetValue() : 0.0f;
    this.R_Float?.SetValue((float) Math.Pow(x, (double) y));
    return true;
  }

  public override bool OnExit() => true;
}

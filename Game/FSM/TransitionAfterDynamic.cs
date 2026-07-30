// Decompiled with JetBrains decompiler
// Type: FSM.TransitionAfterDynamic
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace FSM;

public class TransitionAfterDynamic : TransitionBase
{
  public Func<TransitionAfterDynamic, float> delayCalculator;
  public Func<TransitionAfterDynamic, bool> condition;
  public Timer timer;

  public TransitionAfterDynamic(
    string from,
    string to,
    Func<TransitionAfterDynamic, float> delay,
    Func<TransitionAfterDynamic, bool> condition = null,
    bool forceInstantly = false)
    : base(from, to, forceInstantly)
  {
    this.delayCalculator = delay;
    this.condition = condition;
    this.timer = new Timer();
  }

  public override void OnEnter() => this.timer.Reset();

  public override bool ShouldTransition()
  {
    if (this.timer < this.delayCalculator(this))
      return false;
    return this.condition == null || this.condition(this);
  }
}

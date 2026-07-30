// Decompiled with JetBrains decompiler
// Type: FSM.Transition
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace FSM;

public class Transition : TransitionBase
{
  public Func<Transition, bool> condition;

  public Transition(string from, string to, Func<Transition, bool> condition = null, bool forceInstantly = false)
    : base(from, to, forceInstantly)
  {
    this.condition = condition;
  }

  public override bool ShouldTransition() => this.condition == null || this.condition(this);
}

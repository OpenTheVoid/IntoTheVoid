// Decompiled with JetBrains decompiler
// Type: FSM.TransitionBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;

#nullable disable
namespace FSM;

public class TransitionBase
{
  public string from;
  public string to;
  public bool forceInstantly;
  public StateMachine fsm;
  public BeUnit beUnit;

  public TransitionBase(string from, string to, bool forceInstantly = false)
  {
    this.from = from;
    this.to = to;
    this.forceInstantly = forceInstantly;
  }

  public virtual void OnEnter()
  {
  }

  public virtual bool ShouldTransition() => true;
}

// Decompiled with JetBrains decompiler
// Type: FSM.StateBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;

#nullable disable
namespace FSM;

public class StateBase
{
  public bool needsExitTime;
  public string name;
  public StateMachine fsm;
  public BeUnit beUnit;

  public StateBase(bool needsExitTime) => this.needsExitTime = needsExitTime;

  public virtual void OnEnter()
  {
  }

  public virtual void OnLogic()
  {
  }

  public virtual void OnExit()
  {
  }

  public virtual void RequestExit()
  {
  }
}

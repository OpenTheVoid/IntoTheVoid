// Decompiled with JetBrains decompiler
// Type: CommonPauseGameComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using MEC;
using System;
using TPS.RunTime;

#nullable disable
public class CommonPauseGameComponent : CommonComponentBase
{
  public SharedPFloat PauseTime;
  private CoroutineHandle timer;

  public override void OnAwake(int uid) => this.PauseTime?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    CommonPauseGameComponent pauseGameComponent = ReferencePool.Acquire<CommonPauseGameComponent>();
    pauseGameComponent.PauseTime = this.PauseTime?.Copy();
    return (IComponent) pauseGameComponent;
  }

  public override void Clear()
  {
    SharedPFloat pauseTime = this.PauseTime;
    if (pauseTime == null)
      return;
    ((IReference) pauseTime).Release();
  }

  public override bool OnEnter()
  {
    Timing.KillCoroutines(this.timer);
    if (this.PauseTime == null)
      return false;
    GameGlobalManager.Pause(PauseFlag.Component);
    float delay = this.PauseTime.GetValue();
    if ((double) delay < 0.0)
      return true;
    this.timer = Timing.CallDelayed(delay, (Action) (() => GameGlobalManager.Resume(PauseFlag.Component)));
    return true;
  }

  public override bool OnExit()
  {
    Timing.KillCoroutines(this.timer);
    return true;
  }
}

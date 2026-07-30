// Decompiled with JetBrains decompiler
// Type: CommonGamePauseComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using MEC;
using System;
using TPS.RunTime;

#nullable disable
public class CommonGamePauseComponent : CommonComponentBase
{
  public SharedPFloat PauseTime;

  public override void OnAwake(int uid) => this.PauseTime?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    CommonGamePauseComponent gamePauseComponent = ReferencePool.Acquire<CommonGamePauseComponent>();
    gamePauseComponent.PauseTime = this.PauseTime?.Copy();
    return (IComponent) gamePauseComponent;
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
    GameGlobalManager.Pause(PauseFlag.Component);
    SharedPFloat pauseTime = this.PauseTime;
    Timing.CallDelayed(pauseTime != null ? pauseTime.Value / 1000f : 0.1f, (Action) (() => GameGlobalManager.Resume(PauseFlag.Component)));
    return true;
  }

  public override bool OnExit()
  {
    GameGlobalManager.Resume(PauseFlag.Component);
    return true;
  }
}

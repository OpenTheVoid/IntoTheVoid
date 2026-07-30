// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Map.TimeLinePlay
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using UniRx.Async;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Map;

public class TimeLinePlay : ILoadTransitionEffect
{
  private bool playEnd;
  private ILoadTransitionEffect _loadTransitionEffectImplementation;
  private bool inRunning;
  private bool timeLineEntityLoadEnd;

  public void Run(RoomSht roomSht, int val)
  {
    if (this.inRunning)
      return;
    this.timeLineEntityLoadEnd = false;
    this.inRunning = true;
    this.playEnd = false;
    if (val > 0)
      Singleton<TimelineManager>.instance.EnterRoomSwitchTimeline(val, (Action<GameObject>) (obj =>
      {
        if (!(bool) (UnityEngine.Object) obj)
          return;
        this.timeLineEntityLoadEnd = true;
        obj.name = $"SwitchRoomEntity_{roomSht.ID}";
      }), (Action) (() => this.playEnd = true));
    else
      this.playEnd = true;
  }

  public async UniTask WaitLoadEnd()
  {
    await UniTask.WaitWhile((Func<bool>) (() => !this.timeLineEntityLoadEnd), cancellationToken: GameGlobalManager.Token.Token);
  }

  public async UniTask WaitPlayEnd()
  {
    await UniTask.WaitWhile((Func<bool>) (() => !this.playEnd), cancellationToken: GameGlobalManager.Token.Token);
  }

  public void Dispose()
  {
    this.inRunning = false;
    this.timeLineEntityLoadEnd = false;
    Singleton<TimelineManager>.instance.TryExitRoomSwitchTimeline();
  }
}

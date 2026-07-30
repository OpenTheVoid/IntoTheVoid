// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventUpdateHpBuffDelayResurgence
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using Opsive.Shared.Events;
using System;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class GameEventUpdateHpBuffDelayResurgence(
  int lockHp,
  SharedPFloat resurgenceHp,
  float resurgenceTimer,
  ResurgenceState state = ResurgenceState.None) : GameEventBuffResurgence(lockHp, resurgenceHp, resurgenceTimer, 0, state)
{
  public override string GameEventTag => "GameEventBuffDelayResurgence";

  public override void Init(BaseUnit baseUnit)
  {
    base.Init(baseUnit);
    Opsive.Shared.Events.EventHandler.RegisterEvent<int>((object) this.buffTarget, "GameEventStopBuffDelayResurgence", new Action<int>(this.Stop));
  }

  public override void UnInit()
  {
    base.UnInit();
    Timing.CallDelayed(0.0f, (Action) (() => Opsive.Shared.Events.EventHandler.UnregisterEvent<int>((object) this.buffTarget, "GameEventStopBuffDelayResurgence", new Action<int>(this.Stop))));
  }

  public void Stop(int hp)
  {
    Singleton<GameEventManager>.GetInstance().RemoveByTag((BaseUnit) this.buffTarget, this.GameEventTag);
    this._resurgenceEvent?.Stop((IResurgenceData) new ResurgenceData()
    {
      LockHp = hp
    });
  }
}

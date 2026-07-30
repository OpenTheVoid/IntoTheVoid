// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Quest.WaitTimeListener
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using Opsive.Shared.Events;
using System;
using TPS.Lua;
using TPS.RunTime.Battle;

#nullable disable
namespace TPS.RunTime.Quest;

public class WaitTimeListener : TimerListenerBase
{
  public virtual float maxValue { get; protected set; }

  public override void RegisterEvent()
  {
    base.RegisterEvent();
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, int>("QuestStepChangeCountdown", new Action<int, int>(this.ChangeTime));
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, int>("QuestStepResetCountdown", new Action<int, int>(this.UpdateTime));
    this.maxValue = (float) this._data.Val1;
    this.enter = true;
    this._stepTimerEvent = new TPS.RunTime.Quest.StepTimerEvent(this.StepTimerEvent);
    this.TimerStart();
  }

  public override void UnRegisterEvent()
  {
    base.UnRegisterEvent();
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int>("QuestStepChangeCountdown", new Action<int, int>(this.ChangeTime));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int>("QuestStepResetCountdown", new Action<int, int>(this.UpdateTime));
  }

  protected virtual void TimerStart() => this.WaitTimeEvent(this.maxValue);

  protected virtual void StepTimerEvent(int second)
  {
    FightDataManager.questTimerData?.SetQuestTimerValue(this._data.ID, (int) this.maxValue - second);
    LuaCSharpBridgeUtil.StepTimerEvent(this._stepID, second);
  }

  private void ChangeTime(int arg1, int arg2)
  {
    if (arg1 != this._data.ID)
      return;
    this._curSecond -= (float) arg2;
  }

  private void UpdateTime(int arg1, int arg2)
  {
    if (arg1 != this._data.ID)
      return;
    if (Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
      this.multiPlayerStartTime -= (long) (this._data.Val1 - arg2 - (int) this._curSecond);
    else
      this._curSecond = (float) (this._data.Val1 - arg2);
  }
}

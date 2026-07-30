// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Quest.TimerListenerBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using MEC;
using Opsive.Shared.Events;
using System;
using TPS.Utility;

#nullable disable
namespace TPS.RunTime.Quest;

public class TimerListenerBase : StepListenerBase
{
  protected TimerListenerBase.TimeStatus _timeStatus;
  protected CoroutineHandle timer;
  protected StepTimerEvent _stepTimerEvent;
  protected bool enter;
  protected float _curSecond;
  protected long multiPlayerStartTime;
  private int _lastReportedSecond = -1;
  private bool hasCheatListener;

  public override void RegisterEvent()
  {
    this.hasCheatListener = false;
    this._timeStatus = TimerListenerBase.TimeStatus.None;
  }

  public override void UnRegisterEvent()
  {
    if (this.hasCheatListener)
      Opsive.Shared.Events.EventHandler.UnregisterEvent("GameCheatFinishStepTimer", new Action(this.OnTimerComplete));
    Timing.KillCoroutines(this.timer);
  }

  public override bool CheckParams(int val1, int val2, int val3, int val4, int val5)
  {
    return (this._data.Val1 == 0 || this._data.Val1 == val1) && (this._data.Val2 == 0 || this._data.Val2 == val2) && (this._data.Val3 == 0 || this._data.Val3 == val3) && (this._data.Val4 == 0 || this._data.Val4 == val4) && (this._data.Val5 == 0 || this._data.Val5 == val5);
  }

  public override void ActionEvent(int val1, int val2, int val3, int val4, int val5)
  {
    if (!this.CheckParams(val1, val2, val3, val4, val5))
      return;
    this._listenerEvent?.Invoke();
  }

  private void GameCheatInterface()
  {
    this.hasCheatListener = true;
    Opsive.Shared.Events.EventHandler.RegisterEvent("GameCheatFinishStepTimer", new Action(this.OnTimerComplete));
  }

  private void OnTimerComplete()
  {
    Timing.KillCoroutines(this.timer);
    this._timeStatus = TimerListenerBase.TimeStatus.Stop;
    StepTimerEvent stepTimerEvent = this._stepTimerEvent;
    if (stepTimerEvent != null)
      stepTimerEvent(this._data.Val1);
    this.ActionEvent(this._data.Val1, this._data.Val2, 0, 0, 0);
  }

  protected void WaitTimeEvent(float time)
  {
    if (this._timeStatus == TimerListenerBase.TimeStatus.None || this._timeStatus == TimerListenerBase.TimeStatus.Stop)
    {
      this._timeStatus = TimerListenerBase.TimeStatus.Playing;
      this.multiPlayerStartTime = DateUtility.GetServerTime();
      this._lastReportedSecond = -1;
      Timing.KillCoroutines(this.timer);
      this.timer = Timing.CallPeriodically((float) int.MaxValue, 0.0f, (Action) (() =>
      {
        if (Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
          this._curSecond = (float) (DateUtility.GetServerTime() - this.multiPlayerStartTime);
        else
          this._curSecond += GameGlobalManager.GlobalDeltaTime;
        int curSecond = (int) this._curSecond;
        if (curSecond != this._lastReportedSecond)
        {
          this._lastReportedSecond = curSecond;
          StepTimerEvent stepTimerEvent = this._stepTimerEvent;
          if (stepTimerEvent != null)
            stepTimerEvent(curSecond);
        }
        if ((double) this._curSecond < (double) time)
          return;
        this.enter = false;
        StepTimerEvent stepTimerEvent1 = this._stepTimerEvent;
        if (stepTimerEvent1 != null)
          stepTimerEvent1((int) time);
        this.ActionEvent(this._data.Val1, this._data.Val2, 0, 0, 0);
        this.TimerOver();
      }));
    }
    if (this._timeStatus == TimerListenerBase.TimeStatus.Pause)
      Timing.ResumeCoroutines(this.timer);
    this.GameCheatInterface();
  }

  protected virtual void TimerOver() => Timing.KillCoroutines(this.timer);

  public override void Clear()
  {
    this._curSecond = 0.0f;
    this._lastReportedSecond = -1;
    Timing.KillCoroutines(this.timer);
    this._timeStatus = TimerListenerBase.TimeStatus.None;
    base.Clear();
  }

  public enum TimeStatus
  {
    None,
    Playing,
    Pause,
    Stop,
  }
}

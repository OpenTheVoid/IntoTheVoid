// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Quest.TagThresholdAnalyzer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using Opsive.Shared.Events;
using System;
using TPS.Lua;
using TPS.RunTime.Battle;
using TPSData;

#nullable disable
namespace TPS.RunTime.Quest;

public class TagThresholdAnalyzer : DefaultListener
{
  private int startValue;
  private int lastGrade;
  private int lastValue = -1;
  private float efficiencyValue = 1f;
  private CoroutineHandle timer;

  public virtual float _curSecond { get; protected set; }

  public override void RegisterEvent()
  {
    base.RegisterEvent();
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, int>("QuestStepChangeCountdown", new Action<int, int>(this.ChangeTime));
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, int>("QuestStepResetCountdown", new Action<int, int>(this.UpdateTime));
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, int>("QuestStepChangeProgressValue", new Action<int, int>(this.ChangeProgressValue));
    this.TimerStart();
  }

  public override void UnRegisterEvent()
  {
    base.UnRegisterEvent();
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int>("QuestStepChangeCountdown", new Action<int, int>(this.ChangeTime));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int>("QuestStepResetCountdown", new Action<int, int>(this.UpdateTime));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int>("QuestStepChangeProgressValue", new Action<int, int>(this.ChangeProgressValue));
  }

  private void TimerStart()
  {
    this.startValue = this._stepInfo.QuestInfo.GetTag(Singleton<ExcelDataLoader>.GetInstance().Get<QuestTagSht>(this._data.Val1).QuestTag);
    this._curSecond = (float) this.startValue;
    this.timer = Timing.CallPeriodically((float) int.MaxValue, 1f, (Action) (() =>
    {
      this._curSecond -= this.efficiencyValue * GameGlobalManager.GlobalTimeScale;
      this.FixValue();
      this.StepTimerEvent();
    }));
  }

  private void StepTimerEvent()
  {
    int curSecond = (int) this._curSecond;
    if (this.lastValue == curSecond)
      return;
    this.lastValue = curSecond;
    this.Inform(curSecond);
    int num = curSecond > this._data.Val2 ? (curSecond > this._data.Val3 ? (curSecond > this._data.Val4 ? (curSecond > this._data.Val5 ? (curSecond > this._data.Val6 ? 1 : 5) : 4) : 3) : 2) : 1;
    if (num == this.lastGrade)
      return;
    this.lastGrade = num;
    this.ActionEvent(0, 0, 0, 0, 0);
  }

  private void ChangeTime(int arg1, int arg2)
  {
    if (arg1 != this._data.ID)
      return;
    this._curSecond += (float) arg2;
    this.FixValue();
    this.Inform((int) this._curSecond);
  }

  private void UpdateTime(int arg1, int arg2)
  {
    if (arg1 != this._data.ID)
      return;
    this._curSecond = (float) arg2;
    this.FixValue();
    this.Inform((int) this._curSecond);
  }

  private void ChangeProgressValue(int arg1, int arg2)
  {
    if (arg1 != this._data.ID)
      return;
    this.efficiencyValue = (float) arg2 / 100f;
  }

  private void FixValue()
  {
    if ((double) this._curSecond > 100.0)
    {
      this._curSecond = 100f;
    }
    else
    {
      if ((double) this._curSecond >= 0.0)
        return;
      this._curSecond = 0.0f;
    }
  }

  private void Inform(int value)
  {
    FightDataManager.questTimerData?.SetQuestTimerValue(this._data.ID, value);
    LuaCSharpBridgeUtil.StepTimerEvent(this._stepID, value);
  }

  public override void Clear()
  {
    this.lastGrade = 0;
    this.lastValue = -1;
    this.efficiencyValue = 1f;
    Timing.KillCoroutines(this.timer);
    base.Clear();
  }

  public override void ActionEvent(int val1, int val2, int val3, int val4, int val5)
  {
    this._listenerEvent?.Invoke(nameof (TagThresholdAnalyzer), this.lastGrade);
  }
}

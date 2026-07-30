// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Quest.ServerDrivenTagThresholdAnalyzer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using Opsive.Shared.Events;
using System;
using TPS.Lua;

#nullable disable
namespace TPS.RunTime.Quest;

public class ServerDrivenTagThresholdAnalyzer : StepListenerBase
{
  private float currentValue;
  protected CoroutineHandle timer;
  private float efficiencyValue = 1f;

  public override void Clear()
  {
    base.Clear();
    this.efficiencyValue = 1f;
  }

  public override void RegisterEvent()
  {
    Timing.KillCoroutines(this.timer);
    this.timer = Timing.CallPeriodically((float) int.MaxValue, 1f, (Action) (() =>
    {
      this.currentValue -= this.efficiencyValue * 1f;
      if ((double) this.currentValue < 0.0)
        this.currentValue = 0.0f;
      if ((double) this.currentValue > 100.0)
        this.currentValue = 100f;
      LuaCSharpBridgeUtil.StepTimerEvent(this._stepID, (int) this.currentValue);
    }));
    GlobalEvent.AddEvent("MpQuestTagThresholdEvent", new EventHandle(this.OnServerSyncTag));
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, int>("QuestStepChangeProgressValue", new Action<int, int>(this.ChangeProgressValue));
  }

  private void ChangeProgressValue(int arg1, int arg2)
  {
    if (arg1 != this._data.ID)
      return;
    this.efficiencyValue = (float) arg2 / 100f;
  }

  public void OnServerSyncTag(params object[] objs)
  {
    int num1 = (int) objs[0];
    int num2 = (int) objs[1];
    int id = this._data.ID;
    if (num1 != id)
      return;
    this.currentValue = (float) num2;
    LuaCSharpBridgeUtil.StepTimerEvent(this._stepID, (int) this.currentValue);
  }

  public override void UnRegisterEvent()
  {
    Timing.KillCoroutines(this.timer);
    GlobalEvent.RemoveEvent("MpQuestTagThresholdEvent", new EventHandle(this.OnServerSyncTag));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int>("QuestStepChangeProgressValue", new Action<int, int>(this.ChangeProgressValue));
  }

  public override bool CheckParams(int val1, int val2, int val3, int val4, int val5)
  {
    return (this._data.Val1 == 0 || this._data.Val1 == val1) && (this._data.Val2 == 0 || this._data.Val2 == val2) && (this._data.Val3 == 0 || this._data.Val3 == val3) && (this._data.Val4 == 0 || this._data.Val4 == val4) && (this._data.Val5 == 0 || this._data.Val5 == val5);
  }

  public override void ActionEvent(int val1, int val2, int val3, int val4, int val5)
  {
  }
}

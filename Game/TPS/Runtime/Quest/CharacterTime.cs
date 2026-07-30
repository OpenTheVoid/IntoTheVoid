// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Quest.CharacterTime
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using TPS.Lua;

#nullable disable
namespace TPS.RunTime.Quest;

public class CharacterTime : TimerListenerBase
{
  protected void OnQuestCharacterEnter(int entityID, int val2, int val3, int val4, int val5)
  {
    if (entityID != this._data.Val1 || this.enter)
      return;
    this.enter = true;
    this._stepTimerEvent = (StepTimerEvent) (second => LuaCSharpBridgeUtil.StepTimerEvent(this._stepID, second));
    this.WaitTimeEvent((float) this._data.Val2);
  }

  protected void OnQuestCharacterExitStopTime(
    int entityID,
    int val2,
    int val3,
    int val4,
    int val5)
  {
    if (entityID != this._data.Val1)
      return;
    this.enter = false;
    Timing.KillCoroutines(this.timer);
    this._curSecond = 0.0f;
    StepTimerEvent stepTimerEvent = this._stepTimerEvent;
    if (stepTimerEvent != null)
      stepTimerEvent(0);
    this._timeStatus = TimerListenerBase.TimeStatus.Stop;
  }
}

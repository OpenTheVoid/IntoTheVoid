// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Quest.CharacterStayTotalTime
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using Opsive.Shared.Events;

#nullable disable
namespace TPS.RunTime.Quest;

public class CharacterStayTotalTime : CharacterTime
{
  public override void RegisterEvent()
  {
    // ISSUE: method pointer
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, int, int, int, int>("CharacterEnter", (OnQuestCharacterEnter));
    // ISSUE: method pointer
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, int, int, int, int>("CharacterExit", (OnQuestCharacterExitPauseTime));
  }

  public override void UnRegisterEvent()
  {
    // ISSUE: method pointer
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int, int, int, int>("CharacterEnter", (OnQuestCharacterEnter));
    // ISSUE: method pointer
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int, int, int, int>("CharacterExit", (OnQuestCharacterExitPauseTime));
    Timing.KillCoroutines(this.timer);
  }

  private void OnQuestCharacterExitPauseTime(
    int entityID,
    int val2,
    int val3,
    int val4,
    int val5)
  {
    if (entityID != this._data.Val1)
      return;
    this.enter = false;
    Timing.PauseCoroutines(this.timer);
    this._timeStatus = TimerListenerBase.TimeStatus.Pause;
  }
}

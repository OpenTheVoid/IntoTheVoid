// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Quest.CharacterStayTime
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;

#nullable disable
namespace TPS.RunTime.Quest;

public class CharacterStayTime : CharacterTime
{
  public override void RegisterEvent()
  {
    // ISSUE: method pointer
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, int, int, int, int>("CharacterEnter", (OnQuestCharacterEnter));
    // ISSUE: method pointer
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, int, int, int, int>("CharacterExit", (OnQuestCharacterExitStopTime));
    base.RegisterEvent();
  }

  public override void UnRegisterEvent()
  {
    // ISSUE: method pointer
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int, int, int, int>("CharacterEnter", (OnQuestCharacterEnter));
    // ISSUE: method pointer
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int, int, int, int>("CharacterExit", (OnQuestCharacterExitStopTime));
    base.UnRegisterEvent();
  }
}

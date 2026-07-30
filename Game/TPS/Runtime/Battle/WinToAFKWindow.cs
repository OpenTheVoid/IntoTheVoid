// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.WinToAFKWindow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using MyInk;
using Protos;
using System;
using System.Linq;
using TPS.RunTime.Quest;
using TPSData;

#nullable disable
namespace TPS.RunTime.Battle;

public class WinToAFKWindow : NormalCalculateBase, IFightCalculate
{
  private CalculateOperateType calculateOperateType;

  public void EnterStage()
  {
    Singleton<FightCalculateService>.instance.RegisterOperateDeleteEvent(new CalculateOperateDelegateEvent(this.OperateEventFun));
    this.DispatchToMap();
  }

  public void ExitStage()
  {
  }

  protected virtual void DispatchToMap() => GlobalEvent.DispatchEvent("FightCalculateToMap");

  private void OperateEventFun(CalculateOperateType operateType)
  {
    this.calculateOperateType = operateType;
    Singleton<FightCalculateService>.instance.RmvOperateDeleteEvent(new CalculateOperateDelegateEvent(this.OperateEventFun));
    if (!Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
      FightDataManager.ReadyToExitLevelBattle();
    this.SendCalculateNetMsg();
  }

  protected override void ReceiveSettleDateRes()
  {
    MonoSingleton<DialogueManager>.Instance.ExitDialogue(DialogueType.InsideBattle);
    MonoSingleton<DialogueManager>.Instance.ExitDialogue(DialogueType.Inside);
    GameEntry.Lua.QuestClear(FightDataManager.settleDataRespList.Last<SettleDataResponse>());
    Singleton<FightCalculateService>.instance.RegisterCalculateWinEndFun(new CalculateDelegateEvent(this.CalculateShowEndFun));
    Singleton<FightCalculateService>.instance.RegisterOperateChangedEventFun(new CalculateOperateDelegateEvent(this.ChangedCalculateOperateType));
    GameEntry.Lua.OpenUIWindow(LuaWindowConfig.CalculateWindow);
  }

  private void CalculateShowEndFun()
  {
    if (this.calculateOperateType == CalculateOperateType.RepeatFight)
      FightDataManager.ClearBattleData((Action) (() =>
      {
        Singleton<QuestManager>.instance.ClearAllQuest();
        FightDataManager.rewardRequestList?.Clear();
        FightDataManager.fightExpDataRecord?.DisposeAllData();
        FightDataManager.RepeatCurFight();
      }));
    else
      this.ExitCutPlay();
  }

  private void ExitCutPlay()
  {
    Singleton<FightCalculateService>.instance.RegisterDialogueEndFun(new CalculateDelegateEvent(this.DialogueEndFun));
    FightDataManager.StartFightCalculateDialogue();
  }

  private void DialogueEndFun()
  {
    if (this.calculateOperateType != CalculateOperateType.BackToMain)
    {
      Singleton<QuestManager>.instance.ClearAllQuest();
      FightDataManager.rewardRequestList?.Clear();
      FightDataManager.fightExpDataRecord?.DisposeAllData();
      if (this.calculateOperateType == CalculateOperateType.AfkToMap)
        GameEntry.Lua.OpenUIWindow(LuaWindowConfig.TowerLevelWindow);
      else if (!this.TryGetNextAfkLevelID(out int _))
        GameEntry.Lua.OpenUIWindow(LuaWindowConfig.TowerLevelWindow);
      FightDataManager.SetBattleActive(false);
      GameGlobalManager.Pause(PauseFlag.Common);
    }
    else
      Singleton<FightCalculateService>.instance.ClearBattleDataAndBackHome();
  }

  private bool TryGetNextAfkLevelID(out int levelID)
  {
    levelID = 0;
    return false;
  }

  private void ChangedCalculateOperateType(CalculateOperateType calculateOperate)
  {
    this.calculateOperateType = calculateOperate;
  }
}

// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.WinToHome
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MyInk;
using System;
using TPS.RunTime.Quest;
using TPS.RunTime.Skill;
using TPSData;

#nullable disable
namespace TPS.RunTime.Battle;

public class WinToHome : NormalCalculateBase, IFightCalculate
{
  private CalculateOperateType calOperateType;

  public void EnterStage()
  {
    Singleton<FightCalculateService>.instance.RegisterOperateDeleteEvent(new CalculateOperateDelegateEvent(this.OperateEventFun));
    if (Singleton<LevelManager>.instance.levelSht.IsAsynchronousEvacuation == 1)
      return;
    GlobalEvent.DispatchEvent("FightCalculateToHome");
  }

  public void ExitStage()
  {
  }

  private void OperateEventFun(CalculateOperateType operateType)
  {
    this.calOperateType = operateType;
    Singleton<FightCalculateService>.instance.RmvOperateDeleteEvent(new CalculateOperateDelegateEvent(this.OperateEventFun));
    if (operateType == CalculateOperateType.ToBeContinue)
      LogManager.LogError("该模式下不应该出现该类型的设置");
    this.ReadyCalculate();
  }

  private void ReadyCalculate()
  {
    FightDataManager.ReadyToExitLevelBattle();
    this.SendCalculateNetMsg();
  }

  protected override void ReceiveSettleDateRes()
  {
    MonoSingleton<DialogueManager>.Instance.ExitDialogue(DialogueType.InsideBattle);
    MonoSingleton<DialogueManager>.Instance.ExitDialogue(DialogueType.Inside);
    Singleton<FightCalculateService>.instance.RegisterCalculateWinEndFun(new CalculateDelegateEvent(this.CalculateShowEndFun));
    Singleton<FightCalculateService>.instance.RegisterOperateChangedEventFun(new CalculateOperateDelegateEvent(this.ChangedCalculateOperateType));
    if (Singleton<LevelManager>.GetInstance().levelSht.LevelType == LevelType.Activity)
      GameEntry.Lua.OpenUIWindow(LuaWindowConfig.GameBattle_TargetPracticeWindow);
    else
      GameEntry.Lua.OpenUIWindow(LuaWindowConfig.CalculateWindow);
  }

  private void CalculateShowEndFun()
  {
    if (this.calOperateType == CalculateOperateType.RepeatFight)
      FightDataManager.ClearBattleData((Action) (() =>
      {
        FightDataManager.StoryBreakCacheData();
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
    Singleton<SkillUIManager>.instance.SetTouchPanelActive(false);
    Singleton<FightCalculateService>.instance.RegisterDialogueEndFun(new CalculateDelegateEvent(this.DialogueEndFun));
    FightDataManager.StartFightCalculateDialogue();
  }

  private void DialogueEndFun() => this.BackToHome();

  private void BackToHome()
  {
    Singleton<FightCalculateService>.instance.ClearBattleDataAndBackHome();
  }

  private void ChangedCalculateOperateType(CalculateOperateType calculateOperate)
  {
    this.calOperateType = calculateOperate;
  }
}

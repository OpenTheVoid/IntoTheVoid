// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.LoseToHome
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime.Quest;
using TPS.RunTime.Skill;
using TPSData;

#nullable disable
namespace TPS.RunTime.Battle;

public class LoseToHome : NormalCalculateBase, IFightCalculate
{
  private CalculateOperateType calOperateType;

  public void EnterStage()
  {
    this.calOperateType = CalculateOperateType.ToBeContinue;
    FightDataManager.ReadyToExitLevelBattle();
    this.SendCalculateNetMsg();
  }

  public void ExitStage()
  {
  }

  protected override void ReceiveSettleDateRes()
  {
    Singleton<FightCalculateService>.instance.RegisterCalculateWinEndFun(new CalculateDelegateEvent(this.CalculateShowEndFun));
    Singleton<FightCalculateService>.instance.RegisterOperateChangedEventFun(new CalculateOperateDelegateEvent(this.ChangedCalculateOperateType));
    if (Singleton<LevelManager>.GetInstance().levelSht.LevelType == LevelType.Activity)
      this.CalculateShowEndFun();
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
    this.CutPlay();
  }

  private void CutPlay() => Singleton<FightCalculateService>.instance.ClearBattleDataAndBackHome();

  private void ChangedCalculateOperateType(CalculateOperateType calculateOperate)
  {
    this.calOperateType = calculateOperate;
  }
}

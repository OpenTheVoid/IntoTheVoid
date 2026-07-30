// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.LoseToMap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MyInk;
using Protos;
using System;
using System.Linq;
using TPS.RunTime.Quest;
using TPSData;

#nullable disable
namespace TPS.RunTime.Battle;

public class LoseToMap : NormalCalculateBase, IFightCalculate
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
    MonoSingleton<DialogueManager>.Instance.ExitDialogue(DialogueType.InsideBattle);
    MonoSingleton<DialogueManager>.Instance.ExitDialogue(DialogueType.Inside);
    GameEntry.Lua.QuestClear(FightDataManager.settleDataRespList.Last<SettleDataResponse>());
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
    {
      FightDataManager.ClearBattleData((Action) (() =>
      {
        Singleton<QuestManager>.instance.ClearAllQuest();
        FightDataManager.rewardRequestList?.Clear();
        FightDataManager.fightExpDataRecord?.DisposeAllData();
        FightDataManager.RepeatCurFight();
      }));
    }
    else
    {
      LevelSht levelSht = Singleton<LevelManager>.instance.levelSht;
      if ((levelSht != null ? (levelSht.EndCameraMove > 0 ? 1 : 0) : 0) != 0)
        this.ExitCutPlay();
      else
        this.ExitCutPlay();
    }
  }

  private void ExitCutPlay()
  {
    Singleton<QuestManager>.instance.ClearAllQuest();
    FightDataManager.rewardRequestList?.Clear();
    FightDataManager.fightExpDataRecord?.DisposeAllData();
    GameEntry.Lua.OpenUIWindow(LuaWindowConfig.LevelWindow);
    FightDataManager.SetBattleActive(false);
  }

  private void ChangedCalculateOperateType(CalculateOperateType calculateOperate)
  {
    this.calOperateType = calculateOperate;
  }
}

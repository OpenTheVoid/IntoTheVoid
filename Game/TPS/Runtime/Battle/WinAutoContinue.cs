// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.WinAutoContinue
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf.Collections;
using MyInk;
using Protos;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.RunTime.Quest;
using TPSData;

#nullable disable
namespace TPS.RunTime.Battle;

public class WinAutoContinue : NormalCalculateBase, IFightCalculate
{
  public void EnterStage()
  {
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
    Singleton<FightCalculateService>.instance.RegisterDialogueEndFun(new CalculateDelegateEvent(this.DialogueEndEvent));
    FightDataManager.StartFightCalculateDialogue();
  }

  private void DialogueEndEvent()
  {
    GameEntry.Lua.QuestClear(FightDataManager.settleDataRespList.Last<SettleDataResponse>());
    this.ReadyToNextLevel();
  }

  private void ReadyToNextLevel()
  {
    FightDataManager.ClearBattleData((Action) (() =>
    {
      RepeatedField<int> nextStoryLevelId = FightDataManager.settleDataRespList.Last<SettleDataResponse>().NextStoryLevelID;
      int num = nextStoryLevelId.Count > 0 ? ((IEnumerable<int>) nextStoryLevelId).First<int>() : 0;
      if (Singleton<ExcelDataLoader>.instance.Get<LevelSht>(num) == null)
      {
        LogManager.LogError($"Story关卡 ={Singleton<LevelManager>.instance.levelID}进入下关时没有发现ID={num}的关卡");
        Singleton<FightCalculateService>.instance.ClearBattleDataAndBackHome();
      }
      else
      {
        FightDataManager.StoryBreakCacheData();
        Singleton<QuestManager>.instance.ClearAllQuest();
        FightDataManager.rewardRequestList?.Clear();
        FightDataManager.fightExpDataRecord?.DisposeAllData();
        FightDataManager.EnterNextLevelWithKeepLevelData(num);
      }
    }));
  }
}

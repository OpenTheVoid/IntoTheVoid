// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.LoseAutoRestart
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

public class LoseAutoRestart : NormalCalculateBase, IFightCalculate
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
    GameEntry.Lua.QuestClear(FightDataManager.settleDataRespList.Last<SettleDataResponse>());
    this.RestartGame();
  }

  private void RestartGame()
  {
    FightDataManager.ClearBattleData((Action) (() =>
    {
      int id = Singleton<LevelManager>.instance.levelSht.ID;
      Singleton<QuestManager>.instance.ClearAllQuest();
      FightDataManager.rewardRequestList?.Clear();
      FightDataManager.fightExpDataRecord?.DisposeAllData();
      FightDataManager.EnterNextLevelWithKeepLevelData(id);
    }));
  }
}

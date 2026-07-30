// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.ExamFightCalculate
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using System;
using TPS.Spawner;
using TPSData;
using UniRx;

#nullable disable
namespace TPS.RunTime.Battle;

public class ExamFightCalculate : IFightCalculate
{
  public void EnterStage()
  {
    Singleton<RORSpawnManager>.instance.ClearAll();
    this.SendCalculateNetMsg();
  }

  private void SendCalculateNetMsg()
  {
    Singleton<FightCalculateService>.instance.RegisterNetEvent(new CalculateDelegateEvent(this.NetCheckEnd));
    Singleton<FightCalculateService>.instance.CheckAndReconnectNet();
  }

  private void NetCheckEnd()
  {
    Singleton<FightCalculateService>.instance.RmvNetEvent(new CalculateDelegateEvent(this.NetCheckEnd));
    Timing.RunCoroutine(FightDataManager.SendQuestMsgToNet(new Action(this.CalculateBattleResult)));
  }

  private void CalculateBattleResult()
  {
    Singleton<FightCalculateService>.instance.RmvNetEvent(new CalculateDelegateEvent(this.CalculateBattleResult));
    FightDataManager.ReadyToExitLevelBattle();
    FightDataManager.SetGameState(GameState.GameCalculate);
    FightDataManager.SendExaminationSettleRequest();
    ObservableExtensions.Subscribe<long>(Observable.First<long>(Observable.Where<long>(Observable.EveryUpdate(), (Func<long, bool>) (_ => FightDataManager.examinationSettleResponse != null))), (Action<long>) (_ =>
    {
      Singleton<FightCalculateService>.instance.CloseNetReconnectCheck();
      if (FightDataManager.FightIsSuccess())
        this.ShowCutscne();
      else
        this.ReadyNextStage();
    }));
  }

  private void ShowCutscne()
  {
    if (FightDataManager.examinationSettleResponse.UpdateInfo.PlayerData.Level == 2)
    {
      this.ShowBattleResult();
    }
    else
    {
      Singleton<FightCalculateService>.instance.RegisterCutsceneBeforeCalculateWindowEvent(new CalculateDelegateEvent(this.ShowBattleResult));
      FightDataManager.PlayExamCutscene();
    }
  }

  private void ShowBattleResult()
  {
    Singleton<FightCalculateService>.instance.RegisterDialogueEndFun(new CalculateDelegateEvent(this.ReadyNextStage));
    Singleton<FightCalculateService>.instance.RegisterCalculateWinEndFun(new CalculateDelegateEvent(FightDataManager.StartFightCalculateDialogue));
    GameEntry.Lua.OpenUIWindow(LuaWindowConfig.ExamCalculateWindow);
  }

  public void ExitStage()
  {
  }

  private void ReadyNextStage()
  {
    Singleton<FightCalculateService>.instance.ClearBattleDataAndBackHome();
  }
}

// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.EndlessWaveContinueCalculate
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using MEC;
using Protos;
using System;
using System.Collections.Generic;
using TPS.GameCheat.Runtime;
using TPS.Lua;
using TPS.RunTime.Map;
using TPS.RunTime.Quest;
using UniRx;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Battle;

public class EndlessWaveContinueCalculate : IFightCalculate
{
  public void EnterStage()
  {
    Singleton<FightCalculateService>.instance.RegisterOperateDeleteEvent(new CalculateOperateDelegateEvent(this.OperateEventFun));
    CheatCommands.CommandSetQuest(true);
    Singleton<AudioManager>.instance.PlayBeUnitVoc(61250259);
    Singleton<AudioManager>.instance.PlayBeUnitVoc(61250264);
    CheatCommands.CommandSetQuest(false);
    if (Singleton<LevelManager>.instance.levelSht.IsAsynchronousEvacuation == 0)
    {
      switch (FightDataManager.endlessWaveCalculateType)
      {
        case EndlessWaveCalculateType.DirectlyToNextWave:
          this.OperateEventFun(CalculateOperateType.ToBeContinue);
          break;
        case EndlessWaveCalculateType.EndWaveLevel:
          this.OperateEventFun(CalculateOperateType.BackToMain);
          break;
        default:
          GlobalEvent.DispatchEvent("FightCalculateToEndlessWave");
          break;
      }
      FightDataManager.ResetEndlessWaveContinueType();
    }
    if (!(Singleton<MapManager>.instance.activeRoom is EndlessRoom activeRoom))
      return;
    QuestEvent.EndlessWaveCalculate(activeRoom.GetCurrentWave());
  }

  public void ExitStage()
  {
    Singleton<FightCalculateService>.instance.RmvOperateDeleteEvent(new CalculateOperateDelegateEvent(this.OperateEventFun));
  }

  private void OperateEventFun(CalculateOperateType operateType)
  {
    if (!Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
      Singleton<FightCalculateService>.instance.RmvOperateDeleteEvent(new CalculateOperateDelegateEvent(this.OperateEventFun));
    switch (operateType)
    {
      case CalculateOperateType.ToBeContinue:
      case CalculateOperateType.EndOfTime:
        if (Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
        {
          RoomManagerDemo.SendActionSubMsg<CS_EndlessChoose>(new CS_EndlessChoose()
          {
            Choose = 1
          });
          FightDataManager.TmpDroppedAwardItems?.Clear();
        }
        Singleton<FightCalculateService>.instance.RegisterNetEvent(new CalculateDelegateEvent(this.NetCheckEnd));
        Singleton<FightCalculateService>.instance.CheckAndReconnectNet();
        break;
      case CalculateOperateType.BackToMain:
        if (Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
        {
          RoomManagerDemo.SendActionSubMsg<CS_EndlessChoose>(new CS_EndlessChoose()
          {
            Choose = 0
          });
          FightDataManager.TmpDroppedAwardItems?.Clear();
          break;
        }
        FightDataManager.SetGameState(GameState.GamePass);
        break;
      default:
        LogManager.LogError($"{nameof (operateType)}, {operateType}, null");
        break;
    }
  }

  private void NetCheckEnd()
  {
    Singleton<FightCalculateService>.instance.RmvNetEvent(new CalculateDelegateEvent(this.NetCheckEnd));
    Singleton<FightCalculateService>.instance.CloseNetReconnectCheck();
    Timing.RunCoroutine(FightDataManager.SendQuestMsgToNet(new Action(this.StartEndlessWaveResult)));
  }

  private void StartEndlessWaveResult()
  {
    Singleton<FightCalculateService>.instance.RegisterNetEvent(new CalculateDelegateEvent(this.BattleResultNetCheckEnd));
    Singleton<FightCalculateService>.instance.CheckAndReconnectNet();
  }

  private void BattleResultNetCheckEnd()
  {
    try
    {
      Singleton<FightCalculateService>.instance.RmvNetEvent(new CalculateDelegateEvent(this.BattleResultNetCheckEnd));
      FightDataManager.SetGameState(GameState.GameCalculate);
      List<SettleDataResponse> settleDataRespList1 = FightDataManager.settleDataRespList;
      // ISSUE: explicit non-virtual call
      int curSettleCount = settleDataRespList1 != null ? (settleDataRespList1.Count) : 0;
      if (!FightDataManager.IsBattleAndEndless())
        FightDataManager.SendSettleDataRequest();
      else
        FightDataManager.DisposeCurStageData();
      if (Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
      {
        if (Singleton<RoomManagerDemo>.instance.HasEndlessContinue)
          return;
        Singleton<RoomManagerDemo>.instance.HasEndlessContinue = true;
        FightDataManager.SendMultiPlayerSettleDataRequest();
      }
      ObservableExtensions.Subscribe<long>(Observable.First<long>(Observable.Where<long>(Observable.EveryUpdate(), (Func<long, bool>) (_ =>
      {
        List<SettleDataResponse> settleDataRespList2 = FightDataManager.settleDataRespList;
        // ISSUE: explicit non-virtual call
        return settleDataRespList2 != null && (settleDataRespList2.Count) > curSettleCount;
      }))), (Action<long>) (_ =>
      {
        Singleton<FightCalculateService>.instance.CloseNetReconnectCheck();
        FightDataManager.rewardRequestList?.Clear();
        FightDataManager.RefreshDataBySettleDataRsp();
        Singleton<MapManager>.instance.activeRoom?.areaCtrl.ResetSpawnerWeightData();
        QuestEvent.EndlessContinue();
        FightDataManager.SetGameState(GameState.GameFight);
      }));
    }
    catch (Exception ex)
    {
      LogManager.LogError("Endless Caclualte Error " + ex.Message);
    }
  }

  private void EndlessContinueRelease()
  {
    GameEntry.ObjectPool.ReleaseAllUnused();
    GameEntry.ObjectPool.Release();
    GameEntry.Resource.ForceUnloadUnusedAssets(true);
    Resources.UnloadUnusedAssets();
    GC.Collect();
    LuaEnvironment.LuaEnv.GC();
    GC.Collect();
    LuaEnvironment.LuaEnv.GC();
  }
}

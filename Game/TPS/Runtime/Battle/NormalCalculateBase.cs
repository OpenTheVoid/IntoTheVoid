// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.NormalCalculateBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using MEC;
using Protos;
using System;
using System.Collections.Generic;
using UniRx;

#nullable disable
namespace TPS.RunTime.Battle;

public abstract class NormalCalculateBase
{
  protected void SendCalculateNetMsg()
  {
    Singleton<FightCalculateService>.instance.RegisterNetEvent(new CalculateDelegateEvent(this.NetCheckEnd));
    Singleton<FightCalculateService>.instance.CheckAndReconnectNet();
  }

  private void NetCheckEnd()
  {
    Singleton<FightCalculateService>.instance.RmvNetEvent(new CalculateDelegateEvent(this.NetCheckEnd));
    Timing.RunCoroutine(FightDataManager.SendQuestMsgToNet(new Action(this.CalculateNetCheck)));
  }

  private void CalculateNetCheck()
  {
    Singleton<FightCalculateService>.instance.RegisterNetEvent(new CalculateDelegateEvent(this.CalculateBattleResult));
    Singleton<FightCalculateService>.instance.CheckAndReconnectNet();
  }

  private void CalculateBattleResult()
  {
    Singleton<FightCalculateService>.instance.RmvNetEvent(new CalculateDelegateEvent(this.CalculateBattleResult));
    FightDataManager.SetGameState(GameState.GameCalculate);
    List<SettleDataResponse> settleDataRespList1 = FightDataManager.settleDataRespList;
    // ISSUE: explicit non-virtual call
    int curSettleCount = settleDataRespList1 != null ? (settleDataRespList1.Count) : 0;
    if (!FightDataManager.IsBattleAndEndless())
      FightDataManager.SendSettleDataRequest();
    else
      FightDataManager.DisposeCurStageData();
    if (Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
      FightDataManager.SendMultiPlayerSettleDataRequest();
    ObservableExtensions.Subscribe<long>(Observable.First<long>(Observable.Where<long>(Observable.EveryUpdate(), (Func<long, bool>) (_ =>
    {
      List<SettleDataResponse> settleDataRespList2 = FightDataManager.settleDataRespList;
      // ISSUE: explicit non-virtual call
      return (settleDataRespList2 != null ? ((settleDataRespList2.Count) > curSettleCount ? 1 : 0) : 0) != 0 || FightDataManager.IsShowCalculateWin;
    }))), (Action<long>) (_ =>
    {
      Singleton<FightCalculateService>.instance.CloseNetReconnectCheck();
      this.ReceiveSettleDateRes();
    }));
  }

  protected abstract void ReceiveSettleDateRes();
}

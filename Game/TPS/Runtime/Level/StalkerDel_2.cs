// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Level.StalkerDel_2
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using MEC;
using Opsive.Shared.Events;
using Protos;
using System;

#nullable disable
namespace TPS.RunTime.Level;

public class StalkerDel_2(ILevelStalkData stalkData) : StalkerDataBase(stalkData)
{
  private CoroutineHandle timingHandle;

  protected override void InitializeSpecificAsync()
  {
    StalkerConfig stalkerConfig = new StalkerConfig();
    if (!stalkerConfig.IsValid)
    {
      LogManager.LogError("StalkerConfig 配置无效");
    }
    else
    {
      Opsive.Shared.Events.EventHandler.RegisterEvent<bool>("BattleBeginSendSettleData", new Action<bool>(this.OnBeginSettleDataMessage));
      this.timingHandle = Timing.CallDelayed((float) (GameFramework.Utility.Random.GetRandom(stalkerConfig.Parameters[0], stalkerConfig.Parameters[1]) * 1000) / 1000f, (Action) (() =>
      {
        if (this.IsReadyToSpawnStalkerEnemy)
          return;
        ILevelStalkData levelStalkerData = this.levelStalkerData;
        if ((levelStalkerData != null ? (levelStalkerData.IsStalkerSpawn(this.CurrentStalkerWeight) ? 1 : 0) : 0) == 0)
          return;
        this.SetReadyToSpawn(true);
      }));
    }
  }

  private void OnBeginSettleDataMessage(bool isPass)
  {
    if (!isPass)
      return;
    this.IncrementWeight(1f);
  }

  public override void ReceiveStalkerDropResponse(StalkerDropResponse response)
  {
    base.ReceiveStalkerDropResponse(response);
  }

  protected override void DisposeSpecific()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>("BattleBeginSendSettleData", new Action<bool>(this.OnBeginSettleDataMessage));
    if (!this.timingHandle.IsValid)
      return;
    Timing.KillCoroutines(this.timingHandle);
  }
}

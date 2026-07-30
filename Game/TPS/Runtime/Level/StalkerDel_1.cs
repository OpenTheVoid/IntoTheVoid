// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Level.StalkerDel_1
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using Protos;
using System;
using System.Threading;
using System.Threading.Tasks;
using UniRx.Async;

#nullable disable
namespace TPS.RunTime.Level;

public class StalkerDel_1(ILevelStalkData stalkData) : StalkerDataBase(stalkData)
{
  private CancellationTokenSource cancellationTokenSource;
  private int killEnemyCount;
  private int stalkerNeedKillEnemyCount;
  private int intervalMilliseconds;
  private float minNeedWeight;

  protected override void InitializeSpecificAsync()
  {
    StalkerConfig stalkerConfig = new StalkerConfig();
    if (!stalkerConfig.IsValid)
    {
      LogManager.LogError("StalkerConfig 配置无效");
    }
    else
    {
      this.minNeedWeight = stalkerConfig.WeightSet[0];
      this.stalkerNeedKillEnemyCount = stalkerConfig.Parameters[3];
      this.intervalMilliseconds = stalkerConfig.Parameters[2] * 1000;
      if (this.intervalMilliseconds < 0)
        this.intervalMilliseconds = 1000;
      this.killEnemyCount = 0;
      // ISSUE: method pointer
      Opsive.Shared.Events.EventHandler.RegisterEvent<int, int, int, int, int>("KillEnemy", (OnEnemyKillEvent));
      this.cancellationTokenSource = new CancellationTokenSource();
      int initialDelay = (int) Math.Min((long) GameFramework.Utility.Random.GetRandom(stalkerConfig.Parameters[0], stalkerConfig.Parameters[1]) * 1000L, 86400000L);
      if (initialDelay < 0)
        initialDelay = 0;
      this.TimerCalculationAsync(initialDelay, this.cancellationTokenSource.Token);
    }
  }

  private async Task TimerCalculationAsync(int initialDelay, CancellationToken cancellationToken)
  {
    try
    {
      await UniTask.Delay(initialDelay, cancellationToken: cancellationToken);
      // ISSUE: explicit non-virtual call
      if (this.levelStalkerData.IsStalkerSpawn((this.CurrentStalkerWeight)))
      {
        this.SetReadyToSpawn(true);
        // ISSUE: reference to a compiler-generated method
        await UniTask.WaitWhile(new Func<bool>(() => this.IsReadyToSpawnStalkerEnemy), cancellationToken: cancellationToken);
      }
      while (!cancellationToken.IsCancellationRequested)
      {
        UniTask uniTask = UniTask.Delay(this.intervalMilliseconds, cancellationToken: cancellationToken);
        await uniTask;
        // ISSUE: reference to a compiler-generated method
        uniTask = UniTask.WaitWhile(new Func<bool>(() =>
        {
          ILevelStalkData levelStalkerData = this.levelStalkerData;
          return levelStalkerData == null || levelStalkerData.ExistStalkerEmy();
        }), cancellationToken: cancellationToken);
        await uniTask;
        uniTask = UniTask.WaitWhile((Func<bool>) (() => (double) GameGlobalManager.GlobalTimeScale <= 0.0), cancellationToken: cancellationToken);
        await uniTask;
        if (this.GetKillEnemyCount() >= this.stalkerNeedKillEnemyCount)
        {
          this.IncrementWeight(1f);
          // ISSUE: explicit non-virtual call
          if ((double) (this.CurrentStalkerWeight) >= (double) this.minNeedWeight)
          {
            ILevelStalkData levelStalkerData = this.levelStalkerData;
            // ISSUE: explicit non-virtual call
            if ((levelStalkerData != null ? (levelStalkerData.IsStalkerSpawn((this.CurrentStalkerWeight)) ? 1 : 0) : 0) != 0)
            {
              this.SetReadyToSpawn(true);
              // ISSUE: reference to a compiler-generated method
              uniTask = UniTask.WaitWhile(new Func<bool>(() => this.IsReadyToSpawnStalkerEnemy), cancellationToken: cancellationToken);
              await uniTask;
            }
          }
        }
      }
    }
    catch (OperationCanceledException ex)
    {
    }
    catch (Exception ex)
    {
      LogManager.LogError("StalkerDel_1 TimerCalculationAsync 异常: " + ex.Message);
    }
  }

  private int GetKillEnemyCount() => Interlocked.CompareExchange(ref this.killEnemyCount, 0, 0);

  private void OnEnemyKillEvent(int a, int b, int c, int d, int e)
  {
    Interlocked.Increment(ref this.killEnemyCount);
  }

  public override void ReceiveStalkerDropResponse(StalkerDropResponse response)
  {
    base.ReceiveStalkerDropResponse(response);
    if (response == null || response.EnemyID <= 0)
      return;
    Interlocked.Exchange(ref this.killEnemyCount, 0);
  }

  protected override void DisposeSpecific()
  {
    Interlocked.Exchange(ref this.killEnemyCount, 0);
    // ISSUE: method pointer
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int, int, int, int>("KillEnemy", (OnEnemyKillEvent));
    this.cancellationTokenSource?.Cancel();
    this.cancellationTokenSource?.Dispose();
  }
}

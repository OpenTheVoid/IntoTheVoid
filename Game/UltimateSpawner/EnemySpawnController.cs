// Decompiled with JetBrains decompiler
// Type: UltimateSpawner.EnemySpawnController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace UltimateSpawner;

[Serializable]
public class EnemySpawnController : SpawnController
{
  private Timer stopTimer = new Timer();
  [Tooltip("The minimum number of items that should be spawned in the scene at any time. Note that it may take some time to respawn items based upon the 'spawnDelay' values")]
  public int minimumSpawnCount = 4;
  [Tooltip("The minimum amount of time that must pass before another item can spawn")]
  public float spawnDelay = 0.3f;
  public float startDelay;
  [Tooltip("The amount of randomness that should be added to the spawn delay")]
  public float spawnDelayRandomness = 0.2f;
  [Tooltip("Should the controller have a stop condition or should it run forever")]
  public InfiniteStopCondition stopAfter;
  [DisplayCondition("stopAfter", InfiniteStopCondition.TimeElapsed, ConditionType.Equal, DisplayType.Hidden, null)]
  [Tooltip("The amount of time (in seconds) that must pass before stopping the controller")]
  public float stopAfterTime = 15f;
  [DisplayCondition("stopAfter", InfiniteStopCondition.SpawnableCount, ConditionType.Equal, DisplayType.Hidden, null)]
  [Tooltip("The amount of items to spawn before stopping the controller")]
  public int stopAfterSpawnedCount = 16 /*0x10*/;
  [HideInInspector]
  [Tooltip("Called when the controller will stop spawning because it has reached its stop condition")]
  public UnityEvent OnSpawnerStopCondition;

  public override void Awake()
  {
    base.Awake();
    Opsive.Shared.Events.EventHandler.RegisterEvent<int>("EnemySpawn", new Action<int>(this.DeductPoints));
  }

  private void DeductPoints(int points) => this.totalPoints -= points;

  public override IEnumerator SpawnRoutine()
  {
    EnemySpawnController enemySpawnController = this;
    yield return (object) WaitForSecondsNonAlloc.WaitFor(enemySpawnController.startDelay);
    while (enemySpawnController.IsSpawning)
    {
      if (enemySpawnController.StopConditionReached())
      {
        enemySpawnController.StopSpawning();
        enemySpawnController.OnSpawnerStopCondition.Invoke();
        break;
      }
      if (enemySpawnController.SpawnedItemCount < enemySpawnController.minimumSpawnCount)
      {
        yield return (object) WaitForSecondsNonAlloc.WaitFor(enemySpawnController.spawnDelay);
        if (!enemySpawnController.StopConditionReached())
          yield return (object) enemySpawnController.StartCoroutine(enemySpawnController.ItemSpawnRoutine());
        else
          continue;
      }
      yield return (object) WaitForSecondsNonAlloc.WaitFor(enemySpawnController.spawnDelay + UnityEngine.Random.Range(0.0f, enemySpawnController.spawnDelayRandomness));
      int num = enemySpawnController.maximumSpawnCount - enemySpawnController.minimumSpawnCount;
      if (UnityEngine.Random.Range(0, num + 1) > num / 2 && !enemySpawnController.StopConditionReached())
        yield return (object) enemySpawnController.StartCoroutine(enemySpawnController.ItemSpawnRoutine());
    }
  }

  public override void ResetState() => this.stopTimer.Reset();

  private bool StopConditionReached()
  {
    switch (this.stopAfter)
    {
      case InfiniteStopCondition.TimeElapsed:
        if (this.stopTimer.HasElapsed(this.stopAfterTime))
          return true;
        break;
      case InfiniteStopCondition.SpawnableCount:
        if (this.TotalSpawnedItemCount >= this.stopAfterSpawnedCount)
          return true;
        break;
    }
    return false;
  }
}

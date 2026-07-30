// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.TrainingManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using TPS.RunTime.Battle;
using TPS.Spawner;
using XLua;

#nullable disable
namespace TPS.RunTime;

[LuaCallCSharp(GenFlag.No)]
public class TrainingManager : Singleton<TrainingManager>
{
  private const string AreaName = "Enemy";
  private UltimateSpawner.Spawning.Spawner[] allSpawners;
  private Queue<UltimateSpawner.Spawning.Spawner> usableSpawners;
  private readonly List<TrainingUnit> trainingUnits = new List<TrainingUnit>();

  public override void Init()
  {
    base.Init();
    Opsive.Shared.Events.EventHandler.RegisterEvent<GameState>("GameStateChange", new Action<GameState>(this.GameEnd));
  }

  public void Create(int unitLevelID, int level, int Amount, bool isWooden = false)
  {
    this.CreatBefore();
    if (Amount > this.usableSpawners.Count)
      Amount = this.usableSpawners.Count;
    for (int index = 0; index < Amount; ++index)
    {
      UltimateSpawner.Spawning.Spawner _Spawners = this.usableSpawners.Dequeue();
      EnemyUnit enemyAsync = Singleton<EnemyManager>.instance.CreateEnemyAsync(unitLevelID, _Spawners.GetLocation().SpawnPosition, CallBack: (CreateBeObjectSuccessCallback) (beObject => { }), enemyLv: level);
      TrainingUnit trainingUnit = ReferencePool.Acquire<TrainingUnit>();
      trainingUnit.Init((BeUnit) enemyAsync, _Spawners, new Action<TrainingUnit>(this.Die));
      this.trainingUnits.Add(trainingUnit);
      if (isWooden)
        GameTagManager.SetUnitTag((BeUnit) enemyAsync, "Tag_RemoveAITree", string.Empty);
    }
  }

  public void CharacterInvincible(bool invincible = true)
  {
    if (invincible)
      GlobalSystemState.AddFlag(GlobalSystemFlag.TrainingInvincible);
    else
      GlobalSystemState.RemoveFlag(GlobalSystemFlag.TrainingInvincible);
  }

  private void Die(TrainingUnit unit)
  {
    this.trainingUnits.Remove(unit);
    this.usableSpawners.Enqueue(unit.spawner);
    ((IReference) unit).Release();
  }

  private void CreatBefore()
  {
    if (this.allSpawners != null)
      return;
    SpawnerAreaInter spawnerGroupByName = Singleton<GameGlobalManager>.instance.areaCtrl.GetSpawnerGroupByName("Enemy");
    this.allSpawners = spawnerGroupByName.allSpanwers;
    this.usableSpawners = new Queue<UltimateSpawner.Spawning.Spawner>((IEnumerable<UltimateSpawner.Spawning.Spawner>) spawnerGroupByName.allSpanwers);
  }

  public void EnterLevel() => GlobalSystemState.RemoveFlag(GlobalSystemFlag.TrainingInvincible);

  public void ExitLevel()
  {
    GlobalSystemState.RemoveFlag(GlobalSystemFlag.TrainingInvincible);
    for (int index = 0; index < this.trainingUnits.Count; ++index)
      ((IReference) this.trainingUnits[index]).Release();
    this.trainingUnits.Clear();
    this.allSpawners = (UltimateSpawner.Spawning.Spawner[]) null;
    this.usableSpawners?.Clear();
    this.CharacterInvincible(false);
  }

  public void ClearAll()
  {
    Singleton<EnemyManager>.instance.DoDieNoReward();
    for (int index = 0; index < this.trainingUnits.Count; ++index)
    {
      this.usableSpawners.Enqueue(this.trainingUnits[index].spawner);
      ((IReference) this.trainingUnits[index]).Release();
    }
    this.trainingUnits.Clear();
  }

  private void GameEnd(GameState state)
  {
    if (state != GameState.GameCalculate)
      return;
    this.ExitLevel();
  }
}

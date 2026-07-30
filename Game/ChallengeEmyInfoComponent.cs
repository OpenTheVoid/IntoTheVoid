// Decompiled with JetBrains decompiler
// Type: ChallengeEmyInfoComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.Battle;
using UnityEngine;

#nullable disable
public class ChallengeEmyInfoComponent : EntityComponentBase
{
  private int allEnemyCount;
  private bool isRegister;
  private List<int> emyDeadList;

  public override void OnAwake(int uid)
  {
  }

  public override IComponent Copy()
  {
    return (IComponent) ReferencePool.Acquire<ChallengeEmyInfoComponent>();
  }

  public override bool OnEnter()
  {
    if (!this.isRegister)
    {
      this.isRegister = true;
      this.emyDeadList = new List<int>();
      Opsive.Shared.Events.EventHandler.RegisterEvent<int>("ChallengeEntitySpawnerEmyCount", new Action<int>(this.SpawnerEmyCount));
      Opsive.Shared.Events.EventHandler.RegisterEvent<EnemyUnit>("OnEnemyDieEvent", new Action<EnemyUnit>(this.EnmeyDeadEvent));
    }
    return true;
  }

  private void SpawnerEmyCount(int count) => this.allEnemyCount += Mathf.Max(0, count);

  private void EnmeyDeadEvent(EnemyUnit enemyUnit)
  {
    if (this.emyDeadList != null && !this.emyDeadList.Contains(enemyUnit.UID))
      this.emyDeadList.Add(enemyUnit.UID);
    int? count = this.emyDeadList?.Count;
    int allEnemyCount = this.allEnemyCount;
    if (!((count ?? default) >= allEnemyCount & count.HasValue) || FightDataManager.FightIsEnd())
      return;
    FightDataManager.SetGameState(GameState.GameBreak);
  }

  public override bool OnExit()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int>("ChallengeEntitySpawnerEmyCount", new Action<int>(this.SpawnerEmyCount));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<EnemyUnit>("OnEnemyDieEvent", new Action<EnemyUnit>(this.EnmeyDeadEvent));
    this.isRegister = false;
    return true;
  }
}

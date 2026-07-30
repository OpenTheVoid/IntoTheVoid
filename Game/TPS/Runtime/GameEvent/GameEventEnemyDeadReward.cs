// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventEnemyDeadReward
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using TPS.RunTime.Battle;
using TPS.RunTime.Quest;
using TPSData;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class GameEventEnemyDeadReward : IGameEvent
{
  private int listenEnemyCount;
  private EnemyUnit _enemyUnit;

  public override string GameEventTag => nameof (GameEventEnemyDeadReward);

  public override void Init(BaseUnit baseUnit)
  {
    this.target = baseUnit;
    this._enemyUnit = baseUnit as EnemyUnit;
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this._enemyUnit, "OnEnemyDieEvent", new Action(this.EventListenImplement));
  }

  public override void UnInit()
  {
    if (this._enemyUnit == null)
      return;
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this._enemyUnit, "OnEnemyDieEvent", new Action(this.EventListenImplement));
  }

  private void EventListenImplement()
  {
    if (this._enemyUnit == null)
      return;
    TeamUnit teamUnit = Singleton<TeamManager>.instance.TeamUnit;
    if (teamUnit == null)
      return;
    int excelId = this._enemyUnit.ExcelID;
    int gold = this._enemyUnit.EnemyLevelSht.Gold;
    teamUnit.AddAttrValue(AttributeType.Gold, (float) gold);
    FightDataManager.accumulateGoldCount += gold;
    QuestEvent.GetRogueGold(gold);
    Singleton<GameTagManager>.GetInstance().SetEnemyTag(excelId);
  }
}

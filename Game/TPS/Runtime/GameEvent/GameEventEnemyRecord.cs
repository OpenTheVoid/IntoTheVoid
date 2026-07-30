// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventEnemyRecord
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using TPS.Lua;
using TPS.RunTime.Battle;
using TPSData;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class GameEventEnemyRecord : IGameEvent
{
  private EnemyUnit _enemyUnit;

  public override string GameEventTag => nameof (GameEventEnemyRecord);

  public override void Init(BaseUnit baseUnit)
  {
    this.target = baseUnit;
    this._enemyUnit = baseUnit as EnemyUnit;
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this._enemyUnit, "OnEnemyDieEvent", new Action(this.EventListenImplement));
    Opsive.Shared.Events.EventHandler.RegisterEvent<BeAttachPointUnit>((object) this._enemyUnit, "OnBreakAttachPoint", new Action<BeAttachPointUnit>(this.WeaknessBreakEventFun));
  }

  private void WeaknessBreakEventFun(BeAttachPointUnit weakUnit)
  {
    DamageProcessInfo lastDamageInfo = weakUnit.LastDamageInfo;
    if (lastDamageInfo == null || !lastDamageInfo.hitWeakness)
      return;
    BeUnit attacker = lastDamageInfo.Attacker;
    if ((attacker != null ? attacker.UID : 0) != Singleton<CharacterManager>.instance.Character.UID)
      return;
    string recordName = "行为统计_累计弱点击破";
    GameRecordManager.SaveRecord(recordName, "int_击破弱点的次数", GameRecordManager.GetIntRecord(recordName, "int_击破弱点的次数", 0) + 1);
  }

  public override void UnInit()
  {
    if (this._enemyUnit == null)
      return;
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this._enemyUnit, "OnEnemyDieEvent", new Action(this.EventListenImplement));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<BeAttachPointUnit>((object) this._enemyUnit, "OnBreakAttachPoint", new Action<BeAttachPointUnit>(this.WeaknessBreakEventFun));
  }

  private void EventListenImplement()
  {
    if (this._enemyUnit == null || LuaCSharpBridgeUtil.GetEnterFightPort() != "NormalEnter")
      return;
    DamageProcessInfo lastDamageInfo = this._enemyUnit.LastDamageInfo;
    BeUnit attacker = lastDamageInfo?.Attacker;
    if (!(attacker is AlliedUnit))
    {
      if (attacker is CharacterUnit)
      {
        if (this._enemyUnit.HasFlag(AIFlag.Elite))
          GameRecordManager.SaveRecord("杀敌统计", "int_击败精英小怪数量", GameRecordManager.GetIntRecord("杀敌统计", "int_击败精英小怪数量", 0) + 1);
        else if (this._enemyUnit.EnemyLevelSht.EnmType == EnmType.Epic)
          GameRecordManager.SaveRecord("杀敌统计", "int_击败BOSS数量", GameRecordManager.GetIntRecord("杀敌统计", "int_击败BOSS数量", 0) + 1);
        else
          GameRecordManager.SaveRecord("杀敌统计", "int_击败非精英小怪数量", GameRecordManager.GetIntRecord("杀敌统计", "int_击败非精英小怪数量", 0) + 1);
        if (lastDamageInfo.isShootSkill || lastDamageInfo.isReloadSkill)
          GameRecordManager.SaveRecord("杀敌统计", "int_武器击杀数量", GameRecordManager.GetIntRecord("杀敌统计", "int_武器击杀数量", 0) + 1);
        else
          GameRecordManager.SaveRecord("杀敌统计", "int_技能击杀数量", GameRecordManager.GetIntRecord("杀敌统计", "int_技能击杀数量", 0) + 1);
      }
      else if (this._enemyUnit.HasFlag(AIFlag.Elite))
        GameRecordManager.SaveRecord("杀敌统计", "int_击败精英小怪数量", GameRecordManager.GetIntRecord("杀敌统计", "int_击败精英小怪数量", 0) + 1);
      else if (this._enemyUnit.EnemyLevelSht.EnmType == EnmType.Epic)
        GameRecordManager.SaveRecord("杀敌统计", "int_击败BOSS数量", GameRecordManager.GetIntRecord("杀敌统计", "int_击败BOSS数量", 0) + 1);
    }
    else if (this._enemyUnit.HasFlag(AIFlag.Elite))
      GameRecordManager.SaveRecord("杀敌统计", "int_随从击败精英小怪数量", GameRecordManager.GetIntRecord("杀敌统计", "int_随从击败精英小怪数量", 0) + 1);
    else if (this._enemyUnit.EnemyLevelSht.EnmType == EnmType.Epic)
      GameRecordManager.SaveRecord("杀敌统计", "int_随从击败BOSS数量", GameRecordManager.GetIntRecord("杀敌统计", "int_随从击败BOSS数量", 0) + 1);
    else
      GameRecordManager.SaveRecord("杀敌统计", "int_随从击败非精英小怪数量", GameRecordManager.GetIntRecord("杀敌统计", "int_随从击败非精英小怪数量", 0) + 1);
    FightDataManager.AddEnemyDeadExp(this._enemyUnit);
    FightDataManager.AddDeadEmy(this._enemyUnit);
  }
}

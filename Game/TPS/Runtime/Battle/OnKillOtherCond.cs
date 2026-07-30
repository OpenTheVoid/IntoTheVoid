// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.OnKillOtherCond
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPS.RunTime.Skill;
using TPSData;

#nullable disable
namespace TPS.RunTime.Battle;

public class OnKillOtherCond : ConditionBase
{
  public SharedPInt SkillID;
  public SharedPBool Critical;
  public SkillIndex SkillType;
  public OnHitOtherCond.HitOtherUnitType UnitType;
  public OnKillOtherCond.EventType killType;

  public override void OnAwake(int uid)
  {
    this.SkillID?.SafeSetReferenceID(uid);
    this.Critical?.SafeSetReferenceID(uid);
  }

  public override void Clear()
  {
    SharedPInt skillId = this.SkillID;
    if (skillId != null)
      ((IReference) skillId).Release();
    SharedPBool critical = this.Critical;
    if (critical == null)
      return;
    ((IReference) critical).Release();
  }

  public override IConditionComponent Copy()
  {
    OnKillOtherCond onKillOtherCond = ReferencePool.Acquire<OnKillOtherCond>();
    onKillOtherCond.SkillID = this.SkillID?.Copy();
    onKillOtherCond.Critical = this.Critical?.Copy();
    onKillOtherCond.SkillType = this.SkillType;
    onKillOtherCond.killType = this.killType;
    onKillOtherCond.UnitType = this.UnitType;
    return (IConditionComponent) onKillOtherCond;
  }

  public override bool OnCondition()
  {
    if (!(this.beUnit is BuffUnit beUnit))
      return false;
    BeUnit receiver;
    switch (this.killType)
    {
      case OnKillOtherCond.EventType.OnKillOther:
        EventParams.DamageInfoCache damageInfoCache1;
        if (!beUnit.TryGetEventArg<EventParams.DamageInfoCache>(BuffTriggerEventType.OnKillOther, out damageInfoCache1))
        {
          LogManager.UnitLogError(this.beUnit, $"@策划 获取{(Enum) BuffTriggerEventType.OnKillOther}参数失败，请检查配置");
          return false;
        }
        if (damageInfoCache1.DamageProcessInfo == null)
          return false;
        receiver = damageInfoCache1.DamageProcessInfo.Receiver;
        break;
      case OnKillOtherCond.EventType.OnKillOtherBefore:
        EventParams.DamageInfoCache damageInfoCache2;
        if (!beUnit.TryGetEventArg<EventParams.DamageInfoCache>(BuffTriggerEventType.OnKillOtherBefore, out damageInfoCache2))
        {
          LogManager.UnitLogError(this.beUnit, $"@策划 获取{(Enum) BuffTriggerEventType.OnKillOtherBefore}参数失败，请检查配置");
          return false;
        }
        if (damageInfoCache2.DamageProcessInfo == null)
          return false;
        receiver = damageInfoCache2.DamageProcessInfo.Receiver;
        break;
      default:
        return false;
    }
    return this.AssertSkillID(receiver.LastDamageInfo) && this.AssertCritical(receiver.LastDamageInfo) && this.AssertUnitSkillType(receiver.LastDamageInfo) && this.AssertUnitType(receiver);
  }

  private bool AssertSkillID(DamageProcessInfo otherLastDamageInfo)
  {
    if (this.SkillID == null)
      return true;
    return otherLastDamageInfo.originalSkillOrBuff is SkillUnitBase originalSkillOrBuff && originalSkillOrBuff.ExcelID == this.SkillID.Value;
  }

  private bool AssertCritical(DamageProcessInfo otherLastDamageInfo)
  {
    return this.Critical == null || otherLastDamageInfo.criticalInfo.critLevel > 0;
  }

  private bool AssertUnitSkillType(DamageProcessInfo otherLastDamageInfo)
  {
    if (this.SkillType == SkillIndex.Null)
      return true;
    return otherLastDamageInfo.Attacker is CharacterUnit && otherLastDamageInfo.originalSkillOrBuff is SkillUnitBase originalSkillOrBuff && originalSkillOrBuff.RuntimeType == this.SkillType;
  }

  private bool AssertUnitType(BeUnit other)
  {
    if (this.UnitType == OnHitOtherCond.HitOtherUnitType.Null)
      return true;
    switch (this.UnitType)
    {
      case OnHitOtherCond.HitOtherUnitType.Null:
        return true;
      case OnHitOtherCond.HitOtherUnitType.角色单位:
        return other is CharacterUnit;
      case OnHitOtherCond.HitOtherUnitType.Drone:
        return other is AlliedUnit;
      case OnHitOtherCond.HitOtherUnitType.普通怪物:
        return other is EnemyUnit;
      case OnHitOtherCond.HitOtherUnitType.精英怪物:
        return other is EnemyUnit enemyUnit1 && enemyUnit1.HasFlag(AIFlag.Elite);
      case OnHitOtherCond.HitOtherUnitType.Boss怪物:
        return other is EnemyUnit enemyUnit2 && enemyUnit2.EnemyLevelSht.EnmType == EnmType.Epic;
      case OnHitOtherCond.HitOtherUnitType.本地角色:
        return other.IsLocalPlayer();
      default:
        return false;
    }
  }

  public enum EventType
  {
    OnKillOther,
    OnKillOtherBefore,
  }
}

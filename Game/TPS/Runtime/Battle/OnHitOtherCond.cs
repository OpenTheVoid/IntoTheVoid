// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.OnHitOtherCond
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPS.RunTime.Skill;
using TPSData;

#nullable disable
namespace TPS.RunTime.Battle;

public class OnHitOtherCond : ConditionBase
{
  public SharedPInt SkillID;
  public SharedPInt EntityID;
  public SharedPInt BuffID;
  public SharedPBool Critical;
  public OnHitOtherCond.HitOtherUnitType UnitType;
  public SharedPBool bCheckSkillType;
  public SkillIndex SkillType;
  public OnHitOtherCond.TriggerEventType EventType;
  public SharedPBool isNot;

  public override void EditorInit()
  {
    this.bCheckSkillType = SharedPBool.Acquire();
    this.bCheckSkillType.Value = true;
    this.isNot = SharedPBool.Acquire();
  }

  private bool CheckSkillType() => this.bCheckSkillType != null && this.bCheckSkillType.Value;

  public override void OnAwake(int uid)
  {
    this.SkillID?.SafeSetReferenceID(uid);
    this.EntityID?.SafeSetReferenceID(uid);
    this.Critical?.SafeSetReferenceID(uid);
    this.bCheckSkillType?.SafeSetReferenceID(uid);
    base.OnAwake(uid);
  }

  public override void Clear()
  {
    SharedPInt skillId = this.SkillID;
    if (skillId != null)
      ((IReference) skillId).Release();
    SharedPInt entityId = this.EntityID;
    if (entityId != null)
      ((IReference) entityId).Release();
    SharedPBool critical = this.Critical;
    if (critical != null)
      ((IReference) critical).Release();
    SharedPBool bCheckSkillType = this.bCheckSkillType;
    if (bCheckSkillType != null)
      ((IReference) bCheckSkillType).Release();
    SharedPBool isNot = this.isNot;
    if (isNot == null)
      return;
    ((IReference) isNot).Release();
  }

  public override IConditionComponent Copy()
  {
    OnHitOtherCond onHitOtherCond = ReferencePool.Acquire<OnHitOtherCond>();
    onHitOtherCond.SkillID = this.SkillID?.Copy();
    onHitOtherCond.EntityID = this.EntityID?.Copy();
    onHitOtherCond.Critical = this.Critical?.Copy();
    onHitOtherCond.UnitType = this.UnitType;
    onHitOtherCond.SkillType = this.SkillType;
    onHitOtherCond.bCheckSkillType = this.bCheckSkillType?.Copy();
    onHitOtherCond.EventType = this.EventType;
    onHitOtherCond.isNot = this.isNot?.Copy();
    return (IConditionComponent) onHitOtherCond;
  }

  public override bool OnCondition()
  {
    if (!(this.beUnit is BuffUnit beUnit))
      return false;
    DamageProcessInfo damageProcessInfo;
    switch (this.EventType)
    {
      case OnHitOtherCond.TriggerEventType.OnHitOther:
        EventParams.DamageInfoCache damageInfoCache1;
        if (!beUnit.TryGetEventArg<EventParams.DamageInfoCache>(BuffTriggerEventType.OnHitOther, out damageInfoCache1))
        {
          LogManager.UnitLogError(this.beUnit, $"@策划 获取{(Enum) BuffTriggerEventType.OnHitOther}参数失败，请检查配置");
          return false;
        }
        damageProcessInfo = damageInfoCache1.DamageProcessInfo;
        break;
      case OnHitOtherCond.TriggerEventType.OnHitOtherAfter:
        EventParams.DamageInfoCache damageInfoCache2;
        if (!beUnit.TryGetEventArg<EventParams.DamageInfoCache>(BuffTriggerEventType.OnHitOtherAfter, out damageInfoCache2))
        {
          LogManager.UnitLogError(this.beUnit, $"@策划 获取{(Enum) BuffTriggerEventType.OnHitOtherAfter}参数失败，请检查配置");
          return false;
        }
        damageProcessInfo = damageInfoCache2.DamageProcessInfo;
        break;
      case OnHitOtherCond.TriggerEventType.OnHitOtherBefore:
        EventParams.DamageInfoCache damageInfoCache3;
        if (!beUnit.TryGetEventArg<EventParams.DamageInfoCache>(BuffTriggerEventType.OnHitOtherBefore, out damageInfoCache3))
        {
          LogManager.UnitLogError(this.beUnit, $"@策划 获取{(Enum) BuffTriggerEventType.OnHitOtherBefore}参数失败，请检查配置");
          return false;
        }
        damageProcessInfo = damageInfoCache3.DamageProcessInfo;
        break;
      case OnHitOtherCond.TriggerEventType.OnHit:
        EventParams.DamageInfoCache damageInfoCache4;
        if (!beUnit.TryGetEventArg<EventParams.DamageInfoCache>(BuffTriggerEventType.OnHit, out damageInfoCache4))
        {
          LogManager.UnitLogError(this.beUnit, $"@策划 获取{(Enum) BuffTriggerEventType.OnHit}参数失败，请检查配置");
          return false;
        }
        damageProcessInfo = damageInfoCache4.DamageProcessInfo;
        break;
      case OnHitOtherCond.TriggerEventType.OnCalculateBeDamageAfter:
        EventParams.DamageInfoCache damageInfoCache5;
        if (!beUnit.TryGetEventArg<EventParams.DamageInfoCache>(BuffTriggerEventType.CalculateBeGiveDamageAfter, out damageInfoCache5))
        {
          LogManager.UnitLogError(this.beUnit, $"@策划 获取{(Enum) BuffTriggerEventType.CalculateBeGiveDamageAfter}参数失败，请检查配置");
          return false;
        }
        damageProcessInfo = damageInfoCache5.DamageProcessInfo;
        break;
      case OnHitOtherCond.TriggerEventType.OnKillOther:
        EventParams.DamageInfoCache damageInfoCache6;
        if (!beUnit.TryGetEventArg<EventParams.DamageInfoCache>(BuffTriggerEventType.OnKillOther, out damageInfoCache6))
        {
          LogManager.UnitLogError(this.beUnit, $"@策划 获取{(Enum) BuffTriggerEventType.OnKillOther}参数失败，请检查配置");
          return false;
        }
        damageProcessInfo = damageInfoCache6.DamageProcessInfo;
        break;
      case OnHitOtherCond.TriggerEventType.OnCalculateGiveDamageAfter:
        EventParams.DamageInfoCache damageInfoCache7;
        if (!beUnit.TryGetEventArg<EventParams.DamageInfoCache>(BuffTriggerEventType.CalculateGiveDamageAfter, out damageInfoCache7))
        {
          LogManager.UnitLogError(this.beUnit, $"@策划 获取{(Enum) BuffTriggerEventType.CalculateGiveDamageAfter}参数失败，请检查配置");
          return false;
        }
        damageProcessInfo = damageInfoCache7.DamageProcessInfo;
        break;
      default:
        LogManager.LogError($" {this.beUnit.ExcelID} 未实现类型{this.EventType}");
        return false;
    }
    bool flag = this.AssertSkillID(damageProcessInfo) && this.AssertEntityID(damageProcessInfo) && this.AssertBuffID(damageProcessInfo) && this.AssertCritical(damageProcessInfo) && this.AssertUnitType(damageProcessInfo.Receiver) && this.AssertAttackerUnitSkillIndex(damageProcessInfo);
    SharedPBool isNot = this.isNot;
    return (isNot != null ? (isNot.Value ? 1 : 0) : 0) != 0 ? !flag : flag;
  }

  private bool AssertSkillID(DamageProcessInfo otherLastDamageInfo)
  {
    if (this.SkillID == null)
      return true;
    return otherLastDamageInfo.originalSkillOrBuff != null && otherLastDamageInfo.originalSkillOrBuff.ExcelID == this.SkillID.Value;
  }

  private bool AssertEntityID(DamageProcessInfo otherLastDamageInfo)
  {
    return this.EntityID == null || otherLastDamageInfo.sourceInfo.ExcelID == this.EntityID.Value;
  }

  private bool AssertBuffID(DamageProcessInfo otherLastDamageInfo)
  {
    return this.BuffID == null || otherLastDamageInfo.sourceInfo.ExcelID == this.BuffID.Value;
  }

  private bool AssertCritical(DamageProcessInfo otherLastDamageInfo)
  {
    return this.Critical == null || otherLastDamageInfo.criticalInfo.critLevel > 0 == this.Critical.Value;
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
      default:
        return false;
    }
  }

  private bool AssertAttackerUnitSkillIndex(DamageProcessInfo otherLastDamageInfo)
  {
    if (this.bCheckSkillType == null || !this.bCheckSkillType.Value)
      return true;
    return otherLastDamageInfo.Attacker is CharacterUnit attacker && this.AssertUnitSkillType(attacker, otherLastDamageInfo);
  }

  private bool AssertUnitSkillType(CharacterUnit character, DamageProcessInfo otherLastDamageInfo)
  {
    return character != null && otherLastDamageInfo.originalSkillOrBuff is SkillUnitBase originalSkillOrBuff && originalSkillOrBuff.RuntimeType == this.SkillType;
  }

  public enum HitOtherUnitType
  {
    Null,
    角色单位,
    Drone,
    普通怪物,
    精英怪物,
    Boss怪物,
    本地角色,
  }

  public enum TriggerEventType
  {
    OnHitOther,
    OnHitOtherAfter,
    OnHitOtherBefore,
    OnHit,
    OnKillOtherBefore,
    OnCalculateBeDamageAfter,
    OnKillOther,
    OnCalculateGiveDamageAfter,
  }
}

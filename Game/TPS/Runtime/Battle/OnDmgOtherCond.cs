// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.OnDmgOtherCond
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPS.RunTime.Skill;
using TPSData;

#nullable disable
namespace TPS.RunTime.Battle;

public class OnDmgOtherCond : ConditionBase
{
  public SharedPInt SkillID;
  public OnHitOtherCond.HitOtherUnitType UnitType;
  public SharedPBool bCheckSkillType;
  public SkillIndex SkillType;
  public OnDmgOtherCond.TriggerEventType EventType;
  public SharedPBool isNot;

  private bool CheckSkillType() => this.bCheckSkillType != null && this.bCheckSkillType.Value;

  public override void OnAwake(int uid)
  {
    this.SkillID?.SafeSetReferenceID(uid);
    this.bCheckSkillType?.SafeSetReferenceID(uid);
    base.OnAwake(uid);
  }

  public override void Clear()
  {
    SharedPInt skillId = this.SkillID;
    if (skillId != null)
      ((IReference) skillId).Release();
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
    OnDmgOtherCond onDmgOtherCond = ReferencePool.Acquire<OnDmgOtherCond>();
    onDmgOtherCond.SkillID = this.SkillID?.Copy();
    onDmgOtherCond.SkillType = this.SkillType;
    onDmgOtherCond.bCheckSkillType = this.bCheckSkillType?.Copy();
    onDmgOtherCond.isNot = this.isNot?.Copy();
    onDmgOtherCond.EventType = this.EventType;
    return (IConditionComponent) onDmgOtherCond;
  }

  public override bool OnCondition()
  {
    if (!(this.beUnit is BuffUnit beUnit))
      return false;
    DamageProcessInfo damageProcessInfo;
    switch (this.EventType)
    {
      case OnDmgOtherCond.TriggerEventType.OnCalculateDamageAfter:
        EventParams.DamageInfoCache damageInfoCache1;
        if (!beUnit.TryGetEventArg<EventParams.DamageInfoCache>(BuffTriggerEventType.CalculateGiveDamageAfter, out damageInfoCache1))
        {
          LogManager.UnitLogError(this.beUnit, $"@策划 获取{(Enum) BuffTriggerEventType.CalculateGiveDamageAfter}参数失败，请检查配置");
          return false;
        }
        damageProcessInfo = damageInfoCache1.DamageProcessInfo;
        break;
      case OnDmgOtherCond.TriggerEventType.OnCalculateBeDamageAfter:
        EventParams.DamageInfoCache damageInfoCache2;
        if (!beUnit.TryGetEventArg<EventParams.DamageInfoCache>(BuffTriggerEventType.CalculateBeGiveDamageAfter, out damageInfoCache2))
        {
          LogManager.UnitLogError(this.beUnit, $"@策划 获取{(Enum) BuffTriggerEventType.CalculateBeGiveDamageAfter}参数失败，请检查配置");
          return false;
        }
        damageProcessInfo = damageInfoCache2.DamageProcessInfo;
        break;
      default:
        throw new ArgumentOutOfRangeException();
    }
    if (damageProcessInfo?.Receiver == null)
    {
      LogManager.UnitLogError(this.beUnit, "被击单位 或者 伤害信息为Null");
      return false;
    }
    bool flag = this.AssertSkillID(damageProcessInfo) && this.AssertUnitType(damageProcessInfo.Receiver) && this.AssertAttackerUnitSkillIndex(damageProcessInfo);
    SharedPBool isNot = this.isNot;
    return (isNot != null ? (isNot.Value ? 1 : 0) : 0) != 0 ? !flag : flag;
  }

  private bool AssertSkillID(DamageProcessInfo otherLastDamageProcessInfo)
  {
    if (this.SkillID == null)
      return true;
    return otherLastDamageProcessInfo.originalSkillOrBuff is SkillUnitBase originalSkillOrBuff && originalSkillOrBuff.ExcelID == this.SkillID.Value;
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

  private bool AssertAttackerUnitSkillIndex(DamageProcessInfo otherLastDamageProcessInfo)
  {
    if (this.bCheckSkillType == null || !this.bCheckSkillType.Value)
      return true;
    return otherLastDamageProcessInfo.Attacker is CharacterUnit attacker && this.AssertUnitSkillType(attacker, otherLastDamageProcessInfo);
  }

  private bool AssertUnitSkillType(
    CharacterUnit character,
    DamageProcessInfo otherLastDamageProcessInfo)
  {
    return character != null && otherLastDamageProcessInfo.originalSkillOrBuff is SkillUnitBase originalSkillOrBuff && originalSkillOrBuff.RuntimeType == this.SkillType;
  }

  public enum TriggerEventType
  {
    OnCalculateDamageAfter,
    OnCalculateBeDamageAfter,
  }
}

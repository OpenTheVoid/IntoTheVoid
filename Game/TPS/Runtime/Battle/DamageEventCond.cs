// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.DamageEventCond
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime.Skill;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Battle;

public class DamageEventCond : ConditionBase
{
  public BuffTriggerEventType EventType;
  public DamageEventCond.IDamageEventCond Cond;
  public SharedPBool IsReverse;

  public override void EditorInit()
  {
    this.EventType = BuffTriggerEventType.None;
    this.IsReverse = SharedPBool.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.Cond?.SafeSetReferenceID(uid);
    this.IsReverse?.SafeSetReferenceID(uid);
  }

  public override IConditionComponent Copy()
  {
    DamageEventCond damageEventCond = ReferencePool.Acquire<DamageEventCond>();
    damageEventCond.Cond = this.Cond?.Copy();
    damageEventCond.EventType = this.EventType;
    damageEventCond.IsReverse = this.IsReverse?.Copy();
    return (IConditionComponent) damageEventCond;
  }

  public override void Clear()
  {
    SharedPBool isReverse = this.IsReverse;
    if (isReverse == null)
      return;
    ((IReference) isReverse).Release();
  }

  public override bool OnCondition()
  {
    if (!(this.beUnit is BuffUnit beUnit))
    {
      LogManager.LogError($"{this.beUnit.ExcelID}:DamageInfo有关的条件判定(Buff限定) 只能用在buff里");
      return false;
    }
    EventParams.DamageInfoCache damageInfoCache;
    if (!beUnit.TryGetEventArg<EventParams.DamageInfoCache>(this.EventType, out damageInfoCache))
    {
      LogManager.LogError($"{this.beUnit.ExcelID}:DamageInfo有关的条件判定(Buff限定) 触发 {this.EventType} 时并没有 DamageInfo 数据保存");
      return false;
    }
    DamageProcessInfo damageProcessInfo = damageInfoCache.DamageProcessInfo;
    if (damageProcessInfo == null)
    {
      LogManager.LogError($"{this.beUnit.ExcelID}:DamageInfo有关的条件判定(Buff限定) 触发 {this.EventType} 时拿到的 DamageInfo 为空");
      return false;
    }
    DamageEventCond.IDamageEventCond cond = this.Cond;
    bool flag = cond != null && cond.Invoke(damageProcessInfo);
    SharedPBool isReverse = this.IsReverse;
    return (isReverse != null ? (isReverse.GetValue() ? 1 : 0) : 0) == 0 ? flag : !flag;
  }

  public interface IDamageEventCond : 
    IDynamicReference,
    IDynamicCopy<DamageEventCond.IDamageEventCond>,
    IReference
  {
    bool Invoke(DamageProcessInfo damageProcessInfo);
  }

  public abstract class DamageEventCondBase : 
    DamageEventCond.IDamageEventCond,
    IDynamicReference,
    IDynamicCopy<DamageEventCond.IDamageEventCond>,
    IReference
  {
    public abstract void SafeSetReferenceID(int uid);

    public abstract DamageEventCond.IDamageEventCond Copy();

    public abstract void Clear();

    public abstract bool Invoke(DamageProcessInfo damageProcessInfo);
  }

  public class AttackerIDCond : DamageEventCond.DamageEventCondBase
  {
    public SharedPInt ID;

    public override void SafeSetReferenceID(int uid) => this.ID?.SafeSetReferenceID(uid);

    public override DamageEventCond.IDamageEventCond Copy()
    {
      DamageEventCond.AttackerIDCond attackerIdCond = ReferencePool.Acquire<DamageEventCond.AttackerIDCond>();
      attackerIdCond.ID = this.ID?.Copy();
      return (DamageEventCond.IDamageEventCond) attackerIdCond;
    }

    public override void Clear()
    {
      SharedPInt id = this.ID;
      if (id == null)
        return;
      ((IReference) id).Release();
    }

    public override bool Invoke(DamageProcessInfo damageProcessInfo)
    {
      if (this.ID == null)
        return false;
      BeUnit attacker = damageProcessInfo.Attacker;
      if (attacker == null)
        return false;
      int num = this.ID.GetValue();
      if (attacker is CharacterUnit characterUnit)
        return num == characterUnit.ExcelID;
      if (attacker is EnemyUnit enemyUnit)
        return num == enemyUnit.EnemyLevelID;
      if (attacker is InteractiveUnit interactiveUnit)
        return num == interactiveUnit.LevelID;
      if (attacker is AlliedUnit alliedUnit)
        return num == alliedUnit.AlliedLevelID;
      LogManager.LogError("判断攻击者ID：未实现要判断的单位类型");
      return false;
    }
  }

  public class DirectUnitIDCond : DamageEventCond.DamageEventCondBase
  {
    public SharedPInt ID;

    public override void SafeSetReferenceID(int uid) => this.ID?.SafeSetReferenceID(uid);

    public override DamageEventCond.IDamageEventCond Copy()
    {
      DamageEventCond.DirectUnitIDCond directUnitIdCond = ReferencePool.Acquire<DamageEventCond.DirectUnitIDCond>();
      directUnitIdCond.ID = this.ID?.Copy();
      return (DamageEventCond.IDamageEventCond) directUnitIdCond;
    }

    public override void Clear()
    {
      SharedPInt id = this.ID;
      if (id == null)
        return;
      ((IReference) id).Release();
    }

    public override bool Invoke(DamageProcessInfo damageProcessInfo)
    {
      return this.ID != null && this.ID.GetValue() == damageProcessInfo.directUnitID;
    }
  }

  public class SkillIndexCond : DamageEventCond.DamageEventCondBase
  {
    public SkillIndex SkillType;

    public override void SafeSetReferenceID(int uid)
    {
    }

    public override DamageEventCond.IDamageEventCond Copy()
    {
      DamageEventCond.SkillIndexCond skillIndexCond = ReferencePool.Acquire<DamageEventCond.SkillIndexCond>();
      skillIndexCond.SkillType = this.SkillType;
      return (DamageEventCond.IDamageEventCond) skillIndexCond;
    }

    public override void Clear()
    {
    }

    public override bool Invoke(DamageProcessInfo damageProcessInfo)
    {
      if (this.SkillType == SkillIndex.Null)
        return true;
      return damageProcessInfo.originalSkillOrBuff is SkillUnitBase originalSkillOrBuff && originalSkillOrBuff.RuntimeType == this.SkillType;
    }
  }

  public class DamageSourceCond : DamageEventCond.DamageEventCondBase
  {
    public override void SafeSetReferenceID(int uid)
    {
    }

    public override DamageEventCond.IDamageEventCond Copy()
    {
      return (DamageEventCond.IDamageEventCond) ReferencePool.Acquire<DamageEventCond.DamageSourceCond>();
    }

    public override void Clear()
    {
    }

    public override bool Invoke(DamageProcessInfo damageInfo)
    {
      return damageInfo.originalSkillOrBuff is SkillUnitBase;
    }
  }

  public class UnitTypeCond : DamageEventCond.DamageEventCondBase
  {
    public OnHitOtherCond.HitOtherUnitType UnitType;

    public override void SafeSetReferenceID(int uid)
    {
    }

    public override DamageEventCond.IDamageEventCond Copy()
    {
      DamageEventCond.UnitTypeCond unitTypeCond = ReferencePool.Acquire<DamageEventCond.UnitTypeCond>();
      unitTypeCond.UnitType = this.UnitType;
      return (DamageEventCond.IDamageEventCond) unitTypeCond;
    }

    public override void Clear()
    {
    }

    public override bool Invoke(DamageProcessInfo damageInfo)
    {
      if (this.UnitType == OnHitOtherCond.HitOtherUnitType.Null)
        return true;
      BeUnit attacker = damageInfo.Attacker;
      switch (this.UnitType)
      {
        case OnHitOtherCond.HitOtherUnitType.Null:
          return true;
        case OnHitOtherCond.HitOtherUnitType.角色单位:
          return attacker is CharacterUnit;
        case OnHitOtherCond.HitOtherUnitType.Drone:
          return attacker is AlliedUnit;
        case OnHitOtherCond.HitOtherUnitType.普通怪物:
          return attacker is EnemyUnit;
        case OnHitOtherCond.HitOtherUnitType.精英怪物:
          return attacker is EnemyUnit enemyUnit1 && enemyUnit1.HasFlag(AIFlag.Elite);
        case OnHitOtherCond.HitOtherUnitType.Boss怪物:
          return attacker is EnemyUnit enemyUnit2 && enemyUnit2.EnemyLevelSht.EnmType == EnmType.Epic;
        case OnHitOtherCond.HitOtherUnitType.本地角色:
          return attacker.IsLocalPlayer();
        default:
          return false;
      }
    }
  }

  public class ReceiverUnitTypeCond : DamageEventCond.DamageEventCondBase
  {
    public OnHitOtherCond.HitOtherUnitType UnitType;

    public override void SafeSetReferenceID(int uid)
    {
    }

    public override DamageEventCond.IDamageEventCond Copy()
    {
      DamageEventCond.ReceiverUnitTypeCond receiverUnitTypeCond = ReferencePool.Acquire<DamageEventCond.ReceiverUnitTypeCond>();
      receiverUnitTypeCond.UnitType = this.UnitType;
      return (DamageEventCond.IDamageEventCond) receiverUnitTypeCond;
    }

    public override void Clear()
    {
    }

    public override bool Invoke(DamageProcessInfo damageInfo)
    {
      if (this.UnitType == OnHitOtherCond.HitOtherUnitType.Null)
        return true;
      BeUnit receiver = damageInfo.Receiver;
      switch (this.UnitType)
      {
        case OnHitOtherCond.HitOtherUnitType.Null:
          return true;
        case OnHitOtherCond.HitOtherUnitType.角色单位:
          return receiver is CharacterUnit;
        case OnHitOtherCond.HitOtherUnitType.Drone:
          return receiver is AlliedUnit;
        case OnHitOtherCond.HitOtherUnitType.普通怪物:
          return receiver is EnemyUnit;
        case OnHitOtherCond.HitOtherUnitType.精英怪物:
          return receiver is EnemyUnit enemyUnit1 && enemyUnit1.HasFlag(AIFlag.Elite);
        case OnHitOtherCond.HitOtherUnitType.Boss怪物:
          return receiver is EnemyUnit enemyUnit2 && enemyUnit2.EnemyLevelSht.EnmType == EnmType.Epic;
        case OnHitOtherCond.HitOtherUnitType.本地角色:
          return receiver.IsLocalPlayer();
        default:
          return false;
      }
    }
  }

  public class SeckillCond : DamageEventCond.DamageEventCondBase
  {
    public BeUnitCampRelation Camp;

    public override void SafeSetReferenceID(int uid)
    {
    }

    public override DamageEventCond.IDamageEventCond Copy()
    {
      DamageEventCond.SeckillCond seckillCond = ReferencePool.Acquire<DamageEventCond.SeckillCond>();
      seckillCond.Camp = this.Camp;
      return (DamageEventCond.IDamageEventCond) seckillCond;
    }

    public override void Clear()
    {
    }

    public override bool Invoke(DamageProcessInfo damageInfo)
    {
      BeUnit attacker = damageInfo.Attacker;
      BeUnit receiver = damageInfo.Receiver;
      return attacker != null && receiver != null && BeUnitCampUtility.CheckCampRelation(receiver, attacker, this.Camp) && (double) damageInfo.damage >= (double) receiver.GetAttrValue(AttributeType.MaxHp, AttributeStateType.Final, false);
    }
  }

  public class HitWeakCond : DamageEventCond.DamageEventCondBase
  {
    public override void SafeSetReferenceID(int uid)
    {
    }

    public override DamageEventCond.IDamageEventCond Copy()
    {
      return (DamageEventCond.IDamageEventCond) ReferencePool.Acquire<DamageEventCond.HitWeakCond>();
    }

    public override void Clear()
    {
    }

    public override bool Invoke(DamageProcessInfo damageInfo) => damageInfo.hitWeakness;
  }

  public class CheckAttachIDCond : DamageEventCond.DamageEventCondBase
  {
    public SharedPInt attachPointID;

    public override void SafeSetReferenceID(int uid) => this.attachPointID?.SafeSetReferenceID(uid);

    public override DamageEventCond.IDamageEventCond Copy()
    {
      DamageEventCond.CheckAttachIDCond checkAttachIdCond = ReferencePool.Acquire<DamageEventCond.CheckAttachIDCond>();
      checkAttachIdCond.attachPointID = this.attachPointID?.Copy();
      return (DamageEventCond.IDamageEventCond) checkAttachIdCond;
    }

    public override void Clear() => this.attachPointID?.Copy();

    public override bool Invoke(DamageProcessInfo damageInfo)
    {
      return this.attachPointID != null && !((Object) damageInfo.hurtBox == (Object) null) && damageInfo.hurtBox.AttachPointUnit != null && damageInfo.hurtBox.AttachPointUnit.ExcelID == this.attachPointID.GetValue();
    }
  }

  public class DamageFlagCond : DamageEventCond.DamageEventCondBase
  {
    public DamageFlag flag;

    public override void SafeSetReferenceID(int uid)
    {
    }

    public override DamageEventCond.IDamageEventCond Copy()
    {
      DamageEventCond.DamageFlagCond damageFlagCond = ReferencePool.Acquire<DamageEventCond.DamageFlagCond>();
      damageFlagCond.flag = this.flag;
      return (DamageEventCond.IDamageEventCond) damageFlagCond;
    }

    public override void Clear()
    {
    }

    public override bool Invoke(DamageProcessInfo damageInfo) => damageInfo.HasFlag(this.flag);
  }

  public class CritLevelCond : DamageEventCond.DamageEventCondBase
  {
    public DamageEventCond.CritLevelCond.Compare m_CompareOP;
    public SharedPInt m_Level;

    public override void SafeSetReferenceID(int uid) => this.m_Level?.SafeSetReferenceID(uid);

    public override DamageEventCond.IDamageEventCond Copy()
    {
      DamageEventCond.CritLevelCond critLevelCond = ReferencePool.Acquire<DamageEventCond.CritLevelCond>();
      critLevelCond.m_CompareOP = this.m_CompareOP;
      critLevelCond.m_Level = this.m_Level?.Copy();
      return (DamageEventCond.IDamageEventCond) critLevelCond;
    }

    public override void Clear()
    {
      SharedPInt level = this.m_Level;
      if (level == null)
        return;
      ((IReference) level).Release();
    }

    public override bool Invoke(DamageProcessInfo damageInfo)
    {
      if (this.m_Level == null)
        return false;
      int critLevel = damageInfo.criticalInfo.critLevel;
      int num = this.m_Level.GetValue();
      switch (this.m_CompareOP)
      {
        case DamageEventCond.CritLevelCond.Compare.大于等于:
          return critLevel >= num;
        case DamageEventCond.CritLevelCond.Compare.大于:
          return critLevel > num;
        case DamageEventCond.CritLevelCond.Compare.等于:
          return critLevel == num;
        case DamageEventCond.CritLevelCond.Compare.小于:
          return critLevel < num;
        case DamageEventCond.CritLevelCond.Compare.小于等于:
          return critLevel <= num;
        default:
          return false;
      }
    }

    public enum Compare
    {
      大于等于,
      大于,
      等于,
      小于,
      小于等于,
    }
  }

  public class GiveDotCond : DamageEventCond.DamageEventCondBase
  {
    public ElementFlag flag;

    public override void SafeSetReferenceID(int uid)
    {
    }

    public override DamageEventCond.IDamageEventCond Copy()
    {
      DamageEventCond.GiveDotCond giveDotCond = ReferencePool.Acquire<DamageEventCond.GiveDotCond>();
      giveDotCond.flag = this.flag;
      return (DamageEventCond.IDamageEventCond) giveDotCond;
    }

    public override void Clear()
    {
    }

    public override bool Invoke(DamageProcessInfo damageInfo)
    {
      return this.flag == ElementFlag.Null ? damageInfo.triggerDot != 0 : (damageInfo.triggerDot & this.flag) != 0;
    }
  }

  public class SkillTagOrSubBuffTypeCond : DamageEventCond.DamageEventCondBase
  {
    public SkillTag SkillTag;
    public SubBuffType SubBuffType;

    public override void SafeSetReferenceID(int uid)
    {
    }

    public override DamageEventCond.IDamageEventCond Copy()
    {
      DamageEventCond.SkillTagOrSubBuffTypeCond orSubBuffTypeCond = ReferencePool.Acquire<DamageEventCond.SkillTagOrSubBuffTypeCond>();
      orSubBuffTypeCond.SkillTag = this.SkillTag;
      orSubBuffTypeCond.SubBuffType = this.SubBuffType;
      return (DamageEventCond.IDamageEventCond) orSubBuffTypeCond;
    }

    public override void Clear()
    {
    }

    public override bool Invoke(DamageProcessInfo damageProcessInfo)
    {
      if (this.SkillTag == SkillTag.Null && this.SubBuffType == SubBuffType.Null)
        return true;
      if (damageProcessInfo.originalSkillOrBuff is SkillUnitBase originalSkillOrBuff1)
        return originalSkillOrBuff1.SkillTag == this.SkillTag;
      return damageProcessInfo.originalSkillOrBuff is BuffUnit originalSkillOrBuff2 && originalSkillOrBuff2.BuffSht.SubBuffType == this.SubBuffType;
    }
  }
}

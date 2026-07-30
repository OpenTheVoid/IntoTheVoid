// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.LastDamageInfoCond
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime.Skill;
using TPSData;

#nullable disable
namespace TPS.RunTime.Battle;

public class LastDamageInfoCond : ConditionBase
{
  public LastDamageInfoCond.ILastDamageInfoCond Cond;
  public SharedPBool IsReverse;

  public override void EditorInit()
  {
    this.Cond = (LastDamageInfoCond.ILastDamageInfoCond) new LastDamageInfoCond.SkillIDCond();
    this.IsReverse = SharedPBool.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.Cond?.SafeSetReferenceID(uid);
    this.IsReverse?.SafeSetReferenceID(uid);
  }

  public override IConditionComponent Copy()
  {
    LastDamageInfoCond lastDamageInfoCond = ReferencePool.Acquire<LastDamageInfoCond>();
    lastDamageInfoCond.Cond = this.Cond?.Copy();
    lastDamageInfoCond.IsReverse = this.IsReverse?.Copy();
    return (IConditionComponent) lastDamageInfoCond;
  }

  public override void Clear()
  {
    LastDamageInfoCond.ILastDamageInfoCond cond = this.Cond;
    if (cond != null)
      ((IReference) cond).Release();
    SharedPBool isReverse = this.IsReverse;
    if (isReverse == null)
      return;
    ((IReference) isReverse).Release();
  }

  public override bool OnCondition()
  {
    BeUnit unit;
    if (!this.TryGetBeUnit(out unit))
      return false;
    if (unit == null)
    {
      LogManager.LogError($"@程序 {this.beUnit.ExcelID}判定自身LastDamageInfo条件: 取到的unit为空");
      return false;
    }
    LastDamageInfoCond.ILastDamageInfoCond cond = this.Cond;
    bool flag = cond != null && cond.Invoke(this.beUnit.ExcelID, unit.LastDamageInfo);
    SharedPBool isReverse = this.IsReverse;
    return (isReverse != null ? (isReverse.GetValue() ? 1 : 0) : 0) == 0 ? flag : !flag;
  }

  private bool TryGetBeUnit(out BeUnit unit)
  {
    unit = (BeUnit) null;
    switch (this.beUnit)
    {
      case BeUnit beUnit:
        unit = beUnit;
        return true;
      case BuffUnit buffUnit:
        unit = buffUnit.Target.GetBeUnit();
        return true;
      case SkillUnitBase skillUnitBase:
        unit = skillUnitBase.OriginalCreator;
        return true;
      default:
        LogManager.LogError($"@策划 {this.beUnit.ExcelID}判定自身LastDamageInfo条件: 未实现自身类型{this.beUnit.GetType()},若需支持与程序商量");
        return false;
    }
  }

  public interface ILastDamageInfoCond : 
    IDynamicReference,
    IDynamicCopy<LastDamageInfoCond.ILastDamageInfoCond>,
    IReference
  {
    bool Invoke(int excelID, DamageProcessInfo damageInfo);
  }

  public abstract class LastDamageInfoCondBase : 
    LastDamageInfoCond.ILastDamageInfoCond,
    IDynamicReference,
    IDynamicCopy<LastDamageInfoCond.ILastDamageInfoCond>,
    IReference
  {
    public abstract void SafeSetReferenceID(int uid);

    public abstract LastDamageInfoCond.ILastDamageInfoCond Copy();

    public abstract void Clear();

    public abstract bool Invoke(int excelID, DamageProcessInfo damageInfo);
  }

  public class SkillIDCond : LastDamageInfoCond.LastDamageInfoCondBase
  {
    public SharedPInt SkillID;

    public override void SafeSetReferenceID(int uid) => this.SkillID?.SafeSetReferenceID(uid);

    public override LastDamageInfoCond.ILastDamageInfoCond Copy()
    {
      LastDamageInfoCond.SkillIDCond skillIdCond = ReferencePool.Acquire<LastDamageInfoCond.SkillIDCond>();
      skillIdCond.SkillID = this.SkillID;
      return (LastDamageInfoCond.ILastDamageInfoCond) skillIdCond;
    }

    public override void Clear()
    {
      SharedPInt skillId = this.SkillID;
      if (skillId == null)
        return;
      ((IReference) skillId).Release();
    }

    public override bool Invoke(int excelID, DamageProcessInfo damageInfo)
    {
      if (this.SkillID == null)
        return true;
      return damageInfo.originalSkillOrBuff is SkillUnitBase originalSkillOrBuff && originalSkillOrBuff.ExcelID == this.SkillID.Value;
    }
  }

  public class DamageSourceCond : LastDamageInfoCond.LastDamageInfoCondBase
  {
    public override void SafeSetReferenceID(int uid)
    {
    }

    public override LastDamageInfoCond.ILastDamageInfoCond Copy()
    {
      return (LastDamageInfoCond.ILastDamageInfoCond) ReferencePool.Acquire<LastDamageInfoCond.DamageSourceCond>();
    }

    public override void Clear()
    {
    }

    public override bool Invoke(int excelID, DamageProcessInfo damageInfo)
    {
      return damageInfo.originalSkillOrBuff is SkillUnitBase;
    }
  }

  public class CriticalCond : LastDamageInfoCond.LastDamageInfoCondBase
  {
    public override void SafeSetReferenceID(int uid)
    {
    }

    public override LastDamageInfoCond.ILastDamageInfoCond Copy()
    {
      return (LastDamageInfoCond.ILastDamageInfoCond) ReferencePool.Acquire<LastDamageInfoCond.CriticalCond>();
    }

    public override void Clear()
    {
    }

    public override bool Invoke(int excelID, DamageProcessInfo damageInfo)
    {
      return damageInfo.criticalInfo.critLevel > 0;
    }
  }

  public class SkillIndexCond : LastDamageInfoCond.LastDamageInfoCondBase
  {
    public SkillIndex SkillType;

    public override void SafeSetReferenceID(int uid)
    {
    }

    public override LastDamageInfoCond.ILastDamageInfoCond Copy()
    {
      LastDamageInfoCond.SkillIndexCond skillIndexCond = ReferencePool.Acquire<LastDamageInfoCond.SkillIndexCond>();
      skillIndexCond.SkillType = this.SkillType;
      return (LastDamageInfoCond.ILastDamageInfoCond) skillIndexCond;
    }

    public override void Clear()
    {
    }

    public override bool Invoke(int excelID, DamageProcessInfo damageInfo)
    {
      if (this.SkillType == SkillIndex.Null)
        return true;
      return damageInfo.originalSkillOrBuff is SkillUnitBase originalSkillOrBuff && originalSkillOrBuff.RuntimeType == this.SkillType;
    }
  }

  public class UnitTypeCond : LastDamageInfoCond.LastDamageInfoCondBase
  {
    public OnHitOtherCond.HitOtherUnitType UnitType;

    public override void SafeSetReferenceID(int uid)
    {
    }

    public override LastDamageInfoCond.ILastDamageInfoCond Copy()
    {
      LastDamageInfoCond.UnitTypeCond unitTypeCond = ReferencePool.Acquire<LastDamageInfoCond.UnitTypeCond>();
      unitTypeCond.UnitType = this.UnitType;
      return (LastDamageInfoCond.ILastDamageInfoCond) unitTypeCond;
    }

    public override void Clear()
    {
    }

    public override bool Invoke(int excelID, DamageProcessInfo damageInfo)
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
}

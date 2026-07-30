// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EnemyAttr
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPSData;
using Unity.Mathematics;

#nullable disable
namespace TPS.RunTime;

[Serializable]
public class EnemyAttr : BeUnitAttr<EnemyUnit>
{
  public override void Initial(BeUnit enemy)
  {
    base.Initial(enemy);
    this.m_AttrHolder = (EnemyUnit) enemy;
    for (int attributeType = 0; attributeType < 449; ++attributeType)
    {
      int baseAttrValue = this.GetBaseAttrValue(attributeType);
      this.m_BaseAttrValue.ValueArray[attributeType] = baseAttrValue;
      this.m_ConstAttrValue.ValueArray[attributeType] = baseAttrValue;
      this.m_FinalAttrValue.ValueArray[attributeType] = baseAttrValue;
      this.m_BuffAddAttrValue.ValueArray[attributeType] = 0;
    }
  }

  public override IBeUnitAttr Copy()
  {
    EnemyAttr enemyAttr = ReferencePool.Acquire<EnemyAttr>();
    enemyAttr.m_AttrHolder = this.m_AttrHolder;
    enemyAttr.m_ConstAttrValue = this.m_ConstAttrValue?.Copy();
    enemyAttr.m_BaseAttrValue = this.m_BaseAttrValue?.Copy();
    enemyAttr.m_BuffAddAttrValue = this.m_BuffAddAttrValue?.Copy();
    enemyAttr.m_FinalAttrValue = this.m_FinalAttrValue?.Copy();
    return (IBeUnitAttr) enemyAttr;
  }

  protected override int GetBaseAttrValue(int attributeType)
  {
    int emyLv = this.m_AttrHolder.EmyLv;
    int baseLevel = this.m_AttrHolder.EnemyLevelSht.BaseLevel;
    StalkerComp result;
    switch ((AttributeType) attributeType)
    {
      case AttributeType.MaxHp:
      case AttributeType.CurHp:
        float num1 = this.m_AttrHolder.GetComp<StalkerComp>(out result) ? FormulaCalculate.GetStalkerHP((float) this.m_AttrHolder.EnemyLevelSht.BaseHp, emyLv, baseLevel) : FormulaCalculate.GetMonsterHp(this.m_AttrHolder.EnemyLevelSht.EnmType, this.m_AttrHolder.EnemyLevelSht.FactionType, (float) this.m_AttrHolder.EnemyLevelSht.BaseHp, emyLv, baseLevel);
        return this.LimitMinValue(attributeType, num1);
      case AttributeType.MaxShd:
        return this.LimitMinValue(attributeType, 0.0f);
      case AttributeType.Attack:
        float num2 = this.m_AttrHolder.GetComp<StalkerComp>(out result) ? FormulaCalculate.GetStalkerAtk((float) this.m_AttrHolder.EnemyLevelSht.BaseAttack, emyLv, baseLevel) : FormulaCalculate.GetMonsterAtk(this.m_AttrHolder.EnemyLevelSht.EnmType, (float) this.m_AttrHolder.EnemyLevelSht.BaseAttack, emyLv, baseLevel);
        return this.LimitMinValue(attributeType, num2);
      case AttributeType.MoveSpd:
      case AttributeType.EnmMoveSpd:
        return this.LimitMinValue(attributeType, this.m_AttrHolder.EnemyLevelSht.MoveSpd);
      case AttributeType.RunScale:
      case AttributeType.CDReduce:
      case AttributeType.TimeStretch:
      case AttributeType.Element0DmgResistFix:
      case AttributeType.Element1DmgResistFix:
      case AttributeType.Element2DmgResistFix:
      case AttributeType.Element3DmgResistFix:
      case AttributeType.Element4DmgResistFix:
      case AttributeType.Element5DmgResistFix:
      case AttributeType.Element6DmgResistFix:
      case AttributeType.Element7DmgResistFix:
      case AttributeType.Element8DmgResistFix:
      case AttributeType.Element9DmgResistFix:
      case AttributeType.Element10DmgResistFix:
        return this.LimitMinValue(attributeType, 1f);
      case AttributeType.DefFix:
        return this.LimitMinValue(attributeType, this.m_AttrHolder.EnemyLevelSht.DefFix);
      case AttributeType.EnmRange:
        return this.LimitMinValue(attributeType, (float) this.m_AttrHolder.EnemyLevelSht.Range);
      case AttributeType.EnmSeek:
        return this.LimitMinValue(attributeType, this.m_AttrHolder.EnemyLevelSht.Seek);
      case AttributeType.Armor:
        float num3 = this.m_AttrHolder.GetComp<StalkerComp>(out result) ? FormulaCalculate.GetStalkerDef((float) this.m_AttrHolder.EnemyLevelSht.BaseArmor, emyLv, baseLevel) : FormulaCalculate.GetMonsterDef(this.m_AttrHolder.EnemyLevelSht.EnmType, (float) this.m_AttrHolder.EnemyLevelSht.BaseArmor, emyLv, baseLevel);
        return this.LimitMinValue(attributeType, num3);
      case AttributeType.Gold:
        return this.LimitMinValue(attributeType, (float) this.m_AttrHolder.EnemyLevelSht.Gold);
      case AttributeType.Level:
        return this.LimitValue(attributeType, (float) emyLv);
      case AttributeType.Experience:
        return this.LimitMinValue(attributeType, (float) this.m_AttrHolder.EnemyLevelSht.Exp);
      case AttributeType.Threat:
        return this.LimitMinValue(attributeType, (float) this.m_AttrHolder.EnemyLevelSht.Threat);
      case AttributeType.ShdReg:
        return this.LimitMinValue(attributeType, this.m_AttrHolder.EnemyLevelSht.ShdReg);
      case AttributeType.EnmSize:
        return this.LimitMinValue(attributeType, this.m_AttrHolder.EnemyLevelSht.Size);
      case AttributeType.EnmSkillEnergy:
        return this.LimitMinValue(attributeType, (float) this.m_AttrHolder.EnemyLevelSht.SkillEnergy);
      case AttributeType.EnmAttackSpd:
        return this.LimitMinValue(attributeType, (float) this.m_AttrHolder.EnemyLevelSht.AttackSpd);
      case AttributeType.Heat:
        return this.LimitMinValue(attributeType, 0.0f);
      case AttributeType.MaxHeat:
        return this.LimitMinValue(attributeType, 110f);
      case AttributeType.ThreatRange:
        return this.LimitMinValue(attributeType, (float) this.m_AttrHolder.EnemyLevelSht.ThreatRange);
      case AttributeType.Rank:
        if (this.m_AttrHolder.EnemyLevelSht.EnmType != EnmType.Epic)
          return 0;
        int num4 = 1;
        return this.LimitMinValue(attributeType, (float) num4);
      case AttributeType.ProjectileSpd:
        return this.LimitMinValue(attributeType, this.m_AttrHolder.EnemyLevelSht.ProjectileSpd);
      case AttributeType.ExtraDmg:
        return this.LimitMinValue(attributeType, this.m_AttrHolder.EnemyLevelSht.ExtraDmg);
      case AttributeType.MaxFalter:
        return this.LimitMinValue(attributeType, this.m_AttrHolder.EnemyLevelSht.MaxFalter);
      case AttributeType.HpDamageAttackFix:
        return this.LimitMinValue(attributeType, this.m_AttrHolder.EnemyLevelSht.HpDamageAttackFix);
      case AttributeType.HpDamageDefFix:
        return this.LimitMinValue(attributeType, this.m_AttrHolder.EnemyLevelSht.HpDamageDefFix);
      case AttributeType.ShieldDamageAttackFix:
        return this.LimitMinValue(attributeType, this.m_AttrHolder.EnemyLevelSht.ShieldDamageAttackFix);
      case AttributeType.ShieldDamageDefFix:
        return this.LimitMinValue(attributeType, this.m_AttrHolder.EnemyLevelSht.ShieldDamageDefFix);
      case AttributeType.DotDuration:
        return this.LimitMinValue(attributeType, this.m_AttrHolder.EnemyLevelSht.DotDuration);
      case AttributeType.Precision:
        return this.LimitMinValue(attributeType, (float) this.m_AttrHolder.EnemyLevelSht.Precision);
      case AttributeType.PostCastDelaySpeed:
        return this.LimitMinValue(attributeType, 1f);
      case AttributeType.EntityMiniMapIconType:
        return this.LimitMinValue(attributeType, (float) this.m_AttrHolder.EnemyLevelSht.EntityMiniMapIconType);
      case AttributeType.DmgIncrease:
        return this.LimitMinValue(attributeType, this.m_AttrHolder.EnemyLevelSht.DmgIncrease);
      default:
        return base.GetBaseAttrValue(attributeType);
    }
  }

  private int GetLevel() => Convert.ToInt32(this.m_AttrHolder.EnemyLevelSht.BaseLevel);

  protected override int LimitValue(int type, float value)
  {
    return type == 25 ? math.clamp(value, 0.0f, 999f).Hundred() : base.LimitValue(type, value);
  }
}

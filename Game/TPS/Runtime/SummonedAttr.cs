// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SummonedAttr
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using System.Linq;
using TPSData;

#nullable disable
namespace TPS.RunTime;

[Serializable]
public class SummonedAttr : BeUnitAttr<SummonedUnit>
{
  public override void Initial(BeUnit summoned)
  {
    base.Initial(summoned);
    this.m_AttrHolder = (SummonedUnit) summoned;
    foreach (int attributeType in Enumerable.Range(0, 449))
    {
      int baseAttrValue = this.GetBaseAttrValue(attributeType);
      this.m_BaseAttrValue.ValueArray[attributeType] = baseAttrValue;
      this.m_ConstAttrValue.ValueArray[attributeType] = baseAttrValue;
      this.m_BuffAddAttrValue.ValueArray[attributeType] = 0;
      this.m_FinalAttrValue.ValueArray[attributeType] = baseAttrValue;
    }
  }

  public override IBeUnitAttr Copy()
  {
    SummonedAttr summonedAttr = ReferencePool.Acquire<SummonedAttr>();
    summonedAttr.m_AttrHolder = this.m_AttrHolder;
    summonedAttr.BlockAttrDic = this.BlockAttrDic;
    summonedAttr.m_ConstAttrValue = this.m_ConstAttrValue?.Copy();
    summonedAttr.m_BaseAttrValue = this.m_BaseAttrValue?.Copy();
    summonedAttr.m_BuffAddAttrValue = this.m_BuffAddAttrValue?.Copy();
    summonedAttr.m_FinalAttrValue = this.m_FinalAttrValue?.Copy();
    return (IBeUnitAttr) summonedAttr;
  }

  protected override int GetBaseAttrValue(int attributeType)
  {
    switch ((AttributeType) attributeType)
    {
      case AttributeType.MaxHp:
      case AttributeType.CurHp:
        if (!(this.m_AttrHolder.OriginalCreator is EnemyUnit originalCreator1))
          return this.LimitMinValue(attributeType, (float) this.m_AttrHolder.SummonedSht.BaseHp);
        int emyLv1 = originalCreator1.EmyLv;
        int baseLevel1 = originalCreator1.EnemyLevelSht.BaseLevel;
        float monsterHp = FormulaCalculate.GetMonsterHp(originalCreator1.EnemyLevelSht.EnmType, originalCreator1.EnemyLevelSht.FactionType, (float) this.m_AttrHolder.SummonedSht.BaseHp, emyLv1, baseLevel1);
        return this.LimitMinValue(attributeType, monsterHp);
      case AttributeType.MaxShd:
        return this.LimitMinValue(attributeType, (float) int.MaxValue);
      case AttributeType.Attack:
        if (!(this.m_AttrHolder.OriginalCreator is EnemyUnit originalCreator2))
          return this.LimitMinValue(attributeType, (float) this.m_AttrHolder.SummonedSht.BaseAttack);
        int emyLv2 = originalCreator2.EmyLv;
        int baseLevel2 = originalCreator2.EnemyLevelSht.BaseLevel;
        float monsterAtk = FormulaCalculate.GetMonsterAtk(originalCreator2.EnemyLevelSht.EnmType, (float) this.m_AttrHolder.SummonedSht.BaseAttack, emyLv2, baseLevel2);
        return this.LimitMinValue(attributeType, monsterAtk);
      case AttributeType.Crit:
      case AttributeType.CritMult:
      case AttributeType.EnmRange:
      case AttributeType.EnmSeek:
      case AttributeType.Threat:
      case AttributeType.NormalResist:
      case AttributeType.FieldResist:
      case AttributeType.ExplosionResist:
      case AttributeType.BeamResist:
      case AttributeType.EnmMoveSpd:
      case AttributeType.EnmSize:
      case AttributeType.EnmAttackSpd:
      case AttributeType.ProjectileSpd:
        return 0;
      case AttributeType.DefFix:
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
      case AttributeType.PostCastDelaySpeed:
      case AttributeType.DmgIncrease:
        return this.LimitMinValue(attributeType, 1f);
      case AttributeType.Armor:
        if (!(this.m_AttrHolder.OriginalCreator is EnemyUnit originalCreator3))
          return this.LimitMinValue(attributeType, (float) this.m_AttrHolder.SummonedSht.BaseArmor);
        int emyLv3 = originalCreator3.EmyLv;
        int baseLevel3 = originalCreator3.EnemyLevelSht.BaseLevel;
        float monsterDef = FormulaCalculate.GetMonsterDef(originalCreator3.EnemyLevelSht.EnmType, (float) this.m_AttrHolder.SummonedSht.BaseArmor, emyLv3, baseLevel3);
        return this.LimitMinValue(attributeType, monsterDef);
      case AttributeType.Level:
        if (!(this.m_AttrHolder.OriginalCreator is EnemyUnit originalCreator4))
          return this.LimitMinValue(attributeType, 1f);
        int emyLv4 = originalCreator4.EmyLv;
        return this.LimitMinValue(attributeType, (float) emyLv4);
      case AttributeType.HpDamageAttackFix:
        return this.LimitMinValue(attributeType, this.m_AttrHolder.SummonedSht.HpDamageAttackFix);
      case AttributeType.HpDamageDefFix:
        return this.LimitMinValue(attributeType, this.m_AttrHolder.SummonedSht.HpDamageDefFix);
      case AttributeType.ShieldDamageAttackFix:
        return this.LimitMinValue(attributeType, this.m_AttrHolder.SummonedSht.ShieldDamageAttackFix);
      case AttributeType.ShieldDamageDefFix:
        return this.LimitMinValue(attributeType, this.m_AttrHolder.SummonedSht.ShieldDamageDefFix);
      default:
        return base.GetBaseAttrValue(attributeType);
    }
  }
}

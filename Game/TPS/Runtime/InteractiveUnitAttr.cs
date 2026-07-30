// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.InteractiveUnitAttr
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using GameFramework;
using System;
using System.Linq;
using TPS.RunTime.Map;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

[Serializable]
public class InteractiveUnitAttr : BeUnitAttr<InteractiveUnit>
{
  public override void Initial(BeUnit drone)
  {
    base.Initial(drone);
    this.m_AttrHolder = (InteractiveUnit) drone;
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
    InteractiveUnitAttr interactiveUnitAttr = ReferencePool.Acquire<InteractiveUnitAttr>();
    interactiveUnitAttr.m_AttrHolder = this.m_AttrHolder;
    interactiveUnitAttr.BlockAttrDic = this.BlockAttrDic;
    interactiveUnitAttr.m_ConstAttrValue = this.m_ConstAttrValue?.Copy();
    interactiveUnitAttr.m_BaseAttrValue = this.m_BaseAttrValue?.Copy();
    interactiveUnitAttr.m_BuffAddAttrValue = this.m_BuffAddAttrValue?.Copy();
    interactiveUnitAttr.m_FinalAttrValue = this.m_FinalAttrValue?.Copy();
    return (IBeUnitAttr) interactiveUnitAttr;
  }

  protected override int GetBaseAttrValue(int attributeType)
  {
    switch ((AttributeType) attributeType)
    {
      case AttributeType.MaxHp:
      case AttributeType.CurHp:
        int maxHpAttr = this.CalculateMaxHpAttr();
        return this.LimitMinValue(attributeType, (float) maxHpAttr);
      case AttributeType.MaxShd:
      case AttributeType.CurShd:
        return this.LimitMinValue(attributeType, this.m_AttrHolder.InteractionLevelSht.MaxShd);
      case AttributeType.Attack:
        int attackAttr = this.CalculateAttackAttr();
        return this.LimitMinValue(attributeType, (float) attackAttr);
      case AttributeType.MoveSpd:
        return this.LimitMinValue(attributeType, this.m_AttrHolder.InteractionLevelSht.MoveSpd);
      case AttributeType.DefFix:
        return this.LimitMinValue(attributeType, this.m_AttrHolder.InteractionLevelSht.DefFix);
      case AttributeType.Armor:
        return this.LimitMinValue(attributeType, (float) this.m_AttrHolder.InteractionLevelSht.Armor);
      case AttributeType.Level:
      case AttributeType.CDReduce:
      case AttributeType.TimeStretch:
      case AttributeType.SkillDmg:
      case AttributeType.SkillRange:
      case AttributeType.SkillDuration:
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
      case AttributeType.Threat:
        return this.LimitMinValue(attributeType, (float) this.m_AttrHolder.InteractionSht.Threat);
      case AttributeType.HpReg:
        return this.LimitMinValue(attributeType, (float) this.m_AttrHolder.InteractionLevelSht.HpReg);
      case AttributeType.ShdReg:
        return this.LimitMinValue(attributeType, this.m_AttrHolder.InteractionLevelSht.ShdReg);
      case AttributeType.NormalResist:
      case AttributeType.FieldResist:
      case AttributeType.ExplosionResist:
      case AttributeType.BeamResist:
        return 0;
      case AttributeType.BeThreatedRange:
        return this.LimitMinValue(attributeType, (float) this.m_AttrHolder.InteractionLevelSht.BeThreatedRange);
      case AttributeType.HpDamageAttackFix:
        return this.LimitMinValue(attributeType, this.m_AttrHolder.InteractionLevelSht.HpDamageAttackFix);
      case AttributeType.HpDamageDefFix:
        return this.LimitMinValue(attributeType, this.m_AttrHolder.InteractionLevelSht.HpDamageDefFix);
      case AttributeType.ShieldDamageAttackFix:
        return this.LimitMinValue(attributeType, this.m_AttrHolder.InteractionLevelSht.ShieldDamageAttackFix);
      case AttributeType.ShieldDamageDefFix:
        return this.LimitMinValue(attributeType, this.m_AttrHolder.InteractionLevelSht.ShieldDamageDefFix);
      case AttributeType.DotDuration:
        return this.LimitMinValue(attributeType, this.m_AttrHolder.InteractionLevelSht.DotDuration);
      default:
        return base.GetBaseAttrValue(attributeType);
    }
  }

  public void RecalculateEndlessWaveChangeAttrs()
  {
    float num1 = this.GetValue(5, AttributeStateType.Base, false);
    float f1 = (float) this.CalculateAttackAttr() - num1;
    if ((double) Mathf.Abs(f1) > 1.0)
      this.AddValue(5, f1);
    if (!Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
    {
      float num2 = this.GetValue(1, AttributeStateType.Base, false);
      float f2 = (float) this.CalculateMaxHpAttr() - num2;
      if ((double) Mathf.Abs(f2) > 1.0)
      {
        this.AddValue(1, f2);
        this.SetValue(2, this.GetValue(1, AttributeStateType.Final, false));
      }
    }
    this.SetValue(3, this.GetValue(3, AttributeStateType.Const, false));
  }

  private int CalculateAttackAttr()
  {
    InteractionLevelSht interactionLevelSht = this.m_AttrHolder.InteractionLevelSht;
    if (!interactionLevelSht.HasLevelFixAttack)
      return interactionLevelSht.Attack;
    float interactionAttackFix = Singleton<LevelManager>.instance.levelSht.InteractionAttackFix;
    RoomBase activeRoom = Singleton<MapManager>.instance.activeRoom;
    int endlessRound = 0;
    if (activeRoom is EndlessRoom endlessRoom)
      endlessRound = endlessRoom.GetCurrentWave();
    return Mathf.CeilToInt(FormulaCalculate.GetInteractionAttack((float) interactionLevelSht.Attack, interactionAttackFix, endlessRound));
  }

  private int CalculateMaxHpAttr()
  {
    InteractionLevelSht interactionLevelSht = this.m_AttrHolder.InteractionLevelSht;
    if (!interactionLevelSht.HasLevelFixHp)
      return interactionLevelSht.MaxHp;
    RoomBase activeRoom = Singleton<MapManager>.instance.activeRoom;
    int endlessRound = 0;
    if (activeRoom is EndlessRoom endlessRoom)
      endlessRound = endlessRoom.GetCurrentWave();
    float interactionHealthFix = Singleton<LevelManager>.instance.levelSht.InteractionHealthFix;
    return Mathf.CeilToInt(FormulaCalculate.GetInteractionHealth((float) interactionLevelSht.MaxHp, interactionHealthFix, endlessRound));
  }
}

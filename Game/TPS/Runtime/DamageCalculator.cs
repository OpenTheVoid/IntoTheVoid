// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.DamageCalculator
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TPS.RunTime.Skill;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public static class DamageCalculator
{
  public static readonly Dictionary<ElementFlag, AttributeType> WpEFlagToEFixAttr = new Dictionary<ElementFlag, AttributeType>()
  {
    {
      ElementFlag.ELMT0,
      AttributeType.WPElement0DmgFix
    },
    {
      ElementFlag.ELMT1,
      AttributeType.WPElement1DmgFix
    },
    {
      ElementFlag.ELMT2,
      AttributeType.WPElement2DmgFix
    },
    {
      ElementFlag.ELMT3,
      AttributeType.WPElement3DmgFix
    },
    {
      ElementFlag.ELMT4,
      AttributeType.WPElement4DmgFix
    },
    {
      ElementFlag.ELMT5,
      AttributeType.WPElement5DmgFix
    },
    {
      ElementFlag.ELMT6,
      AttributeType.WPElement6DmgFix
    },
    {
      ElementFlag.ELMT7,
      AttributeType.WPElement7DmgFix
    },
    {
      ElementFlag.ELMT8,
      AttributeType.WPElement8DmgFix
    },
    {
      ElementFlag.ELMT9,
      AttributeType.WPElement9DmgFix
    },
    {
      ElementFlag.ELMT10,
      AttributeType.WPElement10DmgFix
    }
  };
  public static readonly Dictionary<ElementFlag, AttributeType> FMEFlagToEFixAttr = new Dictionary<ElementFlag, AttributeType>()
  {
    {
      ElementFlag.ELMT0,
      AttributeType.FMElement0DmgFix
    },
    {
      ElementFlag.ELMT1,
      AttributeType.FMElement1DmgFix
    },
    {
      ElementFlag.ELMT2,
      AttributeType.FMElement2DmgFix
    },
    {
      ElementFlag.ELMT3,
      AttributeType.FMElement3DmgFix
    },
    {
      ElementFlag.ELMT4,
      AttributeType.FMElement4DmgFix
    },
    {
      ElementFlag.ELMT5,
      AttributeType.FMElement5DmgFix
    },
    {
      ElementFlag.ELMT6,
      AttributeType.FMElement6DmgFix
    },
    {
      ElementFlag.ELMT7,
      AttributeType.FMElement7DmgFix
    },
    {
      ElementFlag.ELMT8,
      AttributeType.FMElement8DmgFix
    },
    {
      ElementFlag.ELMT9,
      AttributeType.FMElement9DmgFix
    },
    {
      ElementFlag.ELMT10,
      AttributeType.FMElement10DmgFix
    }
  };
  public static readonly Dictionary<ElementFlag, AttributeType> WpEFlagToEAttr = new Dictionary<ElementFlag, AttributeType>()
  {
    {
      ElementFlag.ELMT0,
      AttributeType.WPElement0Dmg
    },
    {
      ElementFlag.ELMT1,
      AttributeType.WPElement1Dmg
    },
    {
      ElementFlag.ELMT2,
      AttributeType.WPElement2Dmg
    },
    {
      ElementFlag.ELMT3,
      AttributeType.WPElement3Dmg
    },
    {
      ElementFlag.ELMT4,
      AttributeType.WPElement4Dmg
    },
    {
      ElementFlag.ELMT5,
      AttributeType.WPElement5Dmg
    },
    {
      ElementFlag.ELMT6,
      AttributeType.WPElement6Dmg
    },
    {
      ElementFlag.ELMT7,
      AttributeType.WPElement7Dmg
    },
    {
      ElementFlag.ELMT8,
      AttributeType.WPElement8Dmg
    },
    {
      ElementFlag.ELMT9,
      AttributeType.WPElement9Dmg
    },
    {
      ElementFlag.ELMT10,
      AttributeType.WPElement10Dmg
    }
  };
  public static readonly Dictionary<MaterialType, float[]> MatToRate = new Dictionary<MaterialType, float[]>()
  {
    {
      MaterialType.Void,
      GameConfigUtilities.VoidDmgRate
    },
    {
      MaterialType.Mech,
      GameConfigUtilities.MechDmgRate
    },
    {
      MaterialType.Flesh,
      GameConfigUtilities.FleshDmgRate
    },
    {
      MaterialType.Energy,
      GameConfigUtilities.EnergyDmgRate
    }
  };
  private static readonly Dictionary<ElementFlag, AttributeType> EleToResistDict = new Dictionary<ElementFlag, AttributeType>()
  {
    {
      ElementFlag.ELMT0,
      AttributeType.Element0DmgResistFix
    },
    {
      ElementFlag.ELMT1,
      AttributeType.Element1DmgResistFix
    },
    {
      ElementFlag.ELMT2,
      AttributeType.Element2DmgResistFix
    },
    {
      ElementFlag.ELMT3,
      AttributeType.Element3DmgResistFix
    },
    {
      ElementFlag.ELMT4,
      AttributeType.Element4DmgResistFix
    },
    {
      ElementFlag.ELMT5,
      AttributeType.Element5DmgResistFix
    },
    {
      ElementFlag.ELMT6,
      AttributeType.Element6DmgResistFix
    },
    {
      ElementFlag.ELMT7,
      AttributeType.Element7DmgResistFix
    },
    {
      ElementFlag.ELMT8,
      AttributeType.Element8DmgResistFix
    },
    {
      ElementFlag.ELMT9,
      AttributeType.Element9DmgResistFix
    },
    {
      ElementFlag.ELMT10,
      AttributeType.Element10DmgResistFix
    }
  };
  public const int SafeThreshold = 2147483640;

  public static ElementFlag GetElementFlagByIndex(int index)
  {
    switch (index)
    {
      case 0:
        return ElementFlag.ELMT0;
      case 1:
        return ElementFlag.ELMT1;
      case 2:
        return ElementFlag.ELMT2;
      case 3:
        return ElementFlag.ELMT3;
      case 4:
        return ElementFlag.ELMT4;
      case 5:
        return ElementFlag.ELMT5;
      case 6:
        return ElementFlag.ELMT6;
      case 7:
        return ElementFlag.ELMT7;
      case 8:
        return ElementFlag.ELMT8;
      case 9:
        return ElementFlag.ELMT9;
      case 10:
        return ElementFlag.ELMT10;
      default:
        return ElementFlag.Null;
    }
  }

  public static int LimitDmg(float damage)
  {
    if ((double) damage <= 2147483648.0)
    {
      if ((double) damage >= (double) int.MinValue)
      {
        try
        {
          return Mathf.Max(0, Convert.ToInt32(damage));
        }
        catch (OverflowException ex)
        {
          return 2147483640;
        }
        catch (FormatException ex)
        {
          return 0;
        }
      }
    }
    return 2147483640;
  }

  public static void CharacterGiveDamage(DamageProcessInfo damageProcessInfo)
  {
    if (damageProcessInfo == null)
      return;
    if (DamageCalculator.IsNormalAttack(damageProcessInfo))
    {
      if (DamageCalculator.IsTransformedNormalAttack(damageProcessInfo))
        DamageCalculator.CalAPBaseSkillNAtkDmgIn(damageProcessInfo);
      else
        DamageCalculator.CalAPBaseAtkDmgIn(damageProcessInfo);
    }
    else
      DamageCalculator.CalAPAtkDmgIn(damageProcessInfo);
  }

  private static bool IsNormalAttack(DamageProcessInfo damageProcessInfo)
  {
    return damageProcessInfo.isShootSkill || damageProcessInfo.isReloadSkill || DamageCalculator.IsSkillN((object) damageProcessInfo.originalSkillOrBuff);
  }

  private static bool IsTransformedNormalAttack(DamageProcessInfo damageProcessInfo)
  {
    return damageProcessInfo.originalSkillOrBuff is SkillUnitBase originalSkillOrBuff && originalSkillOrBuff.SkillTag == SkillTag.SkillFrameN;
  }

  private static bool IsSkillN(object skillOrBuff)
  {
    switch (skillOrBuff)
    {
      case SkillUnitBase skillUnitBase when skillUnitBase.SkillTag == SkillTag.SkillN:
        return true;
      case BuffUnit buffUnit when buffUnit.BuffSht != null:
        return buffUnit.BuffSht.SubBuffType == SubBuffType.SkillN;
      default:
        return false;
    }
  }

  public static void CalAPBaseAtkDmgIn(DamageProcessInfo damageProcessInfo)
  {
    if (!DamageCalculator.IsValid(damageProcessInfo.Attacker, damageProcessInfo.Receiver))
      return;
    FormulaUtilities.APBaseAtkDmgIn apBaseAtkDmgIn = FormulaCalculate.APBaseAtkDmgIn;
    apBaseAtkDmgIn.SkillMult = (double) damageProcessInfo.skillMult;
    apBaseAtkDmgIn.FinalIn = (double) damageProcessInfo.GetAttackAttrValue(AttributeType.Attack);
    apBaseAtkDmgIn.ExtraDmg = (double) DamageCalculator.GetExtraDmg(damageProcessInfo.Receiver);
    apBaseAtkDmgIn.APDefFix = (double) DamageCalculator.GetAPDefFix(damageProcessInfo);
    apBaseAtkDmgIn.distancefix = DamageCalculator.GetDistanceFix(damageProcessInfo);
    apBaseAtkDmgIn.attachdamagefix = DamageCalculator.GetAttachDamageFix(damageProcessInfo);
    float attackAttrValue1 = damageProcessInfo.GetAttackAttrValue(AttributeType.WPFrontMultiplier);
    float attackAttrValue2 = damageProcessInfo.GetAttackAttrValue(AttributeType.WPBackCirtMultiplier);
    if (((double) attackAttrValue1 != 1.0 ? 1 : ((double) attackAttrValue2 != 0.0 ? 1 : 0)) != 0)
    {
      bool isBack = DamageCalculator.IsBack(damageProcessInfo);
      apBaseAtkDmgIn.WPFrontMultiplier = !isBack ? (double) attackAttrValue1 : 1.0;
      apBaseAtkDmgIn.critmult = DamageCalculator.GetCritMult(damageProcessInfo, isBack);
    }
    else
    {
      apBaseAtkDmgIn.WPFrontMultiplier = 1.0;
      apBaseAtkDmgIn.critmult = DamageCalculator.GetCritMult(damageProcessInfo);
    }
    bool flag = damageProcessInfo.Receiver.HasState(StateFlag.Falter);
    apBaseAtkDmgIn.AttackRigidity = flag ? (double) damageProcessInfo.GetAttackAttrValue(AttributeType.AttackRigidity) : 1.0;
    apBaseAtkDmgIn.SpecialAtk = (double) DamageCalculator.GetSpecialAttack(damageProcessInfo.attackerSnapShot, damageProcessInfo.hurtBox);
    ElementInfo.UpdateElements(damageProcessInfo, apBaseAtkDmgIn);
    damageProcessInfo.damageTime = Time.time;
    damageProcessInfo.falterAdd = damageProcessInfo.GetAttackAttrValue(AttributeType.FalterAdd);
  }

  public static void CalAPBaseSkillNAtkDmgIn(DamageProcessInfo damageProcessInfo)
  {
    if (!DamageCalculator.IsValid(damageProcessInfo.Attacker, damageProcessInfo.Receiver))
      return;
    FormulaUtilities.APBaseSkillNAtkDmgIn baseSkillNatkDmgIn = FormulaCalculate.APBaseSkillNAtkDmgIn;
    baseSkillNatkDmgIn.SkillMult = (double) damageProcessInfo.skillMult;
    baseSkillNatkDmgIn.FinalIn = (double) damageProcessInfo.GetAttackAttrValue(AttributeType.Attack);
    baseSkillNatkDmgIn.ExtraDmg = (double) DamageCalculator.GetExtraDmg(damageProcessInfo.Receiver);
    baseSkillNatkDmgIn.APDefFix = (double) DamageCalculator.GetAPDefFix(damageProcessInfo);
    baseSkillNatkDmgIn.distancefix = DamageCalculator.GetDistanceFix(damageProcessInfo);
    baseSkillNatkDmgIn.AttachFix = (double) DamageCalculator.GetAttachFix(damageProcessInfo);
    float attackAttrValue1 = damageProcessInfo.GetAttackAttrValue(AttributeType.WPFrontMultiplier);
    float attackAttrValue2 = damageProcessInfo.GetAttackAttrValue(AttributeType.WPBackCirtMultiplier);
    if (((double) attackAttrValue1 != 1.0 ? 1 : ((double) attackAttrValue2 != 0.0 ? 1 : 0)) != 0)
    {
      bool isBack = DamageCalculator.IsBack(damageProcessInfo);
      baseSkillNatkDmgIn.WPFrontMultiplier = !isBack ? (double) attackAttrValue1 : 1.0;
      baseSkillNatkDmgIn.critmult = DamageCalculator.GetCritMult(damageProcessInfo, isBack);
    }
    else
    {
      baseSkillNatkDmgIn.WPFrontMultiplier = 1.0;
      baseSkillNatkDmgIn.critmult = DamageCalculator.GetCritMult(damageProcessInfo);
    }
    bool flag = damageProcessInfo.Receiver.HasState(StateFlag.Falter);
    baseSkillNatkDmgIn.AttackRigidity = flag ? (double) damageProcessInfo.GetAttackAttrValue(AttributeType.AttackRigidity) : 1.0;
    baseSkillNatkDmgIn.SpecialAtk = (double) DamageCalculator.GetSpecialAttack(damageProcessInfo.attackerSnapShot, damageProcessInfo.hurtBox);
    ElementInfo.UpdateElements(damageProcessInfo, baseSkillNatkDmgIn);
    damageProcessInfo.damageTime = Time.time;
    damageProcessInfo.falterAdd = damageProcessInfo.GetAttackAttrValue(AttributeType.FalterAdd);
  }

  private static bool IsBack(DamageProcessInfo damageProcessInfo)
  {
    Transform transform = damageProcessInfo.Receiver.beObject.transform;
    Vector3 to = Vector3.ProjectOnPlane(damageProcessInfo.Attacker.beObject.transform.position - transform.position, transform.up);
    float num = Vector3.SignedAngle(transform.forward, to, transform.up);
    return (double) num >= 90.0 || (double) num <= -90.0;
  }

  public static FormulaUtilities.WPElementDmg GetWPElementDmg(
    DamageProcessInfo damageProcessInfo,
    OneElement elementInfo)
  {
    FormulaUtilities.WPElementDmg wpElementDmg = FormulaCalculate.WPElementDmg;
    wpElementDmg.ElementRate = (double) elementInfo.Rate.BaseRate;
    wpElementDmg.ElementExtraRate = (double) elementInfo.Rate.ExtraRate;
    wpElementDmg.WPElementDmgFix = (double) DamageCalculator.GetWPElementDmgFix(damageProcessInfo, elementInfo.ElementFlag);
    return wpElementDmg;
  }

  private static float GetWPElementDmgFix(
    DamageProcessInfo damageProcessInfo,
    ElementFlag elementFlag)
  {
    if (damageProcessInfo.Receiver is SummonedUnit receiver)
      return receiver.GetElementDmgFix(damageProcessInfo, elementFlag);
    if ((UnityEngine.Object) damageProcessInfo.hurtBox == (UnityEngine.Object) null)
    {
      LogManager.LogError("error: [GetWPElementDmgFix] hurtBox为null");
      return 0.0f;
    }
    return damageProcessInfo.hurtBox.AttachPointUnit == null ? 0.0f : damageProcessInfo.hurtBox.AttachPointUnit.GetElementDmgFix(damageProcessInfo, elementFlag);
  }

  public static float GetReceiverElementResist(
    DamageProcessInfo damageProcessInfo,
    ElementFlag elementFlag)
  {
    AttributeType type;
    return damageProcessInfo.Receiver == null || !DamageCalculator.EleToResistDict.TryGetValue(elementFlag, out type) ? 1f : damageProcessInfo.GetReceiverAttrValue(type);
  }

  private static float GetSpecialAttack(BeUnitSnapShot snapShot, HurtBox hurtBox)
  {
    BeAttachPointUnit attachPointUnit = hurtBox.AttachPointUnit;
    switch (attachPointUnit != null ? (int) attachPointUnit.MaterialType : 0)
    {
      case 1:
        return snapShot.GetAttrValue(AttributeType.SpecialAtk1);
      case 2:
        return snapShot.GetAttrValue(AttributeType.SpecialAtk2);
      case 3:
        return snapShot.GetAttrValue(AttributeType.SpecialAtk3);
      case 4:
        return snapShot.GetAttrValue(AttributeType.SpecialAtk4);
      default:
        return 1f;
    }
  }

  private static FormulaUtilities.DistanceFix GetDistanceFix(DamageProcessInfo damageProcessInfo)
  {
    FormulaUtilities.DistanceFix distanceFix = FormulaCalculate.DistanceFix;
    distanceFix.maxAttenuationFix = (double) damageProcessInfo.GetAttackAttrValue(AttributeType.MAXAttenuationFix);
    distanceFix.HitDistance = (double) damageProcessInfo.hurtBox.hurtDis;
    distanceFix.OptimalRange = (double) damageProcessInfo.GetAttackAttrValue(AttributeType.OptimalRange);
    distanceFix.maxAttenuationRange = (double) damageProcessInfo.GetAttackAttrValue(AttributeType.MaxAttenuationRange);
    return distanceFix;
  }

  private static FormulaUtilities.AttachDamageFix GetAttachDamageFix(
    DamageProcessInfo damageProcessInfo)
  {
    FormulaUtilities.AttachDamageFix attachDamageFix = FormulaCalculate.AttachDamageFix;
    attachDamageFix.AttachFix = (double) DamageCalculator.GetAttachFix(damageProcessInfo);
    attachDamageFix.ExtraAttachFix = (double) DamageCalculator.GetExtraAttachFix(damageProcessInfo);
    return attachDamageFix;
  }

  private static FormulaUtilities.FrameAttachDamageFix GetFreamAttachDamageFix(
    DamageProcessInfo damageProcessInfo)
  {
    FormulaUtilities.FrameAttachDamageFix frameAttachDamageFix = FormulaCalculate.FrameAttachDamageFix;
    frameAttachDamageFix.AttachFix = (double) DamageCalculator.GetAttachFix(damageProcessInfo);
    return frameAttachDamageFix;
  }

  public static bool TryGetHpAttackFix(
    DamageProcessInfo damageProcessInfo,
    out FormulaUtilities.HpAttackFix hpAttackFix)
  {
    hpAttackFix = FormulaCalculate.HpAttackFix;
    if (damageProcessInfo.attackerSnapShot == null)
      return false;
    hpAttackFix.HpDamageAttackFix = (double) damageProcessInfo.GetAttackAttrValue(AttributeType.HpDamageAttackFix);
    hpAttackFix.HpDamageDefFix = (double) damageProcessInfo.GetReceiverAttrValue(AttributeType.HpDamageDefFix);
    return true;
  }

  public static bool TryGetShieldAttackFix(
    DamageProcessInfo damageProcessInfo,
    out FormulaUtilities.ShieldAttackFix shieldAttackFix)
  {
    shieldAttackFix = FormulaCalculate.ShieldAttackFix;
    if (damageProcessInfo.attackerSnapShot == null || damageProcessInfo.receiverSnapShot == null)
      return false;
    shieldAttackFix.ShieldDamageAttackFix = (double) damageProcessInfo.GetAttackAttrValue(AttributeType.ShieldDamageAttackFix);
    shieldAttackFix.ShieldDamageDefFix = (double) damageProcessInfo.GetReceiverAttrValue(AttributeType.ShieldDamageDefFix);
    return true;
  }

  private static float GetAttachFix(DamageProcessInfo damageProcessInfo)
  {
    if (damageProcessInfo.Receiver.HasState(StateFlag.LockWeakPoint))
      return 1f;
    if (damageProcessInfo.Receiver is SummonedUnit receiver)
      return receiver.SummonedSht.AttachFix;
    if (damageProcessInfo.Receiver is CharacterUnit)
      return 1f;
    if ((UnityEngine.Object) damageProcessInfo.hurtBox == (UnityEngine.Object) null)
    {
      LogManager.LogError("error: [GetAttachFix] hurtBox为null");
      return 1f;
    }
    return damageProcessInfo.hurtBox.AttachPointUnit == null ? 1f : damageProcessInfo.hurtBox.AttachPointUnit.GetAttachFix();
  }

  private static float GetExtraAttachFix(DamageProcessInfo damageProcessInfo)
  {
    return !damageProcessInfo.hitWeakness ? 0.0f : damageProcessInfo.GetAttackAttrValue(AttributeType.ExtraAttachFix);
  }

  private static float GetFrameExtraAttachFix(DamageProcessInfo damageProcessInfo)
  {
    return !damageProcessInfo.hitWeakness ? 0.0f : damageProcessInfo.GetAttackAttrValue(AttributeType.FrameExtraAttachFix);
  }

  private static void CalAPAtkDmgIn(DamageProcessInfo damageProcessInfo)
  {
    if (!DamageCalculator.IsValid(damageProcessInfo.Attacker, damageProcessInfo.Receiver))
      return;
    FormulaUtilities.APAtkDmgIn apAtkDmgIn = FormulaCalculate.APAtkDmgIn;
    apAtkDmgIn.SkillMult = (double) damageProcessInfo.skillMult;
    apAtkDmgIn.FinalIn = (double) damageProcessInfo.GetAttackAttrValue(AttributeType.Attack);
    apAtkDmgIn.ExtraDmg = (double) DamageCalculator.GetExtraDmg(damageProcessInfo.Receiver);
    apAtkDmgIn.APDefSkillFix = (double) DamageCalculator.GetAPDefSkillFix(damageProcessInfo.Receiver);
    apAtkDmgIn.AttachFix = (double) DamageCalculator.GetAttachFix(damageProcessInfo);
    apAtkDmgIn.critmult = DamageCalculator.GetCritMult(damageProcessInfo);
    bool flag = damageProcessInfo.Receiver.HasState(StateFlag.Falter);
    apAtkDmgIn.SpellRigidity = flag ? (double) damageProcessInfo.GetAttackAttrValue(AttributeType.SpellRigidity) : 1.0;
    ElementInfo.UpdateElements(damageProcessInfo, apAtkDmgIn);
    damageProcessInfo.damageTime = Time.time;
    damageProcessInfo.falterAdd = damageProcessInfo.GetAttackAttrValue(AttributeType.FalterAdd);
  }

  public static FormulaUtilities.FMElementDmg GetFMEElementDmg(
    DamageProcessInfo damageProcessInfo,
    OneElement elementInfo)
  {
    FormulaUtilities.FMElementDmg fmElementDmg = FormulaCalculate.FMElementDmg;
    fmElementDmg.ElementRate = (double) elementInfo.Rate.BaseRate;
    fmElementDmg.ElementExtraRate = (double) elementInfo.Rate.ExtraRate;
    fmElementDmg.FMElementDmgFix = 0.0;
    return fmElementDmg;
  }

  public static void EnemyGiveDamage(DamageProcessInfo damageProcessInfo)
  {
    if (!DamageCalculator.IsValid(damageProcessInfo.Attacker, damageProcessInfo.Receiver))
      return;
    damageProcessInfo.damageTime = Time.time;
    FormulaUtilities.EnmFinalDmg enmFinalDmg = FormulaCalculate.enmFinalDmg;
    enmFinalDmg.enmtotalattribute = DamageCalculator.GetEnemyTotalAttribute(damageProcessInfo.attackerSnapShot);
    enmFinalDmg.APDefFix = (double) DamageCalculator.GetAPDefFix(damageProcessInfo);
    enmFinalDmg.SkillMult = (double) damageProcessInfo.skillMult;
    enmFinalDmg.enemyextradmg = DamageCalculator.GetEnemyExtraDmg(damageProcessInfo);
    ElementInfo.EnemyGiveDamage(damageProcessInfo, enmFinalDmg);
  }

  public static void DroneGiveDamage(DamageProcessInfo damageProcessInfo)
  {
    if (!DamageCalculator.IsValid(damageProcessInfo.Attacker, damageProcessInfo.Receiver))
      return;
    damageProcessInfo.damageTime = Time.time;
    FormulaUtilities.DroneAPBaseAtkDmgIn droneApBaseAtkDmgIn = FormulaCalculate.DroneAPBaseAtkDmgIn;
    droneApBaseAtkDmgIn.SkillMult = (double) damageProcessInfo.skillMult;
    droneApBaseAtkDmgIn.Attack = (double) damageProcessInfo.GetAttackAttrValue(AttributeType.Attack);
    droneApBaseAtkDmgIn.APDefFix = (double) DamageCalculator.GetAPDefFix(damageProcessInfo);
    droneApBaseAtkDmgIn.critmult = DamageCalculator.GetCritMult(damageProcessInfo);
    ElementInfo.DroneGiveDamage(damageProcessInfo, droneApBaseAtkDmgIn);
  }

  private static bool IsValid(BeUnit attacker, BeUnit receiver)
  {
    return attacker != null && receiver != null && !receiver.IsDead && !receiver.isDestroyed;
  }

  private static FormulaUtilities.EnmTotalAttribute GetEnemyTotalAttribute(BeUnitSnapShot snapShot)
  {
    float attrValue = snapShot.GetAttrValue(AttributeType.Attack);
    FormulaUtilities.EnmTotalAttribute enmTotalAttribute = FormulaCalculate.enmTotalAttribute;
    enmTotalAttribute.BuffAttributeAdd = 0.0;
    enmTotalAttribute.BuffAttributeMult = 0.0;
    enmTotalAttribute.EnmAttribute = (double) attrValue;
    return enmTotalAttribute;
  }

  private static float GetAPDefSkillFix(BeUnit receiver)
  {
    if (receiver is EnemyUnit)
    {
      FormulaUtilities.EnemyAPDefSkillFix enemyApDefSkillFix = FormulaCalculate.EnemyAPDefSkillFix;
      enemyApDefSkillFix.DeferArmor = (double) receiver.GetAttrValue(AttributeType.Armor, AttributeStateType.Final, false);
      enemyApDefSkillFix.DefFix = (double) receiver.GetAttrValue(AttributeType.DefFix, AttributeStateType.Final, false);
      enemyApDefSkillFix.DmgIncrease = (double) receiver.GetAttrValue(AttributeType.DmgIncrease, AttributeStateType.Final, false);
      return (float) enemyApDefSkillFix.GetValue();
    }
    FormulaUtilities.APDefSkillFix apDefSkillFix = FormulaCalculate.APDefSkillFix;
    apDefSkillFix.DeferArmor = (double) receiver.GetAttrValue(AttributeType.Armor, AttributeStateType.Final, false);
    apDefSkillFix.DefFix = (double) receiver.GetAttrValue(AttributeType.DefFix, AttributeStateType.Final, false);
    apDefSkillFix.DmgIncrease = (double) receiver.GetAttrValue(AttributeType.DmgIncrease, AttributeStateType.Final, false);
    return (float) apDefSkillFix.GetValue();
  }

  public static float GetAPDefFix(DamageProcessInfo damageInfo)
  {
    if (damageInfo.Receiver is EnemyUnit)
    {
      FormulaUtilities.EnemyAPDefFix enemyApDefFix = FormulaCalculate.EnemyAPDefFix;
      enemyApDefFix.DeferArmor = (double) damageInfo.GetReceiverAttrValue(AttributeType.Armor);
      enemyApDefFix.PierceRate = (double) damageInfo.GetAttackAttrValue(AttributeType.PierceRate);
      enemyApDefFix.Pierce = (double) damageInfo.GetAttackAttrValue(AttributeType.Pierce);
      enemyApDefFix.DefFix = (double) damageInfo.GetReceiverAttrValue(AttributeType.DefFix);
      enemyApDefFix.DmgIncrease = (double) damageInfo.GetReceiverAttrValue(AttributeType.DmgIncrease);
      return (float) enemyApDefFix.GetValue();
    }
    FormulaUtilities.APDefFix apDefFix = FormulaCalculate.APDefFix;
    apDefFix.DeferArmor = (double) damageInfo.GetReceiverAttrValue(AttributeType.Armor);
    apDefFix.PierceRate = (double) damageInfo.GetAttackAttrValue(AttributeType.PierceRate);
    apDefFix.Pierce = (double) damageInfo.GetAttackAttrValue(AttributeType.Pierce);
    apDefFix.DefFix = (double) damageInfo.GetReceiverAttrValue(AttributeType.DefFix);
    apDefFix.DmgIncrease = (double) damageInfo.GetReceiverAttrValue(AttributeType.DmgIncrease);
    return (float) apDefFix.GetValue();
  }

  public static float GetAPDefFixElmt5(DamageProcessInfo damageInfo)
  {
    FormulaUtilities.APDefSkillFixELMT5 defSkillFixElmT5 = FormulaCalculate.APDefSkillFixELMT5;
    defSkillFixElmT5.DefFix = (double) damageInfo.GetReceiverAttrValue(AttributeType.DefFix);
    defSkillFixElmT5.DmgIncrease = (double) damageInfo.GetReceiverAttrValue(AttributeType.DmgIncrease);
    return (float) defSkillFixElmT5.GetValue();
  }

  private static FormulaUtilities.EnemyExtraDmg GetEnemyExtraDmg(DamageProcessInfo damageProcessInfo)
  {
    FormulaUtilities.EnemyExtraDmg enemyExtraDmg = FormulaCalculate.EnemyExtraDmg;
    enemyExtraDmg.EachElmtMult = 1.0;
    enemyExtraDmg.EnemyAttackFix = damageProcessInfo.Receiver.Camp == CampType.Char ? 0.0 : (double) damageProcessInfo.GetAttackAttrValue(AttributeType.EnemyAttackFix);
    return enemyExtraDmg;
  }

  private static float GetExtraDmg(BeUnit receiver)
  {
    return receiver is EnemyUnit enemyUnit ? enemyUnit.GetAttrValue(AttributeType.ExtraDmg, AttributeStateType.Final, false) : 1f;
  }

  private static float GetWeaponCriticalAttribute(
    BeUnit beUnit,
    SystemAttributeType systemAttributeType,
    bool isCritical)
  {
    if (!(beUnit is CharacterUnit characterUnit))
      return 0.0f;
    AttributeType attributeType = isCritical ? AttributeType.Crit : AttributeType.CritMult;
    float baseValue = DamageCalculator.GetBaseAttributeValue(characterUnit, systemAttributeType, attributeType);
    if (characterUnit.Attr is CharacterAttr attr)
      baseValue = DamageCalculator.ApplyAttributeModifiers(attr, baseValue, attributeType);
    return baseValue;
  }

  public static float GetBaseAttributeValue(
    CharacterUnit characterUnit,
    SystemAttributeType systemAttributeType,
    AttributeType attributeType)
  {
    float[] finalNum;
    return !ExcelUtility.GetWeaponSystemAttributeFixed(characterUnit.weaponSht, systemAttributeType, out finalNum) || finalNum.Length < 2 ? 0.0f : FormulaCalculate.GetTimeAddFormula(characterUnit.GetAttrValue(attributeType, AttributeStateType.Const, false), finalNum[0], finalNum[1]);
  }

  private static float ApplyAttributeModifiers(
    CharacterAttr attr,
    float baseValue,
    AttributeType attributeType)
  {
    float buffMultValue = attr.GetBuffMultValue((int) attributeType);
    float buffAddValue = attr.GetBuffAddValue((int) attributeType);
    float num1;
    attr.weaponModMultDict.TryGetValue((int) attributeType, out num1);
    float num2;
    attr.dynamicModMultDict.TryGetValue((int) attributeType, out num2);
    return baseValue * (1f + buffMultValue + num1 + num2) + buffAddValue;
  }

  private static int GetCritLevel(DamageProcessInfo damageProcessInfo)
  {
    FormulaUtilities.CritRate critRate = FormulaCalculate.critRate;
    switch (damageProcessInfo.Attacker)
    {
      case CharacterUnit _:
        critRate.Crit = !damageProcessInfo.isNoWeaponSkill || !(damageProcessInfo.originalSkillOrBuff is SkillUnitBase originalSkillOrBuff1) ? (!damageProcessInfo.HasFlag(DamageFlag.WeaponCharge) ? (!damageProcessInfo.HasFlag(DamageFlag.WeaponRange) ? (double) damageProcessInfo.GetAttackAttrValue(AttributeType.Crit) : (double) DamageCalculator.GetWeaponCriticalAttribute(damageProcessInfo.originalSkillOrBuff.OriginalCreator, SystemAttributeType.RangeCrit, true)) : (double) DamageCalculator.GetWeaponCriticalAttribute(damageProcessInfo.originalSkillOrBuff.OriginalCreator, SystemAttributeType.ChargeCrit, true)) : (double) damageProcessInfo.GetSkillCrit(originalSkillOrBuff1);
        break;
      case AlliedUnit alliedUnit:
        switch (alliedUnit.AlliedType)
        {
          case CampType.Servant:
          case CampType.Tower:
          case CampType.Pet:
            critRate.Crit = (double) damageProcessInfo.GetAttackAttrValue(AttributeType.Crit);
            break;
          default:
            critRate.Crit = !damageProcessInfo.isNoWeaponSkill || !(damageProcessInfo.originalSkillOrBuff is SkillUnitBase originalSkillOrBuff2) ? (!damageProcessInfo.HasFlag(DamageFlag.WeaponCharge) ? (!damageProcessInfo.HasFlag(DamageFlag.WeaponRange) ? (double) damageProcessInfo.GetAttackAttrValue(AttributeType.Crit) : (double) DamageCalculator.GetWeaponCriticalAttribute(damageProcessInfo.originalSkillOrBuff.OriginalCreator, SystemAttributeType.RangeCrit, true)) : (double) DamageCalculator.GetWeaponCriticalAttribute(damageProcessInfo.originalSkillOrBuff.OriginalCreator, SystemAttributeType.ChargeCrit, true)) : (double) damageProcessInfo.GetSkillCrit(originalSkillOrBuff2);
            break;
        }
        break;
      default:
        critRate.Crit = (double) damageProcessInfo.GetAttackAttrValue(AttributeType.Crit);
        break;
    }
    critRate.CritRateFix = (double) damageProcessInfo.GetAttackAttrValue(AttributeType.CritRateFix);
    critRate.CritFix = (double) damageProcessInfo.GetReceiverAttrValue(AttributeType.CritFix);
    critRate.Crit += (double) damageProcessInfo.criticalInfo.critRate + (double) damageProcessInfo.GetAttackAttrValue(AttributeType.BaseCritAdd);
    return DamageCalculator.RandomCritLevel((float) critRate.GetValue());
  }

  private static float GetCritMultDmg(DamageProcessInfo damageProcessInfo)
  {
    float critMultDmg;
    switch (damageProcessInfo.Attacker)
    {
      case CharacterUnit _:
        critMultDmg = !damageProcessInfo.isNoWeaponSkill || !(damageProcessInfo.originalSkillOrBuff is SkillUnitBase originalSkillOrBuff1) ? (!damageProcessInfo.HasFlag(DamageFlag.WeaponCharge) ? (!damageProcessInfo.HasFlag(DamageFlag.WeaponRange) ? damageProcessInfo.GetAttackAttrValue(AttributeType.CritMult) : DamageCalculator.GetWeaponCriticalAttribute(damageProcessInfo.originalSkillOrBuff.OriginalCreator, SystemAttributeType.RangeCritMult, false)) : DamageCalculator.GetWeaponCriticalAttribute(damageProcessInfo.originalSkillOrBuff.OriginalCreator, SystemAttributeType.ChargeCritMult, false)) : damageProcessInfo.GetSkillCritMult(originalSkillOrBuff1);
        break;
      case AlliedUnit alliedUnit:
        switch (alliedUnit.AlliedType)
        {
          case CampType.Servant:
          case CampType.Tower:
          case CampType.Pet:
            critMultDmg = damageProcessInfo.GetAttackAttrValue(AttributeType.CritMult);
            break;
          default:
            critMultDmg = !damageProcessInfo.isNoWeaponSkill || !(damageProcessInfo.originalSkillOrBuff is SkillUnitBase originalSkillOrBuff2) ? (!damageProcessInfo.HasFlag(DamageFlag.WeaponCharge) ? (!damageProcessInfo.HasFlag(DamageFlag.WeaponRange) ? damageProcessInfo.GetAttackAttrValue(AttributeType.CritMult) : DamageCalculator.GetWeaponCriticalAttribute(damageProcessInfo.originalSkillOrBuff.OriginalCreator, SystemAttributeType.RangeCritMult, false)) : DamageCalculator.GetWeaponCriticalAttribute(damageProcessInfo.originalSkillOrBuff.OriginalCreator, SystemAttributeType.ChargeCritMult, false)) : damageProcessInfo.GetSkillCritMult(originalSkillOrBuff2);
            break;
        }
        break;
      default:
        critMultDmg = damageProcessInfo.GetAttackAttrValue(AttributeType.CritMult);
        break;
    }
    return critMultDmg;
  }

  private static int RandomCritLevel(float value)
  {
    int num1 = (int) value;
    float num2 = value - (float) num1;
    return (double) UnityEngine.Random.Range(0, 100) <= (double) num2 * 100.0 ? num1 + 1 : num1;
  }

  private static FormulaUtilities.CritMult GetCritMult(
    DamageProcessInfo damageProcessInfo,
    bool isBack = false)
  {
    FormulaUtilities.CritMult critMult = FormulaCalculate.critMult;
    int critLevel = DamageCalculator.GetCritLevel(damageProcessInfo);
    if (critLevel == 0)
    {
      critMult.CritMultDmg = 1.0;
      critMult.CritMultFix = 0.0;
      critMult.CritLevel = 1.0;
    }
    else
    {
      critMult.CritMultDmg = (double) DamageCalculator.GetCritMultDmg(damageProcessInfo);
      critMult.CritMultFix = (double) damageProcessInfo.GetReceiverAttrValue(AttributeType.CritMultFix) + (double) damageProcessInfo.criticalInfo.critMultfix + (double) damageProcessInfo.GetAttackAttrValue(AttributeType.BaseCritMultAdd);
      critMult.CritLevel = (double) critLevel;
    }
    critMult.WPBackCirtMultiplier = isBack ? (double) damageProcessInfo.GetAttackAttrValue(AttributeType.WPBackCirtMultiplier) : 0.0;
    damageProcessInfo.criticalInfo.critMult = (float) critMult.GetValue();
    damageProcessInfo.criticalInfo.critLevel = critLevel;
    return critMult;
  }

  public static void WeaponDotGiveDamage(DamageProcessInfo damageProcessInfo)
  {
    BeUnit attacker = damageProcessInfo?.Attacker;
    if (attacker == null)
      return;
    BeUnit receiver = damageProcessInfo.Receiver;
    if (receiver == null || !(damageProcessInfo.sourceInfo is BuffSource) || !DamageCalculator.IsValid(attacker, receiver) || !(attacker.Attr is CharacterAttr attr) || attr.elDmgArray == null)
      return;
    FormulaUtilities.ElementWeaponDotFormula weaponDotFormula = FormulaCalculate.ElementWeaponDotFormula;
    weaponDotFormula.WeaponElementSum = (double) damageProcessInfo.GetAttackAttrValue(AttributeType.ElementWeaponDmgShow);
    weaponDotFormula.SpecialAtk = (double) DamageCalculator.GetSpecialAttack(damageProcessInfo.attackerSnapShot, damageProcessInfo.hurtBox);
    weaponDotFormula.CritMultValue = (double) damageProcessInfo.criticalInfo.critMult;
    weaponDotFormula.attachdamagefix = DamageCalculator.GetAttachDamageFix(damageProcessInfo);
    weaponDotFormula.WpDotFix = (double) damageProcessInfo.GetAttackAttrValue(AttributeType.WpDotFix);
    ElementInfo.WeaponDotGiveDamage(damageProcessInfo, weaponDotFormula);
    damageProcessInfo.falterAdd = damageProcessInfo.GetAttackAttrValue(AttributeType.FalterAdd);
    damageProcessInfo.damageTime = Time.time;
  }

  public static void FrameDotGiveDamage(DamageProcessInfo damageProcessInfo)
  {
    if (!(damageProcessInfo.sourceInfo is BuffSource) || !DamageCalculator.IsValid(damageProcessInfo.Attacker, damageProcessInfo.Receiver))
      return;
    FormulaUtilities.ElementFrameDotFormula elementFrameDotFormula = FormulaCalculate.ElementFrameDotFormula;
    elementFrameDotFormula.SpecialAtk = (double) DamageCalculator.GetSpecialAttack(damageProcessInfo.attackerSnapShot, damageProcessInfo.hurtBox);
    ElementInfo.FrameDotGiveDamage(damageProcessInfo, elementFrameDotFormula);
    damageProcessInfo.falterAdd = damageProcessInfo.GetAttackAttrValue(AttributeType.FalterAdd);
    damageProcessInfo.damageTime = Time.time;
  }

  public static void EnemyDotGiveDamage(DamageProcessInfo damageProcessInfo)
  {
    if (!(damageProcessInfo.sourceInfo is BuffSource) || !DamageCalculator.IsValid(damageProcessInfo.Attacker, damageProcessInfo.Receiver))
      return;
    FormulaUtilities.ElementEnemyDotFormula elementEnemyDotFormula = FormulaCalculate.ElementEnemyDotFormula;
    ElementInfo.EnemyDotGiveDamage(damageProcessInfo, elementEnemyDotFormula);
    damageProcessInfo.falterAdd = damageProcessInfo.GetAttackAttrValue(AttributeType.FalterAdd);
    damageProcessInfo.damageTime = Time.time;
  }
}

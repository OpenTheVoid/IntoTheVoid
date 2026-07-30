// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.ElementInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using GameFramework;
using System;
using System.Collections.Generic;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public struct ElementInfo
{
  private readonly List<OneElement> _elements;

  public IReadOnlyList<OneElement> Elements => (IReadOnlyList<OneElement>) this._elements;

  public float ElementTriggerRate { get; set; }

  public float ElementTriggerRateFix { get; set; }

  public void Recycle() => IPool<OneElement>.Release(this._elements);

  public ElementInfo(OneElement element)
  {
    this._elements = IPool<OneElement>.Get(1);
    this._elements.Add(element);
    this.ElementTriggerRate = 0.0f;
    this.ElementTriggerRateFix = 0.0f;
  }

  public ElementInfo(float elementTriggerRate, int length)
  {
    this._elements = IPool<OneElement>.Get(length);
    this.ElementTriggerRate = elementTriggerRate;
    this.ElementTriggerRateFix = 0.0f;
  }

  public ElementInfo(float elementTriggerRate)
  {
    this._elements = IPool<OneElement>.Get();
    this.ElementTriggerRate = elementTriggerRate;
    this.ElementTriggerRateFix = 0.0f;
  }

  public static ElementInfo CreateOneElementInfo(ElementFlag flag, float damage)
  {
    return new ElementInfo(new OneElement(flag, damage));
  }

  public void AddTriggerRateFix(float value) => this.ElementTriggerRateFix += value;

  public void AddElement(OneElement element) => this._elements.Add(element);

  public void AddElements(IEnumerable<OneElement> elements)
  {
    if (elements == null)
      return;
    this._elements.AddRange(elements);
  }

  public void AddCalculatedDamage(int index, float damage)
  {
    OneElement element = this._elements[index];
    element.AddCalculatedDamage(damage);
    this._elements[index] = element;
  }

  public void AddRemainingDamage(int index, float damage)
  {
    OneElement element = this._elements[index];
    element.AddRemainingDamage(damage);
    this._elements[index] = element;
  }

  public static void ResetElement(DamageProcessInfo damageProcessInfo)
  {
    for (int index = 0; index < damageProcessInfo.elementInfo._elements.Count; ++index)
    {
      OneElement element = damageProcessInfo.elementInfo._elements[index];
      element.ResetElement();
      damageProcessInfo.elementInfo._elements[index] = element;
    }
  }

  public static void UpdateRate(DamageProcessInfo damageProcessInfo, HurtBox hurtBox)
  {
    MaterialType materialType = MaterialType.Null;
    if (hurtBox.AttachPointUnit != null)
      materialType = hurtBox.AttachPointUnit.GetMaterialType1();
    else if (damageProcessInfo.Receiver is SummonedUnit receiver1)
      materialType = receiver1.GetMaterialType();
    for (int index1 = 0; index1 < damageProcessInfo.elementInfo._elements.Count; ++index1)
    {
      OneElement element = damageProcessInfo.elementInfo._elements[index1];
      int index2 = Util.EnumIntToIndex((int) element.ElementFlag);
      if (hurtBox.AttachPointUnit != null)
        element.SetRate(hurtBox.AttachPointUnit.GetElementRateIncludeShield(index2, materialType), hurtBox.AttachPointUnit.GetElementExtraRate(index2));
      else if (damageProcessInfo.Receiver is SummonedUnit receiver2)
        element.SetRate(receiver2.GetElementRate(index2, materialType), receiver2.GetElementExtraRate(index2));
      damageProcessInfo.elementInfo._elements[index1] = element;
    }
  }

  public static float UpdateFinalDmg(
    AttachPointSht attachPointSht,
    DamageProcessInfo damageProcessInfo,
    float finalDmg)
  {
    for (int index = 0; index < damageProcessInfo.elementInfo._elements.Count; ++index)
    {
      OneElement element = damageProcessInfo.elementInfo._elements[index];
      float remainingDamage = element.Damage.RemainingDamage;
      if ((double) remainingDamage > 0.0)
      {
        finalDmg += remainingDamage;
        switch (attachPointSht.AttachPointType)
        {
          case AttachPointType.Independent:
          case AttachPointType.TriesLimit:
            element.UpdateRemainingDamage(0.0f);
            break;
        }
        damageProcessInfo.elementInfo._elements[index] = element;
      }
    }
    return finalDmg;
  }

  public static void OnElementHitShield(
    DamageProcessInfo damageProcessInfo,
    float shieldFix,
    List<float> _damageKeeper)
  {
    int damage1 = 0;
    for (int index = 0; index < damageProcessInfo.elementInfo._elements.Count; ++index)
    {
      OneElement element = damageProcessInfo.elementInfo._elements[index];
      if (element.ElementFlag != ElementFlag.ELMT4)
      {
        ElementDamageInfo damage2 = element.Damage;
        float damage3 = damage2.RemainingDamage * shieldFix;
        if ((double) damage3 > 2147483648.0 || (double) damage3 < (double) int.MinValue)
        {
          damage2 = element.Damage;
          string msg = GameFramework.Utility.Text.Format<float, float, float>("剩余伤害{0}, shieldFix{1}, ShieldDamageAttackFix:{2}", damage2.RemainingDamage, shieldFix, damageProcessInfo.GetAttackAttrValue(AttributeType.ShieldDamageAttackFix));
          ElementInfo.OverDmgMsg(damageProcessInfo, msg);
          damage3 = (float) int.MaxValue;
        }
        int num = ElementInfo.LimitDmg(damage3);
        if (num > 0)
        {
          if (damage1 < int.MaxValue - num)
          {
            damage1 += num;
          }
          else
          {
            damage1 = int.MaxValue;
            break;
          }
        }
      }
    }
    if (damage1 <= 0)
      return;
    int int32 = Convert.ToInt32(Singleton<ShieldManager>.instance.ShieldBeHit(damageProcessInfo.Receiver, (float) damage1, _damageKeeper) / shieldFix);
    damageProcessInfo.ReCalculateRemainByFixed((float) int32);
  }

  public static void OnElementHitHp(
    DamageProcessInfo damageProcessInfo,
    float hpFix,
    List<float> damageKeeper,
    IBeUnitAttr attr)
  {
    bool multiplayerBattle = Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle;
    bool flag = damageProcessInfo.IsLocalDamage();
    for (int index = 0; index < damageProcessInfo.elementInfo._elements.Count; ++index)
    {
      OneElement element = damageProcessInfo.elementInfo._elements[index];
      float damage = element.Damage.RemainingDamage * hpFix;
      if ((double) damage > 2147483648.0 || (double) damage < (double) int.MinValue)
      {
        string msg = $"剩余伤害{element.Damage.RemainingDamage}, hpFix{hpFix}, HpDamageAttackFix:{damageProcessInfo.GetAttackAttrValue(AttributeType.HpDamageAttackFix)}";
        ElementInfo.OverDmgMsg(damageProcessInfo, msg);
        damage = (float) int.MaxValue;
      }
      int num = ElementInfo.LimitDmg(damage);
      if (num > 0)
      {
        element.UpdateRemainingDamage(0.0f);
        damageProcessInfo.elementInfo._elements[index] = element;
        damageKeeper.Add((float) num);
        if ((!multiplayerBattle || flag) && attr != null)
          attr.AddValue(2, (float) -num);
      }
    }
  }

  public static double UpdateElements(
    DamageProcessInfo damageProcessInfo,
    FormulaUtilities.APBaseAtkDmgIn atkDmgIn)
  {
    double num = 0.0;
    for (int index = 0; index < damageProcessInfo.elementInfo._elements.Count; ++index)
    {
      OneElement element = damageProcessInfo.elementInfo._elements[index];
      atkDmgIn.CompMult = (double) element.Damage.OriginDamage;
      atkDmgIn.wpelementdmg = DamageCalculator.GetWPElementDmg(damageProcessInfo, element);
      atkDmgIn.UnitElementResist = (double) DamageCalculator.GetReceiverElementResist(damageProcessInfo, element.ElementFlag);
      double damage1 = atkDmgIn.GetValue();
      if (damage1 > 2147483640.0 || damage1 < -2147483640.0)
      {
        string msg = "APBaseAtkDmgIn =》" + JsonUtils.ToJson((object) atkDmgIn);
        ElementInfo.OverDmgMsg(damageProcessInfo, msg);
        damage1 = 2147483640.0;
      }
      int damage2 = ElementInfo.LimitDmg((float) (int) damage1);
      element.UpdateCalculatedDamage((float) damage2);
      element.UpdateRemainingDamage((float) damage2);
      damageProcessInfo.elementInfo._elements[index] = element;
      num += (double) damage2;
    }
    return num;
  }

  public static double UpdateElements(
    DamageProcessInfo damageProcessInfo,
    FormulaUtilities.APBaseSkillNAtkDmgIn atkDmgIn)
  {
    double num = 0.0;
    for (int index = 0; index < damageProcessInfo.elementInfo._elements.Count; ++index)
    {
      OneElement element = damageProcessInfo.elementInfo._elements[index];
      atkDmgIn.CompMult = (double) element.Damage.OriginDamage;
      atkDmgIn.wpelementdmg = DamageCalculator.GetWPElementDmg(damageProcessInfo, element);
      atkDmgIn.UnitElementResist = (double) DamageCalculator.GetReceiverElementResist(damageProcessInfo, element.ElementFlag);
      double damage1 = atkDmgIn.GetValue();
      if (damage1 > 2147483640.0 || damage1 < -2147483640.0)
      {
        string msg = "APBaseSkillNAtkDmgIn =》" + JsonUtils.ToJson((object) atkDmgIn);
        ElementInfo.OverDmgMsg(damageProcessInfo, msg);
        damage1 = 2147483640.0;
      }
      int damage2 = ElementInfo.LimitDmg((float) (int) damage1);
      element.UpdateCalculatedDamage((float) damage2);
      element.UpdateRemainingDamage((float) damage2);
      damageProcessInfo.elementInfo._elements[index] = element;
      num += (double) damage2;
    }
    return num;
  }

  public static double UpdateElements(
    DamageProcessInfo damageProcessInfo,
    FormulaUtilities.APAtkDmgIn atkDmgIn)
  {
    double num = 0.0;
    for (int index = 0; index < damageProcessInfo.elementInfo._elements.Count; ++index)
    {
      OneElement element = damageProcessInfo.elementInfo._elements[index];
      atkDmgIn.CompMult = (double) element.Damage.OriginDamage;
      atkDmgIn.fmelementdmg = DamageCalculator.GetFMEElementDmg(damageProcessInfo, element);
      atkDmgIn.UnitElementResist = (double) DamageCalculator.GetReceiverElementResist(damageProcessInfo, element.ElementFlag);
      double damage1 = atkDmgIn.GetValue();
      if (damage1 > 2147483640.0 || damage1 < -2147483640.0)
      {
        string msg = "APAtkDmgIn =》" + JsonUtils.ToJson((object) atkDmgIn);
        ElementInfo.OverDmgMsg(damageProcessInfo, msg);
        damage1 = 2147483640.0;
      }
      int damage2 = ElementInfo.LimitDmg((float) (int) damage1);
      element.UpdateCalculatedDamage((float) damage2);
      element.UpdateRemainingDamage((float) damage2);
      num += (double) damage2;
      damageProcessInfo.elementInfo._elements[index] = element;
    }
    return num;
  }

  public static double EnemyGiveDamage(
    DamageProcessInfo damageProcessInfo,
    FormulaUtilities.EnmFinalDmg enmFinalDmg)
  {
    double num = 0.0;
    for (int index = 0; index < damageProcessInfo.elementInfo._elements.Count; ++index)
    {
      OneElement element = damageProcessInfo.elementInfo._elements[index];
      enmFinalDmg.CompMult = (double) element.Damage.OriginDamage;
      enmFinalDmg.UnitElementResist = (double) DamageCalculator.GetReceiverElementResist(damageProcessInfo, element.ElementFlag);
      int damage = Mathf.Max(0, Convert.ToInt32(enmFinalDmg.GetValue()));
      element.UpdateCalculatedDamage((float) damage);
      element.UpdateRemainingDamage((float) damage);
      num += (double) damage;
      damageProcessInfo.elementInfo._elements[index] = element;
    }
    return num;
  }

  public static double DroneGiveDamage(
    DamageProcessInfo damageProcessInfo,
    FormulaUtilities.DroneAPBaseAtkDmgIn atkDmgIn)
  {
    double num = 0.0;
    for (int index = 0; index < damageProcessInfo.elementInfo._elements.Count; ++index)
    {
      OneElement element = damageProcessInfo.elementInfo._elements[index];
      atkDmgIn.CompMult = (double) element.Damage.OriginDamage;
      double damage1 = atkDmgIn.GetValue();
      if (damage1 > 2147483640.0 || damage1 < -2147483640.0)
      {
        string msg = "DroneAPBaseAtkDmgIn =》" + JsonUtils.ToJson((object) atkDmgIn);
        ElementInfo.OverDmgMsg(damageProcessInfo, msg);
        damage1 = 2147483640.0;
      }
      int damage2 = ElementInfo.LimitDmg((float) (int) damage1);
      element.UpdateCalculatedDamage((float) damage2);
      element.UpdateRemainingDamage((float) damage2);
      num += (double) damage2;
      damageProcessInfo.elementInfo._elements[index] = element;
    }
    return num;
  }

  public static double WeaponDotGiveDamage(
    DamageProcessInfo damageProcessInfo,
    FormulaUtilities.ElementWeaponDotFormula elementDotFormula)
  {
    int num = 0;
    float apDefFix = DamageCalculator.GetAPDefFix(damageProcessInfo);
    float apDefFixElmt5 = DamageCalculator.GetAPDefFixElmt5(damageProcessInfo);
    for (int index1 = 0; index1 < damageProcessInfo.elementInfo._elements.Count; ++index1)
    {
      OneElement element = damageProcessInfo.elementInfo._elements[index1];
      ElementFlag elementFlag = element.ElementFlag;
      int index2 = (int) Mathf.Log((float) elementFlag, 2f);
      elementDotFormula.DotFix = (double) GameConfigUtilities.ElementDotFormulaDotFix[index2];
      elementDotFormula.UnitElementResist = (double) DamageCalculator.GetReceiverElementResist(damageProcessInfo, elementFlag);
      elementDotFormula.APDefFix = elementFlag == ElementFlag.ELMT5 ? (double) apDefFixElmt5 : (double) apDefFix;
      int damage = Mathf.Max(0, Convert.ToInt32(elementDotFormula.GetValue()));
      element.UpdateCalculatedDamage((float) damage);
      element.UpdateRemainingDamage((float) damage);
      num += damage;
      damageProcessInfo.elementInfo._elements[index1] = element;
    }
    return (double) num;
  }

  public static double FrameDotGiveDamage(
    DamageProcessInfo damageProcessInfo,
    FormulaUtilities.ElementFrameDotFormula elementDotFormula)
  {
    int num = 0;
    float apDefFix = DamageCalculator.GetAPDefFix(damageProcessInfo);
    float apDefFixElmt5 = DamageCalculator.GetAPDefFixElmt5(damageProcessInfo);
    for (int index1 = 0; index1 < damageProcessInfo.elementInfo._elements.Count; ++index1)
    {
      OneElement element = damageProcessInfo.elementInfo._elements[index1];
      ElementFlag elementFlag = element.ElementFlag;
      int index2 = (int) Mathf.Log((float) elementFlag, 2f);
      elementDotFormula.DotFix = (double) GameConfigUtilities.ElementDotFormulaDotFix[index2];
      elementDotFormula.FrameElementDmg = (double) element.Damage.OriginDamage;
      elementDotFormula.fmelementdmg = DamageCalculator.GetFMEElementDmg(damageProcessInfo, element);
      elementDotFormula.UnitElementResist = (double) DamageCalculator.GetReceiverElementResist(damageProcessInfo, elementFlag);
      elementDotFormula.CritMultValue = (double) damageProcessInfo.criticalInfo.critMult;
      elementDotFormula.APDefFix = elementFlag == ElementFlag.ELMT5 ? (double) apDefFixElmt5 : (double) apDefFix;
      double damage1 = elementDotFormula.GetValue();
      if (damage1 > 2147483640.0 || damage1 < -2147483640.0)
      {
        string msg = "ElementFrameDotFormula =》" + JsonUtils.ToJson((object) elementDotFormula);
        ElementInfo.OverDmgMsg(damageProcessInfo, msg);
        damage1 = 2147483640.0;
      }
      int damage2 = ElementInfo.LimitDmg((float) (int) damage1);
      element.UpdateCalculatedDamage((float) damage2);
      element.UpdateRemainingDamage((float) damage2);
      num += damage2;
      damageProcessInfo.elementInfo._elements[index1] = element;
    }
    return (double) num;
  }

  public static double EnemyDotGiveDamage(
    DamageProcessInfo damageProcessInfo,
    FormulaUtilities.ElementEnemyDotFormula elementDotFormula)
  {
    int num = 0;
    for (int index1 = 0; index1 < damageProcessInfo.elementInfo._elements.Count; ++index1)
    {
      OneElement element = damageProcessInfo.elementInfo._elements[index1];
      ElementFlag elementFlag = element.ElementFlag;
      int index2 = (int) Mathf.Log((float) elementFlag, 2f);
      elementDotFormula.DotFix = (double) GameConfigUtilities.EnemyElementDotFormulaDotFix[index2];
      elementDotFormula.EnemyElementSum = (double) element.Damage.OriginDamage;
      elementDotFormula.UnitElementResist = (double) DamageCalculator.GetReceiverElementResist(damageProcessInfo, elementFlag);
      int damage = Mathf.Max(0, Convert.ToInt32(elementDotFormula.GetValue()));
      element.UpdateCalculatedDamage((float) damage);
      element.UpdateRemainingDamage((float) damage);
      damageProcessInfo.elementInfo._elements[index1] = element;
    }
    return (double) num;
  }

  private static int LimitDmg(float damage)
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

  private static void OverDmgMsg(DamageProcessInfo damageProcessInfo, string msg)
  {
    if (damageProcessInfo.HasFlag(DamageFlag.CanMaxDamage))
      return;
    string s = Singleton<CharacterManager>.instance.accountData?.uid ?? "0";
    if (damageProcessInfo.originalSkillOrBuff == null)
      LogManager.LogError($"伤害超了,策划看看后面公式里的属性是否异常,是异常把这号封了:用户UID{int.Parse(s) + 60000000},攻击者{damageProcessInfo.Attacker.ExcelID},受击者{damageProcessInfo.Receiver.ExcelID},{msg},伤害来源为空");
    else
      LogManager.LogError($"伤害超了,策划看看后面公式里的属性是否异常,是异常把这号封了:用户UID{int.Parse(s) + 60000000},攻击者{damageProcessInfo.Attacker.ExcelID},受击者{damageProcessInfo.Receiver.ExcelID},{msg},伤害来源{damageProcessInfo.originalSkillOrBuff.ExcelID}");
  }

  public void ReCalculateByFixedDamage(float fixedDamage)
  {
    if (this._elements.Count == 0)
      return;
    float num1 = 0.0f;
    foreach (OneElement element in this._elements)
      num1 += element.Damage.CalculatedDamage;
    float num2 = fixedDamage;
    for (int index = 0; index < this._elements.Count; ++index)
    {
      OneElement element = this._elements[index];
      float calculatedDamage = element.Damage.CalculatedDamage;
      int num3 = index >= this._elements.Count - 1 ? Mathf.RoundToInt(num2) : Mathf.Max(0, Convert.ToInt32((double) num1 == 0.0 ? Convert.ToInt32(fixedDamage / (float) this._elements.Count) : Convert.ToInt32(calculatedDamage / num1 * fixedDamage)));
      ElementDamageInfo damage = element.Damage with
      {
        CalculatedDamage = (float) num3,
        RemainingDamage = (float) num3
      };
      element.Damage = damage;
      num2 -= (float) num3;
      this._elements[index] = element;
    }
    if ((double) num2 == 0.0)
      return;
    this.AddCalculatedDamage(this._elements.Count - 1, num2);
    this.AddRemainingDamage(this._elements.Count - 1, num2);
  }

  public void ReCalculateRemainByFixed(float fixedDamage)
  {
    if (this._elements.Count == 0)
      return;
    bool flag = false;
    OneElement oneElement = new OneElement();
    float num1 = 0.0f;
    foreach (OneElement element in this._elements)
    {
      if (element.ElementFlag == ElementFlag.ELMT4)
      {
        flag = true;
        oneElement = element;
      }
      else
        num1 += element.Damage.RemainingDamage;
    }
    if (flag)
      this._elements.Remove(oneElement);
    float num2 = fixedDamage;
    for (int index = 0; index < this._elements.Count; ++index)
    {
      OneElement element = this._elements[index];
      float remainingDamage = element.Damage.RemainingDamage;
      int num3 = index >= this._elements.Count - 1 ? Mathf.RoundToInt(num2) : Mathf.Max(0, Convert.ToInt32((double) num1 == 0.0 ? Convert.ToInt32(fixedDamage / (float) this._elements.Count) : Convert.ToInt32(remainingDamage / num1 * fixedDamage)));
      ElementDamageInfo damage = element.Damage with
      {
        RemainingDamage = (float) num3
      };
      element.Damage = damage;
      num2 -= (float) num3;
      this._elements[index] = element;
    }
    if ((double) num2 != 0.0)
      this.AddRemainingDamage(this._elements.Count - 1, num2);
    if (!flag)
      return;
    this._elements.Add(oneElement);
  }
}

// Decompiled with JetBrains decompiler
// Type: CommonGetWeaponShtValueComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
public class CommonGetWeaponShtValueComponent : CommonComponentBase
{
  public WeaponDmgType weaponDmgType;
  public SharedPBeUnit inputUnit;
  public SharedPInt CharecterElementFlag;
  public SharedPFloat RealWeaponDmg;
  public SharedPFloat weaponatkspd;
  public SharedPFloat DmgRange;
  public SharedPFloat BulletSpeed;
  public SharedPFloat HitRecoveryPower;
  public SharedPFloat Shrapnel;
  public SharedPFloat AttackDistance;
  public SharedPFloat CrosshairRange;
  public SharedPFloat TriggerRate;
  public SharedPFloat AARange;
  public SharedPElementFlagArray WeaponElementFlag;
  public SharedPFloatArray2 WeaponElementFlagDmg2;
  public SharedPInt WeaponID;
  public SharedPInt SkillNID;
  public SharedPBool IsCombo;
  public SharedPFloat ComboDuration;
  public SharedPFloat comboAtkFix;
  public SharedPFloat addComboChance;
  public SharedPFloat initialCombo;
  public SharedPFloat MeleeComboTime;
  public SharedPBool IsHA;
  public SharedPFloat hAEfficiency;
  public SharedPFloat hADmgFix;
  public SharedPFloat slamDmgFix;
  public SharedPFloat heavySlamDmgFix;
  public SharedPBool IsJQ;
  public SharedPFloat SwordWaveDmgFix;
  public SharedPFloat SwordWaveRange;

  public override void EditorInit()
  {
    this.inputUnit = SharedPBeUnit.Acquire();
    this.CharecterElementFlag = SharedPInt.Acquire();
    this.RealWeaponDmg = SharedPFloat.Acquire();
    this.DmgRange = SharedPFloat.Acquire();
    this.BulletSpeed = SharedPFloat.Acquire();
    this.HitRecoveryPower = SharedPFloat.Acquire();
    this.Shrapnel = SharedPFloat.Acquire();
    this.AttackDistance = SharedPFloat.Acquire();
    this.CrosshairRange = SharedPFloat.Acquire();
    this.TriggerRate = SharedPFloat.Acquire();
    this.WeaponElementFlag = SharedPElementFlagArray.Acquire();
    this.WeaponElementFlagDmg2 = SharedPFloatArray2.Acquire();
    this.WeaponID = SharedPInt.Acquire();
    this.SkillNID = SharedPInt.Acquire();
    this.weaponatkspd = SharedPFloat.Acquire();
    this.AARange = SharedPFloat.Acquire();
    this.IsCombo = SharedPBool.Acquire();
    this.ComboDuration = SharedPFloat.Acquire();
    this.comboAtkFix = SharedPFloat.Acquire();
    this.addComboChance = SharedPFloat.Acquire();
    this.initialCombo = SharedPFloat.Acquire();
    this.MeleeComboTime = SharedPFloat.Acquire();
    this.IsHA = SharedPBool.Acquire();
    this.hAEfficiency = SharedPFloat.Acquire();
    this.hADmgFix = SharedPFloat.Acquire();
    this.slamDmgFix = SharedPFloat.Acquire();
    this.heavySlamDmgFix = SharedPFloat.Acquire();
    this.IsJQ = SharedPBool.Acquire();
    this.SwordWaveDmgFix = SharedPFloat.Acquire();
    this.SwordWaveRange = SharedPFloat.Acquire();
  }

  public override void OnAwake(int uid)
  {
  }

  public override IComponent Copy() => (IComponent) this;

  public override void Clear()
  {
  }

  public override bool IsStateless => true;

  public override void OnEnter(BaseUnit context)
  {
    if (context == null)
      return;
    int uid = context.UID;
    BeUnit beUnit = this.inputUnit?.GetValue(uid) ?? CommonComponentBase.GetCasterFromContext(context);
    if (!(beUnit is CharacterUnit characterUnit))
    {
      if (!(context is EntityUnit entityUnit))
        return;
      LogManager.LogError($"@策划 [通用获取武器数值] {entityUnit.ExcelID}指定单位或创建者不是角色, 请检查配置 {(beUnit != null ? (object) beUnit.ExcelID : (object) "null")}");
    }
    else if (characterUnit.WeaponID == 0)
    {
      if (!(context is EntityUnit entityUnit))
        return;
      LogManager.LogError($"@策划 [通用获取武器数值]{entityUnit.ExcelID} 获取的武器ID为0, 请检查表格");
    }
    else
    {
      WeaponSht weaponSht = characterUnit.weaponSht;
      if (weaponSht == null)
        return;
      this.SetWeaponElementFlag(weaponSht, uid);
      this.SetCharacterElementAttributes(characterUnit, beUnit, uid);
      this.BulletSpeed?.SetValue(uid, beUnit.GetAttrValue(AttributeType.BulletSpeed, AttributeStateType.Final, false));
      this.HitRecoveryPower?.SetValue(uid, weaponSht.HitRecoveryPower);
      this.Shrapnel?.SetValue(uid, (float) FormulaCalculate.GetShrapnelValue(beUnit.GetAttrValue(AttributeType.Shrapnel, AttributeStateType.Final, false)));
      this.AttackDistance?.SetValue(uid, beUnit.GetAttrValue(AttributeType.AttackDistance, AttributeStateType.Final, false));
      this.CrosshairRange?.SetValue(uid, beUnit.GetAttrValue(AttributeType.CrosshairRange, AttributeStateType.Final, false));
      this.WeaponID?.SetValue(uid, weaponSht.ID);
      this.SkillNID?.SetValue(uid, weaponSht.SkillN1);
      this.weaponatkspd?.SetValue(uid, beUnit.GetAttrValue(AttributeType.AtkSpd, AttributeStateType.Final, false));
      this.AARange?.SetValue(uid, beUnit.GetAttrValue(AttributeType.AARange, AttributeStateType.Final, false));
      SharedPBool isCombo = this.IsCombo;
      if ((isCombo != null ? (isCombo.GetValue(uid) ? 1 : 0) : 0) != 0)
      {
        this.ComboDuration?.SetValue(uid, beUnit.GetAttrValue(AttributeType.ComboDuration, AttributeStateType.Final, false));
        this.comboAtkFix?.SetValue(uid, beUnit.GetAttrValue(AttributeType.ComboAtkFix, AttributeStateType.Final, false));
        this.addComboChance?.SetValue(uid, beUnit.GetAttrValue(AttributeType.AddComboChance, AttributeStateType.Final, false));
        this.initialCombo?.SetValue(uid, beUnit.GetAttrValue(AttributeType.InitialCombo, AttributeStateType.Final, false));
        this.MeleeComboTime?.SetValue(uid, beUnit.GetAttrValue(AttributeType.MeleeComboTime, AttributeStateType.Final, false));
      }
      SharedPBool isHa = this.IsHA;
      if ((isHa != null ? (isHa.GetValue(uid) ? 1 : 0) : 0) != 0)
      {
        this.hAEfficiency?.SetValue(uid, beUnit.GetAttrValue(AttributeType.HAEfficiency, AttributeStateType.Final, false));
        this.hADmgFix?.SetValue(uid, beUnit.GetAttrValue(AttributeType.HADmgFix, AttributeStateType.Final, false));
        this.slamDmgFix?.SetValue(uid, beUnit.GetAttrValue(AttributeType.SlamDmgFix, AttributeStateType.Final, false));
        this.heavySlamDmgFix?.SetValue(uid, beUnit.GetAttrValue(AttributeType.HeavySlamDmgFix, AttributeStateType.Final, false));
      }
      SharedPBool isJq = this.IsJQ;
      if ((isJq != null ? (isJq.GetValue(uid) ? 1 : 0) : 0) == 0)
        return;
      this.SwordWaveDmgFix?.SetValue(uid, beUnit.GetAttrValue(AttributeType.SwordWaveDmgFix, AttributeStateType.Final, false));
      this.SwordWaveRange?.SetValue(uid, beUnit.GetAttrValue(AttributeType.SwordWaveRange, AttributeStateType.Final, false));
    }
  }

  public override bool OnEnter() => true;

  public override bool OnExit() => true;

  private void SetWeaponElementFlag(WeaponSht weaponSht, int uid)
  {
    if (weaponSht?.WeaponElementFlag == null || weaponSht.WeaponElementFlag.Length == 0)
    {
      this.CharecterElementFlag?.SetValue(uid, 0);
    }
    else
    {
      int f = (int) weaponSht.WeaponElementFlag[0];
      if (f == 0)
        this.CharecterElementFlag?.SetValue(uid, 0);
      else
        this.CharecterElementFlag?.SetValue(uid, (int) Mathf.Log((float) f, 2f));
    }
  }

  private void SetCharacterElementAttributes(CharacterUnit characterUnit, BeUnit beUnit, int uid)
  {
    if (!(characterUnit?.Attr is CharacterAttr attr))
    {
      LogManager.LogError("角色单位的属性组件为空或类型不匹配");
    }
    else
    {
      switch (this.weaponDmgType)
      {
        case WeaponDmgType.Default:
          this.ProcessDefaultWeaponDamage(attr, beUnit, uid);
          break;
        case WeaponDmgType.WeaponCharge:
          this.ProcessWeaponChargeDamage(characterUnit, attr, beUnit, uid);
          break;
        case WeaponDmgType.WeaponRange:
          this.ProcessWeaponRangeDamage(characterUnit, attr, beUnit, uid);
          break;
      }
      this.RealWeaponDmg?.SetValue(uid, characterUnit.GetAttrValue(AttributeType.ElementWeaponDmgShow, AttributeStateType.Final, false));
    }
  }

  private void ProcessDefaultWeaponDamage(CharacterAttr attr, BeUnit beUnit, int uid)
  {
    this.TriggerRate?.SetValue(uid, beUnit.GetAttrValue(AttributeType.TriggerRate, AttributeStateType.Final, false));
    this.DmgRange?.SetValue(uid, beUnit.GetAttrValue(AttributeType.DmgRange, AttributeStateType.Final, false));
    ElementFlag[] flags;
    float[] elementNums;
    attr.GetElementAttrExceptBlock(out flags, out elementNums);
    if (flags == null)
      flags = new ElementFlag[1]{ ElementFlag.ELMT0 };
    if (elementNums == null)
      elementNums = new float[1];
    this.WeaponElementFlag?.SetValue(uid, flags);
    this.WeaponElementFlagDmg2?.SetValue(uid, elementNums);
  }

  private void ProcessWeaponChargeDamage(
    CharacterUnit characterUnit,
    CharacterAttr attr,
    BeUnit beUnit,
    int uid)
  {
    this.TriggerRate?.SetValue(uid, this.SetCRAttributeValue(characterUnit, SystemAttributeType.ChargeTriggerRate, AttributeType.TriggerRate, beUnit));
    this.DmgRange?.SetValue(uid, this.SetCRAttributeValue(characterUnit, SystemAttributeType.ChargeDmgRange, AttributeType.DmgRange, beUnit));
    this.ProcessWeaponElementDamage(characterUnit, attr, false, uid);
  }

  private void ProcessWeaponRangeDamage(
    CharacterUnit characterUnit,
    CharacterAttr attr,
    BeUnit beUnit,
    int uid)
  {
    this.TriggerRate?.SetValue(uid, this.SetCRAttributeValue(characterUnit, SystemAttributeType.RangeTriggerRate, AttributeType.TriggerRate, beUnit));
    this.DmgRange?.SetValue(uid, this.SetCRAttributeValue(characterUnit, SystemAttributeType.RangeDmgRange, AttributeType.DmgRange, beUnit));
    this.ProcessWeaponElementDamage(characterUnit, attr, true, uid);
  }

  private void ProcessWeaponElementDamage(
    CharacterUnit characterUnit,
    CharacterAttr attr,
    bool isRangeSystem,
    int uid)
  {
    if (characterUnit == null || characterUnit.Invalid() || attr == null)
      return;
    ElementFlag[] flags = isRangeSystem ? attr.systemElementFlags_R : attr.systemElementFlags;
    float[] elementNums = isRangeSystem ? attr.systemElementNumbers_R : attr.systemElementNumbers;
    attr.ExceptBlockElement(ref flags, ref elementNums);
    if (flags == null)
      flags = new ElementFlag[1]{ ElementFlag.ELMT0 };
    if (elementNums == null)
      elementNums = new float[1];
    this.WeaponElementFlag?.SetValue(uid, flags);
    this.WeaponElementFlagDmg2?.SetValue(uid, elementNums);
  }

  private float SetCRAttributeValue(
    CharacterUnit characterUnit,
    SystemAttributeType systemAttributeType,
    AttributeType attributeType,
    BeUnit beUnit)
  {
    float num1 = 0.0f;
    float[] finalNum;
    if (ExcelUtility.GetWeaponSystemAttributeFixed(characterUnit.weaponSht, systemAttributeType, out finalNum) && finalNum.Length >= 2)
      num1 = FormulaCalculate.GetTimeAddFormula(beUnit.GetAttrValue(attributeType, AttributeStateType.Const, false), finalNum[0], finalNum[1]);
    if (characterUnit.Attr is CharacterAttr attr)
    {
      float buffMultValue = attr.GetBuffMultValue((int) attributeType);
      float buffAddValue = attr.GetBuffAddValue((int) attributeType);
      float num2;
      attr.weaponModMultDict.TryGetValue((int) attributeType, out num2);
      float num3;
      attr.dynamicModMultDict.TryGetValue((int) attributeType, out num3);
      num1 = num1 * (1f + buffMultValue + num2 + num3) + buffAddValue;
    }
    return num1;
  }
}

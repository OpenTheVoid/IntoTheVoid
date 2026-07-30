// Decompiled with JetBrains decompiler
// Type: ModifyDamageInfoComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.Skill;
using TPSData;

#nullable disable
public class ModifyDamageInfoComponent : BuffComponentBase
{
  public ModifyDamageInfoComponent.ModifyDamageInfoType ModifyType;
  public ModifyDamageInfoComponent.IModifyDamageInfo ModifyDamageInfo;

  public override void OnAwake(int uid) => this.ModifyDamageInfo?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    ModifyDamageInfoComponent damageInfoComponent = ReferencePool.Acquire<ModifyDamageInfoComponent>();
    damageInfoComponent.ModifyType = this.ModifyType;
    damageInfoComponent.ModifyDamageInfo = this.ModifyDamageInfo?.Copy();
    return (IComponent) damageInfoComponent;
  }

  public override void Clear()
  {
    ModifyDamageInfoComponent.IModifyDamageInfo modifyDamageInfo = this.ModifyDamageInfo;
    if (modifyDamageInfo == null)
      return;
    ((IReference) modifyDamageInfo).Release();
  }

  public override bool OnEnter()
  {
    switch (this.ModifyType)
    {
      case ModifyDamageInfoComponent.ModifyDamageInfoType.OnBeforeCalculateDamageModifier:
        this.m_BuffTarget.AddBeforeCalculateDamageModifier(new Action<DamageProcessInfo>(this.DamageModifier));
        break;
      case ModifyDamageInfoComponent.ModifyDamageInfoType.OnBeforeBeCalculateDamageModifier:
        this.m_BuffTarget.AddBeforeBeCalculateDamageModifier(new Action<DamageProcessInfo>(this.DamageModifier));
        break;
      case ModifyDamageInfoComponent.ModifyDamageInfoType.OnAfterCalculateDamageModifier:
        this.m_BuffTarget.AddAfterCalculateDamageModifier(new Action<DamageProcessInfo>(this.DamageModifier));
        break;
      case ModifyDamageInfoComponent.ModifyDamageInfoType.OnAfterBeCalculateDamageModifier:
        this.m_BuffTarget.AddAfterBeCalculateDamageModifier(new Action<DamageProcessInfo>(this.DamageModifier));
        break;
    }
    return true;
  }

  public override bool OnExit()
  {
    switch (this.ModifyType)
    {
      case ModifyDamageInfoComponent.ModifyDamageInfoType.OnBeforeCalculateDamageModifier:
        this.m_BuffTarget.RemoveBeforeCalculateDamageModifier(new Action<DamageProcessInfo>(this.DamageModifier));
        break;
      case ModifyDamageInfoComponent.ModifyDamageInfoType.OnBeforeBeCalculateDamageModifier:
        this.m_BuffTarget.RemoveBeforeBeCalculateDamageModifier(new Action<DamageProcessInfo>(this.DamageModifier));
        break;
      case ModifyDamageInfoComponent.ModifyDamageInfoType.OnAfterCalculateDamageModifier:
        this.m_BuffTarget.RemoveAfterCalculateDamageModifier(new Action<DamageProcessInfo>(this.DamageModifier));
        break;
      case ModifyDamageInfoComponent.ModifyDamageInfoType.OnAfterBeCalculateDamageModifier:
        this.m_BuffTarget.RemoveAfterBeCalculateDamageModifier(new Action<DamageProcessInfo>(this.DamageModifier));
        break;
    }
    return true;
  }

  private void DamageModifier(DamageProcessInfo damageProcessInfo)
  {
    this.ModifyDamageInfo?.Invoke(damageProcessInfo);
  }

  public enum AdditiveOrAdd
  {
    Additive,
    Add,
    Multiply,
  }

  public enum ModifyDamageInfoType
  {
    OnBeforeCalculateDamageModifier,
    OnBeforeBeCalculateDamageModifier,
    OnAfterCalculateDamageModifier,
    OnAfterBeCalculateDamageModifier,
  }

  public interface IModifyDamageInfo : 
    IDynamicReference,
    IDynamicCopy<ModifyDamageInfoComponent.IModifyDamageInfo>,
    IReference
  {
    void Invoke(DamageProcessInfo damageProcessInfo);
  }

  public class MustBeCritical : 
    ModifyDamageInfoComponent.IModifyDamageInfo,
    IDynamicReference,
    IDynamicCopy<ModifyDamageInfoComponent.IModifyDamageInfo>,
    IReference
  {
    public void SafeSetReferenceID(int uid)
    {
    }

    public ModifyDamageInfoComponent.IModifyDamageInfo Copy()
    {
      return (ModifyDamageInfoComponent.IModifyDamageInfo) ReferencePool.Acquire<ModifyDamageInfoComponent.MustBeCritical>();
    }

    public void Clear()
    {
    }

    public void Invoke(DamageProcessInfo damageProcessInfo)
    {
      ++damageProcessInfo.criticalInfo.critRate;
    }
  }

  public class DamageValue : 
    ModifyDamageInfoComponent.IModifyDamageInfo,
    IDynamicReference,
    IDynamicCopy<ModifyDamageInfoComponent.IModifyDamageInfo>,
    IReference
  {
    public SharedPInt Value;

    public void SafeSetReferenceID(int uid) => this.Value?.SafeSetReferenceID(uid);

    public ModifyDamageInfoComponent.IModifyDamageInfo Copy()
    {
      ModifyDamageInfoComponent.DamageValue damageValue = ReferencePool.Acquire<ModifyDamageInfoComponent.DamageValue>();
      damageValue.Value = this.Value?.Copy();
      return (ModifyDamageInfoComponent.IModifyDamageInfo) damageValue;
    }

    public void Clear()
    {
      SharedPInt reference = this.Value;
      if (reference == null)
        return;
      ((IReference) reference).Release();
    }

    public void Invoke(DamageProcessInfo damageProcessInfo)
    {
      if (this.Value == null)
        return;
      damageProcessInfo.ReCalculateByFixedDamage((float) this.Value.GetValue());
      damageProcessInfo.AddFlag(DamageFlag.FixedDmg);
    }
  }

  public class DamageValueF : 
    ModifyDamageInfoComponent.IModifyDamageInfo,
    IDynamicReference,
    IDynamicCopy<ModifyDamageInfoComponent.IModifyDamageInfo>,
    IReference
  {
    public SharedPFloat Value;

    public void SafeSetReferenceID(int uid) => this.Value?.SafeSetReferenceID(uid);

    public ModifyDamageInfoComponent.IModifyDamageInfo Copy()
    {
      ModifyDamageInfoComponent.DamageValueF damageValueF = ReferencePool.Acquire<ModifyDamageInfoComponent.DamageValueF>();
      damageValueF.Value = this.Value?.Copy();
      return (ModifyDamageInfoComponent.IModifyDamageInfo) damageValueF;
    }

    public void Clear()
    {
      SharedPFloat reference = this.Value;
      if (reference == null)
        return;
      ((IReference) reference).Release();
    }

    public void Invoke(DamageProcessInfo damageProcessInfo)
    {
      if (this.Value == null)
        return;
      damageProcessInfo.ReCalculateByFixedDamage(this.Value.GetValue());
      damageProcessInfo.AddFlag(DamageFlag.FixedDmg);
    }
  }

  public class TotalDamage : 
    ModifyDamageInfoComponent.IModifyDamageInfo,
    IDynamicReference,
    IDynamicCopy<ModifyDamageInfoComponent.IModifyDamageInfo>,
    IReference
  {
    public ModifyDamageInfoComponent.AdditiveOrAdd type;
    public SharedPFloat Value;

    public void SafeSetReferenceID(int uid) => this.Value?.SafeSetReferenceID(uid);

    public ModifyDamageInfoComponent.IModifyDamageInfo Copy()
    {
      ModifyDamageInfoComponent.TotalDamage totalDamage = ReferencePool.Acquire<ModifyDamageInfoComponent.TotalDamage>();
      totalDamage.type = this.type;
      totalDamage.Value = this.Value?.Copy();
      return (ModifyDamageInfoComponent.IModifyDamageInfo) totalDamage;
    }

    public void Clear()
    {
      SharedPFloat reference = this.Value;
      if (reference == null)
        return;
      ((IReference) reference).Release();
    }

    public void Invoke(DamageProcessInfo damageProcessInfo)
    {
      if (this.Value == null)
        return;
      float num1 = 0.0f;
      IReadOnlyList<OneElement> elements = damageProcessInfo.elementInfo.Elements;
      for (int index = 0; index < ((IReadOnlyCollection<OneElement>) elements).Count; ++index)
      {
        OneElement oneElement = elements[index];
        num1 += oneElement.Damage.CalculatedDamage;
      }
      float fixedDamage = num1;
      float num2 = this.Value.GetValue();
      switch (this.type)
      {
        case ModifyDamageInfoComponent.AdditiveOrAdd.Add:
          fixedDamage += num2;
          break;
        case ModifyDamageInfoComponent.AdditiveOrAdd.Multiply:
          fixedDamage *= num2;
          break;
        default:
          LogManager.LogError($"@策划 [修改公式计算后的伤害]：暂不支持加成类型{this.type}");
          break;
      }
      damageProcessInfo.ReCalculateByFixedDamage(fixedDamage);
    }
  }

  public abstract class BaseAttributeModifier<T> : 
    ModifyDamageInfoComponent.IModifyDamageInfo,
    IDynamicReference,
    IDynamicCopy<ModifyDamageInfoComponent.IModifyDamageInfo>,
    IReference
  {
    public ModifyDamageInfoComponent.AdditiveOrAdd chuangetype;
    public SharedPFloat Value;

    protected abstract float GetBaseValue(DamageProcessInfo damageProcessInfo);

    protected abstract void AddToTarget(DamageProcessInfo target, float value);

    public void SafeSetReferenceID(int uid) => this.Value?.SafeSetReferenceID(uid);

    public ModifyDamageInfoComponent.IModifyDamageInfo Copy()
    {
      ModifyDamageInfoComponent.BaseAttributeModifier<T> newInstance = this.CreateNewInstance();
      newInstance.Value = this.Value?.Copy();
      newInstance.chuangetype = this.chuangetype;
      return (ModifyDamageInfoComponent.IModifyDamageInfo) newInstance;
    }

    public void Clear()
    {
      SharedPFloat reference = this.Value;
      if (reference == null)
        return;
      ((IReference) reference).Release();
    }

    public void Invoke(DamageProcessInfo damageProcessInfo)
    {
      if (this.Value == null || damageProcessInfo == null || damageProcessInfo.damageType == DamageType.DotBuffDamageFormula || damageProcessInfo.damageType == DamageType.FrameDotBuffDamageFormula)
        return;
      float num = this.chuangetype == ModifyDamageInfoComponent.AdditiveOrAdd.Add ? this.Value.GetValue() : this.GetBaseValue(damageProcessInfo) * this.Value.GetValue();
      this.AddToTarget(damageProcessInfo, num);
    }

    protected abstract ModifyDamageInfoComponent.BaseAttributeModifier<T> CreateNewInstance();

    protected float GetCommonBaseValue(
      DamageProcessInfo damageProcessInfo,
      SkillAttr.AttrType skillAttrType,
      AttributeType defaultAttrType,
      SystemAttributeType chargeAttrType,
      SystemAttributeType rangeAttrType)
    {
      if (damageProcessInfo.originalSkillOrBuff == null)
        return 0.0f;
      if (damageProcessInfo.isNoWeaponSkill && damageProcessInfo.originalSkillOrBuff is SkillUnitBase originalSkillOrBuff)
        return originalSkillOrBuff.GetSkillAttrBaseValue(skillAttrType);
      if (!(damageProcessInfo.originalSkillOrBuff.OriginalCreator is CharacterUnit originalCreator))
        return 0.0f;
      if (damageProcessInfo.HasFlag(DamageFlag.WeaponCharge))
        return DamageCalculator.GetBaseAttributeValue(originalCreator, chargeAttrType, defaultAttrType);
      return damageProcessInfo.HasFlag(DamageFlag.WeaponRange) ? DamageCalculator.GetBaseAttributeValue(originalCreator, rangeAttrType, defaultAttrType) : originalCreator.GetAttrValue(defaultAttrType, AttributeStateType.Base, false);
    }
  }

  public class CriticalAddValue : ModifyDamageInfoComponent.BaseAttributeModifier<CriticalInfo>
  {
    protected override float GetBaseValue(DamageProcessInfo damageProcessInfo)
    {
      return this.GetCommonBaseValue(damageProcessInfo, SkillAttr.AttrType.SkillCrit, AttributeType.Crit, SystemAttributeType.ChargeCrit, SystemAttributeType.RangeCrit);
    }

    protected override void AddToTarget(DamageProcessInfo target, float value)
    {
      target.criticalInfo.AddcritRate(value);
    }

    protected override ModifyDamageInfoComponent.BaseAttributeModifier<CriticalInfo> CreateNewInstance()
    {
      return (ModifyDamageInfoComponent.BaseAttributeModifier<CriticalInfo>) ReferencePool.Acquire<ModifyDamageInfoComponent.CriticalAddValue>();
    }
  }

  public class CritMultAddValue : ModifyDamageInfoComponent.BaseAttributeModifier<CriticalInfo>
  {
    protected override float GetBaseValue(DamageProcessInfo damageProcessInfo)
    {
      return this.GetCommonBaseValue(damageProcessInfo, SkillAttr.AttrType.SkillCritMult, AttributeType.CritMult, SystemAttributeType.ChargeCritMult, SystemAttributeType.RangeCritMult);
    }

    protected override void AddToTarget(DamageProcessInfo target, float value)
    {
      target.criticalInfo.AddcritMultfix(value);
    }

    protected override ModifyDamageInfoComponent.BaseAttributeModifier<CriticalInfo> CreateNewInstance()
    {
      return (ModifyDamageInfoComponent.BaseAttributeModifier<CriticalInfo>) ReferencePool.Acquire<ModifyDamageInfoComponent.CritMultAddValue>();
    }
  }

  public class TriggerRateAddValue : ModifyDamageInfoComponent.BaseAttributeModifier<ElementInfo>
  {
    protected override float GetBaseValue(DamageProcessInfo damageProcessInfo)
    {
      return this.GetCommonBaseValue(damageProcessInfo, SkillAttr.AttrType.SkillTriggerRate, AttributeType.TriggerRate, SystemAttributeType.ChargeTriggerRate, SystemAttributeType.RangeTriggerRate);
    }

    protected override void AddToTarget(DamageProcessInfo target, float value)
    {
      target.elementInfo.AddTriggerRateFix(value);
    }

    protected override ModifyDamageInfoComponent.BaseAttributeModifier<ElementInfo> CreateNewInstance()
    {
      return (ModifyDamageInfoComponent.BaseAttributeModifier<ElementInfo>) ReferencePool.Acquire<ModifyDamageInfoComponent.TriggerRateAddValue>();
    }
  }
}

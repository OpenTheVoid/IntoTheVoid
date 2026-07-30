// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SingleDamage
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CommonInterface;
using GameFramework;
using GameFramework.Pool;
using System.Collections.Generic;
using TPS.RunTime.Battle;
using TPS.RunTime.Skill;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class SingleDamage : 
  IGiveDamage,
  IDynamicParams<IGiveDamage>,
  IDynamicReference,
  IDynamicCopy<IGiveDamage>,
  IReference,
  IDynamicEditorInit
{
  public SharedPElementFlagArray m_ElementFlagArray;
  public SharedPFloat m_ElementTriggerRate;
  public ISharedFloatType m_EntityDamageMulti;
  public SharedPBool m_DontTriggerOnHit;
  public SharedPFloat m_CriticalRare;
  public SharedPFloat m_CostHitPrice;

  public void SafeSetReferenceID(int uid)
  {
    this.m_ElementFlagArray?.SafeSetReferenceID(uid);
    this.m_ElementTriggerRate?.SafeSetReferenceID(uid);
    this.m_EntityDamageMulti?.SafeSetReferenceID(uid);
    this.m_DontTriggerOnHit?.SafeSetReferenceID(uid);
    this.m_CriticalRare?.SafeSetReferenceID(uid);
    this.m_CostHitPrice?.SafeSetReferenceID(uid);
  }

  public IGiveDamage Copy()
  {
    SingleDamage singleDamage = ReferencePool.Acquire<SingleDamage>();
    singleDamage.m_ElementFlagArray = this.m_ElementFlagArray?.Copy();
    singleDamage.m_ElementTriggerRate = this.m_ElementTriggerRate?.Copy();
    singleDamage.m_EntityDamageMulti = this.m_EntityDamageMulti?.Copy();
    singleDamage.m_DontTriggerOnHit = this.m_DontTriggerOnHit?.Copy();
    singleDamage.m_CriticalRare = this.m_CriticalRare?.Copy();
    singleDamage.m_CostHitPrice = this.m_CostHitPrice?.Copy();
    return (IGiveDamage) singleDamage;
  }

  public void Clear()
  {
    SharedPElementFlagArray elementFlagArray = this.m_ElementFlagArray;
    if (elementFlagArray != null)
      ((IReference) elementFlagArray).Release();
    SharedPFloat elementTriggerRate = this.m_ElementTriggerRate;
    if (elementTriggerRate != null)
      ((IReference) elementTriggerRate).Release();
    ISharedFloatType entityDamageMulti = this.m_EntityDamageMulti;
    if (entityDamageMulti != null)
      ((IReference) entityDamageMulti).Release();
    SharedPBool dontTriggerOnHit = this.m_DontTriggerOnHit;
    if (dontTriggerOnHit != null)
      ((IReference) dontTriggerOnHit).Release();
    SharedPFloat criticalRare = this.m_CriticalRare;
    if (criticalRare != null)
      ((IReference) criticalRare).Release();
    SharedPFloat costHitPrice = this.m_CostHitPrice;
    if (costHitPrice == null)
      return;
    ((IReference) costHitPrice).Release();
  }

  private bool CheckValid(BeUnit receiver)
  {
    return receiver != null && receiver.ExcelID != 0 && !receiver.Invalid();
  }

  public void GiveDamage(EntityUnit entityUnit, BeUnit target, HurtBox hurtBox)
  {
    if (!this.CheckValid(target))
      return;
    if (hurtBox == null)
      hurtBox = target.beObject.HurtBox;
    if ((Object) hurtBox == (Object) null)
      return;
    DamageProcessInfo damageProcessInfo;
    if (!this.TryCreateDamageInfo(entityUnit, target, out damageProcessInfo))
    {
      damageProcessInfo?.Recycle();
    }
    else
    {
      damageProcessInfo.AddHurtBox(hurtBox);
      damageProcessInfo = this.InitDamageInfoByHurtBoxes(damageProcessInfo);
      damageProcessInfo = this.InitDamageInfoFlags(damageProcessInfo);
      Singleton<DamageInfoManager>.instance.GiveDamage(damageProcessInfo);
      damageProcessInfo.Recycle();
    }
  }

  private bool TryCreateDamageInfo(
    EntityUnit entityUnit,
    BeUnit receiver,
    out DamageProcessInfo damageProcessInfo)
  {
    damageProcessInfo = (DamageProcessInfo) null;
    ElementInfo elementInfo;
    if (!this.TryCreateElementInfo(entityUnit, out elementInfo))
      return false;
    BeUnitSnapShot beUnitSnapShot1 = BeUnitSnapShot.SnapShotAndUse((BeUnit) entityUnit);
    float skillMult = entityUnit.SkillMult;
    BaseUnit originalSkillOrBuff = this.TryGetOriginalSkillOrBuff(entityUnit);
    EntitySource source = this.CreateSource(entityUnit);
    CriticalInfo criticalInfo = this.CreateCriticalInfo(entityUnit);
    BeUnitSnapShot beUnitSnapShot2 = BeUnitSnapShot.SnapShotAndUse(receiver);
    damageProcessInfo = ReferencePool.Acquire<DamageProcessInfo>();
    damageProcessInfo.Use();
    damageProcessInfo.originalSkillOrBuff = originalSkillOrBuff;
    damageProcessInfo.attackerSnapShot = beUnitSnapShot1;
    damageProcessInfo.directUnitID = entityUnit.ExcelID;
    damageProcessInfo.receiverSnapShot = beUnitSnapShot2;
    damageProcessInfo.skillMult = skillMult;
    DamageProcessInfo damageProcessInfo1 = damageProcessInfo;
    SharedPFloat costHitPrice = this.m_CostHitPrice;
    double num = costHitPrice != null ? (double) costHitPrice.Value : 0.0;
    damageProcessInfo1.costHitPrice = (float) num;
    damageProcessInfo.sourceInfo = (IDamageSourceInfoBase) source;
    damageProcessInfo.elementInfo = elementInfo;
    damageProcessInfo.criticalInfo = criticalInfo;
    return true;
  }

  private EntitySource CreateSource(EntityUnit entityUnit)
  {
    Vector3 position = entityUnit.beObject.transform.position;
    return new EntitySource(entityUnit)
    {
      damageSourcePoint = position
    };
  }

  private bool TryCreateElementInfo(EntityUnit entityUnit, out ElementInfo elementInfo)
  {
    elementInfo = new ElementInfo();
    float[] result = (float[]) null;
    ISharedFloatType entityDamageMulti = this.m_EntityDamageMulti;
    int num = entityDamageMulti != null ? entityDamageMulti.GetValue(ref result) : 0;
    if (num == 0)
      return false;
    ElementFlag[] elementFlagArray = this.m_ElementFlagArray?.GetValue();
    if (elementFlagArray == null || elementFlagArray.Length == 0)
      return false;
    if (num != elementFlagArray.Length)
    {
      LogManager.LogError($"@策划：{entityUnit.ExcelID} 实体 伤害数量{num} 元素数量{elementFlagArray.Length} 不相等");
      return false;
    }
    SharedPFloat elementTriggerRate1 = this.m_ElementTriggerRate;
    float elementTriggerRate2 = elementTriggerRate1 != null ? elementTriggerRate1.GetValue() : 0.0f;
    elementInfo = new ElementInfo(elementTriggerRate2);
    for (int index = 0; index < elementFlagArray.Length; ++index)
    {
      float d = result[index] * entityUnit.ComMult;
      if (double.IsNaN((double) d))
      {
        d = 0.0f;
        LogManager.UnitLogError((BaseUnit) entityUnit, "@策划 [IGiveDamage],伤害为NaN,请检查配置");
      }
      ElementDamageInfo elementDamageInfo = new ElementDamageInfo()
      {
        OriginDamage = d
      };
      OneElement element = new OneElement()
      {
        ElementFlag = elementFlagArray[index],
        Damage = elementDamageInfo
      };
      elementInfo.AddElement(element);
    }
    GameFramework.Pool.ArrayPool<float>.Shared.Return(result, true);
    return true;
  }

  private CriticalInfo CreateCriticalInfo(EntityUnit entityUnit)
  {
    SharedPFloat criticalRare = this.m_CriticalRare;
    float num = criticalRare != null ? criticalRare.GetValue() : 0.0f;
    float attrValue = entityUnit.GetAttrValue(EntityAttr.AttrType.Crit);
    if ((double) num < 1.0 && (double) attrValue >= 1.0)
      ++num;
    return new CriticalInfo() { critRate = num };
  }

  private BaseUnit TryGetOriginalSkillOrBuff(EntityUnit m_Entity)
  {
    SkillUnitBase skillUnit;
    if (Singleton<ContextManager>.instance.TryGetSkillData(m_Entity, out skillUnit))
      return (BaseUnit) skillUnit;
    BuffUnit buff;
    return Singleton<ContextManager>.instance.TryGetRootBuff((BaseUnit) m_Entity, out buff) ? (BaseUnit) buff : (BaseUnit) null;
  }

  private DamageProcessInfo InitDamageInfoByHurtBoxes(DamageProcessInfo damageProcessInfo)
  {
    if (damageProcessInfo.HurtBoxes == null || ((IReadOnlyCollection<HurtBox>) damageProcessInfo.HurtBoxes).Count == 0)
      return damageProcessInfo;
    HurtBox hurtBox1 = damageProcessInfo.HurtBoxes[0];
    if (damageProcessInfo.Attacker.Camp == CampType.Char && ((IReadOnlyCollection<HurtBox>) damageProcessInfo.HurtBoxes).Count > 1)
    {
      ElementInfo.ResetElement(damageProcessInfo);
      IReadOnlyList<HurtBox> hurtBoxes = damageProcessInfo.HurtBoxes;
      int count = ((IReadOnlyCollection<HurtBox>) hurtBoxes).Count;
      float num = hurtBox1.hurtDis;
      for (int index = 1; index < count; ++index)
      {
        HurtBox hurtBox2 = hurtBoxes[index];
        if (!((Object) hurtBox2 == (Object) null))
        {
          float hurtDis = hurtBox2.hurtDis;
          if ((double) hurtDis < (double) num)
          {
            hurtBox1 = hurtBox2;
            num = hurtDis;
          }
        }
      }
    }
    damageProcessInfo.hurtBox = hurtBox1;
    ElementInfo.UpdateRate(damageProcessInfo, hurtBox1);
    return damageProcessInfo;
  }

  private DamageProcessInfo InitDamageInfoFlags(DamageProcessInfo damageProcessInfo)
  {
    SharedPBool dontTriggerOnHit = this.m_DontTriggerOnHit;
    if ((dontTriggerOnHit != null ? (dontTriggerOnHit.Value ? 1 : 0) : 0) != 0)
      damageProcessInfo.AddFlag(DamageFlag.DontTriggerOnHit);
    return damageProcessInfo;
  }

  public void EditorInit()
  {
  }
}

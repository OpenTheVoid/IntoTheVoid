// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.NormalDamage
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using TPS.RunTime.Battle;
using TPS.RunTime.Skill;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class NormalDamage : 
  IGiveDamage,
  IDynamicParams<IGiveDamage>,
  IDynamicReference,
  IDynamicCopy<IGiveDamage>,
  IReference,
  IDynamicEditorInit
{
  public SharedPFloat m_EntityDamageMulti;
  public SharedPBool m_DontTriggerOnHit;
  public SharedPFloat m_CriticalRare;
  public SharedPFloat m_CostHitPrice;

  public virtual void SafeSetReferenceID(int uid)
  {
    this.m_EntityDamageMulti?.SafeSetReferenceID(uid);
    this.m_DontTriggerOnHit?.SafeSetReferenceID(uid);
    this.m_CriticalRare?.SafeSetReferenceID(uid);
    this.m_CostHitPrice?.SafeSetReferenceID(uid);
  }

  public virtual IGiveDamage Copy()
  {
    NormalDamage com = ReferencePool.Acquire<NormalDamage>();
    this.CopySelf(com);
    return (IGiveDamage) com;
  }

  protected void CopySelf(NormalDamage com)
  {
    com.m_EntityDamageMulti = this.m_EntityDamageMulti?.Copy();
    com.m_DontTriggerOnHit = this.m_DontTriggerOnHit?.Copy();
    com.m_CriticalRare = this.m_CriticalRare?.Copy();
    com.m_CostHitPrice = this.m_CostHitPrice?.Copy();
  }

  public virtual void Clear()
  {
    SharedPFloat entityDamageMulti = this.m_EntityDamageMulti;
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

  public virtual void GiveDamage(EntityUnit entityUnit, BeUnit target, HurtBox hurtBox)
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
      damageProcessInfo.InitHurtBoxList();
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
    BeUnitSnapShot beUnitSnapShot1 = BeUnitSnapShot.SnapShotAndUse((BeUnit) entityUnit);
    float skillMult = entityUnit.SkillMult;
    BaseUnit originalSkillOrBuff = this.TryGetOriginalSkillOrBuff(entityUnit);
    ElementInfo elementInfo = this.CreateElementInfo(entityUnit);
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

  protected virtual ElementInfo CreateElementInfo(EntityUnit entityUnit)
  {
    float d = this.m_EntityDamageMulti.Value * entityUnit.ComMult;
    ElementFlag elementFlag = entityUnit.ElementFlag;
    if (double.IsNaN((double) d))
    {
      d = 0.0f;
      LogManager.UnitLogError((BaseUnit) entityUnit, "@策划 [IGiveDamage],伤害为NaN,请检查配置");
    }
    ElementDamageInfo elementDamageInfo = new ElementDamageInfo()
    {
      OriginDamage = d
    };
    return new ElementInfo(new OneElement()
    {
      ElementFlag = elementFlag,
      Damage = elementDamageInfo
    });
  }

  protected virtual CriticalInfo CreateCriticalInfo(EntityUnit entityUnit)
  {
    SharedPFloat criticalRare = this.m_CriticalRare;
    float num = criticalRare != null ? criticalRare.GetValue() : 0.0f;
    return new CriticalInfo() { critRate = num };
  }

  protected BaseUnit TryGetOriginalSkillOrBuff(EntityUnit m_Entity)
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
    if (damageProcessInfo.Attacker.Camp == CampType.Char)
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
      ElementInfo.UpdateRate(damageProcessInfo, hurtBox1);
    }
    damageProcessInfo.hurtBox = hurtBox1;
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

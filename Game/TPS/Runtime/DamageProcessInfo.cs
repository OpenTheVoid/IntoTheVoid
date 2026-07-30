// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.DamageProcessInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using TPS.RunTime.Skill;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class DamageProcessInfo : IReference
{
  public int uid;
  private int RefCount;
  public float costHitPrice;
  public int directUnitID;
  public HurtBox hurtBox;
  private List<HurtBox> _hurtBoxes;
  public IDamageSourceInfoBase sourceInfo;
  public ElementInfo elementInfo;
  public CriticalInfo criticalInfo;
  public PerformanceInfo performanceInfo;
  private DamageFlag damageFlag;
  private DamagePerformanceFlag damagePerformanceFlag;
  public LossType lossType;
  public DamageType damageType;
  public BaseUnit originalSkillOrBuff;
  public float skillMult;
  public float falterAdd = 1f;
  public float damageTime;
  public ElementFlag triggerDot;
  private float? _cachedSkillCrit;
  private float? _cachedSkillCritMult;
  private SkillUnitBase _cachedSkillUnit;

  public float damage { get; set; }

  public float hpDamage { get; set; }

  public BeUnitSnapShot attackerSnapShot { get; set; }

  public BeUnit Attacker => this.attackerSnapShot?.owner;

  public float GetAttackAttrValue(AttributeType type)
  {
    BeUnitSnapShot attackerSnapShot = this.attackerSnapShot;
    return attackerSnapShot == null ? 0.0f : attackerSnapShot.GetAttrValue(type);
  }

  public BeUnitSnapShot receiverSnapShot { get; set; }

  public BeUnit Receiver => this.receiverSnapShot?.owner;

  public float GetReceiverAttrValue(AttributeType type) => this.receiverSnapShot.GetAttrValue(type);

  public IReadOnlyList<HurtBox> HurtBoxes => (IReadOnlyList<HurtBox>) this._hurtBoxes;

  public void InitHurtBoxList(int length = 0)
  {
    if (this._hurtBoxes != null)
      return;
    this._hurtBoxes = IPool<HurtBox>.Get(length);
  }

  public void AddHurtBox(HurtBox hurtBox)
  {
    this.InitHurtBoxList();
    this._hurtBoxes.Add(hurtBox);
  }

  public void AddHurtBox(List<HurtBox> hurtBoxes)
  {
    this.InitHurtBoxList(hurtBoxes.Count);
    this._hurtBoxes.AddRange((IEnumerable<HurtBox>) hurtBoxes);
  }

  public void SetHurtBoxes(List<HurtBox> hurtBoxes)
  {
    this.ReleaseHurtBoxList();
    this._hurtBoxes = hurtBoxes;
  }

  public void ReleaseHurtBoxList()
  {
    if (this._hurtBoxes == null)
      return;
    IPool<HurtBox>.Release(this._hurtBoxes);
    this._hurtBoxes = (List<HurtBox>) null;
  }

  public bool hitWeakness
  {
    get
    {
      return !((Object) this.hurtBox == (Object) null) && this.hurtBox.AttachPointUnit != null && this.hurtBox.AttachPointUnit.IsWeakness;
    }
  }

  public bool isShootSkill => this.originalSkillOrBuff is ShootSkill;

  public bool isReloadSkill => this.originalSkillOrBuff is ReloadSkill;

  public bool isNoWeaponSkill => !this.isShootSkill && !this.isReloadSkill;

  public bool IsDot => (this.lossType & LossType.ElementDot) != 0;

  public void Use() => ++this.RefCount;

  public void Recycle()
  {
    --this.RefCount;
    if (this.RefCount > 0)
      return;
    ((IReference) this).Release();
  }

  public void SetCachedSkillAttributes(float? crit, float? critMult, SkillUnitBase skillUnit)
  {
    this._cachedSkillUnit = skillUnit;
    this._cachedSkillCrit = crit;
    this._cachedSkillCritMult = critMult;
  }

  public float GetSkillCrit(SkillUnitBase skillUnit)
  {
    if (this._cachedSkillUnit != skillUnit)
    {
      this._cachedSkillUnit = skillUnit;
      this._cachedSkillCrit = new float?();
      this._cachedSkillCritMult = new float?();
    }
    if (!this._cachedSkillCrit.HasValue)
      this._cachedSkillCrit = new float?(skillUnit.GetSkillAttrValue(SkillAttr.AttrType.SkillCrit));
    return this._cachedSkillCrit.Value;
  }

  public float GetSkillCritMult(SkillUnitBase skillUnit)
  {
    if (this._cachedSkillUnit != skillUnit)
    {
      this._cachedSkillUnit = skillUnit;
      this._cachedSkillCrit = new float?();
      this._cachedSkillCritMult = new float?();
    }
    if (!this._cachedSkillCritMult.HasValue)
      this._cachedSkillCritMult = new float?(skillUnit.GetSkillAttrValue(SkillAttr.AttrType.SkillCritMult));
    return this._cachedSkillCritMult.Value;
  }

  public void Clear()
  {
    if (this.RefCount != 0)
      this.elementInfo.Recycle();
    this.RefCount = 0;
    this.attackerSnapShot?.Recycle();
    this.attackerSnapShot = (BeUnitSnapShot) null;
    this.receiverSnapShot?.Recycle();
    this.receiverSnapShot = (BeUnitSnapShot) null;
    this.hurtBox = (HurtBox) null;
    this.ReleaseHurtBoxList();
    this.damage = 0.0f;
    this.hpDamage = 0.0f;
    this.costHitPrice = 0.0f;
    this.directUnitID = 0;
    this.sourceInfo = (IDamageSourceInfoBase) null;
    this.performanceInfo = new PerformanceInfo();
    this.damageFlag = DamageFlag.Null;
    this.damagePerformanceFlag = DamagePerformanceFlag.Null;
    this.lossType = LossType.Null;
    this.damageType = DamageType.Null;
    this.originalSkillOrBuff = (BaseUnit) null;
    this.skillMult = 0.0f;
    this.falterAdd = 1f;
    this.damageTime = 0.0f;
    this.triggerDot = ElementFlag.Null;
    this._cachedSkillCrit = new float?();
    this._cachedSkillCritMult = new float?();
    this._cachedSkillUnit = (SkillUnitBase) null;
  }

  public void AddFlag(DamageFlag flag) => this.damageFlag |= flag;

  public bool HasFlag(DamageFlag flag) => (this.damageFlag & flag) == flag;

  public void RemoveFlag(DamageFlag flag) => this.damageFlag &= ~flag;

  public void AddFlag(DamagePerformanceFlag flag) => this.damagePerformanceFlag |= flag;

  public bool HasFlag(DamagePerformanceFlag flag) => (this.damagePerformanceFlag & flag) == flag;

  public void RemoveFlag(DamagePerformanceFlag flag) => this.damagePerformanceFlag &= ~flag;

  public void ReCalculateByFixedDamage(float fixedDamage)
  {
    this.elementInfo.ReCalculateByFixedDamage(fixedDamage);
  }

  public void ReCalculateRemainByFixed(float fixedDamage)
  {
    this.elementInfo.ReCalculateRemainByFixed(fixedDamage);
  }

  public bool IsLocalDamage()
  {
    BeUnit attacker = this.Attacker;
    if (attacker.IsNetworkedPlayer() || attacker is AlliedUnit && attacker.OriginalCreator.IsNetworkedPlayer())
      return false;
    BeUnit receiver = this.Receiver;
    return !receiver.IsNetworkedPlayer() && (!(receiver is AlliedUnit) || !receiver.OriginalCreator.IsNetworkedPlayer());
  }
}

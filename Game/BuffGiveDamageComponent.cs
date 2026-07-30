// Decompiled with JetBrains decompiler
// Type: BuffGiveDamageComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CommonInterface;
using GameFramework;
using GameFramework.Pool;
using Opsive.Shared.Game;
using Sirenix.Utilities;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.Skill;
using TPSData;
using UnityEngine;
using UnityEngine.Pool;

#nullable disable
public class BuffGiveDamageComponent : BuffComponentBase
{
  public WeaponDmgType weaponDmgType;
  public BuffGiveDamageComponent.IBuffDamageTarget BuffDamageTarget;
  public SharedPElementFlagArray ElementTypeList;
  public SharedPFloat ElementTriggerRate;
  public ISharedFloatType DamageList2;
  public SharedPInt m_CostHitPrice;
  public SharedPBool m_DontTriggerOnHit;
  public SharedPBool m_IsSeckill;
  public SharedPFloat CriticalRate;
  private HurtBox targetHurtBox;

  public override void EditorInit()
  {
    this.ElementTypeList = SharedPElementFlagArray.Acquire();
    this.m_CostHitPrice = SharedPInt.Acquire();
    this.m_DontTriggerOnHit = SharedPBool.Acquire();
    this.m_IsSeckill = SharedPBool.Acquire();
    this.CriticalRate = SharedPFloat.Acquire();
    this.ElementTriggerRate = SharedPFloat.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.BuffDamageTarget?.SafeSetReferenceID(uid);
    this.DamageList2?.SafeSetReferenceID(uid);
    this.ElementTypeList?.SafeSetReferenceID(uid);
    this.m_CostHitPrice?.SafeSetReferenceID(uid);
    this.m_DontTriggerOnHit?.SafeSetReferenceID(uid);
    this.CriticalRate?.SafeSetReferenceID(uid);
    this.m_IsSeckill?.SafeSetReferenceID(uid);
    this.ElementTriggerRate?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    BuffGiveDamageComponent giveDamageComponent = ReferencePool.Acquire<BuffGiveDamageComponent>();
    giveDamageComponent.BuffDamageTarget = this.BuffDamageTarget?.Copy();
    giveDamageComponent.DamageList2 = this.DamageList2?.Copy();
    giveDamageComponent.ElementTypeList = this.ElementTypeList?.Copy();
    giveDamageComponent.m_CostHitPrice = this.m_CostHitPrice?.Copy();
    giveDamageComponent.m_DontTriggerOnHit = this.m_DontTriggerOnHit?.Copy();
    giveDamageComponent.CriticalRate = this.CriticalRate?.Copy();
    giveDamageComponent.m_IsSeckill = this.m_IsSeckill?.Copy();
    giveDamageComponent.ElementTriggerRate = this.ElementTriggerRate?.Copy();
    giveDamageComponent.weaponDmgType = this.weaponDmgType;
    return (IComponent) giveDamageComponent;
  }

  public override void Clear()
  {
    BuffGiveDamageComponent.IBuffDamageTarget buffDamageTarget = this.BuffDamageTarget;
    if (buffDamageTarget != null)
      ((IReference) buffDamageTarget).Release();
    ISharedFloatType damageList2 = this.DamageList2;
    if (damageList2 != null)
      ((IReference) damageList2).Release();
    SharedPElementFlagArray elementTypeList = this.ElementTypeList;
    if (elementTypeList != null)
      ((IReference) elementTypeList).Release();
    SharedPInt costHitPrice = this.m_CostHitPrice;
    if (costHitPrice != null)
      ((IReference) costHitPrice).Release();
    SharedPBool dontTriggerOnHit = this.m_DontTriggerOnHit;
    if (dontTriggerOnHit != null)
      ((IReference) dontTriggerOnHit).Release();
    SharedPFloat criticalRate = this.CriticalRate;
    if (criticalRate != null)
      ((IReference) criticalRate).Release();
    SharedPBool isSeckill = this.m_IsSeckill;
    if (isSeckill != null)
      ((IReference) isSeckill).Release();
    SharedPFloat elementTriggerRate = this.ElementTriggerRate;
    if (elementTriggerRate == null)
      return;
    ((IReference) elementTriggerRate).Release();
  }

  public override bool OnEnter()
  {
    this.targetHurtBox = (HurtBox) null;
    if (this.BuffDamageTarget == null)
    {
      this.GiveDamage(this.m_BuffTarget);
      return true;
    }
    if (this.BuffDamageTarget is BuffGiveDamageComponent.ColliderTarget buffDamageTarget)
    {
      HurtBox hurtBox = (HurtBox) null;
      if (buffDamageTarget.TryGetSingleHurtBox(out hurtBox))
      {
        BeUnit beUnit = hurtBox.TryGetOwnerBeObject()?.beUnit;
        if (beUnit != null)
        {
          this.targetHurtBox = hurtBox;
          this.GiveDamage(beUnit);
        }
      }
    }
    else
    {
      HashSet<BeUnit> targets;
      using (CollectionPool<HashSet<BeUnit>, BeUnit>.Get(out targets))
      {
        if (this.BuffDamageTarget.TryGetTargets(ref targets))
        {
          foreach (BeUnit beUnit in targets)
            this.GiveDamage(beUnit);
        }
      }
    }
    return true;
  }

  private void GiveDamage(BeUnit beUnit)
  {
    if (!this.CheckReceiver(beUnit))
      return;
    DamageProcessInfo damageProcessInfo1;
    if (!this.TryCreateDamageInfo(beUnit, out damageProcessInfo1))
      damageProcessInfo1?.Recycle();
    else if (!this.TryCreateHurtBoxes(beUnit, damageProcessInfo1))
    {
      damageProcessInfo1?.Recycle();
    }
    else
    {
      DamageProcessInfo damageProcessInfo2 = this.InitDamageInfoFlags(this.InitDamageInfoByHurtBoxes(damageProcessInfo1));
      Singleton<DamageInfoManager>.instance.GiveDamage(damageProcessInfo2);
      damageProcessInfo2.Recycle();
    }
  }

  private bool CheckReceiver(BeUnit receiver)
  {
    return receiver != null && receiver.ExcelID != 0 && !receiver.Invalid();
  }

  private bool TryCreateHurtBoxes(BeUnit receiver, DamageProcessInfo damageInfo)
  {
    HurtBox hurtBox;
    if ((Object) this.targetHurtBox == (Object) null)
    {
      switch (receiver)
      {
        case EnemyUnit enemyUnit:
          hurtBox = enemyUnit.GetAttachPoint(TPSData.PointType.chest)?.BeHitBox;
          break;
        case InteractiveUnit interactiveUnit:
          hurtBox = interactiveUnit.GetAttachPoint(TPSData.PointType.chest)?.BeHitBox;
          break;
        default:
          hurtBox = receiver.beObject.GetPointGameObject(TPSData.PointType.chest).TryGetBeObject().HurtBox;
          break;
      }
    }
    else
      hurtBox = this.targetHurtBox;
    if ((Object) hurtBox == (Object) null)
      hurtBox = receiver.beObject.HurtBox;
    if ((Object) hurtBox == (Object) null)
      return false;
    hurtBox.hitPoint = hurtBox.GetPosition();
    hurtBox.hitNormal = Vector3.zero;
    hurtBox.hurtDis = 0.0f;
    damageInfo.InitHurtBoxList();
    damageInfo.AddHurtBox(hurtBox);
    return true;
  }

  private bool TryCreateDamageInfo(BeUnit receiver, out DamageProcessInfo damageProcessInfo)
  {
    damageProcessInfo = (DamageProcessInfo) null;
    ElementInfo elementInfo;
    if (!this.TryCreateElementInfo(out elementInfo))
      return false;
    BeUnitSnapShot beUnitSnapShot1 = BeUnitSnapShot.SnapShotAndUse((ISnapShootUnit) this.m_Buff);
    SkillUnitBase originalSkill = this.TryGetOriginalSkill();
    float num1 = 1f;
    if (originalSkill != null)
      num1 = !(beUnitSnapShot1.owner is CharacterUnit owner) ? originalSkill.mSkillMult : owner.GetSkillAttr(originalSkill.ExcelID, SkillAttr.AttrType.SkillMult);
    SharedPInt costHitPrice = this.m_CostHitPrice;
    int num2 = costHitPrice != null ? costHitPrice.Value : 0;
    BaseUnit originalSkillOrBuff = this.TryGetOriginalSkillOrBuff();
    BuffSource source = this.CreateSource();
    CriticalInfo criticalInfo = this.CreateCriticalInfo();
    BeUnitSnapShot beUnitSnapShot2 = BeUnitSnapShot.SnapShotAndUse(receiver);
    damageProcessInfo = ReferencePool.Acquire<DamageProcessInfo>();
    damageProcessInfo.Use();
    damageProcessInfo.attackerSnapShot = beUnitSnapShot1;
    damageProcessInfo.receiverSnapShot = beUnitSnapShot2;
    damageProcessInfo.directUnitID = this.m_Buff.ExcelID;
    damageProcessInfo.originalSkillOrBuff = originalSkillOrBuff;
    damageProcessInfo.skillMult = num1;
    damageProcessInfo.sourceInfo = (IDamageSourceInfoBase) source;
    damageProcessInfo.costHitPrice = (float) num2;
    damageProcessInfo.elementInfo = elementInfo;
    damageProcessInfo.criticalInfo = criticalInfo;
    return true;
  }

  private BuffSource CreateSource()
  {
    Vector3 position = this.m_BuffTargetObj.transform.position;
    return new BuffSource(this.m_Buff)
    {
      damageSourcePoint = position
    };
  }

  private bool TryCreateElementInfo(out ElementInfo elementInfo)
  {
    elementInfo = new ElementInfo();
    float[] result = (float[]) null;
    ISharedFloatType damageList2 = this.DamageList2;
    int num = damageList2 != null ? damageList2.GetValue(ref result) : 0;
    if (num == 0)
      return false;
    ElementFlag[] elementFlagArray = this.ElementTypeList?.GetValue();
    if (elementFlagArray == null || elementFlagArray.Length == 0)
      return false;
    if (num != elementFlagArray.Length)
    {
      LogManager.LogError($"@策划：{this.m_Buff.ExcelID} Buff 【对Buff拥有者施加伤害】组件 伤害数量{num} 元素数量{elementFlagArray.Length} 不相等");
      return false;
    }
    SharedPFloat elementTriggerRate1 = this.ElementTriggerRate;
    float elementTriggerRate2 = elementTriggerRate1 != null ? elementTriggerRate1.GetValue() : 0.0f;
    elementInfo = new ElementInfo(elementTriggerRate2);
    for (int index = 0; index < elementFlagArray.Length; ++index)
    {
      float d = result[index];
      if (double.IsNaN((double) d))
      {
        d = 0.0f;
        LogManager.UnitLogError((BaseUnit) this.m_Buff, "@策划 [对Buff拥有者施加伤害],伤害为NaN,请检查配置");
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

  private CriticalInfo CreateCriticalInfo()
  {
    SharedPFloat criticalRate = this.CriticalRate;
    float num = criticalRate != null ? criticalRate.GetValue() : 0.0f;
    return new CriticalInfo() { critRate = num };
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
    int num = dontTriggerOnHit != null ? (dontTriggerOnHit.Value ? 1 : 0) : 0;
    SharedPBool isSeckill = this.m_IsSeckill;
    if ((isSeckill != null ? (isSeckill.Value ? 1 : 0) : 0) != 0)
      damageProcessInfo.AddFlag(DamageFlag.Seckill);
    if (num != 0)
      damageProcessInfo.AddFlag(DamageFlag.DontTriggerOnHit);
    switch (this.weaponDmgType)
    {
      case WeaponDmgType.WeaponCharge:
        damageProcessInfo.AddFlag(DamageFlag.WeaponCharge);
        break;
      case WeaponDmgType.WeaponRange:
        damageProcessInfo.AddFlag(DamageFlag.WeaponRange);
        break;
    }
    return damageProcessInfo;
  }

  public interface IBuffDamageTarget : 
    IDynamicReference,
    IDynamicCopy<BuffGiveDamageComponent.IBuffDamageTarget>,
    IReference
  {
    bool TryGetTargets(ref HashSet<BeUnit> targets);
  }

  public class BeUnitTarget : 
    BuffGiveDamageComponent.IBuffDamageTarget,
    IDynamicReference,
    IDynamicCopy<BuffGiveDamageComponent.IBuffDamageTarget>,
    IReference
  {
    public SharedPBeUnit BeUnit;

    public void SafeSetReferenceID(int uid) => this.BeUnit?.SafeSetReferenceID(uid);

    public BuffGiveDamageComponent.IBuffDamageTarget Copy()
    {
      BuffGiveDamageComponent.BeUnitTarget beUnitTarget = ReferencePool.Acquire<BuffGiveDamageComponent.BeUnitTarget>();
      beUnitTarget.BeUnit = this.BeUnit?.Copy();
      return (BuffGiveDamageComponent.IBuffDamageTarget) beUnitTarget;
    }

    public void Clear()
    {
      SharedPBeUnit beUnit = this.BeUnit;
      if (beUnit == null)
        return;
      ((IReference) beUnit).Release();
    }

    public bool TryGetTargets(ref HashSet<BeUnit> targets)
    {
      BeUnit beUnit = this.BeUnit?.GetValue();
      if (beUnit == null)
        return false;
      if (targets == null)
        targets = IHashSetPool<BeUnit>.Get();
      targets.Add(beUnit);
      return true;
    }
  }

  public class BeUnitListTarget : 
    BuffGiveDamageComponent.IBuffDamageTarget,
    IDynamicReference,
    IDynamicCopy<BuffGiveDamageComponent.IBuffDamageTarget>,
    IReference
  {
    public SharedPBeUnitList BeUnitList;

    public void SafeSetReferenceID(int uid) => this.BeUnitList?.SafeSetReferenceID(uid);

    public BuffGiveDamageComponent.IBuffDamageTarget Copy()
    {
      BuffGiveDamageComponent.BeUnitListTarget beUnitListTarget = ReferencePool.Acquire<BuffGiveDamageComponent.BeUnitListTarget>();
      beUnitListTarget.BeUnitList = this.BeUnitList?.Copy();
      return (BuffGiveDamageComponent.IBuffDamageTarget) beUnitListTarget;
    }

    public void Clear()
    {
      SharedPBeUnitList beUnitList = this.BeUnitList;
      if (beUnitList == null)
        return;
      ((IReference) beUnitList).Release();
    }

    public bool TryGetTargets(ref HashSet<BeUnit> targets)
    {
      List<BeUnit> beUnitList = this.BeUnitList?.GetValue();
      if (beUnitList == null)
        return false;
      if (targets == null)
        targets = IHashSetPool<BeUnit>.Get();
      foreach (BeUnit beUnit in beUnitList)
      {
        if (beUnit != null)
          targets.Add(beUnit);
      }
      return true;
    }
  }

  public class ColliderListTarget : 
    BuffGiveDamageComponent.IBuffDamageTarget,
    IDynamicReference,
    IDynamicCopy<BuffGiveDamageComponent.IBuffDamageTarget>,
    IReference
  {
    public SharedPGameObjectList ColliderList;

    public void SafeSetReferenceID(int uid) => this.ColliderList?.SafeSetReferenceID(uid);

    public BuffGiveDamageComponent.IBuffDamageTarget Copy()
    {
      BuffGiveDamageComponent.ColliderListTarget colliderListTarget = ReferencePool.Acquire<BuffGiveDamageComponent.ColliderListTarget>();
      colliderListTarget.ColliderList = this.ColliderList?.Copy();
      return (BuffGiveDamageComponent.IBuffDamageTarget) colliderListTarget;
    }

    public void Clear()
    {
      SharedPGameObjectList colliderList = this.ColliderList;
      if (colliderList == null)
        return;
      ((IReference) colliderList).Release();
    }

    public bool TryGetTargets(ref HashSet<BeUnit> targets)
    {
      List<GameObject> gameObjectList = this.ColliderList?.GetValue();
      if (LinqExtensions.IsNullOrEmpty<GameObject>((IList<GameObject>) gameObjectList))
        return false;
      if (targets == null)
        targets = IHashSetPool<BeUnit>.Get();
      foreach (GameObject gameObject in gameObjectList)
      {
        if (!((Object) gameObject == (Object) null))
        {
          HurtBox cachedComponent = GameObjectExtensions.GetCachedComponent<HurtBox>(gameObject);
          if ((bool) (Object) cachedComponent)
          {
            BeUnit beUnit = cachedComponent.TryGetOwnerBeObject()?.beUnit;
            if (beUnit != null)
              targets.Add(beUnit);
          }
        }
      }
      return true;
    }
  }

  public class ColliderTarget : 
    BuffGiveDamageComponent.IBuffDamageTarget,
    IDynamicReference,
    IDynamicCopy<BuffGiveDamageComponent.IBuffDamageTarget>,
    IReference
  {
    public SharedPGameObject Collider;

    public void SafeSetReferenceID(int uid) => this.Collider?.SafeSetReferenceID(uid);

    public BuffGiveDamageComponent.IBuffDamageTarget Copy()
    {
      BuffGiveDamageComponent.ColliderTarget colliderTarget = ReferencePool.Acquire<BuffGiveDamageComponent.ColliderTarget>();
      colliderTarget.Collider = this.Collider?.Copy();
      return (BuffGiveDamageComponent.IBuffDamageTarget) colliderTarget;
    }

    public void Clear()
    {
      SharedPGameObject collider = this.Collider;
      if (collider == null)
        return;
      ((IReference) collider).Release();
    }

    public bool TryGetTargets(ref HashSet<BeUnit> targets)
    {
      GameObject gameObject = this.Collider?.GetValue();
      if (gameObject == null)
        return false;
      if (targets == null)
        targets = IHashSetPool<BeUnit>.Get();
      HurtBox cachedComponent = GameObjectExtensions.GetCachedComponent<HurtBox>(gameObject);
      if (!(bool) (Object) cachedComponent)
        return false;
      BeUnit beUnit = cachedComponent.TryGetOwnerBeObject()?.beUnit;
      if (beUnit == null)
        return false;
      targets.Add(beUnit);
      return true;
    }

    public bool TryGetSingleHurtBox(out HurtBox hurtBox)
    {
      hurtBox = (HurtBox) null;
      GameObject gameObject = this.Collider?.GetValue();
      if ((Object) gameObject == (Object) null)
        return false;
      hurtBox = gameObject.GetComponent<HurtBox>();
      return (Object) hurtBox != (Object) null;
    }
  }
}

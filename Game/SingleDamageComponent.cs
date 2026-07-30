// Decompiled with JetBrains decompiler
// Type: SingleDamageComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using CommonInterface;
using GameFramework;
using GameFramework.Pool;
using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Game;
using Sirenix.OdinInspector;
using Sirenix.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.Battle;
using TPS.RunTime.Skill;
using TPSData;
using Unity.Profiling;
using UnityEngine;

using Utility = TPS.RunTime.Utility;

#nullable disable
public class SingleDamageComponent : EntityComponentBase
{
  public SingleDamageComponent.ISingleDamage SingleDamage;
  private static readonly ProfilerMarker s_PreparePerfMarker = new ProfilerMarker(nameof (SingleDamageComponent));

  public override void EditorInit()
  {
    this.SingleDamage = (SingleDamageComponent.ISingleDamage) ReferencePool.Acquire<SingleDamageComponent.BeUnitSingleDamage>();
    this.SingleDamage.EditorInit();
  }

  public override void OnAwake(int uid) => this.SingleDamage?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    SingleDamageComponent singleDamageComponent = ReferencePool.Acquire<SingleDamageComponent>();
    singleDamageComponent.SingleDamage = this.SingleDamage?.Copy();
    return (IComponent) singleDamageComponent;
  }

  public override void Clear()
  {
    SingleDamageComponent.ISingleDamage singleDamage = this.SingleDamage;
    if (singleDamage == null)
      return;
    ((IReference) singleDamage).Release();
  }

  public override bool OnEnter()
  {
    using (SingleDamageComponent.s_PreparePerfMarker.Auto())
      this.SingleDamage?.Invoke((EntityComponentBase) this);
    return true;
  }

  public override bool OnExit() => true;

  public interface ISingleDamage : 
    IDynamicReference,
    IDynamicCopy<SingleDamageComponent.ISingleDamage>,
    IReference
  {
    void EditorInit();

    void Invoke(EntityComponentBase entityComponent);
  }

  public abstract class SingleDamageBase : 
    SingleDamageComponent.ISingleDamage,
    IDynamicReference,
    IDynamicCopy<SingleDamageComponent.ISingleDamage>,
    IReference
  {
    public WeaponDmgType weaponDmgType;
    public SharedPElementFlagArray ElementFlagArray;
    public SharedPFloat ElementTriggerRate;
    public ISharedFloatType EntityDamageMulti2;
    public SharedPBool DontTriggerOnHit;
    public SharedPBool IsSeckill;
    public SharedPFloat CriticalRate;
    public SharedPBool PenetrateShield;
    public SharedPFloat CostHitPrice;
    public IGiveUtilFilter[] UnitFilter;
    public SharedPInt EffectID;
    public DynSharedPFixedVector3 EffectScale;
    public SharedPInt SurfaceID;
    public SharedPBool DontMergeText;
    public SharedPBool IsPlayDecalSound;
    public SharedPBool NotPlayWeaknessEffects;
    public BeUnitCampRelation BeUnitCampRelation;
    public SharedPBool startposIsEntity;
    public SharedPBool CreateAudio;
    public int StaticResID;
    public SharedPInt Index;
    public SharedPInt IndexUnitID;

    public virtual void EditorInit()
    {
      this.ElementFlagArray = SharedPElementFlagArray.Acquire();
      this.ElementTriggerRate = SharedPFloat.Acquire();
      this.DontTriggerOnHit = SharedPBool.Acquire();
      this.IsSeckill = SharedPBool.Acquire();
      this.CriticalRate = SharedPFloat.Acquire();
      this.PenetrateShield = SharedPBool.Acquire();
      this.CostHitPrice = SharedPFloat.Acquire();
      this.EffectID = SharedPInt.Acquire();
      this.SurfaceID = SharedPInt.Acquire();
      this.IsPlayDecalSound = SharedPBool.Acquire();
      this.NotPlayWeaknessEffects = SharedPBool.Acquire();
      this.CreateAudio = SharedPBool.Acquire();
      this.startposIsEntity = SharedPBool.Acquire();
    }

    public virtual void SafeSetReferenceID(int uid)
    {
      this.ElementFlagArray?.SafeSetReferenceID(uid);
      this.ElementTriggerRate?.SafeSetReferenceID(uid);
      this.EntityDamageMulti2?.SafeSetReferenceID(uid);
      this.DontTriggerOnHit?.SafeSetReferenceID(uid);
      this.IsSeckill?.SafeSetReferenceID(uid);
      this.CriticalRate?.SafeSetReferenceID(uid);
      this.PenetrateShield?.SafeSetReferenceID(uid);
      this.CostHitPrice?.SafeSetReferenceID(uid);
      IGiveUtilFilter[] unitFilter = this.UnitFilter;
      if (unitFilter != null)
        unitFilter.SafeSetReferenceID(uid);
      this.EffectID?.SafeSetReferenceID(uid);
      this.EffectScale?.SafeSetReferenceID(uid);
      this.SurfaceID?.SafeSetReferenceID(uid);
      this.IsPlayDecalSound?.SafeSetReferenceID(uid);
      this.NotPlayWeaknessEffects?.SafeSetReferenceID(uid);
      this.CreateAudio?.SafeSetReferenceID(uid);
      this.Index?.SafeSetReferenceID(uid);
      this.IndexUnitID?.SafeSetReferenceID(uid);
      this.DontMergeText?.SafeSetReferenceID(uid);
      this.startposIsEntity?.SafeSetReferenceID(uid);
    }

    public abstract SingleDamageComponent.ISingleDamage Copy();

    public virtual void Clear()
    {
      SharedPElementFlagArray elementFlagArray = this.ElementFlagArray;
      if (elementFlagArray != null)
        ((IReference) elementFlagArray).Release();
      SharedPFloat elementTriggerRate = this.ElementTriggerRate;
      if (elementTriggerRate != null)
        ((IReference) elementTriggerRate).Release();
      ISharedFloatType entityDamageMulti2 = this.EntityDamageMulti2;
      if (entityDamageMulti2 != null)
        ((IReference) entityDamageMulti2).Release();
      SharedPBool dontTriggerOnHit = this.DontTriggerOnHit;
      if (dontTriggerOnHit != null)
        ((IReference) dontTriggerOnHit).Release();
      SharedPBool isSeckill = this.IsSeckill;
      if (isSeckill != null)
        ((IReference) isSeckill).Release();
      SharedPFloat criticalRate = this.CriticalRate;
      if (criticalRate != null)
        ((IReference) criticalRate).Release();
      SharedPBool penetrateShield = this.PenetrateShield;
      if (penetrateShield != null)
        ((IReference) penetrateShield).Release();
      SharedPFloat costHitPrice = this.CostHitPrice;
      if (costHitPrice != null)
        ((IReference) costHitPrice).Release();
      IGiveUtilFilter[] unitFilter = this.UnitFilter;
      if (unitFilter != null)
        unitFilter.Release();
      SharedPInt effectId = this.EffectID;
      if (effectId != null)
        ((IReference) effectId).Release();
      DynSharedPFixedVector3 effectScale = this.EffectScale;
      if (effectScale != null)
        ((IReference) effectScale).Release();
      SharedPInt surfaceId = this.SurfaceID;
      if (surfaceId != null)
        ((IReference) surfaceId).Release();
      SharedPBool isPlayDecalSound = this.IsPlayDecalSound;
      if (isPlayDecalSound != null)
        ((IReference) isPlayDecalSound).Release();
      SharedPBool playWeaknessEffects = this.NotPlayWeaknessEffects;
      if (playWeaknessEffects != null)
        ((IReference) playWeaknessEffects).Release();
      SharedPBool createAudio = this.CreateAudio;
      if (createAudio != null)
        ((IReference) createAudio).Release();
      SharedPInt index = this.Index;
      if (index != null)
        ((IReference) index).Release();
      SharedPInt indexUnitId = this.IndexUnitID;
      if (indexUnitId != null)
        ((IReference) indexUnitId).Release();
      SharedPBool dontMergeText = this.DontMergeText;
      if (dontMergeText != null)
        ((IReference) dontMergeText).Release();
      SharedPBool startposIsEntity = this.startposIsEntity;
      if (startposIsEntity == null)
        return;
      ((IReference) startposIsEntity).Release();
    }

    private static IEnumerable GetAudioID()
    {
      ValueDropdownList<int> audioId = new ValueDropdownList<int>();
      audioId.Add(0);
      foreach (ResourceSht resourceSht in Singleton<ExcelDataLoader>.instance.GetList<ResourceSht>())
      {
        if (resourceSht.ResourceType == ResourceType.Audio)
          audioId.Add($"{resourceSht.Name}_{resourceSht.ID}", resourceSht.ID);
      }
      return (IEnumerable) audioId;
    }

    public abstract void Invoke(EntityComponentBase entityComponent);

    private bool CheckValid(BeUnit receiver)
    {
      return receiver != null && receiver.ExcelID != 0 && !receiver.Invalid();
    }

    protected void GiveDamageToUnit(
      EntityComponentBase entityComponent,
      Vector3 startPos,
      BeUnit beUnit)
    {
      if (!this.CheckValid(beUnit))
        return;
      EntityUnit mEntity = entityComponent.m_Entity;
      if (!beUnit.CheckCamp(mEntity, this.BeUnitCampRelation) || !LinqExtensions.IsNullOrEmpty<IGiveUtilFilter>((IList<IGiveUtilFilter>) this.UnitFilter) && this.UnitFilter.BeFilter(beUnit))
        return;
      DamageProcessInfo damageProcessInfo;
      if (!this.TryCreateDamageInfo(entityComponent, beUnit, out damageProcessInfo))
        damageProcessInfo?.Recycle();
      else if (!this.TryCreateHurtBoxes(startPos, beUnit, damageProcessInfo))
      {
        damageProcessInfo?.Recycle();
      }
      else
      {
        damageProcessInfo = this.InitDamageInfoByHurtBoxes(damageProcessInfo);
        damageProcessInfo = this.InitDamageInfoFlags(damageProcessInfo, mEntity);
        Singleton<DamageInfoManager>.instance.GiveDamage(damageProcessInfo);
        damageProcessInfo.Recycle();
      }
    }

    protected abstract bool TryCreateHurtBoxes(
      Vector3 startPos,
      BeUnit receiver,
      DamageProcessInfo damageInfo);

    private bool TryCreateDamageInfo(
      EntityComponentBase entityComponent,
      BeUnit receiver,
      out DamageProcessInfo damageProcessInfo)
    {
      damageProcessInfo = (DamageProcessInfo) null;
      ElementInfo elementInfo;
      if (!this.TryCreateElementInfo(entityComponent, out elementInfo))
        return false;
      EntityUnit mEntity = entityComponent.m_Entity;
      BeUnitSnapShot beUnitSnapShot1 = BeUnitSnapShot.SnapShotAndUse((BeUnit) mEntity);
      BaseUnit originalSkillOrBuff = this.TryGetOriginalSkillOrBuff(mEntity);
      float skillMult = mEntity.SkillMult;
      SharedPFloat costHitPrice = this.CostHitPrice;
      float num = costHitPrice != null ? costHitPrice.GetValue() : 0.0f;
      EntitySource source = this.CreateSource(mEntity);
      CriticalInfo criticalInfo = this.CreateCriticalInfo(mEntity);
      PerformanceInfo performanceInfo = this.CreatePerformanceInfo(entityComponent);
      BeUnitSnapShot beUnitSnapShot2 = BeUnitSnapShot.SnapShotAndUse(receiver);
      damageProcessInfo = ReferencePool.Acquire<DamageProcessInfo>();
      damageProcessInfo.Use();
      damageProcessInfo.attackerSnapShot = beUnitSnapShot1;
      damageProcessInfo.receiverSnapShot = beUnitSnapShot2;
      damageProcessInfo.directUnitID = mEntity.ExcelID;
      damageProcessInfo.originalSkillOrBuff = originalSkillOrBuff;
      damageProcessInfo.skillMult = skillMult;
      damageProcessInfo.costHitPrice = num;
      damageProcessInfo.sourceInfo = (IDamageSourceInfoBase) source;
      damageProcessInfo.elementInfo = elementInfo;
      damageProcessInfo.criticalInfo = criticalInfo;
      damageProcessInfo.performanceInfo = performanceInfo;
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

    private bool TryCreateElementInfo(
      EntityComponentBase entityComponent,
      out ElementInfo elementInfo)
    {
      elementInfo = new ElementInfo();
      float[] result = (float[]) null;
      ISharedFloatType entityDamageMulti2 = this.EntityDamageMulti2;
      int num = entityDamageMulti2 != null ? entityDamageMulti2.GetValue(ref result) : 0;
      if (num == 0)
        return false;
      ElementFlag[] elementFlagArray1 = this.ElementFlagArray?.GetValue();
      if (elementFlagArray1 == null)
      {
        if (num != 1)
          elementFlagArray1 = (ElementFlag[]) null;
        else
          elementFlagArray1 = new ElementFlag[1]
          {
            entityComponent.m_Entity.ElementFlag
          };
      }
      ElementFlag[] elementFlagArray2 = elementFlagArray1;
      if (LinqExtensions.IsNullOrEmpty<ElementFlag>((IList<ElementFlag>) elementFlagArray2))
      {
        // ISSUE: variable of a boxed type
        var ownerExcelId = (ValueType) entityComponent.OwnerExcelID;
        BeUnit originalCreator = entityComponent.m_Entity.OriginalCreator;
        // ISSUE: variable of a boxed type
        var excelId = (ValueType) (originalCreator != null ? originalCreator.ExcelID : 0);
        LogManager.LogError($"@策划：{ownerExcelId} 实体 【单体伤害】组件 填入的元素数组数量为0, 实体创建者{excelId} ");
        return false;
      }
      if (num != elementFlagArray2.Length)
      {
        object[] objArray = new object[4]
        {
          (object) entityComponent.OwnerExcelID,
          (object) num,
          (object) elementFlagArray2.Length,
          null
        };
        BeUnit originalCreator = entityComponent.m_Entity.OriginalCreator;
        objArray[3] = (object) (originalCreator != null ? originalCreator.ExcelID : 0);
        LogManager.LogError(string.Format("@策划：{0} 实体 【单体伤害】组件 伤害数量{1} 元素数量{2} 不相等, 实体创建者{3} ", objArray));
        return false;
      }
      SharedPFloat elementTriggerRate1 = this.ElementTriggerRate;
      float elementTriggerRate2 = elementTriggerRate1 != null ? elementTriggerRate1.GetValue() : 0.0f;
      elementInfo = new ElementInfo(elementTriggerRate2, elementFlagArray2.Length);
      for (int index = 0; index < elementFlagArray2.Length; ++index)
      {
        float d = result[index] * entityComponent.m_Entity.ComMult;
        if (double.IsNaN((double) d))
        {
          d = 0.0f;
          LogManager.UnitLogError((BaseUnit) entityComponent.m_Entity, "@策划 [单体伤害],伤害为NaN,请检查配置");
        }
        ElementDamageInfo elementDamageInfo = new ElementDamageInfo()
        {
          OriginDamage = d
        };
        OneElement element = new OneElement()
        {
          ElementFlag = elementFlagArray2[index],
          Damage = elementDamageInfo
        };
        elementInfo.AddElement(element);
      }
      GameFramework.Pool.ArrayPool<float>.Shared.Return(result, true);
      return true;
    }

    private CriticalInfo CreateCriticalInfo(EntityUnit entityUnit)
    {
      SharedPFloat criticalRate = this.CriticalRate;
      float num = criticalRate != null ? criticalRate.GetValue() : 0.0f;
      float attrValue = entityUnit.GetAttrValue(EntityAttr.AttrType.Crit);
      if ((double) num < 1.0 && (double) attrValue >= 1.0)
        ++num;
      return new CriticalInfo() { critRate = num };
    }

    private PerformanceInfo CreatePerformanceInfo(EntityComponentBase entityComponent)
    {
      EntityComponentBase entityComponent1 = entityComponent;
      SharedPInt effectId = this.EffectID;
      int effectID = effectId != null ? effectId.GetValue() : 0;
      FollowEffectData followEffectData = this.InitFollowEffectData(entityComponent1, effectID);
      SharedPInt surfaceId = this.SurfaceID;
      int surfaceID = surfaceId != null ? surfaceId.GetValue() : 0;
      AudioInfo audioInfo = new AudioInfo();
      audioInfo.AudioID = this.StaticResID;
      ref AudioInfo local1 = ref audioInfo;
      SharedPInt index = this.Index;
      int num1 = index != null ? index.GetValue() : -1;
      local1.Index = num1;
      ref AudioInfo local2 = ref audioInfo;
      SharedPInt indexUnitId = this.IndexUnitID;
      int num2 = indexUnitId != null ? indexUnitId.GetValue() : 0;
      local2.UnitIndex = num2;
      AudioInfo hitAudioInfo = audioInfo;
      FollowEffectData effectData = followEffectData;
      return new PerformanceInfo(surfaceID, hitAudioInfo, effectData);
    }

    private BaseUnit TryGetOriginalSkillOrBuff(EntityUnit entityUnit)
    {
      SkillUnitBase skillUnit;
      if (Singleton<ContextManager>.instance.TryGetSkillData(entityUnit, out skillUnit))
        return (BaseUnit) skillUnit;
      BuffUnit buff;
      return Singleton<ContextManager>.instance.TryGetRootBuff((BaseUnit) entityUnit, out buff) ? (BaseUnit) buff : (BaseUnit) null;
    }

    private DamageProcessInfo InitDamageInfoByHurtBoxes(DamageProcessInfo damageProcessInfo)
    {
      if (damageProcessInfo.HurtBoxes == null || ((IReadOnlyCollection<HurtBox>) damageProcessInfo.HurtBoxes).Count == 0)
        return damageProcessInfo;
      HurtBox hurtBox1 = damageProcessInfo.HurtBoxes[0];
      CampType? camp = damageProcessInfo.Attacker?.Camp;
      CampType campType = CampType.Char;
      if ((camp ?? default) == campType & camp.HasValue)
      {
        ElementInfo.ResetElement(damageProcessInfo);
        IReadOnlyList<HurtBox> hurtBoxes = damageProcessInfo.HurtBoxes;
        int count = ((IReadOnlyCollection<HurtBox>) hurtBoxes).Count;
        float num = hurtBox1.hurtDis;
        for (int index = 1; index < count; ++index)
        {
          HurtBox hurtBox2 = hurtBoxes[index];
          if (!((UnityEngine.Object) hurtBox2 == (UnityEngine.Object) null))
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

    private DamageProcessInfo InitDamageInfoFlags(
      DamageProcessInfo damageProcessInfo,
      EntityUnit entityUnit)
    {
      SharedPBool dontTriggerOnHit = this.DontTriggerOnHit;
      int num1 = dontTriggerOnHit != null ? (dontTriggerOnHit.GetValue() ? 1 : 0) : 0;
      SharedPBool isSeckill = this.IsSeckill;
      int num2 = isSeckill != null ? (isSeckill.GetValue() ? 1 : 0) : 0;
      SharedPBool penetrateShield = this.PenetrateShield;
      bool flag1 = penetrateShield != null && penetrateShield.GetValue();
      SharedPBool isPlayDecalSound = this.IsPlayDecalSound;
      bool flag2 = isPlayDecalSound != null && isPlayDecalSound.GetValue();
      SharedPBool playWeaknessEffects = this.NotPlayWeaknessEffects;
      bool flag3 = playWeaknessEffects != null && playWeaknessEffects.Value;
      SharedPBool createAudio = this.CreateAudio;
      bool flag4 = createAudio != null && createAudio.GetValue();
      SharedPBool dontMergeText = this.DontMergeText;
      bool flag5 = dontMergeText != null && dontMergeText.Value;
      if (num2 != 0)
        damageProcessInfo.AddFlag(DamageFlag.Seckill);
      if (flag1)
        damageProcessInfo.AddFlag(DamageFlag.PenetrateShield);
      if (num1 != 0)
        damageProcessInfo.AddFlag(DamageFlag.DontTriggerOnHit);
      if (flag2)
        damageProcessInfo.AddFlag(DamageFlag.PlayDecalAudio);
      if (Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
      {
        if (!flag4 && damageProcessInfo.Receiver.IsLocalPlayer())
          damageProcessInfo.AddFlag(DamageFlag.DontPlayHitAudio);
      }
      else if (!flag4)
        damageProcessInfo.AddFlag(DamageFlag.DontPlayHitAudio);
      if (flag3)
        damageProcessInfo.AddFlag(DamageFlag.DontPlayWeaknessEffects);
      if (entityUnit.HasState(StateFlag.FocusState))
        damageProcessInfo.AddFlag(DamageFlag.InFocusState);
      if (flag5)
        damageProcessInfo.AddFlag(DamagePerformanceFlag.DontMergeText);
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

    protected virtual FollowEffectData InitFollowEffectData(
      EntityComponentBase entityComponent,
      int effectID)
    {
      if (effectID == 0)
        return FollowEffectData.GetDefault();
      EntityUnit mEntity = entityComponent.m_Entity;
      Quaternion quaternion = Quaternion.LookRotation(Utility.CrossDirection());
      GameObject gameObject = mEntity.OriginalCreator?.beObject?.gameObject;
      int elementFlag = (int) mEntity.ElementFlag;
      FollowEffectData followEffectData = new FollowEffectData();
      followEffectData.OwnerExcelID = entityComponent.OwnerExcelID;
      followEffectData.Type = entityComponent.Type;
      followEffectData.Self = (BaseUnit) mEntity;
      followEffectData.Caster = mEntity.OriginalCreator;
      followEffectData.effectID = effectID;
      followEffectData.position = Vector3.zero;
      followEffectData.rotation = quaternion;
      ref FollowEffectData local = ref followEffectData;
      DynSharedPFixedVector3 effectScale = this.EffectScale;
      Vector3 vector3 = effectScale != null ? effectScale.Value : Vector3.one;
      local.scale = vector3;
      followEffectData.offsetPos = Vector3.zero;
      followEffectData.forceFollowObject = (GameObject) null;
      followEffectData.parent = gameObject;
      followEffectData.childFollow = false;
      followEffectData.followRotation = true;
      followEffectData.effectTime = 2000f;
      followEffectData.independentLife = true;
      followEffectData.buffRefreshBehaviour = BuffEffectRefreshBehaviour.不删除旧的特效_And_创建新的特效;
      return followEffectData;
    }
  }

  public class BeUnitSingleDamage : SingleDamageComponent.SingleDamageBase
  {
    public SharedPBeUnit BeUnit;
    public SharedPVector3 HitPoint;

    public override void EditorInit()
    {
      base.EditorInit();
      this.BeUnit = SharedPBeUnit.Acquire();
      this.HitPoint = SharedPVector3.Acquire();
    }

    public override void SafeSetReferenceID(int uid)
    {
      base.SafeSetReferenceID(uid);
      this.BeUnit?.SafeSetReferenceID(uid);
      this.HitPoint?.SafeSetReferenceID(uid);
    }

    public override SingleDamageComponent.ISingleDamage Copy()
    {
      SingleDamageComponent.BeUnitSingleDamage unitSingleDamage = ReferencePool.Acquire<SingleDamageComponent.BeUnitSingleDamage>();
      unitSingleDamage.ElementFlagArray = this.ElementFlagArray?.Copy();
      unitSingleDamage.ElementTriggerRate = this.ElementTriggerRate?.Copy();
      unitSingleDamage.EntityDamageMulti2 = this.EntityDamageMulti2?.Copy();
      unitSingleDamage.DontTriggerOnHit = this.DontTriggerOnHit?.Copy();
      unitSingleDamage.IsSeckill = this.IsSeckill?.Copy();
      unitSingleDamage.CriticalRate = this.CriticalRate?.Copy();
      unitSingleDamage.PenetrateShield = this.PenetrateShield?.Copy();
      unitSingleDamage.CostHitPrice = this.CostHitPrice?.Copy();
      unitSingleDamage.HitPoint = this.HitPoint?.Copy();
      IGiveUtilFilter[] unitFilter = this.UnitFilter;
      unitSingleDamage.UnitFilter = unitFilter != null ? unitFilter.Copy() : (IGiveUtilFilter[]) null;
      unitSingleDamage.EffectID = this.EffectID?.Copy();
      unitSingleDamage.EffectScale = (DynSharedPFixedVector3) this.EffectScale?.Copy();
      unitSingleDamage.SurfaceID = this.SurfaceID?.Copy();
      unitSingleDamage.DontMergeText = this.DontMergeText?.Copy();
      unitSingleDamage.IsPlayDecalSound = this.IsPlayDecalSound?.Copy();
      unitSingleDamage.NotPlayWeaknessEffects = this.NotPlayWeaknessEffects?.Copy();
      unitSingleDamage.BeUnitCampRelation = this.BeUnitCampRelation;
      unitSingleDamage.CreateAudio = this.CreateAudio?.Copy();
      unitSingleDamage.Index = this.Index?.Copy();
      unitSingleDamage.StaticResID = this.StaticResID;
      unitSingleDamage.IndexUnitID = this.IndexUnitID?.Copy();
      unitSingleDamage.BeUnit = this.BeUnit?.Copy();
      unitSingleDamage.HitPoint = this.HitPoint?.Copy();
      unitSingleDamage.weaponDmgType = this.weaponDmgType;
      unitSingleDamage.startposIsEntity = this.startposIsEntity?.Copy();
      return (SingleDamageComponent.ISingleDamage) unitSingleDamage;
    }

    public override void Clear()
    {
      base.Clear();
      SharedPBeUnit beUnit = this.BeUnit;
      if (beUnit != null)
        ((IReference) beUnit).Release();
      SharedPVector3 hitPoint = this.HitPoint;
      if (hitPoint == null)
        return;
      ((IReference) hitPoint).Release();
    }

    public override void Invoke(EntityComponentBase entityComponent)
    {
      if (entityComponent?.m_Entity == null || (UnityEngine.Object) entityComponent.m_EntityObj == (UnityEngine.Object) null)
        return;
      BeUnit beUnit = this.BeUnit?.GetValue();
      SharedPBool startposIsEntity1 = this.startposIsEntity;
      Vector3 vector3;
      if ((startposIsEntity1 != null ? (startposIsEntity1.GetValue() ? 1 : 0) : 0) == 0)
      {
        IEntityComposer entityComposer = entityComponent.m_Entity.EntityComposer;
        vector3 = entityComposer != null ? entityComposer.Position : entityComponent.m_EntityObj.transform.position;
      }
      else
        vector3 = entityComponent.m_EntityObj.transform.position;
      Vector3 startPos = vector3;
      SharedPBool startposIsEntity2 = this.startposIsEntity;
      if ((startposIsEntity2 != null ? (startposIsEntity2.GetValue() ? 1 : 0) : 0) != 0)
        startPos = entityComponent.m_EntityObj.transform.position;
      this.GiveDamageToUnit(entityComponent, startPos, beUnit);
    }

    protected override bool TryCreateHurtBoxes(
      Vector3 startPos,
      BeUnit receiver,
      DamageProcessInfo damageInfo)
    {
      HurtBox hurtBox1 = receiver.beObject.HurtBox;
      if ((UnityEngine.Object) hurtBox1 == (UnityEngine.Object) null)
        return false;
      Vector3 position = hurtBox1.transform.position;
      Vector3 vector3_1 = position - startPos;
      HurtBox hurtBox2 = hurtBox1;
      SharedPVector3 hitPoint = this.HitPoint;
      Vector3 vector3_2 = hitPoint != null ? hitPoint.GetValue() : position;
      hurtBox2.hitPoint = vector3_2;
      hurtBox1.hitNormal = vector3_1.normalized;
      hurtBox1.hurtDis = vector3_1.magnitude;
      damageInfo.InitHurtBoxList();
      damageInfo.AddHurtBox(hurtBox1);
      return true;
    }

    protected override FollowEffectData InitFollowEffectData(
      EntityComponentBase entityComponent,
      int effectID)
    {
      if (effectID == 0)
        return FollowEffectData.GetDefault();
      EntityUnit mEntity = entityComponent.m_Entity;
      Quaternion quaternion = Quaternion.LookRotation(Utility.CrossDirection());
      GameObject gameObject = mEntity.OriginalCreator?.beObject?.gameObject;
      int elementFlag = (int) mEntity.ElementFlag;
      FollowEffectData followEffectData = new FollowEffectData();
      followEffectData.OwnerExcelID = entityComponent.OwnerExcelID;
      followEffectData.Type = entityComponent.Type;
      followEffectData.Self = (BaseUnit) mEntity;
      followEffectData.Caster = mEntity.OriginalCreator;
      followEffectData.effectID = effectID;
      followEffectData.position = Vector3.zero;
      followEffectData.rotation = quaternion;
      ref FollowEffectData local = ref followEffectData;
      DynSharedPFixedVector3 effectScale = this.EffectScale;
      Vector3 vector3 = effectScale != null ? effectScale.Value : Vector3.one;
      local.scale = vector3;
      followEffectData.offsetPos = Vector3.zero;
      followEffectData.forceFollowObject = (GameObject) null;
      followEffectData.parent = gameObject;
      followEffectData.childFollow = false;
      followEffectData.followRotation = true;
      followEffectData.effectTime = 2000f;
      followEffectData.independentLife = true;
      followEffectData.buffRefreshBehaviour = BuffEffectRefreshBehaviour.不删除旧的特效_And_创建新的特效;
      return followEffectData;
    }
  }

  public class BeUnitSingleDamageOnce : SingleDamageComponent.BeUnitSingleDamage
  {
    public override void Invoke(EntityComponentBase entityComponent)
    {
      if (entityComponent?.m_Entity == null || (UnityEngine.Object) entityComponent.m_EntityObj == (UnityEngine.Object) null)
        return;
      BeUnit beUnit = this.BeUnit?.GetValue();
      if (beUnit == null || entityComponent.m_Entity.DamagedUnitHashSet.Contains(beUnit.UID))
        return;
      base.Invoke(entityComponent);
      entityComponent.m_Entity.DamagedUnitHashSet.Add(beUnit.UID);
    }

    public override SingleDamageComponent.ISingleDamage Copy()
    {
      SingleDamageComponent.BeUnitSingleDamageOnce singleDamageOnce = ReferencePool.Acquire<SingleDamageComponent.BeUnitSingleDamageOnce>();
      singleDamageOnce.ElementFlagArray = this.ElementFlagArray?.Copy();
      singleDamageOnce.ElementTriggerRate = this.ElementTriggerRate?.Copy();
      singleDamageOnce.EntityDamageMulti2 = this.EntityDamageMulti2?.Copy();
      singleDamageOnce.DontTriggerOnHit = this.DontTriggerOnHit?.Copy();
      singleDamageOnce.IsSeckill = this.IsSeckill?.Copy();
      singleDamageOnce.CriticalRate = this.CriticalRate?.Copy();
      singleDamageOnce.PenetrateShield = this.PenetrateShield?.Copy();
      singleDamageOnce.CostHitPrice = this.CostHitPrice?.Copy();
      singleDamageOnce.HitPoint = this.HitPoint?.Copy();
      IGiveUtilFilter[] unitFilter = this.UnitFilter;
      singleDamageOnce.UnitFilter = unitFilter != null ? unitFilter.Copy() : (IGiveUtilFilter[]) null;
      singleDamageOnce.EffectID = this.EffectID?.Copy();
      singleDamageOnce.EffectScale = (DynSharedPFixedVector3) this.EffectScale?.Copy();
      singleDamageOnce.SurfaceID = this.SurfaceID?.Copy();
      singleDamageOnce.DontMergeText = this.DontMergeText?.Copy();
      singleDamageOnce.IsPlayDecalSound = this.IsPlayDecalSound?.Copy();
      singleDamageOnce.NotPlayWeaknessEffects = this.NotPlayWeaknessEffects?.Copy();
      singleDamageOnce.BeUnitCampRelation = this.BeUnitCampRelation;
      singleDamageOnce.CreateAudio = this.CreateAudio?.Copy();
      singleDamageOnce.Index = this.Index?.Copy();
      singleDamageOnce.StaticResID = this.StaticResID;
      singleDamageOnce.IndexUnitID = this.IndexUnitID?.Copy();
      singleDamageOnce.BeUnit = this.BeUnit?.Copy();
      singleDamageOnce.HitPoint = this.HitPoint?.Copy();
      singleDamageOnce.weaponDmgType = this.weaponDmgType;
      singleDamageOnce.startposIsEntity = this.startposIsEntity?.Copy();
      return (SingleDamageComponent.ISingleDamage) singleDamageOnce;
    }
  }

  public class BeUnitListSingleDamage : SingleDamageComponent.SingleDamageBase
  {
    public SharedPBeUnitList BeUnitList;

    public override void EditorInit()
    {
      base.EditorInit();
      this.BeUnitList = SharedPBeUnitList.Acquire();
    }

    public override void SafeSetReferenceID(int uid)
    {
      base.SafeSetReferenceID(uid);
      this.BeUnitList?.SafeSetReferenceID(uid);
    }

    public override SingleDamageComponent.ISingleDamage Copy()
    {
      SingleDamageComponent.BeUnitListSingleDamage listSingleDamage = ReferencePool.Acquire<SingleDamageComponent.BeUnitListSingleDamage>();
      listSingleDamage.ElementFlagArray = this.ElementFlagArray?.Copy();
      listSingleDamage.ElementTriggerRate = this.ElementTriggerRate?.Copy();
      listSingleDamage.EntityDamageMulti2 = this.EntityDamageMulti2?.Copy();
      listSingleDamage.DontTriggerOnHit = this.DontTriggerOnHit?.Copy();
      listSingleDamage.IsSeckill = this.IsSeckill?.Copy();
      listSingleDamage.CriticalRate = this.CriticalRate?.Copy();
      listSingleDamage.PenetrateShield = this.PenetrateShield?.Copy();
      listSingleDamage.CostHitPrice = this.CostHitPrice?.Copy();
      IGiveUtilFilter[] unitFilter = this.UnitFilter;
      listSingleDamage.UnitFilter = unitFilter != null ? unitFilter.Copy() : (IGiveUtilFilter[]) null;
      listSingleDamage.EffectID = this.EffectID?.Copy();
      listSingleDamage.EffectScale = (DynSharedPFixedVector3) this.EffectScale?.Copy();
      listSingleDamage.SurfaceID = this.SurfaceID?.Copy();
      listSingleDamage.DontMergeText = this.DontMergeText?.Copy();
      listSingleDamage.IsPlayDecalSound = this.IsPlayDecalSound?.Copy();
      listSingleDamage.NotPlayWeaknessEffects = this.NotPlayWeaknessEffects?.Copy();
      listSingleDamage.BeUnitCampRelation = this.BeUnitCampRelation;
      listSingleDamage.CreateAudio = this.CreateAudio?.Copy();
      listSingleDamage.Index = this.Index?.Copy();
      listSingleDamage.StaticResID = this.StaticResID;
      listSingleDamage.IndexUnitID = this.IndexUnitID?.Copy();
      listSingleDamage.BeUnitList = this.BeUnitList?.Copy();
      listSingleDamage.weaponDmgType = this.weaponDmgType;
      listSingleDamage.startposIsEntity = this.startposIsEntity?.Copy();
      return (SingleDamageComponent.ISingleDamage) listSingleDamage;
    }

    public override void Clear()
    {
      base.Clear();
      SharedPBeUnitList beUnitList = this.BeUnitList;
      if (beUnitList == null)
        return;
      ((IReference) beUnitList).Release();
    }

    public override void Invoke(EntityComponentBase entityComponent)
    {
      if (entityComponent?.m_Entity == null || (UnityEngine.Object) entityComponent.m_EntityObj == (UnityEngine.Object) null)
        return;
      List<BeUnit> beUnitList = this.BeUnitList?.GetValue();
      if (beUnitList == null)
        return;
      SharedPBool startposIsEntity = this.startposIsEntity;
      Vector3 vector3;
      if ((startposIsEntity != null ? (startposIsEntity.GetValue() ? 1 : 0) : 0) == 0)
      {
        IEntityComposer entityComposer = entityComponent.m_Entity.EntityComposer;
        vector3 = entityComposer != null ? entityComposer.Position : entityComponent.m_EntityObj.transform.position;
      }
      else
        vector3 = entityComponent.m_EntityObj.transform.position;
      Vector3 startPos = vector3;
      foreach (BeUnit beUnit in beUnitList)
        this.GiveDamageToUnit(entityComponent, startPos, beUnit);
    }

    protected override bool TryCreateHurtBoxes(
      Vector3 startPos,
      BeUnit receiver,
      DamageProcessInfo damageInfo)
    {
      HurtBox hurtBox = receiver.beObject.HurtBox;
      if ((UnityEngine.Object) hurtBox == (UnityEngine.Object) null)
        return false;
      Vector3 position = hurtBox.transform.position;
      Vector3 vector3 = position - startPos;
      hurtBox.hitPoint = position;
      hurtBox.hitNormal = vector3.normalized;
      hurtBox.hurtDis = vector3.magnitude;
      damageInfo.InitHurtBoxList();
      damageInfo.AddHurtBox(hurtBox);
      return true;
    }
  }

  public class ColliderSingleDamage : SingleDamageComponent.SingleDamageBase
  {
    public SharedPGameObject Collider;
    public SharedPVector3 HitPoint;
    private HurtBox _hurtBox;
    private static int layerMask = 1 << LayerManager.Wall | 1 << LayerManager.MovingPlatform | 1 << LayerManager.InteractiveObject;

    public override void EditorInit()
    {
      base.EditorInit();
      this.Collider = SharedPGameObject.Acquire();
      this.HitPoint = SharedPVector3.Acquire();
    }

    public override void SafeSetReferenceID(int uid)
    {
      base.SafeSetReferenceID(uid);
      this.Collider?.SafeSetReferenceID(uid);
      this.HitPoint?.SafeSetReferenceID(uid);
    }

    public override SingleDamageComponent.ISingleDamage Copy()
    {
      SingleDamageComponent.ColliderSingleDamage colliderSingleDamage = ReferencePool.Acquire<SingleDamageComponent.ColliderSingleDamage>();
      colliderSingleDamage.ElementFlagArray = this.ElementFlagArray?.Copy();
      colliderSingleDamage.ElementTriggerRate = this.ElementTriggerRate?.Copy();
      colliderSingleDamage.EntityDamageMulti2 = this.EntityDamageMulti2?.Copy();
      colliderSingleDamage.DontTriggerOnHit = this.DontTriggerOnHit?.Copy();
      colliderSingleDamage.IsSeckill = this.IsSeckill?.Copy();
      colliderSingleDamage.CriticalRate = this.CriticalRate?.Copy();
      colliderSingleDamage.PenetrateShield = this.PenetrateShield?.Copy();
      colliderSingleDamage.CostHitPrice = this.CostHitPrice?.Copy();
      colliderSingleDamage.HitPoint = this.HitPoint?.Copy();
      IGiveUtilFilter[] unitFilter = this.UnitFilter;
      colliderSingleDamage.UnitFilter = unitFilter != null ? unitFilter.Copy() : (IGiveUtilFilter[]) null;
      colliderSingleDamage.EffectID = this.EffectID?.Copy();
      colliderSingleDamage.EffectScale = (DynSharedPFixedVector3) this.EffectScale?.Copy();
      colliderSingleDamage.SurfaceID = this.SurfaceID?.Copy();
      colliderSingleDamage.DontMergeText = this.DontMergeText?.Copy();
      colliderSingleDamage.IsPlayDecalSound = this.IsPlayDecalSound?.Copy();
      colliderSingleDamage.NotPlayWeaknessEffects = this.NotPlayWeaknessEffects?.Copy();
      colliderSingleDamage.BeUnitCampRelation = this.BeUnitCampRelation;
      colliderSingleDamage.CreateAudio = this.CreateAudio?.Copy();
      colliderSingleDamage.Index = this.Index?.Copy();
      colliderSingleDamage.StaticResID = this.StaticResID;
      colliderSingleDamage.IndexUnitID = this.IndexUnitID?.Copy();
      colliderSingleDamage.Collider = this.Collider?.Copy();
      colliderSingleDamage.HitPoint = this.HitPoint?.Copy();
      colliderSingleDamage.weaponDmgType = this.weaponDmgType;
      colliderSingleDamage.startposIsEntity = this.startposIsEntity?.Copy();
      return (SingleDamageComponent.ISingleDamage) colliderSingleDamage;
    }

    public override void Clear()
    {
      base.Clear();
      SharedPGameObject collider = this.Collider;
      if (collider != null)
        ((IReference) collider).Release();
      SharedPVector3 hitPoint = this.HitPoint;
      if (hitPoint != null)
        ((IReference) hitPoint).Release();
      this._hurtBox = (HurtBox) null;
    }

    public override void Invoke(EntityComponentBase entityComponent)
    {
      if (entityComponent?.m_Entity == null || (UnityEngine.Object) entityComponent.m_EntityObj == (UnityEngine.Object) null)
        return;
      GameObject collider = this.Collider?.GetValue();
      if ((UnityEngine.Object) collider == (UnityEngine.Object) null)
        return;
      this._hurtBox = GameObjectExtensions.GetCachedComponent<HurtBox>(collider);
      SharedPBool startposIsEntity = this.startposIsEntity;
      Vector3 vector3;
      if ((startposIsEntity != null ? (startposIsEntity.GetValue() ? 1 : 0) : 0) == 0)
      {
        IEntityComposer entityComposer = entityComponent.m_Entity.EntityComposer;
        vector3 = entityComposer != null ? entityComposer.Position : entityComponent.m_EntityObj.transform.position;
      }
      else
        vector3 = entityComponent.m_EntityObj.transform.position;
      Vector3 startPos = vector3;
      if ((bool) (UnityEngine.Object) this._hurtBox)
      {
        BeUnit beUnit = this._hurtBox.TryGetOwnerBeObject()?.beUnit;
        this.GiveDamageToUnit(entityComponent, startPos, beUnit);
      }
      else
        this.OnHitEnv(collider, startPos, entityComponent);
    }

    protected override bool TryCreateHurtBoxes(
      Vector3 startPos,
      BeUnit receiver,
      DamageProcessInfo damageInfo)
    {
      if ((UnityEngine.Object) this._hurtBox == (UnityEngine.Object) null)
        return false;
      Vector3 position = this._hurtBox.transform.position;
      Vector3 vector3_1 = position - startPos;
      HurtBox hurtBox = this._hurtBox;
      SharedPVector3 hitPoint = this.HitPoint;
      Vector3 vector3_2 = hitPoint != null ? hitPoint.GetValue() : position;
      hurtBox.hitPoint = vector3_2;
      this._hurtBox.hitNormal = vector3_1.normalized;
      this._hurtBox.hurtDis = vector3_1.magnitude;
      damageInfo.InitHurtBoxList();
      damageInfo.AddHurtBox(this._hurtBox);
      return true;
    }

    private void OnHitEnv(
      GameObject collider,
      Vector3 startPos,
      EntityComponentBase entityComponent)
    {
      SharedPVector3 hitPoint = this.HitPoint;
      Vector3 direction = (hitPoint != null ? hitPoint.Value : collider.transform.position) - startPos;
      RaycastHit hitInfo;
      if (!Physics.Raycast(startPos, direction, out hitInfo, 100f, SingleDamageComponent.ColliderSingleDamage.layerMask))
        return;
      SharedPInt effectId = this.EffectID;
      int num = effectId != null ? effectId.GetValue() : 0;
      FollowEffectData followEffectData = new FollowEffectData();
      followEffectData.effectID = num;
      followEffectData.position = hitInfo.point;
      followEffectData.rotation = Quaternion.LookRotation(hitInfo.normal);
      ref FollowEffectData local = ref followEffectData;
      DynSharedPFixedVector3 effectScale = this.EffectScale;
      Vector3 vector3 = effectScale != null ? effectScale.Value : Vector3.one;
      local.scale = vector3;
      followEffectData.forceFollowObject = collider;
      followEffectData.Caster = entityComponent.m_Entity.OriginalCreator;
      FollowEffectData effectData = followEffectData;
      DamageProcessInfo damageInfo = ReferencePool.Acquire<DamageProcessInfo>();
      damageInfo.sourceInfo = (IDamageSourceInfoBase) new EntitySource(entityComponent.m_Entity);
      DamageProcessInfo damageProcessInfo = damageInfo;
      SharedPInt surfaceId = this.SurfaceID;
      PerformanceInfo performanceInfo = new PerformanceInfo(surfaceId != null ? surfaceId.GetValue() : 0, effectData);
      damageProcessInfo.performanceInfo = performanceInfo;
      damageInfo.AddFlag(DamagePerformanceFlag.EnvHitEffect | DamagePerformanceFlag.EnvHitDecal);
      SharedPBool isPlayDecalSound = this.IsPlayDecalSound;
      if ((isPlayDecalSound != null ? (isPlayDecalSound.GetValue() ? 1 : 0) : 0) != 0)
        damageInfo.AddFlag(DamageFlag.PlayDecalAudio);
      Singleton<DamagePerformanceManager>.instance.Add(damageInfo);
    }

    protected override FollowEffectData InitFollowEffectData(
      EntityComponentBase entityComponent,
      int effectID)
    {
      if (effectID == 0)
        return FollowEffectData.GetDefault();
      EntityUnit mEntity = entityComponent.m_Entity;
      Quaternion quaternion = Quaternion.LookRotation(Utility.CrossDirection());
      GameObject gameObject = mEntity.OriginalCreator?.beObject?.gameObject;
      FollowEffectData followEffectData = new FollowEffectData();
      followEffectData.OwnerExcelID = entityComponent.OwnerExcelID;
      followEffectData.Type = entityComponent.Type;
      followEffectData.Self = (BaseUnit) mEntity;
      followEffectData.Caster = mEntity.OriginalCreator;
      followEffectData.effectID = effectID;
      followEffectData.position = Vector3.zero;
      followEffectData.rotation = quaternion;
      ref FollowEffectData local = ref followEffectData;
      DynSharedPFixedVector3 effectScale = this.EffectScale;
      Vector3 vector3 = effectScale != null ? effectScale.Value : Vector3.one;
      local.scale = vector3;
      followEffectData.offsetPos = Vector3.zero;
      followEffectData.forceFollowObject = (GameObject) null;
      followEffectData.parent = gameObject;
      followEffectData.childFollow = false;
      followEffectData.followRotation = true;
      followEffectData.effectTime = 2000f;
      followEffectData.independentLife = true;
      followEffectData.buffRefreshBehaviour = BuffEffectRefreshBehaviour.不删除旧的特效_And_创建新的特效;
      return followEffectData;
    }
  }

  public class ColliderListSingleDamage : SingleDamageComponent.SingleDamageBase
  {
    public SharedPGameObjectList ColliderList;
    private HurtBox _hurtBox;

    public override void EditorInit()
    {
      base.EditorInit();
      this.ColliderList = SharedPGameObjectList.Acquire();
    }

    public override void SafeSetReferenceID(int uid)
    {
      base.SafeSetReferenceID(uid);
      this.ColliderList?.SafeSetReferenceID(uid);
    }

    public override SingleDamageComponent.ISingleDamage Copy()
    {
      SingleDamageComponent.ColliderListSingleDamage listSingleDamage = ReferencePool.Acquire<SingleDamageComponent.ColliderListSingleDamage>();
      listSingleDamage.ElementFlagArray = this.ElementFlagArray?.Copy();
      listSingleDamage.ElementTriggerRate = this.ElementTriggerRate?.Copy();
      listSingleDamage.EntityDamageMulti2 = this.EntityDamageMulti2?.Copy();
      listSingleDamage.DontTriggerOnHit = this.DontTriggerOnHit?.Copy();
      listSingleDamage.IsSeckill = this.IsSeckill?.Copy();
      listSingleDamage.CriticalRate = this.CriticalRate?.Copy();
      listSingleDamage.PenetrateShield = this.PenetrateShield?.Copy();
      listSingleDamage.CostHitPrice = this.CostHitPrice?.Copy();
      IGiveUtilFilter[] unitFilter = this.UnitFilter;
      listSingleDamage.UnitFilter = unitFilter != null ? unitFilter.Copy() : (IGiveUtilFilter[]) null;
      listSingleDamage.EffectID = this.EffectID?.Copy();
      listSingleDamage.EffectScale = (DynSharedPFixedVector3) this.EffectScale?.Copy();
      listSingleDamage.SurfaceID = this.SurfaceID?.Copy();
      listSingleDamage.DontMergeText = this.DontMergeText?.Copy();
      listSingleDamage.IsPlayDecalSound = this.IsPlayDecalSound?.Copy();
      listSingleDamage.NotPlayWeaknessEffects = this.NotPlayWeaknessEffects?.Copy();
      listSingleDamage.BeUnitCampRelation = this.BeUnitCampRelation;
      listSingleDamage.CreateAudio = this.CreateAudio?.Copy();
      listSingleDamage.Index = this.Index?.Copy();
      listSingleDamage.StaticResID = this.StaticResID;
      listSingleDamage.IndexUnitID = this.IndexUnitID?.Copy();
      listSingleDamage.ColliderList = this.ColliderList?.Copy();
      listSingleDamage.weaponDmgType = this.weaponDmgType;
      listSingleDamage.startposIsEntity = this.startposIsEntity?.Copy();
      return (SingleDamageComponent.ISingleDamage) listSingleDamage;
    }

    public override void Clear()
    {
      base.Clear();
      SharedPGameObjectList colliderList = this.ColliderList;
      if (colliderList != null)
        ((IReference) colliderList).Release();
      this._hurtBox = (HurtBox) null;
    }

    public override void Invoke(EntityComponentBase entityComponent)
    {
      if (entityComponent?.m_Entity == null || (UnityEngine.Object) entityComponent.m_EntityObj == (UnityEngine.Object) null)
        return;
      List<GameObject> gameObjectList = this.ColliderList?.GetValue();
      if (LinqExtensions.IsNullOrEmpty<GameObject>((IList<GameObject>) gameObjectList))
        return;
      SharedPBool startposIsEntity = this.startposIsEntity;
      Vector3 vector3_1;
      if ((startposIsEntity != null ? (startposIsEntity.GetValue() ? 1 : 0) : 0) == 0)
      {
        IEntityComposer entityComposer = entityComponent.m_Entity.EntityComposer;
        vector3_1 = entityComposer != null ? entityComposer.Position : entityComponent.m_EntityObj.transform.position;
      }
      else
        vector3_1 = entityComponent.m_EntityObj.transform.position;
      Vector3 vector3_2 = vector3_1;
      foreach (GameObject gameObject in gameObjectList)
      {
        this._hurtBox = GameObjectExtensions.GetCachedComponent<HurtBox>(gameObject);
        if ((bool) (UnityEngine.Object) this._hurtBox)
        {
          BeUnit beUnit = this._hurtBox.TryGetOwnerBeObject()?.beUnit;
          this.GiveDamageToUnit(entityComponent, vector3_2, beUnit);
        }
        else
        {
          Vector3 direction = gameObject.transform.position - vector3_2;
          RaycastHit hitInfo;
          if (Physics.Raycast(vector3_2, direction, out hitInfo, 100f, 1 << LayerManager.Wall | 1 << LayerManager.MovingPlatform | 1 << LayerManager.InteractiveObject))
          {
            SharedPInt effectId = this.EffectID;
            int num = effectId != null ? effectId.GetValue() : 0;
            FollowEffectData followEffectData = new FollowEffectData();
            followEffectData.effectID = num;
            followEffectData.position = hitInfo.point;
            followEffectData.rotation = Quaternion.LookRotation(hitInfo.normal);
            ref FollowEffectData local = ref followEffectData;
            DynSharedPFixedVector3 effectScale = this.EffectScale;
            Vector3 vector3_3 = effectScale != null ? effectScale.Value : Vector3.one;
            local.scale = vector3_3;
            followEffectData.forceFollowObject = gameObject;
            followEffectData.Caster = entityComponent.m_Entity.OriginalCreator;
            FollowEffectData effectData = followEffectData;
            DamageProcessInfo damageInfo = ReferencePool.Acquire<DamageProcessInfo>();
            damageInfo.sourceInfo = (IDamageSourceInfoBase) new EntitySource(entityComponent.m_Entity);
            DamageProcessInfo damageProcessInfo = damageInfo;
            SharedPInt surfaceId = this.SurfaceID;
            PerformanceInfo performanceInfo = new PerformanceInfo(surfaceId != null ? surfaceId.GetValue() : 0, effectData);
            damageProcessInfo.performanceInfo = performanceInfo;
            damageInfo.AddFlag(DamagePerformanceFlag.EnvHitEffect | DamagePerformanceFlag.EnvHitDecal);
            SharedPBool isPlayDecalSound = this.IsPlayDecalSound;
            if ((isPlayDecalSound != null ? (isPlayDecalSound.GetValue() ? 1 : 0) : 0) != 0)
              damageInfo.AddFlag(DamageFlag.PlayDecalAudio);
            Singleton<DamagePerformanceManager>.instance.Add(damageInfo);
          }
        }
      }
    }

    protected override bool TryCreateHurtBoxes(
      Vector3 startPos,
      BeUnit receiver,
      DamageProcessInfo damageInfo)
    {
      if ((UnityEngine.Object) this._hurtBox == (UnityEngine.Object) null)
        return false;
      Vector3 position = this._hurtBox.transform.position;
      Vector3 vector3 = position - startPos;
      this._hurtBox.hitPoint = position;
      this._hurtBox.hitNormal = vector3.normalized;
      this._hurtBox.hurtDis = vector3.magnitude;
      damageInfo.InitHurtBoxList();
      damageInfo.AddHurtBox(this._hurtBox);
      return true;
    }
  }
}

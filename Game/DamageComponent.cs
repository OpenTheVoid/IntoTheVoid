// Decompiled with JetBrains decompiler
// Type: DamageComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CommonInterface;
using GameFramework;
using GameFramework.Pool;
using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Game;
using Opsive.UltimateCharacterController.Utility;
using Sirenix.OdinInspector;
using Sirenix.Utilities;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TPS.RunTime;
using TPS.RunTime.Battle;
using TPS.RunTime.GameEvent;
using TPS.RunTime.Skill;
using TPSData;
using Unity.Mathematics;
using Unity.Profiling;
using UnityEngine;

#nullable disable
public class DamageComponent : EntityComponentBase
{
  public EffectLevel Level;
  public WeaponDmgType weaponDmgType;
  public SharedPBool DamageNotDefaultChest;
  public CollisionType collisionType;
  public SharedPInt m_MaxCollisionCount;
  public SharedPElementFlagArray ElementFlagArray;
  public SharedPFloat ElementTriggerRate;
  public ISharedFloatType EntityDamageMulti2;
  public SharedPBool dontTriggerOnHit;
  public SharedPFloat CriticalRate;
  public SharedPBool PenetrateShield;
  public SharedPFloat costHitPrice;
  public SharedPInt effectID;
  public DynSharedPFixedVector3 effectScale;
  public SharedPInt surfaceID;
  public SharedPBool isPlayDecalSound;
  public SharedPBool isPlaySceneDecalSound;
  public SharedPBool isPlayAOESound;
  public BeUnitCampRelation Camp;
  public MyLayerMask m_ImpactLayers;
  public SharedPBool m_IsBlockDamage;
  public MyLayerMask m_BlockLayers;
  public SharedPBeUnitList R_DamageTarget;
  public SharedPBeUnitList R_EntityTarget;
  public SharedPGameObjectList R_GameobjectList;
  public SharedPBool CreateAudio;
  public int StaticResID;
  public SharedPInt Index;
  public SharedPInt IndexUnitID;
  private static readonly ProfilerMarker s_PreparePerfMarker = new ProfilerMarker(nameof (DamageComponent));
  private static readonly int s_WallMovingInteractiveLayerMask = 1 << LayerManager.Wall | 1 << LayerManager.MovingPlatform | 1 << LayerManager.InteractiveObject;
  private HashSet<Collider> colliderList;
  private static int layer = 1 << LayerManager.Wall | 1 << LayerManager.MovingPlatform | 1 << LayerManager.InteractiveObject;

  public override void EditorInit()
  {
    this.m_IsBlockDamage = SharedPBool.Acquire();
    this.R_DamageTarget = SharedPBeUnitList.Acquire();
    this.dontTriggerOnHit = SharedPBool.Acquire();
    this.costHitPrice = SharedPFloat.Acquire();
    this.R_EntityTarget = SharedPBeUnitList.Acquire();
    this.CriticalRate = SharedPFloat.Acquire();
    this.PenetrateShield = SharedPBool.Acquire();
    this.effectID = SharedPInt.Acquire();
    this.isPlayAOESound = SharedPBool.Acquire();
    this.surfaceID = SharedPInt.Acquire();
    this.isPlayDecalSound = SharedPBool.Acquire();
    this.CreateAudio = SharedPBool.Acquire();
    this.R_GameobjectList = SharedPGameObjectList.Acquire();
    this.DamageNotDefaultChest = SharedPBool.Acquire();
    this.collisionType.EditorInit();
    this.effectScale = DynSharedPFixedVector3.Acquire();
    this.effectScale.EditorInit();
    this.ElementFlagArray = SharedPElementFlagArray.Acquire();
    this.ElementTriggerRate = SharedPFloat.Acquire();
    this.isPlaySceneDecalSound = SharedPBool.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.isPlaySceneDecalSound?.SafeSetReferenceID(uid);
    this.m_IsBlockDamage?.SafeSetReferenceID(uid);
    this.collisionType.SafeSetReferenceID(uid);
    this.m_MaxCollisionCount?.SafeSetReferenceID(uid);
    this.dontTriggerOnHit?.SafeSetReferenceID(uid);
    this.costHitPrice?.SafeSetReferenceID(uid);
    this.R_DamageTarget?.SafeSetReferenceID(uid);
    this.R_EntityTarget?.SafeSetReferenceID(uid);
    this.CriticalRate?.SafeSetReferenceID(uid);
    this.PenetrateShield?.SafeSetReferenceID(uid);
    this.effectID?.SafeSetReferenceID(uid);
    this.effectScale?.SafeSetReferenceID(uid);
    this.isPlayAOESound?.SafeSetReferenceID(uid);
    this.surfaceID?.SafeSetReferenceID(uid);
    this.isPlayDecalSound?.SafeSetReferenceID(uid);
    this.R_GameobjectList?.SafeSetReferenceID(uid);
    this.Index?.SafeSetReferenceID(uid);
    this.ElementFlagArray?.SafeSetReferenceID(uid);
    this.ElementTriggerRate?.SafeSetReferenceID(uid);
    this.EntityDamageMulti2?.SafeSetReferenceID(uid);
    this.IndexUnitID?.SafeSetReferenceID(uid);
    this.DamageNotDefaultChest?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    DamageComponent damageComponent = ReferencePool.Acquire<DamageComponent>();
    damageComponent.collisionType = this.collisionType.Copy();
    damageComponent.isPlaySceneDecalSound = this.isPlaySceneDecalSound?.Copy();
    damageComponent.m_ImpactLayers = this.m_ImpactLayers;
    damageComponent.Camp = this.Camp;
    damageComponent.weaponDmgType = this.weaponDmgType;
    damageComponent.m_IsBlockDamage = this.m_IsBlockDamage?.Copy();
    damageComponent.m_BlockLayers = this.m_BlockLayers;
    damageComponent.m_MaxCollisionCount = this.m_MaxCollisionCount?.Copy();
    damageComponent.R_DamageTarget = this.R_DamageTarget?.Copy();
    damageComponent.dontTriggerOnHit = this.dontTriggerOnHit?.Copy();
    damageComponent.costHitPrice = this.costHitPrice?.Copy();
    damageComponent.R_EntityTarget = this.R_EntityTarget?.Copy();
    damageComponent.CriticalRate = this.CriticalRate?.Copy();
    damageComponent.PenetrateShield = this.PenetrateShield?.Copy();
    damageComponent.effectID = this.effectID?.Copy();
    damageComponent.effectScale = (DynSharedPFixedVector3) this.effectScale?.Copy();
    damageComponent.isPlayAOESound = this.isPlayAOESound?.Copy();
    damageComponent.surfaceID = this.surfaceID?.Copy();
    damageComponent.isPlayDecalSound = this.isPlayDecalSound?.Copy();
    damageComponent.CreateAudio = this.CreateAudio?.Copy();
    damageComponent.R_GameobjectList = this.R_GameobjectList?.Copy();
    damageComponent.StaticResID = this.StaticResID;
    damageComponent.Index = this.Index?.Copy();
    damageComponent.ElementFlagArray = this.ElementFlagArray?.Copy();
    damageComponent.ElementTriggerRate = this.ElementTriggerRate?.Copy();
    damageComponent.EntityDamageMulti2 = this.EntityDamageMulti2?.Copy();
    damageComponent.IndexUnitID = this.IndexUnitID?.Copy();
    damageComponent.DamageNotDefaultChest = this.DamageNotDefaultChest?.Copy();
    damageComponent.Level = this.Level;
    return (IComponent) damageComponent;
  }

  public override void Clear()
  {
    SharedPBool playSceneDecalSound = this.isPlaySceneDecalSound;
    if (playSceneDecalSound != null)
      ((IReference) playSceneDecalSound).Release();
    this.collisionType.Release();
    SharedPBool isBlockDamage = this.m_IsBlockDamage;
    if (isBlockDamage != null)
      ((IReference) isBlockDamage).Release();
    SharedPInt maxCollisionCount = this.m_MaxCollisionCount;
    if (maxCollisionCount != null)
      ((IReference) maxCollisionCount).Release();
    SharedPBool dontTriggerOnHit = this.dontTriggerOnHit;
    if (dontTriggerOnHit != null)
      ((IReference) dontTriggerOnHit).Release();
    SharedPFloat costHitPrice = this.costHitPrice;
    if (costHitPrice != null)
      ((IReference) costHitPrice).Release();
    SharedPBeUnitList rDamageTarget = this.R_DamageTarget;
    if (rDamageTarget != null)
      ((IReference) rDamageTarget).Release();
    SharedPBeUnitList rEntityTarget = this.R_EntityTarget;
    if (rEntityTarget != null)
      ((IReference) rEntityTarget).Release();
    SharedPFloat criticalRate = this.CriticalRate;
    if (criticalRate != null)
      ((IReference) criticalRate).Release();
    SharedPBool penetrateShield = this.PenetrateShield;
    if (penetrateShield != null)
      ((IReference) penetrateShield).Release();
    SharedPInt effectId = this.effectID;
    if (effectId != null)
      ((IReference) effectId).Release();
    DynSharedPFixedVector3 effectScale = this.effectScale;
    if (effectScale != null)
      ((IReference) effectScale).Release();
    SharedPBool isPlayAoeSound = this.isPlayAOESound;
    if (isPlayAoeSound != null)
      ((IReference) isPlayAoeSound).Release();
    SharedPInt surfaceId = this.surfaceID;
    if (surfaceId != null)
      ((IReference) surfaceId).Release();
    SharedPBool isPlayDecalSound = this.isPlayDecalSound;
    if (isPlayDecalSound != null)
      ((IReference) isPlayDecalSound).Release();
    SharedPBool createAudio = this.CreateAudio;
    if (createAudio != null)
      ((IReference) createAudio).Release();
    SharedPGameObjectList rGameobjectList = this.R_GameobjectList;
    if (rGameobjectList != null)
      ((IReference) rGameobjectList).Release();
    SharedPInt index = this.Index;
    if (index != null)
      ((IReference) index).Release();
    SharedPInt indexUnitId = this.IndexUnitID;
    if (indexUnitId != null)
      ((IReference) indexUnitId).Release();
    SharedPElementFlagArray elementFlagArray = this.ElementFlagArray;
    if (elementFlagArray != null)
      ((IReference) elementFlagArray).Release();
    SharedPFloat elementTriggerRate = this.ElementTriggerRate;
    if (elementTriggerRate != null)
      ((IReference) elementTriggerRate).Release();
    ISharedFloatType entityDamageMulti2 = this.EntityDamageMulti2;
    if (entityDamageMulti2 != null)
      ((IReference) entityDamageMulti2).Release();
    SharedPBool damageNotDefaultChest = this.DamageNotDefaultChest;
    if (damageNotDefaultChest == null)
      return;
    ((IReference) damageNotDefaultChest).Release();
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

  public override bool OnEnter()
  {
    using (DamageComponent.s_PreparePerfMarker.Auto())
    {
      this.R_EntityTarget?.SetValue((List<BeUnit>) null);
      this.R_DamageTarget?.SetValue((List<BeUnit>) null);
      this.R_GameobjectList?.SetValue((List<GameObject>) null);
      if (this.colliderList == null)
        this.colliderList = IHashSetPool<Collider>.Get();
      this.colliderList.Clear();
      int num = 200;
      if (this.m_MaxCollisionCount != null && this.m_MaxCollisionCount.Value > num)
        num = this.m_MaxCollisionCount.Value;
      if ((Object) this.m_EntityGO == (Object) null)
        return false;
      if (this._OverlapCast(num, this.colliderList))
      {
        this.CheckBlock(this.colliderList);
        this.GiveDamage(this.colliderList);
      }
      if (QualityManager.EffectLevel > EffectLevel.Low)
      {
        SharedPBool playSceneDecalSound = this.isPlaySceneDecalSound;
        if ((playSceneDecalSound != null ? (playSceneDecalSound.GetValue() ? 1 : 0) : 0) != 0)
        {
          SharedPInt surfaceId = this.surfaceID;
          if ((surfaceId != null ? surfaceId.GetValue() : 0) != 0)
            this.ProcessSceneDecals(num, this.m_EntityGO);
        }
      }
      this.ProcessAOESound();
    }
    return true;
  }

  public override bool OnExit()
  {
    if (this.colliderList != null)
    {
      IHashSetPool<Collider>.Release(this.colliderList);
      this.colliderList = (HashSet<Collider>) null;
    }
    return base.OnExit();
  }

  private void ProcessSceneDecals(int maxColliderCount, GameObject entityGO)
  {
    Collider[] colliderArray = GameFramework.Pool.ArrayPool<Collider>.Shared.Rent(maxColliderCount);
    try
    {
      if (!this._CheckSceneObj(colliderArray, this.colliderList))
        return;
      SharedPInt surfaceId = this.surfaceID;
      int surfaceID = surfaceId != null ? surfaceId.GetValue() : 0;
      SharedPBool isPlayDecalSound = this.isPlayDecalSound;
      bool flag = isPlayDecalSound != null && isPlayDecalSound.GetValue();
      Vector3 vector3_1 = this.GetCachedContextData().dynamicWorldCenter ?? entityGO.transform.position;
      foreach (Collider collider in this.colliderList)
      {
        if (!((Object) collider == (Object) null))
        {
          Vector3 vector3_2 = collider.ClosestPoint(vector3_1) - vector3_1;
          RaycastHit hitInfo;
          if ((double) vector3_2.sqrMagnitude != 0.0 && Physics.Raycast(vector3_1, vector3_2.normalized, out hitInfo, 100f, DamageComponent.s_WallMovingInteractiveLayerMask))
          {
            FollowEffectData effectData = new FollowEffectData()
            {
              position = hitInfo.point,
              rotation = Quaternion.LookRotation(hitInfo.normal),
              forceFollowObject = collider.gameObject,
              Caster = this.m_Entity.OriginalCreator
            };
            DamageProcessInfo damageInfo = ReferencePool.Acquire<DamageProcessInfo>();
            damageInfo.performanceInfo = new PerformanceInfo(surfaceID, effectData);
            damageInfo.AddFlag(DamagePerformanceFlag.EnvHitDecal);
            if (flag)
              damageInfo.AddFlag(DamageFlag.PlayDecalAudio);
            Singleton<DamagePerformanceManager>.instance.Add(damageInfo);
          }
        }
      }
    }
    finally
    {
      GameFramework.Pool.ArrayPool<Collider>.Shared.Return(colliderArray, true);
    }
  }

  private void ProcessAOESound()
  {
    SharedPBool isPlayAoeSound = this.isPlayAOESound;
    if ((isPlayAoeSound != null ? (isPlayAoeSound.GetValue() ? 1 : 0) : 0) == 0 || this.m_Entity.SnapShot == null)
      return;
    int resID;
    switch (this.TryGetOriginalSkillOrBuff())
    {
      case ShootSkill _:
        resID = 61250029;
        break;
      case EnergySkill _:
        resID = 61250042;
        break;
      case NormalSkill _:
        resID = 61250035;
        break;
      default:
        return;
    }
    BeUnit owner = this.m_Entity.SnapShot.owner;
    int beUnitID = owner != null ? owner.ExcelID : 16100038;
    Singleton<AudioManager>.instance.PlayBeUnitVoice(resID, beUnitID, this.m_EntityGO, beUnit: this.m_Entity.SnapShot.owner);
  }

  private DamageComponent.CachedContextData GetCachedContextData()
  {
    Quaternion quaternion = Quaternion.LookRotation(TPS.RunTime.Utility.CrossDirection());
    GameObject gameObject = this.m_Entity?.OriginalCreator?.beObject?.gameObject;
    BeUnit originalCreator = this.m_Entity?.OriginalCreator;
    AudioInfo audioInfo = default;
    ref AudioInfo local = ref audioInfo;
    int staticResId = this.StaticResID;
    SharedPInt index1 = this.Index;
    int index2 = index1 != null ? index1.GetValue() : -1;
    SharedPInt indexUnitId = this.IndexUnitID;
    int unitIndex = indexUnitId != null ? indexUnitId.GetValue() : 0;
    local = new AudioInfo(staticResId, index2, unitIndex);
    float[] result = (float[]) null;
    ISharedFloatType entityDamageMulti2 = this.EntityDamageMulti2;
    int num1 = entityDamageMulti2 != null ? entityDamageMulti2.GetValue(ref result) : 0;
    ElementFlag[] elementFlagArray = this.ElementFlagArray?.GetValue();
    Vector3? nullable1 = this.collisionType.dynamicWorldCenter?.GetValue();
    BaseUnit originalSkillOrBuff = this.TryGetOriginalSkillOrBuff();
    SharedPInt surfaceId = this.surfaceID;
    int num2 = surfaceId != null ? surfaceId.GetValue() : 0;
    SharedPInt effectId = this.effectID;
    int num3 = effectId != null ? effectId.GetValue() : 0;
    DynSharedPFixedVector3 effectScale = this.effectScale;
    Vector3 vector3 = effectScale != null ? effectScale.Value : Vector3.one;
    float? nullable2 = new float?();
    float? nullable3 = new float?();
    float comMult = this.m_Entity.ComMult;
    SharedPFloat criticalRate = this.CriticalRate;
    float num4 = criticalRate != null ? criticalRate.GetValue() : 0.0f;
    float attrValue = this.m_Entity.GetAttrValue(EntityAttr.AttrType.Crit);
    SharedPBool damageNotDefaultChest = this.DamageNotDefaultChest;
    bool flag = damageNotDefaultChest != null && damageNotDefaultChest.GetValue();
    if (originalSkillOrBuff is SkillUnitBase skillUnitBase)
    {
      nullable2 = new float?(skillUnitBase.GetSkillAttrValue(SkillAttr.AttrType.SkillCrit));
      nullable3 = new float?(skillUnitBase.GetSkillAttrValue(SkillAttr.AttrType.SkillCritMult));
    }
    return new DamageComponent.CachedContextData()
    {
      rotation = quaternion,
      parent = gameObject,
      caster = originalCreator,
      audioInfo = audioInfo,
      entityDamageMulti = result,
      entityDamageMultiCount = num1,
      elementFlagArray = elementFlagArray,
      dynamicWorldCenter = nullable1,
      baseUnit = originalSkillOrBuff,
      cachedSkillCrit = nullable2,
      cachedSkillCritMult = nullable3,
      surfaceID = num2,
      effectID = num3,
      scale = vector3,
      comMult = comMult,
      criticalRate = num4,
      entityCrit = attrValue,
      damageNotDefaultChest = flag
    };
  }

  private FollowEffectData InitFollowEffectData(
    int effectID,
    DamageComponent.CachedContextData? cachedData = null)
  {
    if (effectID == 0)
      return FollowEffectData.GetDefault();
    DamageComponent.CachedContextData cachedContextData = cachedData ?? this.GetCachedContextData();
    return new FollowEffectData()
    {
      OwnerExcelID = this.OwnerExcelID,
      Type = this.Type,
      Self = (BaseUnit) this.m_Entity,
      Caster = cachedContextData.caster,
      effectID = effectID,
      position = Vector3.zero,
      rotation = cachedContextData.rotation,
      scale = cachedContextData.scale,
      offsetPos = Vector3.zero,
      forceFollowObject = (GameObject) null,
      parent = cachedContextData.parent,
      childFollow = false,
      followRotation = true,
      effectTime = 2000f,
      independentLife = true,
      buffRefreshBehaviour = BuffEffectRefreshBehaviour.不删除旧的特效_And_创建新的特效
    };
  }

  private bool _OverlapCast(int initialSize, HashSet<Collider> colliders)
  {
    if (this.collisionType.type == ColliderType.Raycast)
    {
      EventParams.OnCollision onCollision;
      if (!this.m_Entity.TryGetEventArg<EventParams.OnCollision>(EntityTriggerType.OnCollision, out onCollision))
        return false;
      colliders.Clear();
      CollisionInfo[] array = onCollision.CollisionCache.ToArray<CollisionInfo>();
      int num = math.min(array.Length, initialSize);
      for (int index = 0; index < num; ++index)
        colliders.Add(array[index].hitCollider);
      return true;
    }
    int num1 = this.m_Entity.OriginalCreator.GetLayerMask(this.Camp);
    if (num1 == 0)
      num1 = (int) this.m_ImpactLayers;
    return TPS.RunTime.Utility.SmartOverlapCast(this.collisionType, this.m_EntityGO, (LayerMask) num1, colliders, initialSize);
  }

  private bool _CheckSceneObj(Collider[] colliderHit, HashSet<Collider> colliders)
  {
    return TPS.RunTime.Utility.SmartOverlapCast(this.collisionType, this.m_EntityGO, (LayerMask) DamageComponent.layer, colliders);
  }

  private void CheckBlock(HashSet<Collider> colliders)
  {
    SharedPBool isBlockDamage = this.m_IsBlockDamage;
    if ((isBlockDamage != null ? (isBlockDamage.GetValue() ? 1 : 0) : 0) == 0)
      return;
    SharedPVector3 dynamicWorldCenter = this.collisionType.dynamicWorldCenter;
    TPS.RunTime.Utility.CheckBlock(dynamicWorldCenter != null ? dynamicWorldCenter.Value : this.m_EntityGO.transform.position, colliders, (int) this.m_BlockLayers);
  }

  private void GiveDamage(HashSet<Collider> colliders)
  {
    HashSet<BeUnit> target = IHashSetPool<BeUnit>.Get();
    HashSet<GameObject> targetObject = IHashSetPool<GameObject>.Get();
    Dictionary<BeUnit, List<HurtBox>> dictionary = IDictionaryPool<BeUnit, List<HurtBox>>.Get();
    DamageComponent.CachedContextData cachedContextData = this.GetCachedContextData();
    try
    {
      List<BeUnit> beUnitList = this.FilterTargetFromCollider(colliders, ref target, ref targetObject, ref dictionary, cachedContextData);
      foreach (KeyValuePair<BeUnit, List<HurtBox>> keyValuePair in dictionary)
      {
        BeUnit key = keyValuePair.Key;
        List<HurtBox> hurtBoxes = keyValuePair.Value;
        if (!LinqExtensions.IsNullOrEmpty<HurtBox>((IList<HurtBox>) hurtBoxes) && this.CheckValid(key))
        {
          if (!key.CheckCamp(this.m_Entity, this.Camp))
          {
            target.Remove(keyValuePair.Key);
            foreach (HurtBox hurtBox in keyValuePair.Value)
              targetObject.Remove(hurtBox.gameObject);
          }
          else
          {
            DamageProcessInfo damageProcessInfo;
            if (!this.TryCreateDamageInfo((EntityComponentBase) this, key, cachedContextData, out damageProcessInfo))
            {
              damageProcessInfo?.Recycle();
            }
            else
            {
              damageProcessInfo = this.InitDamageInfoFlags(cachedContextData.damageNotDefaultChest ? this.InitDamageInfoByHurtBoxes(damageProcessInfo, hurtBoxes) : this.InitDamageInfoByHurtBoxesOnlyChest(damageProcessInfo, hurtBoxes, key), this.m_Entity);
              Singleton<DamageInfoManager>.instance.GiveDamage(damageProcessInfo);
              damageProcessInfo.Recycle();
            }
          }
        }
      }
      this.R_EntityTarget?.SetValue(beUnitList);
      this.R_DamageTarget?.SetValue(target.ToList<BeUnit>());
      this.R_GameobjectList?.SetValue(targetObject.ToList<GameObject>());
    }
    finally
    {
      foreach (KeyValuePair<BeUnit, List<HurtBox>> keyValuePair in dictionary)
        IPool<HurtBox>.Release(keyValuePair.Value);
      IHashSetPool<BeUnit>.Release(target);
      IHashSetPool<GameObject>.Release(targetObject);
      IDictionaryPool<BeUnit, List<HurtBox>>.Release(dictionary);
    }
  }

  private bool CheckValid(BeUnit receiver)
  {
    return receiver != null && receiver.ExcelID != 0 && !receiver.Invalid();
  }

  private bool TryCreateDamageInfo(
    EntityComponentBase entityComponent,
    BeUnit receiver,
    DamageComponent.CachedContextData cachedData,
    out DamageProcessInfo damageProcessInfo)
  {
    damageProcessInfo = (DamageProcessInfo) null;
    ElementInfo elementInfo;
    if (!this.TryCreateElementInfo(entityComponent, cachedData, out elementInfo))
      return false;
    float skillMult = this.m_Entity.SkillMult;
    BaseUnit baseUnit = cachedData.baseUnit;
    SharedPFloat costHitPrice = this.costHitPrice;
    float num = costHitPrice != null ? costHitPrice.Value : 0.0f;
    BeUnitSnapShot snapShot = BeUnitSnapShot.SnapShotAndUse((BeUnit) this.m_Entity);
    EntitySource source = this.CreateSource(snapShot, new DamageComponent.CachedContextData?(cachedData));
    CriticalInfo criticalInfo = this.CreateCriticalInfo(cachedData);
    PerformanceInfo performanceInfo = this.CreatePerformanceInfo(new DamageComponent.CachedContextData?(cachedData));
    damageProcessInfo = ReferencePool.Acquire<DamageProcessInfo>();
    damageProcessInfo.Use();
    damageProcessInfo.attackerSnapShot = snapShot;
    damageProcessInfo.receiverSnapShot = BeUnitSnapShot.SnapShotAndUse(receiver);
    damageProcessInfo.directUnitID = this.m_Entity.ExcelID;
    damageProcessInfo.originalSkillOrBuff = baseUnit;
    damageProcessInfo.skillMult = skillMult;
    damageProcessInfo.costHitPrice = num;
    damageProcessInfo.sourceInfo = (IDamageSourceInfoBase) source;
    damageProcessInfo.elementInfo = elementInfo;
    damageProcessInfo.criticalInfo = criticalInfo;
    damageProcessInfo.performanceInfo = performanceInfo;
    if (baseUnit is SkillUnitBase skillUnit)
      damageProcessInfo.SetCachedSkillAttributes(cachedData.cachedSkillCrit, cachedData.cachedSkillCritMult, skillUnit);
    return true;
  }

  private EntitySource CreateSource(
    BeUnitSnapShot snapShot,
    DamageComponent.CachedContextData? cachedData = null)
  {
    Vector3? dynamicWorldCenter1 = (Vector3?) cachedData?.dynamicWorldCenter;
    Vector3 vector3_1;
    if (!dynamicWorldCenter1.HasValue)
    {
      SharedPVector3 dynamicWorldCenter2 = this.collisionType.dynamicWorldCenter;
      vector3_1 = dynamicWorldCenter2 != null ? dynamicWorldCenter2.GetValue() : snapShot.attackerPosition;
    }
    else
      vector3_1 = dynamicWorldCenter1 ?? default;
    Vector3 vector3_2 = vector3_1;
    return new EntitySource(this.m_Entity)
    {
      damageSourcePoint = vector3_2
    };
  }

  private bool TryCreateElementInfo(
    EntityComponentBase entityComponent,
    DamageComponent.CachedContextData cachedData,
    out ElementInfo elementInfo)
  {
    elementInfo = new ElementInfo();
    float[] entityDamageMulti = cachedData.entityDamageMulti;
    int damageMultiCount = cachedData.entityDamageMultiCount;
    if (damageMultiCount == 0 && cachedData.entityDamageMulti == null)
    {
      ISharedFloatType entityDamageMulti2 = this.EntityDamageMulti2;
      damageMultiCount = entityDamageMulti2 != null ? entityDamageMulti2.GetValue(ref entityDamageMulti) : 0;
    }
    if (damageMultiCount == 0)
    {
      if (entityDamageMulti != null && cachedData.entityDamageMulti == null)
        GameFramework.Pool.ArrayPool<float>.Shared.Return(entityDamageMulti, true);
      return false;
    }
    ElementFlag[] elementFlagArray = cachedData.elementFlagArray ?? this.ElementFlagArray?.GetValue();
    if (elementFlagArray == null && damageMultiCount == 1)
      elementFlagArray = new ElementFlag[1]
      {
        this.m_Entity.ElementFlag
      };
    if (elementFlagArray == null || elementFlagArray.Length == 0)
    {
      if (entityDamageMulti != null && cachedData.entityDamageMulti == null)
        GameFramework.Pool.ArrayPool<float>.Shared.Return(entityDamageMulti, true);
      return false;
    }
    if (damageMultiCount != elementFlagArray.Length)
    {
      object[] objArray = new object[4]
      {
        (object) this.OwnerExcelID,
        (object) damageMultiCount,
        (object) elementFlagArray.Length,
        null
      };
      BeUnit originalCreator = entityComponent.m_Entity.OriginalCreator;
      objArray[3] = (object) (originalCreator != null ? originalCreator.ExcelID : 0);
      LogManager.LogError(string.Format("@策划：{0} 实体 【范围伤害】组件 伤害数量{1} 元素数量{2} 不相等, 实体创建者{3} ", objArray));
      if (entityDamageMulti != null && cachedData.entityDamageMulti == null)
        GameFramework.Pool.ArrayPool<float>.Shared.Return(entityDamageMulti, true);
      return false;
    }
    try
    {
      SharedPFloat elementTriggerRate1 = this.ElementTriggerRate;
      float elementTriggerRate2 = elementTriggerRate1 != null ? elementTriggerRate1.GetValue() : 0.0f;
      elementInfo = new ElementInfo(elementTriggerRate2);
      float comMult = cachedData.comMult;
      for (int index = 0; index < elementFlagArray.Length; ++index)
      {
        float d = entityDamageMulti[index] * comMult;
        if (double.IsNaN((double) d))
        {
          d = 0.0f;
          LogManager.UnitLogError((BaseUnit) this.m_Entity, "@策划 [范围伤害],伤害为NaN,请检查配置");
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
    }
    finally
    {
      if (entityDamageMulti != null && cachedData.entityDamageMulti == null)
        GameFramework.Pool.ArrayPool<float>.Shared.Return(entityDamageMulti, true);
    }
    return true;
  }

  private CriticalInfo CreateCriticalInfo(DamageComponent.CachedContextData cachedData)
  {
    float criticalRate = cachedData.criticalRate;
    float entityCrit = cachedData.entityCrit;
    if ((double) criticalRate < 1.0 && (double) entityCrit >= 1.0)
      ++criticalRate;
    return new CriticalInfo() { critRate = criticalRate };
  }

  private PerformanceInfo CreatePerformanceInfo(DamageComponent.CachedContextData? cachedData = null)
  {
    AudioInfo audioInfo;
    if (!cachedData.HasValue)
    {
      int staticResId = this.StaticResID;
      SharedPInt index1 = this.Index;
      int index2 = index1 != null ? index1.GetValue() : -1;
      SharedPInt indexUnitId = this.IndexUnitID;
      int unitIndex = indexUnitId != null ? indexUnitId.GetValue() : 0;
      audioInfo = new AudioInfo(staticResId, index2, unitIndex);
    }
    else
      audioInfo = (cachedData ?? default).audioInfo;
    AudioInfo hitAudioInfo1 = audioInfo;
    if (QualityManager.EffectLevel < this.Level)
      return new PerformanceInfo(0, hitAudioInfo1, new FollowEffectData());
    int surfaceId1;
    if (!cachedData.HasValue)
    {
      SharedPInt surfaceId2 = this.surfaceID;
      surfaceId1 = surfaceId2 != null ? surfaceId2.GetValue() : 0;
    }
    else
      surfaceId1 = (cachedData ?? default).surfaceID;
    int effectId1;
    if (!cachedData.HasValue)
    {
      SharedPInt effectId2 = this.effectID;
      effectId1 = effectId2 != null ? effectId2.GetValue() : 0;
    }
    else
      effectId1 = (cachedData ?? default).effectID;
    FollowEffectData followEffectData = this.InitFollowEffectData(effectId1, cachedData);
    AudioInfo hitAudioInfo2 = hitAudioInfo1;
    FollowEffectData effectData = followEffectData;
    return new PerformanceInfo(surfaceId1, hitAudioInfo2, effectData);
  }

  private DamageProcessInfo InitDamageInfoByHurtBoxes(
    DamageProcessInfo damageProcessInfo,
    List<HurtBox> hurtBoxes)
  {
    HurtBox hurtBox1 = hurtBoxes[0];
    CampType? camp = damageProcessInfo.Attacker?.Camp;
    CampType campType = CampType.Char;
    if ((camp ?? default) == campType & camp.HasValue)
    {
      ElementInfo.ResetElement(damageProcessInfo);
      int count = hurtBoxes.Count;
      float num = hurtBox1.hurtDis;
      for (int index = 0; index < count; ++index)
      {
        HurtBox hurtBox2 = hurtBoxes[index];
        if (!((Object) hurtBox2 == (Object) null) && !this.IsInvincible(hurtBox2.AttachPointUnit))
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
    damageProcessInfo.AddHurtBox(hurtBoxes);
    damageProcessInfo.hurtBox = hurtBox1;
    return damageProcessInfo;
  }

  private DamageProcessInfo InitDamageInfoByHurtBoxesOnlyChest(
    DamageProcessInfo damageProcessInfo,
    List<HurtBox> hurtBoxes,
    BeUnit beUnit)
  {
    BeAttachPointUnit[] beAttachPointUnitArray1;
    switch (beUnit)
    {
      case null:
        return (DamageProcessInfo) null;
      case EnemyUnit enemyUnit1:
        beAttachPointUnitArray1 = enemyUnit1.GetAttachPoints();
        break;
      case InteractiveUnit interactiveUnit1:
        beAttachPointUnitArray1 = interactiveUnit1.GetAttachPoints();
        break;
      default:
        beAttachPointUnitArray1 = (BeAttachPointUnit[]) null;
        break;
    }
    BeAttachPointUnit[] beAttachPointUnitArray2 = beAttachPointUnitArray1;
    HurtBox hurtBox1 = (HurtBox) null;
    if (beAttachPointUnitArray2 != null)
    {
      if (beUnit is EnemyUnit enemyUnit2)
        hurtBox1 = enemyUnit2.GetAttachPoint(TPSData.PointType.chest)?.BeHitBox;
      else if (beUnit is InteractiveUnit interactiveUnit2)
        hurtBox1 = interactiveUnit2.GetAttachPoint(TPSData.PointType.chest)?.BeHitBox;
    }
    else
      hurtBox1 = hurtBoxes[0];
    if ((Object) hurtBox1 == (Object) null || this.IsInvincible(hurtBox1.AttachPointUnit))
    {
      for (int index = 0; index < hurtBoxes.Count; ++index)
      {
        HurtBox hurtBox2 = hurtBoxes[index];
        if (!((Object) hurtBox2 == (Object) null) && !this.IsInvincible(hurtBox2.AttachPointUnit))
        {
          hurtBox1 = hurtBox2;
          break;
        }
      }
    }
    CampType? camp = damageProcessInfo.Attacker?.Camp;
    CampType campType = CampType.Char;
    if ((camp ?? default) == campType & camp.HasValue)
    {
      ElementInfo.ResetElement(damageProcessInfo);
      ElementInfo.UpdateRate(damageProcessInfo, hurtBox1);
    }
    damageProcessInfo.AddHurtBox(hurtBoxes);
    damageProcessInfo.hurtBox = hurtBox1;
    return damageProcessInfo;
  }

  private bool IsInvincible(BeAttachPointUnit unit)
  {
    if (unit != null && unit.IsFollowInvincible)
      return true;
    return unit != null && unit.IsSelfInvincible;
  }

  private DamageProcessInfo InitDamageInfoFlags(
    DamageProcessInfo damageProcessInfo,
    EntityUnit entityUnit)
  {
    SharedPBool dontTriggerOnHit = this.dontTriggerOnHit;
    bool flag1 = dontTriggerOnHit != null && dontTriggerOnHit.Value;
    SharedPBool penetrateShield = this.PenetrateShield;
    bool flag2 = penetrateShield != null && penetrateShield.GetValue();
    SharedPBool isPlayDecalSound = this.isPlayDecalSound;
    int num1 = isPlayDecalSound != null ? (isPlayDecalSound.GetValue() ? 1 : 0) : 0;
    SharedPBool createAudio = this.CreateAudio;
    int num2 = createAudio != null ? (createAudio.GetValue() ? 1 : 0) : 0;
    if (flag2)
      damageProcessInfo.AddFlag(DamageFlag.PenetrateShield);
    if (num2 == 0)
      damageProcessInfo.AddFlag(DamageFlag.DontPlayHitAudio);
    if (flag1)
      damageProcessInfo.AddFlag(DamageFlag.DontTriggerOnHit);
    if (num1 != 0)
      damageProcessInfo.AddFlag(DamageFlag.PlayDecalAudio);
    damageProcessInfo.AddFlag(DamageFlag.DontPlayWeaknessEffects);
    if (entityUnit.HasState(StateFlag.FocusState))
      damageProcessInfo.AddFlag(DamageFlag.InFocusState);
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

  private List<BeUnit> FilterTargetFromCollider(
    HashSet<Collider> colliders,
    ref HashSet<BeUnit> target,
    ref HashSet<GameObject> targetObject,
    ref Dictionary<BeUnit, List<HurtBox>> dictionary,
    DamageComponent.CachedContextData cachedData)
  {
    if (colliders == null || colliders.Count == 0)
      return (List<BeUnit>) null;
    SharedPVector3 dynamicWorldCenter = this.collisionType.dynamicWorldCenter;
    Vector3 worldPosition = dynamicWorldCenter != null ? dynamicWorldCenter.Value : this.m_EntityGO.transform.position;
    Quaternion rotation1 = this.m_EntityObj.transform.rotation;
    SharedPVector3 dynamicCenter = this.collisionType.dynamicCenter;
    Vector3 vector3 = dynamicCenter != null ? dynamicCenter.Value : this.collisionType.center;
    Quaternion rotation2 = rotation1;
    Vector3 localPosition = vector3;
    Vector3 originPoint = MathUtility.TransformPoint(worldPosition, rotation2, localPosition);
    List<BeUnit> entities = (List<BeUnit>) null;
    dictionary.EnsureCapacity(colliders.Count);
    int estimatedCapacity = colliders.Count / 2;
    foreach (Collider collider in colliders)
      this.ProcessCollider(collider, originPoint, estimatedCapacity, ref entities, ref target, ref targetObject, ref dictionary, cachedData);
    return entities;
  }

  private void ProcessHurtBox(HurtBox hurtBox, Vector3 originPoint)
  {
    hurtBox.hitPoint = hurtBox.GetClosestPoint(originPoint);
    if ((double) Vector3.SqrMagnitude(hurtBox.hitPoint - originPoint) < 9.9999997473787516E-05)
    {
      Vector3 cachedBoundsCenter = hurtBox.GetCachedBoundsCenter();
      Vector3 normalized = (cachedBoundsCenter - originPoint).normalized;
      RaycastHit hitInfo;
      hurtBox.hitPoint = !Physics.Raycast(originPoint, normalized, out hitInfo, normalized.magnitude, (int) this.m_ImpactLayers) ? cachedBoundsCenter : hitInfo.point;
    }
    Vector3 vector3 = hurtBox.hitPoint - originPoint;
    hurtBox.hitNormal = vector3.normalized;
    hurtBox.hurtDis = vector3.magnitude;
  }

  private bool ProcessCollider(
    Collider collider,
    Vector3 originPoint,
    int estimatedCapacity,
    ref List<BeUnit> entities,
    ref HashSet<BeUnit> target,
    ref HashSet<GameObject> targetObject,
    ref Dictionary<BeUnit, List<HurtBox>> dictionary,
    DamageComponent.CachedContextData cachedData)
  {
    if ((Object) collider == (Object) null)
      return false;
    HurtBox cachedComponent = GameObjectExtensions.GetCachedComponent<HurtBox>(collider.gameObject);
    if ((Object) cachedComponent == (Object) null || (Object) cachedComponent.hurtCollider == (Object) null)
      return false;
    if (cachedData.damageNotDefaultChest)
      this.ProcessHurtBox(cachedComponent, originPoint);
    BeUnit beUnit = cachedComponent.TryGetOwnerBeObject()?.beUnit ?? collider.gameObject.TryGetBeUnit();
    if (beUnit == null)
      return false;
    this.CategorizeTarget(beUnit, collider.gameObject, cachedComponent, estimatedCapacity, ref entities, ref target, ref targetObject, ref dictionary);
    return true;
  }

  private void CategorizeTarget(
    BeUnit beUnit,
    GameObject targetGameObject,
    HurtBox hurtBox,
    int estimatedCapacity,
    ref List<BeUnit> entities,
    ref HashSet<BeUnit> target,
    ref HashSet<GameObject> targetObject,
    ref Dictionary<BeUnit, List<HurtBox>> dictionary)
  {
    if (beUnit is EntityUnit)
    {
      if (entities == null)
        entities = new List<BeUnit>(estimatedCapacity);
      entities.Add(beUnit);
    }
    else
    {
      target.Add(beUnit);
      targetObject.Add(targetGameObject);
      this.AddToDictionary(beUnit, hurtBox, ref dictionary);
    }
  }

  private void AddToDictionary(
    BeUnit beUnit,
    HurtBox hurtBox,
    ref Dictionary<BeUnit, List<HurtBox>> dictionary)
  {
    List<HurtBox> hurtBoxList1;
    if (dictionary.TryGetValue(beUnit, out hurtBoxList1))
    {
      hurtBoxList1.Add(hurtBox);
    }
    else
    {
      List<HurtBox> hurtBoxList2 = IPool<HurtBox>.Get();
      hurtBoxList2.Add(hurtBox);
      dictionary.Add(beUnit, hurtBoxList2);
    }
  }

  private struct CachedContextData
  {
    public Quaternion rotation;
    public GameObject parent;
    public BeUnit caster;
    public AudioInfo audioInfo;
    public float[] entityDamageMulti;
    public int entityDamageMultiCount;
    public ElementFlag[] elementFlagArray;
    public Vector3? dynamicWorldCenter;
    public BaseUnit baseUnit;
    public float? cachedSkillCrit;
    public float? cachedSkillCritMult;
    public int surfaceID;
    public int effectID;
    public Vector3 scale;
    public float comMult;
    public float criticalRate;
    public float entityCrit;
    public bool damageNotDefaultChest;
  }
}

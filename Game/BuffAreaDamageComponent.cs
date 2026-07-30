// Decompiled with JetBrains decompiler
// Type: BuffAreaDamageComponent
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
using TPSData;
using Unity.Profiling;
using UnityEngine;

#nullable disable
public class BuffAreaDamageComponent : BuffComponentBase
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
  private static readonly ProfilerMarker s_PreparePerfMarker = new ProfilerMarker(nameof (BuffAreaDamageComponent));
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
    BuffAreaDamageComponent areaDamageComponent = ReferencePool.Acquire<BuffAreaDamageComponent>();
    areaDamageComponent.collisionType = this.collisionType.Copy();
    areaDamageComponent.isPlaySceneDecalSound = this.isPlaySceneDecalSound?.Copy();
    areaDamageComponent.m_ImpactLayers = this.m_ImpactLayers;
    areaDamageComponent.Camp = this.Camp;
    areaDamageComponent.weaponDmgType = this.weaponDmgType;
    areaDamageComponent.m_IsBlockDamage = this.m_IsBlockDamage?.Copy();
    areaDamageComponent.m_BlockLayers = this.m_BlockLayers;
    areaDamageComponent.m_MaxCollisionCount = this.m_MaxCollisionCount?.Copy();
    areaDamageComponent.R_DamageTarget = this.R_DamageTarget?.Copy();
    areaDamageComponent.dontTriggerOnHit = this.dontTriggerOnHit?.Copy();
    areaDamageComponent.costHitPrice = this.costHitPrice?.Copy();
    areaDamageComponent.R_EntityTarget = this.R_EntityTarget?.Copy();
    areaDamageComponent.CriticalRate = this.CriticalRate?.Copy();
    areaDamageComponent.PenetrateShield = this.PenetrateShield?.Copy();
    areaDamageComponent.effectID = this.effectID?.Copy();
    areaDamageComponent.effectScale = (DynSharedPFixedVector3) this.effectScale?.Copy();
    areaDamageComponent.isPlayAOESound = this.isPlayAOESound?.Copy();
    areaDamageComponent.surfaceID = this.surfaceID?.Copy();
    areaDamageComponent.isPlayDecalSound = this.isPlayDecalSound?.Copy();
    areaDamageComponent.CreateAudio = this.CreateAudio?.Copy();
    areaDamageComponent.R_GameobjectList = this.R_GameobjectList?.Copy();
    areaDamageComponent.StaticResID = this.StaticResID;
    areaDamageComponent.Index = this.Index?.Copy();
    areaDamageComponent.ElementFlagArray = this.ElementFlagArray?.Copy();
    areaDamageComponent.ElementTriggerRate = this.ElementTriggerRate?.Copy();
    areaDamageComponent.EntityDamageMulti2 = this.EntityDamageMulti2?.Copy();
    areaDamageComponent.IndexUnitID = this.IndexUnitID?.Copy();
    areaDamageComponent.DamageNotDefaultChest = this.DamageNotDefaultChest?.Copy();
    areaDamageComponent.Level = this.Level;
    return (IComponent) areaDamageComponent;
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
    using (BuffAreaDamageComponent.s_PreparePerfMarker.Auto())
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
      if (this.m_Buff == null)
        return false;
      GameObject gameObject = this.m_Buff.Target.GetBeObject()?.gameObject;
      if ((Object) gameObject == (Object) null)
        return false;
      if (this._OverlapCast(num, this.colliderList, gameObject))
      {
        this.CheckBlock(this.colliderList, gameObject);
        this.GiveDamage(this.colliderList);
      }
      if (QualityManager.EffectLevel > EffectLevel.Low)
      {
        SharedPBool playSceneDecalSound = this.isPlaySceneDecalSound;
        if ((playSceneDecalSound != null ? (playSceneDecalSound.GetValue() ? 1 : 0) : 0) != 0)
        {
          SharedPInt surfaceId = this.surfaceID;
          if ((surfaceId != null ? surfaceId.GetValue() : 0) != 0)
          {
            if ((Object) gameObject != (Object) null)
              this.ProcessSceneDecals(num, gameObject);
          }
        }
      }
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
    Collider[] array = GameFramework.Pool.ArrayPool<Collider>.Shared.Rent(maxColliderCount);
    try
    {
      if (!this._CheckSceneObj(this.colliderList, entityGO))
        return;
      SharedPInt surfaceId = this.surfaceID;
      int surfaceID = surfaceId != null ? surfaceId.GetValue() : 0;
      SharedPVector3 dynamicWorldCenter = this.collisionType.dynamicWorldCenter;
      Vector3 vector3_1 = dynamicWorldCenter != null ? dynamicWorldCenter.Value : entityGO.transform.position;
      SharedPBool isPlayDecalSound = this.isPlayDecalSound;
      bool flag = isPlayDecalSound != null && isPlayDecalSound.GetValue();
      foreach (Collider collider in this.colliderList)
      {
        if (!((Object) collider == (Object) null))
        {
          Vector3 vector3_2 = collider.ClosestPoint(vector3_1) - vector3_1;
          RaycastHit hitInfo;
          if ((double) vector3_2.sqrMagnitude != 0.0 && Physics.Raycast(vector3_1, vector3_2.normalized, out hitInfo, 100f, BuffAreaDamageComponent.s_WallMovingInteractiveLayerMask))
          {
            FollowEffectData effectData = new FollowEffectData()
            {
              position = hitInfo.point,
              rotation = Quaternion.LookRotation(hitInfo.normal),
              forceFollowObject = collider.gameObject,
              Caster = this.m_Buff.OriginalCreator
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
      GameFramework.Pool.ArrayPool<Collider>.Shared.Return(array, true);
    }
  }

  private FollowEffectData InitFollowEffectData(int effectID)
  {
    if (effectID == 0)
      return FollowEffectData.GetDefault();
    Quaternion quaternion = Quaternion.LookRotation(TPS.RunTime.Utility.CrossDirection());
    GameObject gameObject = this.m_Buff?.OriginalCreator?.beObject?.gameObject;
    FollowEffectData followEffectData = new FollowEffectData();
    followEffectData.OwnerExcelID = this.OwnerExcelID;
    followEffectData.Type = this.Type;
    followEffectData.Self = (BaseUnit) this.m_Buff;
    followEffectData.Caster = this.m_Buff?.OriginalCreator;
    followEffectData.effectID = effectID;
    followEffectData.position = Vector3.zero;
    followEffectData.rotation = quaternion;
    ref FollowEffectData local = ref followEffectData;
    DynSharedPFixedVector3 effectScale = this.effectScale;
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

  private bool _OverlapCast(int initialSize, HashSet<Collider> colliders, GameObject buffTargetObj)
  {
    if (this.collisionType.type == ColliderType.Raycast)
    {
      LogManager.LogError("[Buff范围伤害] 不支持ColliderType.Raycast");
      return false;
    }
    int num = this.m_Buff.OriginalCreator.GetLayerMask(this.Camp);
    if (num == 0)
      num = (int) this.m_ImpactLayers;
    return TPS.RunTime.Utility.SmartOverlapCast(this.collisionType, buffTargetObj, (LayerMask) num, colliders, initialSize);
  }

  private bool _CheckSceneObj(HashSet<Collider> colliders, GameObject buffTargetObj)
  {
    return TPS.RunTime.Utility.SmartOverlapCast(this.collisionType, buffTargetObj, (LayerMask) BuffAreaDamageComponent.layer, colliders);
  }

  private void CheckBlock(HashSet<Collider> colliders, GameObject buffTargetObj)
  {
    SharedPBool isBlockDamage = this.m_IsBlockDamage;
    if ((isBlockDamage != null ? (isBlockDamage.GetValue() ? 1 : 0) : 0) == 0)
      return;
    SharedPVector3 dynamicWorldCenter = this.collisionType.dynamicWorldCenter;
    TPS.RunTime.Utility.CheckBlock(dynamicWorldCenter != null ? dynamicWorldCenter.Value : buffTargetObj.transform.position, colliders, (int) this.m_BlockLayers);
  }

  private void GiveDamage(HashSet<Collider> colliders)
  {
    HashSet<BeUnit> target = IHashSetPool<BeUnit>.Get();
    HashSet<GameObject> targetObject = IHashSetPool<GameObject>.Get();
    Dictionary<BeUnit, List<HurtBox>> dictionary = IDictionaryPool<BeUnit, List<HurtBox>>.Get();
    SharedPBool damageNotDefaultChest = this.DamageNotDefaultChest;
    bool flag = damageNotDefaultChest != null && damageNotDefaultChest.GetValue();
    try
    {
      List<BeUnit> beUnitList = this.FilterTargetFromCollider(colliders, ref target, ref targetObject, ref dictionary);
      foreach (KeyValuePair<BeUnit, List<HurtBox>> keyValuePair in dictionary)
      {
        BeUnit key = keyValuePair.Key;
        List<HurtBox> hurtBoxes = keyValuePair.Value;
        if (!LinqExtensions.IsNullOrEmpty<HurtBox>((IList<HurtBox>) hurtBoxes) && this.CheckValid(key))
        {
          if (!key.CheckCamp(this.m_Buff.OriginalCreator, this.Camp))
          {
            target.Remove(keyValuePair.Key);
            foreach (HurtBox hurtBox in keyValuePair.Value)
              targetObject.Remove(hurtBox.gameObject);
          }
          else
          {
            DamageProcessInfo damageProcessInfo;
            if (!this.TryCreateDamageInfo((BuffComponentBase) this, key, out damageProcessInfo))
            {
              damageProcessInfo?.Recycle();
            }
            else
            {
              damageProcessInfo = flag ? this.InitDamageInfoByHurtBoxes(damageProcessInfo, hurtBoxes) : this.InitDamageInfoByHurtBoxesOnlyChest(damageProcessInfo, hurtBoxes);
              damageProcessInfo = this.InitDamageInfoFlags(damageProcessInfo, this.m_Buff);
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
    BuffComponentBase entityComponent,
    BeUnit receiver,
    out DamageProcessInfo damageProcessInfo)
  {
    damageProcessInfo = (DamageProcessInfo) null;
    ElementInfo elementInfo;
    if (!this.TryCreateElementInfo(entityComponent, out elementInfo))
      return false;
    BaseUnit originalSkillOrBuff = this.TryGetOriginalSkillOrBuff();
    SharedPFloat costHitPrice = this.costHitPrice;
    float num = costHitPrice != null ? costHitPrice.Value : 0.0f;
    BeUnitSnapShot snapShot = BeUnitSnapShot.SnapShotAndUse((ISnapShootUnit) this.m_Buff);
    BuffSource source = this.CreateSource(snapShot);
    CriticalInfo criticalInfo = this.CreateCriticalInfo();
    PerformanceInfo performanceInfo = this.CreatePerformanceInfo();
    damageProcessInfo = ReferencePool.Acquire<DamageProcessInfo>();
    damageProcessInfo.Use();
    damageProcessInfo.attackerSnapShot = snapShot;
    damageProcessInfo.receiverSnapShot = BeUnitSnapShot.SnapShotAndUse(receiver);
    damageProcessInfo.directUnitID = this.m_Buff.ExcelID;
    damageProcessInfo.originalSkillOrBuff = originalSkillOrBuff;
    damageProcessInfo.skillMult = 1f;
    damageProcessInfo.costHitPrice = num;
    damageProcessInfo.sourceInfo = (IDamageSourceInfoBase) source;
    damageProcessInfo.elementInfo = elementInfo;
    damageProcessInfo.criticalInfo = criticalInfo;
    damageProcessInfo.performanceInfo = performanceInfo;
    return true;
  }

  private BuffSource CreateSource(BeUnitSnapShot snapShot)
  {
    SharedPVector3 dynamicWorldCenter = this.collisionType.dynamicWorldCenter;
    Vector3 vector3 = dynamicWorldCenter != null ? dynamicWorldCenter.GetValue() : snapShot.attackerPosition;
    return new BuffSource(this.m_Buff)
    {
      damageSourcePoint = vector3
    };
  }

  private bool TryCreateElementInfo(BuffComponentBase entityComponent, out ElementInfo elementInfo)
  {
    elementInfo = new ElementInfo();
    float[] result = (float[]) null;
    ISharedFloatType entityDamageMulti2 = this.EntityDamageMulti2;
    int num = entityDamageMulti2 != null ? entityDamageMulti2.GetValue(ref result) : 0;
    if (num == 0)
    {
      if (result != null)
        GameFramework.Pool.ArrayPool<float>.Shared.Return(result, true);
      return false;
    }
    ElementFlag[] elementFlagArray = this.ElementFlagArray?.GetValue();
    if (elementFlagArray == null && num == 1)
      elementFlagArray = new ElementFlag[1]
      {
        ElementFlag.ELMT0
      };
    if (elementFlagArray == null || elementFlagArray.Length == 0)
    {
      GameFramework.Pool.ArrayPool<float>.Shared.Return(result, true);
      return false;
    }
    if (num != elementFlagArray.Length)
    {
      object[] objArray = new object[4]
      {
        (object) this.OwnerExcelID,
        (object) num,
        (object) elementFlagArray.Length,
        null
      };
      BeUnit originalCreator = entityComponent.m_Buff.OriginalCreator;
      objArray[3] = (object) (originalCreator != null ? originalCreator.ExcelID : 0);
      LogManager.LogError(string.Format("@策划：{0} Buff 【范围伤害】组件 伤害数量{1} 元素数量{2} 不相等, Buff创建者{3} ", objArray));
      GameFramework.Pool.ArrayPool<float>.Shared.Return(result, true);
      return false;
    }
    try
    {
      SharedPFloat elementTriggerRate1 = this.ElementTriggerRate;
      float elementTriggerRate2 = elementTriggerRate1 != null ? elementTriggerRate1.GetValue() : 0.0f;
      elementInfo = new ElementInfo(elementTriggerRate2);
      for (int index = 0; index < elementFlagArray.Length; ++index)
      {
        float d = result[index];
        if (double.IsNaN((double) d))
        {
          d = 0.0f;
          LogManager.UnitLogError((BaseUnit) this.m_Buff, "@策划 [范围伤害],伤害为NaN,请检查配置");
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
      GameFramework.Pool.ArrayPool<float>.Shared.Return(result, true);
    }
    return true;
  }

  private CriticalInfo CreateCriticalInfo()
  {
    SharedPFloat criticalRate = this.CriticalRate;
    float num = criticalRate != null ? criticalRate.GetValue() : 0.0f;
    return new CriticalInfo() { critRate = num };
  }

  private PerformanceInfo CreatePerformanceInfo()
  {
    AudioInfo hitAudioInfo1 = default;
    ref AudioInfo local = ref hitAudioInfo1;
    int staticResId = this.StaticResID;
    SharedPInt index1 = this.Index;
    int index2 = index1 != null ? index1.GetValue() : -1;
    SharedPInt indexUnitId = this.IndexUnitID;
    int unitIndex = indexUnitId != null ? indexUnitId.GetValue() : 0;
    local = new AudioInfo(staticResId, index2, unitIndex);
    if (QualityManager.EffectLevel < this.Level)
      return new PerformanceInfo(0, hitAudioInfo1, new FollowEffectData());
    SharedPInt surfaceId = this.surfaceID;
    int surfaceID = surfaceId != null ? surfaceId.GetValue() : 0;
    SharedPInt effectId = this.effectID;
    FollowEffectData followEffectData = this.InitFollowEffectData(effectId != null ? effectId.GetValue() : 0);
    AudioInfo hitAudioInfo2 = hitAudioInfo1;
    FollowEffectData effectData = followEffectData;
    return new PerformanceInfo(surfaceID, hitAudioInfo2, effectData);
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
    List<HurtBox> hurtBoxes)
  {
    HurtBox hurtBox1 = hurtBoxes[0];
    BeAttachPointUnit[] beAttachPointUnitArray1;
    switch (hurtBox1.TryGetOwnerBeObject().beUnit)
    {
      case null:
        return (DamageProcessInfo) null;
      case EnemyUnit enemyUnit:
        beAttachPointUnitArray1 = enemyUnit.GetAttachPoints();
        break;
      case InteractiveUnit interactiveUnit:
        beAttachPointUnitArray1 = interactiveUnit.GetAttachPoints();
        break;
      default:
        beAttachPointUnitArray1 = (BeAttachPointUnit[]) null;
        break;
    }
    BeAttachPointUnit[] beAttachPointUnitArray2 = beAttachPointUnitArray1;
    if (beAttachPointUnitArray2 != null)
    {
      string str = TPSData.PointType.chest.ToString();
      foreach (BeAttachPointUnit beAttachPointUnit in beAttachPointUnitArray2)
      {
        if (beAttachPointUnit != null)
        {
          bool? nullable = beAttachPointUnit.BeHitBox?.name?.Equals(str);
          bool flag = true;
          if (nullable ?? default == flag & nullable.HasValue)
          {
            hurtBox1 = beAttachPointUnit.BeHitBox;
            break;
          }
        }
      }
    }
    if (this.IsInvincible(hurtBox1.AttachPointUnit))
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
    BuffUnit buffUnit)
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
    if (buffUnit.OriginalCreator.HasState(StateFlag.FocusState))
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
    ref Dictionary<BeUnit, List<HurtBox>> dictionary)
  {
    if (colliders == null || colliders.Count == 0)
      return (List<BeUnit>) null;
    GameObject gameObject = this.m_Buff.Target.GetBeObject()?.gameObject;
    if ((Object) gameObject == (Object) null)
      return (List<BeUnit>) null;
    SharedPVector3 dynamicWorldCenter = this.collisionType.dynamicWorldCenter;
    Vector3 worldPosition = dynamicWorldCenter != null ? dynamicWorldCenter.Value : gameObject.transform.position;
    Quaternion rotation1 = gameObject.transform.rotation;
    SharedPVector3 dynamicCenter = this.collisionType.dynamicCenter;
    Vector3 vector3 = dynamicCenter != null ? dynamicCenter.Value : this.collisionType.center;
    Quaternion rotation2 = rotation1;
    Vector3 localPosition = vector3;
    Vector3 originPoint = MathUtility.TransformPoint(worldPosition, rotation2, localPosition);
    List<BeUnit> entities = (List<BeUnit>) null;
    dictionary.EnsureCapacity(colliders.Count);
    int estimatedCapacity = colliders.Count / 2;
    foreach (Collider collider in colliders)
      this.ProcessCollider(collider, originPoint, estimatedCapacity, ref entities, ref target, ref targetObject, ref dictionary);
    return entities;
  }

  private void ProcessHurtBox(HurtBox hurtBox, Vector3 originPoint)
  {
    Vector3 center = hurtBox.hurtCollider.bounds.center;
    hurtBox.hitPoint = hurtBox.hurtCollider.ClosestPoint(originPoint);
    if ((double) Vector3.SqrMagnitude(hurtBox.hitPoint - originPoint) < 9.9999997473787516E-05)
    {
      Vector3 normalized = (center - originPoint).normalized;
      RaycastHit hitInfo;
      hurtBox.hitPoint = Physics.Raycast(originPoint, normalized, out hitInfo, normalized.magnitude, (int) this.m_ImpactLayers) ? hitInfo.point : center;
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
    ref Dictionary<BeUnit, List<HurtBox>> dictionary)
  {
    if ((Object) collider == (Object) null)
      return false;
    HurtBox cachedComponent = GameObjectExtensions.GetCachedComponent<HurtBox>(collider.gameObject);
    if ((Object) cachedComponent == (Object) null || (Object) cachedComponent.hurtCollider == (Object) null)
      return false;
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
}

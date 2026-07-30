// Decompiled with JetBrains decompiler
// Type: CommonCreateFollowEffectComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Game;
using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.Battle;
using TPSFramework;
using Unity.Mathematics;
using Unity.Profiling;
using UnityEngine;

#nullable disable
public class CommonCreateFollowEffectComponent : CommonComponentBase
{
  public SharedPInt effectID;
  public IEffectStartPos effectStartPos;
  public IChangeEffectAfterCreate operationAfterCreate;
  public SharedPVector3 effectPositionOffset;
  public SharedPBool useWorldOffset;
  public SharedPBool childFollow;
  public IEffectRotation effectRotation;
  public IEntityGetAfterRotation afterRotFunc;
  public SharedPBool followRotation;
  public SharedPBool NeedRotationOffset;
  public SharedPFloat effectTime;
  public DynSharedPFixedVector3 scale;
  public SharedPBool isEntityScale;
  public SharedPBool independentLife;
  public BuffEffectRefreshBehaviour buffRefreshBehaviour = BuffEffectRefreshBehaviour.不删除旧的特效_And_将旧的特效延长;
  public SharedPBool isTransferMesh;
  public SharedPBeUnit meshUnit;
  public SharedPString meshName;
  public CommonPlayAudioComponent.IAudioComponent audioComponent;
  public SharedPBool IgnoreGlobalTimeScale;
  public SharedPBool DelayDestroyIsFollow;
  public SharedPFloat Speed;
  public SharedPBool FollowScale;
  public SharedPBool DistanceCheck;
  public SharedPFloat Distance;
  public SharedPBool VisibleWithCreator;
  public SharedPBool ReversePos;
  public SharedPBool useCreatorScale;
  public TPSData.PointType pointType;
  public SharedPBeUnit scaleUnit;
  public SharedPGameObject FollowRchild;
  private static readonly Dictionary<long, CommonCreateFollowEffectComponent.RuntimeData> s_RuntimeDataMap = new Dictionary<long, CommonCreateFollowEffectComponent.RuntimeData>();
  private static readonly ProfilerMarker s_PreparePerfMarker = new ProfilerMarker(nameof (CommonCreateFollowEffectComponent));

  public override void EditorInit()
  {
    this.effectID = SharedPInt.Acquire();
    this.effectTime = SharedPFloat.Acquire();
    this.effectTime.Value = -1f;
    this.scale = DynSharedPFixedVector3.EditorAcquireOne();
    this.isEntityScale = SharedPBool.Acquire();
    this.independentLife = SharedPBool.Acquire();
    this.effectPositionOffset = SharedPVector3.Acquire();
    this.childFollow = SharedPBool.Acquire();
    this.effectStartPos = (IEffectStartPos) ReferencePool.Acquire<GetOriginalCreatorPos>();
    this.effectRotation = (IEffectRotation) ReferencePool.Acquire<GetIdentityRotation>();
    this.IgnoreGlobalTimeScale = SharedPBool.Acquire();
    this.useWorldOffset = SharedPBool.Acquire();
    this.followRotation = SharedPBool.Acquire();
    this.DelayDestroyIsFollow = SharedPBool.Acquire();
    this.ReversePos = SharedPBool.Acquire();
    this.ReversePos.Value = true;
  }

  public override void OnAwake(int uid)
  {
    this.effectID?.SafeSetReferenceID(uid);
    this.effectStartPos?.SafeSetReferenceID(uid);
    this.operationAfterCreate?.SafeSetReferenceID(uid);
    this.effectRotation?.SafeSetReferenceID(uid);
    this.independentLife?.SafeSetReferenceID(uid);
    this.followRotation?.SafeSetReferenceID(uid);
    this.NeedRotationOffset?.SafeSetReferenceID(uid);
    this.effectTime?.SafeSetReferenceID(uid);
    this.scale?.SafeSetReferenceID(uid);
    this.isEntityScale?.SafeSetReferenceID(uid);
    this.afterRotFunc?.SafeSetReferenceID(uid);
    this.effectPositionOffset?.SafeSetReferenceID(uid);
    this.childFollow?.SafeSetReferenceID(uid);
    this.isTransferMesh?.SafeSetReferenceID(uid);
    this.meshUnit?.SafeSetReferenceID(uid);
    this.meshName?.SafeSetReferenceID(uid);
    this.useWorldOffset?.SafeSetReferenceID(uid);
    this.audioComponent?.SafeSetReferenceID(uid);
    this.IgnoreGlobalTimeScale?.SafeSetReferenceID(uid);
    this.Speed?.SafeSetReferenceID(uid);
    this.DelayDestroyIsFollow?.SafeSetReferenceID(uid);
    this.DistanceCheck?.SafeSetReferenceID(uid);
    this.Distance?.SafeSetReferenceID(uid);
    this.VisibleWithCreator?.SafeSetReferenceID(uid);
    this.FollowScale?.SafeSetReferenceID(uid);
    this.ReversePos?.SafeSetReferenceID(uid);
    this.useCreatorScale?.SafeSetReferenceID(uid);
    this.scaleUnit?.SafeSetReferenceID(uid);
    this.FollowRchild?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonCreateFollowEffectComponent followEffectComponent = ReferencePool.Acquire<CommonCreateFollowEffectComponent>();
    followEffectComponent.effectID = this.effectID?.Copy();
    followEffectComponent.effectStartPos = this.effectStartPos?.Copy();
    followEffectComponent.operationAfterCreate = this.operationAfterCreate?.Copy();
    followEffectComponent.effectRotation = this.effectRotation?.Copy();
    followEffectComponent.afterRotFunc = this.afterRotFunc?.Copy();
    followEffectComponent.independentLife = this.independentLife?.Copy();
    followEffectComponent.followRotation = this.followRotation?.Copy();
    followEffectComponent.NeedRotationOffset = this.NeedRotationOffset?.Copy();
    followEffectComponent.effectTime = this.effectTime?.Copy();
    followEffectComponent.scale = (DynSharedPFixedVector3) this.scale?.Copy();
    followEffectComponent.isEntityScale = this.isEntityScale?.Copy();
    followEffectComponent.buffRefreshBehaviour = this.buffRefreshBehaviour;
    followEffectComponent.effectPositionOffset = this.effectPositionOffset?.Copy();
    followEffectComponent.childFollow = this.childFollow?.Copy();
    followEffectComponent.isTransferMesh = this.isTransferMesh?.Copy();
    followEffectComponent.meshUnit = this.meshUnit?.Copy();
    followEffectComponent.meshName = this.meshName?.Copy();
    followEffectComponent.useWorldOffset = this.useWorldOffset?.Copy();
    followEffectComponent.audioComponent = this.audioComponent?.Copy();
    followEffectComponent.IgnoreGlobalTimeScale = this.IgnoreGlobalTimeScale?.Copy();
    followEffectComponent.Speed = this.Speed?.Copy();
    followEffectComponent.DelayDestroyIsFollow = this.DelayDestroyIsFollow?.Copy();
    followEffectComponent.DistanceCheck = this.DistanceCheck?.Copy();
    followEffectComponent.Distance = this.Distance?.Copy();
    followEffectComponent.VisibleWithCreator = this.VisibleWithCreator?.Copy();
    followEffectComponent.FollowScale = this.FollowScale?.Copy();
    followEffectComponent.ReversePos = this.ReversePos?.Copy();
    followEffectComponent.useCreatorScale = this.useCreatorScale?.Copy();
    followEffectComponent.pointType = this.pointType;
    followEffectComponent.scaleUnit = this.scaleUnit?.Copy();
    followEffectComponent.FollowRchild = this.FollowRchild?.Copy();
    return (IComponent) followEffectComponent;
  }

  public override void Clear()
  {
    IEffectStartPos effectStartPos = this.effectStartPos;
    if (effectStartPos != null)
      ((IReference) effectStartPos).Release();
    IChangeEffectAfterCreate operationAfterCreate = this.operationAfterCreate;
    if (operationAfterCreate != null)
      ((IReference) operationAfterCreate).Release();
    IEffectRotation effectRotation = this.effectRotation;
    if (effectRotation != null)
      ((IReference) effectRotation).Release();
    IEntityGetAfterRotation afterRotFunc = this.afterRotFunc;
    if (afterRotFunc != null)
      ((IReference) afterRotFunc).Release();
    SharedPInt effectId = this.effectID;
    if (effectId != null)
      ((IReference) effectId).Release();
    SharedPFloat effectTime = this.effectTime;
    if (effectTime != null)
      ((IReference) effectTime).Release();
    DynSharedPFixedVector3 scale = this.scale;
    if (scale != null)
      ((IReference) scale).Release();
    SharedPBool isEntityScale = this.isEntityScale;
    if (isEntityScale != null)
      ((IReference) isEntityScale).Release();
    SharedPBool independentLife = this.independentLife;
    if (independentLife != null)
      ((IReference) independentLife).Release();
    SharedPBool followRotation = this.followRotation;
    if (followRotation != null)
      ((IReference) followRotation).Release();
    SharedPBool needRotationOffset = this.NeedRotationOffset;
    if (needRotationOffset != null)
      ((IReference) needRotationOffset).Release();
    SharedPVector3 effectPositionOffset = this.effectPositionOffset;
    if (effectPositionOffset != null)
      ((IReference) effectPositionOffset).Release();
    SharedPBool childFollow = this.childFollow;
    if (childFollow != null)
      ((IReference) childFollow).Release();
    SharedPBool isTransferMesh = this.isTransferMesh;
    if (isTransferMesh != null)
      ((IReference) isTransferMesh).Release();
    SharedPBeUnit meshUnit = this.meshUnit;
    if (meshUnit != null)
      ((IReference) meshUnit).Release();
    SharedPString meshName = this.meshName;
    if (meshName != null)
      ((IReference) meshName).Release();
    SharedPBool useWorldOffset = this.useWorldOffset;
    if (useWorldOffset != null)
      ((IReference) useWorldOffset).Release();
    CommonPlayAudioComponent.IAudioComponent audioComponent = this.audioComponent;
    if (audioComponent != null)
      ((IReference) audioComponent).Release();
    SharedPBool ignoreGlobalTimeScale = this.IgnoreGlobalTimeScale;
    if (ignoreGlobalTimeScale != null)
      ((IReference) ignoreGlobalTimeScale).Release();
    SharedPFloat speed = this.Speed;
    if (speed != null)
      ((IReference) speed).Release();
    SharedPBool delayDestroyIsFollow = this.DelayDestroyIsFollow;
    if (delayDestroyIsFollow != null)
      ((IReference) delayDestroyIsFollow).Release();
    SharedPBool distanceCheck = this.DistanceCheck;
    if (distanceCheck != null)
      ((IReference) distanceCheck).Release();
    SharedPFloat distance = this.Distance;
    if (distance != null)
      ((IReference) distance).Release();
    SharedPBool visibleWithCreator = this.VisibleWithCreator;
    if (visibleWithCreator != null)
      ((IReference) visibleWithCreator).Release();
    SharedPBool followScale = this.FollowScale;
    if (followScale != null)
      ((IReference) followScale).Release();
    SharedPBool reversePos = this.ReversePos;
    if (reversePos != null)
      ((IReference) reversePos).Release();
    SharedPBool useCreatorScale = this.useCreatorScale;
    if (useCreatorScale != null)
      ((IReference) useCreatorScale).Release();
    SharedPBeUnit scaleUnit = this.scaleUnit;
    if (scaleUnit != null)
      ((IReference) scaleUnit).Release();
    SharedPGameObject followRchild = this.FollowRchild;
    if (followRchild == null)
      return;
    ((IReference) followRchild).Release();
  }

  private IEnumerable GetEffectRotName()
  {
    ValueDropdownList<IEffectRotation> effectRotName = new ValueDropdownList<IEffectRotation>();
    System.Type[] typeArray = new System.Type[11]
    {
      typeof (PlayerCrossRotation),
      typeof (PlayerForwardRotation),
      typeof (Player2TargetRotation),
      typeof (CasterRotation),
      typeof (Caster2PlayerRotation),
      typeof (GetIdentityRotation),
      typeof (GetDynamicRotation),
      typeof (CasterPointTypeRotation),
      typeof (joystickPlayerRotation),
      typeof (EntityRotation),
      typeof (TargetUnitPointRotation)
    };
    foreach (System.Type type in typeArray)
    {
      object[] customAttributes = type.GetCustomAttributes(typeof (LabelTextAttribute), false);
      if (customAttributes.Length != 0)
      {
        object obj = customAttributes[0];
        IEffectRotation instance = (IEffectRotation) Activator.CreateInstance(type);
        effectRotName.Add(((LabelTextAttribute) obj).Text, instance);
      }
    }
    return (IEnumerable) effectRotName;
  }

  private IEnumerable GetEffectPosName()
  {
    ValueDropdownList<IEffectStartPos> effectPosName = new ValueDropdownList<IEffectStartPos>();
    System.Type[] typeArray = new System.Type[11]
    {
      typeof (GetOriginalCreatorPos),
      typeof (DynamicPos),
      typeof (DynamicTarger),
      typeof (DynamicTargetGroup),
      typeof (GetEntityPos),
      typeof (GetEntityTriggerPos),
      typeof (GetEntityBeCollidedPos),
      typeof (GetEntityCurCollisionPos),
      typeof (DynamicGameobjGroup),
      typeof (GetTeamPos),
      typeof (CameraPos)
    };
    foreach (System.Type type in typeArray)
    {
      object[] customAttributes = type.GetCustomAttributes(typeof (LabelTextAttribute), false);
      if (customAttributes.Length != 0)
      {
        object obj = customAttributes[0];
        IEffectStartPos instance = (IEffectStartPos) Activator.CreateInstance(type);
        effectPosName.Add(((LabelTextAttribute) obj).Text, instance);
      }
    }
    return (IEnumerable) effectPosName;
  }

  private IEnumerable GetEffectOperation()
  {
    ValueDropdownList<IChangeEffectAfterCreate> effectOperation = new ValueDropdownList<IChangeEffectAfterCreate>();
    System.Type[] typeArray = new System.Type[1]
    {
      typeof (KeepColorWithTarget)
    };
    foreach (System.Type type in typeArray)
    {
      object[] customAttributes = type.GetCustomAttributes(typeof (LabelTextAttribute), false);
      if (customAttributes.Length != 0)
      {
        object obj = customAttributes[0];
        IChangeEffectAfterCreate instance = (IChangeEffectAfterCreate) Activator.CreateInstance(type);
        effectOperation.Add(((LabelTextAttribute) obj).Text, instance);
      }
    }
    return (IEnumerable) effectOperation;
  }

  private CommonCreateFollowEffectComponent.RuntimeData GetOrAddRuntimeData(
    int uid,
    int componentHash)
  {
    long key = (long) uid << 32 /*0x20*/ | (long) (uint) componentHash;
    CommonCreateFollowEffectComponent.RuntimeData orAddRuntimeData;
    if (!CommonCreateFollowEffectComponent.s_RuntimeDataMap.TryGetValue(key, out orAddRuntimeData))
    {
      orAddRuntimeData = new CommonCreateFollowEffectComponent.RuntimeData()
      {
        UID = uid,
        ComponentHash = componentHash
      };
      CommonCreateFollowEffectComponent.s_RuntimeDataMap[key] = orAddRuntimeData;
    }
    return orAddRuntimeData;
  }

  private CommonCreateFollowEffectComponent.RuntimeData GetRuntimeData(int uid, int componentHash)
  {
    long key = (long) uid << 32 /*0x20*/ | (long) (uint) componentHash;
    CommonCreateFollowEffectComponent.RuntimeData runtimeData;
    return CommonCreateFollowEffectComponent.s_RuntimeDataMap.TryGetValue(key, out runtimeData) ? runtimeData : (CommonCreateFollowEffectComponent.RuntimeData) null;
  }

  private void RemoveRuntimeData(int uid, int componentHash)
  {
    long key = (long) uid << 32 /*0x20*/ | (long) (uint) componentHash;
    CommonCreateFollowEffectComponent.s_RuntimeDataMap.Remove(key);
  }

  public List<EffectData> EffectDatas => (List<EffectData>) null;

  public override bool IsStateless => true;

  public override void OnEnter(BaseUnit context)
  {
    if (context == null)
      return;
    int uid = context.UID;
    using (CommonCreateFollowEffectComponent.s_PreparePerfMarker.Auto())
    {
      SharedPInt effectId = this.effectID;
      if ((effectId != null ? effectId.GetValue(uid) : 0) == 0)
        return;
      CommonCreateFollowEffectComponent.RuntimeData runtimeData = this.GetOrAddRuntimeData(uid, this.GetHashCode());
      if (this.effectStartPos == null || this.effectRotation == null)
      {
        LogManager.LogError($"@策划 特效位置 或者旋转配置 为null {this.OwnerExcelID}");
      }
      else
      {
        BeUnit caster = CommonComponentBase.GetCasterFromContext(context);
        if (this.effectStartPos is CameraPos && caster != null && caster.IsNetworkedPlayer())
          return;
        if (runtimeData.CreateEffect == null)
        {
          runtimeData.EffectCompID = Singleton<EffectManager>.instance.EffectComUid;
          switch (this.Type)
          {
            case ComponentType.Entity:
              runtimeData.CreateEffect = (ICreateFollowEffectType) ReferencePool.Acquire<EntityCreate>();
              break;
            case ComponentType.SKill:
              runtimeData.CreateEffect = (ICreateFollowEffectType) ReferencePool.Acquire<SkillCreate>();
              break;
            case ComponentType.Buff:
              runtimeData.CreateEffect = (ICreateFollowEffectType) ReferencePool.Acquire<BuffCreate>();
              break;
            default:
              throw new ArgumentOutOfRangeException();
          }
        }
        SharedPBool isEntityScale = this.isEntityScale;
        if ((isEntityScale != null ? (isEntityScale.GetValue(uid) ? 1 : 0) : 0) != 0)
        {
          switch (this.Type)
          {
            case ComponentType.Entity:
              this.scale.SetVector(uid, 1f, 1f, 1f);
              break;
            case ComponentType.SKill:
              LogManager.LogError($"@策划 创建跟随位置特效组件:创造者是技能{this.OwnerExcelID}，读取不到实体");
              return;
            case ComponentType.Buff:
              LogManager.LogError($"@策划 创建跟随位置特效组件:创造者是buff{this.OwnerExcelID}，读取不到实体");
              return;
          }
        }
        if (this.effectStartPos is IDynamicGroup effectStartPos)
        {
          foreach (Tuple<BeUnit, GameObject> tuple in effectStartPos.ForeachEveryOne(uid))
          {
            Tuple<BeUnit, GameObject> val = tuple;
            Action<EffectObject> showCallback = (Action<EffectObject>) (obj => this.OnEffectShow(obj, runtimeData, context, caster, val.Item1, val.Item2));
            EffectCompose compose;
            if (this.CreateFollowEffectCompose(uid, context, caster, runtimeData, true, val.Item1, val.Item2, showCallback, out compose))
              runtimeData.CreateEffect.CreateFollowEffect(context, runtimeData.EffectCompID, compose, this.buffRefreshBehaviour);
          }
        }
        else
        {
          if (runtimeData.CachedEffectShowCallback == null)
            runtimeData.CachedEffectShowCallback = (Action<EffectObject>) (obj => this.OnEffectShow(obj, runtimeData, context, caster, (BeUnit) null, (GameObject) null));
          EffectCompose compose;
          if (!this.CreateFollowEffectCompose(uid, context, caster, runtimeData, false, (BeUnit) null, (GameObject) null, runtimeData.CachedEffectShowCallback, out compose))
            return;
          runtimeData.CreateEffect.CreateFollowEffect(context, runtimeData.EffectCompID, compose, this.buffRefreshBehaviour);
        }
      }
    }
  }

  public override void OnRuntimeExit(int uid)
  {
    CommonCreateFollowEffectComponent.RuntimeData runtimeData = this.GetRuntimeData(uid, this.GetHashCode());
    if (runtimeData == null)
      return;
    runtimeData.Clear();
    this.RemoveRuntimeData(uid, this.GetHashCode());
  }

  public override bool OnEnter()
  {
    this.OnEnter(this.Self);
    return true;
  }

  public override bool OnExit()
  {
    this.OnRuntimeExit(this.UID);
    return true;
  }

  private bool CreateFollowEffectCompose(
    int uid,
    BaseUnit self,
    BeUnit caster,
    CommonCreateFollowEffectComponent.RuntimeData runtimeData,
    bool multUnit,
    BeUnit _beUnit,
    GameObject beObj,
    Action<EffectObject> showCallback,
    out EffectCompose compose)
  {
    SharedPInt effectId = this.effectID;
    int num1 = effectId != null ? effectId.GetValue(uid) : 0;
    if (num1 == 0)
    {
      LogManager.LogError($"@策划【创建跟随位置特效组件】effectID = 0 ,CHECK ID:[{this.OwnerExcelID}]");
      compose = new EffectCompose();
      return false;
    }
    CommonCreateFollowEffectComponent.FollowDataStruct followDataStruct = multUnit ? this.GetListFollowData(uid, self, caster, _beUnit, beObj, out bool _) : this.GetFollowData(uid, self, caster);
    SkinnedMeshRenderer meshRenderer = this.GetMeshRenderer(uid);
    SharedPBool independentLife1 = this.independentLife;
    GameObject gameObject = (independentLife1 != null ? (independentLife1.GetValue(uid) ? 1 : 0) : 0) == 0 ? followDataStruct.gameObject : (GameObject) null;
    SharedPBool ignoreGlobalTimeScale = this.IgnoreGlobalTimeScale;
    bool flag = ignoreGlobalTimeScale != null && ignoreGlobalTimeScale.GetValue(uid);
    Vector3 vector3 = this.scale.GetValue(uid);
    if (followDataStruct.scale != Vector3.one)
      vector3 = new Vector3(vector3.x * followDataStruct.scale.x, vector3.y * followDataStruct.scale.y, vector3.z * followDataStruct.scale.z);
    if (this.scaleUnit?.GetValue(uid) != null && !this.scaleUnit.GetValue(uid).Invalid())
    {
      BeUnit beUnit = this.scaleUnit.GetValue(uid);
      float num2 = !((UnityEngine.Object) beUnit.beObject == (UnityEngine.Object) null) ? (this.pointType == TPSData.PointType.Null ? beUnit.beObject.transform.localScale.x : IEffectStartPos.MultPointScale(beUnit, this.pointType).x) : 1f;
      vector3 *= num2;
    }
    else
    {
      SharedPBool useCreatorScale = this.useCreatorScale;
      if ((useCreatorScale != null ? (useCreatorScale.GetValue(uid) ? 1 : 0) : 0) != 0 && caster != null && (UnityEngine.Object) caster.beObject != (UnityEngine.Object) null)
      {
        float num3 = this.pointType == TPSData.PointType.Null ? caster.beObject.transform.localScale.x : IEffectStartPos.MultPointScale(caster, this.pointType).x;
        vector3 *= num3;
      }
    }
    if (_beUnit != null && (UnityEngine.Object) _beUnit.beObject != (UnityEngine.Object) null)
      vector3 *= _beUnit.beObject.GetEffectScale();
    else if (followDataStruct.followUnit != null && (UnityEngine.Object) followDataStruct.followUnit.beObject != (UnityEngine.Object) null)
      vector3 *= followDataStruct.followUnit.beObject.GetEffectScale();
    if (runtimeData.CachedEffectShowCallback == null)
      runtimeData.CachedEffectShowCallback = (Action<EffectObject>) (obj => this.OnEffectShow(obj, runtimeData, self, caster, (BeUnit) null, (GameObject) null));
    SharedPFloat effectTime = this.effectTime;
    float num4 = effectTime != null ? effectTime.GetValue(uid) : 0.0f;
    compose = default;
    ref EffectCompose local1 = ref compose;
    EffectCompose effectCompose1 = new EffectCompose();
    effectCompose1.ExcelID = num1;
    effectCompose1.Position = followDataStruct.postion;
    effectCompose1.Rotation = followDataStruct.rot;
    effectCompose1.Scale = vector3;
    effectCompose1.Independent = false;
    ref EffectCompose local2 = ref effectCompose1;
    SharedPBool independentLife2 = this.independentLife;
    int num5 = independentLife2 != null ? (independentLife2.GetValue(uid) ? 1 : 0) : 0;
    local2.independentLife = num5 != 0;
    effectCompose1.ForceFollow = true;
    effectCompose1.Parent = gameObject;
    effectCompose1.ForceFollowObject = followDataStruct.gameObject;
    effectCompose1.FollowUnit = followDataStruct.followUnit;
    effectCompose1.PosOffset = followDataStruct.offset;
    effectCompose1.ForceFollowTeam = this.effectStartPos is GetTeamPos;
    ref EffectCompose local3 = ref effectCompose1;
    SharedPBool childFollow = this.childFollow;
    int num6 = childFollow != null ? (childFollow.GetValue(uid) ? 1 : 0) : 0;
    local3.ChildFollow = num6 != 0;
    effectCompose1.DurationTime = (double) num4 == -1.0 ? -1f : num4 / 1000f;
    effectCompose1.OriginalCreator = caster;
    ref EffectCompose local4 = ref effectCompose1;
    SharedPBool followRotation = this.followRotation;
    int num7 = followRotation != null ? (followRotation.GetValue(uid) ? 1 : 0) : 0;
    local4.FollowRotation = num7 != 0;
    effectCompose1.FollowRchild = this.FollowRchild?.GetValue(uid) ?? (GameObject) null;
    ref EffectCompose local5 = ref effectCompose1;
    SharedPBool needRotationOffset = this.NeedRotationOffset;
    int num8 = needRotationOffset != null ? (needRotationOffset.GetValue(uid) ? 1 : 0) : 0;
    local5.NeedRotationOffset = num8 != 0;
    effectCompose1.SMR = meshRenderer;
    effectCompose1.entityShowCBFun = showCallback;
    effectCompose1.IgnoreGlobalTimeScale = flag;
    ref EffectCompose local6 = ref effectCompose1;
    SharedPFloat speed = this.Speed;
    double num9 = speed != null ? (double) speed.GetValue(uid) : 1.0;
    local6.Speed = (float) num9;
    ref EffectCompose local7 = ref effectCompose1;
    SharedPBool delayDestroyIsFollow = this.DelayDestroyIsFollow;
    int num10 = delayDestroyIsFollow != null ? (delayDestroyIsFollow.GetValue(uid) ? 1 : 0) : 0;
    local7.DelayDestroyIsFollow = num10 != 0;
    ref EffectCompose local8 = ref effectCompose1;
    SharedPBool distanceCheck = this.DistanceCheck;
    int num11 = distanceCheck != null ? (distanceCheck.GetValue(uid) ? 1 : 0) : 0;
    local8.DistanceCheck = num11 != 0;
    ref EffectCompose local9 = ref effectCompose1;
    SharedPFloat distance = this.Distance;
    double num12 = distance != null ? (double) distance.GetValue(uid) : 0.0;
    local9.Distance = (float) num12;
    ref EffectCompose local10 = ref effectCompose1;
    SharedPBool followScale = this.FollowScale;
    int num13 = followScale != null ? (followScale.GetValue(uid) ? 1 : 0) : 0;
    local10.FollowScale = num13 != 0;
    ref EffectCompose local11 = ref effectCompose1;
    SharedPBool useCreatorScale1 = this.useCreatorScale;
    int num14 = useCreatorScale1 != null ? (useCreatorScale1.GetValue(uid) ? 1 : 0) : 0;
    local11.FollowCreatorScale = num14 != 0;
    ref EffectCompose local12 = ref effectCompose1;
    SharedPBool visibleWithCreator = this.VisibleWithCreator;
    int num15 = visibleWithCreator != null ? (visibleWithCreator.GetValue(uid) ? 1 : 0) : 0;
    local12.VisibleWithCreator = num15 != 0;
    EffectCompose effectCompose2 = effectCompose1;
    local1 = effectCompose2;
    return true;
  }

  private void OnEffectShow(
    EffectObject effectObj,
    CommonCreateFollowEffectComponent.RuntimeData runtimeData,
    BaseUnit self,
    BeUnit caster,
    BeUnit currentBeUnit,
    GameObject currentBeObj)
  {
    if ((UnityEngine.Object) effectObj == (UnityEngine.Object) null || self == null || self is BeUnit beUnit && beUnit.Invalid())
      return;
    this.audioComponent?.PostAudioEvent(caster != null ? caster.ExcelID : 16100038, effectObj.gameObject);
    this.operationAfterCreate?.Invoke(effectObj, (CommonComponentBase) this, caster);
    bool isValid;
    CommonCreateFollowEffectComponent.FollowDataStruct listFollowData = this.GetListFollowData(runtimeData.UID, self, caster, currentBeUnit, currentBeObj, out isValid, true);
    if (!isValid || (UnityEngine.Object) listFollowData.gameObject == (UnityEngine.Object) null)
      return;
    effectObj.transform.position = listFollowData.postion;
    effectObj.posOffset = listFollowData.offset;
    effectObj.ResetFollowRotOffset(listFollowData.rot);
  }

  private CommonCreateFollowEffectComponent.FollowDataStruct GetFollowData(
    int uid,
    BaseUnit self,
    BeUnit caster)
  {
    ComponentData componentData1 = new ComponentData();
    componentData1.UID = uid;
    componentData1.OwnerExcelID = this.OwnerExcelID;
    componentData1.Type = this.Type;
    componentData1.Self = self;
    componentData1.Caster = caster;
    componentData1.Owner = CommonComponentBase.GetOwnerFromContext(self, this.Type);
    ref ComponentData local = ref componentData1;
    SharedPBool reversePos = this.ReversePos;
    int num = reversePos != null ? (reversePos.GetValue(uid) ? 1 : 0) : 0;
    local.reversePos = num != 0;
    ComponentData componentData2 = componentData1;
    SharedPVector3 effectPositionOffset1 = this.effectPositionOffset;
    Vector3 offsetPos = effectPositionOffset1 != null ? effectPositionOffset1.GetValue(uid) : Vector3.zero;
    Vector3 effectPos = this.effectStartPos.GetEffectPos(componentData2, ref offsetPos);
    Quaternion effectRotation = this.effectRotation.GetEffectRotation(componentData2);
    GameObject followObj = this.effectStartPos.GetFollowObj(componentData2);
    BeUnit followUnit = this.effectStartPos.GetFollowUnit(componentData2);
    Vector3 followScale = this.effectStartPos.GetFollowScale(componentData2);
    this.afterRotFunc?.ChangeRotation(ref effectRotation);
    SharedPBool useWorldOffset = this.useWorldOffset;
    if ((useWorldOffset != null ? (useWorldOffset.GetValue(uid) ? 1 : 0) : 0) != 0)
    {
      SharedPVector3 effectPositionOffset2 = this.effectPositionOffset;
      offsetPos = effectPositionOffset2 != null ? effectPositionOffset2.GetValue(uid) : Vector3.zero;
    }
    return new CommonCreateFollowEffectComponent.FollowDataStruct(followObj, effectPos, offsetPos, followScale, effectRotation, followUnit);
  }

  private CommonCreateFollowEffectComponent.FollowDataStruct GetListFollowData(
    int uid,
    BaseUnit self,
    BeUnit caster,
    BeUnit beUnit,
    GameObject obj,
    out bool isValid,
    bool checkValid = false)
  {
    isValid = true;
    ComponentType contextType = CommonComponentBase.GetContextType(self);
    ComponentData componentData1 = new ComponentData();
    componentData1.UID = uid;
    componentData1.OwnerExcelID = this.OwnerExcelID;
    componentData1.Type = contextType;
    componentData1.Self = self;
    componentData1.Caster = caster;
    componentData1.Owner = CommonComponentBase.GetOwnerFromContext(self, contextType);
    ref ComponentData local = ref componentData1;
    SharedPBool reversePos = this.ReversePos;
    int num = reversePos != null ? (reversePos.GetValue(uid) ? 1 : 0) : 0;
    local.reversePos = num != 0;
    ComponentData componentData2 = componentData1;
    SharedPVector3 effectPositionOffset1 = this.effectPositionOffset;
    Vector3 offsetPos = effectPositionOffset1 != null ? effectPositionOffset1.GetValue(uid) : Vector3.zero;
    Vector3 postion = Vector3.zero;
    Vector3 scale = Vector3.zero;
    Quaternion rotation = Quaternion.identity;
    BeUnit followUnit = (BeUnit) null;
    GameObject gameObject = (GameObject) null;
    if (checkValid && (!this.effectStartPos.CheckIsValid(componentData2) || !this.effectRotation.CheckIsValid(componentData2)))
    {
      isValid = false;
      return new CommonCreateFollowEffectComponent.FollowDataStruct();
    }
    if (this.effectStartPos is IDynamicGroup effectStartPos)
    {
      foreach (Tuple<Vector3, GameObject, Vector3, BeUnit, Vector3> tuple in effectStartPos.EnumerateUnit(componentData2, offsetPos, beUnit, obj))
      {
        if ((UnityEngine.Object) tuple.Item2 != (UnityEngine.Object) null)
        {
          postion = tuple.Item1 - tuple.Item3;
          rotation = (Quaternion) quaternion.identity;
          followUnit = tuple.Item4;
          gameObject = tuple.Item2;
          scale = tuple.Item5;
        }
      }
    }
    else
    {
      postion = this.effectStartPos.GetEffectPos(componentData2, ref offsetPos);
      rotation = this.effectRotation.GetEffectRotation(componentData2);
      gameObject = this.effectStartPos.GetFollowObj(componentData2);
      followUnit = this.effectStartPos.GetFollowUnit(componentData2);
      scale = this.effectStartPos.GetFollowScale(componentData2);
    }
    this.afterRotFunc?.ChangeRotation(ref rotation);
    SharedPBool useWorldOffset = this.useWorldOffset;
    if ((useWorldOffset != null ? (useWorldOffset.GetValue(uid) ? 1 : 0) : 0) != 0)
    {
      SharedPVector3 effectPositionOffset2 = this.effectPositionOffset;
      offsetPos = effectPositionOffset2 != null ? effectPositionOffset2.GetValue(uid) : Vector3.zero;
    }
    return new CommonCreateFollowEffectComponent.FollowDataStruct(gameObject, postion, offsetPos, scale, rotation, followUnit);
  }

  private SkinnedMeshRenderer GetMeshRenderer(int uid)
  {
    if (this.isTransferMesh == null || !this.isTransferMesh.GetValue(uid))
      return (SkinnedMeshRenderer) null;
    if ((this.meshUnit?.GetValue(uid)?.Invalid() ?? true) != false)
      return (SkinnedMeshRenderer) null;
    SharedPString meshName = this.meshName;
    if ((meshName != null ? (meshName.GetValue(uid).StringIsNull() ? 1 : 0) : 1) != 0)
      return (SkinnedMeshRenderer) null;
    GameObject gameObject = this.meshUnit.GetValue(uid).beObject.GetPointObjByName(this.meshName.GetValue(uid));
    if (!(bool) (UnityEngine.Object) gameObject)
    {
      foreach (Transform transform in this.meshUnit.GetValue(uid).beObject.transform)
      {
        if (transform.name.Equals(this.meshName.GetValue(uid)))
        {
          gameObject = transform.gameObject;
          break;
        }
      }
    }
    return !(bool) (UnityEngine.Object) gameObject ? (SkinnedMeshRenderer) null : GameObjectExtensions.GetCachedComponent<SkinnedMeshRenderer>(gameObject);
  }

  private class RuntimeData
  {
    public int UID;
    public int ComponentHash;
    public ICreateFollowEffectType CreateEffect;
    public int EffectCompID = -1;
    public Action<EffectObject> CachedEffectShowCallback;
    public BeUnit CurrentBeUnit;
    public GameObject CurrentBeObj;

    public void Clear()
    {
      if (this.CreateEffect != null)
      {
        ((IReference) this.CreateEffect).Clear();
        ReferencePool.Release((IReference) this.CreateEffect);
        this.CreateEffect = (ICreateFollowEffectType) null;
      }
      this.EffectCompID = -1;
      this.CachedEffectShowCallback = (Action<EffectObject>) null;
      this.CurrentBeUnit = (BeUnit) null;
      this.CurrentBeObj = (GameObject) null;
    }
  }

  public struct FollowDataStruct(
    GameObject gameObject,
    Vector3 postion,
    Vector3 offset,
    Vector3 scale,
    Quaternion rot,
    BeUnit followUnit)
  {
    public GameObject gameObject = gameObject;
    public Vector3 postion = postion;
    public Vector3 offset = offset;
    public Vector3 scale = scale;
    public Quaternion rot = rot;
    public BeUnit followUnit = followUnit;
  }
}

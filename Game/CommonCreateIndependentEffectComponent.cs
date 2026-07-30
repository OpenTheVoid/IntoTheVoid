// Decompiled with JetBrains decompiler
// Type: CommonCreateIndependentEffectComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Sirenix.OdinInspector;
using System;
using System.Collections;
using TPS.RunTime;
using TPSFramework;
using UnityEngine;

#nullable disable
public class CommonCreateIndependentEffectComponent : CommonComponentBase
{
  public SharedPInt effectID;
  public IEffectStartPos effectStartPos;
  public IChangeEffectAfterCreate operationAfterCreate;
  public SharedPVector3 effectPositionOffset;
  public SharedPBool useWorldOffset;
  public IEffectRotation effectRotation;
  public IEntityGetAfterRotation afterRotFunc;
  public SharedPFloat effectTime;
  public DynSharedPFixedVector3 scale;
  public SharedPBool isEntityScale;
  public SharedPBool independentLife;
  public SharedPBool isTransferMesh;
  public SharedPBeUnit meshUnit;
  public SharedPString meshName;
  public CommonPlayAudioComponent.IAudioComponent audioComponent;
  public SharedPBool IgnoreGlobalTimeScale;
  public SharedPFloat EffectSpeed;
  public SharedPBool DistanceCheck;
  public SharedPFloat Distance;
  public SharedPBool ReversePos;
  public SharedPBool useCreatorScale;
  public SharedPBeUnit scaleUnit;

  public override void EditorInit()
  {
    this.effectID = SharedPInt.Acquire();
    this.effectTime = SharedPFloat.EditorAcquire(-1f);
    this.scale = DynSharedPFixedVector3.EditorAcquireOne();
    this.isEntityScale = SharedPBool.Acquire();
    this.independentLife = SharedPBool.Acquire();
    this.effectPositionOffset = SharedPVector3.Acquire();
    this.effectStartPos = (IEffectStartPos) new GetEntityPos();
    this.effectRotation = (IEffectRotation) new GetIdentityRotation();
    this.IgnoreGlobalTimeScale = SharedPBool.Acquire();
    this.useWorldOffset = SharedPBool.Acquire();
    this.ReversePos = SharedPBool.Acquire();
    this.ReversePos.Value = true;
  }

  public override void OnAwake(int uid)
  {
    this.effectID?.SafeSetReferenceID(uid);
    this.effectStartPos?.SafeSetReferenceID(uid);
    this.operationAfterCreate?.SafeSetReferenceID(uid);
    this.effectTime?.SafeSetReferenceID(uid);
    this.scale?.SafeSetReferenceID(uid);
    this.isEntityScale?.SafeSetReferenceID(uid);
    this.afterRotFunc?.SafeSetReferenceID(uid);
    this.effectPositionOffset?.SafeSetReferenceID(uid);
    this.effectRotation?.SafeSetReferenceID(uid);
    this.isTransferMesh?.SafeSetReferenceID(uid);
    this.meshUnit?.SafeSetReferenceID(uid);
    this.meshName?.SafeSetReferenceID(uid);
    this.useWorldOffset?.SafeSetReferenceID(uid);
    this.independentLife?.SafeSetReferenceID(uid);
    this.audioComponent?.SafeSetReferenceID(uid);
    this.IgnoreGlobalTimeScale?.SafeSetReferenceID(uid);
    this.EffectSpeed?.SafeSetReferenceID(uid);
    this.DistanceCheck?.SafeSetReferenceID(uid);
    this.Distance?.SafeSetReferenceID(uid);
    this.ReversePos?.SafeSetReferenceID(uid);
    this.useCreatorScale?.SafeSetReferenceID(uid);
    this.scaleUnit?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonCreateIndependentEffectComponent independentEffectComponent = ReferencePool.Acquire<CommonCreateIndependentEffectComponent>();
    independentEffectComponent.effectID = this.effectID?.Copy();
    independentEffectComponent.effectStartPos = this.effectStartPos?.Copy();
    independentEffectComponent.operationAfterCreate = this.operationAfterCreate?.Copy();
    independentEffectComponent.effectRotation = this.effectRotation?.Copy();
    independentEffectComponent.afterRotFunc = this.afterRotFunc?.Copy();
    independentEffectComponent.effectTime = this.effectTime?.Copy();
    independentEffectComponent.isEntityScale = this.isEntityScale?.Copy();
    independentEffectComponent.scale = (DynSharedPFixedVector3) this.scale?.Copy();
    independentEffectComponent.effectPositionOffset = this.effectPositionOffset?.Copy();
    independentEffectComponent.isTransferMesh = this.isTransferMesh?.Copy();
    independentEffectComponent.meshUnit = this.meshUnit?.Copy();
    independentEffectComponent.meshName = this.meshName?.Copy();
    independentEffectComponent.useWorldOffset = this.useWorldOffset?.Copy();
    independentEffectComponent.independentLife = this.independentLife?.Copy();
    independentEffectComponent.audioComponent = this.audioComponent?.Copy();
    independentEffectComponent.IgnoreGlobalTimeScale = this.IgnoreGlobalTimeScale?.Copy();
    independentEffectComponent.EffectSpeed = this.EffectSpeed?.Copy();
    independentEffectComponent.DistanceCheck = this.DistanceCheck?.Copy();
    independentEffectComponent.Distance = this.Distance?.Copy();
    independentEffectComponent.ReversePos = this.ReversePos?.Copy();
    independentEffectComponent.useCreatorScale = this.useCreatorScale?.Copy();
    independentEffectComponent.scaleUnit = this.scaleUnit?.Copy();
    return (IComponent) independentEffectComponent;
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
    SharedPBool isEntityScale = this.isEntityScale;
    if (isEntityScale != null)
      ((IReference) isEntityScale).Release();
    DynSharedPFixedVector3 scale = this.scale;
    if (scale != null)
      ((IReference) scale).Release();
    SharedPVector3 effectPositionOffset = this.effectPositionOffset;
    if (effectPositionOffset != null)
      ((IReference) effectPositionOffset).Release();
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
    SharedPBool independentLife = this.independentLife;
    if (independentLife != null)
      ((IReference) independentLife).Release();
    CommonPlayAudioComponent.IAudioComponent audioComponent = this.audioComponent;
    if (audioComponent != null)
      ((IReference) audioComponent).Release();
    SharedPBool ignoreGlobalTimeScale = this.IgnoreGlobalTimeScale;
    if (ignoreGlobalTimeScale != null)
      ((IReference) ignoreGlobalTimeScale).Release();
    SharedPFloat effectSpeed = this.EffectSpeed;
    if (effectSpeed != null)
      ((IReference) effectSpeed).Release();
    SharedPFloat distance = this.Distance;
    if (distance != null)
      ((IReference) distance).Release();
    SharedPBool reversePos = this.ReversePos;
    if (reversePos != null)
      ((IReference) reversePos).Release();
    SharedPBool useCreatorScale = this.useCreatorScale;
    if (useCreatorScale != null)
      ((IReference) useCreatorScale).Release();
    SharedPBeUnit scaleUnit = this.scaleUnit;
    if (scaleUnit == null)
      return;
    ((IReference) scaleUnit).Release();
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
    System.Type[] typeArray = new System.Type[9]
    {
      typeof (GetOriginalCreatorPos),
      typeof (DynamicPos),
      typeof (DynamicTarger),
      typeof (DynamicTargetGroup),
      typeof (GetEntityPos),
      typeof (GetEntityTriggerPos),
      typeof (GetEntityBeCollidedPos),
      typeof (GetEntityCurCollisionPos),
      typeof (DynamicGameobjGroup)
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

  public override bool IsStateless => true;

  public override bool OnEnter()
  {
    base.OnEnter(this.Self);
    return true;
  }

  public override void OnEnter(BaseUnit context)
  {
    if (context == null)
      return;
    int uid = context.UID;
    ComponentData componentData1 = new ComponentData();
    componentData1.UID = uid;
    componentData1.OwnerExcelID = this.OwnerExcelID;
    componentData1.Type = this.Type;
    componentData1.Self = context;
    componentData1.Caster = CommonComponentBase.GetCasterFromContext(context);
    componentData1.Owner = CommonComponentBase.GetOwnerFromContext(context, this.Type);
    ref ComponentData local1 = ref componentData1;
    SharedPBool reversePos = this.ReversePos;
    int num1 = reversePos != null ? (reversePos.GetValue(uid) ? 1 : 0) : 0;
    local1.reversePos = num1 != 0;
    ComponentData componentData = componentData1;
    Vector3 sca = this.GetScale(uid, componentData);
    if (!this.CheckCondition(uid, componentData, sca))
      return;
    SharedPFloat effectTime = this.effectTime;
    float num2 = effectTime != null ? effectTime.GetValue(uid) : 0.0f;
    (Vector3, Vector3, Quaternion) effectData = this.GetEffectData(uid, componentData, out bool _);
    Vector3 vector3_1 = effectData.Item2;
    Vector3 vector3_2 = effectData.Item1;
    Quaternion quaternion = effectData.Item3;
    Vector3 followScale = this.effectStartPos.GetFollowScale(componentData);
    sca = new Vector3(sca.x * followScale.x, sca.y * followScale.y, sca.z * followScale.z);
    SharedPBool ignoreGlobalTimeScale = this.IgnoreGlobalTimeScale;
    bool flag = ignoreGlobalTimeScale != null && ignoreGlobalTimeScale.GetValue(uid);
    SharedPFloat effectSpeed = this.EffectSpeed;
    float num3 = effectSpeed != null ? effectSpeed.GetValue(uid) : 1f;
    SkinnedMeshRenderer meshRenderer = this.GetMeshRenderer(uid, componentData);
    BeUnit currentCaster = componentData.Caster;
    CommonPlayAudioComponent.IAudioComponent currentAudioComponent = this.audioComponent;
    IChangeEffectAfterCreate currentOperation = this.operationAfterCreate;
    CommonCreateIndependentEffectComponent currentComponent = this;
    EffectCompose effectCompose = new EffectCompose();
    effectCompose.ExcelID = this.effectID.GetValue(uid);
    effectCompose.Position = vector3_2;
    effectCompose.PosOffset = vector3_1;
    effectCompose.Rotation = quaternion;
    effectCompose.Scale = sca;
    effectCompose.Independent = true;
    effectCompose.ForceFollow = false;
    effectCompose.DurationTime = num2 / 1000f;
    effectCompose.OriginalCreator = componentData.Caster;
    effectCompose.FollowRotation = false;
    effectCompose.SMR = meshRenderer;
    effectCompose.entityShowCBFun = new Action<EffectObject>(EntityShowCbFun);
    effectCompose.IgnoreGlobalTimeScale = flag;
    effectCompose.Speed = num3;
    ref EffectCompose local2 = ref effectCompose;
    SharedPBool distanceCheck = this.DistanceCheck;
    int num4 = distanceCheck != null ? (distanceCheck.GetValue(uid) ? 1 : 0) : 0;
    local2.DistanceCheck = num4 != 0;
    ref EffectCompose local3 = ref effectCompose;
    SharedPFloat distance = this.Distance;
    double num5 = distance != null ? (double) distance.GetValue(uid) : 0.0;
    local3.Distance = (float) num5;
    EffectCompose compose = effectCompose;
    EffectData effectByIdAsync = Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose);
    if (effectByIdAsync == null)
      return;
    if (context is EntityUnit entityUnit)
    {
      SharedPBool independentLife = this.independentLife;
      if ((independentLife != null ? (independentLife.GetValue(uid) ? 1 : 0) : 0) == 0)
        entityUnit.AddEffect(effectByIdAsync);
      else
        Singleton<EffectManager>.instance.AddIndependentEffects(context, currentCaster, this.effectID.GetValue(uid), effectByIdAsync, this.Type);
    }
    else
    {
      SharedPBool independentLife = this.independentLife;
      if ((independentLife != null ? (independentLife.GetValue(uid) ? 1 : 0) : 0) == 0)
      {
        int effectComUid = Singleton<EffectManager>.instance.EffectComUid;
        Singleton<EffectManager>.instance.AddUnIndependentEffects(context, currentCaster, this.effectID.GetValue(uid), effectComUid, effectByIdAsync, this.Type);
      }
      else
        Singleton<EffectManager>.instance.AddIndependentEffects(context, currentCaster, this.effectID.GetValue(uid), effectByIdAsync, this.Type);
    }

    void EntityShowCbFun(EffectObject effectObject)
    {
      if ((UnityEngine.Object) effectObject == (UnityEngine.Object) null || context == null || context is BeUnit beUnit && beUnit.Invalid())
        return;
      BeUnit beUnit2 = currentCaster;
      int castID = beUnit2 != null ? beUnit2.ExcelID : 16100038;
      currentAudioComponent?.PostAudioEvent(castID, effectObject.gameObject);
      currentOperation?.Invoke(effectObject, (CommonComponentBase) currentComponent, currentCaster);
      Vector3 vector3 = sca;
      bool isValid;
      (Vector3, Vector3, Quaternion) effectData = this.GetEffectData(uid, componentData, out isValid, true);
      if (!isValid)
        return;
      effectObject.transform.position = effectData.Item1;
      effectObject.posOffset = effectData.Item2;
      effectObject.ResetFollowRotOffset(effectData.Item3);
      effectObject.CachedTransform.localScale = vector3;
    }
  }

  private bool CheckCondition(int uid, ComponentData componentData, Vector3 scale)
  {
    if (scale == Vector3.zero || componentData.Self == null || this.effectID == null || this.effectID.GetValue(uid) <= 0)
      return false;
    if (this.effectStartPos != null && this.effectRotation != null)
      return true;
    LogManager.LogError($"@策划 [创建固定位置特效组件] id:{this.OwnerExcelID} 特效位置或者旋转配置为null。特效ID:{this.effectID}。创建ID:{componentData.Self.ExcelID}");
    return false;
  }

  private (Vector3, Vector3, Quaternion) GetEffectData(
    int uid,
    ComponentData componentData,
    out bool isValid,
    bool checkValid = false)
  {
    isValid = true;
    if (checkValid && (!this.effectStartPos.CheckIsValid(componentData) || !this.effectRotation.CheckIsValid(componentData)))
    {
      isValid = false;
      return default;
    }
    SharedPVector3 effectPositionOffset1 = this.effectPositionOffset;
    Vector3 offsetPos = effectPositionOffset1 != null ? effectPositionOffset1.GetValue(uid) : Vector3.zero;
    Vector3 effectPos = this.effectStartPos.GetEffectPos(componentData, ref offsetPos);
    Quaternion effectRotation = this.effectRotation.GetEffectRotation(componentData);
    this.afterRotFunc?.ChangeRotation(ref effectRotation);
    SharedPBool useWorldOffset = this.useWorldOffset;
    if ((useWorldOffset != null ? (useWorldOffset.GetValue(uid) ? 1 : 0) : 0) != 0)
    {
      SharedPVector3 effectPositionOffset2 = this.effectPositionOffset;
      offsetPos = effectPositionOffset2 != null ? effectPositionOffset2.GetValue(uid) : Vector3.zero;
    }
    Vector3 vector3 = offsetPos;
    Quaternion quaternion = effectRotation;
    return (effectPos, vector3, quaternion);
  }

  private Vector3 GetScale(int uid, ComponentData componentData)
  {
    DynSharedPFixedVector3 scale1 = this.scale;
    Vector3 scale2 = scale1 != null ? scale1.GetValue(uid) : Vector3.one;
    if (this.isEntityScale != null && this.isEntityScale.GetValue(uid))
    {
      switch (this.Type)
      {
        case ComponentType.Entity:
          if (componentData.Self is EntityUnit self)
          {
            scale2 = self.beObject.transform.localScale;
            break;
          }
          break;
        case ComponentType.SKill:
          LogManager.LogError($"@策划 创建固定位置特效组件:创造者是技能{componentData.Self.ExcelID}，读取不到实体");
          break;
        case ComponentType.Buff:
          LogManager.LogError($"@策划 创建固定位置特效组件:创造者是buff{componentData.Self.ExcelID}，读取不到实体");
          break;
      }
    }
    if (this.scaleUnit?.GetValue(uid) != null && !this.scaleUnit.GetValue(uid).Invalid())
    {
      BeObject beObject = this.scaleUnit.GetValue(uid).beObject;
      float num = beObject != null ? beObject.GetEffectScale() : 1f;
      scale2 *= num;
    }
    else
    {
      SharedPBool useCreatorScale = this.useCreatorScale;
      if ((useCreatorScale != null ? (useCreatorScale.GetValue(uid) ? 1 : 0) : 0) != 0 && componentData.Caster != null && (UnityEngine.Object) componentData.Caster.beObject != (UnityEngine.Object) null)
      {
        float x = componentData.Caster.beObject.transform.localScale.x;
        scale2 *= x;
      }
    }
    return scale2;
  }

  private SkinnedMeshRenderer GetMeshRenderer(int uid, ComponentData componentData)
  {
    if (this.isTransferMesh == null || !this.isTransferMesh.GetValue(uid))
      return (SkinnedMeshRenderer) null;
    BeUnit beUnit = this.meshUnit?.GetValue(uid);
    if ((beUnit != null ? (beUnit.Invalid() ? 1 : 0) : 1) != 0)
      return (SkinnedMeshRenderer) null;
    string str = this.meshName?.GetValue(uid);
    if (str.StringIsNull())
      return (SkinnedMeshRenderer) null;
    GameObject gameObject = beUnit.beObject.GetPointObjByName(str);
    if (!(bool) (UnityEngine.Object) gameObject)
    {
      foreach (Transform transform in beUnit.beObject.transform)
      {
        if (transform.name.Equals(str))
        {
          gameObject = transform.gameObject;
          break;
        }
      }
    }
    return !(bool) (UnityEngine.Object) gameObject ? (SkinnedMeshRenderer) null : gameObject.GetComponent<SkinnedMeshRenderer>();
  }
}

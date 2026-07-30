// Decompiled with JetBrains decompiler
// Type: SetEntityEffectScaleAndPosComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Game;
using Sirenix.OdinInspector;
using Sirenix.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using TPS.RunTime;
using TPSFramework;
using UnityEngine;
using UnityEngine.Animations;

#nullable disable
public class SetEntityEffectScaleAndPosComponent : EntityComponentBase
{
  public SharedPInt m_EffectID;
  public SharedPBool m_IsSetScale;
  public SharedPVector3 m_Scale;
  public SharedPBool m_IsSetPos;
  public IEffectStartPos m_EffectStartPos;
  public TPS.RunTime.EffectType m_EffectType;
  private ComponentData componentData;

  public override void OnAwake(int uid)
  {
    this.m_EffectID?.SafeSetReferenceID(uid);
    this.m_IsSetScale?.SafeSetReferenceID(uid);
    this.m_Scale?.SafeSetReferenceID(uid);
    this.m_IsSetPos?.SafeSetReferenceID(uid);
    this.m_EffectStartPos?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    SetEntityEffectScaleAndPosComponent scaleAndPosComponent = ReferencePool.Acquire<SetEntityEffectScaleAndPosComponent>();
    scaleAndPosComponent.m_EffectID = this.m_EffectID?.Copy();
    scaleAndPosComponent.m_IsSetScale = this.m_IsSetScale?.Copy();
    scaleAndPosComponent.m_Scale = this.m_Scale?.Copy();
    scaleAndPosComponent.m_IsSetPos = this.m_IsSetPos?.Copy();
    scaleAndPosComponent.m_EffectStartPos = this.m_EffectStartPos?.Copy();
    scaleAndPosComponent.m_EffectType = this.m_EffectType;
    return (IComponent) scaleAndPosComponent;
  }

  public override void Clear()
  {
    SharedPInt effectId = this.m_EffectID;
    if (effectId != null)
      ((IReference) effectId).Release();
    SharedPBool isSetScale = this.m_IsSetScale;
    if (isSetScale != null)
      ((IReference) isSetScale).Release();
    SharedPVector3 scale = this.m_Scale;
    if (scale != null)
      ((IReference) scale).Release();
    SharedPBool isSetPos = this.m_IsSetPos;
    if (isSetPos != null)
      ((IReference) isSetPos).Release();
    IEffectStartPos effectStartPos = this.m_EffectStartPos;
    if (effectStartPos == null)
      return;
    ((IReference) effectStartPos).Release();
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

  public override bool OnEnter()
  {
    SharedPInt effectId = this.m_EffectID;
    if (effectId == null || effectId.Value <= 0)
      return false;
    List<int> entityUnitEffects = Singleton<EffectManager>.GetInstance().GetEntityUnitEffects((BaseUnit) this.m_Entity, this.m_EffectType, this.m_EffectID.Value);
    if (LinqExtensions.IsNullOrEmpty<int>((IList<int>) entityUnitEffects))
      return false;
    this.componentData.UID = this.UID;
    this.componentData.OwnerExcelID = this.OwnerExcelID;
    this.componentData.Type = this.Type;
    this.componentData.Self = (BaseUnit) this.m_Entity;
    this.componentData.Caster = this.m_Entity.OriginalCreator;
    this.componentData.Owner = (BeUnit) this.m_Entity;
    foreach (int uid in entityUnitEffects)
    {
      EffectData effectData = Singleton<EffectManager>.GetInstance().GetEffectData(uid);
      if (effectData != null && !((UnityEngine.Object) effectData.BeObject == (UnityEngine.Object) null))
      {
        SharedPBool isSetScale = this.m_IsSetScale;
        if ((isSetScale != null ? (isSetScale.Value ? 1 : 0) : 0) != 0 && this.m_Scale != null)
        {
          GameObjectExtensions.GetCachedComponent<ScaleConstraint>(effectData.BeObject.CachedTransform.gameObject).enabled = false;
          effectData.BeObject.CachedTransform.localScale = this.m_Scale.Value;
        }
        SharedPBool isSetPos = this.m_IsSetPos;
        if ((isSetPos != null ? (isSetPos.Value ? 1 : 0) : 0) != 0 && this.m_EffectStartPos != null)
        {
          Vector3 zero = Vector3.zero;
          Vector3 effectPos = this.m_EffectStartPos.GetEffectPos(this.componentData, ref zero);
          effectData.BeObject.CachedTransform.transform.position = effectPos;
        }
      }
    }
    return true;
  }

  public override bool OnExit() => true;
}

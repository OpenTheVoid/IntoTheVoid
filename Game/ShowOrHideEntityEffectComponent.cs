// Decompiled with JetBrains decompiler
// Type: ShowOrHideEntityEffectComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Sirenix.OdinInspector;
using Sirenix.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using TPS.RunTime;
using TPSFramework;
using UnityEngine;

#nullable disable
public class ShowOrHideEntityEffectComponent : EntityComponentBase
{
  public SharedPInt m_EffectID;
  public SharedPBool m_IsShow;
  public SharedPBool m_IsSetScale;
  public SharedPVector3 m_Scale;
  public SharedPBool m_IsSetPos;
  public IEffectStartPos m_EffectStartPos;
  public TPS.RunTime.EffectType m_EffectType;
  public CommonCreateIndependentEffectComponent m_CreateEffectComponent;
  private ComponentData componentData;

  public override void OnAwake(int uid)
  {
    this.m_EffectID?.SafeSetReferenceID(uid);
    this.m_IsShow?.SafeSetReferenceID(uid);
    this.m_IsSetScale?.SafeSetReferenceID(uid);
    this.m_Scale?.SafeSetReferenceID(uid);
    this.m_IsSetPos?.SafeSetReferenceID(uid);
    this.m_EffectStartPos?.SafeSetReferenceID(uid);
    if (this.m_CreateEffectComponent == null)
      return;
    this.m_CreateEffectComponent.UID = uid;
    this.m_CreateEffectComponent.OwnerExcelID = this.OwnerExcelID;
    this.m_CreateEffectComponent.OnAwake(uid);
  }

  public override IComponent Copy()
  {
    ShowOrHideEntityEffectComponent entityEffectComponent = ReferencePool.Acquire<ShowOrHideEntityEffectComponent>();
    entityEffectComponent.m_EffectID = this.m_EffectID?.Copy();
    entityEffectComponent.m_IsShow = this.m_IsShow?.Copy();
    entityEffectComponent.m_Scale = this.m_Scale?.Copy();
    entityEffectComponent.m_IsSetPos = this.m_IsSetPos?.Copy();
    entityEffectComponent.m_EffectStartPos = this.m_EffectStartPos?.Copy();
    entityEffectComponent.m_EffectType = this.m_EffectType;
    entityEffectComponent.m_CreateEffectComponent = (CommonCreateIndependentEffectComponent) this.m_CreateEffectComponent?.Copy();
    return (IComponent) entityEffectComponent;
  }

  public override void Clear()
  {
    SharedPInt effectId = this.m_EffectID;
    if (effectId != null)
      ((IReference) effectId).Release();
    SharedPBool isShow = this.m_IsShow;
    if (isShow != null)
      ((IReference) isShow).Release();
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
    if (effectStartPos != null)
      ((IReference) effectStartPos).Release();
    this.m_CreateEffectComponent?.Release();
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
    {
      Debug.LogError((object) "[ShowOrHideEntityEffectComponent] 配置ID有问题");
      return false;
    }
    if (this.m_IsShow == null)
    {
      Debug.LogError((object) "[ShowOrHideEntityEffectComponent] 配置有问题");
      return false;
    }
    this.componentData.UID = this.UID;
    this.componentData.OwnerExcelID = this.OwnerExcelID;
    this.componentData.Type = this.Type;
    this.componentData.Self = (BaseUnit) this.m_Entity;
    this.componentData.Caster = this.m_Entity.OriginalCreator;
    this.componentData.Owner = (BeUnit) this.m_Entity;
    bool flag = this.m_IsShow.Value;
    List<int> entityUnitEffects = Singleton<EffectManager>.GetInstance().GetEntityUnitEffects((BaseUnit) this.m_Entity, this.m_EffectType, this.m_EffectID.Value);
    if (!LinqExtensions.IsNullOrEmpty<int>((IList<int>) entityUnitEffects))
    {
      foreach (int uid in entityUnitEffects)
      {
        EffectData effectData = Singleton<EffectManager>.GetInstance().GetEffectData(uid);
        if (effectData != null)
        {
          if (flag)
            this.ShowEffect(effectData.BeObject);
          else
            effectData.BeObject.Visible = false;
        }
      }
    }
    else if (flag && this.m_CreateEffectComponent != null)
      this.m_CreateEffectComponent.OnEnter();
    return true;
  }

  private void ShowEffect(EffectObject effectObj)
  {
    effectObj.Visible = true;
    SharedPBool isSetScale = this.m_IsSetScale;
    if ((isSetScale != null ? (isSetScale.Value ? 1 : 0) : 0) != 0 && this.m_Scale != null)
      effectObj.transform.localScale = this.m_Scale.Value;
    SharedPBool isSetPos = this.m_IsSetPos;
    if ((isSetPos != null ? (isSetPos.Value ? 1 : 0) : 0) == 0 || this.m_EffectStartPos == null)
      return;
    Vector3 zero = Vector3.zero;
    Vector3 effectPos = this.m_EffectStartPos.GetEffectPos(this.componentData, ref zero);
    effectObj.CachedTransform.position = effectPos;
  }

  public override bool OnExit()
  {
    this.componentData.Self = (BaseUnit) null;
    this.componentData.Caster = (BeUnit) null;
    this.componentData.Owner = (BeUnit) null;
    this.componentData.OwnerExcelID = 0;
    this.m_CreateEffectComponent?.OnExit();
    return true;
  }
}

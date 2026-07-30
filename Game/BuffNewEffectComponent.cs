// Decompiled with JetBrains decompiler
// Type: BuffNewEffectComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using MEC;
using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.Battle;
using TPSFramework;
using Unity.Profiling;
using UnityEngine;

using Utility = TPS.RunTime.Utility;

#nullable disable
public class BuffNewEffectComponent : BuffComponentBase
{
  public SharedPInt m_EffectID;
  public SharedPBool m_Independent;
  public TPSData.PointType m_PointType;
  public SharedPVector3 m_PositionOffset;
  public BuffEffectDirectionType m_DirectionType;
  public SharedPVector3 m_RotationOffset;
  public DynSharedPFixedVector3 m_Scale = new DynSharedPFixedVector3();
  public SharedPFloat m_LifeTime;
  public BuffEffectRefreshBehaviour m_RefreshBehaviour = BuffEffectRefreshBehaviour.不删除旧的特效_And_将旧的特效延长;
  public SharedPBool m_Dontfollow = new SharedPBool();
  public SharedPBool FollowRotation = new SharedPBool();
  private static readonly ProfilerMarker s_PreparePerfMarker = new ProfilerMarker(nameof (BuffNewEffectComponent));
  private List<BuffEffectInfo> _buffEffectInfos;

  public override void EditorInit()
  {
    this.m_EffectID = SharedPInt.Acquire();
    this.m_Independent = SharedPBool.Acquire();
    this.m_PointType = TPSData.PointType.chest;
    this.m_PositionOffset = SharedPVector3.Acquire();
    this.m_Scale.EditorInit();
    this.m_Scale.SetVector(1f, 1f, 1f);
    this.m_LifeTime = SharedPFloat.Acquire();
    this.m_LifeTime.Value = -1f;
  }

  public override void OnAwake(int uid)
  {
    this.m_EffectID?.SafeSetReferenceID(uid);
    this.m_Independent?.SafeSetReferenceID(uid);
    this.m_PositionOffset?.SafeSetReferenceID(uid);
    this.m_RotationOffset?.SafeSetReferenceID(uid);
    this.m_Scale?.SafeSetReferenceID(uid);
    this.m_LifeTime?.SafeSetReferenceID(uid);
    this.m_Dontfollow?.SafeSetReferenceID(uid);
    this.FollowRotation?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    BuffNewEffectComponent newEffectComponent = ReferencePool.Acquire<BuffNewEffectComponent>();
    newEffectComponent.m_EffectID = this.m_EffectID?.Copy();
    newEffectComponent.m_Independent = this.m_Independent?.Copy();
    newEffectComponent.m_PointType = this.m_PointType;
    newEffectComponent.m_PositionOffset = this.m_PositionOffset?.Copy();
    newEffectComponent.m_DirectionType = this.m_DirectionType;
    newEffectComponent.m_RotationOffset = this.m_RotationOffset?.Copy();
    newEffectComponent.m_EffectID = this.m_EffectID?.Copy();
    newEffectComponent.m_Scale = (DynSharedPFixedVector3) this.m_Scale?.Copy();
    newEffectComponent.m_LifeTime = this.m_LifeTime?.Copy();
    newEffectComponent.m_RefreshBehaviour = this.m_RefreshBehaviour;
    newEffectComponent.m_Dontfollow = this.m_Dontfollow?.Copy();
    newEffectComponent.FollowRotation = this.FollowRotation?.Copy();
    return (IComponent) newEffectComponent;
  }

  public override void Clear()
  {
    SharedPInt effectId = this.m_EffectID;
    if (effectId != null)
      ((IReference) effectId).Release();
    SharedPBool independent = this.m_Independent;
    if (independent != null)
      ((IReference) independent).Release();
    SharedPVector3 positionOffset = this.m_PositionOffset;
    if (positionOffset != null)
      ((IReference) positionOffset).Release();
    SharedPVector3 rotationOffset = this.m_RotationOffset;
    if (rotationOffset != null)
      ((IReference) rotationOffset).Release();
    DynSharedPFixedVector3 scale = this.m_Scale;
    if (scale != null)
      ((IReference) scale).Release();
    SharedPFloat lifeTime = this.m_LifeTime;
    if (lifeTime != null)
      ((IReference) lifeTime).Release();
    SharedPBool dontfollow = this.m_Dontfollow;
    if (dontfollow != null)
      ((IReference) dontfollow).Release();
    SharedPBool followRotation = this.FollowRotation;
    if (followRotation == null)
      return;
    ((IReference) followRotation).Release();
  }

  public override bool OnEnter()
  {
    using (BuffNewEffectComponent.s_PreparePerfMarker.Auto())
      this.BuffNewEffectComponent_OnEnter();
    return base.OnEnter();
  }

  public override bool OnExit()
  {
    this.BuffNewEffectComponent_OnExit();
    return base.OnExit();
  }

  private void BuffNewEffectComponent_OnExit()
  {
    if (this.m_Buff != null)
      Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int>((object) this.m_Buff, "OnDestroyEntityEffect", new Action<int, int>(this.DestroyEffect));
    if (this.m_Independent.Value || this._buffEffectInfos == null)
      return;
    foreach (BuffEffectInfo buffEffectInfo in this._buffEffectInfos)
    {
      Timing.KillCoroutines(buffEffectInfo.timer);
      if (!buffEffectInfo.isDestory)
      {
        buffEffectInfo.isDestory = true;
        buffEffectInfo.EffectData?.Recycle();
      }
    }
    this._buffEffectInfos.Clear();
  }

  private void BuffNewEffectComponent_OnEnter()
  {
    if (this._buffEffectInfos == null)
    {
      this._buffEffectInfos = new List<BuffEffectInfo>();
      if (this.m_Buff != null)
        Opsive.Shared.Events.EventHandler.RegisterEvent<int, int>((object) this.m_Buff, "OnDestroyEntityEffect", new Action<int, int>(this.DestroyEffect));
    }
    if (this._buffEffectInfos.Count > 0 && this.m_RefreshBehaviour == BuffEffectRefreshBehaviour.不删除旧的特效_And_将旧的特效延长)
    {
      foreach (BuffEffectInfo buffEffectInfo in this._buffEffectInfos)
      {
        BuffEffectInfo effectInfo = buffEffectInfo;
        Timing.KillCoroutines(effectInfo.timer);
        if ((double) this.m_LifeTime.Value > 0.0)
          effectInfo.timer = Timing.CallDelayed(this.m_LifeTime.Value / 1000f, new Action(OnComplete));

        void OnComplete()
        {
          if (effectInfo.isDestory)
            return;
          effectInfo.isDestory = true;
          effectInfo.EffectData?.Recycle();
        }
      }
    }
    else
    {
      if (this._buffEffectInfos.Count > 0 && this.m_RefreshBehaviour == BuffEffectRefreshBehaviour.全局_不删除旧的特效_And_将旧的特效重新播放)
      {
        for (int index = this._buffEffectInfos.Count - 1; index >= 0; --index)
        {
          BuffEffectInfo effectInfo = this._buffEffectInfos[index];
          Timing.KillCoroutines(effectInfo.timer);
          if ((UnityEngine.Object) effectInfo.EffectData?.BeObject == (UnityEngine.Object) null || effectInfo.EffectData.BeObject.Invalid)
          {
            effectInfo.isDestory = true;
            this._buffEffectInfos.RemoveAt(index);
          }
          else
          {
            effectInfo.EffectData.BeObject.Replay();
            if ((double) this.m_LifeTime.Value > 0.0)
            {
              effectInfo.EffectData.BeObject.ResetDelayTime(this.m_LifeTime.Value / 1000f);
              effectInfo.timer = Timing.CallDelayed(this.m_LifeTime.Value / 1000f, new Action(OnComplete));
            }
          }

          void OnComplete()
          {
            if (effectInfo.isDestory)
              return;
            effectInfo.isDestory = true;
            effectInfo.EffectData?.Recycle();
          }
        }
        if (this._buffEffectInfos.Count > 0)
          return;
      }
      else
      {
        int refreshBehaviour = (int) this.m_RefreshBehaviour;
      }
      this.NewEffect();
    }
  }

  private void NewEffect()
  {
    if (this.m_Buff == null || this.m_Buff.Target == null || (UnityEngine.Object) this.m_Buff.Target.GetBeObject() == (UnityEngine.Object) null || this.m_Buff.Target.IsDead || this.m_Buff.Target.isDestroyed)
      return;
    GameObject pointGameObject = this.m_Buff.Target.GetBeObject().GetPointGameObject(this.m_PointType);
    bool flag1 = this.m_Dontfollow == null || !this.m_Dontfollow.Value;
    GameObject gameObject = flag1 ? pointGameObject : (GameObject) null;
    Quaternion quaternion = Quaternion.identity;
    switch (this.m_DirectionType)
    {
      case BuffEffectDirectionType.当前主体朝向:
        quaternion = this.m_Buff.Target.GetBeObject().transform.rotation;
        break;
      case BuffEffectDirectionType.当前主体看向:
        quaternion = this.m_Buff.Target.GetBeObject().GetPointGameObject(TPSData.PointType.head).transform.rotation;
        break;
      case BuffEffectDirectionType.准星朝向:
        quaternion = Quaternion.LookRotation(Utility.CrossDirection());
        break;
    }
    SharedPBool independent = this.m_Independent;
    bool flag2 = independent != null && independent.Value;
    SharedPFloat lifeTime = this.m_LifeTime;
    float num1 = lifeTime != null ? lifeTime.Value : 0.0f;
    DynSharedPFixedVector3 scale = this.m_Scale;
    Vector3 vector3_1 = scale != null ? scale.Value : Vector3.one;
    if (!flag2)
      vector3_1 *= this.m_BuffTarget.beObject.GetEffectScale();
    Vector3 vector3_2 = Vector3.zero;
    if ((UnityEngine.Object) pointGameObject != (UnityEngine.Object) null)
      vector3_2 = pointGameObject.transform.position;
    EffectCompose effectCompose = new EffectCompose();
    effectCompose.ExcelID = this.m_EffectID.Value;
    effectCompose.Position = vector3_2;
    effectCompose.Rotation = quaternion;
    effectCompose.Scale = vector3_1;
    effectCompose.Independent = flag2;
    effectCompose.ForceFollow = flag1;
    effectCompose.Parent = gameObject;
    effectCompose.ForceFollowObject = gameObject;
    ref EffectCompose local1 = ref effectCompose;
    SharedPVector3 positionOffset = this.m_PositionOffset;
    Vector3 vector3_3 = positionOffset != null ? positionOffset.Value : Vector3.zero;
    local1.PosOffset = vector3_3;
    effectCompose.DurationTime = (double) num1 == -1.0 ? -1f : num1 / 1000f;
    effectCompose.OriginalCreator = this.m_Buff.OriginalCreator;
    ref EffectCompose local2 = ref effectCompose;
    SharedPBool followRotation = this.FollowRotation;
    int num2 = followRotation != null ? (followRotation.Value ? 1 : 0) : 0;
    local2.FollowRotation = num2 != 0;
    EffectCompose compose = effectCompose;
    EffectData effectByIdAsync = Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose);
    if (effectByIdAsync == null)
      return;
    CoroutineHandle coroutineHandle = new CoroutineHandle();
    this._buffEffectInfos.Add(new BuffEffectInfo()
    {
      EffectData = effectByIdAsync,
      timer = coroutineHandle,
      isDestory = false
    });
  }

  private void DestroyEffect(int effectID, int number)
  {
    if (effectID == 0 || effectID != this.m_EffectID.Value || this._buffEffectInfos == null)
      return;
    foreach (BuffEffectInfo buffEffectInfo in this._buffEffectInfos)
    {
      if (number <= 0)
        break;
      --number;
      buffEffectInfo.EffectData?.Recycle();
    }
  }
}

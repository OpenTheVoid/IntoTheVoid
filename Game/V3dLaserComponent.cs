// Decompiled with JetBrains decompiler
// Type: V3dLaserComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using MEC;
using System;
using System.Runtime.CompilerServices;

using TPS.RunTime;
using TPSFramework;
using UnityEngine;

#nullable disable
public class V3dLaserComponent : LaserCompentBase_Ze
{
  public SharedPInt m_StartEffectID;
  public SharedPInt m_EndEffectID;
  private EffectData lineEffect;
  private EffectData startEffect;
  private EffectData endEffect;
  private MouseTargetV3D targetV3D;
  private StartPointEffectControllerV3D startPointEffectControllerV3D;
  private EndPointEffectControllerV3D endPointEffectControllerV3D;
  private bool isDispose;
  private float lifeTime;
  private float curTime;
  private bool inDissipate;
  private Vector3 lastLaserDir = Vector3.zero;

  public override void OnAwake(int uid)
  {
    base.OnAwake(uid);
    this.m_StartEffectID?.SafeSetReferenceID(uid);
    this.m_EndEffectID?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    V3dLaserComponent com = ReferencePool.Acquire<V3dLaserComponent>();
    com.m_StartEffectID = this.m_StartEffectID?.Copy();
    com.m_EndEffectID = this.m_EndEffectID?.Copy();
    this.CopyComp((LaserCompentBase_Ze) com);
    return (IComponent) com;
  }

  public override void Clear()
  {
    base.Clear();
    SharedPInt startEffectId = this.m_StartEffectID;
    if (startEffectId != null)
      ((IReference) startEffectId).Release();
    SharedPInt endEffectId = this.m_EndEffectID;
    if (endEffectId == null)
      return;
    ((IReference) endEffectId).Release();
  }

  public override bool OnEnter()
  {
    this.isDone = false;
    this.isDispose = false;
    this.CreateLineEffect();
    return true;
  }

  public override bool OnExit()
  {
    this.isDone = true;
    this.OnDispose();
    return true;
  }

  private void CreateLineEffect()
  {
    if (this.m_LineEffectID == null || this.m_LineEffectID.Value <= 0)
      return;
    int num = this.m_LineEffectID.Value;
    EffectCompose compose = new EffectCompose()
    {
      ExcelID = num,
      Position = this.m_EntityObj.transform.position,
      Rotation = Quaternion.identity,
      Scale = Vector3.one,
      Independent = true,
      ForceFollow = false,
      Parent = (GameObject) null,
      ForceFollowObject = (GameObject) null,
      PosOffset = Vector3.zero,
      DurationTime = -1f,
      FollowRotation = false,
      OriginalCreator = (BeUnit) this.m_Entity
    };
    // ISSUE: method pointer
    this.lineEffect = Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose, new LoadSuccessesNextFrameCallBack(this.\u003CCreateLineEffect\u003Eg__CallBack\u007C14_0));
  }

  [CompilerGenerated]
  private void \u003CCreateLineEffect\u003Eg__CallBack\u007C14_0(EffectObject effectObject)
  {
    if (!((UnityEngine.Object) effectObject))
      return;
    if (this.isDone || !((UnityEngine.Object) this.m_EntityObj))
    {
      Singleton<EffectManager>.instance.RecycleEffect(this.lineEffect);
    }
    else
    {
      if (this.lineEffect == null)
        this.lineEffect = effectObject.effectData;
      effectObject.CustomActive(false);
      this.targetV3D = effectObject.GetComponentInChildren<MouseTargetV3D>();
      if (!((UnityEngine.Object) this.targetV3D))
        LogManager.ECLogError((EntityComponentBase) this, "@策划 [V3dLaserComponent]组件特效没有 MouseTargetV3D");
      else
        this.CreateStartEffect(effectObject);
    }
  }

  private void CreateStartEffect(EffectObject lineObject)
  {
    SharedPInt startEffectId = this.m_StartEffectID;
    int effectID = startEffectId != null ? startEffectId.Value : 0;
    if (effectID <= 0)
    {
      this.CreateEndEffect(lineObject);
    }
    else
    {
      EffectCompose compose = new EffectCompose()
      {
        ExcelID = effectID,
        Position = this.m_EntityObj.transform.position,
        Rotation = Quaternion.identity,
        Scale = Vector3.one,
        Independent = true,
        ForceFollow = false,
        DurationTime = -1f,
        Parent = (GameObject) null,
        ForceFollowObject = (GameObject) null,
        PosOffset = Vector3.zero,
        FollowRotation = false,
        OriginalCreator = (BeUnit) this.m_Entity
      };
      this.startEffect = Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose, new LoadSuccessesNextFrameCallBack(CallBack));
    }

    void CallBack(EffectObject effectObject)
    {
      if (this.isDone || !(bool) (UnityEngine.Object) this.m_EntityObj)
      {
        Singleton<EffectManager>.instance.RecycleEffect(this.lineEffect);
        Singleton<EffectManager>.instance.RecycleEffect(this.startEffect);
      }
      else if (!(bool) (UnityEngine.Object) effectObject)
      {
        this.CreateEndEffect(effectObject);
      }
      else
      {
        if (this.startEffect == null)
          this.startEffect = effectObject.effectData;
        effectObject.gameObject.CustomActive(true);
        effectObject.CachedTransform.SetParent(this.targetV3D.transform);
        this.startPointEffectControllerV3D = effectObject.GetComponentInChildren<StartPointEffectControllerV3D>();
        if (!(bool) (UnityEngine.Object) this.startPointEffectControllerV3D)
          LogManager.LogError($"@策划 镭射激光开始特效 iD={effectID} 没有配置 StartPointEffectControllerV3D 组件");
        this.CreateEndEffect(effectObject);
      }
    }
  }

  private void CreateEndEffect(EffectObject laserEffect)
  {
    SharedPInt endEffectId = this.m_EndEffectID;
    int effectID = endEffectId != null ? endEffectId.Value : 0;
    if (effectID <= 0)
    {
      this.LaserLaunch();
    }
    else
    {
      EffectCompose compose = new EffectCompose()
      {
        ExcelID = effectID,
        Position = this.m_EntityObj.transform.position,
        Rotation = Quaternion.identity,
        Scale = Vector3.one,
        Independent = true,
        ForceFollow = false,
        DurationTime = -1f,
        Parent = (GameObject) null,
        ForceFollowObject = (GameObject) null,
        PosOffset = Vector3.zero,
        FollowRotation = false,
        OriginalCreator = (BeUnit) this.m_Entity
      };
      this.endEffect = Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose, new LoadSuccessesNextFrameCallBack(CallBack));
    }

    void CallBack(EffectObject effectObject)
    {
      if (this.isDone || !(bool) (UnityEngine.Object) this.m_EntityObj)
      {
        Singleton<EffectManager>.instance.RecycleEffect(this.lineEffect);
        Singleton<EffectManager>.instance.RecycleEffect(this.startEffect);
        Singleton<EffectManager>.instance.RecycleEffect(this.endEffect);
      }
      else if (!(bool) (UnityEngine.Object) effectObject)
      {
        this.LaserLaunch();
      }
      else
      {
        if (this.endEffect == null)
          this.endEffect = effectObject.effectData;
        effectObject.CustomActive(true);
        this.endPointEffectControllerV3D = effectObject.GetComponentInChildren<EndPointEffectControllerV3D>();
        if ((UnityEngine.Object) this.endPointEffectControllerV3D == (UnityEngine.Object) null)
          LogManager.LogError($"@策划 镭射激光结束特效 iD={effectID} 没有配置 EndPointEffectControllerV3D 组件");
        this.LaserLaunch();
      }
    }
  }

  private void LaserLaunch()
  {
    SharedPFloat lifeTime = this.m_LifeTime;
    this.lifeTime = lifeTime != null ? lifeTime.Value : -1f;
    this.lifeTime = (double) this.lifeTime < 0.0 ? float.MaxValue : this.lifeTime;
    this.curTime = 0.0f;
    this.lastLaserDir = Vector3.zero;
    this.inDissipate = false;
    this.lineEffect.BeObject.gameObject.CustomActive(true);
    this.targetV3D.StartEffect(0, this.startPointEffectControllerV3D, this.endPointEffectControllerV3D, 30f);
    this.raycastHandle = Timing.CallPeriodicallyAwake(this.lifeTime + 20f, 0.0f, new Action(this.Update), new Action(this.OnDispose), MEC.Segment.LateUpdate);
  }

  private void Update()
  {
    Vector3 vec1;
    int num = this.GetStartPos(out vec1) ? 1 : 0;
    Vector3 vec2;
    bool endPos = this.GetEndPos(out vec2);
    if (num == 0 || !endPos)
      this.OnDispose();
    else if (this.lineEffect == null || !(bool) (UnityEngine.Object) this.lineEffect.BeObject)
    {
      this.OnDispose();
    }
    else
    {
      this.curTime += GameGlobalManager.GlobalDeltaTime;
      Vector3 vector3 = vec2 - vec1;
      if ((double) this.curTime >= (double) this.lifeTime && !this.inDissipate)
      {
        this.inDissipate = true;
        this.OnDispose();
      }
      if (this.inDissipate)
        vector3 = this.lastLaserDir;
      else
        this.lastLaserDir = vector3;
      this.lineEffect.BeObject.CachedTransform.position = vec1;
      this.lineEffect.BeObject.transform.rotation = Quaternion.LookRotation(vec1 + vector3 - this.lineEffect.BeObject.transform.position);
      this.targetV3D.ResetMaxLength(vector3.magnitude);
      this.targetV3D.OnUpdate();
    }
  }

  private void OnDispose()
  {
    if (this.isDispose)
      return;
    this.isDone = true;
    this.isDispose = true;
    this.inDissipate = true;
    if ((bool) (UnityEngine.Object) this.targetV3D)
      this.targetV3D.StopEffect(endFun: new Action(this.DissipateEnd));
    else
      this.DissipateEnd();
  }

  private void DissipateEnd()
  {
    if (this.raycastHandle.IsValid)
      Timing.KillCoroutines(this.raycastHandle);
    if (this.lineEffect != null)
      Singleton<EffectManager>.instance.RecycleEffect(this.lineEffect);
    if (this.startEffect != null)
      Singleton<EffectManager>.instance.RecycleEffect(this.startEffect);
    if (this.endEffect != null)
      Singleton<EffectManager>.instance.RecycleEffect(this.endEffect);
    this.lineEffect = (EffectData) null;
    this.startEffect = (EffectData) null;
    this.endEffect = (EffectData) null;
  }
}

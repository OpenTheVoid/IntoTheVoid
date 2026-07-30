// Decompiled with JetBrains decompiler
// Type: EffectV3DLaserSustainedDmg
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using MEC;
using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

using TPS.RunTime;
using TPSFramework;
using UnityEngine;

#nullable disable
public class EffectV3DLaserSustainedDmg : LaserDmgBas
{
  public SharedPFloat m_DamageInterval;
  public SharedPInt m_DamageCount;
  public SharedPFloat m_FinalEffectShowTime;
  public SharedPVector3 m_FinalEffectScale;
  private bool isEnter;
  private EffectData m_LineEffect;
  private EffectData m_StartEffect;
  private EffectData m_EndEffect;
  private MouseTargetV3D _targetV3D;
  private StartPointEffectControllerV3D _startPointEffectControllerV3D;
  private EndPointEffectControllerV3D _endPointEffectControllerV3D;
  private CoroutineHandle _raycastHandle;
  private CoroutineHandle _decalHandle;
  private CoroutineHandle _endEffectLifeHandle;
  private float damageIntervalTimer;
  private string audioEventName;
  private float lifeTime;
  private float curTime;
  private bool inDissipate;
  private Vector3 lastLaserDir = Vector3.zero;
  private float damageTimer;
  private float _lastTimer;
  private float m_DmgIntervalValue;

  public override void EditorInit()
  {
    this.m_DamageInterval = SharedPFloat.Acquire();
    this.m_DamageCount = SharedPInt.Acquire();
    this.m_FinalEffectShowTime = SharedPFloat.Acquire();
  }

  public override void SafeSetReferenceID(int uid)
  {
    base.SafeSetReferenceID(uid);
    this.m_DamageInterval?.SafeSetReferenceID(uid);
    this.m_DamageCount?.SafeSetReferenceID(uid);
    this.m_FinalEffectShowTime?.SafeSetReferenceID(uid);
    this.m_FinalEffectScale?.SafeSetReferenceID(uid);
  }

  public override ILaserDmg Copy()
  {
    EffectV3DLaserSustainedDmg laser = ReferencePool.Acquire<EffectV3DLaserSustainedDmg>();
    laser.m_DamageInterval = this.m_DamageInterval?.Copy();
    laser.m_DamageCount = this.m_DamageCount?.Copy();
    laser.m_FinalEffectShowTime = this.m_FinalEffectShowTime?.Copy();
    laser.m_FinalEffectScale = this.m_FinalEffectScale?.Copy();
    this.CopyComp((LaserDmgBas) laser);
    return (ILaserDmg) laser;
  }

  public override void Clear()
  {
    base.Clear();
    SharedPFloat damageInterval = this.m_DamageInterval;
    if (damageInterval != null)
      ((IReference) damageInterval).Release();
    SharedPInt damageCount = this.m_DamageCount;
    if (damageCount != null)
      ((IReference) damageCount).Release();
    SharedPFloat finalEffectShowTime = this.m_FinalEffectShowTime;
    if (finalEffectShowTime != null)
      ((IReference) finalEffectShowTime).Release();
    SharedPVector3 finalEffectScale = this.m_FinalEffectScale;
    if (finalEffectScale == null)
      return;
    ((IReference) finalEffectScale).Release();
  }

  public override void OnEnter(EntityObject entityObject)
  {
    if (!this.EnableEnter())
      return;
    this.isEnter = true;
    base.OnEnter(entityObject);
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) entityObject, "OnDestroyEntityLaser", new Action((this).OnDispose));
    if (this.IsBlockEffect())
      this.LaserBeam(true);
    else
      this.CreateLaser();
  }

  public override void OnExit(EntityObject entityObject)
  {
    if (!this.isEnter)
      return;
    this.isEnter = false;
    base.OnExit(entityObject);
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) entityObject, "OnDestroyEntityLaser", new Action((this).OnDispose));
    this.OnDispose();
  }

  private bool EnableEnter() => this.m_LineEffect == null && !this.IsInvalid();

  private void CreateLaser()
  {
    SharedPInt lineEffectId = this.m_LineEffectID;
    int num = lineEffectId != null ? lineEffectId.Value : 0;
    EffectCompose compose = new EffectCompose()
    {
      ExcelID = num,
      Position = this.EntityCom.m_EntityObj.transform.position,
      Rotation = Quaternion.identity,
      Scale = Vector3.one,
      Independent = true,
      ForceFollow = false,
      Parent = (GameObject) null,
      ForceFollowObject = (GameObject) null,
      PosOffset = Vector3.zero,
      DurationTime = -1f,
      FollowRotation = false,
      OriginalCreator = (BeUnit) this.EntityCom.m_Entity,
      NotActive = true
    };
    // ISSUE: method pointer
    this.m_LineEffect = Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose, new LoadSuccessesNextFrameCallBack(this.\u003CCreateLaser\u003Eg__NextFrameCallBack\u007C22_0));
  }

  private void CreateStartEffect()
  {
    SharedPInt startEffectId = this.m_StartEffectID;
    int num = startEffectId != null ? startEffectId.Value : 0;
    if (num <= 0)
      return;
    if (this.EntityCom.m_Entity == null)
    {
      LogManager.LogError("m_Entity==null");
    }
    else
    {
      EffectCompose compose = new EffectCompose()
      {
        ExcelID = num,
        Position = this.EntityCom.m_EntityObj.transform.position,
        Rotation = Quaternion.identity,
        Scale = Vector3.one,
        Independent = true,
        ForceFollow = false,
        DurationTime = -1f,
        Parent = (GameObject) null,
        ForceFollowObject = (GameObject) null,
        PosOffset = Vector3.zero,
        FollowRotation = false,
        OriginalCreator = (BeUnit) this.EntityCom.m_Entity
      };
      // ISSUE: method pointer
      this.m_StartEffect = Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose, new LoadSuccessesNextFrameCallBack(this.\u003CCreateStartEffect\u003Eg__NextFrameCallBack\u007C23_0));
    }
  }

  [CompilerGenerated]
  private void \u003CCreateLaser\u003Eg__NextFrameCallBack\u007C22_0(EffectObject effectObject)
  {
    if (this.IsInvalid())
    {
      this.RecycleEffects();
    }
    else
    {
      this.m_LineEffect = effectObject.effectData;
      effectObject.CustomActive(false);
      this._targetV3D = effectObject.GetComponentInChildren<MouseTargetV3D>();
      if (!((UnityEngine.Object) this._targetV3D))
      {
        LogManager.ECLogError(this.EntityCom, "@策划 镭射激光组件特效没有 MouseTargetV3D");
      }
      else
      {
        this.m_IMove?.Init(this.EntityCom.m_EntityObj);
        this.CreateStartEffect();
        this.CreateEndEffect(effectObject);
      }
    }
  }

  [CompilerGenerated]
  private void \u003CCreateStartEffect\u003Eg__NextFrameCallBack\u007C23_0(EffectObject effectObject)
  {
    if (this.IsInvalid())
    {
      this.RecycleEffects();
    }
    else
    {
      effectObject.gameObject.CustomActive(true);
      GameEntry.Entity.AttachEntity(effectObject.Entity, this.m_LineEffect.BeObject.Entity, this._targetV3D.transform);
      this._startPointEffectControllerV3D = effectObject.GetComponentInChildren<StartPointEffectControllerV3D>();
      var _ = ((UnityEngine.Object) this._startPointEffectControllerV3D == (UnityEngine.Object) null);
    }
  }

  private void CreateEndEffect(EffectObject laserEff)
  {
    SharedPInt endEffectId = this.m_EndEffectID;
    int num = endEffectId != null ? endEffectId.Value : 0;
    if (num <= 0)
      return;
    SharedPFloat laserMaxLength = this.m_LaserMaxLength;
    float maxLength = (float) (laserMaxLength != null ? (double) laserMaxLength.Value : 30.0);
    if (this.EntityCom.m_Entity == null)
      return;
    EffectCompose effectCompose = new EffectCompose();
    effectCompose.ExcelID = num;
    effectCompose.Position = this.EntityCom.m_EntityObj.transform.position;
    effectCompose.Rotation = Quaternion.identity;
    ref EffectCompose local = ref effectCompose;
    SharedPVector3 finalEffectScale = this.m_FinalEffectScale;
    Vector3 vector3 = finalEffectScale != null ? finalEffectScale.Value : Vector3.one;
    local.Scale = vector3;
    effectCompose.Independent = true;
    effectCompose.ForceFollow = false;
    effectCompose.DurationTime = -1f;
    effectCompose.Parent = (GameObject) null;
    effectCompose.ForceFollowObject = (GameObject) null;
    effectCompose.PosOffset = Vector3.zero;
    effectCompose.FollowRotation = false;
    effectCompose.OriginalCreator = (BeUnit) this.EntityCom.m_Entity;
    EffectCompose compose = effectCompose;
    this.m_EndEffect = Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose, new LoadSuccessesNextFrameCallBack(NextFrameCallBack));

    void NextFrameCallBack(EffectObject effectObject)
    {
      if (this.IsInvalid())
      {
        this.RecycleEffects();
      }
      else
      {
        effectObject.CustomActive(true);
        this._endPointEffectControllerV3D = effectObject.GetComponentInChildren<EndPointEffectControllerV3D>();
        int num = (UnityEngine.Object) this._endPointEffectControllerV3D == (UnityEngine.Object) null ? 1 : 0;
        laserEff.gameObject.CustomActive(true);
        this._targetV3D.StartEffect((int) this.m_RayCollisionLayer, this._startPointEffectControllerV3D, this._endPointEffectControllerV3D, maxLength);
        SharedPBool posWithOutRaycast = this.m_FinalPosWithOutRaycast;
        this._targetV3D.SetFinalPosType(posWithOutRaycast == null || !posWithOutRaycast.Value);
        SharedPFloat finalEffectShowTime = this.m_FinalEffectShowTime;
        if ((finalEffectShowTime != null ? ((double) finalEffectShowTime.Value > 0.0 ? 1 : 0) : 0) != 0)
          this._endEffectLifeHandle = Timing.RunCoroutine(this.FinalEffectStateCtrl());
        SharedPInt finalEffectAudioId = this.m_FinalEffectAudioID;
        int resID = finalEffectAudioId != null ? finalEffectAudioId.Value : 0;
        if (resID > 0)
        {
          BeUnit originalCreator = this.EntityCom.m_Entity?.OriginalCreator;
          int beUnitID = originalCreator != null ? originalCreator.ExcelID : 16100038;
          if (this.m_FinalEffectAudioindex == null)
            Singleton<AudioManager>.instance.PlayBeUnitVoice(resID, beUnitID, effectObject.gameObject, eventNameCbFun: (Action<string>) (eventName => this.audioEventName = eventName));
          else
            Singleton<AudioManager>.instance.PlayBeUnitVoice(resID, beUnitID, effectObject.gameObject, this.m_FinalEffectAudioindex.Value, eventNameCbFun: (Action<string>) (eventName => this.audioEventName = eventName));
        }
        this.LaserBeam(false);
      }
    }
  }

  private void LaserBeam(bool isBlockEffect)
  {
    this.curTime = 0.0f;
    this.inDissipate = false;
    int? nullable = this.m_LaserLifeTime?.Value;
    double num;
    if (!nullable.HasValue)
    {
      LaserCompentBase.IMove imove = this.m_IMove;
      num = imove != null ? (double) imove.CalculateLifeSec() : 0.0;
    }
    else
      num = nullable ?? default;
    this.lifeTime = (float) num;
    this.lifeTime = (double) this.lifeTime < 0.0 ? float.MaxValue : this.lifeTime + 20f;
    this.m_LaserTrigger?.Init();
    this.damageTimer = 0.0f;
    this._lastTimer = 0.0f;
    SharedPFloat damageInterval = this.m_DamageInterval;
    this.m_DmgIntervalValue = damageInterval != null ? damageInterval.Value : 0.0f;
    if (isBlockEffect)
      Timing.CallPeriodicallyAwakeWithPrewarm(this.lifeTime, 0.0f, (Action<CoroutineHandle>) (handle => this._raycastHandle = handle), new Action(this.LogicUpdate), new Action((this).OnDispose), MEC.Segment.LateUpdate);
    else
      Timing.CallPeriodicallyAwakeWithPrewarm(this.lifeTime, 0.0f, (Action<CoroutineHandle>) (handle => this._raycastHandle = handle), new Action(this.RenderUpdate), new Action((this).OnDispose), MEC.Segment.LateUpdate);
  }

  private void RenderUpdate()
  {
    if ((double) GameGlobalManager.GlobalTimeScale <= 0.0 || this.m_LineEffect == null || !(bool) (UnityEngine.Object) this.m_LineEffect.BeObject)
      return;
    this.m_BeDmgUtils?.Value?.Clear();
    this.CalTimer();
    if (!this.CalculateLaser(this.inDissipate))
    {
      this.OnDispose();
    }
    else
    {
      Vector3 zero = Vector3.zero;
      bool hit = false;
      this.CalLaserDirWithHit(ref hit, ref zero);
      this.UpdateV3DLaserData(zero);
      this.RaycastDmgCheck(hit, zero);
    }
  }

  private void LogicUpdate()
  {
    if ((double) GameGlobalManager.GlobalTimeScale <= 0.0)
      return;
    this.m_BeDmgUtils?.Value?.Clear();
    this.CalTimer();
    if (!this.CalculateLaser(this.inDissipate))
    {
      this.OnDispose();
    }
    else
    {
      Vector3 zero = Vector3.zero;
      bool hit = false;
      this.CalLaserDirWithHit(ref hit, ref zero);
      this.RaycastDmgCheck(hit, zero);
    }
  }

  private void CalTimer()
  {
    float num = Time.deltaTime * GameGlobalManager.GlobalTimeScale;
    this.curTime += num;
    this.damageTimer += num * 1000f;
    this.damageIntervalTimer += num * 1000f;
  }

  private void CalLaserDirWithHit(ref bool hit, ref Vector3 laserDir)
  {
    if ((double) this.curTime >= (double) this.lifeTime && !this.inDissipate)
    {
      this.inDissipate = true;
      this.OnDispose();
    }
    if (this.inDissipate)
    {
      laserDir = this.lastLaserDir;
      this.StopDecal();
    }
    else
    {
      RaycastHit hitInfo;
      hit = this.CheckHitRaycast(out hitInfo);
      if (hit)
      {
        laserDir = this.CalHitLaserDir(hitInfo);
        this.StartDecal(hitInfo);
      }
      else
      {
        laserDir = this.LaserDir.normalized * this.LaserMaxDistance();
        this.StopDecal();
      }
      this.lastLaserDir = laserDir;
    }
  }

  private void UpdateV3DLaserData(Vector3 laserDrawDir)
  {
    Vector3 vector3 = this.RayStartPos + laserDrawDir;
    if (this.m_LineEffect == null || !(bool) (UnityEngine.Object) this.m_LineEffect.BeObject)
      return;
    Transform transform1 = this.m_LineEffect.BeObject.transform;
    transform1.position = this.StartPos;
    Vector3 forward = vector3 - transform1.position;
    this.m_LineEffect.BeObject.transform.rotation = Quaternion.LookRotation(forward);
    if (this.LaserDirAsMaxLenght)
      this._targetV3D.ResetMaxLength(this.LaserMaxDistance());
    this._targetV3D.OnUpdate();
    ILaserTrigger laserTrigger = this.m_LaserTrigger;
    if (laserTrigger == null)
      return;
    Vector3 startPos = this.StartPos;
    Vector3 dir = forward;
    SharedPVector3 rayCollisionRadius = this.m_RayCollisionRadius;
    Vector3 scale = rayCollisionRadius != null ? rayCollisionRadius.Value : Vector3.one;
    Transform transform2 = this.m_LineEffect.BeObject.transform;
    EntityObject mEntityObj = this.EntityCom.m_EntityObj;
    laserTrigger.UpdateLaserTrigger(startPos, dir, scale, transform2, (BeObject) mEntityObj);
  }

  private void RaycastDmgCheck(bool hit, Vector3 laserDrawDir)
  {
    float magnitude = (this.RayStartPos + laserDrawDir - this.RayStartPos).magnitude;
    if ((double) this.damageTimer - (double) this._lastTimer > (double) this.m_DmgIntervalValue)
    {
      this.AttrComponent?.OnEnter();
      this._lastTimer = this.damageTimer;
    }
    if (this.inDissipate)
      return;
    double hitDistance;
    if (!hit)
    {
      SharedPFloat laserMaxLength = this.m_LaserMaxLength;
      hitDistance = laserMaxLength != null ? (double) laserMaxLength.Value : 100.0;
    }
    else
      hitDistance = (double) magnitude;
    int count = this.CheckDmgRaycast((float) hitDistance);
    if (count <= 0)
      return;
    this.FilterUnitColliders(count, this.LaserDir.normalized, this.RayStartPos);
    if (this.UnitColliderDict.Count <= 0)
      return;
    foreach (KeyValuePair<BeUnit, (float, Collider, Vector3)> keyValuePair in this.UnitColliderDict)
    {
      if (this.m_DamageType == EntityLaserComponent.RayDamageType.RangeDmg)
      {
        Vector3 position = keyValuePair.Value.Item2.transform.position;
        double damageIntervalTimer = (double) this.damageIntervalTimer;
        SharedPFloat damageInterval = this.m_DamageInterval;
        double dmgInterval = damageInterval != null ? (double) damageInterval.Value : 1.0;
        SharedPInt damageCount = this.m_DamageCount;
        int dmgCount = damageCount != null ? damageCount.Value : 1;
        this.RangeDmgCheck(position, (float) damageIntervalTimer, (float) dmgInterval, dmgCount);
      }
      else
      {
        BeUnit key = keyValuePair.Key;
        Collider hitCollider = keyValuePair.Value.Item2;
        Vector3 hitPoint = keyValuePair.Value.Item3;
        double damageIntervalTimer = (double) this.damageIntervalTimer;
        SharedPFloat damageInterval = this.m_DamageInterval;
        double oriDmgInterval = damageInterval != null ? (double) damageInterval.Value : 1.0;
        SharedPInt damageCount = this.m_DamageCount;
        int maxDmgCount = damageCount != null ? damageCount.Value : 1;
        this.UtilDmgCheck(key, hitCollider, hitPoint, (float) damageIntervalTimer, (float) oriDmgInterval, maxDmgCount);
      }
    }
  }

  private IEnumerator<float> FinalEffectStateCtrl()
  {
    while ((bool) (UnityEngine.Object) this.m_EndEffect?.BeObject && (bool) (UnityEngine.Object) this.m_LineEffect?.BeObject)
    {
      yield return Timing.WaitForSeconds(this.m_FinalEffectShowTime.Value / 1000f);
      this._targetV3D.SetEndEffectActive(false);
      yield return float.NegativeInfinity;
      this._targetV3D.SetEndEffectActive(true);
    }
  }

  private void DissipateEnd()
  {
    try
    {
      if (!string.IsNullOrEmpty(this.audioEventName))
      {
        if ((UnityEngine.Object) this.m_EndEffect?.BeObject != (UnityEngine.Object) null)
          Singleton<AudioManager>.instance.StopVoice(this.audioEventName, this.m_EndEffect.BeObject.gameObject);
      }
    }
    catch (Exception ex)
    {
      LogManager.LogError("停止音频失败: " + ex.Message);
    }
    EffectData lineEffect = this.m_LineEffect;
    this.RecycleEffects();
    this.inDissipate = false;
    this.isDispose = false;
    this._targetV3D = (MouseTargetV3D) null;
  }

  private void RecycleEffects()
  {
    this.SafeRecycleEffect(this.m_StartEffect);
    this.SafeRecycleEffect(this.m_EndEffect);
    this.SafeRecycleEffect(this.m_LineEffect);
    this.m_LineEffect = (EffectData) null;
    this.m_StartEffect = (EffectData) null;
    this.m_EndEffect = (EffectData) null;
  }

  private void SafeRecycleEffect(EffectData effect)
  {
    try
    {
      if (effect == null)
        return;
      Singleton<EffectManager>.instance.RecycleEffect(effect);
    }
    catch (Exception ex)
    {
      LogManager.LogError("回收特效失败: " + ex.Message);
    }
  }

  protected override void OnDispose()
  {
    if (this.isDispose)
      return;
    this.inDissipate = true;
    if (this._raycastHandle.IsValid)
      Timing.KillCoroutines(this._raycastHandle);
    if (this._decalHandle.IsValid)
      Timing.KillCoroutines(this._decalHandle);
    if (this._endEffectLifeHandle.IsValid)
      Timing.KillCoroutines(this._endEffectLifeHandle);
    base.OnDispose();
    if ((bool) (UnityEngine.Object) this._targetV3D)
    {
      this._targetV3D.StopEffect(endFun: new Action(this.DissipateEnd));
      this._targetV3D = (MouseTargetV3D) null;
    }
    else
      this.DissipateEnd();
  }
}

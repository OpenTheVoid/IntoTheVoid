// Decompiled with JetBrains decompiler
// Type: EffectLaserSustainedDmg
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using MEC;
using Opsive.Shared.Events;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPSFramework;
using UnityEngine;

#nullable disable
public class EffectLaserSustainedDmg : LaserDmgBas
{
  public SharedPVector3 m_RayScale;
  public SharedPFloat m_StartEffectLife;
  public SharedPBool m_RepeatCreateStartEffect;
  public SharedPFloat m_StartEffectInterval;
  public SharedPVector3 m_StartEffectScale;
  public SharedPInt m_LinkEffectID;
  public SharedPVector3 m_LinkScale;
  public SharedPFloat m_FinalEffectLife;
  public SharedPBool m_RepeatCreateEndEffect;
  public SharedPVector3 R_EndEffectPos;
  public SharedPFloat m_FinalEffectInterval;
  public SharedPVector3 m_FinalEffectScale;
  public SharedPFloat m_DamageInterval;
  public SharedPInt m_DamageCount;
  public SharedPFloat m_ProgressSpeed;
  public AnimationCurve m_ProgressCurve;
  public SharedPFloat m_ImpactProgressSpeed;
  public AnimationCurve m_ImpactCurve;
  public SharedPFloat m_UpdateProgressSpeed;
  public AnimationCurve m_UpdateCurve;
  private CoroutineHandle _startHandle;
  private CoroutineHandle _finalHandle;
  private CoroutineHandle _raycastHandle;
  private CoroutineHandle _dissipateHandle;
  private List<EntityLaserComponent.LaserEffect> _startEffects;
  private List<EntityLaserComponent.LaserEffect> _finalEffects;
  private EntityLaserComponent.LaserEffect _linkEffect;
  private EffectData m_LineEffectData;
  private EffectObject m_LineEffect;
  private float _damageIntervalTimer;
  private bool hadEnter;
  private GameObject voiceObj;
  private string voiceEvent;
  private float impactNum;
  private float updateNum;
  private float progressNum;
  private float lifeTime;
  private float curTime;
  private float damageTimer;
  private float _lastTimer;
  private float m_DmgIntervalValue;
  private bool inDissipate;
  private Vector3 dissipateScale;
  private bool blockEffect;
  private Vector3 lastLaserDir;
  private Vector3 lastUpdateLineEffectScale;
  private Vector3 updateBaseScale;
  private float dissipateMaxTime = 20f;

  public override void EditorInit()
  {
    this.m_RayScale = SharedPVector3.Acquire();
    this.m_StartEffectLife = SharedPFloat.Acquire();
    this.m_RepeatCreateStartEffect = SharedPBool.Acquire();
    this.m_StartEffectInterval = SharedPFloat.Acquire();
    this.m_StartEffectScale = SharedPVector3.Acquire();
    this.m_LinkEffectID = SharedPInt.Acquire();
    this.m_LinkScale = SharedPVector3.Acquire();
    this.m_FinalEffectLife = SharedPFloat.Acquire();
    this.m_RepeatCreateEndEffect = SharedPBool.Acquire();
    this.R_EndEffectPos = SharedPVector3.Acquire();
    this.m_FinalEffectInterval = SharedPFloat.Acquire();
    this.m_FinalEffectScale = SharedPVector3.Acquire();
    this.m_DamageInterval = SharedPFloat.Acquire();
    this.m_DamageCount = SharedPInt.Acquire();
    this.m_ProgressCurve = AnimationCurve.Linear(0.0f, 1f, 1f, 1f);
    this.m_ImpactCurve = AnimationCurve.Linear(0.0f, 1f, 1f, 1f);
    this.m_UpdateCurve = AnimationCurve.Linear(0.0f, 1f, 1f, 1f);
  }

  public override void SafeSetReferenceID(int uid)
  {
    base.SafeSetReferenceID(uid);
    this.m_RayScale?.SafeSetReferenceID(uid);
    this.m_StartEffectLife?.SafeSetReferenceID(uid);
    this.m_RepeatCreateStartEffect?.SafeSetReferenceID(uid);
    this.m_StartEffectInterval?.SafeSetReferenceID(uid);
    this.m_StartEffectScale?.SafeSetReferenceID(uid);
    this.m_LinkEffectID?.SafeSetReferenceID(uid);
    this.m_LinkScale?.SafeSetReferenceID(uid);
    this.m_FinalEffectLife?.SafeSetReferenceID(uid);
    this.m_RepeatCreateEndEffect?.SafeSetReferenceID(uid);
    this.R_EndEffectPos?.SafeSetReferenceID(uid);
    this.m_FinalEffectInterval?.SafeSetReferenceID(uid);
    this.m_FinalEffectScale?.SafeSetReferenceID(uid);
    this.m_DamageInterval?.SafeSetReferenceID(uid);
    this.m_DamageCount?.SafeSetReferenceID(uid);
    this.m_ProgressSpeed?.SafeSetReferenceID(uid);
    this.m_ImpactProgressSpeed?.SafeSetReferenceID(uid);
    this.m_UpdateProgressSpeed?.SafeSetReferenceID(uid);
  }

  public override ILaserDmg Copy()
  {
    EffectLaserSustainedDmg laser = ReferencePool.Acquire<EffectLaserSustainedDmg>();
    laser.m_RayScale = this.m_RayScale?.Copy();
    laser.m_StartEffectLife = this.m_StartEffectLife?.Copy();
    laser.m_RepeatCreateStartEffect = this.m_RepeatCreateStartEffect?.Copy();
    laser.m_StartEffectInterval = this.m_StartEffectInterval?.Copy();
    laser.m_StartEffectScale = this.m_StartEffectScale?.Copy();
    laser.m_LinkEffectID = this.m_LinkEffectID?.Copy();
    laser.m_LinkScale = this.m_LinkScale?.Copy();
    laser.m_FinalEffectLife = this.m_FinalEffectLife?.Copy();
    laser.m_RepeatCreateEndEffect = this.m_RepeatCreateEndEffect?.Copy();
    laser.R_EndEffectPos = this.R_EndEffectPos?.Copy();
    laser.m_FinalEffectInterval = this.m_FinalEffectInterval?.Copy();
    laser.m_FinalEffectScale = this.m_FinalEffectScale?.Copy();
    laser.m_DamageInterval = this.m_DamageInterval?.Copy();
    laser.m_DamageCount = this.m_DamageCount?.Copy();
    laser.m_ProgressCurve = this.m_ProgressCurve;
    laser.m_ImpactCurve = this.m_ImpactCurve;
    laser.m_ProgressSpeed = this.m_ProgressSpeed?.Copy();
    laser.m_ImpactProgressSpeed = this.m_ImpactProgressSpeed?.Copy();
    laser.m_UpdateCurve = this.m_UpdateCurve;
    laser.m_UpdateProgressSpeed = this.m_UpdateProgressSpeed?.Copy();
    this.CopyComp((LaserDmgBas) laser);
    return (ILaserDmg) laser;
  }

  public override void Clear()
  {
    base.Clear();
    SharedPVector3 rayScale = this.m_RayScale;
    if (rayScale != null)
      ((IReference) rayScale).Release();
    SharedPFloat startEffectLife = this.m_StartEffectLife;
    if (startEffectLife != null)
      ((IReference) startEffectLife).Release();
    SharedPBool createStartEffect = this.m_RepeatCreateStartEffect;
    if (createStartEffect != null)
      ((IReference) createStartEffect).Release();
    SharedPFloat startEffectInterval = this.m_StartEffectInterval;
    if (startEffectInterval != null)
      ((IReference) startEffectInterval).Release();
    SharedPVector3 startEffectScale = this.m_StartEffectScale;
    if (startEffectScale != null)
      ((IReference) startEffectScale).Release();
    SharedPInt linkEffectId = this.m_LinkEffectID;
    if (linkEffectId != null)
      ((IReference) linkEffectId).Release();
    SharedPVector3 linkScale = this.m_LinkScale;
    if (linkScale != null)
      ((IReference) linkScale).Release();
    SharedPFloat finalEffectLife = this.m_FinalEffectLife;
    if (finalEffectLife != null)
      ((IReference) finalEffectLife).Release();
    SharedPBool repeatCreateEndEffect = this.m_RepeatCreateEndEffect;
    if (repeatCreateEndEffect != null)
      ((IReference) repeatCreateEndEffect).Release();
    SharedPVector3 rEndEffectPos = this.R_EndEffectPos;
    if (rEndEffectPos != null)
      ((IReference) rEndEffectPos).Release();
    SharedPFloat finalEffectInterval = this.m_FinalEffectInterval;
    if (finalEffectInterval != null)
      ((IReference) finalEffectInterval).Release();
    SharedPVector3 finalEffectScale = this.m_FinalEffectScale;
    if (finalEffectScale != null)
      ((IReference) finalEffectScale).Release();
    SharedPFloat damageInterval = this.m_DamageInterval;
    if (damageInterval != null)
      ((IReference) damageInterval).Release();
    SharedPInt damageCount = this.m_DamageCount;
    if (damageCount != null)
      ((IReference) damageCount).Release();
    SharedPFloat progressSpeed = this.m_ProgressSpeed;
    if (progressSpeed != null)
      ((IReference) progressSpeed).Release();
    SharedPFloat impactProgressSpeed = this.m_ImpactProgressSpeed;
    if (impactProgressSpeed != null)
      ((IReference) impactProgressSpeed).Release();
    SharedPFloat updateProgressSpeed = this.m_UpdateProgressSpeed;
    if (updateProgressSpeed == null)
      return;
    ((IReference) updateProgressSpeed).Release();
  }

  public override void OnEnter(EntityObject entityObject)
  {
    if (this.hadEnter)
    {
      Opsive.Shared.Events.EventHandler.UnregisterEvent((object) entityObject, "OnDestroyEntityLaser", new Action((this).OnDispose));
      this.DisposeWithDissipateEnd();
    }
    this.hadEnter = true;
    base.OnEnter(entityObject);
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) entityObject, "OnDestroyEntityLaser", new Action(this.DisposeWithDissipateEnd));
    this.CreateLaser();
  }

  public override void OnExit(EntityObject entityObject)
  {
    this.hadEnter = false;
    base.OnExit(entityObject);
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) entityObject, "OnDestroyEntityLaser", new Action(this.DisposeWithDissipateEnd));
    this.OnDispose();
  }

  private void CreateLaser()
  {
    this._startEffects = new List<EntityLaserComponent.LaserEffect>();
    this._finalEffects = new List<EntityLaserComponent.LaserEffect>();
    this.m_IMove?.Init(this.EntityCom.m_EntityObj);
    if (this.IsBlockEffect())
      this.LaserBeam(true);
    else
      this.CreateRayEffect();
  }

  private void CreateRayEffect()
  {
    SharedPInt lineEffectId = this.m_LineEffectID;
    int num = lineEffectId != null ? lineEffectId.Value : 0;
    if (num <= 0)
      return;
    this.CalculateLaser();
    EffectCompose effectCompose = new EffectCompose();
    effectCompose.ExcelID = num;
    effectCompose.Position = this.StartPos;
    effectCompose.Rotation = Quaternion.identity;
    ref EffectCompose local = ref effectCompose;
    SharedPVector3 rayScale = this.m_RayScale;
    Vector3 vector3 = rayScale != null ? rayScale.Value : Vector3.one;
    local.Scale = vector3;
    effectCompose.Independent = true;
    effectCompose.ForceFollow = false;
    effectCompose.Parent = (GameObject) null;
    effectCompose.ForceFollowObject = (GameObject) null;
    effectCompose.PosOffset = Vector3.zero;
    effectCompose.DurationTime = -1f;
    effectCompose.FollowRotation = false;
    effectCompose.OriginalCreator = (BeUnit) this.EntityCom.m_Entity;
    EffectCompose compose = effectCompose;
    if (this.m_LineEffectData != null)
    {
      this.m_LineEffectData.Recycle();
      this.m_LineEffectData = (EffectData) null;
    }
    this.m_LineEffectData = Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose, new LoadSuccessesNextFrameCallBack(this.LineEffectDataNextFrameCallBack));
  }

  private void LineEffectDataNextFrameCallBack(EffectObject effectObject)
  {
    if (this.IsInvalid() || this.m_LineEffectData != effectObject.effectData)
    {
      effectObject.OnObjectRecycle();
      if (!this.IsInvalid())
        return;
      this.DissipateEnd();
    }
    else
    {
      this.m_LineEffect = effectObject;
      this.CreateLinkEffect();
      this.CreateStartEffect();
      this.CreateFinalEffect();
      this.LaserBeam(false);
    }
  }

  private void CreateLinkEffect()
  {
    SharedPInt linkEffectId = this.m_LinkEffectID;
    int num = linkEffectId != null ? linkEffectId.Value : 0;
    if (num <= 0)
      return;
    EffectCompose effectCompose = new EffectCompose();
    effectCompose.ExcelID = num;
    effectCompose.Position = this.StartPos;
    effectCompose.Rotation = Quaternion.identity;
    ref EffectCompose local = ref effectCompose;
    SharedPVector3 linkScale = this.m_LinkScale;
    Vector3 vector3 = linkScale != null ? linkScale.Value : this.m_RayScale.Value;
    local.Scale = vector3;
    effectCompose.Independent = true;
    effectCompose.ForceFollow = false;
    effectCompose.Parent = (GameObject) null;
    effectCompose.ForceFollowObject = (GameObject) null;
    effectCompose.PosOffset = Vector3.zero;
    effectCompose.DurationTime = -1f;
    effectCompose.FollowRotation = false;
    effectCompose.OriginalCreator = (BeUnit) this.EntityCom.m_Entity;
    EffectCompose compose = effectCompose;
    this._linkEffect = new EntityLaserComponent.LaserEffect(Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose, (LoadSuccessesNextFrameCallBack) null));
  }

  private void CreateStartEffect()
  {
    SharedPInt startEffectId = this.m_StartEffectID;
    int num1 = startEffectId != null ? startEffectId.Value : 0;
    if (num1 <= 0)
      return;
    GameObject followObj = (GameObject) null;
    if ((bool) (UnityEngine.Object) this.m_LineEffect)
      followObj = this.m_LineEffect.gameObject;
    else if ((bool) (UnityEngine.Object) this.EntityCom.m_EntityObj)
      followObj = this.EntityCom.m_EntityObj.gameObject;
    EffectCompose effectCompose = new EffectCompose();
    effectCompose.ExcelID = num1;
    effectCompose.Position = (UnityEngine.Object) followObj == (UnityEngine.Object) null ? Vector3.zero : followObj.transform.position;
    effectCompose.Rotation = Quaternion.identity;
    ref EffectCompose local1 = ref effectCompose;
    SharedPVector3 startEffectScale = this.m_StartEffectScale;
    Vector3 vector3 = startEffectScale != null ? startEffectScale.Value : Vector3.one;
    local1.Scale = vector3;
    effectCompose.Independent = false;
    effectCompose.ForceFollow = true;
    ref EffectCompose local2 = ref effectCompose;
    SharedPFloat startEffectLife = this.m_StartEffectLife;
    double num2 = startEffectLife != null ? (double) startEffectLife.Value / 1000.0 : -1.0;
    local2.DurationTime = (float) num2;
    effectCompose.Parent = (GameObject) null;
    effectCompose.ForceFollowObject = followObj;
    effectCompose.PosOffset = Vector3.zero;
    effectCompose.FollowRotation = true;
    effectCompose.OriginalCreator = (BeUnit) this.EntityCom.m_Entity;
    EffectCompose compose = effectCompose;
    EntityUnit mEntity = this.EntityCom.m_Entity;
    SharedPBool createStartEffect = this.m_RepeatCreateStartEffect;
    if ((createStartEffect != null ? (createStartEffect.Value ? 1 : 0) : 0) != 0)
    {
      SharedPFloat startEffectInterval = this.m_StartEffectInterval;
      float num3 = startEffectInterval != null ? startEffectInterval.Value : (float) int.MaxValue;
      Timing.KillCoroutines(this._startHandle);
      this._startHandle = Timing.CallPeriodicallyAwake((float) int.MaxValue, num3 / 1000f, (Action) (() => this.CreateStartEffect(compose, followObj)), segmen: MEC.Segment.LateUpdate);
    }
    else
      this.CreateStartEffect(compose, followObj);
  }

  private void CreateStartEffect(EffectCompose compose, GameObject followObj)
  {
    EntityLaserComponent.LaserEffect laserEffect = new EntityLaserComponent.LaserEffect(Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose, (LoadSuccessesNextFrameCallBack) (effectObject =>
    {
      if (!(bool) (UnityEngine.Object) followObj)
        return;
      effectObject.ResetFollowRotOffset(followObj.transform.rotation);
    })));
    SharedPFloat startEffectLife = this.m_StartEffectLife;
    float num = startEffectLife != null ? startEffectLife.Value : 0.0f;
    if ((double) num > 0.0)
      laserEffect.DestroyEffectByTimer(num / 1000f);
    this._startEffects.Add(laserEffect);
  }

  private void CreateFinalEffect()
  {
    SharedPInt endEffectId = this.m_EndEffectID;
    int num1 = endEffectId != null ? endEffectId.Value : 0;
    if (num1 <= 0)
      return;
    Vector3 vector3_1 = this.StartPos;
    if (this.R_EndEffectPos != null && this.R_EndEffectPos.Value != Vector3.zero)
      vector3_1 = this.R_EndEffectPos.Value;
    else if ((bool) (UnityEngine.Object) this.m_LineEffect)
      vector3_1 = this.m_LineEffect.transform.position;
    else if ((bool) (UnityEngine.Object) this.EntityCom.m_EntityObj)
      vector3_1 = this.EntityCom.m_EntityObj.transform.position;
    EffectCompose effectCompose = new EffectCompose();
    effectCompose.ExcelID = num1;
    effectCompose.Position = vector3_1;
    effectCompose.Rotation = Quaternion.identity;
    ref EffectCompose local = ref effectCompose;
    SharedPVector3 finalEffectScale = this.m_FinalEffectScale;
    Vector3 vector3_2 = finalEffectScale != null ? finalEffectScale.Value : Vector3.one;
    local.Scale = vector3_2;
    effectCompose.Independent = true;
    effectCompose.ForceFollow = false;
    effectCompose.Parent = (GameObject) null;
    effectCompose.ForceFollowObject = (GameObject) null;
    effectCompose.PosOffset = Vector3.zero;
    effectCompose.DurationTime = -1f;
    effectCompose.FollowRotation = false;
    effectCompose.OriginalCreator = (BeUnit) this.EntityCom.m_Entity;
    EffectCompose compose = effectCompose;
    SharedPBool repeatCreateEndEffect = this.m_RepeatCreateEndEffect;
    if ((repeatCreateEndEffect != null ? (repeatCreateEndEffect.Value ? 1 : 0) : 0) != 0)
    {
      SharedPFloat finalEffectInterval = this.m_FinalEffectInterval;
      float num2 = finalEffectInterval != null ? finalEffectInterval.Value : (float) int.MaxValue;
      Timing.KillCoroutines(this._finalHandle);
      this._finalHandle = Timing.CallPeriodicallyAwake((float) int.MaxValue, num2 / 1000f, this.CreateFinalEffect(compose), segmen: MEC.Segment.LateUpdate);
    }
    else
      this._finalEffects.Add(new EntityLaserComponent.LaserEffect(Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose, new LoadSuccessesNextFrameCallBack(this.NextFrameCallBack))));
  }

  private Action CreateFinalEffect(EffectCompose compose)
  {
    return (Action) (() =>
    {
      EntityLaserComponent.LaserEffect laserEffect = new EntityLaserComponent.LaserEffect(Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose, new LoadSuccessesNextFrameCallBack(this.NextFrameCallBack)));
      SharedPFloat finalEffectLife = this.m_FinalEffectLife;
      if ((finalEffectLife != null ? ((double) finalEffectLife.Value > 0.0 ? 1 : 0) : 0) != 0)
        laserEffect.DestroyEffectByTimer(this.m_FinalEffectLife.Value / 1000f);
      this._finalEffects.Add(laserEffect);
    });
  }

  private void NextFrameCallBack(EffectObject effectObject)
  {
    if (!((UnityEngine.Object) effectObject != (UnityEngine.Object) null) || this.m_LineEffectData == null || !(bool) (UnityEngine.Object) this.m_LineEffect)
      return;
    SharedPInt finalEffectAudioId = this.m_FinalEffectAudioID;
    if ((finalEffectAudioId != null ? (finalEffectAudioId.Value > 0 ? 1 : 0) : 0) == 0 || (bool) (UnityEngine.Object) this.voiceObj)
      return;
    this.voiceObj = new GameObject($"LaserEndVoice_{this.m_FinalEffectAudioID.Value}");
    if (this.EntityCom?.m_Entity?.OriginalCreator == null)
      return;
    BeUnit originalCreator = this.EntityCom.m_Entity.OriginalCreator;
    int beUnitID = originalCreator != null ? originalCreator.ExcelID : 16100038;
    if (this.m_FinalEffectAudioindex == null)
      Singleton<AudioManager>.instance.PlayBeUnitVoice(this.m_FinalEffectAudioID.Value, beUnitID, this.voiceObj, eventNameCbFun: (Action<string>) (eventName => this.voiceEvent = eventName));
    else
      Singleton<AudioManager>.instance.PlayBeUnitVoice(this.m_FinalEffectAudioID.Value, beUnitID, this.voiceObj, this.m_FinalEffectAudioindex.Value, eventNameCbFun: (Action<string>) (eventName => this.voiceEvent = eventName));
  }

  private void LaserBeam(bool isBlockEffect)
  {
    this.blockEffect = isBlockEffect;
    this.impactNum = 0.0f;
    this.progressNum = 0.0f;
    this.updateNum = 1f;
    this.inDissipate = false;
    this.curTime = 0.0f;
    this.damageTimer = 0.0f;
    this._lastTimer = 0.0f;
    SharedPVector3 rayScale = this.m_RayScale;
    this.lastUpdateLineEffectScale = rayScale != null ? rayScale.Value : Vector3.one;
    this.dissipateScale = this.lastUpdateLineEffectScale;
    this.updateBaseScale = this.lastUpdateLineEffectScale;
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
    SharedPFloat damageInterval = this.m_DamageInterval;
    this.m_DmgIntervalValue = damageInterval != null ? damageInterval.Value : 0.0f;
    this.m_LaserTrigger?.Init();
    if (!isBlockEffect)
      this._raycastHandle = Timing.CallPeriodicallyAwake(this.lifeTime, 0.0f, new Action(this.RenderUpdate), new Action(this.EnterDissipateStage), MEC.Segment.LateUpdate);
    else
      this._raycastHandle = Timing.CallPeriodicallyAwake(this.lifeTime, 0.0f, new Action(this.LogicUpdate), new Action(this.EnterDissipateStage), MEC.Segment.LateUpdate);
  }

  private void RenderUpdate()
  {
    if (this.CheckLineEffect() || (double) GameGlobalManager.GlobalTimeScale <= 0.0)
      return;
    this.m_BeDmgUtils?.Value?.Clear();
    SharedPFloat progressSpeed1 = this.m_ProgressSpeed;
    float progressSpeed2 = progressSpeed1 != null ? progressSpeed1.Value : 1f;
    this.UpdateRenderScale();
    this.curTime += Time.deltaTime;
    this.damageTimer += Time.deltaTime * 1000f;
    this._damageIntervalTimer += Time.deltaTime * 1000f;
    SharedPFloat damageInterval1 = this.m_DamageInterval;
    this.m_DmgIntervalValue = damageInterval1 != null ? damageInterval1.Value : 0.0f;
    if (!this.CalculateLaser(this.inDissipate))
      this.DisposeWithDissipateEnd();
    else if ((double) this.curTime >= (double) this.lifeTime && !this.inDissipate)
    {
      if (!this.IsConfigDissipate())
      {
        this.DisposeWithDissipateEnd();
      }
      else
      {
        this.inDissipate = true;
        this.SetDissipateScale();
        this.OnDispose();
      }
    }
    else
    {
      bool flag1 = false;
      Vector3 laserDrawDir;
      if (!this.inDissipate)
      {
        flag1 = this.CheckHitAndDecal(out laserDrawDir);
        this.lastLaserDir = laserDrawDir;
      }
      else
      {
        laserDrawDir = this.lastLaserDir;
        if (this.UpdateRenderDissipateScale(progressSpeed2))
          return;
      }
      Vector3 endPos = this.RayStartPos + laserDrawDir;
      float magnitude1 = (endPos - this.RayStartPos).magnitude;
      float magnitude2 = (endPos - this.StartPos).magnitude;
      this.UpdateRenderLaserDir(endPos, magnitude2);
      bool flag2 = false;
      if ((double) this.damageTimer - (double) this._lastTimer > (double) this.m_DmgIntervalValue)
      {
        this.AttrComponent?.OnEnter();
        this._lastTimer = this.damageTimer;
        flag2 = true;
      }
      this.R_EndEffectPos?.SetValue(endPos);
      if (this.inDissipate)
        return;
      int count = this.CheckDmgRaycast(flag1 ? magnitude1 : this.LaserMaxDistance());
      if (count <= 0)
        return;
      this.FilterUnitColliders(count, this.LaserDir.normalized, this.RayStartPos);
      if (this.UnitColliderDict.Count <= 0)
        return;
      foreach (KeyValuePair<BeUnit, (float, Collider, Vector3)> keyValuePair in this.UnitColliderDict)
      {
        if (flag2)
        {
          if (this.m_DamageType == EntityLaserComponent.RayDamageType.RangeDmg)
          {
            Vector3 position = keyValuePair.Value.Item2.transform.position;
            double damageIntervalTimer = (double) this._damageIntervalTimer;
            SharedPFloat damageInterval2 = this.m_DamageInterval;
            double dmgInterval = damageInterval2 != null ? (double) damageInterval2.Value : 1.0;
            SharedPInt damageCount = this.m_DamageCount;
            int dmgCount = damageCount != null ? damageCount.Value : int.MaxValue;
            this.RangeDmgCheck(position, (float) damageIntervalTimer, (float) dmgInterval, dmgCount);
          }
          else
          {
            BeUnit key = keyValuePair.Key;
            Collider hitCollider = keyValuePair.Value.Item2;
            Vector3 hitPoint = keyValuePair.Value.Item3;
            double damageIntervalTimer = (double) this._damageIntervalTimer;
            SharedPFloat damageInterval3 = this.m_DamageInterval;
            double oriDmgInterval = damageInterval3 != null ? (double) damageInterval3.Value : 1.0;
            SharedPInt damageCount = this.m_DamageCount;
            int maxDmgCount = damageCount != null ? damageCount.Value : int.MaxValue;
            this.UtilDmgCheck(key, hitCollider, hitPoint, (float) damageIntervalTimer, (float) oriDmgInterval, maxDmgCount);
          }
        }
      }
    }
  }

  private void LogicUpdate()
  {
    if ((double) GameGlobalManager.GlobalTimeScale <= 0.0)
      return;
    this.m_BeDmgUtils?.Value?.Clear();
    SharedPFloat progressSpeed = this.m_ProgressSpeed;
    if (progressSpeed != null)
    {
      double num = (double) progressSpeed.Value;
    }
    this.curTime += Time.deltaTime;
    this.damageTimer += Time.deltaTime * 1000f;
    this._damageIntervalTimer += Time.deltaTime * 1000f;
    if (!this.CalculateLaser(this.inDissipate))
      this.DisposeWithDissipateEnd();
    else if ((double) this.curTime >= (double) this.lifeTime && !this.inDissipate)
    {
      this.inDissipate = true;
      this.SetDissipateScale();
      this.OnDispose();
    }
    else
    {
      bool flag = false;
      Vector3 laserDrawDir;
      if (!this.inDissipate)
      {
        flag = this.CheckHitAndDecal(out laserDrawDir);
        this.lastLaserDir = laserDrawDir;
      }
      else
        laserDrawDir = this.lastLaserDir;
      Vector3 vector3 = this.RayStartPos + laserDrawDir;
      float magnitude1 = (vector3 - this.RayStartPos).magnitude;
      double magnitude2 = (double) (vector3 - this.StartPos).magnitude;
      if ((double) this.damageTimer - (double) this._lastTimer > (double) this.m_DmgIntervalValue)
      {
        this.AttrComponent?.OnEnter();
        this._lastTimer = this.damageTimer;
      }
      this.R_EndEffectPos?.SetValue(vector3);
      if (this.inDissipate)
        return;
      int count = this.CheckDmgRaycast(flag ? magnitude1 : this.LaserMaxDistance());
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
          double damageIntervalTimer = (double) this._damageIntervalTimer;
          SharedPFloat damageInterval = this.m_DamageInterval;
          double dmgInterval = damageInterval != null ? (double) damageInterval.Value : 1.0;
          SharedPInt damageCount = this.m_DamageCount;
          int dmgCount = damageCount != null ? damageCount.Value : int.MaxValue;
          this.RangeDmgCheck(position, (float) damageIntervalTimer, (float) dmgInterval, dmgCount);
        }
        else
        {
          BeUnit key = keyValuePair.Key;
          Collider hitCollider = keyValuePair.Value.Item2;
          Vector3 hitPoint = keyValuePair.Value.Item3;
          double damageIntervalTimer = (double) this._damageIntervalTimer;
          SharedPFloat damageInterval = this.m_DamageInterval;
          double oriDmgInterval = damageInterval != null ? (double) damageInterval.Value : 1.0;
          SharedPInt damageCount = this.m_DamageCount;
          int maxDmgCount = damageCount != null ? damageCount.Value : int.MaxValue;
          this.UtilDmgCheck(key, hitCollider, hitPoint, (float) damageIntervalTimer, (float) oriDmgInterval, maxDmgCount);
        }
      }
    }
  }

  private bool CheckHitAndDecal(out Vector3 laserDrawDir)
  {
    RaycastHit hitInfo;
    int num = this.CheckHitRaycast(out hitInfo) ? 1 : 0;
    if (num != 0)
    {
      laserDrawDir = this.CalHitLaserDir(hitInfo);
      this.StartDecal(hitInfo);
      return num != 0;
    }
    laserDrawDir = this.LaserDir.normalized * this.LaserMaxDistance();
    this.StopDecal();
    return num != 0;
  }

  private void UpdateRenderScale()
  {
    SharedPFloat impactProgressSpeed = this.m_ImpactProgressSpeed;
    float impactSpeed = impactProgressSpeed != null ? impactProgressSpeed.Value : 1f;
    SharedPVector3 rayScale = this.m_RayScale;
    Vector3 scale = rayScale != null ? rayScale.Value : Vector3.one;
    Vector3 localScale = this.m_LineEffect.CachedTransform.localScale;
    if (this.inDissipate)
      return;
    if ((double) this.impactNum < 1.0)
    {
      this.SetScaleByImpactCurve(scale, impactSpeed, localScale);
    }
    else
    {
      SharedPFloat updateProgressSpeed = this.m_UpdateProgressSpeed;
      float updateSpeed = updateProgressSpeed != null ? updateProgressSpeed.Value : 1f;
      if (!scale.Equals(this.lastUpdateLineEffectScale))
        this.UpdateScale(localScale, scale);
      if ((double) this.updateNum >= 1.0)
        return;
      this.SetScaleByUpdateCurve(scale, updateSpeed, localScale);
    }
  }

  private bool UpdateRenderDissipateScale(float progressSpeed)
  {
    this.StopDecal();
    if ((double) this.progressNum >= 1.0)
    {
      this.DissipateEnd();
      return true;
    }
    if (this.m_ProgressCurve == null)
    {
      this.progressNum = 1f;
    }
    else
    {
      this.progressNum += Time.deltaTime * progressSpeed;
      float num = this.m_ProgressCurve.Evaluate(this.progressNum);
      Vector3 vector3 = new Vector3(this.dissipateScale.x * num, this.dissipateScale.y * num, this.dissipateScale.z);
      if ((bool) (UnityEngine.Object) this.m_LineEffect)
        this.m_LineEffect.CachedTransform.localScale = vector3;
    }
    return false;
  }

  private bool IsConfigDissipate() => this.m_ProgressCurve != null;

  private void UpdateRenderLaserDir(Vector3 endPos, float effectMag)
  {
    if (!(bool) (UnityEngine.Object) this.m_LineEffect)
      return;
    Transform transform1 = this.m_LineEffect.CachedTransform;
    if (!(bool) (UnityEngine.Object) transform1)
      transform1 = this.m_LineEffect.transform;
    if (!(bool) (UnityEngine.Object) transform1)
      return;
    transform1.position = this.StartPos;
    Vector3 forward = endPos - transform1.position;
    Quaternion quaternion = Quaternion.LookRotation(forward);
    transform1.rotation = quaternion;
    transform1.SetLocalScaleZ(effectMag);
    ILaserTrigger laserTrigger = this.m_LaserTrigger;
    if (laserTrigger != null)
    {
      Vector3 startPos = this.StartPos;
      Vector3 dir = forward;
      SharedPVector3 rayCollisionRadius = this.m_RayCollisionRadius;
      Vector3 scale = rayCollisionRadius != null ? rayCollisionRadius.Value : Vector3.one;
      Transform transform2 = this.m_LineEffect.transform;
      EntityObject mEntityObj = this.EntityCom.m_EntityObj;
      laserTrigger.UpdateLaserTrigger(startPos, dir, scale, transform2, (BeObject) mEntityObj);
    }
    if (this._linkEffect != null && this._linkEffect.isValid)
    {
      this._linkEffect?.UpdatePosAndRot(this.StartPos, this.m_LineEffect.transform.rotation);
      this._linkEffect?.UpdateScale(this.m_LinkScale.Value);
    }
    if (!LinqExtensions.IsNullOrEmpty<EntityLaserComponent.LaserEffect>((IList<EntityLaserComponent.LaserEffect>) this._startEffects))
    {
      for (int index = 0; index < this._startEffects.Count; ++index)
        this._startEffects[index]?.ForceFollow();
    }
    if (LinqExtensions.IsNullOrEmpty<EntityLaserComponent.LaserEffect>((IList<EntityLaserComponent.LaserEffect>) this._finalEffects))
      return;
    if ((bool) (UnityEngine.Object) this.voiceObj)
      this.voiceObj.transform.position = endPos;
    foreach (EntityLaserComponent.LaserEffect finalEffect in this._finalEffects)
      finalEffect?.UpdatePos(endPos);
  }

  private void SetScaleByUpdateCurve(Vector3 scale, float updateSpeed, Vector3 curScale)
  {
    if (this.m_UpdateCurve == null)
    {
      this.updateNum = 1f;
      this.m_LineEffect.CachedTransform.localScale = scale;
    }
    else
    {
      float num1 = scale.x - this.updateBaseScale.x;
      float num2 = scale.y - this.updateBaseScale.y;
      this.updateNum += Time.deltaTime * updateSpeed;
      float num3 = this.m_UpdateCurve.Evaluate(this.updateNum);
      this.m_LineEffect.CachedTransform.localScale = new Vector3(this.updateBaseScale.x + num1 * num3, this.updateBaseScale.y + num2 * num3, curScale.z);
    }
  }

  private void UpdateScale(Vector3 curScale, Vector3 scale)
  {
    this.updateNum = 0.0f;
    this.updateBaseScale = curScale;
    this.lastUpdateLineEffectScale = scale;
  }

  private void SetScaleByImpactCurve(Vector3 scale, float impactSpeed, Vector3 curScale)
  {
    if (this.m_ImpactCurve == null)
    {
      this.impactNum = 1f;
      this.m_LineEffect.CachedTransform.localScale = scale;
    }
    else
    {
      this.impactNum += Time.deltaTime * impactSpeed;
      float num = this.m_ImpactCurve.Evaluate(this.impactNum);
      this.m_LineEffect.CachedTransform.localScale = new Vector3(scale.x * num, scale.y * num, curScale.z);
    }
  }

  private bool CheckLineEffect()
  {
    return (UnityEngine.Object) this.m_LineEffect == (UnityEngine.Object) null || (UnityEngine.Object) this.m_LineEffect.CachedTransform == (UnityEngine.Object) null;
  }

  private void DissipateEnd()
  {
    Timing.KillCoroutines(this._startHandle);
    Timing.KillCoroutines(this._finalHandle);
    Timing.KillCoroutines(this._raycastHandle);
    Timing.KillCoroutines(this._dissipateHandle);
    if ((bool) (UnityEngine.Object) this.voiceObj)
    {
      try
      {
        Singleton<AudioManager>.instance.StopVoice(this.voiceEvent, this.voiceObj);
        UnityEngine.Object.Destroy((UnityEngine.Object) this.voiceObj);
      }
      catch (Exception ex)
      {
        LogManager.LogError($"[DissipateEnd] Voice Clean Error: {ex}");
      }
    }
    this.RecycleEffects();
  }

  private void EnterDissipateStage()
  {
    if (!this.isDispose)
      this.OnDispose();
    Timing.KillCoroutines(this._raycastHandle);
    this._dissipateHandle = Timing.CallPeriodicallyAwake(this.dissipateMaxTime, 0.0f, new Action(this.DissipateUpdate), new Action(this.DissipateEnd), MEC.Segment.LateUpdate);
  }

  private void DissipateUpdate()
  {
    if (this.m_LineEffectData == null || !(bool) (UnityEngine.Object) this.m_LineEffect)
      this.DissipateEnd();
    else
      this.RenderUpdate();
  }

  protected override void OnDispose()
  {
    if (this.isDispose)
      return;
    if (!this.inDissipate)
    {
      this.SetDissipateScale();
      this.inDissipate = true;
    }
    base.OnDispose();
    if (this.blockEffect)
      this.DissipateEnd();
    else
      this.EnterDissipateStage();
  }

  private void DisposeWithDissipateEnd()
  {
    this.OnDispose();
    this.DissipateEnd();
  }

  private void SetDissipateScale()
  {
    if ((bool) (UnityEngine.Object) this.m_LineEffect)
      this.dissipateScale = this.m_LineEffect.CachedTransform.localScale;
    else
      this.dissipateScale = Vector3.one;
  }

  private void RecycleEffects()
  {
    try
    {
      this.m_LineEffectData?.Recycle();
    }
    catch (Exception ex)
    {
      LogManager.LogError($"[RecycleEffects] m_LineEffectData Recycle Error: {ex}");
    }
    finally
    {
      this.m_LineEffectData = (EffectData) null;
    }
    this.m_LineEffect = (EffectObject) null;
    if (!LinqExtensions.IsNullOrEmpty<EntityLaserComponent.LaserEffect>((IList<EntityLaserComponent.LaserEffect>) this._startEffects))
    {
      foreach (EntityLaserComponent.LaserEffect startEffect in this._startEffects)
        startEffect?.Dispose();
    }
    this._startEffects?.Clear();
    if (!LinqExtensions.IsNullOrEmpty<EntityLaserComponent.LaserEffect>((IList<EntityLaserComponent.LaserEffect>) this._finalEffects))
    {
      foreach (EntityLaserComponent.LaserEffect finalEffect in this._finalEffects)
        finalEffect?.Dispose();
    }
    this._finalEffects?.Clear();
    this._linkEffect?.Dispose();
  }
}

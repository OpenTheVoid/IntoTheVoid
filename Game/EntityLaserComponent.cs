// Decompiled with JetBrains decompiler
// Type: EntityLaserComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Pool;
using MEC;
using Opsive.UltimateCharacterController.Utility;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

using TPS.RunTime;
using TPSFramework;
using Unity.Mathematics;
using UnityEngine;

#nullable disable
[Obsolete("旧版已废弃")]
public class EntityLaserComponent : LaserCompentBase
{
  public SharedPFloat m_StartEffectInterval;
  public SharedPFloat m_StartEffectLife;
  public SharedPVector3 m_StartEffectScale;
  public SharedPInt m_BeHitEffectID;
  public SharedPFloat m_BeHitEffectLife;
  public EntityLaserComponent.HitEffectPosType m_posType = EntityLaserComponent.HitEffectPosType.RayHitColliderPos;
  public TPSData.PointType m_pointType;
  public SharedPVector3 m_BeHitEffectScale;
  public SharedPInt m_BeHitAudioID;
  public SharedPFloat m_FinalEffectInterval;
  public SharedPFloat m_FinalEffectLife;
  public SharedPVector3 m_FinalEffectScale;
  public SharedPVector3 m_RayScale;
  public MyLayerMask m_RaycastHitLayer;
  public SharedPVector3 m_DmgRayRadius;
  public EntityLaserComponent.RayDamageType m_DamageType;
  public CollisionType m_CollisionType;
  public SharedPInt m_DecalPrefabID;
  public SharedPFloat m_DecalInterval;
  private EffectObject m_LineEffect;
  private Vector3 targetPos;
  private CoroutineHandle _updateHandle;
  private CoroutineHandle _startHandle;
  private CoroutineHandle _finalHandle;
  private CoroutineHandle _raycastHandle;
  private CoroutineHandle _decalHandle;
  private List<EntityLaserComponent.LaserEffect> startEffects;
  private List<EntityLaserComponent.LaserEffect> finalEffects;
  private List<EntityLaserComponent.LaserEffect> beHitEffects;
  private EntityLaserComponent.LaserEffect linkEffect;
  private Dictionary<BeUnit, LaserCompentBase.LaserUtilDamage> dic;
  private bool _isFirst = true;
  private bool _isDone;
  private bool _canCreateDecal = true;
  private Vector3 lastRayScale = Vector3.one;
  private List<Collider> colliderList;
  private RaycastHit[] raycastHits = new RaycastHit[5];
  private float damageIntervalTimer;
  private Dictionary<BeUnit, (float, Collider, Vector3)> unitColliderDict;

  public override void OnAwake(int uid)
  {
    base.OnAwake(uid);
    this.m_StartEffectInterval?.SafeSetReferenceID(uid);
    this.m_StartEffectLife?.SafeSetReferenceID(uid);
    this.m_StartEffectScale?.SafeSetReferenceID(uid);
    this.m_BeHitEffectID?.SafeSetReferenceID(uid);
    this.m_BeHitEffectLife?.SafeSetReferenceID(uid);
    this.m_BeHitEffectScale?.SafeSetReferenceID(uid);
    this.m_BeHitAudioID?.SafeSetReferenceID(uid);
    this.m_FinalEffectInterval?.SafeSetReferenceID(uid);
    this.m_FinalEffectLife?.SafeSetReferenceID(uid);
    this.m_FinalEffectScale?.SafeSetReferenceID(uid);
    this.m_RayScale?.SafeSetReferenceID(uid);
    this.m_DmgRayRadius?.SafeSetReferenceID(uid);
    this.m_CollisionType.SafeSetReferenceID(uid);
    this.m_DecalInterval?.SafeSetReferenceID(uid);
    this.m_DecalPrefabID?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    EntityLaserComponent com = ReferencePool.Acquire<EntityLaserComponent>();
    com.m_RaycastHitLayer = this.m_RaycastHitLayer;
    com.m_StartEffectInterval = this.m_StartEffectInterval?.Copy();
    com.m_StartEffectLife = this.m_StartEffectLife?.Copy();
    com.m_StartEffectScale = this.m_StartEffectScale?.Copy();
    com.m_BeHitEffectID = this.m_BeHitEffectID?.Copy();
    com.m_BeHitEffectLife = this.m_BeHitEffectLife?.Copy();
    com.m_BeHitEffectScale = this.m_BeHitEffectScale?.Copy();
    com.m_BeHitAudioID = this.m_BeHitAudioID?.Copy();
    com.m_posType = this.m_posType;
    com.m_pointType = this.m_pointType;
    com.m_FinalEffectInterval = this.m_FinalEffectInterval?.Copy();
    com.m_FinalEffectLife = this.m_FinalEffectLife?.Copy();
    com.m_FinalEffectScale = this.m_FinalEffectScale?.Copy();
    com.m_RayScale = this.m_RayScale?.Copy();
    com.m_DmgRayRadius = this.m_DmgRayRadius?.Copy();
    com.m_DamageType = this.m_DamageType;
    com.m_CollisionType = this.m_CollisionType.Copy();
    com.m_DecalPrefabID = this.m_DecalPrefabID?.Copy();
    com.m_DecalInterval = this.m_DecalInterval?.Copy();
    this.CopyComp((LaserCompentBase) com);
    return (IComponent) com;
  }

  public override void Clear()
  {
    base.Clear();
    SharedPFloat startEffectInterval = this.m_StartEffectInterval;
    if (startEffectInterval != null)
      ((IReference) startEffectInterval).Release();
    SharedPFloat startEffectLife = this.m_StartEffectLife;
    if (startEffectLife != null)
      ((IReference) startEffectLife).Release();
    SharedPVector3 startEffectScale = this.m_StartEffectScale;
    if (startEffectScale != null)
      ((IReference) startEffectScale).Release();
    SharedPInt beHitEffectId = this.m_BeHitEffectID;
    if (beHitEffectId != null)
      ((IReference) beHitEffectId).Release();
    SharedPFloat beHitEffectLife = this.m_BeHitEffectLife;
    if (beHitEffectLife != null)
      ((IReference) beHitEffectLife).Release();
    SharedPVector3 beHitEffectScale = this.m_BeHitEffectScale;
    if (beHitEffectScale != null)
      ((IReference) beHitEffectScale).Release();
    SharedPInt beHitAudioId = this.m_BeHitAudioID;
    if (beHitAudioId != null)
      ((IReference) beHitAudioId).Release();
    SharedPFloat finalEffectInterval = this.m_FinalEffectInterval;
    if (finalEffectInterval != null)
      ((IReference) finalEffectInterval).Release();
    SharedPFloat finalEffectLife = this.m_FinalEffectLife;
    if (finalEffectLife != null)
      ((IReference) finalEffectLife).Release();
    SharedPVector3 finalEffectScale = this.m_FinalEffectScale;
    if (finalEffectScale != null)
      ((IReference) finalEffectScale).Release();
    SharedPVector3 dmgRayRadius = this.m_DmgRayRadius;
    if (dmgRayRadius != null)
      ((IReference) dmgRayRadius).Release();
    SharedPVector3 rayScale = this.m_RayScale;
    if (rayScale != null)
      ((IReference) rayScale).Release();
    SharedPInt decalPrefabId = this.m_DecalPrefabID;
    if (decalPrefabId != null)
      ((IReference) decalPrefabId).Release();
    this.m_CollisionType.Release();
    SharedPFloat decalInterval = this.m_DecalInterval;
    if (decalInterval == null)
      return;
    ((IReference) decalInterval).Release();
  }

  private void CreateLaser()
  {
    this.startEffects = new List<EntityLaserComponent.LaserEffect>();
    this.finalEffects = new List<EntityLaserComponent.LaserEffect>();
    this.beHitEffects = new List<EntityLaserComponent.LaserEffect>();
    this.m_IMove?.Init(this.m_EntityObj);
    this.CreateRayEffect();
  }

  private void CreateLinkEffect()
  {
    if (this.m_LinkEffectID == null || this.m_LinkEffectID.Value <= 0)
      return;
    SharedPInt linkEffectId = this.m_LinkEffectID;
    int num = linkEffectId != null ? linkEffectId.Value : 0;
    EffectCompose effectCompose = new EffectCompose();
    effectCompose.ExcelID = num;
    effectCompose.Position = this.m_StartPos;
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
    effectCompose.OriginalCreator = (BeUnit) this.m_Entity;
    EffectCompose compose = effectCompose;
    // ISSUE: method pointer
    Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose, new LoadSuccessesNextFrameCallBack(this.\u003CCreateLinkEffect\u003Eg__CallBack\u007C42_0));
  }

  private void CreateStartEffect()
  {
    SharedPInt startEffectId1 = this.m_StartEffectID;
    if ((startEffectId1 != null ? (startEffectId1.Value <= 0 ? 1 : 0) : 0) != 0)
      return;
    SharedPInt startEffectId2 = this.m_StartEffectID;
    int num1 = startEffectId2 != null ? startEffectId2.Value : 0;
    GameObject gameObject = (GameObject) null;
    if (this.m_Entity == null)
    {
      LogManager.ECLogError((EntityComponentBase) this, "m_Entity==null");
    }
    else
    {
      if ((bool) (UnityEngine.Object) this.m_LineEffect)
        gameObject = this.m_LineEffect.gameObject;
      else if ((bool) (UnityEngine.Object) this.m_EntityObj)
        gameObject = this.m_EntityObj.gameObject;
      EffectCompose effectCompose = new EffectCompose();
      effectCompose.ExcelID = num1;
      effectCompose.Position = (UnityEngine.Object) gameObject == (UnityEngine.Object) null ? Vector3.zero : gameObject.transform.position;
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
      effectCompose.ForceFollowObject = gameObject;
      effectCompose.PosOffset = Vector3.zero;
      effectCompose.FollowRotation = true;
      effectCompose.OriginalCreator = (BeUnit) this.m_Entity;
      EffectCompose compose = effectCompose;
      SharedPFloat startEffectInterval = this.m_StartEffectInterval;
      this._startHandle = Timing.CallPeriodicallyAwake((float) int.MaxValue, (startEffectInterval != null ? startEffectInterval.Value : (float) int.MaxValue) / 1000f, (Action) (() => Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose, new LoadSuccessesNextFrameCallBack(CallBack))), segmen: MEC.Segment.LateUpdate);
    }

    void CallBack(EffectObject effectObject)
    {
      if (!(bool) (UnityEngine.Object) effectObject)
        return;
      if (this._isDone)
      {
        Singleton<EffectManager>.instance.RecycleEffect(effectObject.gameObject);
      }
      else
      {
        EntityLaserComponent.LaserEffect laserEffect = new EntityLaserComponent.LaserEffect(effectObject);
        this.startEffects.Add(laserEffect);
        SharedPFloat startEffectLife = this.m_StartEffectLife;
        if ((startEffectLife != null ? ((double) startEffectLife.Value > 0.0 ? 1 : 0) : 0) == 0)
          return;
        laserEffect.DestroyEffectByTimer(this.m_StartEffectLife.Value / 1000f);
      }
    }
  }

  private void CreateFinalEffect()
  {
    SharedPInt endEffectId1 = this.m_EndEffectID;
    if ((endEffectId1 != null ? (endEffectId1.Value <= 0 ? 1 : 0) : 0) != 0)
      return;
    Vector3 vector3_1 = this.m_StartPos;
    if (this.R_EndEffectPos != null && this.R_EndEffectPos.Value != Vector3.zero)
      vector3_1 = this.R_EndEffectPos.Value;
    else if ((bool) (UnityEngine.Object) this.m_LineEffect)
      vector3_1 = this.m_LineEffect.transform.position;
    else if ((bool) (UnityEngine.Object) this.m_EntityObj)
      vector3_1 = this.m_EntityObj.transform.position;
    EffectCompose effectCompose = new EffectCompose();
    ref EffectCompose local1 = ref effectCompose;
    SharedPInt endEffectId2 = this.m_EndEffectID;
    int num = endEffectId2 != null ? endEffectId2.Value : 0;
    local1.ExcelID = num;
    effectCompose.Position = vector3_1;
    effectCompose.Rotation = Quaternion.identity;
    ref EffectCompose local2 = ref effectCompose;
    SharedPVector3 finalEffectScale = this.m_FinalEffectScale;
    Vector3 vector3_2 = finalEffectScale != null ? finalEffectScale.Value : Vector3.one;
    local2.Scale = vector3_2;
    effectCompose.Independent = true;
    effectCompose.ForceFollow = false;
    effectCompose.Parent = (GameObject) null;
    effectCompose.ForceFollowObject = (GameObject) null;
    effectCompose.PosOffset = Vector3.zero;
    effectCompose.DurationTime = -1f;
    effectCompose.FollowRotation = false;
    effectCompose.OriginalCreator = (BeUnit) this.m_Entity;
    EffectCompose compose = effectCompose;
    SharedPFloat finalEffectInterval = this.m_FinalEffectInterval;
    this._finalHandle = Timing.CallPeriodicallyAwake((float) int.MaxValue, (finalEffectInterval != null ? finalEffectInterval.Value : (float) int.MaxValue) / 1000f, (Action) (() => Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose, new LoadSuccessesNextFrameCallBack(CallBack))), segmen: MEC.Segment.LateUpdate);

    void CallBack(EffectObject effectObject)
    {
      if (!((UnityEngine.Object) effectObject != (UnityEngine.Object) null))
        return;
      EntityLaserComponent.LaserEffect laserEffect = new EntityLaserComponent.LaserEffect(effectObject);
      this.finalEffects.Add(laserEffect);
      SharedPFloat finalEffectLife = this.m_FinalEffectLife;
      if ((finalEffectLife != null ? ((double) finalEffectLife.Value > 0.0 ? 1 : 0) : 0) == 0)
        return;
      laserEffect.DestroyEffectByTimer(this.m_FinalEffectLife.Value / 1000f);
    }
  }

  private void CreateRayEffect()
  {
    SharedPInt lineEffectId1 = this.m_LineEffectID;
    if ((lineEffectId1 != null ? (lineEffectId1.Value <= 0 ? 1 : 0) : 0) != 0)
      return;
    SharedPVector3 rayScale1 = this.m_RayScale;
    this.lastRayScale = rayScale1 != null ? rayScale1.Value : Vector3.one;
    this.CalculateLaser();
    EffectCompose effectCompose = new EffectCompose();
    ref EffectCompose local1 = ref effectCompose;
    SharedPInt lineEffectId2 = this.m_LineEffectID;
    int num = lineEffectId2 != null ? lineEffectId2.Value : 0;
    local1.ExcelID = num;
    effectCompose.Position = this.m_StartPos;
    effectCompose.Rotation = Quaternion.identity;
    ref EffectCompose local2 = ref effectCompose;
    SharedPVector3 rayScale2 = this.m_RayScale;
    Vector3 vector3 = rayScale2 != null ? rayScale2.Value : Vector3.one;
    local2.Scale = vector3;
    effectCompose.Independent = true;
    effectCompose.ForceFollow = false;
    effectCompose.Parent = (GameObject) null;
    effectCompose.ForceFollowObject = (GameObject) null;
    effectCompose.PosOffset = Vector3.zero;
    effectCompose.DurationTime = -1f;
    effectCompose.FollowRotation = false;
    effectCompose.OriginalCreator = (BeUnit) this.m_Entity;
    EffectCompose compose = effectCompose;
    // ISSUE: method pointer
    Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose, new LoadSuccessesNextFrameCallBack(this.\u003CCreateRayEffect\u003Eg__CallBack\u007C45_0));
  }

  [CompilerGenerated]
  private void \u003CCreateLinkEffect\u003Eg__CallBack\u007C42_0(EffectObject effectObject)
  {
    if (!((UnityEngine.Object) effectObject))
      return;
    if (this._isDone)
      Singleton<EffectManager>.instance.RecycleEffect(effectObject.gameObject);
    else
      this.linkEffect = new EntityLaserComponent.LaserEffect(effectObject);
  }

  [CompilerGenerated]
  private void \u003CCreateRayEffect\u003Eg__CallBack\u007C45_0(EffectObject effectObject)
  {
    if (!((UnityEngine.Object) effectObject != (UnityEngine.Object) null))
      return;
    this.m_LineEffect  = effectObject;
    this._updateHandle = Timing.CallPeriodicallyAwake((float) int.MaxValue, 0.0f, new Action(this.\u003CCreateRayEffect\u003Eb__45_1), (Action) null, MEC.Segment.LateUpdate);
    this.LaserBeam();
    this.CreateLinkEffect();
    this.CreateStartEffect();
    this.CreateFinalEffect();
  }

  [CompilerGenerated]
  private void \u003CCreateRayEffect\u003Eb__45_1()
  {
    if (!((UnityEngine.Object) this.m_LineEffect))
      return;
    this.m_LineEffect.transform.rotation = Quaternion.LookRotation((this.targetPos - this.m_LineEffect.transform.position));
  }

  private void LaserBeam()
  {
    LaserCompentBase.IMove imove = this.m_IMove;
    this._raycastHandle = Timing.CallPeriodicallyAwake(imove != null ? imove.CalculateLifeSec() : 0.0f, 0.0f, new Action(this.Update), new Action(this.OnDone), MEC.Segment.LateUpdate);
  }

  private void Update()
  {
    if ((bool) (UnityEngine.Object) this.m_LineEffect && this.m_RayScale != null && this.lastRayScale != this.m_RayScale.Value)
    {
      this.m_LineEffect.CachedTransform.localScale = this.m_RayScale.Value;
      this.lastRayScale = this.m_RayScale.Value;
    }
    if (!this.CalculateLaser())
    {
      this.OnDone();
    }
    else
    {
      this._isFirst = false;
      Vector3 rayStartPos = this.m_RayStartPos;
      Vector3 halfExtents = new Vector3(this.m_RayRadius.Value.x / 2f, this.m_RayRadius.Value.y / 2f, 0.1f);
      Vector3 normalized1 = this.m_LaserDir.normalized;
      RaycastHit hitInfo = default;
      ref RaycastHit local = ref hitInfo;
      Quaternion orientation = Quaternion.LookRotation(this.m_LaserDir.normalized);
      SharedPFloat laserMaxLength1 = this.m_LaserMaxLength;
      double maxDistance1 = laserMaxLength1 != null ? (double) laserMaxLength1.Value : 100.0;
      int raycastLayer = (int) this.m_RaycastLayer;
      bool flag = Physics.BoxCast(rayStartPos, halfExtents, normalized1, out local, orientation, (float) maxDistance1, raycastLayer);
      Vector3 vector3_1;
      if (flag)
      {
        vector3_1 = this.CalLaserDir(hitInfo);
        this.CreateDecal(hitInfo);
      }
      else
      {
        Vector3 normalized2 = this.m_LaserDir.normalized;
        SharedPFloat laserMaxLength2 = this.m_LaserMaxLength;
        double num = laserMaxLength2 != null ? (double) laserMaxLength2.Value : 100.0;
        vector3_1 = normalized2 * (float) num;
      }
      Vector3 pos = this.m_RayStartPos + vector3_1;
      float magnitude1 = (pos - this.m_RayStartPos).magnitude;
      float magnitude2 = (pos - this.m_StartPos).magnitude;
      this.m_LineEffect.transform.position = this.m_StartPos;
      this.m_LineEffect.transform.SetLocalScaleZ(magnitude2);
      if (this.linkEffect != null && this.linkEffect.isValid)
        this.linkEffect.UpdatePosAndRot(this.m_StartPos, this.m_LineEffect.transform.rotation);
      if (!LinqExtensions.IsNullOrEmpty<EntityLaserComponent.LaserEffect>((IList<EntityLaserComponent.LaserEffect>) this.startEffects))
      {
        for (int index = 0; index < this.startEffects.Count; ++index)
          this.startEffects[index]?.ForceFollow();
      }
      if (!LinqExtensions.IsNullOrEmpty<EntityLaserComponent.LaserEffect>((IList<EntityLaserComponent.LaserEffect>) this.finalEffects))
      {
        foreach (EntityLaserComponent.LaserEffect finalEffect in this.finalEffects)
          finalEffect.UpdatePos(pos);
      }
      this.R_EndEffectPos?.SetValue(pos);
      this.targetPos = pos;
      double num1;
      if (!flag)
      {
        SharedPFloat laserMaxLength3 = this.m_LaserMaxLength;
        num1 = laserMaxLength3 != null ? (double) laserMaxLength3.Value : 100.0;
      }
      else
        num1 = (double) magnitude1;
      float maxDistance2 = (float) num1;
      SharedPVector3 dmgRayRadius = this.m_DmgRayRadius;
      Vector3 vector3_2 = dmgRayRadius != null ? dmgRayRadius.Value : this.m_RayRadius.Value;
      int count = Physics.BoxCastNonAlloc(this.m_RayStartPos, new Vector3(vector3_2.x / 2f, vector3_2.y / 2f, 0.1f), this.m_LaserDir.normalized, this.raycastHits, Quaternion.LookRotation(this.m_LaserDir.normalized), maxDistance2, (int) this.m_RaycastHitLayer);
      if (count <= 0)
        return;
      this.damageIntervalTimer += Time.deltaTime * 1000f;
      if (this.dic == null)
        this.dic = new Dictionary<BeUnit, LaserCompentBase.LaserUtilDamage>();
      this.filterUnitColliders(count, this.raycastHits, this.m_LaserDir.normalized, this.m_RayStartPos);
      if (this.unitColliderDict.Count <= 0)
        return;
      foreach (KeyValuePair<BeUnit, (float, Collider, Vector3)> keyValuePair in this.unitColliderDict)
      {
        if (this.m_DamageType == EntityLaserComponent.RayDamageType.RangeDmg)
          this.RangeDmgCheck(keyValuePair.Value.Item2.transform.position);
        else
          this.UtilDmgCheck(keyValuePair.Key, keyValuePair.Value.Item2, keyValuePair.Value.Item3, this.m_RayStartPos);
      }
    }
  }

  private void filterUnitColliders(
    int count,
    RaycastHit[] raycastHits,
    Vector3 laserDir,
    Vector3 rayStartPos)
  {
    if (LinqExtensions.IsNullOrEmpty<RaycastHit>((IList<RaycastHit>) raycastHits))
      return;
    if (this.unitColliderDict == null)
      this.unitColliderDict = new Dictionary<BeUnit, (float, Collider, Vector3)>();
    this.unitColliderDict.Clear();
    for (int index = 0; index < count; ++index)
    {
      RaycastHit raycastHit = raycastHits[index];
      if ((bool) (UnityEngine.Object) raycastHit.collider)
      {
        BeUnit beUnit = this.ColliderToBeUnit(raycastHit.collider);
        if (beUnit != null && !beUnit.Invalid())
        {
          (float, Collider, Vector3) tuple;
          float num1 = this.unitColliderDict.TryGetValue(beUnit, out tuple) ? tuple.Item1 : float.MinValue;
          float num2 = Vector3.Dot((MathUtility.GetColliderCenterPos(raycastHit.collider.transform, raycastHit.collider) - rayStartPos).normalized, laserDir.normalized);
          if ((double) num2 > (double) num1)
            this.unitColliderDict[beUnit] = (num2, raycastHit.collider, raycastHit.point);
        }
      }
    }
  }

  private void CreateDecal(RaycastHit hitInfo)
  {
    if (!this._canCreateDecal || this.m_DecalPrefabID == null || this.m_DecalPrefabID.Value <= 0)
      return;
    Singleton<SurfaceManager>.instance.SpawnEffect(this.m_DecalPrefabID.Value, hitInfo.point, hitInfo.normal, hitInfo.collider.gameObject, this.m_Entity.beObject.gameObject);
    this._canCreateDecal = false;
    SharedPFloat decalInterval = this.m_DecalInterval;
    float delay = (float) ((decalInterval != null ? (double) decalInterval.Value : 2000.0) / 1000.0);
    if (this._decalHandle.IsValid)
      Timing.KillCoroutines(this._decalHandle);
    this._decalHandle = Timing.CallDelayed(delay, (Action) (() => this._canCreateDecal = true));
  }

  private void UtilDmgCheck(
    BeUnit beHitUnit,
    Collider hitCollider,
    Vector3 hitPoint,
    Vector3 startPos)
  {
    LaserCompentBase.LaserUtilDamage laserUtilDamage1;
    if (!this.dic.TryGetValue(beHitUnit, out laserUtilDamage1))
    {
      laserUtilDamage1 = new LaserCompentBase.LaserUtilDamage();
      LaserCompentBase.LaserUtilDamage laserUtilDamage2 = laserUtilDamage1;
      BeUnit beUnit = beHitUnit;
      Collider hurtCollider = hitCollider;
      double mDamageInterval = (double) this.m_DamageInterval.Value;
      SharedPInt damageCount = this.damageCount;
      int damageMaxCount = damageCount != null ? damageCount.Value : 0;
      laserUtilDamage2.Init(beUnit, hurtCollider, 0.0f, (float) mDamageInterval, damageMaxCount);
      this.dic.Add(beHitUnit, laserUtilDamage1);
    }
    else
      laserUtilDamage1.ResetHurtCollider(hitCollider);
    laserUtilDamage1.ResetDmgInterval(this.m_DamageInterval.Value);
    if (!laserUtilDamage1.GiveDamage(this.SingleDamage, this.damageIntervalTimer, hitPoint))
      return;
    Vector3 pos = this.GetPos(hitPoint, beHitUnit.beObject);
    this.SpawnBeHitEffect(beHitUnit, pos);
  }

  private void RangeDmgCheck(Vector3 hitPoint)
  {
    if (this.m_DamageType != EntityLaserComponent.RayDamageType.RangeDmg)
      return;
    Collider[] colliderArray = GameFramework.Pool.ArrayPool<Collider>.Shared.Rent(10);
    ref SharedPVector3 local = ref this.m_CollisionType.dynamicWorldCenter;
    if (local == null)
      local = new SharedPVector3();
    this.m_CollisionType.dynamicWorldCenter.Value = hitPoint;
    if (TPS.RunTime.Utility.CheckOverlapCastByPos(this.m_CollisionType, Quaternion.identity, colliderArray, (int) this.m_RaycastHitLayer, this.colliderList))
    {
      foreach (Collider collider in this.colliderList)
      {
        if ((bool) (UnityEngine.Object) collider)
        {
          BeUnit beUnit1 = this.ColliderToBeUnit(collider);
          if (beUnit1 != null && !beUnit1.Invalid())
          {
            LaserCompentBase.LaserUtilDamage laserUtilDamage1;
            if (!this.dic.TryGetValue(beUnit1, out laserUtilDamage1))
            {
              laserUtilDamage1 = new LaserCompentBase.LaserUtilDamage();
              LaserCompentBase.LaserUtilDamage laserUtilDamage2 = laserUtilDamage1;
              BeUnit beUnit2 = beUnit1;
              Collider hurtCollider = collider;
              double mDamageInterval = (double) this.m_DamageInterval.Value;
              SharedPInt damageCount = this.damageCount;
              int damageMaxCount = damageCount != null ? damageCount.Value : 0;
              laserUtilDamage2.Init(beUnit2, hurtCollider, 0.0f, (float) mDamageInterval, damageMaxCount);
              this.dic.Add(beUnit1, laserUtilDamage1);
            }
            else
              laserUtilDamage1.ResetHurtCollider(collider);
            laserUtilDamage1.ResetDmgInterval(this.m_DamageInterval.Value);
            Vector3 position = collider.transform.position;
            if (laserUtilDamage1.GiveDamage(this.SingleDamage, this.damageIntervalTimer, position))
            {
              Vector3 pos = this.GetPos(collider.transform.position, beUnit1.beObject);
              this.SpawnBeHitEffect(beUnit1, pos);
              TPS.RunTime.Utility.ShowColliderSC(this.m_CollisionType, (Quaternion) quaternion.identity);
            }
          }
        }
      }
    }
    GameFramework.Pool.ArrayPool<Collider>.Shared.Return(colliderArray, true);
  }

  private bool FirstMoveCheck(bool isCalPss)
  {
    if (!this._isFirst || isCalPss)
      return false;
    this.OnDone();
    return true;
  }

  private void SpawnBeHitEffect(BeUnit beHitUnit, Vector3 hitPos)
  {
    if (beHitUnit == null || !(bool) (UnityEngine.Object) beHitUnit.beObject)
      return;
    EffectCompose effectCompose = new EffectCompose();
    ref EffectCompose local1 = ref effectCompose;
    SharedPInt beHitEffectId = this.m_BeHitEffectID;
    int num = beHitEffectId != null ? beHitEffectId.Value : 0;
    local1.ExcelID = num;
    effectCompose.Position = hitPos;
    effectCompose.Rotation = Quaternion.identity;
    ref EffectCompose local2 = ref effectCompose;
    SharedPVector3 beHitEffectScale = this.m_BeHitEffectScale;
    Vector3 vector3 = beHitEffectScale != null ? beHitEffectScale.Value : Vector3.one;
    local2.Scale = vector3;
    effectCompose.Independent = true;
    effectCompose.ForceFollow = false;
    effectCompose.Parent = (GameObject) null;
    effectCompose.ForceFollowObject = (GameObject) null;
    effectCompose.PosOffset = Vector3.zero;
    effectCompose.DurationTime = this.m_FinalEffectLife.Value / 1000f;
    effectCompose.FollowRotation = false;
    effectCompose.OriginalCreator = (BeUnit) this.m_Entity;
    EffectCompose compose = effectCompose;
    // ISSUE: method pointer
    Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose, new LoadSuccessesNextFrameCallBack(this.\u003CSpawnBeHitEffect\u003Eg__CallBack\u007C56_0));
    Singleton<AudioManager>.GetInstance().PlayVoice(this.m_BeHitAudioID.Value, beHitUnit.beObject.gameObject);
  }

  [CompilerGenerated]
  private void \u003CSpawnBeHitEffect\u003Eg__CallBack\u007C56_0(EffectObject effectObject)
  {
    if (!((UnityEngine.Object) effectObject != (UnityEngine.Object) null))
      return;
    EntityLaserComponent.LaserEffect laserEffect = new EntityLaserComponent.LaserEffect(effectObject);
    this.beHitEffects.Add(laserEffect);
    SharedPFloat beHitEffectLife = this.m_BeHitEffectLife;
    if ((beHitEffectLife != null ? ((double) beHitEffectLife.Value > 0.0 ? 1 : 0) : 0) == 0)
      return;
    laserEffect.DestroyEffectByTimer(this.m_FinalEffectLife.Value / 1000f);
  }

  private Vector3 GetPos(Vector3 hitPoint, BeObject beObject)
  {
    Vector3 pos = Vector3.zero;
    switch (this.m_posType)
    {
      case EntityLaserComponent.HitEffectPosType.RayHitUnitPos:
        pos = beObject.transform.position;
        break;
      case EntityLaserComponent.HitEffectPosType.RayHitColliderPos:
        pos = hitPoint;
        break;
      case EntityLaserComponent.HitEffectPosType.BeHitRootPos:
        pos = beObject.GetPointPos(this.m_pointType);
        break;
    }
    return pos;
  }

  private void OnDone()
  {
    this._isDone = true;
    Timing.KillCoroutines(this._raycastHandle);
    Timing.KillCoroutines(this._updateHandle);
    Timing.KillCoroutines(this._startHandle);
    Timing.KillCoroutines(this._finalHandle);
    Timing.KillCoroutines(this._decalHandle);
    if ((bool) (UnityEngine.Object) this.m_LineEffect && this.m_LineEffect.Visible)
      Singleton<EffectManager>.instance.RecycleEffect(this.m_LineEffect.gameObject);
    if (!LinqExtensions.IsNullOrEmpty<EntityLaserComponent.LaserEffect>((IList<EntityLaserComponent.LaserEffect>) this.startEffects))
    {
      foreach (EntityLaserComponent.LaserEffect startEffect in this.startEffects)
        startEffect?.Dispose();
      this.startEffects = (List<EntityLaserComponent.LaserEffect>) null;
    }
    if (!LinqExtensions.IsNullOrEmpty<EntityLaserComponent.LaserEffect>((IList<EntityLaserComponent.LaserEffect>) this.finalEffects))
    {
      foreach (EntityLaserComponent.LaserEffect finalEffect in this.finalEffects)
        finalEffect?.Dispose();
      this.finalEffects = (List<EntityLaserComponent.LaserEffect>) null;
    }
    if (!LinqExtensions.IsNullOrEmpty<EntityLaserComponent.LaserEffect>((IList<EntityLaserComponent.LaserEffect>) this.beHitEffects))
    {
      foreach (EntityLaserComponent.LaserEffect beHitEffect in this.beHitEffects)
        beHitEffect?.Dispose();
      this.beHitEffects = (List<EntityLaserComponent.LaserEffect>) null;
    }
    this.linkEffect?.Dispose();
    this.linkEffect = (EntityLaserComponent.LaserEffect) null;
    this._isFirst = true;
    this.dic?.Clear();
    this.dic = (Dictionary<BeUnit, LaserCompentBase.LaserUtilDamage>) null;
    this.unitColliderDict?.Clear();
    this.unitColliderDict = (Dictionary<BeUnit, (float, Collider, Vector3)>) null;
    this.colliderList?.Clear();
    this.colliderList = (List<Collider>) null;
  }

  public override bool OnEnter()
  {
    this._isDone = false;
    this._canCreateDecal = true;
    this.colliderList = new List<Collider>();
    this.CreateLaser();
    return base.OnEnter();
  }

  public override bool OnExit()
  {
    this.OnDone();
    return base.OnExit();
  }

  public enum HitEffectPosType : byte
  {
    RayHitUnitPos,
    RayHitColliderPos,
    BeHitRootPos,
  }

  public enum RayDamageType : byte
  {
    UnitDmg,
    RangeDmg,
  }

  public class LaserEffect
  {
    private CoroutineHandle timeHandle;
    public EffectData EffectObjData;

    public bool isValid => (UnityEngine.Object) this.EffectObjData?.BeObject != (UnityEngine.Object) null;

    public LaserEffect(EffectData effectObjData) => this.EffectObjData = effectObjData;

    public void ForceFollow()
    {
      if (this.EffectObjData == null)
        return;
      Follower follow = (bool) (UnityEngine.Object) this.EffectObjData.BeObject ? this.EffectObjData.BeObject.follow : (Follower) null;
      if (!(bool) (UnityEngine.Object) follow || !follow.enabled)
        return;
      follow.ForceUpdate();
    }

    public void UpdatePos(Vector3 pos)
    {
      if (this.EffectObjData == null || !((UnityEngine.Object) this.EffectObjData.BeObject != (UnityEngine.Object) null))
        return;
      this.EffectObjData.BeObject.CachedTransform.transform.position = pos;
    }

    public void UpdateScale(Vector3 scale)
    {
      if (!((UnityEngine.Object) this.EffectObjData.BeObject != (UnityEngine.Object) null))
        return;
      this.EffectObjData.BeObject.CachedTransform.transform.localScale = scale;
    }

    public void UpdatePosAndRot(Vector3 pos, Quaternion rot)
    {
      if (!((UnityEngine.Object) this.EffectObjData.BeObject != (UnityEngine.Object) null))
        return;
      this.EffectObjData.BeObject.CachedTransform.transform.SetPositionAndRotation(pos, rot);
    }

    public LaserEffect(EffectObject obj)
    {
    }

    public void Dispose()
    {
      Timing.KillCoroutines(this.timeHandle);
      this.DestroyEffect();
    }

    public void DestroyEffectByTimer(float keepTimer)
    {
      this.timeHandle = Timing.CallDelayed(keepTimer, new Action(this.DestroyEffect));
    }

    private void DestroyEffect()
    {
      this.EffectObjData?.Recycle();
      this.EffectObjData = (EffectData) null;
    }
  }
}

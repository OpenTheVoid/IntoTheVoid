// Decompiled with JetBrains decompiler
// Type: LaserComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using MEC;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

using TPS.RunTime;
using TPSFramework;
using UnityEngine;

#nullable disable
[Obsolete("旧版已废弃")]
public class LaserComponent : LaserCompentBase
{
  private BaseObject m_LineEffect;
  private BaseObject m_StartEffect;
  private BaseObject m_EndEffect;
  private MouseTargetV3D targetV3D;
  private StartPointEffectControllerV3D _startPointEffectControllerV3D;
  private EndPointEffectControllerV3D _endPointEffectControllerV3D;
  private CoroutineHandle _timerHandle;
  private Dictionary<BeUnit, LaserCompentBase.LaserUtilDamage> dic;
  private bool _isFirst = true;

  public override IComponent Copy()
  {
    LaserComponent com = ReferencePool.Acquire<LaserComponent>();
    this.CopyComp((LaserCompentBase) com);
    return (IComponent) com;
  }

  private void Dispose()
  {
    if ((UnityEngine.Object) this.m_LineEffect == (UnityEngine.Object) null)
      return;
    if ((UnityEngine.Object) this.targetV3D != (UnityEngine.Object) null)
      this.targetV3D.StopEffect();
    EntityExtension.HideCommonEntity(this.m_LineEffect);
    if ((UnityEngine.Object) this.m_StartEffect != (UnityEngine.Object) null)
      EntityExtension.HideCommonEntity(this.m_StartEffect);
    if ((UnityEngine.Object) this.m_EndEffect != (UnityEngine.Object) null)
      EntityExtension.HideCommonEntity(this.m_EndEffect);
    this.m_LineEffect = (BaseObject) null;
  }

  private void CreateLaser()
  {
    if (!((UnityEngine.Object) this.m_LineEffect == (UnityEngine.Object) null))
      return;
    this.m_IMove?.Init(this.m_EntityObj);
    EffectCompose effectCompose = new EffectCompose();
    ref EffectCompose local = ref effectCompose;
    SharedPInt lineEffectId = this.m_LineEffectID;
    int num = lineEffectId != null ? lineEffectId.Value : 0;
    local.ExcelID = num;
    effectCompose.Position = this.m_EntityObj.transform.position;
    effectCompose.Rotation = Quaternion.identity;
    effectCompose.Scale = Vector3.one;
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
    Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose, new LoadSuccessesNextFrameCallBack(this.\u003CCreateLaser\u003Eg__CallBack\u007C8_0));
  }

  private void CreateStartEffect()
  {
    SharedPInt startEffectId1 = this.m_StartEffectID;
    if ((startEffectId1 != null ? (startEffectId1.Value <= 0 ? 1 : 0) : 0) != 0)
      return;
    SharedPInt startEffectId2 = this.m_StartEffectID;
    int num = startEffectId2 != null ? startEffectId2.Value : 0;
    if (this.m_Entity == null)
    {
      LogManager.ECLogError((EntityComponentBase) this, "m_Entity==null");
    }
    else
    {
      EffectCompose compose = new EffectCompose()
      {
        ExcelID = num,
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
      // ISSUE: method pointer
      Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose, new LoadSuccessesNextFrameCallBack(this.\u003CCreateStartEffect\u003Eg__CallBack\u007C9_0));
    }
  }

  [CompilerGenerated]
  private void \u003CCreateLaser\u003Eg__CallBack\u007C8_0(EffectObject effectObject)
  {
    if (!((UnityEngine.Object) effectObject != (UnityEngine.Object) null))
      return;
    this.m_LineEffect = (BaseObject) effectObject;
    this.m_LineEffect.CustomActive(false);
    this.targetV3D = this.m_LineEffect.GetComponentInChildren<MouseTargetV3D>();
    if (((UnityEngine.Object) this.targetV3D == (UnityEngine.Object) null))
    {
      LogManager.ECLogError((EntityComponentBase) this, "@策划 镭射激光组件特效没有 MouseTargetV3D");
    }
    else
    {
      this.CreateStartEffect();
      this.CreateEndEffect();
    }
  }

  [CompilerGenerated]
  private void \u003CCreateStartEffect\u003Eg__CallBack\u007C9_0(EffectObject effectObject)
  {
    if (!((UnityEngine.Object) effectObject))
      return;
    this.m_StartEffect = (BaseObject) effectObject;
    this.m_StartEffect.gameObject.CustomActive(true);
    this.m_StartEffect.CachedTransform.SetParent(this.targetV3D.transform);
    this._startPointEffectControllerV3D = this.m_StartEffect.GetComponentInChildren<StartPointEffectControllerV3D>();
  }

  private void CreateEndEffect()
  {
    SharedPInt endEffectId1 = this.m_EndEffectID;
    if ((endEffectId1 != null ? (endEffectId1.Value <= 0 ? 1 : 0) : 0) != 0)
      return;
    SharedPInt endEffectId2 = this.m_EndEffectID;
    int num = endEffectId2 != null ? endEffectId2.Value : 0;
    SharedPFloat laserMaxLength = this.m_LaserMaxLength;
    float laserLength = (float) (laserMaxLength != null ? (double) laserMaxLength.Value : 30.0);
    if (this.m_Entity == null)
    {
      LogManager.ECLogError((EntityComponentBase) this, "m_Entity==null");
    }
    else
    {
      EffectCompose compose = new EffectCompose()
      {
        ExcelID = num,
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
      Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose, new LoadSuccessesNextFrameCallBack(CallBack));
    }

    void CallBack(EffectObject effectObject)
    {
      if (!(bool) (UnityEngine.Object) effectObject)
        return;
      this.m_EndEffect = (BaseObject) effectObject;
      this.m_EndEffect.gameObject.CustomActive(true);
      this._endPointEffectControllerV3D = this.m_EndEffect.GetComponentInChildren<EndPointEffectControllerV3D>();
      this.m_LineEffect.gameObject.CustomActive(true);
      this.targetV3D.StartEffect((int) this.m_RaycastLayer, this._startPointEffectControllerV3D, this._endPointEffectControllerV3D, laserLength);
      this.LaserBeam();
    }
  }

  private void LaserBeam()
  {
    float damageIntervalTimer = 0.0f;
    MyLayerMask impactLayer = this.m_RaycastLayer;
    BeUnit damageUnit = (BeUnit) null;
    LaserCompentBase.IMove imove = this.m_IMove;
    Vector3 laserDrawDir;
    this._timerHandle = Timing.CallPeriodicallyAwake(imove != null ? imove.CalculateLifeSec() : 0.0f, 0.0f, (Action) (() =>
    {
      if (!this.CalculateLaser() && this._isFirst)
      {
        Timing.KillCoroutines(this._timerHandle);
      }
      else
      {
        this._isFirst = false;
        Debug.DrawRay(this.m_StartPos, this.m_LaserDir.normalized * this.m_RayRadius.Value.magnitude, Color.cyan, 5f);
        Vector3 startPos = this.m_StartPos;
        double magnitude = (double) this.m_RayRadius.Value.magnitude;
        Vector3 laserDir = this.m_LaserDir;
        RaycastHit hitInfo = default;
        ref RaycastHit local = ref hitInfo;
        SharedPFloat laserMaxLength1 = this.m_LaserMaxLength;
        double maxDistance = laserMaxLength1 != null ? (double) laserMaxLength1.Value : 1000.0;
        int layerMask = (int) impactLayer;
        if (Physics.SphereCast(startPos, (float) magnitude, laserDir, out local, (float) maxDistance, layerMask))
        {
          laserDrawDir = this.CalLaserDir(hitInfo);
          damageUnit = this.ColliderToBeUnit(hitInfo.collider);
        }
        else
        {
          damageUnit = (BeUnit) null;
          Vector3 normalized = this.m_LaserDir.normalized;
          SharedPFloat laserMaxLength2 = this.m_LaserMaxLength;
          double num = laserMaxLength2 != null ? (double) laserMaxLength2.Value : 1000.0;
          laserDrawDir = normalized * (float) num;
        }
        Vector3 hitPoint = this.m_StartPos + laserDrawDir;
        this.R_EndEffectPos?.SetValue(hitPoint);
        this.m_LineEffect.transform.position = this.m_StartPos;
        this.m_LineEffect.transform.rotation = Quaternion.LookRotation(hitPoint - this.m_LineEffect.transform.position);
        damageIntervalTimer += Time.deltaTime * 1000f;
        if (damageUnit == null)
          return;
        this.dic = this.dic ?? new Dictionary<BeUnit, LaserCompentBase.LaserUtilDamage>();
        LaserCompentBase.LaserUtilDamage laserUtilDamage1;
        if (!this.dic.TryGetValue(damageUnit, out laserUtilDamage1))
        {
          laserUtilDamage1 = new LaserCompentBase.LaserUtilDamage();
          LaserCompentBase.LaserUtilDamage laserUtilDamage2 = laserUtilDamage1;
          BeUnit beUnit = damageUnit;
          double mDamageInterval = (double) this.m_DamageInterval.Value;
          SharedPInt damageCount = this.damageCount;
          int damageMaxCount = damageCount != null ? damageCount.Value : 0;
          laserUtilDamage2.Init(beUnit, (Collider) null, 0.0f, (float) mDamageInterval, damageMaxCount);
          this.dic.Add(damageUnit, laserUtilDamage1);
        }
        laserUtilDamage1.ResetDmgInterval(this.m_DamageInterval.Value);
        laserUtilDamage1.GiveDamage(this.SingleDamage, damageIntervalTimer, hitPoint);
      }
    }), new Action(this.Dispose), MEC.Segment.LateUpdate);
  }

  public override bool OnEnter()
  {
    this.CreateLaser();
    return base.OnEnter();
  }

  public override bool OnExit()
  {
    Timing.KillCoroutines(this._timerHandle);
    this.Dispose();
    return base.OnExit();
  }
}

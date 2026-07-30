// Decompiled with JetBrains decompiler
// Type: EffectLaserSingleDmg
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
public class EffectLaserSingleDmg : LaserDmgBas
{
  public SharedPVector3 m_RayScale;
  public SharedPFloat m_StartEffectLife;
  public SharedPVector3 m_StartEffectScale;
  public SharedPFloat m_FinalEffectLife;
  public SharedPVector3 R_EndEffectPos;
  public SharedPVector3 m_FinalEffectScale;
  private BaseObject m_LineEffect;
  private EntityLaserComponent.LaserEffect m_StartEffect;
  private EntityLaserComponent.LaserEffect m_EndEffect;
  private CoroutineHandle m_CoroutineHandle;

  public override void EditorInit()
  {
    this.m_RayScale = SharedPVector3.Acquire();
    this.m_StartEffectLife = SharedPFloat.Acquire();
    this.m_StartEffectScale = SharedPVector3.Acquire();
    this.m_FinalEffectLife = SharedPFloat.Acquire();
    this.m_FinalEffectScale = SharedPVector3.Acquire();
  }

  public override void SafeSetReferenceID(int uid)
  {
    base.SafeSetReferenceID(uid);
    this.m_RayScale?.SafeSetReferenceID(uid);
    this.m_StartEffectLife?.SafeSetReferenceID(uid);
    this.m_StartEffectScale?.SafeSetReferenceID(uid);
    this.R_EndEffectPos?.SafeSetReferenceID(uid);
    this.m_FinalEffectLife?.SafeSetReferenceID(uid);
    this.m_FinalEffectScale?.SafeSetReferenceID(uid);
  }

  public override ILaserDmg Copy()
  {
    EffectLaserSingleDmg laser = ReferencePool.Acquire<EffectLaserSingleDmg>();
    laser.m_RayScale = this.m_RayScale?.Copy();
    laser.m_StartEffectLife = this.m_StartEffectLife?.Copy();
    laser.m_StartEffectScale = this.m_StartEffectScale?.Copy();
    laser.R_EndEffectPos = this.R_EndEffectPos?.Copy();
    laser.m_FinalEffectLife = this.m_FinalEffectLife?.Copy();
    laser.m_FinalEffectScale = this.m_FinalEffectScale?.Copy();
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
    SharedPVector3 startEffectScale = this.m_StartEffectScale;
    if (startEffectScale != null)
      ((IReference) startEffectScale).Release();
    SharedPVector3 rEndEffectPos = this.R_EndEffectPos;
    if (rEndEffectPos != null)
      ((IReference) rEndEffectPos).Release();
    SharedPFloat finalEffectLife = this.m_FinalEffectLife;
    if (finalEffectLife != null)
      ((IReference) finalEffectLife).Release();
    SharedPVector3 finalEffectScale = this.m_FinalEffectScale;
    if (finalEffectScale == null)
      return;
    ((IReference) finalEffectScale).Release();
  }

  public override void OnEnter(EntityObject entityObject)
  {
    base.OnEnter(entityObject);
    this.CalculateLaser();
    if (this.IsBlockEffect())
      this.LaserBeam();
    else
      this.CreateRayEffect();
    this.AttrComponentInvoke();
  }

  public void AttrComponentInvoke()
  {
    if (this.AttrComponent == null)
      return;
    this.AttrComponent?.OnEnter();
  }

  public override void OnExit(EntityObject entityObject)
  {
    base.OnExit(entityObject);
    this.OnDispose();
  }

  private void CreateRayEffect()
  {
    SharedPInt lineEffectId = this.m_LineEffectID;
    int num = lineEffectId != null ? lineEffectId.Value : 0;
    if (num <= 0)
      return;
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
    // ISSUE: method pointer
    Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose, new LoadSuccessesNextFrameCallBack(this.\u003CCreateRayEffect\u003Eg__NextFrameCallBack\u007C17_0));
  }

  private void LaserBeam()
  {
    this.m_BeDmgUtils?.Value?.Clear();
    if (!this.CalculateLaser())
    {
      this.OnDispose();
    }
    else
    {
      int? nullable = this.m_LaserLifeTime?.Value;
      double delay;
      if (!nullable.HasValue)
      {
        LaserCompentBase.IMove imove = this.m_IMove;
        delay = imove != null ? (double) imove.CalculateLifeSec() : 0.0;
      }
      else
        delay = nullable ?? default;
      this.m_CoroutineHandle = Timing.CallDelayed((float) delay, new Action((this).OnDispose));
      RaycastHit hitInfo;
      int num = this.CheckHitRaycast(out hitInfo) ? 1 : 0;
      Vector3 vector3;
      if (num != 0)
      {
        vector3 = this.CalHitLaserDir(hitInfo);
        this.StartDecal(hitInfo);
      }
      else
      {
        vector3 = this.LaserDir.normalized * this.LaserMaxDistance();
        this.StopDecal();
      }
      Vector3 pos = this.RayStartPos + vector3;
      float magnitude1 = (pos - this.RayStartPos).magnitude;
      float magnitude2 = (pos - this.StartPos).magnitude;
      Quaternion rotation = Quaternion.LookRotation(pos - this.StartPos);
      if ((bool) (UnityEngine.Object) this.m_LineEffect)
      {
        Transform transform = this.m_LineEffect.transform;
        transform.SetPositionAndRotation(this.StartPos, rotation);
        transform.SetLocalScaleZ(magnitude2);
      }
      EntityLaserComponent.LaserEffect startEffect = this.m_StartEffect;
      if (startEffect != null && startEffect.isValid)
        this.m_StartEffect.ForceFollow();
      EntityLaserComponent.LaserEffect endEffect = this.m_EndEffect;
      if (endEffect != null && endEffect.isValid)
      {
        this.m_EndEffect.EffectObjData.BeObject.CustomActive(true);
        this.m_EndEffect.UpdatePos(pos);
      }
      this.AttrComponent?.OnEnter();
      this.R_EndEffectPos?.SetValue(pos);
      int count = this.CheckDmgRaycast(num != 0 ? magnitude1 : this.LaserMaxDistance());
      if (count <= 0)
        return;
      this.FilterUnitColliders(count, this.LaserDir.normalized, this.RayStartPos);
      if (this.UnitColliderDict.Count <= 0)
        return;
      foreach (KeyValuePair<BeUnit, (float, Collider, Vector3)> keyValuePair in this.UnitColliderDict)
      {
        if (this.m_DamageType == EntityLaserComponent.RayDamageType.RangeDmg)
          this.RangeDmgCheck(keyValuePair.Value.Item2.transform.position);
        else
          this.UtilDmgCheck(keyValuePair.Key, keyValuePair.Value.Item2, keyValuePair.Value.Item3);
      }
    }
  }

  private void CreateStartEffect()
  {
    SharedPInt startEffectId = this.m_StartEffectID;
    int num1 = startEffectId != null ? startEffectId.Value : 0;
    if (num1 <= 0)
      return;
    if (this.EntityCom.m_Entity == null)
    {
      LogManager.LogError($"[CreateStartEffect] error: {this.EntityCom.OwnerExcelID} m_Entity == null");
    }
    else
    {
      GameObject gameObject = (GameObject) null;
      if ((bool) (UnityEngine.Object) this.m_LineEffect)
        gameObject = this.m_LineEffect.gameObject;
      else if ((bool) (UnityEngine.Object) this.EntityCom.m_EntityObj)
        gameObject = this.EntityCom.m_EntityObj.gameObject;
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
      SharedPFloat startEffectLife1 = this.m_StartEffectLife;
      double num2 = startEffectLife1 != null ? (double) startEffectLife1.Value / 1000.0 : -1.0;
      local2.DurationTime = (float) num2;
      effectCompose.Parent = (GameObject) null;
      effectCompose.ForceFollowObject = gameObject;
      effectCompose.PosOffset = Vector3.zero;
      effectCompose.FollowRotation = true;
      effectCompose.OriginalCreator = (BeUnit) this.EntityCom.m_Entity;
      EffectCompose compose = effectCompose;
      this.m_StartEffect = new EntityLaserComponent.LaserEffect(Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose));
      SharedPFloat startEffectLife2 = this.m_StartEffectLife;
      float num3 = startEffectLife2 != null ? startEffectLife2.Value : 0.0f;
      if ((double) num3 <= 0.0)
        return;
      this.m_StartEffect.DestroyEffectByTimer(num3 / 1000f);
    }
  }

  private void CreateFinalEffect()
  {
    SharedPInt endEffectId = this.m_EndEffectID;
    int num = endEffectId != null ? endEffectId.Value : 0;
    if (num <= 0)
      return;
    Vector3 vector3_1 = this.StartPos;
    if ((bool) (UnityEngine.Object) this.m_LineEffect)
      vector3_1 = this.m_LineEffect.transform.position;
    else if ((bool) (UnityEngine.Object) this.EntityCom.m_EntityObj)
      vector3_1 = this.EntityCom.m_EntityObj.transform.position;
    EffectCompose effectCompose = new EffectCompose();
    effectCompose.ExcelID = num;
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
    effectCompose.OriginalCreator = (BeUnit) this.EntityCom?.m_Entity;
    EffectCompose compose = effectCompose;
    // ISSUE: method pointer
    this.m_EndEffect = new EntityLaserComponent.LaserEffect(Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose, new LoadSuccessesNextFrameCallBack(this.\u003CCreateFinalEffect\u003Eg__NextFrameCallBack\u007C20_0)));
    SharedPFloat finalEffectLife = this.m_FinalEffectLife;
    if ((finalEffectLife != null ? ((double) finalEffectLife.Value > 0.0 ? 1 : 0) : 0) == 0)
      return;
    this.m_EndEffect.DestroyEffectByTimer(this.m_FinalEffectLife.Value / 1000f);
  }

  [CompilerGenerated]
  private void \u003CCreateRayEffect\u003Eg__NextFrameCallBack\u007C17_0(EffectObject effectObject)
  {
    if (!((UnityEngine.Object) effectObject != (UnityEngine.Object) null))
      return;
    if (this.IsInvalid())
    {
      this.RecycleEffects();
    }
    else
    {
      this.m_LineEffect = (BaseObject) effectObject;
      this.m_LineEffect.CustomActive(false);
      this.m_IMove?.Init(this.EntityCom.m_EntityObj);
      this.CreateStartEffect();
      this.CreateFinalEffect();
    }
  }

  [CompilerGenerated]
  private void \u003CCreateFinalEffect\u003Eg__NextFrameCallBack\u007C20_0(EffectObject effectObject)
  {
    if (this.IsInvalid())
    {
      this.RecycleEffects();
    }
    else
    {
      effectObject.CustomActive(false);
      this.m_LineEffect.CustomActive(true);
      this.PlayAudio(effectObject);
      this.LaserBeam();
    }
  }

  private void PlayAudio(EffectObject effectObject)
  {
    SharedPInt finalEffectAudioId = this.m_FinalEffectAudioID;
    int resID = finalEffectAudioId != null ? finalEffectAudioId.Value : 0;
    if (resID <= 0)
      return;
    EntityUnit mEntity = this.EntityCom.m_Entity;
    int beUnitID = mEntity != null ? mEntity.ExcelID : 16100038;
    Singleton<AudioManager>.instance.PlayBeUnitVoice(resID, beUnitID, effectObject.gameObject);
  }

  protected override void OnDispose()
  {
    if (this.isDispose)
      return;
    try
    {
      base.OnDispose();
      if (this.m_CoroutineHandle.IsValid)
        Timing.KillCoroutines(this.m_CoroutineHandle);
      this.RecycleEffects();
    }
    catch (Exception ex)
    {
      LogManager.LogError(ex.Message);
    }
    finally
    {
      this.isDispose = false;
    }
  }

  private void RecycleEffects()
  {
    if ((bool) (UnityEngine.Object) this.m_LineEffect)
      Singleton<EffectManager>.instance.RecycleEffect(this.m_LineEffect.gameObject);
    EntityLaserComponent.LaserEffect startEffect = this.m_StartEffect;
    if (startEffect != null && startEffect.isValid)
      this.m_StartEffect.Dispose();
    EntityLaserComponent.LaserEffect endEffect = this.m_EndEffect;
    if (endEffect != null && endEffect.isValid)
      this.m_EndEffect.Dispose();
    this.m_LineEffect = (BaseObject) null;
    this.m_StartEffect = this.m_EndEffect = (EntityLaserComponent.LaserEffect) null;
  }
}

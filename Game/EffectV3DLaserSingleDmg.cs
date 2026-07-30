// Decompiled with JetBrains decompiler
// Type: EffectV3DLaserSingleDmg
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
public class EffectV3DLaserSingleDmg : LaserDmgBas
{
  public SharedPFloat m_StartEffectLife;
  private BaseObject m_LineEffect;
  private BaseObject m_StartEffect;
  private BaseObject m_EndEffect;
  private MouseTargetV3D targetV3D;
  private StartPointEffectControllerV3D _startPointEffectControllerV3D;
  private EndPointEffectControllerV3D _endPointEffectControllerV3D;

  public override void EditorInit() => this.m_StartEffectLife = SharedPFloat.Acquire();

  public override void SafeSetReferenceID(int uid)
  {
    base.SafeSetReferenceID(uid);
    this.m_StartEffectLife?.SafeSetReferenceID(uid);
  }

  public override void Clear()
  {
    base.Clear();
    SharedPFloat startEffectLife = this.m_StartEffectLife;
    if (startEffectLife == null)
      return;
    ((IReference) startEffectLife).Release();
  }

  public override ILaserDmg Copy()
  {
    EffectV3DLaserSingleDmg laser = ReferencePool.Acquire<EffectV3DLaserSingleDmg>();
    laser.m_StartEffectLife = this.m_StartEffectLife?.Copy();
    this.CopyComp((LaserDmgBas) laser);
    return (ILaserDmg) laser;
  }

  public override void OnEnter(EntityObject entityObject)
  {
    base.OnEnter(entityObject);
    if (this.IsBlockEffect())
      this.LaserBeam();
    else
      this.CreateLaser();
  }

  public override void OnExit(EntityObject entityObject)
  {
    base.OnExit(entityObject);
    this.OnDispose();
  }

  private void CreateLaser()
  {
    if (this.IsInvalid())
      return;
    SharedPInt lineEffectId = this.m_LineEffectID;
    int num = lineEffectId != null ? lineEffectId.Value : 0;
    if (!((UnityEngine.Object) this.m_LineEffect == (UnityEngine.Object) null))
      return;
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
      OriginalCreator = (BeUnit) this.EntityCom.m_Entity
    };
    // ISSUE: method pointer
    Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose, new LoadSuccessesNextFrameCallBack(this.\u003CCreateLaser\u003Eg__NextFrameCallBack\u007C13_0));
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
      Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose, new LoadSuccessesNextFrameCallBack(this.\u003CCreateStartEffect\u003Eg__NextFrameCallBack\u007C14_0));
    }
  }

  [CompilerGenerated]
  private void \u003CCreateLaser\u003Eg__NextFrameCallBack\u007C13_0(EffectObject effectObject)
  {
    if (!((UnityEngine.Object) effectObject != (UnityEngine.Object) null))
      return;
    this.m_LineEffect = (BaseObject) effectObject;
    this.m_LineEffect.CustomActive(false);
    if (this.IsInvalid())
    {
      this.RecycleEffects();
    }
    else
    {
      this.targetV3D = this.m_LineEffect.GetComponentInChildren<MouseTargetV3D>();
      if (((UnityEngine.Object) this.targetV3D == (UnityEngine.Object) null))
      {
        LogManager.ECLogError(this.EntityCom, "@策划 镭射激光组件特效没有 MouseTargetV3D");
      }
      else
      {
        this.m_IMove?.Init(this.EntityCom.m_EntityObj);
        this.CreateStartEffect();
        this.CreateEndEffect();
      }
    }
  }

  [CompilerGenerated]
  private void \u003CCreateStartEffect\u003Eg__NextFrameCallBack\u007C14_0(EffectObject effectObject)
  {
    if (!((UnityEngine.Object) effectObject))
      return;
    this.m_StartEffect = (BaseObject) effectObject;
    if (this.IsInvalid())
    {
      this.RecycleEffects();
    }
    else
    {
      this.m_StartEffect.gameObject.CustomActive(true);
      GameEntry.Entity.AttachEntity(effectObject.Entity, this.m_LineEffect.Entity, this.targetV3D.transform);
      this._startPointEffectControllerV3D = this.m_StartEffect.GetComponentInChildren<StartPointEffectControllerV3D>();
    }
  }

  private void CreateEndEffect()
  {
    SharedPInt endEffectId1 = this.m_EndEffectID;
    int num = endEffectId1 != null ? endEffectId1.Value : 0;
    SharedPInt endEffectId2 = this.m_EndEffectID;
    if ((endEffectId2 != null ? (endEffectId2.Value <= 0 ? 1 : 0) : 0) != 0)
      return;
    SharedPFloat laserMaxLength = this.m_LaserMaxLength;
    float maxLength = (float) (laserMaxLength != null ? (double) laserMaxLength.Value : 30.0);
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
      Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose, new LoadSuccessesNextFrameCallBack(NextFrameCallBack));
    }

    void NextFrameCallBack(EffectObject effectObject)
    {
      if (!(bool) (UnityEngine.Object) effectObject)
        return;
      this.m_EndEffect = (BaseObject) effectObject;
      if (this.IsInvalid())
      {
        this.RecycleEffects();
      }
      else
      {
        this.m_EndEffect.gameObject.CustomActive(true);
        this._endPointEffectControllerV3D = this.m_EndEffect.GetComponentInChildren<EndPointEffectControllerV3D>();
        this.m_LineEffect.gameObject.CustomActive(true);
        this.targetV3D.StartEffect((int) this.m_RayCollisionLayer, this._startPointEffectControllerV3D, this._endPointEffectControllerV3D, maxLength);
        SharedPBool posWithOutRaycast = this.m_FinalPosWithOutRaycast;
        this.targetV3D.SetFinalPosType(posWithOutRaycast == null || !posWithOutRaycast.Value);
        SharedPInt finalEffectAudioId = this.m_FinalEffectAudioID;
        if ((finalEffectAudioId != null ? (finalEffectAudioId.Value > 0 ? 1 : 0) : 0) != 0)
        {
          EntityUnit mEntity = this.EntityCom.m_Entity;
          Singleton<AudioManager>.instance.PlayBeUnitVoice(this.m_FinalEffectAudioID.Value, mEntity != null ? mEntity.ExcelID : 16100038, effectObject.gameObject);
        }
        this.LaserBeam();
      }
    }
  }

  private void LaserBeam()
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
    this.RayCheck();
    Action action = new Action((this).OnDispose);
    Timing.CallDelayed((float) delay, action);
  }

  private void RayCheck()
  {
    this.m_BeDmgUtils?.Value?.Clear();
    if (!this.CalculateLaser())
    {
      this.OnDispose();
    }
    else
    {
      RaycastHit hitInfo;
      int num = this.CheckHitRaycast(out hitInfo) ? 1 : 0;
      Vector3 vector3_1;
      if (num != 0)
      {
        vector3_1 = this.CalHitLaserDir(hitInfo);
        this.StartDecal(hitInfo);
      }
      else
      {
        vector3_1 = this.LaserDir.normalized * this.LaserMaxDistance();
        this.StopDecal();
      }
      Vector3 vector3_2 = this.RayStartPos + vector3_1;
      float magnitude = (vector3_2 - this.RayStartPos).magnitude;
      if ((bool) (UnityEngine.Object) this.m_LineEffect)
      {
        Transform transform = this.m_LineEffect.transform;
        transform.position = this.StartPos;
        this.m_LineEffect.transform.rotation = Quaternion.LookRotation(vector3_2 - transform.position);
      }
      this.AttrComponent?.OnEnter();
      int count = this.CheckDmgRaycast(num != 0 ? magnitude : this.LaserMaxDistance());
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

  protected override void OnDispose()
  {
    if (this.isDispose)
      return;
    base.OnDispose();
    if ((bool) (UnityEngine.Object) this.targetV3D)
      this.targetV3D.StopEffect(endFun: new Action(this.RecycleEffects));
    else
      this.RecycleEffects();
  }

  private void RecycleEffects()
  {
    if ((bool) (UnityEngine.Object) this.m_StartEffect)
      EntityExtension.HideCommonEntity(this.m_StartEffect);
    if ((bool) (UnityEngine.Object) this.m_EndEffect)
      EntityExtension.HideCommonEntity(this.m_EndEffect);
    if ((bool) (UnityEngine.Object) this.m_LineEffect)
      EntityExtension.HideCommonEntity(this.m_LineEffect);
    this.m_LineEffect = (BaseObject) null;
    this.m_StartEffect = (BaseObject) null;
    this.m_EndEffect = (BaseObject) null;
  }
}

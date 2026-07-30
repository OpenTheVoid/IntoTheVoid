// Decompiled with JetBrains decompiler
// Type: LaserDmgBas
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using DrawSystem;
using GameFramework;
using GameFramework.Pool;
using Opsive.UltimateCharacterController.Utility;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

using TPS.RunTime;
using TPS.RunTime.GameEvent;
using TPSData;
using TPSFramework;
using UnityEngine;

#nullable disable
public abstract class LaserDmgBas : ILaserDmg, IDynamicReference, IDynamicCopy<ILaserDmg>, IReference
{
  public SharedPInt m_LaserLifeTime;
  public LaserCompentBase.IMove m_IMove;
  public SharedPFloat m_AngularSpd;
  public SharedPFloat m_AngularSpdAngular;
  public SharedPBool m_FromCamPos;
  public SharedPFloat m_IngoreDis;
  public SharedPInt m_LineEffectID;
  public TPSData.PointType m_StartPoint;
  public SharedPVector3 m_StartDynamicPoint;
  public SharedPBeUnit m_StartDynamicUnit;
  public SharedPFloat m_LaserMaxLength;
  public SharedPInt m_StartEffectID;
  public SharedPInt m_EndEffectID;
  public SharedPInt m_FinalEffectAudioID;
  public SharedPInt m_FinalEffectAudioindex;
  public SharedPInt m_BeHitEffectID;
  public SharedPFloat m_BeHitEffectLife;
  public EntityLaserComponent.HitEffectPosType m_posType = EntityLaserComponent.HitEffectPosType.RayHitColliderPos;
  public TPSData.PointType m_pointType;
  public SharedPVector3 m_BeHitEffectScale;
  public MyLayerMask m_RayCollisionLayer;
  public SharedPBool m_FinalPosWithOutRaycast;
  public ILaserTrigger m_LaserTrigger;
  public SharedPVector3 m_RayCollisionRadius;
  public MyLayerMask m_RayDmgLayer;
  public BeUnitCampRelation m_Camp;
  public SharedPVector3 m_DmgRayRadius;
  public EntityLaserComponent.RayDamageType m_DamageType;
  public SharedPFloat m_MultipleDamage;
  public SharedPBool m_RefreshSnapshot;
  public CollisionType m_CollisionType;
  public CommonBeUnitAddBaseAttrComponent AttrComponent;
  public SingleDamageComponent SingleDamage;
  public SharedPBool m_CreateDecal;
  public ILaserDecal m_laserDecal;
  public SharedPBeUnitList m_BeDmgUtils;
  protected Vector3 LaserDir;
  protected Dictionary<BeUnit, (float, Collider, Vector3)> UnitColliderDict;
  protected EntityComponentBase EntityCom;
  private Dictionary<BeUnit, LaserCompentBase.LaserUtilDamage> _utilDmgDict;
  private RaycastHit[] _raycastHits;
  private List<EntityLaserComponent.LaserEffect> _beHitEffects;
  private List<Collider> _colliderList;
  private Transform _startPointObj;
  private Vector3 _lastPos;
  private float _dmgCheckDistance;
  protected bool LaserDirAsMaxLenght;
  protected bool hasSmartAdsorbTarget;

  public virtual void EditorInit()
  {
    this.m_FromCamPos = SharedPBool.Acquire();
    this.m_LineEffectID = SharedPInt.Acquire();
    this.m_StartDynamicPoint = SharedPVector3.Acquire();
    this.m_StartDynamicUnit = SharedPBeUnit.Acquire();
    this.m_LaserMaxLength = SharedPFloat.Acquire();
    this.m_StartEffectID = SharedPInt.Acquire();
    this.m_EndEffectID = SharedPInt.Acquire();
    this.m_FinalEffectAudioID = SharedPInt.Acquire();
    this.m_BeHitEffectID = SharedPInt.Acquire();
    this.m_BeHitEffectLife = SharedPFloat.Acquire();
    this.m_BeHitEffectScale = SharedPVector3.Acquire();
    this.m_RayCollisionRadius = SharedPVector3.Acquire();
    this.m_DmgRayRadius = SharedPVector3.Acquire();
    this.m_CreateDecal = SharedPBool.Acquire();
    this.m_BeDmgUtils = SharedPBeUnitList.Acquire();
    this.m_RefreshSnapshot = SharedPBool.Acquire();
    this.m_MultipleDamage = SharedPFloat.Acquire();
    this.m_MultipleDamage.Value = 1f;
  }

  public virtual void SafeSetReferenceID(int uid)
  {
    this.m_IMove?.SafeSetReferenceID(uid);
    this.m_AngularSpd?.SafeSetReferenceID(uid);
    this.m_AngularSpdAngular?.SafeSetReferenceID(uid);
    this.m_FromCamPos?.SafeSetReferenceID(uid);
    this.m_IngoreDis?.SafeSetReferenceID(uid);
    this.m_LineEffectID?.SafeSetReferenceID(uid);
    this.m_StartDynamicPoint?.SafeSetReferenceID(uid);
    this.m_StartDynamicUnit?.SafeSetReferenceID(uid);
    this.m_LaserMaxLength?.SafeSetReferenceID(uid);
    this.m_StartEffectID?.SafeSetReferenceID(uid);
    this.m_EndEffectID?.SafeSetReferenceID(uid);
    this.m_FinalEffectAudioID?.SafeSetReferenceID(uid);
    this.m_FinalEffectAudioindex?.SafeSetReferenceID(uid);
    this.m_BeHitEffectID?.SafeSetReferenceID(uid);
    this.m_BeHitEffectLife?.SafeSetReferenceID(uid);
    this.m_BeHitEffectScale?.SafeSetReferenceID(uid);
    this.m_RayCollisionRadius?.SafeSetReferenceID(uid);
    this.m_DmgRayRadius?.SafeSetReferenceID(uid);
    this.m_CreateDecal?.SafeSetReferenceID(uid);
    this.m_laserDecal?.SafeSetReferenceID(uid);
    this.m_BeDmgUtils?.SafeSetReferenceID(uid);
    this.m_FinalPosWithOutRaycast?.SafeSetReferenceID(uid);
    this.m_LaserTrigger?.SafeSetReferenceID(uid);
    this.m_MultipleDamage?.SafeSetReferenceID(uid);
    this.m_RefreshSnapshot?.SafeSetReferenceID(uid);
    this.m_LaserLifeTime?.SafeSetReferenceID(uid);
    if (this.SingleDamage != null)
    {
      this.SingleDamage.UID = uid;
      this.SingleDamage.Type = this.EntityCom.Type;
      this.SingleDamage.OwnerExcelID = this.EntityCom.OwnerExcelID;
      this.SingleDamage.OnAwake(uid);
    }
    if (this.AttrComponent == null)
      return;
    this.AttrComponent.UID = uid;
    this.AttrComponent.Type = this.EntityCom.Type;
    this.AttrComponent.OwnerExcelID = this.EntityCom.OwnerExcelID;
    this.AttrComponent.OnAwake(uid);
  }

  protected void CopyComp(LaserDmgBas laser)
  {
    laser.m_IMove = this.m_IMove?.Copy();
    laser.m_AngularSpd = this.m_AngularSpd?.Copy();
    laser.m_AngularSpdAngular = this.m_AngularSpdAngular?.Copy();
    laser.m_FromCamPos = this.m_FromCamPos?.Copy();
    laser.m_IngoreDis = this.m_IngoreDis?.Copy();
    laser.m_LineEffectID = this.m_LineEffectID?.Copy();
    laser.m_StartDynamicPoint = this.m_StartDynamicPoint?.Copy();
    laser.m_StartDynamicUnit = this.m_StartDynamicUnit?.Copy();
    laser.m_LaserMaxLength = this.m_LaserMaxLength?.Copy();
    laser.m_StartEffectID = this.m_StartEffectID?.Copy();
    laser.m_EndEffectID = this.m_EndEffectID?.Copy();
    laser.m_FinalEffectAudioID = this.m_FinalEffectAudioID?.Copy();
    laser.m_FinalEffectAudioindex = this.m_FinalEffectAudioindex?.Copy();
    laser.m_BeHitEffectID = this.m_BeHitEffectID?.Copy();
    laser.m_BeHitEffectLife = this.m_BeHitEffectLife?.Copy();
    laser.m_BeHitEffectScale = this.m_BeHitEffectScale?.Copy();
    laser.m_RayCollisionRadius = this.m_RayCollisionRadius?.Copy();
    laser.m_DmgRayRadius = this.m_DmgRayRadius?.Copy();
    laser.m_CreateDecal = this.m_CreateDecal?.Copy();
    laser.m_laserDecal = this.m_laserDecal?.Copy();
    laser.m_BeDmgUtils = this.m_BeDmgUtils?.Copy();
    laser.m_FinalPosWithOutRaycast = this.m_FinalPosWithOutRaycast?.Copy();
    laser.SingleDamage = (SingleDamageComponent) this.SingleDamage?.Copy();
    laser.AttrComponent = (CommonBeUnitAddBaseAttrComponent) this.AttrComponent?.Copy();
    laser.m_LaserTrigger = this.m_LaserTrigger?.Copy();
    laser.m_MultipleDamage = this.m_MultipleDamage?.Copy();
    laser.m_RefreshSnapshot = this.m_RefreshSnapshot?.Copy();
    laser.m_LaserLifeTime = this.m_LaserLifeTime?.Copy();
    laser.m_StartPoint = this.m_StartPoint;
    laser.m_posType = this.m_posType;
    laser.m_pointType = this.m_pointType;
    laser.m_RayCollisionLayer = this.m_RayCollisionLayer;
    laser.m_RayDmgLayer = this.m_RayDmgLayer;
    laser.m_Camp = this.m_Camp;
    laser.m_DamageType = this.m_DamageType;
    laser.m_CollisionType = this.m_CollisionType;
  }

  public virtual void Clear()
  {
    LaserCompentBase.IMove imove = this.m_IMove;
    if (imove != null)
      ((IReference) imove).Release();
    SharedPFloat angularSpd = this.m_AngularSpd;
    if (angularSpd != null)
      ((IReference) angularSpd).Release();
    SharedPFloat angularSpdAngular = this.m_AngularSpdAngular;
    if (angularSpdAngular != null)
      ((IReference) angularSpdAngular).Release();
    SharedPBool fromCamPos = this.m_FromCamPos;
    if (fromCamPos != null)
      ((IReference) fromCamPos).Release();
    SharedPFloat ingoreDis = this.m_IngoreDis;
    if (ingoreDis != null)
      ((IReference) ingoreDis).Release();
    SharedPInt lineEffectId = this.m_LineEffectID;
    if (lineEffectId != null)
      ((IReference) lineEffectId).Release();
    SharedPVector3 startDynamicPoint = this.m_StartDynamicPoint;
    if (startDynamicPoint != null)
      ((IReference) startDynamicPoint).Release();
    SharedPBeUnit startDynamicUnit = this.m_StartDynamicUnit;
    if (startDynamicUnit != null)
      ((IReference) startDynamicUnit).Release();
    SharedPFloat laserMaxLength = this.m_LaserMaxLength;
    if (laserMaxLength != null)
      ((IReference) laserMaxLength).Release();
    SharedPInt startEffectId = this.m_StartEffectID;
    if (startEffectId != null)
      ((IReference) startEffectId).Release();
    SharedPInt endEffectId = this.m_EndEffectID;
    if (endEffectId != null)
      ((IReference) endEffectId).Release();
    SharedPInt finalEffectAudioId = this.m_FinalEffectAudioID;
    if (finalEffectAudioId != null)
      ((IReference) finalEffectAudioId).Release();
    SharedPInt effectAudioindex = this.m_FinalEffectAudioindex;
    if (effectAudioindex != null)
      ((IReference) effectAudioindex).Release();
    SharedPInt beHitEffectId = this.m_BeHitEffectID;
    if (beHitEffectId != null)
      ((IReference) beHitEffectId).Release();
    SharedPFloat beHitEffectLife = this.m_BeHitEffectLife;
    if (beHitEffectLife != null)
      ((IReference) beHitEffectLife).Release();
    SharedPVector3 beHitEffectScale = this.m_BeHitEffectScale;
    if (beHitEffectScale != null)
      ((IReference) beHitEffectScale).Release();
    SharedPVector3 rayCollisionRadius = this.m_RayCollisionRadius;
    if (rayCollisionRadius != null)
      ((IReference) rayCollisionRadius).Release();
    SharedPVector3 dmgRayRadius = this.m_DmgRayRadius;
    if (dmgRayRadius != null)
      ((IReference) dmgRayRadius).Release();
    SharedPBool createDecal = this.m_CreateDecal;
    if (createDecal != null)
      ((IReference) createDecal).Release();
    ILaserDecal laserDecal = this.m_laserDecal;
    if (laserDecal != null)
      ((IReference) laserDecal).Release();
    SingleDamageComponent singleDamage = this.SingleDamage;
    if (singleDamage != null)
      ((IReference) singleDamage).Release();
    this.AttrComponent?.Release();
    SharedPBeUnitList beDmgUtils = this.m_BeDmgUtils;
    if (beDmgUtils != null)
      ((IReference) beDmgUtils).Release();
    SharedPBool posWithOutRaycast = this.m_FinalPosWithOutRaycast;
    if (posWithOutRaycast != null)
      ((IReference) posWithOutRaycast).Release();
    ILaserTrigger laserTrigger = this.m_LaserTrigger;
    if (laserTrigger != null)
      ((IReference) laserTrigger).Release();
    SharedPFloat multipleDamage = this.m_MultipleDamage;
    if (multipleDamage != null)
      ((IReference) multipleDamage).Release();
    SharedPBool refreshSnapshot = this.m_RefreshSnapshot;
    if (refreshSnapshot != null)
      ((IReference) refreshSnapshot).Release();
    SharedPInt laserLifeTime = this.m_LaserLifeTime;
    if (laserLifeTime == null)
      return;
    ((IReference) laserLifeTime).Release();
  }

  public void Init(EntityComponentBase entity)
  {
    this.EntityCom = entity;
    this._startPointObj = (Transform) null;
  }

  public virtual void OnEnter(EntityObject entityObject)
  {
    this._startPointObj = (Transform) null;
    this.isDispose = false;
    this._raycastHits = GameFramework.Pool.ArrayPool<RaycastHit>.Shared.Rent(100);
    this._colliderList = IPool<Collider>.Get();
    this.LaserDir = Vector3.zero;
  }

  public virtual void OnExit(EntityObject entityObject)
  {
    IPool<Collider>.Release(this._colliderList);
    this._colliderList = (List<Collider>) null;
  }

  public abstract ILaserDmg Copy();

  protected Vector3 StartPos { get; set; }

  protected Vector3 RayStartPos { get; set; }

  protected bool isDispose { get; set; }

  private float DeltaTime
  {
    get
    {
      return (float) (this.EntityCom?.m_Entity?.LocalTimeScale ?? 1.0) * GameGlobalManager.GlobalDeltaTime;
    }
  }

  protected virtual bool IsInvalid()
  {
    return this.isDispose || this.EntityCom?.m_Entity == null || !(bool) (UnityEngine.Object) this.EntityCom.m_Entity.beObject;
  }

  protected bool CalculateLaser(bool isDissipate = false)
  {
    this.StartPos = this.GetStartPos();
    this.RayStartPos = this.StartPos;
    SharedPBool fromCamPos = this.m_FromCamPos;
    int num1 = fromCamPos != null ? (fromCamPos.Value ? 1 : 0) : 0;
    if (num1 != 0)
    {
      if (Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
      {
        EntityUnit mEntity = this.EntityCom.m_Entity;
        if (mEntity != null && mEntity.OriginalCreator is CharacterUnit originalCreator && !originalCreator.Invalid())
        {
          this.RayStartPos = originalCreator.beObject.CharacterLocomotion.LookSource.LookPosition();
          goto label_5;
        }
      }
      this.RayStartPos = TPS.RunTime.Utility.CameraPosition();
    }
label_5:
    bool laser = true;
    if (!isDissipate)
    {
      this._lastPos = this.RayStartPos;
      Vector3 zero = Vector3.zero;
      LaserCompentBase.IMove imove = this.m_IMove;
      laser = imove != null && imove.CalLaser(ref zero, this.DeltaTime, this.RayStartPos, out this.LaserDirAsMaxLenght, out this.hasSmartAdsorbTarget);
      SharedPFloat angularSpd = this.m_AngularSpd;
      float num2 = angularSpd != null ? angularSpd.GetValue() : 5f;
      SharedPFloat angularSpdAngular = this.m_AngularSpdAngular;
      float num3 = angularSpdAngular != null ? angularSpdAngular.GetValue() : 30f;
      float num4 = Vector3.Angle(this.LaserDir, zero);
      if ((double) num2 != 0.0 && (!this.hasSmartAdsorbTarget || (double) num4 > (double) num3))
        num2 = 0.0f;
      if (laser && (double) num2 > 0.0)
      {
        if (this.LaserDir == Vector3.zero)
        {
          this.LaserDir = zero;
        }
        else
        {
          float timeScale = Singleton<CharacterManager>.instance.Character.TimeScale;
          this.LaserDir = Vector3.RotateTowards(this.LaserDir, zero, (float) ((double) num2 * (double) timeScale * (Math.PI / 180.0)), 0.0f);
        }
      }
      else
        this.LaserDir = zero;
    }
    if (num1 != 0 && this.m_IngoreDis != null && (double) this.m_IngoreDis.Value > 0.0)
      this.RayStartPos += this.LaserDir.normalized * this.m_IngoreDis.Value;
    return laser;
  }

  private Vector3 GetStartPos()
  {
    if (this.m_StartDynamicPoint != null && !this.m_StartDynamicPoint.Value.IsNaN())
      return this.m_StartDynamicPoint.Value;
    GameObject gameObject = ((this.m_StartDynamicUnit?.Value?.Invalid() ?? true)) != false ? this.EntityCom?.m_Entity?.OriginalCreator?.beObject?.GetPointGameObject(this.m_StartPoint) : this.m_StartDynamicUnit?.Value?.beObject?.GetPointGameObject(this.m_StartPoint);
    if ((bool) (UnityEngine.Object) gameObject)
      this._startPointObj = gameObject.transform;
    return !(bool) (UnityEngine.Object) this._startPointObj ? this._lastPos : this._startPointObj.transform.position;
  }

  protected Vector3 CalHitLaserDir(RaycastHit hitInfo)
  {
    return this.LaserDir.normalized * hitInfo.distance;
  }

  protected void StartDecal(RaycastHit hitInfo)
  {
    SharedPBool createDecal = this.m_CreateDecal;
    if (createDecal == null || !createDecal.Value || this.IsBlockEffect() || this.EntityCom?.m_Entity == null || QualityManager.EffectLevel <= EffectLevel.Low)
      return;
    this.m_laserDecal?.CreateDecal(hitInfo, this.EntityCom.m_Entity.beObject);
  }

  protected bool IsBlockEffect()
  {
    GameSettingData settingDataUser = Singleton<GameSettingManager>.instance?.settingDataUser;
    if (settingDataUser?.GameSettingGamePlay != null)
    {
      if (settingDataUser.GameSettingGamePlay.HideSelfEffect)
      {
        EntityUnit mEntity = this.EntityCom.m_Entity;
        bool? nullable;
        if (mEntity == null)
        {
          nullable = new bool?();
        }
        else
        {
          BeUnit originalCreator = mEntity.OriginalCreator;
          nullable = originalCreator != null ? new bool?(originalCreator.IsLocalPlayer()) : new bool?();
        }
        if (nullable ?? default)
          goto label_11;
      }
      if (settingDataUser.GameSettingGamePlay.HideOtherPlayerEffect)
      {
        EntityUnit mEntity = this.EntityCom.m_Entity;
        bool? nullable;
        if (mEntity == null)
        {
          nullable = new bool?();
        }
        else
        {
          BeUnit originalCreator = mEntity.OriginalCreator;
          nullable = originalCreator != null ? new bool?(originalCreator.IsNetworkedPlayer()) : new bool?();
        }
        if (!nullable ?? default)
          goto label_12;
      }
      else
        goto label_12;
label_11:
      return true;
    }
label_12:
    return false;
  }

  protected void StopDecal() => this.m_laserDecal?.StopDecal();

  protected void FilterUnitColliders(int count, Vector3 laserDir, Vector3 rayStartPos)
  {
    if (LinqExtensions.IsNullOrEmpty<RaycastHit>((IList<RaycastHit>) this._raycastHits))
      return;
    this.UnitColliderDict = this.UnitColliderDict ?? new Dictionary<BeUnit, (float, Collider, Vector3)>();
    this.UnitColliderDict.Clear();
    for (int index = 0; index < count; ++index)
    {
      RaycastHit raycastHit = this._raycastHits[index];
      if ((bool) (UnityEngine.Object) raycastHit.collider)
      {
        BeUnit beUnitByCollider = raycastHit.collider.TryGetBeUnitByCollider();
        if (beUnitByCollider != null && !beUnitByCollider.Invalid())
        {
          (float, Collider, Vector3) tuple;
          float num1 = this.UnitColliderDict.TryGetValue(beUnitByCollider, out tuple) ? tuple.Item1 : float.MinValue;
          float num2 = Vector3.Dot((MathUtility.GetColliderCenterPos(raycastHit.collider.transform, raycastHit.collider) - rayStartPos).normalized, laserDir.normalized);
          if ((double) num2 > (double) num1)
            this.UnitColliderDict[beUnitByCollider] = (num2, raycastHit.collider, raycastHit.point);
        }
      }
    }
  }

  protected void RangeDmgCheck(Vector3 checkPoint, float dmgTime = 0.0f, float dmgInterval = 0.0f, int dmgCount = 1)
  {
    if (this._utilDmgDict == null)
      this._utilDmgDict = new Dictionary<BeUnit, LaserCompentBase.LaserUtilDamage>();
    if (this.m_DamageType != EntityLaserComponent.RayDamageType.RangeDmg)
      return;
    ref SharedPVector3 local = ref this.m_CollisionType.dynamicWorldCenter;
    if (local == null)
      local = new SharedPVector3();
    this.m_CollisionType.dynamicWorldCenter.Value = checkPoint;
    Collider[] colliderArray = GameFramework.Pool.ArrayPool<Collider>.Shared.Rent(20);
    EntityComponentBase entityCom = this.EntityCom;
    int? nullable;
    if (entityCom == null)
    {
      nullable = new int?();
    }
    else
    {
      EntityUnit mEntity = entityCom.m_Entity;
      if (mEntity == null)
      {
        nullable = new int?();
      }
      else
      {
        BeUnit originalCreator = mEntity.OriginalCreator;
        nullable = originalCreator != null ? new int?(originalCreator.GetLayerMask(this.m_Camp)) : new int?();
      }
    }
    int layer = nullable ?? default;
    if (layer == 0)
      layer = (int) this.m_RayDmgLayer;
    if (TPS.RunTime.Utility.CheckOverlapCastByPos(this.m_CollisionType, Quaternion.identity, colliderArray, layer, this._colliderList))
    {
      foreach (Collider collider in this._colliderList)
      {
        if ((bool) (UnityEngine.Object) collider)
        {
          BeUnit beUnitByCollider = collider.TryGetBeUnitByCollider();
          if (beUnitByCollider != null && !beUnitByCollider.Invalid())
          {
            Vector3 position = collider.transform.position;
            this.UtilDmgCheck(beUnitByCollider, collider, position, dmgTime, dmgInterval, dmgCount);
          }
        }
      }
    }
    GameFramework.Pool.ArrayPool<Collider>.Shared.Return(colliderArray, true);
  }

  protected void UtilDmgCheck(
    BeUnit damageUnit,
    Collider hitCollider,
    Vector3 hitPoint,
    float nowIntervaltime = 0.0f,
    float oriDmgInterval = 0.0f,
    int maxDmgCount = 1)
  {
    if (this._utilDmgDict == null)
      this._utilDmgDict = new Dictionary<BeUnit, LaserCompentBase.LaserUtilDamage>();
    LaserCompentBase.LaserUtilDamage laserUtilDamage;
    if (!this._utilDmgDict.TryGetValue(damageUnit, out laserUtilDamage))
    {
      laserUtilDamage = new LaserCompentBase.LaserUtilDamage();
      laserUtilDamage.Init(damageUnit, hitCollider, 0.0f, oriDmgInterval, maxDmgCount);
      this._utilDmgDict.Add(damageUnit, laserUtilDamage);
    }
    else
    {
      laserUtilDamage.ResetDmgInterval(oriDmgInterval);
      laserUtilDamage.ResetHurtCollider(hitCollider);
    }
    SharedPFloat multipleDamage1 = this.m_MultipleDamage;
    float multipleDamage2 = multipleDamage1 != null ? multipleDamage1.GetValue() : 0.0f;
    if ((double) multipleDamage2 == 0.0)
    {
      BeUnit originalCreator = this.EntityCom?.m_Entity?.OriginalCreator;
      multipleDamage2 = 1f;
      if (originalCreator != null && originalCreator is CharacterUnit)
      {
        int attrValue;
        float num = (float) (attrValue = (int) originalCreator.GetAttrValue(AttributeType.Shrapnel, AttributeStateType.Final, false)) - (float) attrValue;
        if ((double) num != 0.0 && (double) UnityEngine.Random.Range(0, 100) <= (double) num * 100.0)
          ++attrValue;
        multipleDamage2 = (float) attrValue;
      }
    }
    SharedPBool refreshSnapshot = this.m_RefreshSnapshot;
    if ((refreshSnapshot != null ? (refreshSnapshot.Value ? 1 : 0) : 0) != 0 && this.EntityCom?.m_Entity?.SnapShot != null)
      BeUnitSnapShot.SnapShotAndUse((BeUnit) this.EntityCom.m_Entity);
    if (!laserUtilDamage.GiveDamage(this.SingleDamage, nowIntervaltime, hitPoint, multipleDamage2))
      return;
    this.m_BeDmgUtils?.Value?.Add(damageUnit);
    Vector3 pos = this.GetPos(hitPoint, damageUnit.beObject);
    this.SpawnBeHitEffect(damageUnit, pos);
  }

  protected Vector3 GetPos(Vector3 hitPoint, BeObject beObject)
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

  protected bool CheckHitRaycast(out RaycastHit hitInfo)
  {
    float maxDistance = this.LaserMaxDistance();
    return Physics.BoxCast(this.RayStartPos, new Vector3(this.m_RayCollisionRadius.Value.x / 2f, this.m_RayCollisionRadius.Value.y / 2f, 0.1f), this.LaserDir.normalized, out hitInfo, Quaternion.LookRotation(this.LaserDir.normalized), maxDistance, (int) this.m_RayCollisionLayer);
  }

  protected float LaserMaxDistance()
  {
    if (this.LaserDirAsMaxLenght)
      return this.LaserDir.magnitude;
    SharedPFloat laserMaxLength = this.m_LaserMaxLength;
    return laserMaxLength == null ? 50f : laserMaxLength.Value;
  }

  protected int CheckDmgRaycast(float hitDistance)
  {
    this._dmgCheckDistance = hitDistance;
    SharedPVector3 dmgRayRadius = this.m_DmgRayRadius;
    Vector3 vector3 = dmgRayRadius != null ? dmgRayRadius.Value : this.m_RayCollisionRadius.Value;
    EntityComponentBase entityCom = this.EntityCom;
    int? nullable;
    if (entityCom == null)
    {
      nullable = new int?();
    }
    else
    {
      EntityUnit mEntity = entityCom.m_Entity;
      if (mEntity == null)
      {
        nullable = new int?();
      }
      else
      {
        BeUnit originalCreator = mEntity.OriginalCreator;
        nullable = originalCreator != null ? new int?(originalCreator.GetLayerMask(this.m_Camp)) : new int?();
      }
    }
    int layerMask = nullable ?? default;
    if (layerMask == 0)
      layerMask = (int) this.m_RayDmgLayer;
    return Physics.BoxCastNonAlloc(this.RayStartPos, new Vector3(vector3.x / 2f, vector3.y / 2f, 0.1f), this.LaserDir.normalized, this._raycastHits, Quaternion.LookRotation(this.LaserDir.normalized), hitDistance, layerMask);
  }

  protected virtual void OnDispose()
  {
    this.isDispose = true;
    this.m_laserDecal?.Dispose();
    this.UnitColliderDict?.Clear();
    this._utilDmgDict?.Clear();
    this._beHitEffects?.Clear();
    this.m_LaserTrigger?.Dispose();
    if (this._raycastHits == null)
      return;
    GameFramework.Pool.ArrayPool<RaycastHit>.Shared.Return(this._raycastHits, true);
  }

  private void SpawnBeHitEffect(BeUnit beUnit, Vector3 hitPos)
  {
    if (beUnit == null || !(bool) (UnityEngine.Object) beUnit.beObject || this.m_BeHitEffectID == null || this.m_BeHitEffectID.Value <= 0)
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
    effectCompose.DurationTime = this.m_BeHitEffectLife.Value / 1000f;
    effectCompose.FollowRotation = false;
    effectCompose.OriginalCreator = (BeUnit) this.EntityCom.m_Entity;
    EffectCompose compose = effectCompose;
    // ISSUE: method pointer
    Singleton<EffectManager>.GetInstance().CreateEffectByIDAsync(compose, new LoadSuccessesNextFrameCallBack(this.\u003CSpawnBeHitEffect\u003Eg__NextFrameCallBack\u007C85_0));
  }

  [CompilerGenerated]
  private void \u003CSpawnBeHitEffect\u003Eg__NextFrameCallBack\u007C85_0(EffectObject effectObject)
  {
    if (!((UnityEngine.Object) effectObject != (UnityEngine.Object) null))
      return;
    EntityLaserComponent.LaserEffect laserEffect = new EntityLaserComponent.LaserEffect(effectObject);
    this._beHitEffects = this._beHitEffects ?? new List<EntityLaserComponent.LaserEffect>();
    this._beHitEffects.Add(laserEffect);
    SharedPFloat beHitEffectLife = this.m_BeHitEffectLife;
    if ((beHitEffectLife != null ? ((double) beHitEffectLife.Value > 0.0 ? 1 : 0) : 0) == 0)
      return;
    laserEffect.DestroyEffectByTimer(this.m_BeHitEffectLife.Value / 1000f);
  }

  protected void OnDrawGizmos()
  {
    SharedPVector3 dmgRayRadius = this.m_DmgRayRadius;
    Vector3 vector3_1 = dmgRayRadius != null ? dmgRayRadius.Value : this.m_RayCollisionRadius.Value;
    Quaternion rotation = Quaternion.LookRotation(this.LaserDir.normalized);
    Vector3 vector3_2 = this.RayStartPos + this.LaserDir.normalized * this._dmgCheckDistance;
    Gizmos.color = Color.yellow;
    Debug.DrawRay(this.RayStartPos, this.LaserDir.normalized * this._dmgCheckDistance, Color.red);
    Vector3 vector1 = new Vector3((float) (-(double) vector3_1.x / 2.0), vector3_1.y / 2f, 0.0f);
    Vector3 vector2 = new Vector3(vector3_1.x / 2f, vector3_1.y / 2f, 0.0f);
    Vector3 vector3 = new Vector3((float) (-(double) vector3_1.x / 2.0), (float) (-(double) vector3_1.y / 2.0), 0.0f);
    Vector3 vector4 = new Vector3(vector3_1.x / 2f, (float) (-(double) vector3_1.y / 2.0), 0.0f);
    Matrix4x4 matrix4x4 = Matrix4x4.Rotate(Quaternion.LookRotation(this.LaserDir.normalized));
    Vector3 start1 = this.RayStartPos + matrix4x4.MultiplyVector(vector3);
    Vector3 start2 = this.RayStartPos + matrix4x4.MultiplyVector(vector1);
    Vector3 start3 = this.RayStartPos + matrix4x4.MultiplyVector(vector4);
    Vector3 start4 = this.RayStartPos + matrix4x4.MultiplyVector(vector2);
    Vector3 dir = this.LaserDir.normalized * this._dmgCheckDistance;
    Color yellow = Color.yellow;
    Debug.DrawRay(start1, dir, yellow);
    Debug.DrawRay(start2, this.LaserDir.normalized * this._dmgCheckDistance, Color.yellow);
    Debug.DrawRay(start3, this.LaserDir.normalized * this._dmgCheckDistance, Color.yellow);
    Debug.DrawRay(start4, this.LaserDir.normalized * this._dmgCheckDistance, Color.yellow);
    DrawInGame.DrawCubeAndHideDelayed(0.3f, (vector3_2 + this.RayStartPos) / 2f, rotation, new Vector3(vector3_1.x, vector3_1.y, (vector3_2 - this.RayStartPos).magnitude), DrawType.Outline, Color.cyan, "LaserBox");
  }
}

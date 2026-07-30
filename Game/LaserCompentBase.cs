// Decompiled with JetBrains decompiler
// Type: LaserCompentBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using GameFramework;
using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Camera;
using Opsive.UltimateCharacterController.Game;
using TPS.RunTime;
using UnityEngine;

using Utility = TPS.RunTime.Utility;

#nullable disable
public class LaserCompentBase : EntityComponentBase
{
  public SharedPFloat m_LaserMaxLength;
  public LaserCompentBase.IMove m_IMove;
  public SharedPBool fromCamPos;
  public TPSData.PointType m_StartPoint;
  public SharedPVector3 m_StartDynamicPoint;
  public SharedPBeUnit m_StartDynamicUnit;
  public SharedPInt m_LineEffectID;
  public SharedPInt m_StartEffectID;
  public SharedPInt m_LinkEffectID;
  public SharedPVector3 m_LinkScale;
  public SharedPInt m_EndEffectID;
  public SharedPVector3 R_EndEffectPos;
  public MyLayerMask m_RaycastLayer;
  public SharedPVector3 m_RayRadius;
  public SharedPFloat m_DamageInterval;
  public SharedPInt damageCount;
  public SingleDamageComponent SingleDamage;
  protected Vector3 m_StartPos;
  protected Vector3 m_LaserDir;
  protected Vector3 m_RayStartPos;

  public override void EditorInit()
  {
    this.SingleDamage = ReferencePool.Acquire<SingleDamageComponent>();
  }

  public override void OnAwake(int uid)
  {
    this.m_IMove?.SafeSetReferenceID(uid);
    this.m_LaserMaxLength?.SafeSetReferenceID(uid);
    this.m_StartDynamicPoint?.SafeSetReferenceID(uid);
    this.m_StartEffectID?.SafeSetReferenceID(uid);
    this.m_LineEffectID?.SafeSetReferenceID(uid);
    this.m_EndEffectID?.SafeSetReferenceID(uid);
    this.R_EndEffectPos?.SafeSetReferenceID(uid);
    this.m_RayRadius?.SafeSetReferenceID(uid);
    this.m_DamageInterval?.SafeSetReferenceID(uid);
    this.damageCount?.SafeSetReferenceID(uid);
    this.fromCamPos?.SafeSetReferenceID(uid);
    this.m_LinkEffectID?.SafeSetReferenceID(uid);
    this.m_LinkScale?.SafeSetReferenceID(uid);
    this.m_StartDynamicUnit?.SafeSetReferenceID(uid);
    if (this.SingleDamage == null)
      return;
    this.SingleDamage.UID = uid;
    this.SingleDamage.OwnerExcelID = this.OwnerExcelID;
    this.SingleDamage.Type = this.Type;
    this.SingleDamage.OnAwake(uid);
  }

  public override IComponent Copy()
  {
    LaserCompentBase com = ReferencePool.Acquire<LaserCompentBase>();
    this.CopyComp(com);
    return (IComponent) com;
  }

  protected virtual void CopyComp(LaserCompentBase com)
  {
    com.m_IMove = this.m_IMove?.Copy();
    com.m_LaserMaxLength = this.m_LaserMaxLength?.Copy();
    com.m_StartDynamicPoint = this.m_StartDynamicPoint?.Copy();
    com.m_StartPoint = this.m_StartPoint;
    com.m_StartEffectID = this.m_StartEffectID?.Copy();
    com.m_LineEffectID = this.m_LineEffectID?.Copy();
    com.m_EndEffectID = this.m_EndEffectID?.Copy();
    com.R_EndEffectPos = this.R_EndEffectPos?.Copy();
    com.m_RaycastLayer = this.m_RaycastLayer;
    com.m_RayRadius = this.m_RayRadius?.Copy();
    com.m_DamageInterval = this.m_DamageInterval?.Copy();
    com.SingleDamage = (SingleDamageComponent) this.SingleDamage?.Copy();
    com.damageCount = this.damageCount?.Copy();
    com.fromCamPos = this.fromCamPos?.Copy();
    com.m_LinkEffectID = this.m_LinkEffectID?.Copy();
    com.m_LinkScale = this.m_LinkScale?.Copy();
    com.m_StartDynamicUnit = this.m_StartDynamicUnit?.Copy();
  }

  public override void Clear()
  {
    LaserCompentBase.IMove imove = this.m_IMove;
    if (imove != null)
      ((IReference) imove).Release();
    SharedPFloat laserMaxLength = this.m_LaserMaxLength;
    if (laserMaxLength != null)
      ((IReference) laserMaxLength).Release();
    SharedPVector3 startDynamicPoint = this.m_StartDynamicPoint;
    if (startDynamicPoint != null)
      ((IReference) startDynamicPoint).Release();
    SharedPInt startEffectId = this.m_StartEffectID;
    if (startEffectId != null)
      ((IReference) startEffectId).Release();
    SharedPInt lineEffectId = this.m_LineEffectID;
    if (lineEffectId != null)
      ((IReference) lineEffectId).Release();
    SharedPInt endEffectId = this.m_EndEffectID;
    if (endEffectId != null)
      ((IReference) endEffectId).Release();
    SharedPVector3 rEndEffectPos = this.R_EndEffectPos;
    if (rEndEffectPos != null)
      ((IReference) rEndEffectPos).Release();
    SharedPVector3 rayRadius = this.m_RayRadius;
    if (rayRadius != null)
      ((IReference) rayRadius).Release();
    SharedPFloat damageInterval = this.m_DamageInterval;
    if (damageInterval != null)
      ((IReference) damageInterval).Release();
    SharedPInt damageCount = this.damageCount;
    if (damageCount != null)
      ((IReference) damageCount).Release();
    SingleDamageComponent singleDamage = this.SingleDamage;
    if (singleDamage != null)
      ((IReference) singleDamage).Release();
    SharedPBool fromCamPos = this.fromCamPos;
    if (fromCamPos != null)
      ((IReference) fromCamPos).Release();
    SharedPInt linkEffectId = this.m_LinkEffectID;
    if (linkEffectId != null)
      ((IReference) linkEffectId).Release();
    SharedPVector3 linkScale = this.m_LinkScale;
    if (linkScale != null)
      ((IReference) linkScale).Release();
    SharedPBeUnit startDynamicUnit = this.m_StartDynamicUnit;
    if (startDynamicUnit == null)
      return;
    ((IReference) startDynamicUnit).Release();
  }

  protected bool CalculateLaser()
  {
    this.m_StartPos = this.m_StartDynamicPoint == null || this.m_StartDynamicPoint.Value.IsNaN() ? ((this.m_StartDynamicUnit?.Value?.Invalid() ?? true) != false ? this.m_Entity.OriginalCreator.beObject.GetPointPos(this.m_StartPoint) : this.m_StartDynamicUnit.Value.beObject.GetPointPos(this.m_StartPoint)) : this.m_StartDynamicPoint.Value;
    this.m_RayStartPos = this.m_StartPos;
    SharedPBool fromCamPos = this.fromCamPos;
    if ((fromCamPos != null ? (fromCamPos.Value ? 1 : 0) : 0) != 0)
      this.m_RayStartPos = Utility.CameraPosition();
    LaserCompentBase.IMove imove = this.m_IMove;
    return imove != null && imove.CalLaser(ref this.m_LaserDir, this.DeltaTime, this.m_RayStartPos, out bool _, out bool _);
  }

  protected Vector3 CalLaserDir(RaycastHit hitInfo)
  {
    BeObject beObject = hitInfo.collider.gameObject.TryGetBeObject();
    return (bool) (Object) beObject ? this.m_LaserDir.normalized * Vector3.Distance(beObject.GetNormalPointPos(), this.m_RayStartPos) : this.m_LaserDir.normalized * hitInfo.distance;
  }

  protected BeUnit ColliderToBeUnit(Collider collider)
  {
    BeObject beObject = collider.gameObject.TryGetBeObject();
    return !((Object) beObject != (Object) null) ? (BeUnit) null : beObject.beUnit;
  }

  public class LaserUtilDamage
  {
    private int _damageCount;
    private BeUnit _beUnit;
    private float _timer;
    private float _mDamageInterval;
    private int _damageMaxCount;
    private Collider _hurtCollider;

    public void Init(
      BeUnit beUnit,
      Collider hurtCollider,
      float timer,
      float mDamageInterval,
      int damageMaxCount)
    {
      this._damageCount = 0;
      this._beUnit = beUnit;
      this._timer = timer;
      this._mDamageInterval = mDamageInterval;
      this._damageMaxCount = damageMaxCount;
      this._hurtCollider = hurtCollider;
    }

    public void ResetDmgInterval(float damageInterval) => this._mDamageInterval = damageInterval;

    public void ResetHurtCollider(Collider hurtCollider)
    {
      if ((Object) hurtCollider == (Object) null)
        return;
      this._hurtCollider = hurtCollider;
    }

    public bool GiveDamage(
      SingleDamageComponent singleDamage,
      float damageIntervalTimer,
      Vector3 hitPoint,
      float multipleDamage = 1f)
    {
      if (this._beUnit.Invalid() || this._damageMaxCount > 0 && this._damageCount >= this._damageMaxCount || (double) damageIntervalTimer - (double) this._timer < (double) this._mDamageInterval || singleDamage?.SingleDamage == null)
        return false;
      switch (singleDamage.SingleDamage)
      {
        case SingleDamageComponent.ColliderSingleDamage colliderSingleDamage:
          if ((bool) (Object) this._hurtCollider)
          {
            if (colliderSingleDamage.Collider == null)
            {
              LogManager.LogError("EntiyLaserComponent =>Collider 为 null");
              break;
            }
            colliderSingleDamage.Collider.SetValue(this._hurtCollider.gameObject);
            SharedPVector3 hitPoint1 = colliderSingleDamage.HitPoint;
            if (hitPoint1 != null)
            {
              hitPoint1.SetValue(hitPoint);
              break;
            }
            break;
          }
          break;
        case SingleDamageComponent.BeUnitSingleDamage unitSingleDamage:
          if (unitSingleDamage.BeUnit == null)
          {
            LogManager.LogError("EntiyLaserComponent =>BeUnit 为 null");
            break;
          }
          unitSingleDamage.BeUnit.SetValue(this._beUnit);
          SharedPVector3 hitPoint2 = unitSingleDamage.HitPoint;
          if (hitPoint2 != null)
          {
            hitPoint2.SetValue(hitPoint);
            break;
          }
          break;
        default:
          LogManager.LogError("EntiyLaserComponent => 只支持 ColliderSingleDamage 和 BeUnitSingleDamage");
          return false;
      }
      ++this._damageCount;
      for (int index = 0; (double) index < (double) multipleDamage; ++index)
        singleDamage.OnEnter();
      this._timer = damageIntervalTimer;
      return true;
    }
  }

  public interface IMove : IDynamicReference, IDynamicCopy<LaserCompentBase.IMove>, IReference
  {
    bool CalLaser(
      ref Vector3 dir,
      float DeltaTime,
      Vector3 startPos,
      out bool laserDirAsMaxLength,
      out bool hasSmartAdsorbTarget);

    float CalculateLifeSec();

    void Init(EntityObject entity);
  }

  public class CamCrossFireMove : 
    LaserCompentBase.IMove,
    IDynamicReference,
    IDynamicCopy<LaserCompentBase.IMove>,
    IReference
  {
    public SharedPFloat m_LifeTime;
    private CharacterUnit camOwner;

    public void SafeSetReferenceID(int uid) => this.m_LifeTime?.SafeSetReferenceID(uid);

    public LaserCompentBase.IMove Copy()
    {
      LaserCompentBase.CamCrossFireMove camCrossFireMove = ReferencePool.Acquire<LaserCompentBase.CamCrossFireMove>();
      camCrossFireMove.m_LifeTime = this.m_LifeTime?.Copy();
      return (LaserCompentBase.IMove) camCrossFireMove;
    }

    public void Clear()
    {
      SharedPFloat lifeTime = this.m_LifeTime;
      if (lifeTime == null)
        return;
      ((IReference) lifeTime).Release();
    }

    public bool CalLaser(
      ref Vector3 dir,
      float DeltaTime,
      Vector3 startPos,
      out bool laserDirAsMaxLength,
      out bool hasSmartAdsorbTarget)
    {
      laserDirAsMaxLength = false;
      hasSmartAdsorbTarget = false;
      dir = this.camOwner != null ? this.camOwner.CrossDirection() : Utility.CrossDirection();
      AimAssist aimAssist = Singleton<CameraManager>.instance.AimAssist;
      if ((Object) aimAssist != (Object) null && aimAssist.HasSmartAdsorbTarget())
      {
        hasSmartAdsorbTarget = true;
        Transform smartAdsorbTarget = aimAssist.GetSmartAdsorbTarget();
        dir = (smartAdsorbTarget.position - Singleton<CameraManager>.instance.CameraController.transform.position).normalized;
      }
      return true;
    }

    public float CalculateLifeSec()
    {
      SharedPFloat lifeTime = this.m_LifeTime;
      return lifeTime == null ? -1f : lifeTime.Value / 1000f;
    }

    private void SetCamOwner(EntityObject entityObj)
    {
      if (entityObj.beUnit.OriginalCreator is CharacterUnit originalCreator)
        this.camOwner = originalCreator;
      else
        this.camOwner = (CharacterUnit) null;
    }

    public void Init(EntityObject entity)
    {
      if (!Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
        return;
      this.SetCamOwner(entity);
    }
  }

  public class FixedDirection : 
    LaserCompentBase.IMove,
    IDynamicReference,
    IDynamicCopy<LaserCompentBase.IMove>,
    IReference
  {
    public SharedPVector3 dirDirection;
    public SharedPFloat m_LifeTime;

    public void SafeSetReferenceID(int uid)
    {
      this.m_LifeTime?.SafeSetReferenceID(uid);
      this.dirDirection?.SafeSetReferenceID(uid);
    }

    public LaserCompentBase.IMove Copy()
    {
      LaserCompentBase.FixedDirection fixedDirection = ReferencePool.Acquire<LaserCompentBase.FixedDirection>();
      fixedDirection.m_LifeTime = this.m_LifeTime?.Copy();
      fixedDirection.dirDirection = this.dirDirection?.Copy();
      return (LaserCompentBase.IMove) fixedDirection;
    }

    public void Clear()
    {
      SharedPFloat lifeTime = this.m_LifeTime;
      if (lifeTime != null)
        ((IReference) lifeTime).Release();
      SharedPVector3 dirDirection = this.dirDirection;
      if (dirDirection == null)
        return;
      ((IReference) dirDirection).Release();
    }

    public bool CalLaser(
      ref Vector3 dir,
      float DeltaTime,
      Vector3 startPos,
      out bool laserDirAsMaxLength,
      out bool hasSmartAdsorbTarget)
    {
      laserDirAsMaxLength = false;
      hasSmartAdsorbTarget = false;
      ref Vector3 local = ref dir;
      SharedPVector3 dirDirection = this.dirDirection;
      Vector3 vector3 = dirDirection != null ? dirDirection.Value : Vector3.down;
      local = vector3;
      return true;
    }

    public float CalculateLifeSec()
    {
      SharedPFloat lifeTime = this.m_LifeTime;
      return lifeTime == null ? -1f : lifeTime.Value / 1000f;
    }

    public void Init(EntityObject entity)
    {
    }
  }

  public class CrossFireMove : 
    LaserCompentBase.IMove,
    IDynamicReference,
    IDynamicCopy<LaserCompentBase.IMove>,
    IReference
  {
    public SharedPFloat m_LifeTime;
    private readonly LayerMask _impactLayers = (LayerMask) ~(1 << LayerManager.IgnoreRaycast | 1 << LayerManager.TransparentFX | 1 << LayerManager.UI | 1 << LayerManager.Overlay | 1 << LayerManager.Character | 1 << LayerManager.SubCharacter);

    public void SafeSetReferenceID(int uid) => this.m_LifeTime?.SafeSetReferenceID(uid);

    public LaserCompentBase.IMove Copy()
    {
      LaserCompentBase.CrossFireMove crossFireMove = ReferencePool.Acquire<LaserCompentBase.CrossFireMove>();
      crossFireMove.m_LifeTime = this.m_LifeTime?.Copy();
      return (LaserCompentBase.IMove) crossFireMove;
    }

    public void Clear()
    {
      SharedPFloat lifeTime = this.m_LifeTime;
      if (lifeTime == null)
        return;
      ((IReference) lifeTime).Release();
    }

    public bool CalLaser(
      ref Vector3 dir,
      float DeltaTime,
      Vector3 startPos,
      out bool laserDirAsMaxLength,
      out bool hasSmartAdsorbTarget)
    {
      laserDirAsMaxLength = false;
      hasSmartAdsorbTarget = false;
      dir = Utility.FireDirection(startPos, this._impactLayers).normalized;
      return true;
    }

    public float CalculateLifeSec()
    {
      SharedPFloat lifeTime = this.m_LifeTime;
      return lifeTime == null ? -1f : lifeTime.Value / 1000f;
    }

    public void Init(EntityObject entity)
    {
    }
  }

  public class PointFireMove : 
    LaserCompentBase.IMove,
    IDynamicReference,
    IDynamicCopy<LaserCompentBase.IMove>,
    IReference
  {
    public SharedPBeUnit _caster;
    public MountPointType mountPointType;
    public SharedPString PointName;
    public TPSData.PointType Point;
    public SharedPFloat m_LifeTime;
    private Vector3 rotshi;

    public void SafeSetReferenceID(int uid)
    {
      this.m_LifeTime?.SafeSetReferenceID(uid);
      this._caster?.SafeSetReferenceID(uid);
    }

    public LaserCompentBase.IMove Copy()
    {
      return (LaserCompentBase.IMove) new LaserCompentBase.PointFireMove()
      {
        _caster = this._caster?.Copy(),
        m_LifeTime = this.m_LifeTime?.Copy(),
        Point = this.Point,
        mountPointType = this.mountPointType,
        PointName = this.PointName?.Copy()
      };
    }

    public void Clear()
    {
      SharedPFloat lifeTime = this.m_LifeTime;
      if (lifeTime != null)
        ((IReference) lifeTime).Release();
      SharedPString pointName = this.PointName;
      if (pointName != null)
        ((IReference) pointName).Release();
      SharedPBeUnit caster = this._caster;
      if (caster == null)
        return;
      ((IReference) caster).Release();
    }

    public bool CalLaser(
      ref Vector3 dir,
      float DeltaTime,
      Vector3 startPos,
      out bool laserDirAsMaxLength,
      out bool hasSmartAdsorbTarget)
    {
      laserDirAsMaxLength = false;
      hasSmartAdsorbTarget = false;
      dir = this.GetRot() * Vector3.forward;
      return true;
    }

    public Quaternion GetRot()
    {
      BeObject beObject = this._caster?.Value?.beObject;
      if ((Object) beObject != (Object) null && (Object) beObject.gameObject != (Object) null)
      {
        GameObject pointObj = this.GetPointOBJ();
        if ((Object) pointObj != (Object) null)
        {
          Quaternion q = Quaternion.Euler(Vector3.zero);
          return (pointObj.transform.localToWorldMatrix * Matrix4x4.Rotate(q)).rotation;
        }
      }
      return Quaternion.identity;
    }

    private GameObject GetPointOBJ()
    {
      BeObject beObject = this._caster?.Value.beObject;
      return (Object) beObject != (Object) null && (Object) beObject.gameObject != (Object) null ? beObject.GetPointGameObject(this.Point) : (GameObject) null;
    }

    public float CalculateLifeSec()
    {
      SharedPFloat lifeTime = this.m_LifeTime;
      return lifeTime == null ? -1f : lifeTime.Value / 1000f;
    }

    public void Init(EntityObject entity)
    {
    }
  }

  public class RotateMove : 
    LaserCompentBase.IMove,
    IDynamicReference,
    IDynamicCopy<LaserCompentBase.IMove>,
    IReference
  {
    public SharedPVector3 m_Dir;
    public LaserCompentBase.RotateMove.RotateAxis m_Axis;
    public LaserCompentBase.RotateMove.AxisType m_AxisType;
    public SharedPFloat m_AngleSpeed;
    public SharedPFloat m_AngleAccelerate;
    public SharedPFloat m_Angle;
    private EntityObject _entityObject;
    private bool _isFirstRun = true;
    private float _angleSpeed;
    private Vector3 _rotateAxis;
    private Vector3 m_LaserDir;

    public void SafeSetReferenceID(int uid)
    {
      this.m_Dir?.SafeSetReferenceID(uid);
      this.m_Angle?.SafeSetReferenceID(uid);
      this.m_AngleSpeed?.SafeSetReferenceID(uid);
      this.m_AngleAccelerate?.SafeSetReferenceID(uid);
    }

    public LaserCompentBase.IMove Copy()
    {
      return (LaserCompentBase.IMove) new LaserCompentBase.RotateMove()
      {
        m_Dir = this.m_Dir?.Copy(),
        m_Axis = this.m_Axis,
        m_AxisType = this.m_AxisType,
        m_Angle = this.m_Angle?.Copy(),
        m_AngleSpeed = this.m_AngleSpeed?.Copy(),
        m_AngleAccelerate = this.m_AngleAccelerate?.Copy()
      };
    }

    public void Init(EntityObject entity) => this._entityObject = entity;

    public bool CalLaser(
      ref Vector3 dir,
      float DeltaTime,
      Vector3 startPos,
      out bool laserDirAsMaxLength,
      out bool hasSmartAdsorbTarget)
    {
      laserDirAsMaxLength = false;
      hasSmartAdsorbTarget = false;
      if (this._isFirstRun)
      {
        this._isFirstRun = false;
        this._rotateAxis = this.GetRotateAxis();
        this._angleSpeed = this.m_AngleSpeed.Value;
        this.m_LaserDir = this.m_Dir.Value;
      }
      else
      {
        if ((double) this._angleSpeed < 0.0)
          this._angleSpeed -= this.m_AngleAccelerate.Value;
        else
          this._angleSpeed += this.m_AngleAccelerate.Value;
        this.m_LaserDir = Quaternion.AngleAxis(this._angleSpeed * DeltaTime, this._rotateAxis) * this.m_LaserDir;
      }
      dir = this.m_LaserDir;
      return true;
    }

    public float CalculateLifeSec()
    {
      float num1 = Mathf.Abs(this.m_AngleSpeed.Value);
      float f = this.m_AngleAccelerate.Value;
      float num2 = this.m_Angle.Value;
      if ((double) Mathf.Abs(f) < 1.4012984643248171E-45)
        return num2 / num1;
      float num3 = f;
      float num4 = 2f * num1;
      float num5 = -2f * num2;
      return (float) ((-(double) num4 + (double) Mathf.Sqrt((float) ((double) num4 * (double) num4 - 4.0 * (double) num3 * (double) num5))) / (2.0 * (double) num3));
    }

    private Vector3 GetRotateAxis()
    {
      if (this.m_AxisType == LaserCompentBase.RotateMove.AxisType.世界坐标)
      {
        switch (this.m_Axis)
        {
          case LaserCompentBase.RotateMove.RotateAxis.X:
            return Vector3.right;
          case LaserCompentBase.RotateMove.RotateAxis.Y:
            return Vector3.up;
          case LaserCompentBase.RotateMove.RotateAxis.Z:
            return Vector3.forward;
        }
      }
      else if (this.m_AxisType == LaserCompentBase.RotateMove.AxisType.Local坐标)
      {
        Transform transform = this._entityObject.transform;
        switch (this.m_Axis)
        {
          case LaserCompentBase.RotateMove.RotateAxis.X:
            return transform.right;
          case LaserCompentBase.RotateMove.RotateAxis.Y:
            return transform.up;
          case LaserCompentBase.RotateMove.RotateAxis.Z:
            return transform.forward;
        }
      }
      return Vector3.up;
    }

    public void Clear()
    {
      SharedPVector3 dir = this.m_Dir;
      if (dir != null)
        ((IReference) dir).Release();
      SharedPFloat angle = this.m_Angle;
      if (angle != null)
        ((IReference) angle).Release();
      SharedPFloat angleSpeed = this.m_AngleSpeed;
      if (angleSpeed != null)
        ((IReference) angleSpeed).Release();
      SharedPFloat angleAccelerate = this.m_AngleAccelerate;
      if (angleAccelerate == null)
        return;
      ((IReference) angleAccelerate).Release();
    }

    public enum AxisType : byte
    {
      世界坐标,
      Local坐标,
    }

    public enum RotateAxis : byte
    {
      X,
      Y,
      Z,
    }
  }

  public class RotateMoveByTime : 
    LaserCompentBase.IMove,
    IDynamicReference,
    IDynamicCopy<LaserCompentBase.IMove>,
    IReference
  {
    public SharedPFloat m_LifeTime;
    public SharedPVector3 m_Dir;
    public LaserCompentBase.RotateMove.RotateAxis m_Axis;
    public LaserCompentBase.RotateMove.AxisType m_AxisType;
    public AnimationCurve mControlCurve = AnimationCurve.Linear(0.0f, 0.0f, 1f, 1f);
    public SharedPFloat m_Angle;
    public SharedPBool m_LimitAngle;
    private EntityObject _entityObject;
    private bool _isFirstRun = true;
    private Vector3 _rotateAxis;
    private Vector3 m_LaserDir;
    private float curTime;
    private float curAngle;

    public void SafeSetReferenceID(int uid)
    {
      this.m_Dir?.SafeSetReferenceID(uid);
      this.m_Angle?.SafeSetReferenceID(uid);
      this.m_LifeTime?.SafeSetReferenceID(uid);
      this.m_LimitAngle?.SafeSetReferenceID(uid);
    }

    public LaserCompentBase.IMove Copy()
    {
      return (LaserCompentBase.IMove) new LaserCompentBase.RotateMoveByTime()
      {
        m_Dir = this.m_Dir?.Copy(),
        m_Axis = this.m_Axis,
        m_AxisType = this.m_AxisType,
        m_Angle = this.m_Angle?.Copy(),
        mControlCurve = this.mControlCurve,
        m_LifeTime = this.m_LifeTime?.Copy(),
        m_LimitAngle = this.m_LimitAngle?.Copy()
      };
    }

    public void Init(EntityObject entity)
    {
      this._entityObject = entity;
      this.curTime = 0.0f;
      this.curAngle = 0.0f;
    }

    public bool CalLaser(
      ref Vector3 dir,
      float DeltaTime,
      Vector3 startPos,
      out bool laserDirAsMaxLength,
      out bool hasSmartAdsorbTarget)
    {
      laserDirAsMaxLength = false;
      hasSmartAdsorbTarget = false;
      if (this._isFirstRun)
      {
        this._isFirstRun = false;
        this._rotateAxis = this.GetRotateAxis();
        this.m_LaserDir = this.m_Dir.Value;
      }
      else
      {
        if (this.m_LimitAngle != null && this.m_LimitAngle.Value && (double) this.curAngle >= (double) Mathf.Abs(this.m_Angle.Value))
        {
          dir = this.m_LaserDir;
          return false;
        }
        this.curTime += DeltaTime;
        float num1 = this.mControlCurve.Evaluate(this.curTime) * this.m_Angle.Value * DeltaTime;
        this.curAngle += Mathf.Abs(num1);
        if (this.m_LimitAngle != null && this.m_LimitAngle.Value && (double) this.curAngle > (double) Mathf.Abs(this.m_Angle.Value))
        {
          float num2 = this.curAngle - Mathf.Abs(this.m_Angle.Value);
          num1 = (double) num1 <= 0.0 ? num1 + num2 : num1 - num2;
        }
        if ((double) Mathf.Abs(num1 - 0.0f) > 0.10000000149011612)
          this.m_LaserDir = Quaternion.AngleAxis(num1, this._rotateAxis) * this.m_LaserDir;
      }
      dir = this.m_LaserDir;
      return true;
    }

    public float CalculateLifeSec()
    {
      SharedPFloat lifeTime = this.m_LifeTime;
      return lifeTime == null ? -1f : lifeTime.Value / 1000f;
    }

    private Vector3 GetRotateAxis()
    {
      if ((Object) this._entityObject == (Object) null)
      {
        switch (this.m_Axis)
        {
          case LaserCompentBase.RotateMove.RotateAxis.X:
            return Vector3.right;
          case LaserCompentBase.RotateMove.RotateAxis.Y:
            return Vector3.up;
          case LaserCompentBase.RotateMove.RotateAxis.Z:
            return Vector3.forward;
          default:
            return Vector3.up;
        }
      }
      else
      {
        if (this.m_AxisType == LaserCompentBase.RotateMove.AxisType.世界坐标)
        {
          switch (this.m_Axis)
          {
            case LaserCompentBase.RotateMove.RotateAxis.X:
              return Vector3.right;
            case LaserCompentBase.RotateMove.RotateAxis.Y:
              return Vector3.up;
            case LaserCompentBase.RotateMove.RotateAxis.Z:
              return Vector3.forward;
          }
        }
        else if (this.m_AxisType == LaserCompentBase.RotateMove.AxisType.Local坐标)
        {
          Transform transform = this._entityObject.transform;
          switch (this.m_Axis)
          {
            case LaserCompentBase.RotateMove.RotateAxis.X:
              return transform.right;
            case LaserCompentBase.RotateMove.RotateAxis.Y:
              return transform.up;
            case LaserCompentBase.RotateMove.RotateAxis.Z:
              return transform.forward;
          }
        }
        return Vector3.up;
      }
    }

    public void Clear()
    {
      SharedPVector3 dir = this.m_Dir;
      if (dir != null)
        ((IReference) dir).Release();
      SharedPFloat angle = this.m_Angle;
      if (angle != null)
        ((IReference) angle).Release();
      SharedPFloat lifeTime = this.m_LifeTime;
      if (lifeTime != null)
        ((IReference) lifeTime).Release();
      SharedPBool limitAngle = this.m_LimitAngle;
      if (limitAngle == null)
        return;
      ((IReference) limitAngle).Release();
    }
  }

  public class FollowTargetMove : 
    LaserCompentBase.IMove,
    IDynamicReference,
    IDynamicCopy<LaserCompentBase.IMove>,
    IReference
  {
    public SharedPVector3 m_Target;
    public SharedPBeUnit m_TargetUnit;
    public TPSData.PointType pointType;
    public SharedPFloat m_Speed;
    public SharedPFloat m_Accelarate;
    public SharedPFloat m_LifeTime;
    public SharedPBool m_TargetAsMaxLength;
    public SharedPFloat m_MaxLength;
    private EntityObject _entityObject;
    private bool _isFirstRun = true;
    private float _followSpeed;
    private Vector3 _dummyPosition;

    public void SafeSetReferenceID(int uid)
    {
      this.m_Target?.SafeSetReferenceID(uid);
      this.m_Speed?.SafeSetReferenceID(uid);
      this.m_Accelarate?.SafeSetReferenceID(uid);
      this.m_LifeTime?.SafeSetReferenceID(uid);
      this.m_TargetUnit?.SafeSetReferenceID(uid);
      this.m_TargetAsMaxLength?.SafeSetReferenceID(uid);
      this.m_MaxLength?.SafeSetReferenceID(uid);
    }

    public LaserCompentBase.IMove Copy()
    {
      return (LaserCompentBase.IMove) new LaserCompentBase.FollowTargetMove()
      {
        m_Target = this.m_Target?.Copy(),
        m_Speed = this.m_Speed?.Copy(),
        m_Accelarate = this.m_Accelarate?.Copy(),
        m_LifeTime = this.m_LifeTime?.Copy(),
        m_TargetUnit = this.m_TargetUnit?.Copy(),
        m_TargetAsMaxLength = this.m_TargetAsMaxLength?.Copy(),
        pointType = this.pointType,
        m_MaxLength = this.m_MaxLength?.Copy()
      };
    }

    public void Init(EntityObject entity) => this._entityObject = entity;

    public bool CalLaser(
      ref Vector3 dir,
      float DeltaTime,
      Vector3 startPos,
      out bool laserDirAsMaxLength,
      out bool hasSmartAdsorbTarget)
    {
      laserDirAsMaxLength = false;
      ref bool local = ref laserDirAsMaxLength;
      SharedPBool targetAsMaxLength = this.m_TargetAsMaxLength;
      int num = targetAsMaxLength != null ? (targetAsMaxLength.Value ? 1 : 0) : 0;
      local = num != 0;
      hasSmartAdsorbTarget = false;
      Vector3 vector3;
      if (( this.m_TargetUnit?.Value?.Invalid() ?? true) == false)
      {
        vector3 = this.m_TargetUnit.Value.beObject.CachedTransform.position;
        if (this.pointType != TPSData.PointType.Null)
          vector3 = this.m_TargetUnit.Value.beObject.GetPointPos(this.pointType);
      }
      else
      {
        SharedPVector3 target = this.m_Target;
        if ((target != null ? (target.Value.IsNaN() ? 1 : 0) : 1) != 0 || !(this.m_Target.Value != Vector3.zero))
          return false;
        vector3 = this.m_Target.Value;
      }
      if (this._isFirstRun)
      {
        this._isFirstRun = false;
        this._dummyPosition = vector3;
        this._followSpeed = this.m_Speed.Value;
      }
      else
      {
        if (this.m_Accelarate != null)
          this._followSpeed += this.m_Accelarate.Value * DeltaTime;
        this._dummyPosition = Vector3.MoveTowards(this._dummyPosition, vector3, this._followSpeed * DeltaTime);
      }
      dir = this._dummyPosition - startPos;
      return this.m_MaxLength == null || (double) Vector3.Distance(startPos, vector3) <= (double) this.m_MaxLength.Value;
    }

    public float CalculateLifeSec()
    {
      SharedPFloat lifeTime = this.m_LifeTime;
      return lifeTime == null ? -1f : lifeTime.Value / 1000f;
    }

    public void Clear()
    {
      SharedPVector3 target = this.m_Target;
      if (target != null)
        ((IReference) target).Release();
      SharedPFloat speed = this.m_Speed;
      if (speed != null)
        ((IReference) speed).Release();
      SharedPFloat accelarate = this.m_Accelarate;
      if (accelarate != null)
        ((IReference) accelarate).Release();
      SharedPFloat lifeTime = this.m_LifeTime;
      if (lifeTime != null)
        ((IReference) lifeTime).Release();
      SharedPBeUnit targetUnit = this.m_TargetUnit;
      if (targetUnit != null)
        ((IReference) targetUnit).Release();
      SharedPBool targetAsMaxLength = this.m_TargetAsMaxLength;
      if (targetAsMaxLength != null)
        ((IReference) targetAsMaxLength).Release();
      SharedPFloat maxLength = this.m_MaxLength;
      if (maxLength == null)
        return;
      ((IReference) maxLength).Release();
    }
  }

  public class FollowHurtBoxMove : 
    LaserCompentBase.IMove,
    IDynamicReference,
    IDynamicCopy<LaserCompentBase.IMove>,
    IReference
  {
    public SharedPGameObject m_Target;
    public SharedPFloat m_Speed;
    public SharedPFloat m_Accelarate;
    public SharedPFloat m_LifeTime;
    public SharedPBool m_TargetAsMaxLength;
    public SharedPFloat m_MaxLength;
    private EntityObject _entityObject;
    private bool _isFirstRun = true;
    private float _followSpeed;
    private Vector3 _dummyPosition;

    public void SafeSetReferenceID(int uid)
    {
      this.m_Target?.SafeSetReferenceID(uid);
      this.m_Speed?.SafeSetReferenceID(uid);
      this.m_Accelarate?.SafeSetReferenceID(uid);
      this.m_LifeTime?.SafeSetReferenceID(uid);
      this.m_TargetAsMaxLength?.SafeSetReferenceID(uid);
      this.m_MaxLength?.SafeSetReferenceID(uid);
    }

    public LaserCompentBase.IMove Copy()
    {
      return (LaserCompentBase.IMove) new LaserCompentBase.FollowHurtBoxMove()
      {
        m_Target = this.m_Target?.Copy(),
        m_Speed = this.m_Speed?.Copy(),
        m_Accelarate = this.m_Accelarate?.Copy(),
        m_LifeTime = this.m_LifeTime?.Copy(),
        m_TargetAsMaxLength = this.m_TargetAsMaxLength?.Copy(),
        m_MaxLength = this.m_MaxLength?.Copy()
      };
    }

    public void Init(EntityObject entity) => this._entityObject = entity;

    public bool CalLaser(
      ref Vector3 dir,
      float DeltaTime,
      Vector3 startPos,
      out bool laserDirAsMaxLength,
      out bool hasSmartAdsorbTarget)
    {
      SharedPBool targetAsMaxLength = this.m_TargetAsMaxLength;
      int num = targetAsMaxLength != null ? (targetAsMaxLength.Value ? 1 : 0) : 0;
      laserDirAsMaxLength = num != 0;
      hasSmartAdsorbTarget = false;
      GameObject gameObject = this.m_Target?.GetValue();
      if ((Object) gameObject == (Object) null)
        return false;
      HurtBox cachedComponent = GameObjectExtensions.GetCachedComponent<HurtBox>(gameObject);
      if (!(bool) (Object) cachedComponent)
        return false;
      BeUnit beUnit = cachedComponent.TryGetOwnerBeObject()?.beUnit;
      if ((beUnit != null ? (beUnit.Invalid() ? 1 : 0) : 1) != 0)
        return false;
      Vector3 position = cachedComponent.transform.position;
      if (this._isFirstRun)
      {
        this._isFirstRun = false;
        this._dummyPosition = position;
        this._followSpeed = this.m_Speed.Value;
      }
      else
      {
        if (this.m_Accelarate != null)
          this._followSpeed += this.m_Accelarate.Value * DeltaTime;
        this._dummyPosition = Vector3.MoveTowards(this._dummyPosition, position, this._followSpeed * DeltaTime);
      }
      dir = this._dummyPosition - startPos;
      return this.m_MaxLength == null || (double) Vector3.Distance(startPos, position) <= (double) this.m_MaxLength.Value;
    }

    public float CalculateLifeSec()
    {
      SharedPFloat lifeTime = this.m_LifeTime;
      return lifeTime == null ? -1f : lifeTime.Value / 1000f;
    }

    public void Clear()
    {
      SharedPGameObject target = this.m_Target;
      if (target != null)
        ((IReference) target).Release();
      SharedPFloat speed = this.m_Speed;
      if (speed != null)
        ((IReference) speed).Release();
      SharedPFloat accelarate = this.m_Accelarate;
      if (accelarate != null)
        ((IReference) accelarate).Release();
      SharedPFloat lifeTime = this.m_LifeTime;
      if (lifeTime != null)
        ((IReference) lifeTime).Release();
      SharedPBool targetAsMaxLength = this.m_TargetAsMaxLength;
      if (targetAsMaxLength != null)
        ((IReference) targetAsMaxLength).Release();
      SharedPFloat maxLength = this.m_MaxLength;
      if (maxLength == null)
        return;
      ((IReference) maxLength).Release();
    }
  }
}

// Decompiled with JetBrains decompiler
// Type: EntityReflectProjectileComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using MEC;
using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.Spline;
using UnityEngine;

#nullable disable
public class EntityReflectProjectileComponent : EntityComponentBase
{
  public ITarget[] SelectFirstTargetFunc;
  public SharedPFloat m_ReflecCount;
  public SharedPFloat m_Range;
  public SharedPBool m_ChooseTargetInNewPos;
  public SharedPBool m_CanReflectBack;
  public SharedPBool m_PriorityToNotReflectTarget;
  public SharedPBool m_Follow;
  public IFindNextTarget FindNextTarget;
  public MyLayerMask m_LayerMask;
  public BeUnitCampRelation Camp;
  public SharedPFloat mTargetAnchor;
  public SharedPFloat mRotZ;
  public SharedPBool mRotateAlongCurve;
  public SharedPFloat mXYScale;
  public ProjectileNoPhysicsComponent.MoveBy mMoveBy;
  public SharedPFloat mSpeed;
  public SharedPFloat mTime;
  public int mSplineID;
  public AnimationCurve mControlCurve;
  public SplineMoveComponent.IGetSpeedMult GetSpeedMult;
  public SharedPFloat R_Duration;
  public IGiveDamage DamageComponent;
  public CommonCreateIndependentEffectComponent EffectComponent;
  private Vector3 m_FirstStartPos;
  private BeUnit m_TargetBeUnit;
  private Transform m_CurTarget;
  private bool m_CanRepeatReflect;
  private bool m_ChooseTargetInNewRange;
  private float m_TargetRange;
  private float m_ColliderSize;
  private float speedMulti;
  private Vector3 direction = Vector3.zero;
  private BeUnit damageHurtBeUnit;
  private int m_ReflectedCollisionCount;
  private float m_SqrTargetRange;
  private HashSet<Transform> m_ReflectedTargets;
  private CoroutineHandle handle;

  public override void EditorInit()
  {
    this.mControlCurve = AnimationCurve.Linear(0.0f, 0.0f, 1f, 1f);
    this.SelectFirstTargetFunc = new ITarget[0];
    this.m_ReflecCount = SharedPFloat.Acquire();
    this.m_Range = SharedPFloat.Acquire();
    this.m_ChooseTargetInNewPos = SharedPBool.Acquire();
    this.m_CanReflectBack = SharedPBool.Acquire();
    this.m_PriorityToNotReflectTarget = SharedPBool.Acquire();
    this.m_Follow = SharedPBool.Acquire();
    this.FindNextTarget = (IFindNextTarget) new GetAllEnemyFunc();
  }

  public override void OnAwake(int uid)
  {
    ITarget[] selectFirstTargetFunc = this.SelectFirstTargetFunc;
    if (selectFirstTargetFunc != null)
      selectFirstTargetFunc.SafeSetReferenceID(uid);
    this.m_ReflecCount?.SafeSetReferenceID(uid);
    this.m_Range?.SafeSetReferenceID(uid);
    this.m_ChooseTargetInNewPos?.SafeSetReferenceID(uid);
    this.m_CanReflectBack?.SafeSetReferenceID(uid);
    this.FindNextTarget?.SafeSetReferenceID(uid);
    this.m_PriorityToNotReflectTarget?.SafeSetReferenceID(uid);
    this.mXYScale?.SafeSetReferenceID(uid);
    this.mTargetAnchor?.SafeSetReferenceID(uid);
    this.mRotZ?.SafeSetReferenceID(uid);
    this.mSpeed?.SafeSetReferenceID(uid);
    this.GetSpeedMult?.SafeSetReferenceID(uid);
    this.mTime?.SafeSetReferenceID(uid);
    this.mRotateAlongCurve?.SafeSetReferenceID(uid);
    this.R_Duration?.SafeSetReferenceID(uid);
    this.DamageComponent?.SafeSetReferenceID(uid);
    if (this.EffectComponent != null)
    {
      this.EffectComponent.UID = uid;
      this.EffectComponent.OwnerExcelID = this.OwnerExcelID;
      this.EffectComponent.Type = this.Type;
      this.EffectComponent.OnAwake(uid);
    }
    this.m_Follow?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    EntityReflectProjectileComponent projectileComponent = ReferencePool.Acquire<EntityReflectProjectileComponent>();
    ITarget[] selectFirstTargetFunc = this.SelectFirstTargetFunc;
    projectileComponent.SelectFirstTargetFunc = selectFirstTargetFunc != null ? selectFirstTargetFunc.Copy() : (ITarget[]) null;
    projectileComponent.m_ReflecCount = this.m_ReflecCount?.Copy();
    projectileComponent.m_Range = this.m_Range?.Copy();
    projectileComponent.m_ChooseTargetInNewPos = this.m_ChooseTargetInNewPos?.Copy();
    projectileComponent.m_CanReflectBack = this.m_CanReflectBack?.Copy();
    projectileComponent.m_PriorityToNotReflectTarget = this.m_PriorityToNotReflectTarget?.Copy();
    projectileComponent.mTargetAnchor = this.mTargetAnchor?.Copy();
    projectileComponent.mRotZ = this.mRotZ?.Copy();
    projectileComponent.mMoveBy = this.mMoveBy;
    projectileComponent.mSpeed = this.mSpeed?.Copy();
    projectileComponent.GetSpeedMult = this.GetSpeedMult?.Copy();
    projectileComponent.mTime = this.mTime?.Copy();
    projectileComponent.mRotateAlongCurve = this.mRotateAlongCurve?.Copy();
    projectileComponent.mXYScale = this.mXYScale?.Copy();
    projectileComponent.mControlCurve = this.mControlCurve;
    projectileComponent.mSplineID = this.mSplineID;
    projectileComponent.R_Duration = this.R_Duration?.Copy();
    projectileComponent.FindNextTarget = this.FindNextTarget?.Copy();
    projectileComponent.DamageComponent = this.DamageComponent?.Copy();
    projectileComponent.EffectComponent = (CommonCreateIndependentEffectComponent) this.EffectComponent?.Copy();
    projectileComponent.m_Follow = this.m_Follow?.Copy();
    projectileComponent.m_LayerMask = this.m_LayerMask;
    projectileComponent.Camp = this.Camp;
    return (IComponent) projectileComponent;
  }

  public override void Clear()
  {
    ITarget[] selectFirstTargetFunc = this.SelectFirstTargetFunc;
    if (selectFirstTargetFunc != null)
      selectFirstTargetFunc.Release();
    SharedPFloat reflecCount = this.m_ReflecCount;
    if (reflecCount != null)
      ((IReference) reflecCount).Release();
    SharedPFloat range = this.m_Range;
    if (range != null)
      ((IReference) range).Release();
    SharedPBool chooseTargetInNewPos = this.m_ChooseTargetInNewPos;
    if (chooseTargetInNewPos != null)
      ((IReference) chooseTargetInNewPos).Release();
    SharedPBool canReflectBack = this.m_CanReflectBack;
    if (canReflectBack != null)
      ((IReference) canReflectBack).Release();
    SharedPBool notReflectTarget = this.m_PriorityToNotReflectTarget;
    if (notReflectTarget != null)
      ((IReference) notReflectTarget).Release();
    SharedPFloat mXyScale = this.mXYScale;
    if (mXyScale != null)
      ((IReference) mXyScale).Release();
    SharedPFloat mTargetAnchor = this.mTargetAnchor;
    if (mTargetAnchor != null)
      ((IReference) mTargetAnchor).Release();
    SharedPFloat mRotZ = this.mRotZ;
    if (mRotZ != null)
      ((IReference) mRotZ).Release();
    SharedPFloat mSpeed = this.mSpeed;
    if (mSpeed != null)
      ((IReference) mSpeed).Release();
    SplineMoveComponent.IGetSpeedMult getSpeedMult = this.GetSpeedMult;
    if (getSpeedMult != null)
      ((IReference) getSpeedMult).Release();
    SharedPFloat mTime = this.mTime;
    if (mTime != null)
      ((IReference) mTime).Release();
    SharedPBool rotateAlongCurve = this.mRotateAlongCurve;
    if (rotateAlongCurve != null)
      ((IReference) rotateAlongCurve).Release();
    SharedPFloat rDuration = this.R_Duration;
    if (rDuration != null)
      ((IReference) rDuration).Release();
    IFindNextTarget findNextTarget = this.FindNextTarget;
    if (findNextTarget != null)
      ((IReference) findNextTarget).Release();
    IGiveDamage damageComponent = this.DamageComponent;
    if (damageComponent != null)
      ((IReference) damageComponent).Release();
    this.EffectComponent?.Clear();
    SharedPBool follow = this.m_Follow;
    if (follow == null)
      return;
    ((IReference) follow).Release();
  }

  private int m_MaxReflectCount => this.m_ReflecCount == null ? 1 : (int) this.m_ReflecCount.Value;

  public override bool OnEnter()
  {
    this.damageHurtBeUnit = (BeUnit) null;
    this.m_ColliderSize = this.SimpleGetColliderSize();
    this.m_ReflectedCollisionCount = 0;
    this.m_ReflectedTargets = new HashSet<Transform>();
    SharedPFloat range = this.m_Range;
    this.m_SqrTargetRange = Mathf.Pow(range != null ? range.Value : 1f, 2f);
    SharedPBool canReflectBack = this.m_CanReflectBack;
    this.m_CanRepeatReflect = canReflectBack != null && canReflectBack.Value;
    if (this.SelectFirstTargetFunc == null)
    {
      this.m_Entity.SetDestroyed();
      return false;
    }
    this.m_TargetBeUnit = (BeUnit) null;
    GameObject targetGameObject = (GameObject) null;
    Vector3 positiveInfinity = Vector3.positiveInfinity;
    BeUnit originalCreator = this.m_Entity.OriginalCreator;
    for (int index = 0; index < this.SelectFirstTargetFunc.Length; ++index)
    {
      ITarget target = this.SelectFirstTargetFunc[index];
      if (target != null && target.GetTargetPos(ref this.m_TargetBeUnit, ref positiveInfinity, ref targetGameObject))
      {
        if (this.Camp == BeUnitCampRelation.None || this.m_TargetBeUnit == null || BeUnitCampUtility.CheckCampRelation(originalCreator, this.m_TargetBeUnit, this.Camp))
          break;
        break;
      }
    }
    if (this.m_TargetBeUnit == null && positiveInfinity.IsNaN())
    {
      this.m_Entity.SetDestroyed();
      return false;
    }
    if ((UnityEngine.Object) targetGameObject != (UnityEngine.Object) null)
      this.m_CurTarget = targetGameObject.transform;
    else if (this.m_TargetBeUnit != null)
      this.m_CurTarget = this.m_TargetBeUnit.beObject.GetNormalPointGameObject().transform;
    this.m_FirstStartPos = positiveInfinity;
    SplineMoveComponent.IGetSpeedMult getSpeedMult = this.GetSpeedMult;
    this.speedMulti = getSpeedMult != null ? getSpeedMult.GetSpeed(this.m_Entity.OriginalCreator) : 1f;
    double num = (double) this.CalDuration();
    this.StartMove(this.m_FirstStartPos);
    this.handle = Timing.CallContinuously((float) int.MaxValue, new Action(this.OnUpdate), MEC.Segment.Update);
    return base.OnEnter();
  }

  private float SimpleGetColliderSize()
  {
    switch (this.m_EntityObj.TriggerCollider)
    {
      case SphereCollider sphereCollider:
        return sphereCollider.radius;
      case CapsuleCollider capsuleCollider:
        return capsuleCollider.height;
      case BoxCollider boxCollider:
        return boxCollider.size.x / 2f;
      default:
        return 0.01f;
    }
  }

  public override bool OnExit()
  {
    this.m_ReflectedTargets?.Clear();
    Timing.KillCoroutines(this.handle);
    Singleton<SplineManager>.GetInstance().CloseSpline(this.UID);
    this.m_CurTarget = (Transform) null;
    return base.OnExit();
  }

  private float CalDuration()
  {
    if (this.mMoveBy == ProjectileNoPhysicsComponent.MoveBy.指定速度)
    {
      float num = (float) ((double) Vector3.Distance(this.m_FirstStartPos, this.m_EntityObj.transform.position) / ((double) this.mSpeed.Value * (double) this.speedMulti) * 1000.0);
      this.R_Duration?.SetValue(num);
      return num;
    }
    this.R_Duration?.SetValue(this.mTime.Value / this.speedMulti);
    return this.mTime.Value / this.speedMulti;
  }

  private void OnUpdate()
  {
    this.direction = !((UnityEngine.Object) this.m_CurTarget == (UnityEngine.Object) null) ? this.m_CurTarget.position - this.m_EntityObj.transform.position : this.m_FirstStartPos - this.m_EntityObj.transform.position;
    if ((double) this.direction.sqrMagnitude <= (double) this.m_ColliderSize)
    {
      if (this.m_TargetBeUnit != null)
      {
        this.damageHurtBeUnit = this.m_TargetBeUnit;
        HurtBox hurtBox = this.CreateHurtBox(this.m_CurTarget.GetComponent<HurtBox>());
        if ((UnityEngine.Object) hurtBox != (UnityEngine.Object) null && this.m_Entity != null)
        {
          this.DamageComponent?.GiveDamage(this.m_Entity, hurtBox.TryGetOwnerBeObject().beUnit, hurtBox);
          Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this.m_Entity, "OnAfterEntityReflectDamage");
        }
        this.EffectComponent?.OnEnter();
      }
      this.ReflectToNext();
    }
    if (!((UnityEngine.Object) this.m_CurTarget != (UnityEngine.Object) null))
      return;
    SharedPBool follow = this.m_Follow;
    if ((follow != null ? (follow.Value ? 1 : 0) : 0) == 0)
      return;
    this.StartMove(this.m_CurTarget.transform.position);
  }

  private HurtBox CreateHurtBox(HurtBox hurtBox1)
  {
    HurtBox hurtBox = hurtBox1;
    if ((UnityEngine.Object) hurtBox == (UnityEngine.Object) null)
    {
      BeUnit damageHurtBeUnit = this.damageHurtBeUnit;
      if (!(damageHurtBeUnit is EnemyUnit enemyUnit))
      {
        if (damageHurtBeUnit is InteractiveUnit interactiveUnit)
          hurtBox = interactiveUnit.GetAttachPoint(TPSData.PointType.chest)?.BeHitBox;
        else if ((UnityEngine.Object) this.damageHurtBeUnit.beObject != (UnityEngine.Object) null)
        {
          GameObject pointGameObject = this.damageHurtBeUnit.beObject.GetPointGameObject(TPSData.PointType.chest);
          if ((UnityEngine.Object) pointGameObject != (UnityEngine.Object) null)
          {
            BeObject beObject = pointGameObject.TryGetBeObject();
            if ((bool) (UnityEngine.Object) beObject)
              hurtBox = beObject.HurtBox;
          }
        }
      }
      else
        hurtBox = enemyUnit.GetAttachPoint(TPSData.PointType.chest)?.BeHitBox;
    }
    if ((UnityEngine.Object) hurtBox == (UnityEngine.Object) null && (UnityEngine.Object) this.damageHurtBeUnit.beObject != (UnityEngine.Object) null)
      hurtBox = this.damageHurtBeUnit.beObject.HurtBox;
    if ((UnityEngine.Object) hurtBox == (UnityEngine.Object) null)
      return (HurtBox) null;
    hurtBox.hitPoint = hurtBox.GetPosition();
    hurtBox.hitNormal = -this.direction.normalized;
    hurtBox.hurtDis = this.direction.magnitude;
    return hurtBox;
  }

  private void ReflectToNext()
  {
    if ((UnityEngine.Object) this.m_CurTarget != (UnityEngine.Object) null)
    {
      this.m_ReflectedTargets.Add(this.m_CurTarget);
      ++this.m_ReflectedCollisionCount;
    }
    if (this.m_ReflectedCollisionCount >= this.m_MaxReflectCount)
    {
      this.ReflectComplete();
    }
    else
    {
      this.m_CurTarget = this.ReflectFindNextTarget();
      if ((UnityEngine.Object) this.m_CurTarget == (UnityEngine.Object) null)
      {
        this.ReflectComplete();
      }
      else
      {
        BeObject componentInParent = this.m_CurTarget.GetComponentInParent<BeObject>();
        if ((UnityEngine.Object) componentInParent == (UnityEngine.Object) null)
        {
          this.ReflectComplete();
        }
        else
        {
          this.m_TargetBeUnit = componentInParent.beUnit;
          if (this.m_TargetBeUnit == null)
            this.ReflectComplete();
          else
            this.StartMove(this.m_CurTarget.transform.position);
        }
      }
    }
  }

  private void StartMove(Vector3 targetPos)
  {
    Singleton<SplineManager>.GetInstance().CloseSplineImmediate(this.UID);
    SplineManager instance = Singleton<SplineManager>.GetInstance();
    SplineCreateData splineCreateData = new SplineCreateData();
    splineCreateData.uid = this.UID;
    splineCreateData.splineID = this.mSplineID;
    splineCreateData.targetPosition = targetPos;
    splineCreateData.rotationZAxis = this.mRotZ.Value;
    splineCreateData.targetAnchorRatio = this.mTargetAnchor.Value;
    splineCreateData.splineLevelIndex = Mathf.RoundToInt(this.mXYScale.Value * 100f);
    splineCreateData.moveMode = this.mMoveBy == ProjectileNoPhysicsComponent.MoveBy.指定速度 ? SplineMoveMode.BySpeed : SplineMoveMode.ByTime;
    splineCreateData.moveSpeed = this.mSpeed.Value * this.speedMulti;
    splineCreateData.finishTime = this.mTime.Value / 1000f / this.speedMulti;
    ref SplineCreateData local = ref splineCreateData;
    SharedPBool rotateAlongCurve = this.mRotateAlongCurve;
    int num = (rotateAlongCurve != null ? (rotateAlongCurve.Value ? 1 : 0) : 0) != 0 ? 1 : 0;
    local.followRotation = (byte) num;
    splineCreateData.splineClosed = (byte) 0;
    splineCreateData.sliding = (byte) 0;
    splineCreateData.forwardSliding = (byte) 0;
    splineCreateData.LayerMask = (LayerMask) this.m_LayerMask.value;
    splineCreateData.ignoreHitPos = (byte) 1;
    SplineCreateData createData = splineCreateData;
    Transform transform = this.m_EntityObj.transform;
    AnimationCurve mControlCurve = this.mControlCurve;
    instance.CreateSpline(createData, transform, mControlCurve);
  }

  private void ReflectComplete()
  {
    this.damageHurtBeUnit = (BeUnit) null;
    Timing.KillCoroutines(this.handle);
    this.m_Entity.SetDestroyed();
    this.m_ReflectedTargets.Clear();
  }

  private Transform ReflectFindNextTarget()
  {
    if (this.FindNextTarget == null)
      return (Transform) null;
    Vector3 vector3 = this.m_ChooseTargetInNewPos != null ? (this.m_ChooseTargetInNewPos.Value ? this.m_EntityObj.transform.position : this.m_FirstStartPos) : this.m_FirstStartPos;
    float num = float.MaxValue;
    Transform nextTarget = (Transform) null;
    SharedPBool notReflectTarget = this.m_PriorityToNotReflectTarget;
    bool flag1 = notReflectTarget != null && notReflectTarget.Value;
    bool flag2 = true;
    foreach (Transform transform in this.FindNextTarget.GetNextTarget(this.m_Entity.OriginalCreator, this.Camp))
    {
      flag2 = false;
      if ((!((UnityEngine.Object) this.m_CurTarget != (UnityEngine.Object) null) || !((UnityEngine.Object) transform == (UnityEngine.Object) this.m_CurTarget)) && (this.m_CanRepeatReflect || !this.m_ReflectedTargets.Contains(transform)))
      {
        float sqrMagnitude = (transform.position - vector3).sqrMagnitude;
        if ((double) sqrMagnitude < (double) this.m_SqrTargetRange)
        {
          if (!(bool) (UnityEngine.Object) nextTarget)
            nextTarget = transform;
          if (flag1)
          {
            if (!this.m_ReflectedTargets.Contains(transform) && (double) sqrMagnitude < (double) num)
            {
              num = sqrMagnitude;
              nextTarget = transform;
            }
          }
          else
            break;
        }
      }
    }
    if (flag2)
      this.m_Entity.SetDestroyed();
    return nextTarget;
  }
}

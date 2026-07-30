// Decompiled with JetBrains decompiler
// Type: EntityReflectPhysicsComponentComponent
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
public class EntityReflectPhysicsComponentComponent : EntityComponentBase
{
  public ITarget[] SelectFirstTargetFunc;
  public SharedPFloat m_ReflectCount;
  public SharedPFloat m_Range;
  public SharedPBool m_ChooseTargetInNewPos;
  public SharedPBool m_CanReflectBack;
  public SharedPBool m_PriorityToNotReflectTarget;
  public BeUnitCampRelation Camp;
  public IFindNextTarget FindNextTarget;
  public SharedPVector3 TargetPosition;
  public SharedPFloat Angle;
  public SharedPFloat Gravity;
  public SharedPBool IsReflect;
  public SharedPFloat BaseSpeedMult;
  public SharedPFloat ReflectDamp;
  public MyLayerMask ReflectLayer;
  public SharedPFloat Speed;
  public SharedPBool FixedSpeed;
  public SharedPBool FireIgnoreGravity;
  public SharedPBool UseWindForce;
  public SharedPFloat BaseSpeed;
  public SharedPFloat StopVelocity;
  public ProjectileNoPhysicsComponent.LookAt ParabolaLookAt;
  public SharedPFloat R_Time;
  public IGiveDamage DamageComponent;
  public CommonCreateIndependentEffectComponent EffectComponent;
  private Vector3 m_FirstStartPos;
  private BeUnit m_TargetBeUnit;
  private Transform m_CurTarget;
  private bool m_CanRepeatReflect;
  private float m_TargetRange;
  private float m_ColliderSize;
  private float speedMulti;
  private Vector3 direction = Vector3.zero;
  private BeUnit damageHurtBeUnit;
  private int m_ReflectedCollisionCount;
  private float m_SqrTargetRange;
  private HashSet<Transform> m_ReflectedTargets;
  private CoroutineHandle handle;
  private bool m_IsUsingParabola;

  public override void EditorInit()
  {
    this.SelectFirstTargetFunc = new ITarget[0];
    this.m_ReflectCount = SharedPFloat.Acquire();
    this.m_Range = SharedPFloat.Acquire();
    this.m_ChooseTargetInNewPos = SharedPBool.Acquire();
    this.m_CanReflectBack = SharedPBool.Acquire();
    this.m_PriorityToNotReflectTarget = SharedPBool.Acquire();
    this.FindNextTarget = (IFindNextTarget) new GetAllEnemyFunc();
    this.TargetPosition = SharedPVector3.Acquire();
    this.Angle = SharedPFloat.Acquire();
    this.Gravity = SharedPFloat.Acquire();
    this.R_Time = SharedPFloat.Acquire();
    this.IsReflect = SharedPBool.Acquire();
    this.BaseSpeedMult = SharedPFloat.Acquire();
    this.ReflectDamp = SharedPFloat.Acquire();
    this.Speed = SharedPFloat.Acquire();
    this.FixedSpeed = SharedPBool.Acquire();
    this.FireIgnoreGravity = SharedPBool.Acquire();
    this.UseWindForce = SharedPBool.Acquire();
    this.BaseSpeed = SharedPFloat.Acquire();
    this.StopVelocity = SharedPFloat.Acquire();
  }

  public override void OnAwake(int uid)
  {
    ITarget[] selectFirstTargetFunc = this.SelectFirstTargetFunc;
    if (selectFirstTargetFunc != null)
      selectFirstTargetFunc.SafeSetReferenceID(uid);
    this.m_ReflectCount?.SafeSetReferenceID(uid);
    this.m_Range?.SafeSetReferenceID(uid);
    this.m_ChooseTargetInNewPos?.SafeSetReferenceID(uid);
    this.m_CanReflectBack?.SafeSetReferenceID(uid);
    this.m_PriorityToNotReflectTarget?.SafeSetReferenceID(uid);
    this.FindNextTarget?.SafeSetReferenceID(uid);
    this.TargetPosition?.SafeSetReferenceID(uid);
    this.Angle?.SafeSetReferenceID(uid);
    this.Gravity?.SafeSetReferenceID(uid);
    this.R_Time?.SafeSetReferenceID(uid);
    this.IsReflect?.SafeSetReferenceID(uid);
    this.BaseSpeedMult?.SafeSetReferenceID(uid);
    this.ReflectDamp?.SafeSetReferenceID(uid);
    this.Speed?.SafeSetReferenceID(uid);
    this.FixedSpeed?.SafeSetReferenceID(uid);
    this.FireIgnoreGravity?.SafeSetReferenceID(uid);
    this.UseWindForce?.SafeSetReferenceID(uid);
    this.BaseSpeed?.SafeSetReferenceID(uid);
    this.StopVelocity?.SafeSetReferenceID(uid);
    this.DamageComponent?.SafeSetReferenceID(uid);
    if (this.EffectComponent == null)
      return;
    this.EffectComponent.UID = uid;
    this.EffectComponent.OwnerExcelID = this.OwnerExcelID;
    this.EffectComponent.Type = this.Type;
    this.EffectComponent.OnAwake(uid);
  }

  public override IComponent Copy()
  {
    EntityReflectPhysicsComponentComponent componentComponent = ReferencePool.Acquire<EntityReflectPhysicsComponentComponent>();
    ITarget[] selectFirstTargetFunc = this.SelectFirstTargetFunc;
    componentComponent.SelectFirstTargetFunc = selectFirstTargetFunc != null ? selectFirstTargetFunc.Copy() : (ITarget[]) null;
    componentComponent.m_ReflectCount = this.m_ReflectCount?.Copy();
    componentComponent.m_Range = this.m_Range?.Copy();
    componentComponent.m_ChooseTargetInNewPos = this.m_ChooseTargetInNewPos?.Copy();
    componentComponent.m_CanReflectBack = this.m_CanReflectBack?.Copy();
    componentComponent.m_PriorityToNotReflectTarget = this.m_PriorityToNotReflectTarget?.Copy();
    componentComponent.FindNextTarget = this.FindNextTarget?.Copy();
    componentComponent.Camp = this.Camp;
    componentComponent.TargetPosition = this.TargetPosition?.Copy();
    componentComponent.Angle = this.Angle?.Copy();
    componentComponent.Gravity = this.Gravity?.Copy();
    componentComponent.R_Time = this.R_Time?.Copy();
    componentComponent.IsReflect = this.IsReflect?.Copy();
    componentComponent.BaseSpeedMult = this.BaseSpeedMult?.Copy();
    componentComponent.ReflectDamp = this.ReflectDamp?.Copy();
    componentComponent.ReflectLayer = this.ReflectLayer;
    componentComponent.Speed = this.Speed?.Copy();
    componentComponent.FixedSpeed = this.FixedSpeed?.Copy();
    componentComponent.FireIgnoreGravity = this.FireIgnoreGravity?.Copy();
    componentComponent.UseWindForce = this.UseWindForce?.Copy();
    componentComponent.BaseSpeed = this.BaseSpeed?.Copy();
    componentComponent.StopVelocity = this.StopVelocity?.Copy();
    componentComponent.ParabolaLookAt = this.ParabolaLookAt;
    componentComponent.DamageComponent = this.DamageComponent?.Copy();
    componentComponent.EffectComponent = (CommonCreateIndependentEffectComponent) this.EffectComponent?.Copy();
    return (IComponent) componentComponent;
  }

  public override void Clear()
  {
    ITarget[] selectFirstTargetFunc = this.SelectFirstTargetFunc;
    if (selectFirstTargetFunc != null)
      selectFirstTargetFunc.Release();
    SharedPFloat reflectCount = this.m_ReflectCount;
    if (reflectCount != null)
      ((IReference) reflectCount).Release();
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
    IFindNextTarget findNextTarget = this.FindNextTarget;
    if (findNextTarget != null)
      ((IReference) findNextTarget).Release();
    SharedPVector3 targetPosition = this.TargetPosition;
    if (targetPosition != null)
      ((IReference) targetPosition).Release();
    SharedPFloat angle = this.Angle;
    if (angle != null)
      ((IReference) angle).Release();
    SharedPFloat gravity = this.Gravity;
    if (gravity != null)
      ((IReference) gravity).Release();
    SharedPFloat rTime = this.R_Time;
    if (rTime != null)
      ((IReference) rTime).Release();
    SharedPBool isReflect = this.IsReflect;
    if (isReflect != null)
      ((IReference) isReflect).Release();
    SharedPFloat baseSpeedMult = this.BaseSpeedMult;
    if (baseSpeedMult != null)
      ((IReference) baseSpeedMult).Release();
    SharedPFloat reflectDamp = this.ReflectDamp;
    if (reflectDamp != null)
      ((IReference) reflectDamp).Release();
    SharedPFloat speed = this.Speed;
    if (speed != null)
      ((IReference) speed).Release();
    SharedPBool fixedSpeed = this.FixedSpeed;
    if (fixedSpeed != null)
      ((IReference) fixedSpeed).Release();
    SharedPBool fireIgnoreGravity = this.FireIgnoreGravity;
    if (fireIgnoreGravity != null)
      ((IReference) fireIgnoreGravity).Release();
    SharedPBool useWindForce = this.UseWindForce;
    if (useWindForce != null)
      ((IReference) useWindForce).Release();
    SharedPFloat baseSpeed = this.BaseSpeed;
    if (baseSpeed != null)
      ((IReference) baseSpeed).Release();
    SharedPFloat stopVelocity = this.StopVelocity;
    if (stopVelocity != null)
      ((IReference) stopVelocity).Release();
    IGiveDamage damageComponent = this.DamageComponent;
    if (damageComponent != null)
      ((IReference) damageComponent).Release();
    this.EffectComponent?.Clear();
  }

  private int m_MaxReflectCount
  {
    get => this.m_ReflectCount == null ? 1 : (int) this.m_ReflectCount.Value;
  }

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
    if (!this.FindFirstTarget())
    {
      this.m_Entity.SetDestroyed();
      return false;
    }
    this.speedMulti = 1f;
    this.StartParabolaToTarget();
    this.handle = Timing.CallContinuously((float) int.MaxValue, new Action(this.OnUpdate), MEC.Segment.Update);
    return base.OnEnter();
  }

  public override bool OnExit()
  {
    this.m_ReflectedTargets?.Clear();
    Timing.KillCoroutines(this.handle);
    Singleton<ParabolaManager>.GetInstance().CloseParabola(this.UID);
    this.m_CurTarget = (Transform) null;
    return base.OnExit();
  }

  private bool FindFirstTarget()
  {
    if (this.SelectFirstTargetFunc == null)
      return false;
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
      return false;
    if ((UnityEngine.Object) targetGameObject != (UnityEngine.Object) null)
      this.m_CurTarget = targetGameObject.transform;
    else if (this.m_TargetBeUnit != null)
      this.m_CurTarget = this.m_TargetBeUnit.beObject.GetNormalPointGameObject().transform;
    this.m_FirstStartPos = positiveInfinity;
    return true;
  }

  private Transform ReflectFindNextTarget()
  {
    if (this.FindNextTarget == null)
      return (Transform) null;
    BeUnit originalCreator = this.m_Entity.OriginalCreator;
    Vector3 position = this.m_EntityObj.transform.position;
    Transform nextTarget = (Transform) null;
    float num1 = float.MaxValue;
    bool flag1 = false;
    foreach (Transform transform in this.FindNextTarget.GetNextTarget(this.m_Entity.OriginalCreator, this.Camp))
    {
      if (!((UnityEngine.Object) transform == (UnityEngine.Object) null))
      {
        bool flag2 = this.m_ReflectedTargets.Contains(transform.transform);
        if (!(!this.m_CanRepeatReflect & flag2))
        {
          if (this.Camp != BeUnitCampRelation.None)
          {
            BeUnit beUnit = transform.gameObject.TryGetBeUnit();
            if (beUnit != null && !BeUnitCampUtility.CheckCampRelation(originalCreator, beUnit, this.Camp))
              continue;
          }
          float num2 = Vector3.Distance(position, transform.transform.position);
          SharedPBool notReflectTarget = this.m_PriorityToNotReflectTarget;
          if ((notReflectTarget != null ? (notReflectTarget.Value ? 1 : 0) : 1) != 0)
          {
            if (!flag2 && !flag1)
            {
              flag1 = true;
              nextTarget = transform.transform;
              num1 = num2;
            }
            else if (!flag2 & flag1 && (double) num2 < (double) num1)
            {
              nextTarget = transform.transform;
              num1 = num2;
            }
            else if (flag2 && !flag1 && (double) num2 < (double) num1)
            {
              nextTarget = transform.transform;
              num1 = num2;
            }
          }
          else if ((double) num2 < (double) num1)
          {
            nextTarget = transform.transform;
            num1 = num2;
          }
        }
      }
    }
    return nextTarget;
  }

  private void StartParabolaToTarget()
  {
    if ((UnityEngine.Object) this.m_CurTarget == (UnityEngine.Object) null)
      return;
    Vector3 position1 = this.m_CurTarget.position;
    SharedPFloat angle = this.Angle;
    float num1 = this.AngleInputValidate(angle != null ? angle.Value : 45f);
    Transform transform1 = this.m_EntityObj.transform;
    SharedPBool isReflect = this.IsReflect;
    bool flag1 = isReflect != null && isReflect.Value;
    SharedPFloat baseSpeedMult = this.BaseSpeedMult;
    float num2 = baseSpeedMult != null ? baseSpeedMult.Value : 1f;
    SharedPFloat reflectDamp = this.ReflectDamp;
    float num3 = reflectDamp != null ? reflectDamp.Value : 0.6f;
    bool flag2 = this.Speed != null;
    SharedPBool fireIgnoreGravity = this.FireIgnoreGravity;
    bool flag3 = fireIgnoreGravity != null && fireIgnoreGravity.Value;
    SharedPBool fixedSpeed = this.FixedSpeed;
    bool flag4 = fixedSpeed != null && fixedSpeed.Value;
    SharedPFloat speed = this.Speed;
    float num4 = speed != null ? speed.Value : 0.0f;
    float colliderSize = this.SimpleGetColliderSize();
    Vector3 windDir;
    bool flag5 = this.UseWind(out windDir);
    ParabolaManager instance = Singleton<ParabolaManager>.GetInstance();
    ParabolaCreateData parabolaCreateData = new ParabolaCreateData();
    parabolaCreateData.uid = this.UID;
    parabolaCreateData.startPosition = transform1.position;
    parabolaCreateData.endPosition = position1;
    parabolaCreateData.initialAngle = num1;
    ref ParabolaCreateData local1 = ref parabolaCreateData;
    SharedPFloat gravity1 = this.Gravity;
    double num5 = gravity1 != null ? (double) gravity1.Value : 9.8000001907348633;
    local1.gravity = (float) num5;
    parabolaCreateData.speedMulti = this.speedMulti;
    parabolaCreateData.lookAtMoveDir = this.ParabolaLookAt == ProjectileNoPhysicsComponent.LookAt.朝向运动方向 ? (byte) 1 : (byte) 0;
    parabolaCreateData.IsReflect = flag1 ? (byte) 1 : (byte) 0;
    parabolaCreateData.BaseSpeedMult = num2;
    parabolaCreateData.ReflectDamp = num3;
    parabolaCreateData.SetStartVelocity = flag2 ? (byte) 1 : (byte) 0;
    parabolaCreateData.FixedSpeed = flag4 ? (byte) 1 : (byte) 0;
    parabolaCreateData.StartVelocity = num4;
    parabolaCreateData.impactLayers = this.ReflectLayer.value;
    parabolaCreateData.fireIgnoreGravity = flag3 ? (byte) 1 : (byte) 0;
    parabolaCreateData.radius = colliderSize;
    ref ParabolaCreateData local2 = ref parabolaCreateData;
    SharedPFloat stopVelocity = this.StopVelocity;
    double num6 = stopVelocity != null ? (double) stopVelocity.Value : 0.0;
    local2.stopVelocity = (float) num6;
    parabolaCreateData.windDirection = windDir;
    parabolaCreateData.applyWind = flag5 ? (byte) 1 : (byte) 0;
    ref ParabolaCreateData local3 = ref parabolaCreateData;
    SharedPFloat baseSpeed1 = this.BaseSpeed;
    double num7 = baseSpeed1 != null ? (double) baseSpeed1.Value : 0.0;
    local3.baseSpeed = (float) num7;
    ParabolaCreateData createData = parabolaCreateData;
    Transform transform2 = transform1;
    instance.CreateParabola(createData, transform2);
    Vector3 vector3_1;
    if (this.BaseSpeed != null)
    {
      Vector3 position2 = transform1.position;
      Vector3 endPosition = position1;
      double initialAngle = (double) num1;
      SharedPFloat gravity2 = this.Gravity;
      double gravity3 = gravity2 != null ? (double) gravity2.Value : 9.8000001907348633;
      double baseSpeed2 = (double) this.BaseSpeed.Value;
      vector3_1 = Parabola.JobSafe_ParabolaVelocityCalc(position2, endPosition, (float) initialAngle, (float) gravity3, (float) baseSpeed2);
    }
    else
    {
      Vector3 position3 = transform1.position;
      Vector3 endPosition = position1;
      double initialAngle = (double) num1;
      SharedPFloat gravity4 = this.Gravity;
      double gravity5 = gravity4 != null ? (double) gravity4.Value : 9.8000001907348633;
      vector3_1 = Parabola.JobSafe_ParabolaVelocityCalc(position3, endPosition, (float) initialAngle, (float) gravity5);
    }
    Vector3 vector3_2 = vector3_1;
    this.R_Time?.SetValue((position1.x - transform1.position.x) / vector3_2.x * 1000f);
    this.m_IsUsingParabola = true;
  }

  private float AngleInputValidate(float angle) => Mathf.Clamp(angle, 5f, 85f);

  private bool UseWind(out Vector3 windDir)
  {
    windDir = Vector3.zero;
    SharedPBool useWindForce = this.UseWindForce;
    return useWindForce != null && useWindForce.Value;
  }

  private void OnUpdate()
  {
    this.direction = !((UnityEngine.Object) this.m_CurTarget == (UnityEngine.Object) null) ? this.m_CurTarget.position - this.m_EntityObj.transform.position : this.m_FirstStartPos - this.m_EntityObj.transform.position;
    if ((double) this.direction.sqrMagnitude > (double) this.m_ColliderSize * (double) this.m_ColliderSize)
      return;
    this.OnReachTarget();
  }

  private void OnReachTarget()
  {
    if (this.m_TargetBeUnit != null)
    {
      this.damageHurtBeUnit = this.m_TargetBeUnit;
      HurtBox hurtBox = this.CreateHurtBox();
      if ((UnityEngine.Object) hurtBox != (UnityEngine.Object) null && this.m_Entity != null)
      {
        this.DamageComponent?.GiveDamage(this.m_Entity, this.damageHurtBeUnit, hurtBox);
        Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this.m_Entity, "OnAfterEntityReflectDamage");
      }
      this.EffectComponent?.OnEnter();
    }
    this.ReflectToNext();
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
        this.m_TargetBeUnit = this.m_CurTarget.gameObject.TryGetBeUnit();
        Singleton<ParabolaManager>.GetInstance().CloseSplineImmediate(this.UID);
        this.StartParabolaToTarget();
      }
    }
  }

  private void ReflectComplete()
  {
    this.damageHurtBeUnit = (BeUnit) null;
    Timing.KillCoroutines(this.handle);
    Singleton<ParabolaManager>.GetInstance().CloseParabola(this.UID);
    this.m_Entity.SetDestroyed();
    this.m_ReflectedTargets.Clear();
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

  private HurtBox CreateHurtBox()
  {
    HurtBox hurtBox = (HurtBox) null;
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
    if ((UnityEngine.Object) hurtBox == (UnityEngine.Object) null && (UnityEngine.Object) this.damageHurtBeUnit.beObject != (UnityEngine.Object) null)
      hurtBox = this.damageHurtBeUnit.beObject.HurtBox;
    if ((UnityEngine.Object) hurtBox == (UnityEngine.Object) null)
      return (HurtBox) null;
    hurtBox.hitPoint = hurtBox.GetPosition();
    hurtBox.hitNormal = -this.direction.normalized;
    hurtBox.hurtDis = this.direction.magnitude;
    return hurtBox;
  }
}

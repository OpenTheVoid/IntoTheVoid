// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.RotateTowards
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using Pathfinding;
using TPS.RunTime;
using TPS.Utility;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("Rotates towards the specified rotation. The rotation can either be specified by a transform or rotation. If the transform is used then the rotation will not be used.")]
[TaskCategory("Movement")]
[HelpURL("https://www.opsive.com/support/documentation/behavior-designer-movement-pack/")]
[TaskIcon("Assets/Behavior Designer Movement/Editor/Icons/{SkinColor}RotateTowardsIcon.png")]
public class RotateTowards : Action
{
  [Tooltip("The agent is done rotating when the angle is less than this value")]
  [Header("旋转到达目标误差范围，小于此范围则返回成功")]
  public SharedFloat rotationEpsilon = (SharedFloat) 0.5f;
  [Tooltip("The maximum number of angles the agent can rotate in a single tick")]
  [Header("每秒最大旋转量")]
  public SharedFloat maxLookAtRotationDelta = (SharedFloat) 1f;
  [Header("开始时检测角度，小于此角度直接返回成功")]
  public SharedFloat beginCheckRot = (SharedFloat) 10f;
  [Tooltip("Should the rotation only affect the Y axis?")]
  public SharedBool onlyY = (SharedBool) true;
  [Tooltip("The GameObject that the agent is rotating towards")]
  public SharedGameObject target;
  [Tooltip("If target is null then use the target rotation")]
  public SharedVector3 targetRotation;
  [Header("转向目标点")]
  public SharedVector3 targetPosition;
  [Tooltip("是否targetRotation作为优先选择")]
  public SharedBool prioritySelTargetRotation = (SharedBool) false;
  [Tooltip("旋转播放动画")]
  public SharedBool animatorLeftOrRight = (SharedBool) true;
  [Header("动画速度是否动态变化")]
  public SharedBool ifchangeRotSpeed = (SharedBool) false;
  protected EnemyAnimatorMonitor _animMonitor;
  protected float turningDirection;
  protected IAstarAI agent;
  protected bool shouldEndOnStart;

  public float Deltatime
  {
    get
    {
      float deltaTime = Time.deltaTime;
      float? timeScale = this.AIBeObject?.beUnit?.TimeScale;
      return (timeScale.HasValue ? new float?(deltaTime * timeScale ?? default) : new float?()) ?? 1f;
    }
  }

  public override void OnStart()
  {
    this.agent = this.gameObject.GetComponent<IAstarAI>();
    this.shouldEndOnStart = false;
    this._animMonitor = this.gameObject.GetComponent<EnemyAnimatorMonitor>();
    if (!(bool) (Object) this._animMonitor)
    {
      LogManager.LogError($"怪物={this.Owner.gameObject.name} 缺少EnemyAnimatorMonitor组件");
    }
    else
    {
      if ((double) this.beginCheckRot.Value >= (double) this.rotationEpsilon.Value && (double) Quaternion.Angle(this.transform.rotation, this.Target()) < (double) this.beginCheckRot.Value)
        this.shouldEndOnStart = true;
      if (this.ifchangeRotSpeed.Value)
      {
        SharedBool animatorLeftOrRight = this.animatorLeftOrRight;
        if ((animatorLeftOrRight != null ? (animatorLeftOrRight.Value ? 1 : 0) : 1) != 0)
          this.UpdateRotSpeed(true);
      }
      if (!(bool) (Object) this.target.Value && (this.targetPosition == null || this.targetPosition.Value == Vector3.zero))
        this.target.Value = Singleton<GameGlobalManager>.instance.Character.gameObject;
      this.DealWithRotation();
    }
  }

  public override TaskStatus OnUpdate()
  {
    if (this.shouldEndOnStart)
      return TaskStatus.Success;
    if (this.agent != null)
      this.agent.canMove = false;
    Quaternion quaternion = this.DealWithRotation();
    if ((double) Quaternion.Angle(this.transform.rotation, quaternion) < (double) this.rotationEpsilon.Value)
      return TaskStatus.Success;
    this.transform.rotation = Quaternion.RotateTowards(this.transform.rotation, quaternion, this.maxLookAtRotationDelta.Value * this.Deltatime);
    return TaskStatus.Running;
  }

  private Quaternion DealWithRotation()
  {
    Quaternion quaternion = this.Target();
    this.turningDirection = MathUtility.LeftRightDir(this.transform.forward, quaternion * Vector3.forward, Vector3.up);
    if (!(bool) (Object) this._animMonitor)
      return quaternion;
    bool rightTurn = (double) this.turningDirection > 0.0;
    SharedBool animatorLeftOrRight = this.animatorLeftOrRight;
    if ((animatorLeftOrRight != null ? (animatorLeftOrRight.Value ? 1 : 0) : 1) != 0)
    {
      this._animMonitor.SetRightTurn(rightTurn);
      this._animMonitor.SetLeftTurn(!rightTurn);
    }
    return quaternion;
  }

  private void UpdateRotSpeed(bool result)
  {
    if (!result)
    {
      this._animMonitor.SetRotSpeedMult(1f);
    }
    else
    {
      float num = Quaternion.Angle(this.transform.rotation, this.Target());
      float SpeedMult = 1f;
      if ((double) num > 0.0)
        SpeedMult = 0.85f * this.maxLookAtRotationDelta.Value / num;
      this._animMonitor.SetRotSpeedMult(SpeedMult);
    }
  }

  private Quaternion Target()
  {
    if (this.prioritySelTargetRotation.Value && this.targetRotation != null)
      return Quaternion.Euler(this.targetRotation.Value);
    if (this.target == null || !(bool) (Object) this.target.Value)
      return this.targetPosition != null && this.targetPosition.Value != Vector3.zero ? Quaternion.LookRotation(this.targetPosition.Value) : this.transform.rotation;
    Vector3 forward = this.target.Value.transform.position - this.transform.position;
    if (this.onlyY.Value)
      forward.y = 0.0f;
    return Quaternion.LookRotation(forward);
  }

  public override void OnEnd()
  {
    if (!(bool) (Object) this._animMonitor)
      return;
    SharedBool animatorLeftOrRight = this.animatorLeftOrRight;
    if ((animatorLeftOrRight != null ? (animatorLeftOrRight.Value ? 1 : 0) : 1) != 0)
    {
      if ((double) this.turningDirection > 0.0)
        this._animMonitor.SetRightTurn(false);
      else
        this._animMonitor.SetLeftTurn(false);
    }
    this.UpdateRotSpeed(false);
  }

  public override void OnReset()
  {
    base.OnReset();
    this._animMonitor = (EnemyAnimatorMonitor) null;
    this.turningDirection = 0.0f;
    this.agent = (IAstarAI) null;
    this.shouldEndOnStart = false;
  }
}

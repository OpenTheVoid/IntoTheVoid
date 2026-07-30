// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Movement.AstarPathfindingProject.SelfPatrol
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BehaviorDesigner.Runtime.Data;
using Opsive.UltimateCharacterController.Character;
using Pathfinding;
using System;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Movement.AstarPathfindingProject;

[TaskDescription("Patrol around the specified waypoints using A* Pathfinding Project.")]
[TaskCategory("A* Movement")]
[TaskIcon("Assets/Behavior Designer Movement/Editor/Icons/{SkinColor}PatrolIcon.png")]
public class SelfPatrol : IAstarAIMovement
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("每次抵达时停留时间")]
  public SharedFloat waypointPauseDuration = (SharedFloat) 0.0f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("速度配置类型")]
  public SpeedType speedType;
  [Header("动画过度时间")]
  public SharedFloat dampingTime = (SharedFloat) 0.2f;
  private int m_WaypointIndex;
  private float m_WaypointReachedTime;
  private bool Sequence;
  private Vector3[] m_WaypointGroup;
  private BeAIUnit m_BeUnit;
  private AnimatorMonitor animMonitor;
  private Vector3 spawnerPosition;

  public override void OnAwake()
  {
    base.OnAwake();
    this.m_BeUnit = this.gameObject.GetComponent<BeAIObject>()?.beUnit;
    this.animMonitor = this.gameObject.GetComponent<AnimatorMonitor>();
  }

  public override void OnStart()
  {
    if (!(this.m_BeUnit is EnemyUnit))
    {
      LogManager.LogError($"{this.m_BeUnit.beObject.gameObject} 不是怪物单位，无法使用巡逻组件");
    }
    else
    {
      BehaviorData.SetSpeed((BeUnit) this.m_BeUnit, this.speedType, ref this.speed);
      int partolType = (int) this.m_BeUnit.beObject.partolType;
      double randomPatrolRange = (double) this.m_BeUnit.beObject.randomPatrolRange;
      this.m_WaypointGroup = this.m_BeUnit.beObject.patrolPointGroup;
      this.Sequence = true;
      this.m_WaypointIndex = 0;
      this.m_WaypointReachedTime = -this.waypointPauseDuration.Value;
      ((AIBase) this.agent).enableRotation = true;
      this.SetDestination(this.SetNextTargetPoint());
      base.OnStart();
    }
  }

  private Vector3 GetPosInCircle(Vector3 startPos, float radius)
  {
    int num1 = 10;
    Vector3 posInCircle = startPos;
    for (int index = 0; index < num1; ++index)
    {
      float f = 6.28318548f * UnityEngine.Random.Range(0.0f, 1f);
      float num2 = radius * Mathf.Cos(f);
      float num3 = radius * Mathf.Sin(f);
      Vector3 targetPos = new Vector3(startPos.x + num2, startPos.y, startPos.z + num3);
      bool flag = this.m_BeUnit.HasFlag(AIFlag.CanFly);
      Vector3 finalPos;
      bool beInterrupt;
      if (this.agent.GetAstarReachablePos(targetPos, startPos, flag, flag, out finalPos, out beInterrupt))
      {
        posInCircle = finalPos;
        if (!beInterrupt)
          break;
      }
    }
    return posInCircle;
  }

  public override TaskStatus OnUpdate()
  {
    if (this.m_BeUnit.beObject.partolType == PatrolType.NoPatrol)
      return TaskStatus.Running;
    if ((this.m_BeUnit.beObject.partolType == PatrolType.PointGroupCirclePatrol || this.m_BeUnit.beObject.partolType == PatrolType.PointGroupTurnBackPatrol) && this.m_BeUnit.beObject.patrolPointGroup == null)
      return TaskStatus.Failure;
    if (this.HasArrived())
    {
      if ((double) Math.Abs(this.m_WaypointReachedTime - -this.waypointPauseDuration.Value) < 0.0099999997764825821)
        this.m_WaypointReachedTime = Time.time;
      if ((double) this.m_WaypointReachedTime + (double) this.waypointPauseDuration.Value <= (double) Time.time)
      {
        if (this.m_BeUnit.beObject.partolType == PatrolType.RandomPatrol || this.m_BeUnit.beObject.partolType == PatrolType.NoPatrol)
          this.SetDestination(this.SetNextTargetPoint());
        else if (this.m_BeUnit.beObject.partolType == PatrolType.PointGroupCirclePatrol)
        {
          this.m_WaypointIndex = (this.m_WaypointIndex + 1) % this.m_WaypointGroup.Length;
          this.SetDestination(this.SetNextTargetPoint());
        }
        else if (this.m_BeUnit.beObject.partolType == PatrolType.PointGroupTurnBackPatrol)
        {
          if (this.Sequence && this.m_WaypointIndex + 1 < this.m_WaypointGroup.Length)
            ++this.m_WaypointIndex;
          else if (this.m_WaypointIndex + 1 == this.m_WaypointGroup.Length)
          {
            this.Sequence = false;
            --this.m_WaypointIndex;
          }
          else if (!this.Sequence && this.m_WaypointIndex > 0)
            --this.m_WaypointIndex;
          else if (this.m_WaypointIndex == 0)
            ++this.m_WaypointIndex;
          this.SetDestination(this.SetNextTargetPoint());
        }
        this.m_WaypointReachedTime = -this.waypointPauseDuration.Value;
      }
    }
    this.SetMoveState();
    return TaskStatus.Running;
  }

  private void SetMoveState()
  {
    ((AIBase) this.agent).enableRotation = true;
    this.animMonitor.SetInRunning(false);
    this.animMonitor.SetMovingParameter(true);
    this.m_BeUnit.SetStateMachine("STATE_MOVE");
    if (!((UnityEngine.Object) this.m_BeUnit.beObject != (UnityEngine.Object) null))
      return;
    Vector3 normalized = this.m_BeUnit.beObject.transform.InverseTransformDirection(this.agent.velocity.normalized).WithY(0.0f).normalized;
    this.animMonitor.SetHorizontalMovementParameter(normalized.x, 1f, this.dampingTime.Value);
    this.animMonitor.SetForwardMovementParameter(normalized.z, 1f, this.dampingTime.Value);
  }

  public override void OnEnd()
  {
    base.OnEnd();
    this.m_BeUnit.SetStateMachine("STATE_IDLE");
    this.animMonitor.SetHorizontalMovementParameter(0.0f);
    this.animMonitor.SetForwardMovementParameter(0.0f);
  }

  private Vector3 SetNextTargetPoint()
  {
    if (this.m_BeUnit.beObject.partolType == PatrolType.RandomPatrol)
      return this.GetPosInCircle(this.m_BeUnit.beObject.CachedTransform.position, this.m_BeUnit.beObject.randomPatrolRange);
    return this.m_BeUnit.beObject.partolType == PatrolType.PointGroupCirclePatrol || this.m_BeUnit.beObject.partolType == PatrolType.PointGroupTurnBackPatrol ? this.m_WaypointGroup[this.m_WaypointIndex] : this.GetPosInCircle(this.m_BeUnit.beObject.CachedTransform.position, 15f);
  }

  public override void OnReset()
  {
    base.OnReset();
    this.m_WaypointIndex = 0;
    this.m_WaypointReachedTime = 0.0f;
    this.Sequence = false;
    this.m_WaypointGroup = (Vector3[]) null;
    this.m_BeUnit = (BeAIUnit) null;
    this.animMonitor = (AnimatorMonitor) null;
    this.spawnerPosition = Vector3.zero;
  }

  public override void OnDrawGizmos()
  {
  }
}

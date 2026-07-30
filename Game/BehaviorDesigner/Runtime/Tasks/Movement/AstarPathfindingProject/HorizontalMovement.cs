// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Movement.AstarPathfindingProject.HorizontalMovement
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BehaviorDesigner.Runtime.Data;
using BehaviorDesigner.Runtime.Util;
using Opsive.UltimateCharacterController.Character;
using System;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Movement.AstarPathfindingProject;

[TaskCategory("Movement/A* Pathfinding Project")]
[TaskDescription("垂直于指定目标做横向运动")]
public class HorizontalMovement : IAstarAIMovement
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("寻敌速度配置类型")]
  public SpeedType speedType;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("技能组配置序号(需要type为IndexedSkills生效)")]
  public SharedInt index = (SharedInt) 0;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("折返时间")]
  public float moveTime;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("目标Obj(传入动态参数)")]
  public SharedGameObject targetObject;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("方向(朝左为true 朝右为false)")]
  public bool leftDirection;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("随机方向")]
  public bool randomDir;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("启用/关闭寻路的转向")]
  public bool enableRotation;
  private EnemyObject m_EnemyObj;
  private EnemyUnit m_EnemyUnit;
  private float m_MoveTime;
  private float m_StartTime;

  public override void OnStart()
  {
    this.m_EnemyObj = this.gameObject.GetComponent<EnemyObject>();
    this.m_EnemyUnit = this.m_EnemyObj.beUnit;
    if (this.m_EnemyUnit == null)
      throw new ArgumentNullException("@[BehaviorDesigner-Seek]获取EnemyUnit失败");
    BehaviorData.SetSpeed((BeUnit) this.m_EnemyUnit, this.speedType, ref this.speed, this.index.Value);
    this.m_MoveTime = this.moveTime / 1000f;
    this.m_StartTime = Time.time;
    this.SetDestination(this.GetTargetPoint());
    base.OnStart();
  }

  public override TaskStatus OnUpdate()
  {
    if ((double) Time.time - (double) this.m_StartTime > (double) this.m_MoveTime || this.agent.reachedEndOfPath || this.HasArrived())
      return TaskStatus.Success;
    this.m_EnemyUnit.SetStateMachine("STATE_MOVE");
    Vector3 vector3 = this.transform.InverseTransformDirection(this.agent.velocity.normalized);
    AnimatorMonitor component = this.transform.GetComponent<AnimatorMonitor>();
    component.SetHorizontalMovementParameter(vector3.x);
    component.SetForwardMovementParameter(vector3.z);
    return TaskStatus.Running;
  }

  private Vector3 GetTargetPoint()
  {
    if (this.randomDir)
      this.leftDirection = (double) UnityEngine.Random.value > 0.5;
    return (this.leftDirection ? -this.Owner.transform.right : this.Owner.transform.right) * this.m_MoveTime * this.speed.Value + this.Owner.transform.position;
  }

  public override void OnEnd()
  {
    base.OnEnd();
    this.m_EnemyUnit.SetStateMachine("STATE_IDLE");
    BehaviorUtility.CancelAstarAIRotation(this.agent, this.enableRotation);
    this.m_StartTime = 0.0f;
    AnimatorMonitor component = this.transform.GetComponent<AnimatorMonitor>();
    component.SetHorizontalMovementParameter(0.0f);
    component.SetForwardMovementParameter(0.0f);
  }

  public override void OnReset()
  {
    base.OnReset();
    this.m_EnemyObj = (EnemyObject) null;
    this.m_EnemyUnit = (EnemyUnit) null;
    this.m_MoveTime = 0.0f;
    this.m_StartTime = 0.0f;
  }
}

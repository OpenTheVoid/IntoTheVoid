// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Movement.AstarPathfindingProject.LocalMove
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BehaviorDesigner.Runtime.Data;
using Opsive.UltimateCharacterController.Character;
using Pathfinding;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Movement.AstarPathfindingProject;

[TaskDescription("A*寻路组件")]
[TaskCategory("A* Movement")]
[BehaviorDesigner.Runtime.Tasks.HelpURL("https://www.opsive.com/support/documentation/behavior-designer-movement-pack/")]
[TaskIcon("Assets/Behavior Designer Movement/Editor/Icons/{SkinColor}SeekIcon.png")]
public class LocalMove : IAstarAIMovement
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("寻路目标位置(当Target为空时)")]
  public SharedVector3 targetPosition;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("指定Area点")]
  public SharedString areaName;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("是否启用视距内筛选")]
  public SharedBool lineOfSight;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("忽略检测的LayerMask")]
  public LayerMask ignoreLayerMask;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("是否启用cover point检测")]
  public SharedBool checkCoverPoint;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("超时时间")]
  public SharedInt timeOut;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("寻路目标")]
  public SharedGameObject target;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("寻敌距离配置类型")]
  public DistanceType distanceType;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("寻敌速度配置类型")]
  public SpeedType speedType;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("寻敌目标配置类型")]
  public TargetType targetType;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("技能组配置序号(需要type为IndexedSkills生效)")]
  public SharedInt index = (SharedInt) 0;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("启用/关闭寻路的转向")]
  public bool enableRotation;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("返回任务状态true-Success/false-Failure")]
  public bool returnTaskStatus;
  private EnemyUnit m_BeUnit;
  private Vector3 m_TargetPosition;
  private float m_ArriveDistance;
  private float m_StartTime;
  private float fTimeout;

  public override void OnAwake()
  {
    base.OnAwake();
    this.m_BeUnit = this.gameObject.GetComponent<EnemyObject>()?.beUnit;
  }

  public override void OnStart()
  {
    BehaviorData.SetDistance((BeUnit) this.m_BeUnit, this.distanceType, ref this.arriveDistance, this.index.Value);
    BehaviorData.SetSpeed((BeUnit) this.m_BeUnit, this.speedType, ref this.speed, this.index.Value);
    BehaviorData.SetTarget(this.targetType, ref this.m_TargetPosition, this.target.Value, this.areaName.Value, this.targetPosition.Value);
    this.fTimeout = (float) this.timeOut.Value;
    ((RichAI) this.agent).acceleration = 999f;
    this.m_ArriveDistance = this.arriveDistance.Value - 1f;
    this.SetDestination(this.m_TargetPosition);
    this.m_StartTime = Time.time;
    base.OnStart();
  }

  public override TaskStatus OnUpdate()
  {
    if (this.HasArrived() || !BehaviorData.SetTarget(this.targetType, ref this.m_TargetPosition, this.target.Value, this.areaName.Value, this.targetPosition.Value))
      return TaskStatus.Success;
    this.SetDestination(this.m_TargetPosition);
    this.m_BeUnit.SetStateMachine("STATE_MOVE");
    Vector3 vector3 = this.m_BeUnit.beObject.transform.InverseTransformDirection(this.agent.velocity.normalized);
    EnemyAnimatorMonitor component = this.m_BeUnit.beObject.GetComponent<EnemyAnimatorMonitor>();
    component.SetHorizontalMovementParameter(vector3.x);
    component.SetForwardMovementParameter(vector3.z);
    this.transform.LookAt(Singleton<GameGlobalManager>.GetInstance().Character.transform.position);
    return TaskStatus.Running;
  }

  protected override bool HasArrived()
  {
    return (double) (this.transform.position - this.agent.destination).magnitude < (double) this.m_ArriveDistance;
  }

  public override void OnEnd()
  {
    base.OnEnd();
    this.m_BeUnit.SetStateMachine("STATE_IDLE");
    AnimatorMonitor component = this.transform.GetComponent<AnimatorMonitor>();
    component.SetHorizontalMovementParameter(0.0f);
    component.SetForwardMovementParameter(0.0f);
  }

  public override void OnReset() => base.OnReset();
}

// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Movement.AstarPathfindingProject.NpcSeek
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BehaviorDesigner.Runtime.Util;
using CODEROR.Scripts.Battle.Multiplayer;
using Opsive.UltimateCharacterController.Character;
using Pathfinding;
using System;
using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Movement.AstarPathfindingProject;

[TaskDescription("NPC A*寻路组件")]
[TaskCategory("RORCustom/NPC/NpcSeek")]
[BehaviorDesigner.Runtime.Tasks.HelpURL("https://www.opsive.com/support/documentation/behavior-designer-movement-pack/")]
[TaskIcon("Assets/Behavior Designer Movement/Editor/Icons/{SkinColor}SeekIcon.png")]
public class NpcSeek : IAstarAIMovement
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("寻路目标,为空则把上场角色设为目标")]
  public SharedGameObject target;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("寻路目标点,优先级>target")]
  public SharedVector3 targetPos;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("启用/关闭寻路的转向")]
  public bool enableRotation;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("A*面向减速")]
  public bool slowWhenNotFacing;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("A*最大加速度")]
  public SharedFloat m_Acceleration = (SharedFloat) 250f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("A*最大转速")]
  public SharedFloat m_RotationSpeed = (SharedFloat) 280f;
  public float sideWaySpeedMult = 0.7f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("朝向玩家转速")]
  public float followTargetRotation = 5f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("第一阶段距离")]
  public SharedFloat followTargetDistance;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("第一阶段时间")]
  public SharedFloat followTargetExtraTime;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("A*进入Arrive距离")]
  public SharedFloat arriveFollowDistance;
  [Header("从Arrive返回A*的距离")]
  public SharedFloat backAstarDistance = (SharedFloat) 0.0f;
  [Header("切换移动方式,true则切换为move2")]
  public SharedBool isRun = (SharedBool) false;
  [Header("动画过度时间")]
  public SharedFloat dampingTime = (SharedFloat) 0.0f;
  [Header("结束进idle状态")]
  public SharedBool EndToIdle = (SharedBool) false;
  [Header("Speed影响单位动画速度")]
  public SharedBool SpeedChange;
  protected BeAIUnit m_BeUnit;
  private AnimatorMonitor animMonitor;
  private IAstarAIMovement.MoveStage curMoveStage;

  public override void OnStart()
  {
    this.m_BeUnit = this.gameObject.GetComponent<BeAIObject>()?.beUnit;
    this.curMoveStage = IAstarAIMovement.MoveStage.FollowTargetMove;
    if (this.agent == null)
    {
      LogManager.LogError("@策划 NPC缺少寻路组件 obj=" + this.gameObject.name);
    }
    else
    {
      this.agent.maxSpeed = this.speed.Value;
      this.animMonitor = this.gameObject.GetComponent<AnimatorMonitor>();
      BehaviorUtility.SetAstarAIRotation(this.agent, this.enableRotation, this.slowWhenNotFacing, this.m_RotationSpeed.Value);
      if ((double) this.backAstarDistance.Value <= (double) this.arriveFollowDistance.Value)
        this.backAstarDistance.Value = this.arriveFollowDistance.Value * 2f;
      this.animMonitor.SetInMoveStart(!this.isRun.Value);
      base.OnStart();
    }
  }

  public override TaskStatus OnUpdate()
  {
    BeAIUnit beUnit = this.m_BeUnit;
    Vector3 destinationPos;
    if ((beUnit != null ? (beUnit.Invalid() ? 1 : 0) : 1) != 0 || !this.GetTargetPos(out destinationPos))
      return TaskStatus.Failure;
    if (this.m_BeUnit.HasState(StateFlag.BlockSeek))
      return TaskStatus.Success;
    if (this.m_BeUnit.HasState(StateFlag.InAir))
      return TaskStatus.Running;
    this.curMoveStage = IAstarAIMovement.MoveStage.AStartMove;
    float num = 1f;
    switch (this.curMoveStage)
    {
      case IAstarAIMovement.MoveStage.FollowTargetMove:
      case IAstarAIMovement.MoveStage.ArrviedMove:
        Vector3 vector3_1 = (destinationPos - this.transform.position) with
        {
          y = 0.0f
        };
        if (!((RichAI) this.agent).traversingOffMeshLink)
          this.transform.rotation = Quaternion.RotateTowards(this.transform.rotation, Quaternion.LookRotation(vector3_1), this.followTargetRotation);
        num = Mathf.Lerp(1f, this.sideWaySpeedMult, Mathf.Clamp(Vector3.Angle(vector3_1, this.transform.forward), 0.0f, 90f) / 90f);
        BehaviorUtility.CancelAstarAIRotation(this.agent, true);
        break;
      case IAstarAIMovement.MoveStage.AStartMove:
        BehaviorUtility.CancelAstarAIRotation(this.agent, false);
        break;
      default:
        throw new ArgumentOutOfRangeException();
    }
    if (this.SpeedChange.Value)
      this.m_BeUnit.SetAttrValue(AttributeType.RunScale, this.speed.Value);
    this.agent.maxSpeed = this.speed.Value * 1f * num * this.m_BeUnit.TimeScale;
    ((RichAI) this.agent).acceleration = this.m_Acceleration.Value;
    ((RichAI) this.agent).rotationSpeed = this.m_RotationSpeed.Value;
    this.SetDestination(destinationPos);
    if ((double) this.m_BeUnit.TimeScale <= 0.0)
    {
      this.animMonitor.SetHorizontalMovementParameter(0.0f, 1f, this.dampingTime.Value);
      this.animMonitor.SetForwardMovementParameter(0.0f, 1f, this.dampingTime.Value);
      return TaskStatus.Failure;
    }
    if (this.HasArrived())
    {
      this.animMonitor.SetHorizontalMovementParameter(0.0f, 1f, this.dampingTime.Value);
      this.animMonitor.SetForwardMovementParameter(0.0f, 1f, this.dampingTime.Value);
      return TaskStatus.Success;
    }
    this.m_BeUnit.SetStateMachine("STATE_MOVE");
    this.animMonitor.SetInRunning(this.isRun.Value);
    this.animMonitor.SetMovingParameter(!this.isRun.Value);
    Vector3 vector3_2 = this.m_BeUnit.beObject.transform.InverseTransformDirection(this.agent.velocity.normalized);
    this.animMonitor.SetHorizontalMovementParameter(vector3_2.x, 1f, this.dampingTime.Value);
    this.animMonitor.SetForwardMovementParameter(vector3_2.z, 1f, this.dampingTime.Value);
    return TaskStatus.Running;
  }

  private bool GetTargetPos(out Vector3 destinationPos)
  {
    destinationPos = this.m_BeUnit.beObject.CachedTransform.position;
    if (this.targetPos != null && !this.targetPos.Value.Equals(Vector3.zero))
    {
      destinationPos = this.targetPos.Value.AstarPosFixed(this.m_BeUnit.HasFlag(AIFlag.CanFly));
      return true;
    }
    if (!(bool) (UnityEngine.Object) this.target.Value)
    {
      if (RoomManagerDemo.IsInRoom)
        this.target.Value = this.m_BeUnit.OriginalCreator.beObject.gameObject;
      else
        this.target.Value = Singleton<GameGlobalManager>.instance.Character.gameObject;
    }
    if (this.target == null || !(bool) (UnityEngine.Object) this.target.Value)
      return false;
    destinationPos = this.target.Value.transform.position.AstarPosFixed(this.m_BeUnit.HasFlag(AIFlag.CanFly));
    return true;
  }

  protected override bool HasArrived()
  {
    return (double) (this.transform.position - this.agent.destination).magnitude < (double) this.arriveDistance.Value;
  }

  public override void OnEnd()
  {
    base.OnEnd();
    this.m_BeUnit.SetStateMachine("STATE_IDLE");
    if (!(bool) (UnityEngine.Object) this.animMonitor)
      return;
    SharedBool endToIdle = this.EndToIdle;
    if ((endToIdle != null ? (endToIdle.Value ? 1 : 0) : 0) == 0)
      return;
    this.animMonitor.SetHorizontalMovementParameter(0.0f);
    this.animMonitor.SetForwardMovementParameter(0.0f);
  }

  public override void OnReset()
  {
    base.OnReset();
    this.m_BeUnit = (BeAIUnit) null;
    this.animMonitor = (AnimatorMonitor) null;
    this.curMoveStage = IAstarAIMovement.MoveStage.FollowTargetMove;
  }
}

// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Movement.AstarPathfindingProject.GlobalMove
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BehaviorDesigner.Runtime.Util;
using Opsive.UltimateCharacterController.Character;
using Pathfinding;
using System;
using TPS.RunTime;
using TPS.RunTime.Map;
using TPS.Spawner;
using TPSData;
using UltimateSpawner.Spawning;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Movement.AstarPathfindingProject;

[TaskDescription("A*寻路组件")]
[TaskCategory("A* Movement")]
[BehaviorDesigner.Runtime.Tasks.HelpURL("https://www.opsive.com/support/documentation/behavior-designer-movement-pack/")]
[TaskIcon("Assets/Behavior Designer Movement/Editor/Icons/{SkinColor}SeekIcon.png")]
public class GlobalMove : IAstarAIMovement
{
  [Header("Tethter 当前Tether点")]
  public TetherPoint curentTether;
  [Header("启用/关闭寻路的转向")]
  public bool enableRotation;
  [Header("A*面向减速")]
  public bool slowWhenNotFacing;
  [Header("A*最大转速")]
  public float rotationSpeed;
  [Header("A* 减速时间（距离达到目标点前多长时间开始减速）")]
  public float slowDownTime;
  [Space(5f)]
  [Header("非A*转向转速加成")]
  public float sideWaySpeedMult = 0.7f;
  [Header("朝向玩家转速")]
  public float followTargetRotation = 5f;
  [Header("第一阶段距离")]
  public SharedFloat followTargetDistance = (SharedFloat) 0.0f;
  [Header("第一阶段时间")]
  public SharedFloat followTargetExtraTime = (SharedFloat) 0.0f;
  [Header("A*进入Arrive距离")]
  public SharedFloat arriveFollowDistance = (SharedFloat) 0.0f;
  [Header("从Arrive返回A*的距离")]
  public SharedFloat backAstarDistance = (SharedFloat) 0.0f;
  [Header("是否奔跑")]
  public SharedBool isRun = (SharedBool) false;
  [Header("动画过度时间")]
  public SharedFloat dampingTime = (SharedFloat) 0.0f;
  [Header("结束进idle状态")]
  public SharedBool EndToIdle = (SharedBool) false;
  [Header("结束进idle状态时间")]
  public SharedFloat EndToIdleTime = (SharedFloat) 0.2f;
  private EnemyUnit m_BeUnit;
  private Vector3 m_TargetPosition;
  private float m_ArriveDistance;
  private AIConfigData m_AiConfig;
  private EnemySeekPointGroup m_PointGroup;
  private float m_PreRunScale = 1f;
  private float m_ExtraTime;
  private float m_AllMoveDis;
  private IAstarAIMovement.MoveStage m_CurMoveStage;
  private int noMoveFrame;
  private Vector3 lastPos;
  private bool exitTargetPos;
  private EnemyAnimatorMonitor animMonitor;

  public override void OnAwake()
  {
    base.OnAwake();
    this.m_BeUnit = this.gameObject.GetComponent<EnemyObject>()?.beUnit;
  }

  public override void OnStart()
  {
    if (this.m_BeUnit == null || this.m_BeUnit.Invalid())
      return;
    base.OnStart();
    this.ResetData();
    this.m_PointGroup = Singleton<MapManager>.instance.activeRoom?.areaCtrl.pointGroup;
    if (!(bool) (UnityEngine.Object) this.m_PointGroup)
      this.m_PointGroup = Singleton<GameGlobalManager>.instance.areaCtrl.pointGroup;
    if (!(bool) (UnityEngine.Object) this.m_PointGroup)
    {
      LogManager.LogError("没有在当前房间中发现EnemySeekPointGroup");
    }
    else
    {
      this.m_AiConfig = this.m_BeUnit.aiData.aiConfig;
      Vector3 vec;
      if (this.m_AiConfig == null || !(bool) (UnityEngine.Object) this.m_AiConfig.targetTether || !this.m_AiConfig.targetTether.GetRandomPointFromCache(out vec))
        return;
      bool flag = this.m_BeUnit.HasFlag(AIFlag.CanFly);
      this.exitTargetPos = this.agent.GetAstarReachablePos(vec, this.m_BeUnit.beObject.transform.position, flag, flag, out this.m_TargetPosition, out bool _);
      if (!this.exitTargetPos)
        return;
      this.m_PointGroup.AddEmyToTP(this.m_BeUnit.UID, this.m_AiConfig.targetTether.UID, this.m_BeUnit.EnemySht.Volume);
      this.curentTether = this.m_AiConfig.targetTether;
      this.m_AiConfig.curentTether = this.m_AiConfig.targetTether;
      this.m_PreRunScale = this.m_BeUnit.GetAttrValue(AttributeType.RunScale, AttributeStateType.Final, false);
      this.animMonitor = this.m_BeUnit.beObject.GetComponent<EnemyAnimatorMonitor>();
      ((RichAI) this.agent).acceleration = 999f;
      BehaviorUtility.SetAstarAIRotation(this.agent, this.enableRotation, this.slowWhenNotFacing, this.rotationSpeed, this.slowDownTime);
      this.m_ArriveDistance = this.arriveDistance.Value - 1f;
      if ((double) this.backAstarDistance.Value <= (double) this.arriveFollowDistance.Value)
        this.backAstarDistance.Value = this.arriveFollowDistance.Value * 2f;
      this.animMonitor.SetInMoveStart(!this.isRun.Value);
    }
  }

  public override TaskStatus OnUpdate()
  {
    if (this.agent == null)
      return TaskStatus.Failure;
    EnemyUnit beUnit1 = this.m_BeUnit;
    if ((beUnit1 != null ? (beUnit1.Invalid() ? 1 : 0) : 1) != 0)
      return TaskStatus.Failure;
    if (this.m_BeUnit.HasState(StateFlag.BeHitState) || this.m_BeUnit.HasState(StateFlag.BlockSeek))
    {
      this.m_BeUnit.SetStateMachine("STATE_IDLE");
      return TaskStatus.Success;
    }
    EnemyUnit beUnit2 = this.m_BeUnit;
    if ((beUnit2 != null ? (beUnit2.Invalid() ? 1 : 0) : 1) != 0 || (double) this.m_BeUnit.TimeScale <= 0.0 || !this.exitTargetPos || this.NodeLinkInterruptMove() || this.m_AiConfig == null || !(bool) (UnityEngine.Object) this.curentTether)
      return TaskStatus.Failure;
    if (this.m_BeUnit.HasState(StateFlag.InAir))
      return TaskStatus.Running;
    BeUnit attackTarget = this.m_BeUnit.beObject.GetAttackTarget();
    if (attackTarget == null || attackTarget.Invalid())
      return TaskStatus.Failure;
    if (this.m_BeUnit.HasState(StateFlag.InAir))
      return TaskStatus.Running;
    this.m_AllMoveDis += this.agent.velocity.magnitude * Time.deltaTime;
    if ((bool) (UnityEngine.Object) this.animMonitor)
    {
      this.animMonitor.SetInRunning(this.isRun.Value);
      this.animMonitor.SetMovingParameter(!this.isRun.Value);
      this.m_CurMoveStage = !this.isRun.Value ? this.GetMoveStage(this.enableRotation, this.m_CurMoveStage, this.m_TargetPosition, this.m_AllMoveDis, this.followTargetDistance.Value, this.arriveFollowDistance.Value, this.backAstarDistance.Value, this.followTargetExtraTime.Value, ref this.m_ExtraTime) : IAstarAIMovement.MoveStage.AStartMove;
    }
    float num = 1f;
    switch (this.m_CurMoveStage)
    {
      case IAstarAIMovement.MoveStage.FollowTargetMove:
      case IAstarAIMovement.MoveStage.ArrviedMove:
        Vector3 vector3_1 = (attackTarget.beObject.CachedTransform.position - this.transform.position) with
        {
          y = 0.0f
        };
        if (!((RichAI) this.agent).traversingOffMeshLink)
          this.transform.rotation = Quaternion.RotateTowards(this.transform.rotation, Quaternion.LookRotation(vector3_1), this.followTargetRotation);
        num = Mathf.Lerp(1f, this.sideWaySpeedMult, Mathf.Clamp(Vector3.Angle(vector3_1, this.transform.forward), 0.0f, 90f) / 90f);
        BehaviorUtility.CancelAstarAIRotation(this.agent, true);
        break;
      case IAstarAIMovement.MoveStage.AStartMove:
        ((AIBase) this.agent).enableRotation = true;
        ((RichAI) this.agent).slowWhenNotFacingTarget = false;
        break;
      default:
        throw new ArgumentOutOfRangeException();
    }
    this.m_BeUnit.SetAttrValue(AttributeType.RunScale, this.speed.Value);
    this.agent.maxSpeed = this.speed.Value * this.m_BeUnit.GetAttrValue(AttributeType.MoveSpd, AttributeStateType.Final, false) * num;
    this.SetDestination(this.m_TargetPosition);
    if (this.HasArrived())
      return TaskStatus.Success;
    this.m_BeUnit.SetStateMachine("STATE_MOVE");
    Transform transform = this.m_BeUnit.beObject.transform;
    Vector3 vector3_2 = this.agent.velocity;
    Vector3 normalized1 = vector3_2.normalized;
    vector3_2 = transform.InverseTransformDirection(normalized1).WithY(0.0f);
    Vector3 normalized2 = vector3_2.normalized;
    if ((bool) (UnityEngine.Object) this.animMonitor)
    {
      this.animMonitor.SetHorizontalMovementParameter(normalized2.x, 1f, this.dampingTime.Value);
      this.animMonitor.SetForwardMovementParameter(normalized2.z, 1f, this.dampingTime.Value);
    }
    this.lastPos = this.m_BeUnit.beObject.CachedTransform.position;
    return TaskStatus.Running;
  }

  protected override bool HasArrived()
  {
    return !((RichAI) this.agent).traversingOffMeshLink && (double) (this.transform.position - this.agent.destination).magnitude < (double) this.m_ArriveDistance;
  }

  private bool NodeLinkInterruptMove()
  {
    if (!this.m_BeUnit.beObject.nodeLinkCanTraverse)
    {
      EnemyUnit beUnit = this.m_BeUnit;
      if (beUnit != null && beUnit.EmyInSkill())
      {
        this.noMoveFrame = 0;
        return false;
      }
      if ((double) (this.lastPos - this.m_BeUnit.beObject.CachedTransform.position).magnitude < 0.10000000149011612)
        ++this.noMoveFrame;
      else
        this.noMoveFrame = 0;
      return this.noMoveFrame > 50;
    }
    this.noMoveFrame = 0;
    return false;
  }

  public override void OnEnd()
  {
    base.OnEnd();
    this.m_BeUnit?.SetAttrValue(AttributeType.RunScale, this.m_PreRunScale);
    if ((bool) (UnityEngine.Object) this.animMonitor)
    {
      this.animMonitor.SetMovingParameter(false);
      EnemyUnit beUnit = this.m_BeUnit;
      if ((beUnit != null ? ((double) beUnit.TimeScale <= 0.0 ? 1 : 0) : 0) == 0)
      {
        SharedBool endToIdle = this.EndToIdle;
        if ((endToIdle != null ? (endToIdle.Value ? 1 : 0) : 0) == 0)
          goto label_6;
      }
      this.animMonitor.SetHorizontalMovementParameter(0.0f, 1f, this.EndToIdleTime.Value);
      this.animMonitor.SetForwardMovementParameter(0.0f, 1f, this.EndToIdleTime.Value);
      this.animMonitor.SetAnimatorIdle();
    }
label_6:
    this.ResetData();
  }

  public override void OnReset()
  {
    base.OnReset();
    this.ResetData();
    this.m_BeUnit = (EnemyUnit) null;
    this.animMonitor = (EnemyAnimatorMonitor) null;
  }

  private void ResetData()
  {
    this.m_CurMoveStage = IAstarAIMovement.MoveStage.FollowTargetMove;
    this.m_ExtraTime = 0.0f;
    this.m_AllMoveDis = 0.0f;
    this.noMoveFrame = 0;
    this.lastPos = Vector3.zero;
    this.curentTether = (TetherPoint) null;
  }
}

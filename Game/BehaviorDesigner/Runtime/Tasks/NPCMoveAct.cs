// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.NPCMoveAct
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BehaviorDesigner.Runtime.Tasks.Movement.AstarPathfindingProject;
using BehaviorDesigner.Runtime.Util;
using Opsive.UltimateCharacterController.Character;
using Pathfinding;
using TPS.RunTime;
using TPS.RunTime.Map;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("NPC移动组件")]
[TaskCategory("RORCustom/NPC/NPCMoveAct")]
public class NPCMoveAct : IAstarAIMovement
{
  [Header("A*面向减速")]
  public bool slowWhenNotFacing;
  [Header("A*最大转速")]
  public float rotationSpeed;
  [Header("A* 减速时间（距离达到目标点前多长时间开始减速）")]
  public float slowDownTime;
  [Header("切换移动方式,true则切换为move2")]
  public SharedBool isRun = (SharedBool) false;
  [Header("结束进idle状态")]
  public SharedBool EndToIdle = (SharedBool) false;
  [Header("飞行层Y轴偏移")]
  public SharedFloat OffsetY = (SharedFloat) 0.0f;
  [Header("飞行层Y轴偏移最大值")]
  public SharedFloat OffsetYMax = (SharedFloat) 0.0f;
  private InteractiveUnit aiUnit;
  private AnimatorMonitor animMonitor;
  private float _offsetY;
  protected Vector3 m_MoveTargetPosition;
  protected BeAIUnit m_BeUnit;

  public override void OnStart()
  {
    this.m_BeUnit = this.gameObject.GetComponent<BeAIObject>()?.beUnit;
    this.aiUnit = this.gameObject.GetComponent<InteractiveObject>()?.beUnit;
    this._offsetY = this.GetOffset();
    ((RichAI) this.agent).acceleration = 999f;
    BehaviorUtility.SetAstarAIRotation(this.agent, true, this.slowWhenNotFacing, this.rotationSpeed, this.slowDownTime);
    this.animMonitor = this.aiUnit.beObject.GetComponent<AnimatorMonitor>();
    this.animMonitor.SetInMoveStart(!this.isRun.Value);
    base.OnStart();
  }

  public override TaskStatus OnUpdate()
  {
    if (this.aiUnit == null || this.aiUnit.Invalid())
      return TaskStatus.Failure;
    INpcData currentNpcData = Singleton<MapManager>.instance.currentNpcData;
    if (currentNpcData != null && currentNpcData.HasNpcState(this.aiUnit.LevelID, NPCStateType.DontMove))
      return TaskStatus.Failure;
    if (this.aiUnit.HasState(StateFlag.InAir))
      return TaskStatus.Running;
    if ((double) this.aiUnit.TimeScale <= 0.0)
    {
      this.animMonitor.SetHorizontalMovementParameter(0.0f);
      this.animMonitor.SetForwardMovementParameter(0.0f);
      return TaskStatus.Failure;
    }
    currentNpcData?.SetNpcState(this.aiUnit.LevelID, NPCStateType.InMoving);
    if ((currentNpcData != null ? (currentNpcData.GetNpcMoveTargetPos(this.aiUnit.LevelID, out this.m_MoveTargetPosition) ? 1 : 0) : 0) == 0)
      return TaskStatus.Failure;
    this.agent.maxSpeed = this.speed.Value * this.aiUnit.TimeScale;
    if (this.MoveToPos())
      return TaskStatus.Success;
    if (this.HasArrived())
    {
      if ((bool) (Object) this.animMonitor)
      {
        this.animMonitor.SetHorizontalMovementParameter(0.0f);
        this.animMonitor.SetForwardMovementParameter(0.0f);
      }
      return TaskStatus.Success;
    }
    this.aiUnit.SetStateMachine("STATE_MOVE");
    Vector3 vector3 = this.aiUnit.beObject.transform.InverseTransformDirection(this.agent.velocity.normalized);
    if ((bool) (Object) this.animMonitor)
    {
      this.animMonitor.SetInRunning(this.isRun.Value);
      this.animMonitor.SetMovingParameter(!this.isRun.Value);
      this.animMonitor.SetHorizontalMovementParameter(vector3.x);
      this.animMonitor.SetForwardMovementParameter(vector3.z);
    }
    return TaskStatus.Running;
  }

  private bool YOffsetZero
  {
    get
    {
      SharedFloat offsetY = this.OffsetY;
      if ((offsetY != null ? ((double) offsetY.Value == 0.0 ? 1 : 0) : 0) == 0)
        return false;
      SharedFloat offsetYmax = this.OffsetYMax;
      return offsetYmax != null && (double) offsetYmax.Value == 0.0;
    }
  }

  private bool isFly
  {
    get => this.m_BeUnit != null && this.m_BeUnit.HasFlag(AIFlag.CanFly) && !this.YOffsetZero;
  }

  private bool MoveToPos()
  {
    if (this.isFly)
    {
      RichAI agent = (RichAI) this.agent;
      if ((Object) agent != (Object) null)
      {
        agent.StopMove();
        agent.flyMove = true;
        agent.enableRotation = true;
        agent.SetFlyTarget(this.m_MoveTargetPosition, this._offsetY);
        Vector3 a = this.m_MoveTargetPosition.WithY(this.m_MoveTargetPosition.y + this._offsetY);
        if ((double) Vector3.Distance(this.m_MoveTargetPosition.WithY(0.0f), agent.position.WithY(0.0f)) < 1.0)
          return true;
        Vector3 vector3 = this.agent.maxSpeed * Time.deltaTime * (a - agent.position) / Vector3.Distance(a, agent.position);
        agent.Move(vector3);
        Quaternion quaternion = agent.SimulateRotationTowards(vector3, agent.rotationSpeed * Time.deltaTime);
        ((AIBase) agent).rotation = quaternion;
      }
    }
    else
      this.SetDestination(this.m_MoveTargetPosition);
    return false;
  }

  private float GetOffset()
  {
    if (this.OffsetYMax != null && (double) this.OffsetYMax.Value > (double) this.OffsetY.Value)
      return Random.Range(this.OffsetY.Value, this.OffsetYMax.Value);
    SharedFloat offsetY = this.OffsetY;
    return offsetY == null ? 0.0f : offsetY.Value;
  }

  protected override bool HasArrived()
  {
    return !((RichAI) this.agent).traversingOffMeshLink && (double) (this.transform.position - this.m_MoveTargetPosition.WithY(this.m_MoveTargetPosition.y + this._offsetY)).magnitude < (double) this.arriveDistance.Value;
  }

  public override void OnEnd()
  {
    base.OnEnd();
    Singleton<MapManager>.instance.currentNpcData?.SetNpcState(this.aiUnit.LevelID, NPCStateType.InIdle);
    this.aiUnit.SetStateMachine("STATE_IDLE");
    if (!(bool) (Object) this.animMonitor)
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
    this.aiUnit = (InteractiveUnit) null;
    this.animMonitor = (AnimatorMonitor) null;
    this._offsetY = 0.0f;
    this.m_MoveTargetPosition = Vector3.zero;
    this.m_BeUnit = (BeAIUnit) null;
  }
}

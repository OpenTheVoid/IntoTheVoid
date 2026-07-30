// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Movement.AstarPathfindingProject.TDEmySeek
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Character;
using Pathfinding;
using Sirenix.Utilities;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.Map;
using TPSData;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Movement.AstarPathfindingProject;

[TaskCategory("移动/寻路")]
[TaskDescription("塔防怪使用A*连接预设路径点的移动节点")]
public class TDEmySeek : IAstarAIMovement
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("到达点的距离阈值")]
  public new SharedFloat arriveDistance = (SharedFloat) 1f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("A*最大加速度")]
  public SharedFloat m_Acceleration = (SharedFloat) 250f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("A*最大转速")]
  public SharedFloat m_RotationSpeed = (SharedFloat) 280f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("动画过度时间")]
  public SharedFloat dampingTime = (SharedFloat) 0.0f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("结束进idle状态")]
  public SharedBool EndToIdle = (SharedBool) false;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("结束进idle状态时间")]
  public SharedFloat EndToIdleTime = (SharedFloat) 0.2f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("飞行层Y轴偏移")]
  public SharedFloat OffsetY = (SharedFloat) 0.0f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("飞行层Y轴偏移最大值")]
  public SharedFloat OffsetYMax = (SharedFloat) 0.0f;
  protected EnemyUnit m_BeUnit;
  protected Vector3 _moveTargetPosition;
  private const float IdleMaxTime = 5f;
  private AnimatorMonitor animMonitor;
  private TDSeekRootGroup pathGroup;
  private List<Vector3> pathPoints = new List<Vector3>();
  private int currentPathIndex;
  private float _preRunScale = 1f;
  private int _noMoveFrame;
  private Vector3 _lastPos;
  private bool _exitTargetPos;
  private float _currentIdleTime;
  private bool _beInterrupt;
  private bool _idleOutTime;
  private float _offsetY;
  private int _beUnitExcelID;

  private bool isFly => this.m_BeUnit != null && this.m_BeUnit.HasFlag(AIFlag.CanFly);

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

  protected Vector3 m_MoveTargetPosition
  {
    set => this._moveTargetPosition = value;
    get => this._moveTargetPosition;
  }

  public override void OnStart()
  {
    base.OnStart();
    this.m_BeUnit = this.gameObject.GetComponent<EnemyObject>()?.beUnit;
    this.animMonitor = this.gameObject.GetComponent<AnimatorMonitor>();
    if (this.m_BeUnit != null)
      this._beUnitExcelID = this.m_BeUnit.ExcelID;
    this._offsetY = this.GetOffset();
    this.ResetSeekParamsOnStart();
    this.UpdateMaxSpeedOnStart();
    this.FindComponentOnStart();
    this.UpdateAStarAIOnStart();
    this.SetDestinationOnStart();
    this.SetAnimOnStart();
  }

  public override TaskStatus OnUpdate()
  {
    if ((double) GameGlobalManager.GlobalTimeScale == 0.0)
      return TaskStatus.Failure;
    if (this.HadMoveEnd())
    {
      this.MoveToIdle();
      return TaskStatus.Success;
    }
    if (this.FailureWithOwner())
    {
      int num = (Object) this.gameObject != (Object) null ? 1 : 0;
      return TaskStatus.Failure;
    }
    if (this.FailureWithOwnerTimeScaleZero())
    {
      int num = (Object) this.gameObject != (Object) null ? 1 : 0;
      this.m_BeUnit.SetStateMachine("STATE_IDLE");
      return TaskStatus.Failure;
    }
    if (this.FailureNodeLinkInterruptMove())
    {
      int num = (Object) this.gameObject != (Object) null ? 1 : 0;
      return TaskStatus.Failure;
    }
    if (this.FailureWithNoExitTargetPos())
    {
      int num = (Object) this.gameObject != (Object) null ? 1 : 0;
      return TaskStatus.Failure;
    }
    this._idleOutTime = this.FailureIdleTimeOut();
    if (this._idleOutTime)
    {
      this.animMonitor.SetHorizontalMovementParameter(0.0f);
      this.animMonitor.SetForwardMovementParameter(0.0f);
      return TaskStatus.Failure;
    }
    if (this.SuccessExitState())
    {
      this.m_BeUnit.SetStateMachine("STATE_IDLE");
      return TaskStatus.Success;
    }
    if (this.WaitWhenInAir())
      return TaskStatus.Running;
    this.UpdateAgentData();
    if (this.MoveToPos())
      return TaskStatus.Success;
    if (this.HasArrived())
    {
      this.MoveToNextPathPoint();
      if (this.currentPathIndex >= this.pathPoints.Count)
      {
        this.MoveToIdle();
        return TaskStatus.Success;
      }
    }
    this.AfterSeekUpdateAnim();
    this.AfterSeekCachePos();
    return TaskStatus.Running;
  }

  private bool HadMoveEnd()
  {
    return LinqExtensions.IsNullOrEmpty<Vector3>((IList<Vector3>) this.pathPoints) || this.currentPathIndex >= this.pathPoints.Count;
  }

  private bool FailureWithOwner()
  {
    EnemyUnit beUnit = this.m_BeUnit;
    return beUnit == null || beUnit.Invalid();
  }

  private bool FailureWithOwnerTimeScaleZero() => (double) this.m_BeUnit.TimeScale <= 0.0;

  private bool FailureWithNoExitTargetPos() => !this._exitTargetPos;

  private bool SuccessExitState()
  {
    return this.m_BeUnit.HasState(StateFlag.BlockSeek) || this.m_BeUnit.HasState(StateFlag.BeHitState);
  }

  private bool WaitWhenInAir() => this.m_BeUnit.HasState(StateFlag.InAir);

  private void ResetSeekParamsOnStart()
  {
    this._currentIdleTime = Time.time;
    this._noMoveFrame = 0;
    EnemyUnit beUnit = this.m_BeUnit;
    // ISSUE: explicit non-virtual call
    this._preRunScale = beUnit?.GetAttrValue(AttributeType.RunScale, AttributeStateType.Final, false) ?? 1f;
  }

  private void UpdateMaxSpeedOnStart()
  {
    this.agent.maxSpeed = this.speed.Value * this.m_BeUnit.GetAttrValue(AttributeType.MoveSpd, AttributeStateType.Final, false);
  }

  private void FindComponentOnStart()
  {
    if ((Object) this.animMonitor == (Object) null)
      this.animMonitor = GameObjectExtensions.GetCachedComponent<AnimatorMonitor>(this.gameObject);
    if (this._beUnitExcelID != 0)
      return;
    this.m_BeUnit = this.gameObject.GetComponent<EnemyObject>()?.beUnit;
    if (this.m_BeUnit == null)
      return;
    this._beUnitExcelID = this.m_BeUnit.ExcelID;
  }

  private void AfterSeekCachePos()
  {
    this._lastPos = this.m_BeUnit.beObject.CachedTransform.position;
  }

  private void AfterSeekUpdateAnim()
  {
    this.m_BeUnit.SetStateMachine("STATE_MOVE");
    if (this.agent.velocity == Vector3.zero)
    {
      Vector3 normalized = this.m_BeUnit.beObject.transform.InverseTransformDirection(this.agent.velocity.normalized).WithY(0.0f).normalized;
      this.animMonitor.SetHorizontalMovementParameter(1f, 1f, this.dampingTime.Value);
      this.animMonitor.SetForwardMovementParameter(normalized.z, 1f, this.dampingTime.Value);
    }
    else
    {
      Vector3 normalized = this.m_BeUnit.beObject.transform.InverseTransformDirection(this.agent.velocity.normalized).WithY(0.0f).normalized;
      this.animMonitor.SetHorizontalMovementParameter(normalized.x, 1f, this.dampingTime.Value);
      this.animMonitor.SetForwardMovementParameter(normalized.z, 1f, this.dampingTime.Value);
    }
  }

  private void UpdateAgentData()
  {
    this.m_BeUnit.SetAttrValue(AttributeType.RunScale, this.speed.Value);
    this.agent.maxSpeed = this.speed.Value * this.m_BeUnit.GetAttrValue(AttributeType.MoveSpd, AttributeStateType.Final, false);
    if (!(this.agent is RichAI agent))
      return;
    agent.acceleration = this.m_Acceleration.Value;
    agent.rotationSpeed = this.m_RotationSpeed.Value;
  }

  private bool FailureNodeLinkInterruptMove()
  {
    if (!this.m_BeUnit.beObject.nodeLinkCanTraverse)
    {
      EnemyUnit beUnit = this.m_BeUnit;
      if (beUnit != null && beUnit.EmyInSkill())
      {
        this._noMoveFrame = 0;
        return false;
      }
      if ((double) (this._lastPos - this.m_BeUnit.beObject.CachedTransform.position).magnitude < 0.10000000149011612)
        ++this._noMoveFrame;
      else
        this._noMoveFrame = 0;
      return this._noMoveFrame > 50;
    }
    this._noMoveFrame = 0;
    return false;
  }

  private bool FailureIdleTimeOut()
  {
    if (this.m_BeUnit.HasState(StateFlag.InAir))
    {
      this._currentIdleTime = Time.time;
      return false;
    }
    if ((double) (this._lastPos - this.m_BeUnit.beObject.CachedTransform.position).magnitude <= 0.0066666668280959129)
      return (double) Time.time - (double) this._currentIdleTime > 5.0;
    this._currentIdleTime = Time.time;
    return false;
  }

  protected override bool HasArrived()
  {
    if (this.currentPathIndex >= this.pathPoints.Count)
      return false;
    float valueOrDefault = this.m_BeUnit?.beObject?.GetFlyDisOffset() ?? 0;
    return (double) (this.transform.position - this.pathPoints[this.currentPathIndex].WithY(this.transform.position.y + this._offsetY)).magnitude < (double) this.arriveDistance.Value + (double) valueOrDefault;
  }

  private void MoveToNextPathPoint()
  {
    ++this.currentPathIndex;
    if (this.currentPathIndex < this.pathPoints.Count)
    {
      this.m_MoveTargetPosition = this.pathPoints[this.currentPathIndex];
      this.SetDestinationIgnoreInter(this.m_MoveTargetPosition);
    }
    TDEmyComp result;
    if (!this.m_BeUnit.GetComp<TDEmyComp>(out result))
      return;
    result.SetMoveIndex(this.currentPathIndex);
  }

  public override void OnEnd()
  {
    base.OnEnd();
    this.m_BeUnit?.SetAttrValue(AttributeType.RunScale, this._preRunScale);
    this.m_BeUnit?.SetStateMachine("STATE_IDLE");
    if (!(bool) (Object) this.animMonitor)
      return;
    this.MoveToIdle();
    EnemyUnit beUnit = this.m_BeUnit;
    if ((beUnit != null ? ((double) beUnit.TimeScale <= 0.0 ? 1 : 0) : 0) == 0)
    {
      SharedBool endToIdle = this.EndToIdle;
      if ((endToIdle != null ? (endToIdle.Value ? 1 : 0) : 0) == 0)
        return;
    }
    this.animMonitor.ToNormal();
  }

  private void MoveToIdle()
  {
    EnemyUnit beUnit = this.m_BeUnit;
    if ((beUnit != null ? ((double) beUnit.TimeScale <= 0.0 ? 1 : 0) : 0) == 0)
    {
      SharedBool endToIdle = this.EndToIdle;
      if ((endToIdle != null ? (endToIdle.Value ? 1 : 0) : 0) == 0)
        return;
    }
    if (this.EndToIdleTime != null)
    {
      this.animMonitor.SetHorizontalMovementParameter(0.0f, 1f, this.EndToIdleTime.Value);
      this.animMonitor.SetForwardMovementParameter(0.0f, 1f, this.EndToIdleTime.Value);
    }
    else
    {
      this.animMonitor.SetHorizontalMovementParameter(0.0f);
      this.animMonitor.SetForwardMovementParameter(0.0f);
    }
  }

  private void UpdateAStarAIOnStart()
  {
    if (!(this.agent is RichAI agent))
      return;
    agent.enableRotation = true;
    agent.slowWhenNotFacingTarget = false;
    agent.rotationSpeed = this.m_RotationSpeed.Value;
  }

  private void SetAnimOnStart()
  {
    if (!((Object) this.animMonitor != (Object) null))
      return;
    this.animMonitor.SetInMoveStart(true);
  }

  private void SetDestinationOnStart()
  {
    this._exitTargetPos = this.GetPathPoints();
    if (!this._exitTargetPos)
      return;
    EnemyUnit beUnit = this.m_BeUnit;
    if ((beUnit != null ? ((double) beUnit.TimeScale <= 0.0 ? 1 : 0) : 0) != 0)
      return;
    this._idleOutTime = false;
    this._lastPos = Vector3.zero;
    if (this.pathPoints.Count <= 0)
      return;
    this.m_MoveTargetPosition = this.pathPoints[this.currentPathIndex];
    this.MoveToPos();
  }

  private bool GetPathPoints()
  {
    if ((Object) this.pathGroup == (Object) null)
    {
      this.pathGroup = Singleton<MapManager>.instance.activeRoom.areaCtrl.seekRootGroup;
      if ((Object) this.pathGroup == (Object) null)
      {
        LogManager.LogError("TDEmySeek: 场景中没有找到TDSeekRootGroup组件");
        return false;
      }
    }
    TDEmyComp result;
    if (!this.m_BeUnit.GetComp<TDEmyComp>(out result))
      return false;
    IReadOnlyList<Vector3> pointsByUid = this.pathGroup.GetPointsByUID(result.tdSeekRootGroupUID);
    if (pointsByUid == null || ((IReadOnlyCollection<Vector3>) pointsByUid).Count == 0)
    {
      Debug.LogWarning((object) $"TDEmySeek: 无法获取UID={result.tdSeekRootGroupUID}的路径点");
      return false;
    }
    this.pathPoints.Clear();
    if (result.currentMoveIndex >= ((IReadOnlyCollection<Vector3>) pointsByUid).Count)
      return false;
    foreach (Vector3 vector3 in (IEnumerable<Vector3>) pointsByUid)
      this.pathPoints.Add(vector3);
    this.currentPathIndex = result.currentMoveIndex;
    return true;
  }

  private bool MoveToPos()
  {
    bool flag = this.isFly;
    RichAI agent = this.agent as RichAI;
    if (this.YOffsetZero && (Object) agent != (Object) null && (double) agent.OffsetY <= 0.0)
      flag = false;
    if (flag && (bool) (Object) agent)
    {
      agent.StopMove();
      agent.flyMove = true;
      agent.enableRotation = true;
      if (!this.YOffsetZero)
        agent.SetFlyTarget(this.m_MoveTargetPosition, this._offsetY);
      Vector3 a = this.m_MoveTargetPosition.WithY(this.m_MoveTargetPosition.y + this._offsetY);
      if ((double) Vector3.Distance(this.m_MoveTargetPosition.WithY(0.0f), agent.position.WithY(0.0f)) < 1.0)
      {
        if (this.YOffsetZero)
          agent.SetFlyTarget(this.m_MoveTargetPosition, 0.0f);
        return true;
      }
      Vector3 vector3 = this.agent.maxSpeed * Time.deltaTime * (a - agent.position) / Vector3.Distance(a, agent.position);
      agent.Move(vector3);
      Quaternion quaternion = Quaternion.LookRotation(a - agent.position);
      ((AIBase) agent).rotation = quaternion;
    }
    else
    {
      if ((Object) agent != (Object) null)
        agent.flyMove = false;
      this.SetDestination(this.m_MoveTargetPosition);
    }
    return false;
  }

  private float GetOffset()
  {
    if (this.OffsetYMax != null && (double) this.OffsetYMax.Value > (double) this.OffsetY.Value)
      return Random.Range(this.OffsetY.Value, this.OffsetYMax.Value);
    SharedFloat offsetY = this.OffsetY;
    return offsetY == null ? 0.0f : offsetY.Value;
  }

  private void SetDestinationIgnoreInter(Vector3 target)
  {
    base.SetDestination(target);
    if (!(this.agent is RichAI agent))
      return;
    agent.SearchPathIgnoreInterval();
  }

  protected override bool SetDestination(Vector3 target)
  {
    base.SetDestination(target);
    this.agent.SearchPath();
    return true;
  }

  public override void OnReset()
  {
    base.OnReset();
    this.m_BeUnit = (EnemyUnit) null;
    this._moveTargetPosition = Vector3.zero;
    this.animMonitor = (AnimatorMonitor) null;
    this.pathGroup = (TDSeekRootGroup) null;
    this.pathPoints = (List<Vector3>) null;
    this.currentPathIndex = 0;
    this._preRunScale = 1f;
    this._noMoveFrame = 0;
    this._lastPos = Vector3.zero;
    this._exitTargetPos = false;
    this._currentIdleTime = 0.0f;
    this._beInterrupt = false;
    this._idleOutTime = false;
    this._offsetY = 0.0f;
    this._beUnitExcelID = 0;
  }
}

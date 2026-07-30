// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Movement.AstarPathfindingProject.Seek
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BehaviorDesigner.Runtime.Util;
using CODEROR.Scripts.Battle.Multiplayer;
using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Character;
using Pathfinding;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.Map;
using TPSData;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Movement.AstarPathfindingProject;

[TaskDescription("A*寻路组件")]
[TaskCategory("A* Movement")]
[BehaviorDesigner.Runtime.Tasks.HelpURL("https://www.opsive.com/support/documentation/behavior-designer-movement-pack/")]
[TaskIcon("Assets/Behavior Designer Movement/Editor/Icons/{SkinColor}SeekIcon.png")]
public class Seek : IAstarAIMovement
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("寻路目标")]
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
  public SharedFloat m_RotationSpeed = (SharedFloat) 10f;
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
  [Header("自定义旋转")]
  public SharedBool NeedSimulateRotation;
  [Header("飞行层Y轴偏移")]
  public SharedFloat OffsetY = (SharedFloat) 0.0f;
  [Header("飞行层Y轴偏移最大值")]
  public SharedFloat OffsetYMax = (SharedFloat) 0.0f;
  [Header("接受npc位置信息")]
  public SharedBool NeedNpcData;
  [Header("飞行使用自己的Y")]
  public SharedBool flyUseSlefY;
  [Header("Speed不影响单位动画速度")]
  public SharedBool NotChange;
  protected BeAIUnit m_BeUnit;
  protected Vector3 m_RotTargetPos;
  protected Vector3 _moveTargetPosition;
  private const float IdleMaxTime = 5f;
  private AnimatorMonitor animMonitor;
  private float _preRunScale = 1f;
  private float _extraTime;
  private IAstarAIMovement.MoveStage _curMoveStage;
  private float _allMoveDis;
  private BeObject _targetObject;
  private int _noMoveFrame;
  private Vector3 _lastPos;
  private bool _exitTargetPos;
  private float _changeTargetPosTime;
  private float _currentIdleTime;
  private bool _beInterrupt;
  private bool _idleOutTime;
  private int _beUnitExcelID;
  private Vector3 _targetPosValue;
  private float _offsetY;
  private NavmeshCut _targetNavmeshCut;
  private static readonly Dictionary<int, List<Seek>> s_UpdateBatches = new Dictionary<int, List<Seek>>();
  private static int s_BatchIndex = 0;
  private int _batchId;
  private float _lastUpdateTime;
  private bool _needsFullUpdate = true;
  private Seek.SeekCache _seekCache;
  private bool _flyFlag;

  protected Vector3 m_MoveTargetPosition
  {
    set => this._moveTargetPosition = value;
    get => this._moveTargetPosition;
  }

  public override void OnAwake()
  {
    base.OnAwake();
    this.m_BeUnit = this.gameObject.GetComponent<BeAIObject>()?.beUnit;
    this.animMonitor = this.gameObject.GetComponent<AnimatorMonitor>();
    if (this.m_BeUnit == null)
      return;
    this._beUnitExcelID = this.m_BeUnit.ExcelID;
  }

  public override void OnStart()
  {
    base.OnStart();
    this._batchId = Seek.s_BatchIndex++ % 8;
    if (!Seek.s_UpdateBatches.ContainsKey(this._batchId))
      Seek.s_UpdateBatches[this._batchId] = new List<Seek>();
    Seek.s_UpdateBatches[this._batchId].Add(this);
    this._seekCache.isValid = false;
    this._lastUpdateTime = Time.time;
    this._offsetY = this.GetOffset();
    this.ResetSeekParamsOnStart();
    this.UpdateMaxSpeedOnStart();
    this.FindComponentOnStart();
    this.UpdateAStarAIOnStart();
    this.SetDestinationOnStart();
    this.GetTargetObjectOnStart();
    this.SetAnimOnStart();
  }

  public override TaskStatus OnUpdate()
  {
    if ((double) GameGlobalManager.GlobalTimeScale == 0.0)
      return TaskStatus.Failure;
    TaskStatus taskStatus;
    if (this.FailureCheck(out taskStatus))
      return taskStatus;
    float time = Time.time;
    float updateInterval = this.GetUpdateInterval(Vector3.Distance(this.transform.position, this.m_MoveTargetPosition));
    if (this.HasArrived())
      return TaskStatus.Success;
    if ((double) time - (double) this._lastUpdateTime < (double) updateInterval && !this._needsFullUpdate)
      return this.LightweightUpdate();
    this._lastUpdateTime = time;
    this._needsFullUpdate = false;
    return this.FullUpdate();
  }

  public override void OnPause(bool paused)
  {
    this.Stop();
    base.OnPause(paused);
  }

  private float GetUpdateInterval(float distance)
  {
    if ((double) distance < 10.0)
      return 0.1f;
    if ((double) distance < 20.0)
      return 0.2f;
    return (double) distance < 40.0 ? 0.5f : 1f;
  }

  private TaskStatus LightweightUpdate()
  {
    if (this._seekCache.isValid)
    {
      this.UpdateAgentData();
      if ((UnityEngine.Object) this.animMonitor != (UnityEngine.Object) null)
      {
        this.animMonitor.SetInRunning(this.isRun.Value);
        this.animMonitor.SetMovingParameter(!this.isRun.Value);
        if (this.m_BeUnit is InteractiveUnit)
          this.agent.maxSpeed = this.speed.Value * this._seekCache.speedMultiplier;
        else
          this.agent.maxSpeed = this.speed.Value * this.m_BeUnit.GetAttrValue(AttributeType.MoveSpd, AttributeStateType.Final, false) * this._seekCache.speedMultiplier;
      }
    }
    this.AfterSeekUpdateAnim();
    return TaskStatus.Running;
  }

  public TaskStatus FullUpdate()
  {
    this._allMoveDis += this.agent.velocity.magnitude * Time.deltaTime;
    if (!Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
      this.RefreshTargetPosWhenCharacterChange();
    BeObject beObject = this.m_BeUnit.DequeueBeAiUnit();
    if ((UnityEngine.Object) beObject != (UnityEngine.Object) null)
    {
      this.targetPos.Value = Vector3.zero;
      this.target = (SharedGameObject) beObject.gameObject;
    }
    if (this.FailureRefreshTargetPos())
      return TaskStatus.Failure;
    this.UpdateSeekCache();
    this.UpdatePerformance();
    this.UpdateAgentData();
    if (this.MoveToPos())
      return TaskStatus.Success;
    this.SimulateRotationTowards(this.m_MoveTargetPosition);
    this.AfterSeekUpdateAnim();
    this.AfterSeekCachePos();
    return TaskStatus.Running;
  }

  private void UpdateSeekCache()
  {
    float time = Time.time;
    this._seekCache.moveStage = this.GetMoveStage(this.enableRotation, this._curMoveStage, this.m_MoveTargetPosition, this._allMoveDis, this.followTargetDistance.Value, this.arriveFollowDistance.Value, this.backAstarDistance.Value, this.followTargetExtraTime.Value, ref this._extraTime);
    this._seekCache.speedMultiplier = this.CalculateSpeedMultiplier();
    this._seekCache.lastTargetPos = this.m_MoveTargetPosition;
    this._seekCache.cacheTime = time;
    this._seekCache.isValid = true;
  }

  private float CalculateSpeedMultiplier()
  {
    float speedMultiplier = 1f;
    switch (this._seekCache.moveStage)
    {
      case IAstarAIMovement.MoveStage.FollowTargetMove:
      case IAstarAIMovement.MoveStage.ArrviedMove:
        speedMultiplier = Mathf.Lerp(1f, this.sideWaySpeedMult, Mathf.Clamp(Vector3.Angle((this.m_RotTargetPos - this.transform.position) with
        {
          y = 0.0f
        }, this.transform.forward), 0.0f, 90f) / 90f);
        break;
    }
    return speedMultiplier;
  }

  private bool FailureCheck(out TaskStatus taskStatus)
  {
    if ((double) GameGlobalManager.GlobalTimeScale == 0.0)
    {
      taskStatus = TaskStatus.Failure;
      return true;
    }
    if (Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
    {
      if (!RoomManagerDemo.IsAiOnThisMachine((BeUnit) this.m_BeUnit))
      {
        taskStatus = TaskStatus.Failure;
        return true;
      }
    }
    else if (this.FailureWithCharacter())
    {
      taskStatus = TaskStatus.Failure;
      return true;
    }
    if (this.FailureWithOwner())
    {
      int num = (UnityEngine.Object) this.gameObject != (UnityEngine.Object) null ? 1 : 0;
      taskStatus = TaskStatus.Failure;
      return true;
    }
    if (this.FailureWithOwnerTimeScaleZero())
    {
      int num = (UnityEngine.Object) this.gameObject != (UnityEngine.Object) null ? 1 : 0;
      this.m_BeUnit.SetStateMachine("STATE_IDLE");
      taskStatus = TaskStatus.Failure;
      return true;
    }
    if (this.FailureNodeLinkInterruptMove())
    {
      int num = (UnityEngine.Object) this.gameObject != (UnityEngine.Object) null ? 1 : 0;
      taskStatus = TaskStatus.Failure;
      return true;
    }
    if (this.FailureWithNoExitTargetPos())
    {
      int num = (UnityEngine.Object) this.gameObject != (UnityEngine.Object) null ? 1 : 0;
      taskStatus = TaskStatus.Failure;
      return true;
    }
    this._idleOutTime = this.FailureIdleTimeOut();
    if (this._idleOutTime)
    {
      this.animMonitor.SetHorizontalMovementParameter(0.0f);
      this.animMonitor.SetForwardMovementParameter(0.0f);
      taskStatus = TaskStatus.Failure;
      return true;
    }
    if (this.SuccessExitState())
    {
      this.m_BeUnit.SetStateMachine("STATE_IDLE");
      taskStatus = TaskStatus.Failure;
      return true;
    }
    if (this.WaitWhenInAir())
    {
      taskStatus = TaskStatus.Running;
      return true;
    }
    taskStatus = TaskStatus.Success;
    return false;
  }

  private bool FailureWithCharacter()
  {
    return !(bool) (UnityEngine.Object) Singleton<CharacterManager>.instance.CharacterObj;
  }

  private bool FailureWithOwner()
  {
    BeAIUnit beUnit = this.m_BeUnit;
    return beUnit == null || beUnit.Invalid();
  }

  private bool FailureWithOwnerTimeScaleZero() => (double) this.m_BeUnit.TimeScale <= 0.0;

  private bool FailureWithNoExitTargetPos() => !this._exitTargetPos;

  private bool SuccessExitState()
  {
    return this.m_BeUnit.HasState(StateFlag.BlockSeek) || this.m_BeUnit.HasState(StateFlag.BeHitState);
  }

  private bool WaitWhenInAir() => this.m_BeUnit.HasState(StateFlag.InAir);

  private void PlayMoveAudio()
  {
    if (this.isRun.Value)
      return;
    Singleton<AudioManager>.instance.PlayEnemyMoveVoice(61250321, this._beUnitExcelID);
  }

  private bool FailureRefreshTargetPos() => !this.RefreshTargetPos(false);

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

  private void UpdatePerformance()
  {
    this.PlayMoveAudio();
    this.UpdateMoveOrRunAnim();
  }

  private void UpdateAgentData()
  {
    if (!this.NotChange.Value)
      this.m_BeUnit.SetAttrValue(AttributeType.RunScale, this.speed.Value);
    float num = this.UpdateMove();
    if (this.m_BeUnit is InteractiveUnit)
      this.agent.maxSpeed = this.speed.Value * num;
    else
      this.agent.maxSpeed = this.speed.Value * this.m_BeUnit.GetAttrValue(AttributeType.MoveSpd, AttributeStateType.Final, false) * num;
    ((RichAI) this.agent).acceleration = this.m_Acceleration.Value;
    ((RichAI) this.agent).rotationSpeed = this.m_RotationSpeed.Value;
  }

  private void UpdateMoveOrRunAnim()
  {
    this.animMonitor.SetInRunning(this.isRun.Value);
    this.animMonitor.SetMovingParameter(!this.isRun.Value);
  }

  private float UpdateMove()
  {
    this._curMoveStage = this.GetMoveStage(this.enableRotation, this._curMoveStage, this.m_MoveTargetPosition, this._allMoveDis, this.followTargetDistance.Value, this.arriveFollowDistance.Value, this.backAstarDistance.Value, this.followTargetExtraTime.Value, ref this._extraTime);
    float num = 1f;
    switch (this._curMoveStage)
    {
      case IAstarAIMovement.MoveStage.FollowTargetMove:
      case IAstarAIMovement.MoveStage.ArrviedMove:
        Vector3 vector3 = (this.m_RotTargetPos - this.transform.position) with
        {
          y = 0.0f
        };
        if (!((RichAI) this.agent).traversingOffMeshLink)
          this.transform.rotation = Quaternion.RotateTowards(this.transform.rotation, Quaternion.LookRotation(vector3), this.followTargetRotation);
        num = Mathf.Lerp(1f, this.sideWaySpeedMult, Mathf.Clamp(Vector3.Angle(vector3, this.transform.forward), 0.0f, 90f) / 90f);
        if (this._flyFlag)
        {
          BehaviorUtility.CancelAstarAIRotation(this.agent, false);
          break;
        }
        BehaviorUtility.CancelAstarAIRotation(this.agent, true);
        break;
      case IAstarAIMovement.MoveStage.AStartMove:
        BehaviorUtility.CancelAstarAIRotation(this.agent, false);
        break;
      default:
        throw new ArgumentOutOfRangeException();
    }
    return num;
  }

  private void RefreshTargetPosWhenCharacterChange()
  {
    SelfObject characterObj = Singleton<CharacterManager>.GetInstance().CharacterObj;
    if (!(this._targetObject is CharacterObject) || characterObj.Equals((object) this._targetObject))
      return;
    this.target.Value = characterObj.gameObject;
    this._targetObject = (BeObject) characterObj;
    this.RefreshTargetPos(false);
  }

  protected void SimulateRotationTowards(Vector3 targetPos)
  {
    if (this.NeedSimulateRotation == null || !this.NeedSimulateRotation.Value)
      return;
    ((AIBase) this.agent).enableRotation = true;
    Vector3 lhs = targetPos - this.transform.position;
    lhs.Normalize();
    Vector3 forward = Vector3.Cross(lhs, Vector3.up);
    if (!(forward != Vector3.zero))
      return;
    this.transform.rotation = Quaternion.RotateTowards(this.transform.rotation, Quaternion.LookRotation(forward), ((RichAI) this.agent).rotationSpeed * Time.deltaTime);
  }

  private void ResetOnEnd()
  {
    if (this.NeedSimulateRotation == null || !this.NeedSimulateRotation.Value)
      return;
    ((AIBase) this.agent).enableRotation = true;
  }

  private void UpdateMaxSpeedOnStart()
  {
    this.agent.maxSpeed = this.speed.Value * this.m_BeUnit.GetAttrValue(AttributeType.MoveSpd, AttributeStateType.Final, false);
  }

  private bool RefreshTargetPos(bool firstEnter)
  {
    if (this.NeedNpcData.Value && this.m_BeUnit is InteractiveUnit beUnit1)
    {
      this._beInterrupt = false;
      INpcData currentNpcData = Singleton<MapManager>.instance.currentNpcData;
      if (currentNpcData != null && currentNpcData.HasNpcState(beUnit1.LevelID, NPCStateType.DontMove) || beUnit1.HasState(StateFlag.InAir))
        return false;
      currentNpcData?.SetNpcState(beUnit1.LevelID, NPCStateType.InMoving);
      if ((currentNpcData != null ? (currentNpcData.GetNpcMoveTargetPos(beUnit1.LevelID, out this._moveTargetPosition) ? 1 : 0) : 0) != 0)
        return true;
    }
    SharedVector3 targetPos1 = this.targetPos;
    int num1;
    if (targetPos1 == null)
    {
      num1 = 1;
    }
    else
    {
      Vector3 vector3 = targetPos1.Value;
      num1 = 0;
    }
    int num2 = num1 != 0 ? 1 : (this.targetPos.Value.Equals(Vector3.zero) ? 1 : 0);
    if (num2 != 0 && !(bool) (UnityEngine.Object) this.target.Value)
      this.target.Value = Singleton<GameGlobalManager>.instance.Character.gameObject;
    if ((bool) (UnityEngine.Object) this.target.Value)
    {
      this.m_RotTargetPos = this.target.Value.transform.position;
    }
    else
    {
      SharedVector3 targetPos2 = this.targetPos;
      this.m_RotTargetPos = targetPos2 != null ? targetPos2.Value : Vector3.zero;
    }
    if (num2 == 0)
    {
      if (firstEnter)
      {
        bool isFly = this.m_BeUnit.HasFlag(AIFlag.CanFly);
        RichAI agent = (RichAI) this.agent;
        Vector3 targetPos3 = this.targetPos.Value;
        Vector3 position = this.transform.position;
        int num3 = isFly ? 1 : 0;
        SharedBool flyUseSlefY = this.flyUseSlefY;
        int num4 = flyUseSlefY != null ? (flyUseSlefY.Value ? 1 : 0) : 0;
        ref Vector3 local1 = ref this._moveTargetPosition;
        ref bool local2 = ref this._beInterrupt;
        ((IAstarAI) agent).GetAstarReachablePos(targetPos3, position, num3 != 0, num4 != 0, out local1, out local2);
        this._targetPosValue = this.m_MoveTargetPosition.AstarPosFixed(isFly);
        return true;
      }
      this.m_MoveTargetPosition = this._targetPosValue;
      this._beInterrupt = false;
      return true;
    }
    this._targetObject = GameObjectExtensions.GetCachedComponent<BeObject>(this.target.Value);
    BeUnit beUnit2 = this._targetObject.beUnit;
    if (beUnit2 != null && beUnit2.IsDead)
      return false;
    this._targetNavmeshCut = GameObjectExtensions.GetCachedComponent<NavmeshCut>(this.target.Value);
    RichAI agent1 = (RichAI) this.agent;
    Vector3 position1 = this.target.Value.transform.position;
    Vector3 position2 = this.transform.position;
    int num5 = this.m_BeUnit.HasFlag(AIFlag.CanFly) ? 1 : 0;
    SharedBool flyUseSlefY1 = this.flyUseSlefY;
    int num6 = flyUseSlefY1 != null ? (flyUseSlefY1.Value ? 1 : 0) : 0;
    ref Vector3 local3 = ref this._moveTargetPosition;
    ref bool local4 = ref this._beInterrupt;
    int num7 = (UnityEngine.Object) this._targetNavmeshCut != (UnityEngine.Object) null ? 1 : 0;
    return ((IAstarAI) agent1).GetAstarReachablePos(position1, position2, num5 != 0, num6 != 0, out local3, out local4, hasNavMeshCut: num7 != 0);
  }

  private float GetOffset()
  {
    if (this.OffsetYMax != null && (double) this.OffsetYMax.Value > (double) this.OffsetY.Value)
      return UnityEngine.Random.Range(this.OffsetY.Value, this.OffsetYMax.Value);
    SharedFloat offsetY = this.OffsetY;
    return offsetY == null ? 0.0f : offsetY.Value;
  }

  public override void OnReset()
  {
    base.OnReset();
    this._seekCache.isValid = false;
    this._seekCache.speedMultiplier = 1f;
    this._seekCache.lastTargetPos = Vector3.zero;
    this._seekCache.moveStage = IAstarAIMovement.MoveStage.FollowTargetMove;
    this._seekCache.cacheTime = 0.0f;
    this._needsFullUpdate = true;
    this._lastUpdateTime = 0.0f;
  }

  private bool FailureNodeLinkInterruptMove()
  {
    if (!this.m_BeUnit.beObject.nodeLinkCanTraverse)
    {
      if (this.m_BeUnit is EnemyUnit beUnit && beUnit.EmyInSkill())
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
    if ((double) (this._lastPos - this.m_BeUnit.beObject.CachedTransform.position).magnitude <= 1.0 / 150.0)
      return (double) Time.time - (double) this._currentIdleTime > 5.0;
    this._currentIdleTime = Time.time;
    return false;
  }

  protected override bool HasArrived()
  {
    float valueOrDefault = this.m_BeUnit?.beObject?.GetFlyDisOffset() ?? 0;
    if ((UnityEngine.Object) this._targetObject == (UnityEngine.Object) null)
      this._targetObject = this.target.Value.TryGetBeObject();
    if ((UnityEngine.Object) this._targetObject != (UnityEngine.Object) null)
      valueOrDefault += this._targetObject.GetBeObjectDisOffset();
    return (double) (this.transform.position - this.m_MoveTargetPosition.WithY(this.m_MoveTargetPosition.y + this._offsetY)).magnitude < (double) this.arriveDistance.Value + (double) valueOrDefault;
  }

  public override void OnEnd()
  {
    base.OnEnd();
    if (Seek.s_UpdateBatches.ContainsKey(this._batchId))
      Seek.s_UpdateBatches[this._batchId].Remove(this);
    this.m_BeUnit?.SetAttrValue(AttributeType.RunScale, this._preRunScale);
    this.m_BeUnit?.SetStateMachine("STATE_IDLE");
    this.ResetOnEnd();
    if ((bool) (UnityEngine.Object) this.animMonitor)
    {
      this.MoveToIdle();
      BeAIUnit beUnit = this.m_BeUnit;
      if ((beUnit != null ? ((double) beUnit.TimeScale <= 0.0 ? 1 : 0) : 0) == 0)
      {
        SharedBool endToIdle = this.EndToIdle;
        if ((endToIdle != null ? (endToIdle.Value ? 1 : 0) : 0) == 0)
          goto label_10;
      }
      this.animMonitor.ToNormal();
    }
label_10:
    this._targetObject = (BeObject) null;
  }

  private void MoveToIdle()
  {
    BeAIUnit beUnit = this.m_BeUnit;
    if ((beUnit != null ? ((double) beUnit.TimeScale <= 0.0 ? 1 : 0) : 0) == 0)
    {
      SharedBool endToIdle = this.EndToIdle;
      if ((endToIdle != null ? (endToIdle.Value ? 1 : 0) : 0) == 0)
        return;
    }
    this.animMonitor.SetHorizontalMovementParameter(0.0f);
    this.animMonitor.SetForwardMovementParameter(0.0f);
  }

  private void UpdateAStarAIOnStart()
  {
    BehaviorUtility.SetAstarAIRotation(this.agent, this.enableRotation, this.slowWhenNotFacing, this.m_RotationSpeed.Value);
  }

  private void GetTargetObjectOnStart()
  {
    if (!((UnityEngine.Object) this.target.Value != (UnityEngine.Object) null))
      return;
    this._targetObject = GameObjectExtensions.GetCachedComponent<BeObject>(this.target.Value);
  }

  private void SetAnimOnStart()
  {
    if (!((UnityEngine.Object) this.animMonitor != (UnityEngine.Object) null))
      return;
    this.animMonitor.SetInMoveStart(!this.isRun.Value);
  }

  private void SetDestinationOnStart()
  {
    Vector3 moveTargetPosition = this.m_MoveTargetPosition;
    this._exitTargetPos = this.RefreshTargetPos(true);
    if (!this._exitTargetPos)
      return;
    BeAIUnit beUnit = this.m_BeUnit;
    if ((beUnit != null ? ((double) beUnit.TimeScale <= 0.0 ? 1 : 0) : 0) != 0)
      return;
    if (this._beInterrupt && this._idleOutTime && (double) (this.m_MoveTargetPosition - moveTargetPosition).magnitude < 0.10000000149011612)
    {
      this._exitTargetPos = false;
    }
    else
    {
      this._idleOutTime = false;
      this._lastPos = Vector3.zero;
      this.MoveToPos();
      if ((double) this.backAstarDistance.Value > (double) this.arriveFollowDistance.Value)
        return;
      this.backAstarDistance.Value = this.arriveFollowDistance.Value * 2f;
    }
  }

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

  private bool MoveToPos()
  {
    this._flyFlag = this.isFly;
    RichAI agent = (RichAI) this.agent;
    if (this.YOffsetZero && (double) agent.OffsetY <= 0.0)
      this._flyFlag = false;
    if (this._flyFlag)
    {
      if ((UnityEngine.Object) agent != (UnityEngine.Object) null)
      {
        agent.StopMove();
        agent.flyMove = true;
        agent.enableRotation = true;
        agent.updateRotation = false;
        if (!this.YOffsetZero)
          agent.SetFlyTarget(this.m_MoveTargetPosition, this._offsetY);
        this.m_MoveTargetPosition.WithY(this.m_MoveTargetPosition.y + this._offsetY);
        if ((double) Vector3.Distance(this.m_MoveTargetPosition.WithY(0.0f), agent.position.WithY(0.0f)) < 1.0)
        {
          if (this.YOffsetZero)
            agent.SetFlyTarget(this.m_MoveTargetPosition, 0.0f);
          return true;
        }
      }
    }
    else
    {
      if (this.agent != null)
        agent.flyMove = false;
      this.SetDestination(this.m_MoveTargetPosition);
    }
    return false;
  }

  private void FindComponentOnStart()
  {
    if ((UnityEngine.Object) this.animMonitor == (UnityEngine.Object) null)
      this.animMonitor = GameObjectExtensions.GetCachedComponent<AnimatorMonitor>(this.gameObject);
    if (this._beUnitExcelID != 0)
      return;
    this.m_BeUnit = this.gameObject.GetComponent<BeAIObject>()?.beUnit;
    if (this.m_BeUnit == null)
      return;
    this._beUnitExcelID = this.m_BeUnit.ExcelID;
  }

  private void ResetSeekParamsOnStart()
  {
    this._curMoveStage = IAstarAIMovement.MoveStage.FollowTargetMove;
    this._currentIdleTime = Time.time;
    this._extraTime = 0.0f;
    this._allMoveDis = 0.0f;
    this._noMoveFrame = 0;
    BeAIUnit beUnit = this.m_BeUnit;
    // ISSUE: explicit non-virtual call
    this._preRunScale = beUnit?.GetAttrValue(AttributeType.RunScale, AttributeStateType.Final, false) ?? 1f;
  }

  private void ChangeSeekTargetEvent(BeAIUnit beAIUnit)
  {
    if (beAIUnit == null || !((UnityEngine.Object) beAIUnit.beObject != (UnityEngine.Object) null))
      return;
    this.targetPos.Value = Vector3.zero;
    this.target = (SharedGameObject) beAIUnit.beObject.gameObject;
  }

  private struct SeekCache
  {
    public float speedMultiplier;
    public Vector3 lastTargetPos;
    public IAstarAIMovement.MoveStage moveStage;
    public float cacheTime;
    public bool isValid;
  }
}

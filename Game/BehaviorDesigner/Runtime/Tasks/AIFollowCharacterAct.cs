// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.AIFollowCharacterAct
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Character;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;



#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("跟随玩家")]
[TaskCategory("RORCustom/非寻路跟随组件")]
public class AIFollowCharacterAct : Action
{
  [Header("是否缓冲移动")]
  public SharedBool m_AccelerateMove;
  [Header("偏移空间类型")]
  public UnityEngine.Space m_SpaceType;
  [Header("偏移向量")]
  public SharedVector3 m_OffsetDir;
  [Header("每秒跟随速度")]
  public SharedFloat m_MoveSpd;
  [Header("每秒加速度")]
  public SharedFloat m_SpdAccelerate;
  [Header("距离阈值(大于加速小于减速)")]
  public SharedFloat m_DisThreshold;
  [Header("是否只跟随创建者")]
  public SharedBool m_JustFollowCreatorUnit;
  [Header("跟随的挂点类型")]
  public SharedPointType pointType;
  [Header("动态目标")]
  public SharedGameObject Target;
  [Header("到达停止追踪")]
  public SharedFloat ArrivedStopDistance = -1f;
  [Header("同步跟随者动画")]
  public SharedBool FollowOriginalUnitAnimator;
  private CharacterObject creatorCharacter;
  private BeAIObject aiObject;
  private float acceleVal;
  private Transform followObj;
  private BeObject lastChara;
  private TPSData.PointType lastpointType;
  private GameObject followSph;
  private Vector3 targetPos;
  private BeObject targetBeObject;
  private bool _register;
  private BeUnit _originalCreator;
  private static readonly HashSet<AIFollowCharacterAct> _activeInstances = new HashSet<AIFollowCharacterAct>();
  private static bool _globalHandlerRegistered = false;
  private TaskStatus hasArrive;

  public override void OnStart()
  {
    this.lastChara = (BeObject) null;
    this.aiObject = this.Owner.GetComponent<BeAIObject>();
    this.acceleVal = 0.0f;
    if (this.Target == null || (UnityEngine.Object) this.Target.Value == (UnityEngine.Object) null)
    {
      if (RoomManagerDemo.IsInRoom)
      {
        if ((UnityEngine.Object) this.aiObject != (UnityEngine.Object) null && this.aiObject.beUnit != null && this.aiObject.beUnit.OriginalCreator != null)
        {
          this.targetBeObject = this.aiObject.beUnit.OriginalCreator.beObject;
        }
        else
        {
          this.targetBeObject = (BeObject) Singleton<CharacterManager>.instance.CharacterObj;
          LogManager.LogError("AI跟随组件: 创建者为空，使用默认角色对象");
        }
      }
      else
        this.targetBeObject = (BeObject) Singleton<CharacterManager>.instance.CharacterObj;
    }
    else
      this.targetBeObject = this.Target.Value.gameObject.TryGetBeObject();
    if ((UnityEngine.Object) this.targetBeObject != (UnityEngine.Object) null && this.targetBeObject is CharacterObject)
    {
      this._register = true;
      AIFollowCharacterAct._activeInstances.Add(this);
      if (!AIFollowCharacterAct._globalHandlerRegistered)
      {
        Opsive.Shared.Events.EventHandler.RegisterEvent<CharacterObject>("CharAfterRefreshIK", new Action<CharacterObject>(AIFollowCharacterAct.OnGlobalRefreshIK));
        AIFollowCharacterAct._globalHandlerRegistered = true;
      }
    }
    this.creatorCharacter = this.targetBeObject as CharacterObject;
    this.hasArrive = TaskStatus.Running;
  }

  public override TaskStatus OnUpdate()
  {
    if (!(bool) (UnityEngine.Object) this.aiObject || this.aiObject.beUnit.Invalid())
      return TaskStatus.Failure;
    BeObject follow = this.targetBeObject;
    if ((this.Target == null || (UnityEngine.Object) this.Target.Value == (UnityEngine.Object) null) && (UnityEngine.Object) this.creatorCharacter != (UnityEngine.Object) null && !this.creatorCharacter.beUnit.IsNetworkedPlayer())
      follow = (BeObject) this.creatorCharacter;
    if ((UnityEngine.Object) follow == (UnityEngine.Object) null || follow.beUnit == null || follow.beUnit.Invalid() || this.m_JustFollowCreatorUnit.Value && !follow.Equals((object) this.creatorCharacter))
      return TaskStatus.Failure;
    if (!follow.Equals((object) this.lastChara))
    {
      this.lastChara = follow;
      GameObject pointGameObject = follow.GetPointGameObject(this.pointType.Value);
      if ((UnityEngine.Object) pointGameObject == (UnityEngine.Object) null)
        return TaskStatus.Failure;
      this.followObj = pointGameObject.transform;
    }
    if (this.lastpointType != this.pointType.Value)
    {
      GameObject pointGameObject = follow.GetPointGameObject(this.pointType.Value);
      if ((UnityEngine.Object) pointGameObject == (UnityEngine.Object) null)
        return TaskStatus.Failure;
      this.followObj = pointGameObject.transform;
    }
    if (!this._register)
      this.RefreshIKAfter(this.targetBeObject);
    if ((UnityEngine.Object) this.followObj == (UnityEngine.Object) null)
    {
      this.hasArrive = TaskStatus.Failure;
      return this.hasArrive;
    }
    if ((double) this.ArrivedStopDistance.Value >= 0.0)
      return this.hasArrive;
    if (this.FollowOriginalUnitAnimator.Value && (UnityEngine.Object) follow != (UnityEngine.Object) null && (UnityEngine.Object) follow.AnimatorMonitor != (UnityEngine.Object) null)
      this.FollowOriginalAnimator(follow);
    this.hasArrive = TaskStatus.Running;
    return this.hasArrive;
  }

  private void FollowOriginalAnimator(BeObject follow)
  {
    this.aiObject.AnimatorMonitor.SetMovingParameter(follow.AnimatorMonitor.HasFlag(AnimatorMonitor.AnimatorState.InMoving));
    this.aiObject.AnimatorMonitor.SetMovingParameter(follow.AnimatorMonitor.HasFlag(AnimatorMonitor.AnimatorState.InRunning));
    this.aiObject.AnimatorMonitor.SetInCombat(follow.AnimatorMonitor.HasFlag(AnimatorMonitor.AnimatorState.InCombat));
    this.aiObject.AnimatorMonitor.SetJump(follow.AnimatorMonitor.HasFlag(AnimatorMonitor.AnimatorState.InJump));
    this.aiObject.AnimatorMonitor.SetFall(follow.AnimatorMonitor.HasFlag(AnimatorMonitor.AnimatorState.InFall));
    this.aiObject.AnimatorMonitor.SetHorizontalMovementParameter(follow.AnimatorMonitor.HorizontalMovement);
    this.aiObject.AnimatorMonitor.SetForwardMovementParameter(follow.AnimatorMonitor.ForwardMovement);
  }

  private void RefreshIKAfter(BeObject chara)
  {
    if (!(bool) (UnityEngine.Object) this.followObj || !(bool) (UnityEngine.Object) this.Owner)
      return;
    float num1 = this.aiObject.beUnit.BeUnitTimeScale();
    SharedVector3 offsetDir = this.m_OffsetDir;
    Vector3 direction = offsetDir != null ? offsetDir.Value : Vector3.zero;
    if (this.m_SpaceType == UnityEngine.Space.Self)
      direction = this.followObj.TransformDirection(direction);
    Vector3 b = this.followObj.position + direction;
    Transform transform = this.Owner.transform;
    Vector3 position = transform.position;
    float num2 = Vector3.Distance(position, b);
    SharedBool accelerateMove = this.m_AccelerateMove;
    int num3 = accelerateMove != null ? (accelerateMove.Value ? 1 : 0) : 0;
    SharedFloat spdAccelerate = this.m_SpdAccelerate;
    float num4 = spdAccelerate != null ? spdAccelerate.Value : 0.0f;
    SharedFloat disThreshold = this.m_DisThreshold;
    float num5 = disThreshold != null ? disThreshold.Value : 0.0f;
    SharedFloat moveSpd = this.m_MoveSpd;
    float num6 = moveSpd != null ? moveSpd.Value : 0.0f;
    if (num3 == 0)
      this.acceleVal = 0.0f;
    else if ((double) num2 > (double) num5)
    {
      this.acceleVal += num4 * num1;
    }
    else
    {
      this.acceleVal -= num4 * num1;
      this.acceleVal = Mathf.Max(0.0f, this.acceleVal);
    }
    float num7 = (num6 + this.acceleVal) * num1 * Time.deltaTime;
    Vector3 vector3 = Vector3.Lerp(position, b, num7 / num2);
    this.lastpointType = this.pointType.Value;
    Vector3 self = vector3;
    if (!self.IsNaN())
      transform.position = self;
    if ((double) this.ArrivedStopDistance.Value < 0.0 || (double) num2 > (double) this.ArrivedStopDistance.Value)
      return;
    this.hasArrive = TaskStatus.Success;
  }

  private static void OnGlobalRefreshIK(CharacterObject chara)
  {
    foreach (AIFollowCharacterAct activeInstance in AIFollowCharacterAct._activeInstances)
      activeInstance.RefreshIKAfter((BeObject) chara);
  }

  public override void OnEnd()
  {
    this.acceleVal = 0.0f;
    this.followObj = (Transform) null;
    if (!this._register)
      return;
    AIFollowCharacterAct._activeInstances.Remove(this);
    this._register = false;
    if (AIFollowCharacterAct._activeInstances.Count != 0 || !AIFollowCharacterAct._globalHandlerRegistered)
      return;
    Opsive.Shared.Events.EventHandler.UnregisterEvent<CharacterObject>("CharAfterRefreshIK", new Action<CharacterObject>(AIFollowCharacterAct.OnGlobalRefreshIK));
    AIFollowCharacterAct._globalHandlerRegistered = false;
  }

  public override void OnReset()
  {
    base.OnReset();
    this.aiObject = (BeAIObject) null;
    this.acceleVal = 0.0f;
    this.followObj = (Transform) null;
    this.lastChara = (BeObject) null;
    this.lastpointType = TPSData.PointType.Null;
    this.followSph = (GameObject) null;
    this.targetPos = Vector3.zero;
    this.targetBeObject = (BeObject) null;
    this._register = false;
    this._originalCreator = (BeUnit) null;
    this.hasArrive = TaskStatus.Inactive;
    this.creatorCharacter = (CharacterObject) null;
  }
}

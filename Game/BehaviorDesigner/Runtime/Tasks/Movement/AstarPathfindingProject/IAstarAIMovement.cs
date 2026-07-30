// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Movement.AstarPathfindingProject.IAstarAIMovement
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Pathfinding;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Movement.AstarPathfindingProject;

public abstract class IAstarAIMovement : BehaviorDesigner.Runtime.Tasks.Movement.Movement
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The speed of the agent")]
  public SharedFloat speed = (SharedFloat) 10f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The agent has arrived when the destination is less than the specified amount")]
  public SharedFloat arriveDistance = (SharedFloat) 2f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Should the NavMeshAgent be stopped when the task ends?")]
  public SharedBool stopOnTaskEnd = (SharedBool) true;
  public bool use2DMovement;
  protected IAstarAI agent;
  protected PathState pathState;

  public override void OnAwake() => this.agent = this.gameObject.GetComponent<IAstarAI>();

  public override void OnStart() => this.agent.maxSpeed = this.speed.Value;

  protected override bool SetDestination(Vector3 target)
  {
    this.agent.canSearch = true;
    this.agent.canMove = true;
    this.agent.destination = target;
    return true;
  }

  protected override Vector3 Velocity() => this.agent.velocity;

  protected override void UpdateRotation(bool update)
  {
  }

  protected bool SamplePosition(Vector3 position)
  {
    return AstarPath.active.GetNearest(position).node.Walkable;
  }

  protected override bool HasPath() => this.agent.hasPath;

  protected override void Stop()
  {
    this.agent.destination = this.transform.position;
    this.agent.canMove = false;
    this.agent.canSearch = false;
  }

  protected override bool HasArrived()
  {
    return (double) (this.transform.position - this.agent.destination).magnitude < (double) this.arriveDistance.Value;
  }

  public override void OnEnd()
  {
    if (!this.stopOnTaskEnd.Value)
      return;
    this.Stop();
  }

  public override void OnReset()
  {
  }

  protected IAstarAIMovement.MoveStage GetMoveStage(
    bool enableRotation,
    IAstarAIMovement.MoveStage curMoveStage,
    Vector3 targetPos,
    float hadMoveDis,
    float followTargetDistance,
    float arriveFollowDistance,
    float backAstarFollowDis,
    float followTargetExtraTime,
    ref float extraTime)
  {
    if (!enableRotation)
      return IAstarAIMovement.MoveStage.FollowTargetMove;
    float num = Vector3.Distance(targetPos, this.Owner.transform.position);
    switch (curMoveStage)
    {
      case IAstarAIMovement.MoveStage.ArrviedMove:
        return (double) num < (double) backAstarFollowDis ? IAstarAIMovement.MoveStage.ArrviedMove : IAstarAIMovement.MoveStage.AStartMove;
      case IAstarAIMovement.MoveStage.AStartMove:
        return (double) num >= (double) arriveFollowDistance ? IAstarAIMovement.MoveStage.AStartMove : IAstarAIMovement.MoveStage.ArrviedMove;
      default:
        if ((double) extraTime > 0.0)
          return (double) Time.time - (double) extraTime <= (double) followTargetExtraTime ? IAstarAIMovement.MoveStage.FollowTargetMove : IAstarAIMovement.MoveStage.AStartMove;
        if ((double) hadMoveDis > (double) followTargetDistance)
          extraTime = Time.time;
        return IAstarAIMovement.MoveStage.FollowTargetMove;
    }
  }

  public enum MoveStage
  {
    [BehaviorDesigner.Runtime.Tasks.Tooltip("未触发过A* 追踪人物朝向初始阶段")] FollowTargetMove,
    [BehaviorDesigner.Runtime.Tasks.Tooltip("触发过A*，但是距离不满足时退回为此状态")] ArrviedMove,
    [BehaviorDesigner.Runtime.Tasks.Tooltip("a*追踪阶段")] AStartMove,
  }
}

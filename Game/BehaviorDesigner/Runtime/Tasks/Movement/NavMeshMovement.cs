// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Movement.NavMeshMovement
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.AI;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Movement;

public abstract class NavMeshMovement : BehaviorDesigner.Runtime.Tasks.Movement.Movement
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The speed of the agent")]
  public SharedFloat speed = (SharedFloat) 10f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The angular speed of the agent")]
  public SharedFloat angularSpeed = (SharedFloat) 120f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The agent has arrived when the destination is less than the specified amount. This distance should be greater than or equal to the NavMeshAgent StoppingDistance.")]
  public SharedFloat arriveDistance = (SharedFloat) 0.2f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Should the NavMeshAgent be stopped when the task ends?")]
  public SharedBool stopOnTaskEnd = (SharedBool) true;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Should the NavMeshAgent rotation be updated when the task ends?")]
  public SharedBool updateRotation = (SharedBool) true;
  protected NavMeshAgent navMeshAgent;
  private bool startUpdateRotation;

  public override void OnAwake() => this.navMeshAgent = this.GetComponent<NavMeshAgent>();

  public override void OnStart()
  {
    this.navMeshAgent.speed = this.speed.Value;
    this.navMeshAgent.angularSpeed = this.angularSpeed.Value;
    this.navMeshAgent.isStopped = false;
    this.startUpdateRotation = this.navMeshAgent.updateRotation;
    this.UpdateRotation(this.updateRotation.Value);
  }

  protected override bool SetDestination(Vector3 destination)
  {
    this.navMeshAgent.isStopped = false;
    return this.navMeshAgent.SetDestination(destination);
  }

  protected override void UpdateRotation(bool update)
  {
    this.navMeshAgent.updateRotation = update;
    this.navMeshAgent.updateUpAxis = update;
  }

  protected override bool HasPath()
  {
    return this.navMeshAgent.hasPath && (double) this.navMeshAgent.remainingDistance > (double) this.arriveDistance.Value;
  }

  protected override Vector3 Velocity() => this.navMeshAgent.velocity;

  protected bool SamplePosition(Vector3 position)
  {
    return NavMesh.SamplePosition(position, out NavMeshHit navMeshHit, this.navMeshAgent.height * 2f, -1);
  }

  protected override bool HasArrived()
  {
    return (!this.navMeshAgent.pathPending ? (double) this.navMeshAgent.remainingDistance : double.PositiveInfinity) <= (double) this.arriveDistance.Value;
  }

  protected override void Stop()
  {
    this.UpdateRotation(this.startUpdateRotation);
    if (!this.navMeshAgent.hasPath)
      return;
    this.navMeshAgent.isStopped = true;
  }

  public override void OnEnd()
  {
    if (this.stopOnTaskEnd.Value)
      this.Stop();
    else
      this.UpdateRotation(this.startUpdateRotation);
  }

  public override void OnBehaviorComplete() => this.Stop();

  public override void OnReset()
  {
  }
}

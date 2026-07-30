// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Movement.NavMeshGroupMovement
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.AI;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Movement;

public abstract class NavMeshGroupMovement : GroupMovement
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("All of the agents")]
  public SharedGameObject[] agents;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The speed of the agents")]
  public SharedFloat speed = (SharedFloat) 10f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The angular speed of the agents")]
  public SharedFloat angularSpeed = (SharedFloat) 120f;
  private NavMeshAgent[] navMeshAgents;
  protected Transform[] transforms;

  public override void OnStart()
  {
    this.navMeshAgents = new NavMeshAgent[this.agents.Length];
    this.transforms = new Transform[this.agents.Length];
    for (int index = 0; index < this.agents.Length; ++index)
    {
      this.transforms[index] = this.agents[index].Value.transform;
      this.navMeshAgents[index] = this.agents[index].Value.GetComponent<NavMeshAgent>();
      this.navMeshAgents[index].speed = this.speed.Value;
      this.navMeshAgents[index].angularSpeed = this.angularSpeed.Value;
      this.navMeshAgents[index].isStopped = false;
    }
  }

  protected override bool SetDestination(int index, Vector3 target)
  {
    return this.navMeshAgents[index].destination == target || this.navMeshAgents[index].SetDestination(target);
  }

  protected override Vector3 Velocity(int index) => this.navMeshAgents[index].velocity;

  public override void OnEnd()
  {
    for (int index = 0; index < this.navMeshAgents.Length; ++index)
    {
      if ((Object) this.navMeshAgents[index] != (Object) null)
        this.navMeshAgents[index].isStopped = true;
    }
  }

  public override void OnReset()
  {
    base.OnReset();
    this.navMeshAgents = (NavMeshAgent[]) null;
    this.transforms = (Transform[]) null;
  }
}

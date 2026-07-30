// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Movement.AstarPathfindingProject.IAstarAIGroupMovement
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Pathfinding;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Movement.AstarPathfindingProject;

public abstract class IAstarAIGroupMovement : GroupMovement
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("All of the agents")]
  public SharedGameObject[] agents;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The speed of the agents")]
  public SharedFloat speed = (SharedFloat) 10f;
  protected IAstarAI[] aStarAgents;
  protected Transform[] transforms;

  public override void OnStart()
  {
    this.aStarAgents = new IAstarAI[this.agents.Length];
    this.transforms = new Transform[this.agents.Length];
    for (int index = 0; index < this.agents.Length; ++index)
    {
      this.aStarAgents[index] = this.agents[index].Value.GetComponent<IAstarAI>();
      this.transforms[index] = this.agents[index].Value.transform;
      this.aStarAgents[index].maxSpeed = this.speed.Value;
    }
  }

  protected override bool SetDestination(int index, Vector3 target)
  {
    this.aStarAgents[index].destination = target;
    this.aStarAgents[index].canMove = true;
    return true;
  }

  protected override Vector3 Velocity(int index) => this.aStarAgents[index].velocity;

  public override void OnEnd()
  {
    for (int index = 0; index < this.agents.Length; ++index)
    {
      this.aStarAgents[index].destination = this.transform.position;
      this.aStarAgents[index].canMove = false;
    }
  }

  public override void OnReset()
  {
  }
}

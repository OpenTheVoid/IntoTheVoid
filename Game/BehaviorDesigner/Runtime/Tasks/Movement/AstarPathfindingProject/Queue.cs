// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Movement.AstarPathfindingProject.Queue
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Movement.AstarPathfindingProject;

[TaskDescription("Queue in a line with the A* Pathfinding Project.")]
[TaskCategory("A* Movement/Not Implement")]
[BehaviorDesigner.Runtime.Tasks.HelpURL("https://www.opsive.com/support/documentation/behavior-designer-movement-pack/")]
[TaskIcon("Assets/Behavior Designer Movement/Editor/Icons/{SkinColor}QueueIcon.png")]
public class Queue : IAstarAIGroupMovement
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Agents less than this distance apart are neighbors")]
  public SharedFloat neighborDistance = (SharedFloat) 10f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The distance that the agents should be separated")]
  public SharedFloat separationDistance = (SharedFloat) 2f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The distance the the agent should look ahead to see if another agent is in the way")]
  public SharedFloat maxQueueAheadDistance = (SharedFloat) 2f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The radius that the agent should check to see if another agent is in the way")]
  public SharedFloat maxQueueRadius = (SharedFloat) 20f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The multiplier to slow down if an agent is in front of the current agent")]
  public SharedFloat slowDownSpeed = (SharedFloat) 0.15f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The target to seek towards")]
  public SharedGameObject target;

  public override TaskStatus OnUpdate()
  {
    for (int index = 0; index < this.agents.Length; ++index)
    {
      if (this.AgentAhead(index))
        this.SetDestination(index, this.transforms[index].position + this.transforms[index].forward * this.slowDownSpeed.Value + this.DetermineSeparation(index));
      else
        this.SetDestination(index, this.target.Value.transform.position);
    }
    return TaskStatus.Running;
  }

  private bool AgentAhead(int index)
  {
    Vector3 vector3 = this.Velocity(index) * this.maxQueueAheadDistance.Value;
    for (int index1 = 0; index1 < this.agents.Length; ++index1)
    {
      if (index != index1 && (double) Vector3.SqrMagnitude(vector3 - this.transforms[index1].position) < (double) this.maxQueueRadius.Value)
        return true;
    }
    return false;
  }

  private Vector3 DetermineSeparation(int agentIndex)
  {
    Vector3 zero = Vector3.zero;
    int num = 0;
    Transform transform = this.transforms[agentIndex];
    for (int index = 0; index < this.agents.Length; ++index)
    {
      if (agentIndex != index && (double) Vector3.SqrMagnitude(this.transforms[index].position - transform.position) < (double) this.neighborDistance.Value)
      {
        zero += this.transforms[index].position - transform.position;
        ++num;
      }
    }
    return num == 0 ? Vector3.zero : (zero / (float) num * -1f).normalized * this.separationDistance.Value;
  }

  public override void OnReset() => base.OnReset();
}

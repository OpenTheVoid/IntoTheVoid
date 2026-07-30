// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Movement.LeaderFollow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.AI;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Movement;

[TaskDescription("Follow the leader using the Unity NavMesh.")]
[TaskCategory("Movement")]
[BehaviorDesigner.Runtime.Tasks.HelpURL("https://www.opsive.com/support/documentation/behavior-designer-movement-pack/")]
[TaskIcon("Assets/Behavior Designer Movement/Editor/Icons/{SkinColor}LeaderFollowIcon.png")]
public class LeaderFollow : NavMeshGroupMovement
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Agents less than this distance apart are neighbors")]
  public SharedFloat neighborDistance = (SharedFloat) 10f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("How far behind the leader the agents should follow the leader")]
  public SharedFloat leaderBehindDistance = (SharedFloat) 2f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The distance that the agents should be separated")]
  public SharedFloat separationDistance = (SharedFloat) 2f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The agent is getting too close to the front of the leader if they are within the aheadDistance")]
  public SharedFloat aheadDistance = (SharedFloat) 2f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The leader to follow")]
  public SharedGameObject leader;
  private Transform leaderTransform;
  private NavMeshAgent leaderAgent;

  public override void OnStart()
  {
    this.leaderTransform = this.leader.Value.transform;
    this.leaderAgent = this.leader.Value.GetComponent<NavMeshAgent>();
    base.OnStart();
  }

  public override TaskStatus OnUpdate()
  {
    Vector3 vector3 = this.LeaderBehindPosition();
    for (int index = 0; index < this.agents.Length; ++index)
    {
      if (this.LeaderLookingAtAgent(index) && (double) Vector3.Magnitude(this.leaderTransform.position - this.transforms[index].position) < (double) this.aheadDistance.Value)
        this.SetDestination(index, this.transforms[index].position + (this.transforms[index].position - this.leaderTransform.position).normalized * this.aheadDistance.Value);
      else
        this.SetDestination(index, vector3 + this.DetermineSeparation(index));
    }
    return TaskStatus.Running;
  }

  private Vector3 LeaderBehindPosition()
  {
    return this.leaderTransform.position + (-this.leaderAgent.velocity).normalized * this.leaderBehindDistance.Value;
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

  public bool LeaderLookingAtAgent(int agentIndex)
  {
    return (double) Vector3.Dot(this.leaderTransform.forward, this.transforms[agentIndex].forward) < -0.5;
  }

  public override void OnReset()
  {
    base.OnReset();
    this.leaderTransform = (Transform) null;
    this.leaderAgent = (NavMeshAgent) null;
  }
}

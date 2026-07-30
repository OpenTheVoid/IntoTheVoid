// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Movement.Patrol
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Movement;

[TaskDescription("Patrol around the specified waypoints using the Unity NavMesh.")]
[TaskCategory("Movement")]
[BehaviorDesigner.Runtime.Tasks.HelpURL("https://www.opsive.com/support/documentation/behavior-designer-movement-pack/")]
[TaskIcon("Assets/Behavior Designer Movement/Editor/Icons/{SkinColor}PatrolIcon.png")]
public class Patrol : NavMeshMovement
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Should the agent patrol the waypoints randomly?")]
  public SharedBool randomPatrol = (SharedBool) false;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The length of time that the agent should pause when arriving at a waypoint")]
  public SharedFloat waypointPauseDuration = (SharedFloat) 0.0f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The waypoints to move to")]
  public SharedGameObjectList waypoints;
  private int waypointIndex;
  private float waypointReachedTime;

  public override void OnStart()
  {
    base.OnStart();
    float num1 = float.PositiveInfinity;
    for (int index = 0; index < this.waypoints.Value.Count; ++index)
    {
      float num2;
      if ((double) (num2 = Vector3.Magnitude(this.transform.position - this.waypoints.Value[index].transform.position)) < (double) num1)
      {
        num1 = num2;
        this.waypointIndex = index;
      }
    }
    this.waypointReachedTime = -1f;
    this.SetDestination(this.Target());
  }

  public override TaskStatus OnUpdate()
  {
    if (this.waypoints.Value.Count == 0)
      return TaskStatus.Failure;
    if (this.HasArrived())
    {
      if ((double) this.waypointReachedTime == -1.0)
        this.waypointReachedTime = Time.time;
      if ((double) this.waypointReachedTime + (double) this.waypointPauseDuration.Value <= (double) Time.time)
      {
        if (this.randomPatrol.Value)
        {
          if (this.waypoints.Value.Count == 1)
          {
            this.waypointIndex = 0;
          }
          else
          {
            int num = this.waypointIndex;
            while (num == this.waypointIndex)
              num = Random.Range(0, this.waypoints.Value.Count);
            this.waypointIndex = num;
          }
        }
        else
          this.waypointIndex = (this.waypointIndex + 1) % this.waypoints.Value.Count;
        this.SetDestination(this.Target());
        this.waypointReachedTime = -1f;
      }
    }
    return TaskStatus.Running;
  }

  private Vector3 Target()
  {
    return this.waypointIndex >= this.waypoints.Value.Count ? this.transform.position : this.waypoints.Value[this.waypointIndex].transform.position;
  }

  public override void OnReset()
  {
    base.OnReset();
    this.waypointIndex = 0;
    this.waypointReachedTime = -1f;
  }

  public override void OnDrawGizmos()
  {
  }
}

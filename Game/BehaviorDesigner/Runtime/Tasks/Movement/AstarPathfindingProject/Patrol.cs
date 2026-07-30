// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Movement.AstarPathfindingProject.Patrol
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BehaviorDesigner.Runtime.Data;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Movement.AstarPathfindingProject;

[TaskDescription("Patrol around the specified waypoints using A* Pathfinding Project.")]
[TaskCategory("A* Movement")]
[BehaviorDesigner.Runtime.Tasks.HelpURL("https://www.opsive.com/support/documentation/behavior-designer-movement-pack/")]
[TaskIcon("Assets/Behavior Designer Movement/Editor/Icons/{SkinColor}PatrolIcon.png")]
public class Patrol : IAstarAIMovement
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Should the agent patrol the waypoints randomly?")]
  public SharedBool randomPatrol = (SharedBool) false;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The length of time that the agent should pause when arriving at a waypoint")]
  public SharedFloat waypointPauseDuration = (SharedFloat) 0.0f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The waypoints to move to")]
  public SharedGameObjectList waypoints;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("速度配置类型")]
  public SpeedType speedType;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("技能组配置序号(需要type为IndexedSkills生效)")]
  public SharedInt index = (SharedInt) 0;
  private int m_WaypointIndex;
  private float m_WaypointReachedTime;
  private BeUnit m_BeUnit;

  public override void OnAwake()
  {
    base.OnAwake();
    this.m_BeUnit = this.gameObject.GetComponent<BeObject>()?.beUnit;
  }

  public override void OnStart()
  {
    BehaviorData.SetSpeed(this.m_BeUnit, this.speedType, ref this.speed, this.index.Value);
    float num1 = float.PositiveInfinity;
    for (int index = 0; index < this.waypoints.Value.Count; ++index)
    {
      float num2;
      if ((double) (num2 = Vector3.Magnitude(this.transform.position - this.waypoints.Value[index].transform.position)) < (double) num1)
      {
        num1 = num2;
        this.m_WaypointIndex = index;
      }
    }
    this.m_WaypointReachedTime = -this.waypointPauseDuration.Value;
    this.SetDestination(this.Target());
    base.OnStart();
  }

  public override TaskStatus OnUpdate()
  {
    if (this.waypoints.Value.Count == 0)
      return TaskStatus.Failure;
    if (this.HasArrived())
    {
      if ((double) this.m_WaypointReachedTime == -(double) this.waypointPauseDuration.Value)
        this.m_WaypointReachedTime = Time.time;
      if ((double) this.m_WaypointReachedTime + (double) this.waypointPauseDuration.Value <= (double) Time.time)
      {
        if (this.randomPatrol.Value)
        {
          if (this.waypoints.Value.Count == 1)
          {
            this.m_WaypointIndex = 0;
          }
          else
          {
            int num = this.m_WaypointIndex;
            while (num == this.m_WaypointIndex)
              num = Random.Range(0, this.waypoints.Value.Count);
            this.m_WaypointIndex = num;
          }
        }
        else
          this.m_WaypointIndex = (this.m_WaypointIndex + 1) % this.waypoints.Value.Count;
        this.SetDestination(this.Target());
        this.m_WaypointReachedTime = -this.waypointPauseDuration.Value;
      }
    }
    this.m_BeUnit.SetStateMachine("STATE_MOVE");
    return TaskStatus.Running;
  }

  public override void OnEnd()
  {
    base.OnEnd();
    this.m_BeUnit.SetStateMachine("STATE_IDLE");
  }

  private Vector3 Target()
  {
    return this.m_WaypointIndex >= this.waypoints.Value.Count ? this.transform.position : this.waypoints.Value[this.m_WaypointIndex].transform.position;
  }

  public override void OnReset()
  {
    base.OnReset();
    this.m_WaypointIndex = 0;
    this.m_WaypointReachedTime = 0.0f;
  }

  public override void OnDrawGizmos()
  {
  }
}

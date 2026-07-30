// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Movement.AstarPathfindingProject.Pursue
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Movement.AstarPathfindingProject;

[TaskDescription("Pursue the target specified using the A* Pathfinding Project.")]
[TaskCategory("A* Movement/Not Implement")]
[BehaviorDesigner.Runtime.Tasks.HelpURL("https://www.opsive.com/support/documentation/behavior-designer-movement-pack/")]
[TaskIcon("Assets/Behavior Designer Movement/Editor/Icons/{SkinColor}PursueIcon.png")]
public class Pursue : IAstarAIMovement
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("How far to predict the distance ahead of the target. Lower values indicate less distance should be predicated")]
  public SharedFloat targetDistPrediction = (SharedFloat) 20f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Multiplier for predicting the look ahead distance")]
  public SharedFloat targetDistPredictionMult = (SharedFloat) 20f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The transform that the agent is pursuing")]
  public SharedGameObject target;
  private Vector3 targetPosition;

  public override void OnStart()
  {
    this.targetPosition = this.target.Value.transform.position;
    this.SetDestination(this.Target());
    base.OnStart();
  }

  public override TaskStatus OnUpdate()
  {
    if (this.HasArrived())
      return TaskStatus.Success;
    this.SetDestination(this.Target());
    return TaskStatus.Running;
  }

  private Vector3 Target()
  {
    float magnitude1 = (this.target.Value.transform.position - this.transform.position).magnitude;
    float magnitude2 = this.Velocity().magnitude;
    float num = (double) magnitude2 > (double) magnitude1 / (double) this.targetDistPrediction.Value ? magnitude1 / magnitude2 * this.targetDistPredictionMult.Value : this.targetDistPrediction.Value;
    Vector3 targetPosition = this.targetPosition;
    this.targetPosition = this.target.Value.transform.position;
    return this.targetPosition + (this.targetPosition - targetPosition) * num;
  }

  public override void OnReset()
  {
    base.OnReset();
    this.targetPosition = Vector3.zero;
  }
}

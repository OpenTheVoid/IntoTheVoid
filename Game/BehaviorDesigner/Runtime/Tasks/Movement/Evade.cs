// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Movement.Evade
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Movement;

[TaskDescription("Evade the target specified using the Unity NavMesh.")]
[TaskCategory("Movement")]
[BehaviorDesigner.Runtime.Tasks.HelpURL("https://www.opsive.com/support/documentation/behavior-designer-movement-pack/")]
[TaskIcon("Assets/Behavior Designer Movement/Editor/Icons/{SkinColor}EvadeIcon.png")]
public class Evade : NavMeshMovement
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The agent has evaded when the magnitude is greater than this value")]
  public SharedFloat evadeDistance = (SharedFloat) 10f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The distance to look ahead when evading")]
  public SharedFloat lookAheadDistance = (SharedFloat) 5f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("How far to predict the distance ahead of the target. Lower values indicate less distance should be predicated")]
  public SharedFloat targetDistPrediction = (SharedFloat) 20f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Multiplier for predicting the look ahead distance")]
  public SharedFloat targetDistPredictionMult = (SharedFloat) 20f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The GameObject that the agent is evading")]
  public SharedGameObject target;
  private Vector3 targetPosition;

  public override void OnStart()
  {
    base.OnStart();
    this.targetPosition = this.target.Value.transform.position;
    this.SetDestination(this.Target());
  }

  public override TaskStatus OnUpdate()
  {
    if ((double) Vector3.Magnitude(this.transform.position - this.target.Value.transform.position) > (double) this.evadeDistance.Value)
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
    return this.transform.position + (this.transform.position - (this.targetPosition + (this.targetPosition - targetPosition) * num)).normalized * this.lookAheadDistance.Value;
  }

  public override void OnReset()
  {
    base.OnReset();
    this.targetPosition = Vector3.zero;
  }
}

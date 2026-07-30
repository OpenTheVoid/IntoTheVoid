// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Movement.Flee
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Movement;

[TaskDescription("Flee from the target specified using the Unity NavMesh.")]
[TaskCategory("Movement")]
[BehaviorDesigner.Runtime.Tasks.HelpURL("https://www.opsive.com/support/documentation/behavior-designer-movement-pack/")]
[TaskIcon("Assets/Behavior Designer Movement/Editor/Icons/{SkinColor}FleeIcon.png")]
public class Flee : NavMeshMovement
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The agent has fleed when the magnitude is greater than this value")]
  public SharedFloat fleedDistance = (SharedFloat) 20f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The distance to look ahead when fleeing")]
  public SharedFloat lookAheadDistance = (SharedFloat) 5f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The GameObject that the agent is fleeing from")]
  public SharedGameObject target;
  private bool hasMoved;

  public override void OnStart()
  {
    base.OnStart();
    this.hasMoved = false;
    this.SetDestination(this.Target());
  }

  public override TaskStatus OnUpdate()
  {
    if ((double) Vector3.Magnitude(this.transform.position - this.target.Value.transform.position) > (double) this.fleedDistance.Value)
      return TaskStatus.Success;
    if (this.HasArrived())
    {
      if (!this.hasMoved || !this.SetDestination(this.Target()))
        return TaskStatus.Failure;
      this.hasMoved = false;
    }
    else
    {
      float sqrMagnitude = this.Velocity().sqrMagnitude;
      if (this.hasMoved && (double) sqrMagnitude <= 0.0)
        return TaskStatus.Failure;
      this.hasMoved = (double) sqrMagnitude > 0.0;
    }
    return TaskStatus.Running;
  }

  private Vector3 Target()
  {
    return this.transform.position + (this.transform.position - this.target.Value.transform.position).normalized * this.lookAheadDistance.Value;
  }

  protected override bool SetDestination(Vector3 destination)
  {
    return this.SamplePosition(destination) && base.SetDestination(destination);
  }

  public override void OnReset()
  {
    base.OnReset();
    this.hasMoved = false;
  }
}

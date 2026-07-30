// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Movement.Follow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Movement;

[TaskDescription("Follows the specified target using the Unity NavMesh.")]
[TaskCategory("Movement")]
[BehaviorDesigner.Runtime.Tasks.HelpURL("https://www.opsive.com/support/documentation/behavior-designer-movement-pack/")]
[TaskIcon("Assets/Behavior Designer Movement/Editor/Icons/{SkinColor}FollowIcon.png")]
public class Follow : NavMeshMovement
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The GameObject that the agent is following")]
  public SharedGameObject target;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Start moving towards the target if the target is further than the specified distance")]
  public SharedFloat moveDistance = (SharedFloat) 2f;
  private Vector3 lastTargetPosition;
  private bool hasMoved;

  public override void OnStart()
  {
    base.OnStart();
    if ((Object) this.target.Value == (Object) null)
      return;
    this.lastTargetPosition = this.target.Value.transform.position + Vector3.one * (this.moveDistance.Value + 1f);
    this.hasMoved = false;
  }

  public override TaskStatus OnUpdate()
  {
    if ((Object) this.target.Value == (Object) null)
      return TaskStatus.Failure;
    Vector3 position = this.target.Value.transform.position;
    if ((double) (position - this.lastTargetPosition).magnitude >= (double) this.moveDistance.Value)
    {
      this.SetDestination(position);
      this.lastTargetPosition = position;
      this.hasMoved = true;
    }
    else if (this.hasMoved && (double) (position - this.transform.position).magnitude < (double) this.moveDistance.Value)
    {
      this.Stop();
      this.hasMoved = false;
      this.lastTargetPosition = position;
    }
    return TaskStatus.Running;
  }

  public override void OnReset()
  {
    base.OnReset();
    this.lastTargetPosition = Vector3.zero;
    this.hasMoved = false;
  }
}

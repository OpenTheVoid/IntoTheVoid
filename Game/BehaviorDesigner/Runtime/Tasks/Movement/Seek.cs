// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Movement.Seek
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Movement;

[TaskDescription("Seek the target specified using the Unity NavMesh.")]
[TaskCategory("Movement")]
[BehaviorDesigner.Runtime.Tasks.HelpURL("https://www.opsive.com/support/documentation/behavior-designer-movement-pack/")]
[TaskIcon("Assets/Behavior Designer Movement/Editor/Icons/{SkinColor}SeekIcon.png")]
public class Seek : NavMeshMovement
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The GameObject that the agent is seeking")]
  public SharedGameObject target;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("If target is null then use the target position")]
  public SharedVector3 targetPosition;

  public override void OnStart()
  {
    base.OnStart();
    this.SetDestination(this.Target());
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
    return (Object) this.target.Value != (Object) null ? this.target.Value.transform.position : this.targetPosition.Value;
  }

  public override void OnReset() => base.OnReset();
}

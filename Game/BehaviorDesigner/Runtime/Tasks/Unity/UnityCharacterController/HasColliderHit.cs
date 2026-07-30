// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityCharacterController.HasColliderHit
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityCharacterController;

[TaskCategory("Unity/CharacterController")]
[TaskDescription("Returns Success if the collider hit another object, otherwise Failure.")]
public class HasColliderHit : Conditional
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
  public SharedGameObject targetGameObject;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The tag of the GameObject to check for a collision against")]
  public SharedString tag = (SharedString) "";
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The object that started the collision")]
  public SharedGameObject collidedGameObject;
  private bool enteredCollision;

  public override TaskStatus OnUpdate()
  {
    return !this.enteredCollision ? TaskStatus.Failure : TaskStatus.Success;
  }

  public override void OnEnd() => this.enteredCollision = false;

  public override void OnControllerColliderHit(ControllerColliderHit hit)
  {
    if (!string.IsNullOrEmpty(this.tag.Value) && !this.tag.Value.Equals(hit.gameObject.tag))
      return;
    this.collidedGameObject.Value = hit.gameObject;
    this.enteredCollision = true;
  }

  public override void OnReset()
  {
    this.targetGameObject = (SharedGameObject) null;
    this.tag = (SharedString) "";
    this.collidedGameObject = (SharedGameObject) null;
  }
}

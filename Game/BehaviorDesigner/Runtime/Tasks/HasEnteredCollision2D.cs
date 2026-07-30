// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.HasEnteredCollision2D
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("Returns success when a 2D collision starts. This task will only receive the physics callback if it is being reevaluated (with a conditional abort or under a parallel task).")]
[TaskCategory("Physics")]
public class HasEnteredCollision2D : Conditional
{
  [Tooltip("The tag of the GameObject to check for a collision against")]
  public SharedString tag = (SharedString) "";
  [Tooltip("The object that started the collision")]
  public SharedGameObject collidedGameObject;
  private bool enteredCollision;

  public override TaskStatus OnUpdate()
  {
    return !this.enteredCollision ? TaskStatus.Failure : TaskStatus.Success;
  }

  public override void OnEnd() => this.enteredCollision = false;

  public override void OnCollisionEnter2D(Collision2D collision)
  {
    if (!string.IsNullOrEmpty(this.tag.Value) && !this.tag.Value.Equals(collision.gameObject.tag))
      return;
    this.collidedGameObject.Value = collision.gameObject;
    this.enteredCollision = true;
  }

  public override void OnReset()
  {
    this.tag = (SharedString) "";
    this.collidedGameObject = (SharedGameObject) null;
  }
}

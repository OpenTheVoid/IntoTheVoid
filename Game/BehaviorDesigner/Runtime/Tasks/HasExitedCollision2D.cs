// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.HasExitedCollision2D
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("Returns success when a 2D collision ends. This task will only receive the physics callback if it is being reevaluated (with a conditional abort or under a parallel task).")]
[TaskCategory("Physics")]
public class HasExitedCollision2D : Conditional
{
  [Tooltip("The tag of the GameObject to check for a collision against")]
  public SharedString tag = (SharedString) "";
  [Tooltip("The object that exited the collision")]
  public SharedGameObject collidedGameObject;
  private bool exitedCollision;

  public override TaskStatus OnUpdate()
  {
    return !this.exitedCollision ? TaskStatus.Failure : TaskStatus.Success;
  }

  public override void OnEnd() => this.exitedCollision = false;

  public override void OnCollisionExit2D(Collision2D collision)
  {
    if (!string.IsNullOrEmpty(this.tag.Value) && !this.tag.Value.Equals(collision.gameObject.tag))
      return;
    this.collidedGameObject.Value = collision.gameObject;
    this.exitedCollision = true;
  }

  public override void OnReset()
  {
    this.tag = (SharedString) "";
    this.collidedGameObject = (SharedGameObject) null;
  }
}

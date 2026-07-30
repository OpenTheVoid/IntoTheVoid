// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.HasExitedTrigger2D
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("Returns success when an object exits the 2D trigger. This task will only receive the physics callback if it is being reevaluated (with a conditional abort or under a parallel task).")]
[TaskCategory("Physics")]
public class HasExitedTrigger2D : Conditional
{
  [Tooltip("The tag of the GameObject to check for a trigger against")]
  public SharedString tag = (SharedString) "";
  [Tooltip("The object that exited the trigger")]
  public SharedGameObject otherGameObject;
  private bool exitedTrigger;

  public override TaskStatus OnUpdate()
  {
    return !this.exitedTrigger ? TaskStatus.Failure : TaskStatus.Success;
  }

  public override void OnEnd() => this.exitedTrigger = false;

  public override void OnTriggerExit2D(Collider2D other)
  {
    if (!string.IsNullOrEmpty(this.tag.Value) && !this.tag.Value.Equals(other.gameObject.tag))
      return;
    this.otherGameObject.Value = other.gameObject;
    this.exitedTrigger = true;
  }

  public override void OnReset()
  {
    this.tag = (SharedString) "";
    this.otherGameObject = (SharedGameObject) null;
  }
}

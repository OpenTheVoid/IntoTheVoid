// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Repeater
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("The repeater task will repeat execution of its child task until the child task has been run a specified number of times. It has the option of continuing to execute the child task even if the child task returns a failure.")]
[TaskIcon("{SkinColor}RepeaterIcon.png")]
public class Repeater : Decorator
{
  [Tooltip("The number of times to repeat the execution of its child task")]
  public SharedInt count = (SharedInt) 1;
  [Tooltip("Allows the repeater to repeat forever")]
  public SharedBool repeatForever;
  [Tooltip("Should the task return if the child task returns a failure")]
  public SharedBool endOnFailure;
  private int executionCount;
  private TaskStatus executionStatus;

  public override bool CanExecute()
  {
    if (!this.repeatForever.Value && this.executionCount >= this.count.Value)
      return false;
    if (!this.endOnFailure.Value)
      return true;
    return this.endOnFailure.Value && this.executionStatus != TaskStatus.Failure;
  }

  public override void OnChildExecuted(TaskStatus childStatus)
  {
    ++this.executionCount;
    this.executionStatus = childStatus;
  }

  public override void OnEnd()
  {
    this.executionCount = 0;
    this.executionStatus = TaskStatus.Inactive;
  }

  public override void OnReset()
  {
    this.count = (SharedInt) 0;
    this.endOnFailure = (SharedBool) true;
  }
}

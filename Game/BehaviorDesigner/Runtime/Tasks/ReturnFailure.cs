// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.ReturnFailure
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("The return failure task will always return failure except when the child task is running.")]
[TaskIcon("{SkinColor}ReturnFailureIcon.png")]
public class ReturnFailure : Decorator
{
  private TaskStatus executionStatus;

  public override bool CanExecute()
  {
    return this.executionStatus == TaskStatus.Inactive || this.executionStatus == TaskStatus.Running;
  }

  public override void OnChildExecuted(TaskStatus childStatus)
  {
    this.executionStatus = childStatus;
  }

  public override TaskStatus Decorate(TaskStatus status)
  {
    return status == TaskStatus.Success ? TaskStatus.Failure : status;
  }

  public override void OnEnd() => this.executionStatus = TaskStatus.Inactive;
}

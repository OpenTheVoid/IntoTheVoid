// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.ReturnSuccess
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("The return success task will always return success except when the child task is running.")]
[TaskIcon("{SkinColor}ReturnSuccessIcon.png")]
public class ReturnSuccess : Decorator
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
    return status == TaskStatus.Failure ? TaskStatus.Success : status;
  }

  public override void OnEnd() => this.executionStatus = TaskStatus.Inactive;
}

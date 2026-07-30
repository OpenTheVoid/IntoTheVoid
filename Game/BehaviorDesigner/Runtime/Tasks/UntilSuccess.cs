// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.UntilSuccess
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("The until success task will keep executing its child task until the child task returns success.")]
[TaskIcon("{SkinColor}UntilSuccessIcon.png")]
public class UntilSuccess : Decorator
{
  private TaskStatus executionStatus;

  public override bool CanExecute()
  {
    return this.executionStatus == TaskStatus.Failure || this.executionStatus == TaskStatus.Inactive;
  }

  public override void OnChildExecuted(TaskStatus childStatus)
  {
    this.executionStatus = childStatus;
  }

  public override void OnEnd() => this.executionStatus = TaskStatus.Inactive;
}

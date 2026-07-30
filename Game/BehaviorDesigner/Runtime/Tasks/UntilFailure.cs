// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.UntilFailure
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("The until failure task will keep executing its child task until the child task returns failure.")]
[TaskIcon("{SkinColor}UntilFailureIcon.png")]
public class UntilFailure : Decorator
{
  private TaskStatus executionStatus;

  public override bool CanExecute()
  {
    return this.executionStatus == TaskStatus.Success || this.executionStatus == TaskStatus.Inactive;
  }

  public override void OnChildExecuted(TaskStatus childStatus)
  {
    this.executionStatus = childStatus;
  }

  public override void OnEnd() => this.executionStatus = TaskStatus.Inactive;
}

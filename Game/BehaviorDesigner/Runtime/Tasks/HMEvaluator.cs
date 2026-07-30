// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.HMEvaluator
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("用于游戏中评估组件")]
[TaskCategory("RORCustom")]
public class HMEvaluator : Decorator
{
  private TaskStatus executionStatus;

  public override bool CanExecute() => this.executionStatus == TaskStatus.Inactive;

  public override void OnChildStarted() => this.executionStatus = TaskStatus.Running;

  public override void OnChildExecuted(TaskStatus childStatus)
  {
    this.executionStatus = childStatus;
  }

  public override void OnConditionalAbort(int childIndex)
  {
    this.executionStatus = TaskStatus.Inactive;
  }

  public override void OnEnd() => this.executionStatus = TaskStatus.Inactive;

  public override bool CanReevaluate() => this.executionStatus != TaskStatus.Running;

  public override void OnReset()
  {
    base.OnReset();
    this.executionStatus = TaskStatus.Inactive;
  }
}

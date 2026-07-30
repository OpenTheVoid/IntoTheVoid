// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Inverter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("The inverter task will invert the return value of the child task after it has finished executing. If the child returns success, the inverter task will return failure. If the child returns failure, the inverter task will return success.")]
[TaskIcon("{SkinColor}InverterIcon.png")]
public class Inverter : Decorator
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
    if (status == TaskStatus.Success)
      return TaskStatus.Failure;
    return status == TaskStatus.Failure ? TaskStatus.Success : status;
  }

  public override void OnEnd() => this.executionStatus = TaskStatus.Inactive;
}

// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Weight
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("用于配置随机的权重,配合WeightSelector使用")]
[TaskCategory("Random")]
public class Weight : Decorator
{
  [Tooltip("配置随机的权重")]
  public SharedInt weight;
  private TaskStatus executionStatus;

  public override float GetUtility(bool ignoreRefreshRate, out bool inRefreshRate)
  {
    inRefreshRate = false;
    return (float) this.weight.Value;
  }

  public override bool CanExecute()
  {
    return this.executionStatus == TaskStatus.Inactive || this.executionStatus == TaskStatus.Running;
  }

  public override void OnChildExecuted(TaskStatus childStatus)
  {
    this.executionStatus = childStatus;
  }

  public override void OnEnd() => this.executionStatus = TaskStatus.Inactive;

  public override void OnReset()
  {
    base.OnReset();
    this.executionStatus = TaskStatus.Inactive;
  }
}

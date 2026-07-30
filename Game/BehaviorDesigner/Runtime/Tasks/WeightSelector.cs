// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.WeightSelector
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("根据配置的权重随机抽取一个子任务执行,子任务需要在最上层挂载Weight Decorator组件使用")]
[TaskCategory("Random")]
public class WeightSelector : Composite
{
  private int curChildExecuteCount;
  private TaskStatus executionStatus;

  public override int CurrentChildIndex()
  {
    float num1 = 0.0f;
    for (int index = 0; index < this.children.Count; ++index)
      num1 += this.children[index].GetUtility(false, out bool _);
    float num2 = num1 * Random.value;
    float num3 = 0.0f;
    for (int index = 0; index < this.children.Count; ++index)
    {
      num3 += this.children[index].GetUtility(false, out bool _);
      if ((double) num3 >= (double) num2)
        return index;
    }
    return 0;
  }

  public override bool CanExecute()
  {
    if (this.curChildExecuteCount >= 1)
      return false;
    return this.executionStatus == TaskStatus.Inactive || this.executionStatus == TaskStatus.Running;
  }

  public override void OnChildExecuted(TaskStatus childStatus)
  {
    ++this.curChildExecuteCount;
    this.executionStatus = childStatus;
  }

  public override void OnEnd()
  {
    this.executionStatus = TaskStatus.Inactive;
    this.curChildExecuteCount = 0;
  }

  public override void OnReset()
  {
    base.OnReset();
    this.executionStatus = TaskStatus.Inactive;
    this.curChildExecuteCount = 0;
  }
}

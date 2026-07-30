// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.UtilitySelector
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("The utility selector task evaluates the child tasks using Utility Theory AI. The child task can override the GetUtility method and return the utility value at that particular time. The task with the highest utility value will be selected and the existing running task will be aborted. The utility selector task reevaluates its children every tick.")]
[TaskIcon("{SkinColor}UtilitySelectorIcon.png")]
public class UtilitySelector : Composite
{
  private int currentChildIndex;
  private float highestUtility;
  private TaskStatus executionStatus;
  private bool reevaluating;
  private List<int> availableChildren = new List<int>();

  public override void OnStart()
  {
    this.highestUtility = float.MinValue;
    this.availableChildren.Clear();
    for (int index = 0; index < this.children.Count; ++index)
    {
      float utility = this.children[index].GetUtility(false, out bool _);
      if ((double) utility > (double) this.highestUtility)
      {
        this.highestUtility = utility;
        this.currentChildIndex = index;
      }
      this.availableChildren.Add(index);
    }
  }

  public override int CurrentChildIndex() => this.currentChildIndex;

  public override void OnChildStarted(int childIndex) => this.executionStatus = TaskStatus.Running;

  public override bool CanExecute()
  {
    return this.executionStatus != TaskStatus.Success && this.executionStatus != TaskStatus.Running && !this.reevaluating && this.availableChildren.Count > 0;
  }

  public override void OnChildExecuted(int childIndex, TaskStatus childStatus)
  {
    if (childStatus == TaskStatus.Inactive || childStatus == TaskStatus.Running)
      return;
    this.executionStatus = childStatus;
    if (this.executionStatus != TaskStatus.Failure)
      return;
    this.availableChildren.Remove(childIndex);
    this.highestUtility = float.MinValue;
    for (int index = 0; index < this.availableChildren.Count; ++index)
    {
      float utility = this.children[this.availableChildren[index]].GetUtility(false, out bool _);
      if ((double) utility > (double) this.highestUtility)
      {
        this.highestUtility = utility;
        this.currentChildIndex = this.availableChildren[index];
      }
    }
  }

  public override void OnConditionalAbort(int childIndex)
  {
    this.currentChildIndex = childIndex;
    this.executionStatus = TaskStatus.Inactive;
  }

  public override void OnEnd()
  {
    this.executionStatus = TaskStatus.Inactive;
    this.currentChildIndex = 0;
  }

  public override TaskStatus OverrideStatus(TaskStatus status) => this.executionStatus;

  public override bool CanRunParallelChildren() => true;

  public override bool CanReevaluate() => true;

  public override bool OnReevaluationStarted()
  {
    if (this.executionStatus == TaskStatus.Inactive)
      return false;
    this.reevaluating = true;
    return true;
  }

  public override void OnReevaluationEnded(TaskStatus status)
  {
    this.reevaluating = false;
    int currentChildIndex = this.currentChildIndex;
    this.highestUtility = float.MinValue;
    for (int index = 0; index < this.availableChildren.Count; ++index)
    {
      float utility = this.children[this.availableChildren[index]].GetUtility(false, out bool _);
      if ((double) utility > (double) this.highestUtility)
      {
        this.highestUtility = utility;
        this.currentChildIndex = this.availableChildren[index];
      }
    }
    if (currentChildIndex == this.currentChildIndex)
      return;
    BehaviorManager.instance.Interrupt(this.Owner, this.children[currentChildIndex], (Task) this);
    this.executionStatus = TaskStatus.Inactive;
  }
}

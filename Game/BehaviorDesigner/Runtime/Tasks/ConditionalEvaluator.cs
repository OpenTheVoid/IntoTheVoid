// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.ConditionalEvaluator
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("Evaluates the specified conditional task. If the conditional task returns success then the child task is run and the child status is returned. If the conditional task does not return success then the child task is not run and a failure status is immediately returned.")]
[TaskIcon("{SkinColor}ConditionalEvaluatorIcon.png")]
public class ConditionalEvaluator : Decorator
{
  [Tooltip("Should the conditional task be reevaluated every tick?")]
  public SharedBool reevaluate;
  [InspectTask]
  [Tooltip("The conditional task to evaluate")]
  public Conditional conditionalTask;
  [Tooltip("Should the inspected conditional task be labeled within the graph?")]
  public bool graphLabel;
  private TaskStatus executionStatus;
  private bool checkConditionalTask = true;
  private bool conditionalTaskFailed;

  public override void OnAwake()
  {
    if (this.conditionalTask == null)
      return;
    this.conditionalTask.Owner = this.Owner;
    this.conditionalTask.GameObject = this.gameObject;
    this.conditionalTask.Transform = this.transform;
    this.conditionalTask.OnAwake();
  }

  public override void OnStart()
  {
    if (this.conditionalTask == null)
      return;
    this.conditionalTask.OnStart();
  }

  public override bool CanExecute()
  {
    if (this.checkConditionalTask)
    {
      this.checkConditionalTask = false;
      int num = (int) this.OnUpdate();
    }
    if (this.conditionalTaskFailed)
      return false;
    return this.executionStatus == TaskStatus.Inactive || this.executionStatus == TaskStatus.Running;
  }

  public override bool CanReevaluate() => this.reevaluate.Value;

  public override TaskStatus OnUpdate()
  {
    TaskStatus taskStatus = this.conditionalTask.OnUpdate();
    this.conditionalTaskFailed = this.conditionalTask == null || taskStatus == TaskStatus.Failure;
    return taskStatus;
  }

  public override void OnChildExecuted(TaskStatus childStatus)
  {
    this.executionStatus = childStatus;
  }

  public override TaskStatus OverrideStatus() => TaskStatus.Failure;

  public override TaskStatus OverrideStatus(TaskStatus status)
  {
    return this.conditionalTaskFailed ? TaskStatus.Failure : status;
  }

  public override void OnEnd()
  {
    this.executionStatus = TaskStatus.Inactive;
    this.checkConditionalTask = true;
    this.conditionalTaskFailed = false;
    if (this.conditionalTask == null)
      return;
    this.conditionalTask.OnEnd();
  }

  public override string OnDrawNodeText()
  {
    return this.conditionalTask == null || !this.graphLabel ? string.Empty : this.conditionalTask.GetType().Name;
  }

  public override void OnReset() => this.conditionalTask = (Conditional) null;
}

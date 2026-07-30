// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Cooldown
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("Waits the specified duration after the child has completed before returning the child's status of success or failure.")]
[TaskIcon("{SkinColor}CooldownIcon.png")]
public class Cooldown : Decorator
{
  public SharedFloat duration = (SharedFloat) 2f;
  private TaskStatus executionStatus;
  private float cooldownTime = -1f;

  public override bool CanExecute()
  {
    return (double) this.cooldownTime == -1.0 || (double) this.cooldownTime + (double) this.duration.Value > (double) Time.time;
  }

  public override int CurrentChildIndex() => (double) this.cooldownTime == -1.0 ? 0 : -1;

  public override void OnChildExecuted(TaskStatus childStatus)
  {
    this.executionStatus = childStatus;
    if (this.executionStatus != TaskStatus.Failure && this.executionStatus != TaskStatus.Success)
      return;
    this.cooldownTime = Time.time;
  }

  public override TaskStatus OverrideStatus()
  {
    return !this.CanExecute() ? TaskStatus.Running : this.executionStatus;
  }

  public override TaskStatus OverrideStatus(TaskStatus status)
  {
    return status == TaskStatus.Running ? status : this.executionStatus;
  }

  public override void OnEnd()
  {
    this.executionStatus = TaskStatus.Inactive;
    this.cooldownTime = -1f;
  }
}

// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.CheckIsAlpha
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskCategory("RORCustom/Enemy")]
[TaskDescription("判断首领控制组件")]
public class CheckIsAlpha : Decorator
{
  [Tooltip("返回是否首领")]
  public SharedBool returnIsAlpha;
  private TaskStatus executionStatus;
  private EnemyObject m_EnemyObj;

  public override void OnStart() => this.m_EnemyObj = this.gameObject.GetComponent<EnemyObject>();

  public override bool CanExecute()
  {
    this.returnIsAlpha = (SharedBool) this.m_EnemyObj.beUnit.HasFlag(AIFlag.Alpha);
    if (!this.returnIsAlpha.Value)
      return false;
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
    this.m_EnemyObj = (EnemyObject) null;
  }
}

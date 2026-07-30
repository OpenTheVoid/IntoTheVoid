// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.Math.IntComparison
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.Math;

[TaskCategory("Unity/Math")]
[TaskDescription("Performs comparison between two integers: less than, less than or equal to, equal to, not equal to, greater than or equal to, or greater than.")]
public class IntComparison : Conditional
{
  [Tooltip("The operation to perform")]
  public IntComparison.Operation operation;
  [Tooltip("The first integer")]
  public SharedInt integer1;
  [Tooltip("The second integer")]
  public SharedInt integer2;

  public override TaskStatus OnUpdate()
  {
    switch (this.operation)
    {
      case IntComparison.Operation.LessThan:
        return this.integer1.Value >= this.integer2.Value ? TaskStatus.Failure : TaskStatus.Success;
      case IntComparison.Operation.LessThanOrEqualTo:
        return this.integer1.Value > this.integer2.Value ? TaskStatus.Failure : TaskStatus.Success;
      case IntComparison.Operation.EqualTo:
        return this.integer1.Value != this.integer2.Value ? TaskStatus.Failure : TaskStatus.Success;
      case IntComparison.Operation.NotEqualTo:
        return this.integer1.Value == this.integer2.Value ? TaskStatus.Failure : TaskStatus.Success;
      case IntComparison.Operation.GreaterThanOrEqualTo:
        return this.integer1.Value < this.integer2.Value ? TaskStatus.Failure : TaskStatus.Success;
      case IntComparison.Operation.GreaterThan:
        return this.integer1.Value <= this.integer2.Value ? TaskStatus.Failure : TaskStatus.Success;
      default:
        return TaskStatus.Failure;
    }
  }

  public override void OnReset()
  {
    this.operation = IntComparison.Operation.LessThan;
    this.integer1.Value = 0;
    this.integer2.Value = 0;
  }

  public enum Operation
  {
    LessThan,
    LessThanOrEqualTo,
    EqualTo,
    NotEqualTo,
    GreaterThanOrEqualTo,
    GreaterThan,
  }
}

// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.Math.FloatComparison
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.Math;

[TaskCategory("Unity/Math")]
[TaskDescription("Performs comparison between two floats: less than, less than or equal to, equal to, not equal to, greater than or equal to, or greater than.")]
public class FloatComparison : Conditional
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The operation to perform")]
  public FloatComparison.Operation operation;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The first float")]
  public SharedFloat float1;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The second float")]
  public SharedFloat float2;

  public override TaskStatus OnUpdate()
  {
    switch (this.operation)
    {
      case FloatComparison.Operation.LessThan:
        return (double) this.float1.Value >= (double) this.float2.Value ? TaskStatus.Failure : TaskStatus.Success;
      case FloatComparison.Operation.LessThanOrEqualTo:
        return (double) this.float1.Value > (double) this.float2.Value ? TaskStatus.Failure : TaskStatus.Success;
      case FloatComparison.Operation.EqualTo:
        return !Mathf.Approximately(this.float1.Value, this.float2.Value) ? TaskStatus.Failure : TaskStatus.Success;
      case FloatComparison.Operation.NotEqualTo:
        return Mathf.Approximately(this.float1.Value, this.float2.Value) ? TaskStatus.Failure : TaskStatus.Success;
      case FloatComparison.Operation.GreaterThanOrEqualTo:
        return (double) this.float1.Value < (double) this.float2.Value ? TaskStatus.Failure : TaskStatus.Success;
      case FloatComparison.Operation.GreaterThan:
        return (double) this.float1.Value <= (double) this.float2.Value ? TaskStatus.Failure : TaskStatus.Success;
      default:
        return TaskStatus.Failure;
    }
  }

  public override void OnReset()
  {
    this.operation = FloatComparison.Operation.LessThan;
    this.float1.Value = 0.0f;
    this.float2.Value = 0.0f;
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

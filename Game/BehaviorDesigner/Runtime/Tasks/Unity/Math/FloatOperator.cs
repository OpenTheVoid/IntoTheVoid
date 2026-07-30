// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.Math.FloatOperator
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.Math;

[TaskCategory("Unity/Math")]
[TaskDescription("Performs a math operation on two floats: Add, Subtract, Multiply, Divide, Min, or Max.")]
public class FloatOperator : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The operation to perform")]
  public FloatOperator.Operation operation;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The first float")]
  public SharedFloat float1;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The second float")]
  public SharedFloat float2;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The variable to store the result")]
  public SharedFloat storeResult;

  public override TaskStatus OnUpdate()
  {
    switch (this.operation)
    {
      case FloatOperator.Operation.Add:
        this.storeResult.Value = this.float1.Value + this.float2.Value;
        break;
      case FloatOperator.Operation.Subtract:
        this.storeResult.Value = this.float1.Value - this.float2.Value;
        break;
      case FloatOperator.Operation.Multiply:
        this.storeResult.Value = this.float1.Value * this.float2.Value;
        break;
      case FloatOperator.Operation.Divide:
        this.storeResult.Value = this.float1.Value / this.float2.Value;
        break;
      case FloatOperator.Operation.Min:
        this.storeResult.Value = Mathf.Min(this.float1.Value, this.float2.Value);
        break;
      case FloatOperator.Operation.Max:
        this.storeResult.Value = Mathf.Max(this.float1.Value, this.float2.Value);
        break;
      case FloatOperator.Operation.Modulo:
        this.storeResult.Value = this.float1.Value % this.float2.Value;
        break;
    }
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.operation = FloatOperator.Operation.Add;
    this.float1 = (SharedFloat) 0.0f;
    this.float2 = (SharedFloat) 0.0f;
    this.storeResult = (SharedFloat) 0.0f;
  }

  public enum Operation
  {
    Add,
    Subtract,
    Multiply,
    Divide,
    Min,
    Max,
    Modulo,
  }
}

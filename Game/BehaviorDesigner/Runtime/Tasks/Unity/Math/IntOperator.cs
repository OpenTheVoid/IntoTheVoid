// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.Math.IntOperator
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.Math;

[TaskCategory("Unity/Math")]
[TaskDescription("Performs a math operation on two integers: Add, Subtract, Multiply, Divide, Min, or Max.")]
public class IntOperator : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The operation to perform")]
  public IntOperator.Operation operation;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The first integer")]
  public SharedInt integer1;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The second integer")]
  public SharedInt integer2;
  [RequiredField]
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The variable to store the result")]
  public SharedInt storeResult;

  public override TaskStatus OnUpdate()
  {
    switch (this.operation)
    {
      case IntOperator.Operation.Add:
        this.storeResult.Value = this.integer1.Value + this.integer2.Value;
        break;
      case IntOperator.Operation.Subtract:
        this.storeResult.Value = this.integer1.Value - this.integer2.Value;
        break;
      case IntOperator.Operation.Multiply:
        this.storeResult.Value = this.integer1.Value * this.integer2.Value;
        break;
      case IntOperator.Operation.Divide:
        this.storeResult.Value = this.integer1.Value / this.integer2.Value;
        break;
      case IntOperator.Operation.Min:
        this.storeResult.Value = Mathf.Min(this.integer1.Value, this.integer2.Value);
        break;
      case IntOperator.Operation.Max:
        this.storeResult.Value = Mathf.Max(this.integer1.Value, this.integer2.Value);
        break;
      case IntOperator.Operation.Modulo:
        this.storeResult.Value = this.integer1.Value % this.integer2.Value;
        break;
    }
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.operation = IntOperator.Operation.Add;
    this.integer1 = (SharedInt) 0;
    this.integer2 = (SharedInt) 0;
    this.storeResult = (SharedInt) 0;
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

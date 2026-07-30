// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.Math.BoolOperator
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.Math;

[TaskCategory("Unity/Math")]
[TaskDescription("Performs a math operation on two bools: AND, OR, NAND, or XOR.")]
public class BoolOperator : Action
{
  [Tooltip("The operation to perform")]
  public BoolOperator.Operation operation;
  [Tooltip("The first bool")]
  public SharedBool bool1;
  public SharedBool storeResult;

  public override TaskStatus OnUpdate()
  {
    if (this.operation == BoolOperator.Operation.invert)
      this.storeResult.Value = !this.bool1.Value;
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.operation = BoolOperator.Operation.invert;
    this.bool1 = (SharedBool) false;
  }

  public enum Operation
  {
    invert,
  }
}

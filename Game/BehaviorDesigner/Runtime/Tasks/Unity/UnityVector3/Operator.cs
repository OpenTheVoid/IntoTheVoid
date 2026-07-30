// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityVector3.Operator
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityVector3;

[TaskCategory("Unity/Vector3")]
[TaskDescription("Performs a math operation on two Vector3s: Add, Subtract, Multiply, Divide, Min, or Max.")]
public class Operator : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The operation to perform")]
  public Operator.Operation operation;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The first Vector3")]
  public SharedVector3 firstVector3;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The second Vector3")]
  public SharedVector3 secondVector3;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The variable to store the result")]
  public SharedVector3 storeResult;

  public override TaskStatus OnUpdate()
  {
    switch (this.operation)
    {
      case Operator.Operation.Add:
        this.storeResult.Value = this.firstVector3.Value + this.secondVector3.Value;
        break;
      case Operator.Operation.Subtract:
        this.storeResult.Value = this.firstVector3.Value - this.secondVector3.Value;
        break;
      case Operator.Operation.Scale:
        this.storeResult.Value = Vector3.Scale(this.firstVector3.Value, this.secondVector3.Value);
        break;
    }
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.operation = Operator.Operation.Add;
    this.firstVector3 = this.secondVector3 = this.storeResult = (SharedVector3) Vector3.zero;
  }

  public enum Operation
  {
    Add,
    Subtract,
    Scale,
  }
}

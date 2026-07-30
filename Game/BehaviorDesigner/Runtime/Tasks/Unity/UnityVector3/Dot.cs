// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityVector3.Dot
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityVector3;

[TaskCategory("Unity/Vector3")]
[TaskDescription("Stores the dot product of two Vector3 values.")]
public class Dot : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The left hand side of the dot product")]
  public SharedVector3 leftHandSide;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The right hand side of the dot product")]
  public SharedVector3 rightHandSide;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The dot product result")]
  [RequiredField]
  public SharedFloat storeResult;

  public override TaskStatus OnUpdate()
  {
    this.storeResult.Value = Vector3.Dot(this.leftHandSide.Value, this.rightHandSide.Value);
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.leftHandSide = this.rightHandSide = (SharedVector3) Vector3.zero;
    this.storeResult = (SharedFloat) 0.0f;
  }
}

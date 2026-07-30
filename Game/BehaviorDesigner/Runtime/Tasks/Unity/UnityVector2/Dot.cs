// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityVector2.Dot
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityVector2;

[TaskCategory("Unity/Vector2")]
[TaskDescription("Stores the dot product of two Vector2 values.")]
public class Dot : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The left hand side of the dot product")]
  public SharedVector2 leftHandSide;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The right hand side of the dot product")]
  public SharedVector2 rightHandSide;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The dot product result")]
  [RequiredField]
  public SharedFloat storeResult;

  public override TaskStatus OnUpdate()
  {
    this.storeResult.Value = Vector2.Dot(this.leftHandSide.Value, this.rightHandSide.Value);
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.leftHandSide = this.rightHandSide = (SharedVector2) Vector2.zero;
    this.storeResult = (SharedFloat) 0.0f;
  }
}

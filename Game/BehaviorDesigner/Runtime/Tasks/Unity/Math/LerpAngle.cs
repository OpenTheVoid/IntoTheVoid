// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.Math.LerpAngle
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.Math;

[TaskCategory("Unity/Math")]
[TaskDescription("Lerp the angle by an amount.")]
public class LerpAngle : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The from value")]
  public SharedFloat fromValue;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The to value")]
  public SharedFloat toValue;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The amount to lerp")]
  public SharedFloat lerpAmount;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The lerp resut")]
  [RequiredField]
  public SharedFloat storeResult;

  public override TaskStatus OnUpdate()
  {
    this.storeResult.Value = Mathf.LerpAngle(this.fromValue.Value, this.toValue.Value, this.lerpAmount.Value);
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.fromValue = this.toValue = this.lerpAmount = this.storeResult = (SharedFloat) 0.0f;
  }
}

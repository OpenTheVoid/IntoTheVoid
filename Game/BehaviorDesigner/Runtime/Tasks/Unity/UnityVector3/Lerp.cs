// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityVector3.Lerp
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityVector3;

[TaskCategory("Unity/Vector3")]
[TaskDescription("Lerp the Vector3 by an amount.")]
public class Lerp : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The from value")]
  public SharedVector3 fromVector3;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The to value")]
  public SharedVector3 toVector3;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The amount to lerp")]
  public SharedFloat lerpAmount;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The lerp resut")]
  [RequiredField]
  public SharedVector3 storeResult;

  public override TaskStatus OnUpdate()
  {
    this.storeResult.Value = Vector3.Lerp(this.fromVector3.Value, this.toVector3.Value, this.lerpAmount.Value);
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.fromVector3 = this.toVector3 = this.storeResult = (SharedVector3) Vector3.zero;
    this.lerpAmount = (SharedFloat) 0.0f;
  }
}

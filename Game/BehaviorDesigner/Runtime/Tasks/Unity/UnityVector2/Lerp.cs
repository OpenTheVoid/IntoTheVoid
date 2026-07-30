// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityVector2.Lerp
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityVector2;

[TaskCategory("Unity/Vector2")]
[TaskDescription("Lerp the Vector2 by an amount.")]
public class Lerp : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The from value")]
  public SharedVector2 fromVector2;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The to value")]
  public SharedVector2 toVector2;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The amount to lerp")]
  public SharedFloat lerpAmount;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The lerp resut")]
  [RequiredField]
  public SharedVector2 storeResult;

  public override TaskStatus OnUpdate()
  {
    this.storeResult.Value = Vector2.Lerp(this.fromVector2.Value, this.toVector2.Value, this.lerpAmount.Value);
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.fromVector2 = this.toVector2 = this.storeResult = (SharedVector2) Vector2.zero;
    this.lerpAmount = (SharedFloat) 0.0f;
  }
}

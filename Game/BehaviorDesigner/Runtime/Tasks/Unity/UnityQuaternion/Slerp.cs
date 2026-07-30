// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityQuaternion.Slerp
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityQuaternion;

[TaskCategory("Unity/Quaternion")]
[TaskDescription("Spherically lerp between two quaternions.")]
public class Slerp : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The from rotation")]
  public SharedQuaternion fromQuaternion;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The to rotation")]
  public SharedQuaternion toQuaternion;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The amount to lerp")]
  public SharedFloat amount;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The stored result")]
  [RequiredField]
  public SharedQuaternion storeResult;

  public override TaskStatus OnUpdate()
  {
    this.storeResult.Value = Quaternion.Slerp(this.fromQuaternion.Value, this.toQuaternion.Value, this.amount.Value);
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.fromQuaternion = this.toQuaternion = this.storeResult = (SharedQuaternion) Quaternion.identity;
    this.amount = (SharedFloat) 0.0f;
  }
}

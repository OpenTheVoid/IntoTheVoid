// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityQuaternion.RotateTowards
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityQuaternion;

[TaskCategory("Unity/Quaternion")]
[TaskDescription("Stores the quaternion after a rotation.")]
public class RotateTowards : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The from rotation")]
  public SharedQuaternion fromQuaternion;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The to rotation")]
  public SharedQuaternion toQuaternion;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The maximum degrees delta")]
  public SharedFloat maxDeltaDegrees;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The stored result")]
  [RequiredField]
  public SharedQuaternion storeResult;

  public override TaskStatus OnUpdate()
  {
    this.storeResult.Value = Quaternion.RotateTowards(this.fromQuaternion.Value, this.toQuaternion.Value, this.maxDeltaDegrees.Value);
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.fromQuaternion = this.toQuaternion = this.storeResult = (SharedQuaternion) Quaternion.identity;
    this.maxDeltaDegrees = (SharedFloat) 0.0f;
  }
}

// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityQuaternion.AngleAxis
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityQuaternion;

[TaskCategory("Unity/Quaternion")]
[TaskDescription("Stores the rotation which rotates the specified degrees around the specified axis.")]
public class AngleAxis : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The number of degrees")]
  public SharedFloat degrees;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The axis direction")]
  public SharedVector3 axis;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The stored result")]
  [RequiredField]
  public SharedQuaternion storeResult;

  public override TaskStatus OnUpdate()
  {
    this.storeResult.Value = Quaternion.AngleAxis(this.degrees.Value, this.axis.Value);
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.degrees = (SharedFloat) 0.0f;
    this.axis = (SharedVector3) Vector3.zero;
    this.storeResult = (SharedQuaternion) Quaternion.identity;
  }
}

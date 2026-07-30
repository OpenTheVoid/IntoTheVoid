// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityVector3.Multiply
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityVector3;

[TaskCategory("Unity/Vector3")]
[TaskDescription("Multiply the Vector3 by a float.")]
public class Multiply : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The Vector3 to multiply of")]
  public SharedVector3 vector3Variable;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The value to multiply the Vector3 of")]
  public SharedFloat multiplyBy;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The multiplication resut")]
  [RequiredField]
  public SharedVector3 storeResult;

  public override TaskStatus OnUpdate()
  {
    this.storeResult.Value = this.vector3Variable.Value * this.multiplyBy.Value;
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.vector3Variable = this.storeResult = (SharedVector3) Vector3.zero;
    this.multiplyBy = (SharedFloat) 0.0f;
  }
}

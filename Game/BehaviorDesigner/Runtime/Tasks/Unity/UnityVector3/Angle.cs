// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityVector3.Angle
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityVector3;

[TaskCategory("Unity/Vector3")]
[TaskDescription("Returns the angle between two Vector3s.")]
public class Angle : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The first Vector3")]
  public SharedVector3 firstVector3;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The second Vector3")]
  public SharedVector3 secondVector3;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The angle")]
  [RequiredField]
  public SharedFloat storeResult;

  public override TaskStatus OnUpdate()
  {
    this.storeResult.Value = Vector3.Angle(this.firstVector3.Value, this.secondVector3.Value);
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.firstVector3 = this.secondVector3 = (SharedVector3) Vector3.zero;
    this.storeResult = (SharedFloat) 0.0f;
  }
}

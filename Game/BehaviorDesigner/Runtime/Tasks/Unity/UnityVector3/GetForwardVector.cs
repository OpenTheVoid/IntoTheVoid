// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityVector3.GetForwardVector
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityVector3;

[TaskCategory("Unity/Vector3")]
[TaskDescription("Stores the forward vector value.")]
public class GetForwardVector : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The stored result")]
  [RequiredField]
  public SharedVector3 storeResult;

  public override TaskStatus OnUpdate()
  {
    this.storeResult.Value = Vector3.forward;
    return TaskStatus.Success;
  }

  public override void OnReset() => this.storeResult = (SharedVector3) Vector3.zero;
}

// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityGameObject.Instantiate
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityGameObject;

[TaskCategory("Unity/GameObject")]
[TaskDescription("Instantiates a new GameObject. Returns Success.")]
public class Instantiate : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
  public SharedGameObject targetGameObject;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The position of the new GameObject")]
  public SharedVector3 position;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The rotation of the new GameObject")]
  public SharedQuaternion rotation = (SharedQuaternion) Quaternion.identity;
  [SharedRequired]
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The instantiated GameObject")]
  public SharedGameObject storeResult;

  public override TaskStatus OnUpdate()
  {
    this.storeResult.Value = Object.Instantiate<GameObject>(this.targetGameObject.Value, this.position.Value, this.rotation.Value);
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.targetGameObject = (SharedGameObject) null;
    this.position = (SharedVector3) Vector3.zero;
    this.rotation = (SharedQuaternion) Quaternion.identity;
  }
}

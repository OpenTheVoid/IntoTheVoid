// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.SharedVariables.SharedGameObjectToTransform
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.SharedVariables;

[TaskCategory("Unity/SharedVariable")]
[TaskDescription("Gets the Transform from the GameObject. Returns Success.")]
public class SharedGameObjectToTransform : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The GameObject to get the Transform of")]
  public SharedGameObject sharedGameObject;
  [RequiredField]
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The Transform to set")]
  public SharedTransform sharedTransform;

  public override TaskStatus OnUpdate()
  {
    if ((Object) this.sharedGameObject.Value == (Object) null)
      return TaskStatus.Failure;
    this.sharedTransform.Value = this.sharedGameObject.Value.GetComponent<Transform>();
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.sharedGameObject = (SharedGameObject) null;
    this.sharedTransform = (SharedTransform) null;
  }
}

// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.SharedVariables.SharedTransformToGameObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.SharedVariables;

[TaskCategory("Unity/SharedVariable")]
[TaskDescription("Gets the GameObject from the Transform component. Returns Success.")]
public class SharedTransformToGameObject : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The Transform component")]
  public SharedTransform sharedTransform;
  [RequiredField]
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The GameObject to set")]
  public SharedGameObject sharedGameObject;

  public override TaskStatus OnUpdate()
  {
    if ((Object) this.sharedTransform.Value == (Object) null)
      return TaskStatus.Failure;
    this.sharedGameObject.Value = this.sharedTransform.Value.gameObject;
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.sharedTransform = (SharedTransform) null;
    this.sharedGameObject = (SharedGameObject) null;
  }
}

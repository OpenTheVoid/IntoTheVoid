// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityTransform.GetChild
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityTransform;

[TaskCategory("Unity/Transform")]
[TaskDescription("Stores the transform child at the specified index. Returns Success.")]
public class GetChild : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
  public SharedGameObject targetGameObject;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The index of the child")]
  public SharedInt index;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The child of the Transform")]
  [RequiredField]
  public SharedTransform storeValue;
  private Transform targetTransform;
  private GameObject prevGameObject;

  public override void OnStart()
  {
    GameObject defaultGameObject = this.GetDefaultGameObject(this.targetGameObject.Value);
    if (!((Object) defaultGameObject != (Object) this.prevGameObject))
      return;
    this.targetTransform = defaultGameObject.GetComponent<Transform>();
    this.prevGameObject = defaultGameObject;
  }

  public override TaskStatus OnUpdate()
  {
    if ((Object) this.targetTransform == (Object) null)
    {
      Debug.LogWarning((object) "Transform is null");
      return TaskStatus.Failure;
    }
    this.storeValue.Value = this.targetTransform.GetChild(this.index.Value);
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.targetGameObject = (SharedGameObject) null;
    this.index = (SharedInt) 0;
    this.storeValue = (SharedTransform) null;
  }
}

// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityTransform.SetLocalEulerAngles
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityTransform;

[TaskCategory("Unity/Transform")]
[TaskDescription("Sets the local euler angles of the Transform. Returns Success.")]
public class SetLocalEulerAngles : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
  public SharedGameObject targetGameObject;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The local euler angles of the Transform")]
  public SharedVector3 localEulerAngles;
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
    this.targetTransform.localEulerAngles = this.localEulerAngles.Value;
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.targetGameObject = (SharedGameObject) null;
    this.localEulerAngles = (SharedVector3) Vector3.zero;
  }
}

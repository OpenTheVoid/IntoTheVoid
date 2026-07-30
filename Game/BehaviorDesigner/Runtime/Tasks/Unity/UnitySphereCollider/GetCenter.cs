// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnitySphereCollider.GetCenter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnitySphereCollider;

[TaskCategory("Unity/SphereCollider")]
[TaskDescription("Stores the center of the SphereCollider. Returns Success.")]
public class GetCenter : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
  public SharedGameObject targetGameObject;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The center of the SphereCollider")]
  [RequiredField]
  public SharedVector3 storeValue;
  private SphereCollider sphereCollider;
  private GameObject prevGameObject;

  public override void OnStart()
  {
    GameObject defaultGameObject = this.GetDefaultGameObject(this.targetGameObject.Value);
    if (!((Object) defaultGameObject != (Object) this.prevGameObject))
      return;
    this.sphereCollider = defaultGameObject.GetComponent<SphereCollider>();
    this.prevGameObject = defaultGameObject;
  }

  public override TaskStatus OnUpdate()
  {
    if ((Object) this.sphereCollider == (Object) null)
    {
      Debug.LogWarning((object) "SphereCollider is null");
      return TaskStatus.Failure;
    }
    this.storeValue.Value = this.sphereCollider.center;
    return TaskStatus.Success;
  }

  public override void OnReset() => this.storeValue = (SharedVector3) Vector3.zero;
}

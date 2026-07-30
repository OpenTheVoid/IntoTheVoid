// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityRigidbody.AddForceAtPosition
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityRigidbody;

[TaskCategory("Unity/Rigidbody")]
[TaskDescription("Applies a force at the specified position to the rigidbody. Returns Success.")]
public class AddForceAtPosition : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
  public SharedGameObject targetGameObject;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The amount of force to apply")]
  public SharedVector3 force;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The position of the force")]
  public SharedVector3 position;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The type of force")]
  public ForceMode forceMode;
  private Rigidbody rigidbody;
  private GameObject prevGameObject;

  public override void OnStart()
  {
    GameObject defaultGameObject = this.GetDefaultGameObject(this.targetGameObject.Value);
    if (!((Object) defaultGameObject != (Object) this.prevGameObject))
      return;
    this.rigidbody = defaultGameObject.GetComponent<Rigidbody>();
    this.prevGameObject = defaultGameObject;
  }

  public override TaskStatus OnUpdate()
  {
    if ((Object) this.rigidbody == (Object) null)
    {
      Debug.LogWarning((object) "Rigidbody is null");
      return TaskStatus.Failure;
    }
    this.rigidbody.AddForceAtPosition(this.force.Value, this.position.Value, this.forceMode);
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.targetGameObject = (SharedGameObject) null;
    this.force = (SharedVector3) Vector3.zero;
    this.position = (SharedVector3) Vector3.zero;
    this.forceMode = ForceMode.Force;
  }
}

// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityRigidbody2D.AddForceAtPosition
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityRigidbody2D;

[TaskCategory("Unity/Rigidbody2D")]
[TaskDescription("Applies a force at the specified position to the Rigidbody2D. Returns Success.")]
public class AddForceAtPosition : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
  public SharedGameObject targetGameObject;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The amount of force to apply")]
  public SharedVector2 force;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The position of the force")]
  public SharedVector2 position;
  private Rigidbody2D rigidbody2D;
  private GameObject prevGameObject;

  public override void OnStart()
  {
    GameObject defaultGameObject = this.GetDefaultGameObject(this.targetGameObject.Value);
    if (!((Object) defaultGameObject != (Object) this.prevGameObject))
      return;
    this.rigidbody2D = defaultGameObject.GetComponent<Rigidbody2D>();
    this.prevGameObject = defaultGameObject;
  }

  public override TaskStatus OnUpdate()
  {
    if ((Object) this.rigidbody2D == (Object) null)
    {
      Debug.LogWarning((object) "Rigidbody2D is null");
      return TaskStatus.Failure;
    }
    this.rigidbody2D.AddForceAtPosition(this.force.Value, this.position.Value);
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.targetGameObject = (SharedGameObject) null;
    this.force = (SharedVector2) Vector2.zero;
    this.position = (SharedVector2) Vector2.zero;
  }
}

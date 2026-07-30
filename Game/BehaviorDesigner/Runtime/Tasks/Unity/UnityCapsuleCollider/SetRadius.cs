// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityCapsuleCollider.SetRadius
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityCapsuleCollider;

[TaskCategory("Unity/CapsuleCollider")]
[TaskDescription("Sets the radius of the CapsuleCollider. Returns Success.")]
public class SetRadius : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
  public SharedGameObject targetGameObject;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The radius of the CapsuleCollider")]
  public SharedFloat radius;
  private CapsuleCollider capsuleCollider;
  private GameObject prevGameObject;

  public override void OnStart()
  {
    GameObject defaultGameObject = this.GetDefaultGameObject(this.targetGameObject.Value);
    if (!((Object) defaultGameObject != (Object) this.prevGameObject))
      return;
    this.capsuleCollider = defaultGameObject.GetComponent<CapsuleCollider>();
    this.prevGameObject = defaultGameObject;
  }

  public override TaskStatus OnUpdate()
  {
    if ((Object) this.capsuleCollider == (Object) null)
    {
      Debug.LogWarning((object) "CapsuleCollider is null");
      return TaskStatus.Failure;
    }
    this.capsuleCollider.radius = this.radius.Value;
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.targetGameObject = (SharedGameObject) null;
    this.radius = (SharedFloat) 0.0f;
  }
}

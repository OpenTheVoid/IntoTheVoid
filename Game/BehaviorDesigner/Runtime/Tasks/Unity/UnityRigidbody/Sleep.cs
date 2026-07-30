// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityRigidbody.Sleep
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityRigidbody;

[TaskCategory("Unity/Rigidbody")]
[TaskDescription("Forces the Rigidbody to sleep at least one frame. Returns Success.")]
public class Sleep : Conditional
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
  public SharedGameObject targetGameObject;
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
    this.rigidbody.Sleep();
    return TaskStatus.Success;
  }

  public override void OnReset() => this.targetGameObject = (SharedGameObject) null;
}

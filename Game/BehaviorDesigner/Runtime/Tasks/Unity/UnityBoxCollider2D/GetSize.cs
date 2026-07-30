// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityBoxCollider2D.GetSize
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityBoxCollider2D;

[TaskCategory("Unity/BoxCollider2D")]
[TaskDescription("Stores the size of the BoxCollider2D. Returns Success.")]
public class GetSize : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
  public SharedGameObject targetGameObject;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The size of the BoxCollider2D")]
  [RequiredField]
  public SharedVector2 storeValue;
  private BoxCollider2D boxCollider2D;
  private GameObject prevGameObject;

  public override void OnStart()
  {
    GameObject defaultGameObject = this.GetDefaultGameObject(this.targetGameObject.Value);
    if (!((Object) defaultGameObject != (Object) this.prevGameObject))
      return;
    this.boxCollider2D = defaultGameObject.GetComponent<BoxCollider2D>();
    this.prevGameObject = defaultGameObject;
  }

  public override TaskStatus OnUpdate()
  {
    if ((Object) this.boxCollider2D == (Object) null)
    {
      Debug.LogWarning((object) "BoxCollider2D is null");
      return TaskStatus.Failure;
    }
    this.storeValue.Value = this.boxCollider2D.size;
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.targetGameObject = (SharedGameObject) null;
    this.storeValue = (SharedVector2) Vector2.zero;
  }
}

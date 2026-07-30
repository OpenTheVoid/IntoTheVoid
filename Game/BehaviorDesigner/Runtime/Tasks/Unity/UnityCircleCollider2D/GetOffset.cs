// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityCircleCollider2D.GetOffset
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityCircleCollider2D;

[TaskCategory("Unity/CircleCollider2D")]
[TaskDescription("Stores the offset of the CircleCollider2D. Returns Success.")]
public class GetOffset : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
  public SharedGameObject targetGameObject;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The offset of the CircleCollider2D")]
  [RequiredField]
  public SharedVector3 storeValue;
  private CircleCollider2D circleCollider2D;
  private GameObject prevGameObject;

  public override void OnStart()
  {
    GameObject defaultGameObject = this.GetDefaultGameObject(this.targetGameObject.Value);
    if (!((Object) defaultGameObject != (Object) this.prevGameObject))
      return;
    this.circleCollider2D = defaultGameObject.GetComponent<CircleCollider2D>();
    this.prevGameObject = defaultGameObject;
  }

  public override TaskStatus OnUpdate()
  {
    if ((Object) this.circleCollider2D == (Object) null)
    {
      Debug.LogWarning((object) "CircleCollider2D is null");
      return TaskStatus.Failure;
    }
    this.storeValue.Value = (Vector3) this.circleCollider2D.offset;
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.targetGameObject = (SharedGameObject) null;
    this.storeValue = (SharedVector3) Vector3.zero;
  }
}

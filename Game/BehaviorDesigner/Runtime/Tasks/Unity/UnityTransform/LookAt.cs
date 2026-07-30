// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityTransform.LookAt
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Pathfinding;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityTransform;

[TaskCategory("Unity/Transform")]
[TaskDescription("Rotates the transform so the forward vector points at worldPosition. Returns Success.")]
public class LookAt : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
  public SharedGameObject targetGameObject;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The GameObject to look at. If null the world position will be used.")]
  public SharedGameObject targetLookAt;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Point to look at")]
  public SharedVector3 worldPosition;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Vector specifying the upward direction")]
  public Vector3 worldUp;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("临时禁用RichAI的旋转控制")]
  public bool disableRichAIRotation = true;
  private Transform targetTransform;
  private GameObject prevGameObject;
  private RichAI richAI;
  private bool originalEnableRotation;

  public override void OnStart()
  {
    GameObject defaultGameObject = this.GetDefaultGameObject(this.targetGameObject.Value);
    if (!((Object) defaultGameObject != (Object) this.prevGameObject))
      return;
    this.targetTransform = defaultGameObject.GetComponent<Transform>();
    this.prevGameObject = defaultGameObject;
    this.richAI = defaultGameObject.GetComponent<RichAI>();
    if (!((Object) this.richAI != (Object) null) || !this.disableRichAIRotation)
      return;
    this.originalEnableRotation = this.richAI.enableRotation;
    this.richAI.enableRotation = false;
  }

  public override TaskStatus OnUpdate()
  {
    if ((Object) this.targetTransform == (Object) null)
    {
      Debug.LogWarning((object) "Transform is null");
      return TaskStatus.Failure;
    }
    if ((Object) this.targetLookAt.Value != (Object) null)
      this.targetTransform.LookAt(this.targetLookAt.Value.transform);
    else
      this.targetTransform.LookAt(this.worldPosition.Value, this.worldUp);
    return TaskStatus.Success;
  }

  public override void OnEnd()
  {
    if (!((Object) this.richAI != (Object) null) || !this.disableRichAIRotation)
      return;
    this.richAI.enableRotation = this.originalEnableRotation;
  }

  public override void OnReset()
  {
    this.targetGameObject = (SharedGameObject) null;
    this.targetLookAt = (SharedGameObject) null;
    this.worldPosition = (SharedVector3) Vector3.up;
    this.worldUp = Vector3.up;
  }
}

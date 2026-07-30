// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityTransform.GetAngleToTarget
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityTransform;

[TaskCategory("Unity/Transform")]
[TaskDescription("Gets the Angle between a GameObject's forward direction and a target. Returns Success.")]
public class GetAngleToTarget : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The GameObject that the task operates on. If null the task GameObject is used.")]
  public SharedGameObject targetGameObject;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The target object to measure the angle to. If null the targetPosition will be used.")]
  public SharedGameObject targetObject;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The world position to measure an angle to. If the targetObject is also not null, this value is used as an offset from that object's position.")]
  public SharedVector3 targetPosition;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Ignore height differences when calculating the angle?")]
  public SharedBool ignoreHeight = (SharedBool) true;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The angle to the target")]
  [RequiredField]
  public SharedFloat storeValue;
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
    Vector3 vector3 = !((Object) this.targetObject.Value != (Object) null) ? this.targetPosition.Value : this.targetObject.Value.transform.InverseTransformPoint(this.targetPosition.Value);
    if (this.ignoreHeight.Value)
      vector3.y = this.targetTransform.position.y;
    this.storeValue.Value = Vector3.Angle(vector3 - this.targetTransform.position, this.targetTransform.forward);
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.targetGameObject = (SharedGameObject) null;
    this.targetObject = (SharedGameObject) null;
    this.targetPosition = (SharedVector3) Vector3.zero;
    this.ignoreHeight = (SharedBool) true;
    this.storeValue = (SharedFloat) 0.0f;
  }
}

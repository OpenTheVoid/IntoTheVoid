// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityPhysics.Raycast
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityPhysics;

[TaskCategory("Unity/Physics")]
[TaskDescription("Casts a ray against all colliders in the scene. Returns success if a collider was hit.")]
public class Raycast : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Starts the ray at the GameObject's position. If null the originPosition will be used")]
  public SharedGameObject originGameObject;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Starts the ray at the position. Only used if originGameObject is null")]
  public SharedVector3 originPosition;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The direction of the ray")]
  public SharedVector3 direction;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The length of the ray. Set to -1 for infinity")]
  public SharedFloat distance = -1f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Selectively ignore colliders")]
  public LayerMask layerMask = -1;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Cast the ray in world or local space. The direction is in world space if no GameObject is specified")]
  public Space space = Space.Self;
  [SharedRequired]
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Stores the hit object of the raycast")]
  public SharedGameObject storeHitObject;
  [SharedRequired]
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Stores the hit point of the raycast")]
  public SharedVector3 storeHitPoint;
  [SharedRequired]
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Stores the hit normal of the raycast")]
  public SharedVector3 storeHitNormal;
  [SharedRequired]
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Stores the hit distance of the raycast")]
  public SharedFloat storeHitDistance;

  public override TaskStatus OnUpdate()
  {
    Vector3 direction = this.direction.Value;
    Vector3 position;
    if ((Object) this.originGameObject.Value != (Object) null)
    {
      position = this.originGameObject.Value.transform.position;
      if (this.space == Space.Self)
        direction = this.originGameObject.Value.transform.TransformDirection(this.direction.Value);
    }
    else
      position = this.originPosition.Value;
    RaycastHit hitInfo;
    if (!Physics.Raycast(position, direction, out hitInfo, (double) this.distance.Value == -1.0 ? float.PositiveInfinity : this.distance.Value, (int) this.layerMask))
      return TaskStatus.Failure;
    this.storeHitObject.Value = hitInfo.collider.gameObject;
    this.storeHitPoint.Value = hitInfo.point;
    this.storeHitNormal.Value = hitInfo.normal;
    this.storeHitDistance.Value = hitInfo.distance;
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.originGameObject = (SharedGameObject) null;
    this.originPosition = (SharedVector3) Vector3.zero;
    this.direction = (SharedVector3) Vector3.zero;
    this.distance = -1f;
    this.layerMask = -1;
    this.space = Space.Self;
  }
}

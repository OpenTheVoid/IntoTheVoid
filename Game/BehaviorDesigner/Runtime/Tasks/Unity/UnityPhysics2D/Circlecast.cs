// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Unity.UnityPhysics2D.Circlecast
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Unity.UnityPhysics2D;

[TaskCategory("Unity/Physics2D")]
[TaskDescription("Casts a circle against all colliders in the scene. Returns success if a collider was hit.")]
public class Circlecast : Action
{
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Starts the circlecast at the GameObject's position. If null the originPosition will be used.")]
  public SharedGameObject originGameObject;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Starts the circlecast at the position. Only used if originGameObject is null.")]
  public SharedVector2 originPosition;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The radius of the circlecast")]
  public SharedFloat radius;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The direction of the circlecast")]
  public SharedVector2 direction;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("The length of the ray. Set to -1 for infinity.")]
  public SharedFloat distance = -1f;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Selectively ignore colliders.")]
  public LayerMask layerMask = -1;
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Use world or local space. The direction is in world space if no GameObject is specified.")]
  public Space space = Space.Self;
  [SharedRequired]
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Stores the hit object of the circlecast.")]
  public SharedGameObject storeHitObject;
  [SharedRequired]
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Stores the hit point of the circlecast.")]
  public SharedVector2 storeHitPoint;
  [SharedRequired]
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Stores the hit normal of the circlecast.")]
  public SharedVector2 storeHitNormal;
  [SharedRequired]
  [BehaviorDesigner.Runtime.Tasks.Tooltip("Stores the hit distance of the circlecast.")]
  public SharedFloat storeHitDistance;

  public override TaskStatus OnUpdate()
  {
    Vector2 direction = this.direction.Value;
    Vector2 position;
    if ((Object) this.originGameObject.Value != (Object) null)
    {
      position = (Vector2) this.originGameObject.Value.transform.position;
      if (this.space == Space.Self)
        direction = (Vector2) this.originGameObject.Value.transform.TransformDirection((Vector3) this.direction.Value);
    }
    else
      position = this.originPosition.Value;
    RaycastHit2D raycastHit2D = Physics2D.CircleCast(position, this.radius.Value, direction, (double) this.distance.Value == -1.0 ? float.PositiveInfinity : this.distance.Value, (int) this.layerMask);
    if (!((Object) raycastHit2D.collider != (Object) null))
      return TaskStatus.Failure;
    this.storeHitObject.Value = raycastHit2D.collider.gameObject;
    this.storeHitPoint.Value = raycastHit2D.point;
    this.storeHitNormal.Value = raycastHit2D.normal;
    this.storeHitDistance.Value = raycastHit2D.distance;
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    this.originGameObject = (SharedGameObject) null;
    this.originPosition = (SharedVector2) Vector2.zero;
    this.direction = (SharedVector2) Vector2.zero;
    this.radius = (SharedFloat) 0.0f;
    this.distance = -1f;
    this.layerMask = -1;
    this.space = Space.Self;
  }
}

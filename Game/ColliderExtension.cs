// Decompiled with JetBrains decompiler
// Type: ColliderExtension
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using UnityEngine;

#nullable disable
public static class ColliderExtension
{
  public static float ColliderRadiusMultiplier(this CollisionType collisionType, Transform entity)
  {
    Vector3 lossyScale = entity.lossyScale;
    if (collisionType.type != ColliderType.CapsuleCollider)
      return Mathf.Max(lossyScale.x, Mathf.Max(lossyScale.y, lossyScale.z));
    if (collisionType.direction == 1)
      return Mathf.Max(lossyScale.x, lossyScale.z);
    return collisionType.direction == 2 ? Mathf.Max(lossyScale.x, lossyScale.y) : Mathf.Max(lossyScale.y, lossyScale.z);
  }

  public static Vector3 CapsuleColliderDirection(this CollisionType collisionTyp)
  {
    return collisionTyp.direction != 1 ? (collisionTyp.direction != 2 ? Vector3.right : Vector3.forward) : Vector3.up;
  }

  public static float CapsuleColliderHeightMultiplier(
    this CollisionType capsuleCollision,
    Transform entity)
  {
    if (capsuleCollision.direction == 1)
      return entity.lossyScale.y;
    return capsuleCollision.direction == 2 ? entity.lossyScale.z : entity.lossyScale.x;
  }

  public static float ColliderRadiusMultiplier(
    this CollisionCastData collisionType,
    Transform entity)
  {
    Vector3 lossyScale = entity.lossyScale;
    return collisionType is CapsuleCast ? Mathf.Max(lossyScale.y, lossyScale.z) : Mathf.Max(lossyScale.x, Mathf.Max(lossyScale.y, lossyScale.z));
  }
}

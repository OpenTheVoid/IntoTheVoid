// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Utility.MathUtility
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Utility;

public class MathUtility
{
  public const float RigidbodyForceMultiplier = 50f;
  private static Dictionary<Collider, Transform> m_ColliderTransformMap = new Dictionary<Collider, Transform>();

  public static float FrictionValue(
    PhysicMaterial material1,
    PhysicMaterial material2,
    bool dynamicFriction)
  {
    return material1.frictionCombine == PhysicMaterialCombine.Maximum || material2.frictionCombine == PhysicMaterialCombine.Maximum ? (!dynamicFriction ? Mathf.Max(material1.staticFriction, material2.staticFriction) : Mathf.Max(material1.dynamicFriction, material2.dynamicFriction)) : (material1.frictionCombine == PhysicMaterialCombine.Minimum || material2.frictionCombine == PhysicMaterialCombine.Minimum ? (!dynamicFriction ? Mathf.Min(material1.staticFriction, material2.staticFriction) : Mathf.Min(material1.dynamicFriction, material2.dynamicFriction)) : (material1.frictionCombine == PhysicMaterialCombine.Multiply || material2.frictionCombine == PhysicMaterialCombine.Multiply ? (!dynamicFriction ? material1.staticFriction * material2.staticFriction : material1.dynamicFriction * material2.dynamicFriction) : (!dynamicFriction ? (float) (((double) material1.staticFriction + (double) material2.staticFriction) / 2.0) : (float) (((double) material1.dynamicFriction + (double) material2.dynamicFriction) / 2.0))));
  }

  public static float BouncinessValue(PhysicMaterial material1, PhysicMaterial material2)
  {
    if (material1.bounceCombine == PhysicMaterialCombine.Maximum || material2.bounceCombine == PhysicMaterialCombine.Maximum)
      return Mathf.Max(material1.bounciness, material2.bounciness);
    if (material1.bounceCombine == PhysicMaterialCombine.Minimum || material2.bounceCombine == PhysicMaterialCombine.Minimum)
      return Mathf.Min(material1.bounciness, material2.bounciness);
    return material1.bounceCombine == PhysicMaterialCombine.Multiply || material2.bounceCombine == PhysicMaterialCombine.Multiply ? material1.bounciness * material2.bounciness : (float) (((double) material1.bounciness + (double) material2.bounciness) / 2.0);
  }

  public static Vector3 TransformPoint(
    Vector3 worldPosition,
    Quaternion rotation,
    Vector3 localPosition)
  {
    return worldPosition + rotation * localPosition;
  }

  public static Vector3 InverseTransformPoint(
    Vector3 worldPosition,
    Quaternion rotation,
    Vector3 position)
  {
    Vector3 vector3 = position - worldPosition;
    return Quaternion.Inverse(rotation) * vector3;
  }

  public static Vector3 TransformDirection(Vector3 direction, Quaternion rotation)
  {
    return rotation * direction;
  }

  public static Vector3 InverseTransformDirection(Vector3 direction, Quaternion rotation)
  {
    return Quaternion.Inverse(rotation) * direction;
  }

  public static Quaternion TransformQuaternion(Quaternion worldRotation, Quaternion rotation)
  {
    return worldRotation * rotation;
  }

  public static Quaternion InverseTransformQuaternion(Quaternion worldRotation, Quaternion rotation)
  {
    return Quaternion.Inverse(worldRotation) * rotation;
  }

  public static void Cylinder2CapsuleColliderEndCaps(
    Vector3 lossyScale,
    Vector3 center,
    float height,
    float radius,
    Vector3 position,
    Quaternion rotation,
    out Vector3 firstEndCap,
    out Vector3 secondEndCap)
  {
    Vector3 up = Vector3.up;
    float y = lossyScale.y;
    float num = Mathf.Max(lossyScale.x, lossyScale.z);
    firstEndCap = MathUtility.TransformPoint(position, rotation, Vector3.Scale(center, lossyScale) + up * (float) (-((double) height * (double) y * 0.5) + (double) radius * (double) num));
    secondEndCap = firstEndCap + rotation * up * (float) ((double) height * (double) y - (double) radius * (double) num * 2.0);
  }

  public static void Cylinder2CapsuleColliderEndCaps(
    Transform transform,
    Vector3 center,
    float height,
    float radius,
    Vector3 position,
    Quaternion rotation,
    out Vector3 firstEndCap,
    out Vector3 secondEndCap)
  {
    Vector3 up = Vector3.up;
    float y = transform.lossyScale.y;
    Vector3 lossyScale = transform.lossyScale;
    float num = Mathf.Max(lossyScale.x, lossyScale.z);
    firstEndCap = MathUtility.TransformPoint(position, rotation, Vector3.Scale(center, lossyScale) + up * (float) (-((double) height * (double) y * 0.5) + (double) radius * (double) num));
    secondEndCap = firstEndCap + rotation * up * (float) ((double) height * (double) y - (double) radius * (double) num * 2.0);
  }

  public static void CapsuleColliderEndCaps(
    CapsuleCollider capsuleCollider,
    Vector3 position,
    Quaternion rotation,
    out Vector3 firstEndCap,
    out Vector3 secondEndCap)
  {
    Vector3 vector3 = MathUtility.CapsuleColliderDirection(capsuleCollider);
    float num1 = MathUtility.CapsuleColliderHeightMultiplier(capsuleCollider);
    float num2 = MathUtility.ColliderRadiusMultiplier((Collider) capsuleCollider);
    firstEndCap = MathUtility.TransformPoint(position, rotation, Vector3.Scale(capsuleCollider.center, capsuleCollider.transform.lossyScale) + vector3 * (float) (-((double) capsuleCollider.height * (double) num1 * 0.5) + (double) capsuleCollider.radius * (double) num2));
    secondEndCap = firstEndCap + rotation * vector3 * (float) ((double) capsuleCollider.height * (double) num1 - (double) capsuleCollider.radius * (double) num2 * 2.0);
  }

  public static void CapsuleColliderEndCaps(
    float height,
    float radius,
    Vector3 center,
    Vector3 direction,
    Vector3 position,
    Quaternion rotation,
    out Vector3 firstEndCap,
    out Vector3 secondEndCap)
  {
    firstEndCap = MathUtility.TransformPoint(position, rotation, center + direction * ((float) -((double) height * 0.5) + radius));
    secondEndCap = firstEndCap + rotation * direction * (height - radius * 2f);
  }

  public static Vector3 CapsuleColliderDirection(CapsuleCollider capsuleCollider)
  {
    return capsuleCollider.direction != 1 ? (capsuleCollider.direction != 2 ? Vector3.right : Vector3.forward) : Vector3.up;
  }

  public static float ClampInnerAngle(float angle)
  {
    if ((double) angle < -180.0)
      angle += 360f;
    if ((double) angle > 180.0)
      angle -= 360f;
    return angle;
  }

  public static float ClampAngle(float angle)
  {
    if ((double) angle < 0.0)
      angle += 360f;
    if ((double) angle > 360.0)
      angle -= 360f;
    return angle;
  }

  public static float ClampAngle(float angle, float min, float max)
  {
    float f1 = MathUtility.ClampInnerAngle(min - angle);
    float f2 = MathUtility.ClampInnerAngle(angle - max);
    return (double) Mathf.Abs(f1) < (double) Mathf.Abs(f2) ? ((double) f1 <= 0.0 ? angle : min) : ((double) f2 <= 0.0 ? angle : max);
  }

  public static float ClampAngle(float angle, float deltaAngle, float min, float max)
  {
    double f1 = (double) MathUtility.ClampInnerAngle(min - angle);
    float f2 = MathUtility.ClampInnerAngle(angle - max);
    return (double) Mathf.Abs((float) f1) < (double) Mathf.Abs(f2) ? ((double) MathUtility.ClampInnerAngle(min - (angle + deltaAngle)) <= 0.0 ? angle + deltaAngle : min) : ((double) MathUtility.ClampInnerAngle(angle + deltaAngle - max) <= 0.0 ? angle + deltaAngle : max);
  }

  public static Quaternion QuaternionFromMatrix(Matrix4x4 matrix)
  {
    return Quaternion.LookRotation((Vector3) matrix.GetColumn(2), (Vector3) matrix.GetColumn(1));
  }

  public static Vector3 PositionFromMatrix(Matrix4x4 matrix) => (Vector3) matrix.GetColumn(3);

  public static Matrix4x4 ApplyRotationToChildMatrices(
    Transform current,
    Transform root,
    Quaternion deltaRotation)
  {
    return (Object) current != (Object) root ? MathUtility.ApplyRotationToChildMatrices(current.parent, root, deltaRotation) * Matrix4x4.TRS(current.localPosition, current.localRotation, current.localScale) : Matrix4x4.TRS(current.localPosition, current.localRotation * deltaRotation, current.localScale);
  }

  public static Vector3 ClosestPointOnCollider(
    Transform transform,
    Collider collider,
    Vector3 point,
    Vector3 moveDirection,
    bool sphereCheck,
    bool lowerPoint)
  {
    if (collider is CapsuleCollider)
      return MathUtility.ClosestPointOnCapsule(transform, collider as CapsuleCollider, point, moveDirection, sphereCheck, lowerPoint);
    SphereCollider sphereCollider = collider as SphereCollider;
    return MathUtility.ClosestPointOnSphere(transform, point, collider.transform.TransformPoint(sphereCollider.center), sphereCollider.radius * MathUtility.ColliderRadiusMultiplier(collider), sphereCheck, lowerPoint);
  }

  private static Vector3 ClosestPointOnCapsule(
    Transform transform,
    CapsuleCollider capsuleCollider,
    Vector3 point,
    Vector3 moveDirection,
    bool sphereCheck,
    bool lowerPoint)
  {
    Vector3 lhs1 = capsuleCollider.direction != 1 ? (capsuleCollider.direction != 2 ? capsuleCollider.transform.right : capsuleCollider.transform.forward) : capsuleCollider.transform.up;
    float num1 = MathUtility.CapsuleColliderHeightMultiplier(capsuleCollider);
    float num2 = MathUtility.ColliderRadiusMultiplier((Collider) capsuleCollider);
    Vector3 vector3_1 = capsuleCollider.transform.TransformPoint(capsuleCollider.center) + moveDirection;
    float num3 = (float) ((double) capsuleCollider.height * (double) num1 * 0.5 - (double) capsuleCollider.radius * (double) num2);
    Vector3 vector3_2 = vector3_1 - lhs1 * num3;
    Vector3 vector3_3 = vector3_1 + lhs1 * num3;
    Vector3 vector3_4 = (point - vector3_1).normalized;
    Vector3 lhs2 = point - vector3_2;
    Vector3 vector3_5 = vector3_3 - vector3_2;
    Vector3 rhs = vector3_5;
    float num4 = Vector3.Dot(lhs2, rhs) / Vector3.Dot(vector3_5, vector3_5);
    if ((double) num4 >= 0.0 && (double) num4 <= 1.0)
    {
      Vector3 vector3_6 = vector3_2 + num4 * vector3_5;
      Vector3 direction1 = (point - vector3_6).normalized * capsuleCollider.radius * num2;
      if (lowerPoint)
      {
        Vector3 direction2 = transform.InverseTransformDirection(direction1);
        if ((double) direction2.y > 0.0)
        {
          direction2.y *= -1f;
          direction1 = transform.TransformDirection(direction2);
        }
      }
      return vector3_6 + direction1;
    }
    if (lowerPoint)
    {
      Vector3 direction = transform.InverseTransformDirection(vector3_4);
      if ((double) direction.y > 0.0)
      {
        direction.y *= -1f;
        vector3_4 = transform.TransformDirection(direction);
      }
    }
    float f = Vector3.Dot(lhs1, vector3_4);
    Vector3 sphereCenter = vector3_1 + lhs1 * num3 * Mathf.Sign(f);
    return MathUtility.ClosestPointOnSphere(transform, point, sphereCenter, capsuleCollider.radius * num2, sphereCheck, lowerPoint);
  }

  private static Vector3 ClosestPointOnSphere(
    Transform transform,
    Vector3 point,
    Vector3 sphereCenter,
    float radius,
    bool sphereCheck,
    bool lowerPoint)
  {
    Vector3 zero = Vector3.zero;
    Vector3 vector3_1 = MathUtility.InverseTransformPoint(sphereCenter, transform.rotation, point);
    Vector3 vector3_2;
    if (sphereCheck || (double) vector3_1.y > (double) radius)
    {
      Vector3 direction1 = (point - sphereCenter).normalized;
      if (lowerPoint)
      {
        Vector3 direction2 = transform.InverseTransformDirection(direction1);
        if ((double) direction2.y > 0.0)
        {
          direction2.y *= -1f;
          direction1 = transform.TransformDirection(direction2);
        }
      }
      vector3_2 = sphereCenter + direction1 * radius;
    }
    else
    {
      vector3_1.y = 0.0f;
      float magnitude = vector3_1.magnitude;
      vector3_2 = (double) magnitude >= (double) radius ? sphereCenter - transform.up * radius : sphereCenter - transform.up * Mathf.Sqrt((float) ((double) radius * (double) radius - (double) magnitude * (double) magnitude));
    }
    return vector3_2;
  }

  public static float CapsuleColliderHeightMultiplier(CapsuleCollider capsuleCollider)
  {
    Transform transform;
    if (!MathUtility.m_ColliderTransformMap.TryGetValue((Collider) capsuleCollider, out transform))
    {
      transform = capsuleCollider.transform;
      MathUtility.m_ColliderTransformMap.Add((Collider) capsuleCollider, transform);
    }
    if (capsuleCollider.direction == 1)
      return transform.lossyScale.y;
    return capsuleCollider.direction == 2 ? transform.lossyScale.z : transform.lossyScale.x;
  }

  public static float ColliderRadiusMultiplier(Collider collider)
  {
    Transform transform;
    if (!MathUtility.m_ColliderTransformMap.TryGetValue(collider, out transform))
    {
      transform = collider.transform;
      MathUtility.m_ColliderTransformMap.Add(collider, transform);
    }
    Vector3 lossyScale = transform.lossyScale;
    if (!(collider is CapsuleCollider))
      return Mathf.Max(lossyScale.x, Mathf.Max(lossyScale.y, lossyScale.z));
    CapsuleCollider capsuleCollider = collider as CapsuleCollider;
    if (capsuleCollider.direction == 1)
      return Mathf.Max(lossyScale.x, lossyScale.z);
    return capsuleCollider.direction == 2 ? Mathf.Max(lossyScale.x, lossyScale.y) : Mathf.Max(lossyScale.y, lossyScale.z);
  }

  public static bool IsUnderCollider(Transform transform, Collider collider, Vector3 point)
  {
    Vector3 position = collider is SphereCollider ? (collider as SphereCollider).center : (collider as CapsuleCollider).center;
    return (double) transform.InverseTransformDirection(point - collider.transform.TransformPoint(position)).y <= 1.0 / 1000.0;
  }

  public static float LocalColliderHeight(Transform transform, Collider collider)
  {
    float y = (float) ((collider is CapsuleCollider ? (double) (collider as CapsuleCollider).height : (double) (collider as SphereCollider).radius) * 100.0);
    Vector3 position = MathUtility.ClosestPointOnCollider(transform, collider, transform.TransformPoint(0.0f, y, 0.0f), Vector3.zero, true, false);
    return transform.InverseTransformPoint(position).y;
  }

  public static float InversePow(float b, float value) => Mathf.Log(value) / Mathf.Log(b);

  public static float Round(float value, int factor)
  {
    return Mathf.Round(value * (float) factor) / (float) factor;
  }

  public static Quaternion Round(Quaternion value, int factor)
  {
    value.x = MathUtility.Round(value.x, factor);
    value.y = MathUtility.Round(value.y, factor);
    value.z = MathUtility.Round(value.z, factor);
    value.w = MathUtility.Round(value.w, factor);
    return value;
  }

  public static bool IsUniform(Vector3 scale)
  {
    return (double) Mathf.Abs(scale.x - scale.y) < 9.9999997473787516E-06 && (double) Mathf.Abs(scale.y - scale.z) < 9.9999997473787516E-06;
  }

  public static bool InLayerMask(int layer, int layerMask)
  {
    return (1 << layer & layerMask) == 1 << layer;
  }

  public static int Concatenate(int a, int b, int c) => a * 1000000 + b * 1000 + c;

  public static Vector3 GetColliderCenterPos(Transform transform, Collider collider)
  {
    switch (collider)
    {
      case CapsuleCollider capsuleCollider:
        return transform.TransformPoint(capsuleCollider.center);
      case SphereCollider sphereCollider:
        return transform.TransformPoint(sphereCollider.center);
      case BoxCollider boxCollider:
        return transform.TransformPoint(boxCollider.center);
      default:
        return transform.position;
    }
  }
}

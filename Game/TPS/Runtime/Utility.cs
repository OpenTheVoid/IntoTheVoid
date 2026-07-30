// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Utility
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DrawSystem;
using GameFramework.Pool;
using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Game;
using Opsive.UltimateCharacterController.Utility;
using Pathfinding;
using Pathfinding.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using TPSData;
using Unity.Collections;
using Unity.Profiling;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public static class Utility
{
  private static readonly ProfilerMarker s_PreparePerfMarker = new ProfilerMarker("CheckOverlapCast");
  private static Vector3[] rayOffsets = new Vector3[6]
  {
    new Vector3(0.0f, 0.0f, 0.0f),
    new Vector3(0.0f, 0.1f, 0.0f),
    new Vector3(0.1f, 0.0f, 0.0f),
    new Vector3(-0.1f, 0.0f, 0.0f),
    new Vector3(0.0f, 0.0f, 0.1f),
    new Vector3(0.0f, 0.0f, -0.1f)
  };
  public static readonly string[] QuestEntityUniversalEventArray = new string[9]
  {
    "None",
    "EntityUniversalEvent1",
    "EntityUniversalEvent2",
    "EntityUniversalEvent3",
    "EntityUniversalEvent4",
    "EntityUniversalEvent5",
    "EntityUniversalEvent6",
    "EntityUniversalEvent7",
    "EntityUniversalEvent8"
  };
  public const int Mod = 1000000007;

  public static Vector3 Mult(this Vector3 one, Vector3 two)
  {
    return new Vector3(one.x * two.x, one.y * two.y, one.z * two.z);
  }

  public static Vector3 GetFireDirection(Vector3 firePoint, LayerMask impactLayers)
  {
    ILookSource lookSource = Singleton<CameraManager>.GetInstance().LookSource;
    if (lookSource == null)
      return Vector3.forward;
    RaycastHit hitInfo;
    return Physics.Raycast(new Ray(lookSource.Transform.position, lookSource.Transform.forward), out hitInfo, 100f, (int) impactLayers) ? (hitInfo.point - firePoint).normalized : (lookSource.Transform.position + lookSource.Transform.forward * 100f - firePoint).normalized;
  }

  public static Vector3 GetCrosshairTargetPoint(LayerMask impactLayers)
  {
    ILookSource lookSource = Singleton<CameraManager>.GetInstance().LookSource;
    if (lookSource == null)
      return Vector3.forward;
    CharacterObject character = Singleton<GameGlobalManager>.GetInstance().Character;
    Plane plane = new Plane(character.transform.forward, character.transform.position);
    Ray ray = new Ray(lookSource.Transform.position, lookSource.Transform.forward);
    float enter = 0.0f;
    plane.Raycast(ray, out enter);
    ray.origin = ray.GetPoint(enter);
    RaycastHit hitInfo;
    Physics.Raycast(ray, out hitInfo, 100f, (int) impactLayers);
    return hitInfo.point;
  }

  public static Vector3 FireDirection(
    Vector3 firePoint,
    LayerMask impactLayers,
    bool characterLookDirection = true)
  {
    Opsive.UltimateCharacterController.Camera.CameraController cameraController = Singleton<CameraManager>.GetInstance().CameraController;
    if ((UnityEngine.Object) cameraController != (UnityEngine.Object) null)
      return cameraController.LookDirection(firePoint, characterLookDirection, (int) impactLayers, true);
    LogManager.LogError("Error: cameraController == null!");
    return Vector3.forward;
  }

  [Obsolete("对联机极其不友好!!!!! 请在获取到玩家后，对玩家调用 unit.CrossDirection()")]
  public static Vector3 CrossDirection(float radius = -1f)
  {
    Opsive.UltimateCharacterController.Camera.CameraController cameraController = Singleton<CameraManager>.GetInstance().CameraController;
    if ((UnityEngine.Object) cameraController != (UnityEngine.Object) null)
      return cameraController.GetCrossHairDirection(radius) * Vector3.forward;
    LogManager.LogError("Error: cameraController == null!");
    return Vector3.forward;
  }

  public static Vector3 GetHitDistance(Vector3 firePoint, float distance, LayerMask impactLayers)
  {
    ILookSource lookSource = Singleton<CameraManager>.GetInstance().LookSource;
    if (lookSource == null)
      return Vector3.forward;
    RaycastHit hitInfo;
    return Physics.Raycast(new Ray(lookSource.Transform.position, lookSource.Transform.forward), out hitInfo, distance, (int) impactLayers) ? hitInfo.point - firePoint : lookSource.Transform.position + lookSource.Transform.forward * distance - firePoint;
  }

  public static Vector3 CameraPosition()
  {
    Opsive.UltimateCharacterController.Camera.CameraController cameraController = Singleton<CameraManager>.GetInstance().CameraController;
    if ((UnityEngine.Object) cameraController != (UnityEngine.Object) null)
      return cameraController.transform.position;
    LogManager.LogError("Error: LookSource == null!");
    return Vector3.one;
  }

  public static bool CameraRayCast(
    float maxDistance,
    LayerMask impactLayers,
    out RaycastHit hitInfo)
  {
    return Physics.Raycast(TPS.RunTime.Utility.CameraPosition(), TPS.RunTime.Utility.CrossDirection(), out hitInfo, maxDistance, (int) impactLayers, QueryTriggerInteraction.Ignore);
  }

  public static bool CameraRayCast(
    Vector3 startPos,
    float maxDistance,
    LayerMask impactLayers,
    out RaycastHit hitInfo)
  {
    return Physics.Raycast(startPos, TPS.RunTime.Utility.CrossDirection(), out hitInfo, maxDistance, (int) impactLayers, QueryTriggerInteraction.Ignore);
  }

  public static int CameraRayCastNonAlloc(
    float maxDistance,
    LayerMask impactLayers,
    RaycastHit[] hitInfo)
  {
    return Physics.RaycastNonAlloc(TPS.RunTime.Utility.CameraPosition(), TPS.RunTime.Utility.CrossDirection(), hitInfo, maxDistance, (int) impactLayers);
  }

  public static int CameraSphereCastNonAlloc(
    float maxDistance,
    float radius,
    LayerMask impactLayers,
    RaycastHit[] hitInfo)
  {
    return Physics.SphereCastNonAlloc(TPS.RunTime.Utility.CameraPosition(), radius, TPS.RunTime.Utility.CrossDirection(), hitInfo, maxDistance, (int) impactLayers);
  }

  public static int CameraBoxCastNonAlloc(
    float maxDistance,
    Vector3 halfExtents,
    LayerMask impactLayers,
    RaycastHit[] hitInfo)
  {
    return Physics.BoxCastNonAlloc(TPS.RunTime.Utility.CameraPosition(), halfExtents, TPS.RunTime.Utility.CrossDirection(), hitInfo, Quaternion.LookRotation(TPS.RunTime.Utility.CrossDirection()), maxDistance, (int) impactLayers);
  }

  public static BeObject TryGetBeObject(this GameObject go)
  {
    if ((UnityEngine.Object) go == (UnityEngine.Object) null)
      return (BeObject) null;
    BeObject cachedComponent = GameObjectExtensions.GetCachedComponent<BeObject>(go);
    return (UnityEngine.Object) cachedComponent != (UnityEngine.Object) null ? cachedComponent : GameObjectExtensions.GetCachedParentComponent<BeObject>(go);
  }

  public static BeObject TryGetBeObjectByCollider(this Collider collider)
  {
    return collider.TryGetBeUnitByCollider()?.beObject;
  }

  public static BeUnit TryGetBeUnit(this GameObject go)
  {
    BeObject beObject = go.TryGetBeObject();
    return !((UnityEngine.Object) beObject == (UnityEngine.Object) null) ? beObject.beUnit : (BeUnit) null;
  }

  public static BeUnit TryGetBeUnitByCollider(this Collider collider)
  {
    HurtBox cachedComponent1 = GameObjectExtensions.GetCachedComponent<HurtBox>(collider.gameObject);
    if ((UnityEngine.Object) cachedComponent1 != (UnityEngine.Object) null)
      return cachedComponent1.TryGetOwnerBeObject()?.beUnit;
    BeObject cachedComponent2 = GameObjectExtensions.GetCachedComponent<BeObject>(collider.gameObject);
    if ((UnityEngine.Object) cachedComponent2 != (UnityEngine.Object) null)
      return cachedComponent2.beUnit;
    BeObject componentInParent = collider.GetComponentInParent<BeObject>();
    return (UnityEngine.Object) componentInParent != (UnityEngine.Object) null ? componentInParent.beUnit : (BeUnit) null;
  }

  public static bool ProjectionOnGround(ref Vector3 pos)
  {
    int layerMask = 1 << LayerManager.Wall | 1 << LayerManager.MovingPlatform;
    RaycastHit hitInfo;
    if (!Physics.Raycast(pos + Vector3.up * 0.5f, Vector3.down, out hitInfo, 100f, layerMask))
      return false;
    if ((UnityEngine.Object) hitInfo.collider != (UnityEngine.Object) null)
      pos = hitInfo.point;
    return true;
  }

  public static bool SmartOverlapCast(
    CollisionType collisionType,
    GameObject entityGO,
    LayerMask layerMask,
    HashSet<Collider> colliders,
    int initialSize = 200,
    int maxSize = 1000,
    QueryTriggerInteraction queryTriggerInteraction = QueryTriggerInteraction.Ignore)
  {
    if ((UnityEngine.Object) entityGO == (UnityEngine.Object) null)
      return false;
    using (TPS.RunTime.Utility.s_PreparePerfMarker.Auto())
    {
      int minimumLength = initialSize;
      Collider[] colliderArray = GameFramework.Pool.ArrayPool<Collider>.Shared.Rent(minimumLength);
      bool flag = false;
      try
      {
        int num = TPS.RunTime.Utility._PerformOverlapCast(collisionType, entityGO, colliderArray, layerMask, queryTriggerInteraction);
        if ((double) num >= (double) minimumLength * 0.89999997615814209 && minimumLength < maxSize)
        {
          GameFramework.Pool.ArrayPool<Collider>.Shared.Return(colliderArray, true);
          colliderArray = GameFramework.Pool.ArrayPool<Collider>.Shared.Rent(Mathf.Min(minimumLength * 2, maxSize));
          num = TPS.RunTime.Utility._PerformOverlapCast(collisionType, entityGO, colliderArray, layerMask);
        }
        if (num > 0)
        {
          flag = true;
          colliders.Clear();
          for (int index = 0; index < num; ++index)
            colliders.Add(colliderArray[index]);
        }
      }
      finally
      {
        GameFramework.Pool.ArrayPool<Collider>.Shared.Return(colliderArray, true);
      }
      return flag;
    }
  }

  public static Vector3 SafeClosestPoint(Vector3 point, Collider collider)
  {
    switch (collider)
    {
      case BoxCollider _:
      case SphereCollider _:
      case CapsuleCollider _:
label_2:
        return collider.ClosestPoint(point);
      case MeshCollider meshCollider:
        if (!meshCollider.convex)
          break;
        goto label_2;
    }
    Vector3 vector3 = collider.bounds.ClosestPoint(point);
    return collider.bounds.Contains(point) ? point : vector3;
  }

  private static int _PerformOverlapCast(
    CollisionType collisionType,
    GameObject entityGO,
    Collider[] colliderHits,
    LayerMask layerMask,
    QueryTriggerInteraction queryTriggerInteraction = QueryTriggerInteraction.Ignore)
  {
    if ((UnityEngine.Object) entityGO == (UnityEngine.Object) null)
      return 0;
    Transform transform = entityGO.transform;
    SharedPVector3 dynamicWorldCenter = collisionType.dynamicWorldCenter;
    Vector3 worldPosition = dynamicWorldCenter != null ? dynamicWorldCenter.Value : transform.position;
    SharedPVector3 dynamicCenter1 = collisionType.dynamicCenter;
    Vector3 vector3_1 = dynamicCenter1 != null ? dynamicCenter1.Value : collisionType.center;
    SharedPBool controlScale1 = collisionType.ControlScale;
    if ((controlScale1 != null ? (controlScale1.Value ? 1 : 0) : 0) != 0)
      vector3_1 *= collisionType.ColliderRadiusMultiplier(entityGO.transform);
    Quaternion rotation1 = transform.rotation;
    if (collisionType.offsetRotation != null)
      rotation1 *= Quaternion.Euler(collisionType.offsetRotation.GetValue());
    Vector3 forward1 = transform.forward;
    Vector3 up1 = transform.up;
    if (collisionType.cylinderDirection != null)
    {
      Vector3 forward2 = collisionType.cylinderDirection.GetValue().normalized;
      if (forward2 == Vector3.zero)
        forward2 = new Vector3(0.0f, 0.0f, 0.0001f);
      rotation1 = Quaternion.LookRotation(forward2);
      Vector3 normalized = (rotation1 * Vector3.up).normalized;
    }
    else
    {
      forward1 = transform.forward;
      Vector3 up2 = transform.up;
    }
    Quaternion rotation2 = rotation1;
    Vector3 localPosition = vector3_1;
    Vector3 vector3_2 = MathUtility.TransformPoint(worldPosition, rotation2, localPosition);
    int minimumLength = 0;
    switch (collisionType.type)
    {
      case ColliderType.BoxCollider:
        Vector3 halfExtents = Vector3.Scale(collisionType.Size, entityGO.transform.lossyScale) / 2f;
        string empty1 = string.Empty;
        Vector3 drawMeshScale = Vector3.Scale(collisionType.Size, entityGO.transform.lossyScale);
        minimumLength = TPS.RunTime.Utility.CheckOverlapBox(vector3_2, halfExtents, ref colliderHits, rotation1, (int) layerMask, queryTriggerInteraction, empty1, drawMeshScale);
        break;
      case ColliderType.CapsuleCollider:
        Vector3 point0_1;
        Vector3 point1_1;
        TPS.RunTime.Util.CapsuleColliderEndCaps(collisionType, entityGO.transform, vector3_2, rotation1, out point0_1, out point1_1);
        float radius1 = collisionType.radius * collisionType.ColliderRadiusMultiplier(entityGO.transform);
        string empty2 = string.Empty;
        minimumLength = TPS.RunTime.Utility.CheckOverlapCapsule(point0_1, point1_1, rotation1, radius1, ref colliderHits, (int) layerMask, queryTriggerInteraction, empty2);
        break;
      case ColliderType.SphereCollider:
        float radius2 = collisionType.radius * collisionType.ColliderRadiusMultiplier(entityGO.transform);
        string empty3 = string.Empty;
        minimumLength = TPS.RunTime.Utility.CheckOverlapSphere(vector3_2, radius2, ref colliderHits, (int) layerMask, queryTriggerInteraction, empty3);
        break;
      case ColliderType.HollowSphereCollider:
        float num1 = collisionType.ColliderRadiusMultiplier(entityGO.transform);
        float radius3 = collisionType.radius * num1;
        float radius4 = collisionType.innerRadius * num1;
        minimumLength = Physics.OverlapSphereNonAlloc(vector3_2, radius3, colliderHits, (int) layerMask, queryTriggerInteraction);
        if (minimumLength >= colliderHits.Length)
          return minimumLength;
        if (minimumLength > 0)
        {
          int num2 = 0;
          for (int index = 0; index < minimumLength; ++index)
          {
            Collider colliderHit = colliderHits[index];
            if (!((UnityEngine.Object) colliderHit == (UnityEngine.Object) null))
            {
              if ((double) Vector3.Distance(TPS.RunTime.Utility.SafeClosestPoint(vector3_2, colliderHit), vector3_2) >= (double) radius4)
                colliderHits[num2++] = colliderHit;
              else
                colliderHits[index] = (Collider) null;
            }
          }
          for (int index = num2; index < minimumLength; ++index)
            colliderHits[index] = (Collider) null;
          minimumLength = num2;
        }
        if (GlobalConfig.instance.drawGizmos)
        {
          string empty4 = string.Empty;
          DrawInGame.DrawSphereAndHideDelayed(3f, vector3_2, Quaternion.identity, Vector3.one, radius3, DrawType.Outline, Color.gray, "Outer " + empty4);
          DrawInGame.DrawSphereAndHideDelayed(3f, vector3_2, Quaternion.identity, Vector3.one, radius4, DrawType.Outline, Color.green, "Inner " + empty4);
          break;
        }
        break;
      case ColliderType.CylinderCollider:
        float num3 = collisionType.ColliderRadiusMultiplier(entityGO.transform);
        float angle1 = collisionType.cylinderAngle.GetValue();
        float num4 = collisionType.cylinderHeight.GetValue();
        SharedPBool controlScale2 = collisionType.ControlScale;
        if ((controlScale2 != null ? (controlScale2.Value ? 1 : 0) : 0) != 0)
          num4 *= num3;
        float radius5 = collisionType.cylinderRadius.GetValue() * num3;
        if ((double) Math.Abs(angle1 - 360f) < 0.01)
        {
          SharedPVector3 dynamicCenter2 = collisionType.dynamicCenter;
          Vector3 a = dynamicCenter2 != null ? dynamicCenter2.Value : collisionType.center;
          SharedPBool controlScale3 = collisionType.ControlScale;
          if ((controlScale3 != null ? (controlScale3.Value ? 1 : 0) : 0) != 0)
            a *= collisionType.ColliderRadiusMultiplier(entityGO.transform);
          Vector3 up3 = Vector3.up;
          float y = entityGO.transform.lossyScale.y;
          Vector3 point0_2 = MathUtility.TransformPoint(vector3_2, rotation1, Vector3.Scale(a, entityGO.transform.lossyScale) + up3 * ((float) -((double) num4 * (double) y * 0.5) + radius5));
          Vector3 point1_2 = point0_2 + rotation1 * up3 * (float) ((double) num4 * (double) y - (double) radius5 * 2.0);
          minimumLength = Physics.OverlapCapsuleNonAlloc(point0_2, point1_2, radius5, colliderHits, (int) layerMask, queryTriggerInteraction);
          if (GlobalConfig.instance.drawGizmos)
          {
            string empty5 = string.Empty;
            DrawInGame.DrawCapsuleAndHideDelayed(3f, (point0_2 + point1_2) / 2f, rotation1, Vector3.one, radius5, Vector3.Magnitude(point1_2 - point0_2), DrawType.Outline, Color.gray, empty5);
          }
          if (minimumLength > 0)
          {
            int num5 = 0;
            for (int index = 0; index < minimumLength; ++index)
            {
              Collider colliderHit = colliderHits[index];
              if (!((UnityEngine.Object) colliderHit == (UnityEngine.Object) null))
              {
                if (TPS.RunTime.Utility.IsInHalfSphereRange(TPS.RunTime.Utility.SafeClosestPoint(vector3_2, colliderHit), vector3_2, num4))
                  colliderHits[num5++] = colliderHit;
                else
                  colliderHits[index] = (Collider) null;
              }
            }
            for (int index = num5; index < minimumLength; ++index)
              colliderHits[index] = (Collider) null;
            minimumLength = num5;
            break;
          }
          break;
        }
        float radius6 = radius5;
        if ((double) angle1 < 90.0)
        {
          float f = (float) ((double) angle1 * 0.5 * (Math.PI / 180.0));
          float num6 = Mathf.Sin(f);
          radius6 = (float) ((double) radius5 * (double) num6 + (double) radius5 * (double) Mathf.Cos(f));
        }
        minimumLength = Physics.OverlapSphereNonAlloc(vector3_2, radius6, colliderHits, (int) layerMask, queryTriggerInteraction);
        if (minimumLength >= colliderHits.Length)
          return minimumLength;
        if (GlobalConfig.instance.drawGizmos)
          TPS.RunTime.Utility.DrawSector(entityGO, num4, rotation1, angle1, vector3_2, radius6);
        if (minimumLength > 0)
        {
          float halfHeight = num4 / 2f;
          Vector3 vector3_3 = rotation1 * Vector3.up;
          float cosHalfAngle = Mathf.Cos((float) ((double) angle1 * 0.5 * (Math.PI / 180.0)));
          Vector3 vector3_4 = rotation1 * Vector3.forward;
          int num7 = 0;
          Collider[] array = GameFramework.Pool.ArrayPool<Collider>.Shared.Rent(minimumLength);
          for (int index = 0; index < minimumLength; ++index)
          {
            Collider colliderHit = colliderHits[index];
            if (!((UnityEngine.Object) colliderHit == (UnityEngine.Object) null))
            {
              bool flag = false;
              Bounds bounds = colliderHit.bounds;
              Vector3 center = bounds.center;
              if ((double) Mathf.Abs(Vector3.Dot(center - vector3_2, vector3_3)) <= (double) halfHeight)
              {
                Vector3 lhs1 = center - vector3_2;
                Vector3 vector3_5 = lhs1 - Vector3.Dot(lhs1, vector3_3) * vector3_3;
                float magnitude1 = vector3_5.magnitude;
                double num8 = (double) magnitude1;
                double num9 = (double) radius5;
                bounds = colliderHit.bounds;
                Vector3 extents = bounds.extents;
                double magnitude2 = (double) extents.magnitude;
                double num10 = num9 + magnitude2;
                if (num8 <= num10)
                {
                  switch (colliderHit)
                  {
                    case BoxCollider _:
                    case CapsuleCollider _:
label_63:
                      Vector3 lhs2 = TPS.RunTime.Utility.SafeClosestPoint(vector3_2, colliderHit) - vector3_2;
                      lhs2 -= Vector3.Dot(lhs2, vector3_3) * vector3_3;
                      if ((double) Vector3.Dot(vector3_4, lhs2.normalized) >= (double) cosHalfAngle)
                        flag = true;
                      if (!flag && colliderHit is CapsuleCollider capsule)
                      {
                        Vector3 point1_3;
                        Vector3 point2;
                        TPS.RunTime.Utility.GetCapsulePoints(capsule, out point1_3, out point2);
                        flag = TPS.RunTime.Utility.IsPointInSector(point1_3, vector3_2, vector3_3, vector3_4, halfHeight, radius5, cosHalfAngle);
                        if (!flag)
                        {
                          flag = TPS.RunTime.Utility.IsPointInSector(point2, vector3_2, vector3_3, vector3_4, halfHeight, radius5, cosHalfAngle);
                          break;
                        }
                        break;
                      }
                      break;
                    default:
                      bounds = colliderHit.bounds;
                      extents = bounds.extents;
                      if ((double) extents.magnitude <= (double) radius5 * 0.30000001192092896)
                      {
                        if ((double) magnitude1 <= (double) radius5)
                        {
                          if ((double) magnitude1 > 1.0 / 1000.0)
                          {
                            if ((double) Vector3.Dot(vector3_4, vector3_5.normalized) >= (double) cosHalfAngle)
                            {
                              flag = true;
                              break;
                            }
                            break;
                          }
                          flag = true;
                          break;
                        }
                        break;
                      }
                      goto label_63;
                  }
                  if (flag)
                    array[num7++] = colliderHit;
                }
              }
            }
          }
          minimumLength = num7;
          for (int index = 0; index < minimumLength; ++index)
            colliderHits[index] = index < num7 ? array[index] : (Collider) null;
          GameFramework.Pool.ArrayPool<Collider>.Shared.Return(array, true);
          break;
        }
        break;
      case ColliderType.Cone:
        float radius7 = collisionType.coneRadius.GetValue() * collisionType.ColliderRadiusMultiplier(entityGO.transform);
        float angle2 = collisionType.coneAngle.GetValue();
        minimumLength = Physics.OverlapSphereNonAlloc(vector3_2, radius7, colliderHits, (int) layerMask, queryTriggerInteraction);
        if (minimumLength >= colliderHits.Length)
          return minimumLength;
        string empty6 = string.Empty;
        if (GlobalConfig.instance.drawGizmos)
          DrawInGame.DrawConeAndHideDelayed(3f, vector3_2, rotation1, Vector3.one, angle2, radius7, DrawType.Wire, Color.green, empty6);
        if (minimumLength > 0)
        {
          int num11 = 0;
          Vector3 from = rotation1 * Vector3.forward;
          for (int index = 0; index < minimumLength; ++index)
          {
            Collider colliderHit = colliderHits[index];
            if (!((UnityEngine.Object) colliderHit == (UnityEngine.Object) null))
            {
              Vector3 to = TPS.RunTime.Utility.SafeClosestPoint(vector3_2, colliderHit) - vector3_2;
              float magnitude = to.magnitude;
              if ((double) magnitude <= (double) radius7)
              {
                if ((double) magnitude > 1.0 / 1000.0)
                {
                  if ((double) Vector3.Angle(from, to) <= (double) angle2 / 2.0)
                    colliderHits[num11++] = colliderHit;
                  else
                    colliderHits[index] = (Collider) null;
                }
                else
                  colliderHits[num11++] = colliderHit;
              }
              else
                colliderHits[index] = (Collider) null;
            }
          }
          for (int index = num11; index < minimumLength; ++index)
            colliderHits[index] = (Collider) null;
          minimumLength = num11;
          break;
        }
        break;
    }
    if (minimumLength > 0)
    {
      int num12 = 0;
      for (int index = 0; index < minimumLength; ++index)
      {
        Collider colliderHit = colliderHits[index];
        if (!((UnityEngine.Object) colliderHit == (UnityEngine.Object) null))
        {
          if (!colliderHit.transform.IsChildOf(entityGO.transform) && (UnityEngine.Object) colliderHit.gameObject != (UnityEngine.Object) entityGO)
            colliderHits[num12++] = colliderHit;
          else
            colliderHits[index] = (Collider) null;
        }
      }
      for (int index = num12; index < minimumLength; ++index)
        colliderHits[index] = (Collider) null;
      minimumLength = num12;
    }
    return minimumLength;
  }

  public static bool CheckOverlapCast(
    CollisionType collisionType,
    GameObject entity,
    Collider[] colliderArray,
    int layer,
    HashSet<Collider> colliderHashSet,
    QueryTriggerInteraction queryTriggerInteraction = QueryTriggerInteraction.Ignore)
  {
    using (TPS.RunTime.Utility.s_PreparePerfMarker.Auto())
      return TPS.RunTime.Utility._CheckOverlapCast(collisionType, entity, colliderArray, layer, colliderHashSet, queryTriggerInteraction);
  }

  public static bool _CheckOverlapCast(
    CollisionType collisionType,
    GameObject entity,
    Collider[] colliderArray,
    int layer,
    HashSet<Collider> colliderHashSet,
    QueryTriggerInteraction queryTriggerInteraction = QueryTriggerInteraction.Ignore)
  {
    int minimumLength = 0;
    SharedPVector3 dynamicWorldCenter = collisionType.dynamicWorldCenter;
    Vector3 worldPosition = dynamicWorldCenter != null ? dynamicWorldCenter.Value : entity.transform.position;
    SharedPVector3 dynamicCenter1 = collisionType.dynamicCenter;
    Vector3 vector3_1 = dynamicCenter1 != null ? dynamicCenter1.Value : collisionType.center;
    SharedPBool controlScale1 = collisionType.ControlScale;
    if ((controlScale1 != null ? (controlScale1.Value ? 1 : 0) : 0) != 0)
      vector3_1 *= collisionType.ColliderRadiusMultiplier(entity.transform);
    Quaternion rotation1 = entity.transform.rotation;
    SharedPBool controlScale2 = collisionType.ControlScale;
    if ((controlScale2 != null ? (controlScale2.Value ? 1 : 0) : 0) != 0)
      vector3_1 *= collisionType.ColliderRadiusMultiplier(entity.transform);
    if (collisionType.offsetRotation != null)
      rotation1 *= Quaternion.Euler(collisionType.offsetRotation.GetValue());
    Vector3 forward1 = entity.transform.forward;
    Vector3 up1 = entity.transform.up;
    Vector3 vector3_2;
    if (collisionType.cylinderDirection != null)
    {
      Vector3 forward2 = collisionType.cylinderDirection.GetValue().normalized;
      if (forward2 == Vector3.zero)
        forward2 = new Vector3(0.0f, 0.0f, 0.0001f);
      rotation1 = Quaternion.LookRotation(forward2);
      vector3_2 = rotation1 * Vector3.up;
      Vector3 normalized = vector3_2.normalized;
    }
    Quaternion rotation2 = rotation1;
    Vector3 localPosition = vector3_1;
    Vector3 vector3_3 = MathUtility.TransformPoint(worldPosition, rotation2, localPosition);
    switch (collisionType.type)
    {
      case ColliderType.BoxCollider:
        Vector3 halfExtents = Vector3.Scale(collisionType.Size, entity.transform.lossyScale) / 2f;
        string empty1 = string.Empty;
        Vector3 drawMeshScale = Vector3.Scale(collisionType.Size, entity.transform.lossyScale);
        minimumLength = TPS.RunTime.Utility.CheckOverlapBox(vector3_3, halfExtents, ref colliderArray, rotation1, layer, queryTriggerInteraction, empty1, drawMeshScale);
        break;
      case ColliderType.CapsuleCollider:
        Vector3 point0_1;
        Vector3 point1_1;
        TPS.RunTime.Util.CapsuleColliderEndCaps(collisionType, entity.transform, vector3_3, rotation1, out point0_1, out point1_1);
        float radius1 = collisionType.radius * collisionType.ColliderRadiusMultiplier(entity.transform);
        string empty2 = string.Empty;
        minimumLength = TPS.RunTime.Utility.CheckOverlapCapsule(point0_1, point1_1, rotation1, radius1, ref colliderArray, layer, queryTriggerInteraction, empty2);
        break;
      case ColliderType.SphereCollider:
        float radius2 = collisionType.radius * collisionType.ColliderRadiusMultiplier(entity.transform);
        string empty3 = string.Empty;
        minimumLength = TPS.RunTime.Utility.CheckOverlapSphere(vector3_3, radius2, ref colliderArray, layer, queryTriggerInteraction, empty3);
        break;
      case ColliderType.HollowSphereCollider:
        float num1 = collisionType.ColliderRadiusMultiplier(entity.transform);
        float outerRadius = collisionType.radius * num1;
        float innerRadius = collisionType.innerRadius * num1;
        string empty4 = string.Empty;
        minimumLength = TPS.RunTime.Utility.CheckOverlapHollowSphere(vector3_3, outerRadius, innerRadius, ref colliderArray, layer, queryTriggerInteraction, empty4);
        break;
      case ColliderType.CylinderCollider:
        float num2 = collisionType.ColliderRadiusMultiplier(entity.transform);
        float angle1 = collisionType.cylinderAngle.GetValue();
        float num3 = collisionType.cylinderHeight.GetValue();
        SharedPBool controlScale3 = collisionType.ControlScale;
        if ((controlScale3 != null ? (controlScale3.Value ? 1 : 0) : 0) != 0)
          num3 *= num2;
        float radius3 = collisionType.cylinderRadius.GetValue() * num2;
        if ((double) Math.Abs(angle1 - 360f) < 0.01)
        {
          SharedPVector3 dynamicCenter2 = collisionType.dynamicCenter;
          Vector3 a = dynamicCenter2 != null ? dynamicCenter2.Value : collisionType.center;
          SharedPBool controlScale4 = collisionType.ControlScale;
          if ((controlScale4 != null ? (controlScale4.Value ? 1 : 0) : 0) != 0)
            a *= collisionType.ColliderRadiusMultiplier(entity.transform);
          Vector3 up2 = Vector3.up;
          float y = entity.transform.lossyScale.y;
          Vector3 point0_2 = MathUtility.TransformPoint(vector3_3, rotation1, Vector3.Scale(a, entity.transform.lossyScale) + up2 * ((float) -((double) num3 * (double) y * 0.5) + radius3));
          Vector3 point1_2 = point0_2 + rotation1 * up2 * (float) ((double) num3 * (double) y - (double) radius3 * 2.0);
          string empty5 = string.Empty;
          minimumLength = Physics.OverlapCapsuleNonAlloc(point0_2, point1_2, radius3, colliderArray, layer, queryTriggerInteraction);
          if (GlobalConfig.instance.drawGizmos)
            DrawInGame.DrawCapsuleAndHideDelayed(3f, (point0_2 + point1_2) / 2f, rotation1, Vector3.one, radius3, Vector3.Magnitude(point1_2 - point0_2), DrawType.Outline, Color.gray, empty5);
          for (int index = 0; index < minimumLength; ++index)
          {
            if (!TPS.RunTime.Utility.IsInHalfSphereRange(colliderArray[index].transform.position, vector3_3, num3))
              colliderArray[index] = (Collider) null;
          }
          break;
        }
        float radius4 = radius3;
        if ((double) angle1 < 90.0)
        {
          float f = (float) ((double) angle1 * 0.5 * (Math.PI / 180.0));
          float num4 = Mathf.Sin(f);
          radius4 = (float) ((double) radius3 * (double) num4 + (double) radius3 * (double) Mathf.Cos(f));
        }
        minimumLength = Physics.OverlapSphereNonAlloc(vector3_3, radius4, colliderArray, layer, queryTriggerInteraction);
        if (GlobalConfig.instance.drawGizmos)
          TPS.RunTime.Utility.DrawSector(entity, num3, rotation1, angle1, vector3_3, radius4);
        if (minimumLength > 0)
        {
          float halfHeight = num3 / 2f;
          Vector3 vector3_4 = rotation1 * Vector3.up;
          float cosHalfAngle = Mathf.Cos((float) ((double) angle1 * 0.5 * (Math.PI / 180.0)));
          Vector3 vector3_5 = rotation1 * Vector3.forward;
          Collider[] array = GameFramework.Pool.ArrayPool<Collider>.Shared.Rent(minimumLength);
          int num5 = 0;
          if (GlobalConfig.instance.drawGizmos)
          {
            string name = "SectorCollider" + entity.name;
            DrawInGame.DrawSector(vector3_3, vector3_5, vector3_4, radius3, angle1, halfHeight, name);
          }
          for (int index = 0; index < minimumLength; ++index)
          {
            Collider collider = colliderArray[index];
            if (!((UnityEngine.Object) collider == (UnityEngine.Object) null))
            {
              bool flag = false;
              switch (collider)
              {
                case BoxCollider _:
                case CapsuleCollider _:
label_38:
                  Vector3 vector3_6 = TPS.RunTime.Utility.SafeClosestPoint(vector3_3, collider);
                  if ((double) Mathf.Abs(Vector3.Dot(vector3_6 - vector3_3, vector3_4)) <= (double) halfHeight)
                  {
                    Vector3 lhs = vector3_6 - vector3_3;
                    lhs -= Vector3.Dot(lhs, vector3_4) * vector3_4;
                    float magnitude = lhs.magnitude;
                    if ((double) magnitude <= (double) radius3)
                    {
                      if ((double) magnitude > 1.0 / 1000.0)
                      {
                        if ((double) Vector3.Dot(vector3_5, lhs.normalized) >= (double) cosHalfAngle)
                          flag = true;
                      }
                      else
                        flag = true;
                    }
                  }
                  if (!flag && collider is CapsuleCollider capsule)
                  {
                    Vector3 point1_3;
                    Vector3 point2;
                    TPS.RunTime.Utility.GetCapsulePoints(capsule, out point1_3, out point2);
                    flag = TPS.RunTime.Utility.IsPointInSector(point1_3, vector3_3, vector3_4, vector3_5, halfHeight, radius3, cosHalfAngle);
                    if (!flag)
                    {
                      flag = TPS.RunTime.Utility.IsPointInSector(point2, vector3_3, vector3_4, vector3_5, halfHeight, radius3, cosHalfAngle);
                      break;
                    }
                    break;
                  }
                  break;
                default:
                  vector3_2 = collider.bounds.extents;
                  if ((double) vector3_2.magnitude <= (double) radius3 * 0.30000001192092896)
                  {
                    Vector3 center = collider.bounds.center;
                    if ((double) Mathf.Abs(Vector3.Dot(center - vector3_3, vector3_4)) <= (double) halfHeight)
                    {
                      Vector3 lhs = center - vector3_3;
                      lhs -= Vector3.Dot(lhs, vector3_4) * vector3_4;
                      float magnitude = lhs.magnitude;
                      if ((double) magnitude <= (double) radius3)
                      {
                        if ((double) magnitude > 1.0 / 1000.0)
                        {
                          if ((double) Vector3.Dot(vector3_5, lhs.normalized) >= (double) cosHalfAngle)
                          {
                            flag = true;
                            break;
                          }
                          break;
                        }
                        flag = true;
                        break;
                      }
                      break;
                    }
                    break;
                  }
                  goto label_38;
              }
              if (flag)
                array[num5++] = collider;
            }
          }
          minimumLength = num5;
          for (int index = 0; index < colliderArray.Length; ++index)
            colliderArray[index] = index >= num5 ? (Collider) null : array[index];
          GameFramework.Pool.ArrayPool<Collider>.Shared.Return(array, true);
          break;
        }
        break;
      case ColliderType.Cone:
        float radius5 = collisionType.coneRadius.GetValue() * collisionType.ColliderRadiusMultiplier(entity.transform);
        float angle2 = collisionType.coneAngle.GetValue();
        string empty6 = string.Empty;
        minimumLength = Physics.OverlapSphereNonAlloc(vector3_3, radius5, colliderArray, layer, queryTriggerInteraction);
        if (minimumLength > 0)
        {
          int index1 = 0;
          Collider[] array = GameFramework.Pool.ArrayPool<Collider>.Shared.Rent(minimumLength);
          for (int index2 = 0; index2 < minimumLength; ++index2)
          {
            Vector3 from = colliderArray[index2].bounds.center - vector3_3;
            vector3_2 = rotation1 * Vector3.forward;
            Vector3 normalized = vector3_2.normalized;
            if ((double) Vector3.Angle(from, normalized) <= (double) angle2 / 2.0)
            {
              array[index1] = colliderArray[index2];
              ++index1;
            }
          }
          minimumLength = index1;
          for (int index3 = 0; index3 < colliderArray.Length; ++index3)
            colliderArray[index3] = index3 < index1 ? array[index3] : (Collider) null;
          GameFramework.Pool.ArrayPool<Collider>.Shared.Return(array, true);
        }
        if (GlobalConfig.instance.drawGizmos)
        {
          DrawInGame.DrawConeAndHideDelayed(3f, vector3_3, rotation1, Vector3.one, angle2, radius5, DrawType.Wire, Color.green, empty6);
          break;
        }
        break;
    }
    if (colliderHashSet == null)
      colliderHashSet = new HashSet<Collider>();
    colliderHashSet.Clear();
    if (minimumLength > 0)
    {
      int num6 = 0;
      for (int index = 0; index < minimumLength; ++index)
      {
        Collider collider = colliderArray[index];
        if (!((UnityEngine.Object) collider == (UnityEngine.Object) null) && !collider.transform.IsChildOf(entity.transform) && (UnityEngine.Object) collider.gameObject != (UnityEngine.Object) entity)
        {
          ++num6;
          colliderHashSet.Add(collider);
        }
      }
      if (num6 > 0)
        return true;
    }
    return false;
  }

  private static void DrawSector(
    GameObject entity,
    float height,
    Quaternion rotation,
    float angle,
    Vector3 position,
    float radius)
  {
    float halfHeight = height / 2f;
    Vector3 up = rotation * Vector3.up;
    double num = (double) Mathf.Cos((float) ((double) angle * 0.5 * (Math.PI / 180.0)));
    Vector3 forward = rotation * Vector3.forward;
    string name = "SectorCollider" + entity.name;
    DrawInGame.DrawSector(position, forward, up, radius, angle, halfHeight, name);
  }

  private static void GetCapsulePoints(
    CapsuleCollider capsule,
    out Vector3 point1,
    out Vector3 point2)
  {
    float num = capsule.height / 2f - capsule.radius;
    Vector3 vector3_1 = capsule.transform.TransformPoint(capsule.center);
    Vector3 vector3_2;
    switch (capsule.direction)
    {
      case 0:
        vector3_2 = capsule.transform.right;
        break;
      case 1:
        vector3_2 = capsule.transform.up;
        break;
      default:
        vector3_2 = capsule.transform.forward;
        break;
    }
    point1 = vector3_1 + vector3_2 * num;
    point2 = vector3_1 - vector3_2 * num;
  }

  private static bool IsPointInSector(
    Vector3 point,
    Vector3 sectorPosition,
    Vector3 upDirection,
    Vector3 forwardDirection,
    float halfHeight,
    float radius,
    float cosHalfAngle)
  {
    if ((double) Mathf.Abs(Vector3.Dot(point - sectorPosition, upDirection)) > (double) halfHeight)
      return false;
    Vector3 lhs = point - sectorPosition;
    Vector3 vector3 = lhs - Vector3.Dot(lhs, upDirection) * upDirection;
    float magnitude = vector3.magnitude;
    if ((double) magnitude > (double) radius)
      return false;
    return (double) magnitude <= 1.0 / 1000.0 || (double) Vector3.Dot(forwardDirection, vector3.normalized) >= (double) cosHalfAngle;
  }

  public static bool CheckOverlapCastByPos(
    CollisionType collisionType,
    Quaternion rotation,
    Collider[] colliderArray,
    int layer,
    List<Collider> colliderList,
    QueryTriggerInteraction queryTriggerInteraction = QueryTriggerInteraction.Ignore)
  {
    int num1 = 0;
    Vector3 worldPosition = collisionType.dynamicWorldCenter.Value;
    SharedPVector3 dynamicCenter = collisionType.dynamicCenter;
    Vector3 vector3 = dynamicCenter != null ? dynamicCenter.Value : collisionType.center;
    Quaternion rotation1 = rotation;
    Vector3 localPosition = vector3;
    Vector3 position = MathUtility.TransformPoint(worldPosition, rotation1, localPosition);
    switch (collisionType.type)
    {
      case ColliderType.BoxCollider:
        num1 = TPS.RunTime.Utility.CheckOverlapBox(position, collisionType.Size, ref colliderArray, rotation, layer, queryTriggerInteraction, "Common BoxDamageCube", collisionType.Size);
        break;
      case ColliderType.SphereCollider:
        float radius1 = collisionType.radius;
        num1 = TPS.RunTime.Utility.CheckOverlapSphere(position, radius1, ref colliderArray, layer, queryTriggerInteraction, "CommonSphereDamageCollider");
        break;
      case ColliderType.HollowSphereCollider:
        float radius2 = collisionType.radius;
        float innerRadius = collisionType.innerRadius;
        num1 = TPS.RunTime.Utility.CheckOverlapHollowSphere(position, radius2, innerRadius, ref colliderArray, layer, queryTriggerInteraction, "HollowSphereCollider");
        break;
      default:
        LogManager.LogError("目前通过坐标点检测范围碰撞，只支持 SphereCollider & BoxCollider & HollowSphereCollider");
        break;
    }
    colliderList.Clear();
    if (num1 > 0)
    {
      int num2 = 0;
      for (int index = 0; index < colliderArray.Length; ++index)
      {
        Collider collider = colliderArray[index];
        if (!((UnityEngine.Object) collider == (UnityEngine.Object) null))
        {
          ++num2;
          colliderList.Add(collider);
        }
      }
      if (num2 > 0)
        return true;
    }
    return false;
  }

  private static bool IsInHalfSphereRange(Vector3 point, Vector3 center, float h)
  {
    return (double) point.y - (double) center.y < (double) h / 2.0;
  }

  public static bool CheckOverlapCast(
    CollisionCastData collisionType,
    GameObject entity,
    Collider[] colliderArray,
    int layer,
    HashSet<Collider> colliderHashSet,
    QueryTriggerInteraction queryTriggerInteraction = QueryTriggerInteraction.Ignore,
    bool eliminateSelf = true)
  {
    int minimumLength = 0;
    Vector3 position = entity.transform.position;
    Vector3 center1 = collisionType.center;
    Quaternion rotation1 = entity.transform.rotation;
    Vector3 normalized1 = entity.transform.forward.normalized;
    Vector3 axis = entity.transform.up;
    Vector3 vector3_1;
    if (collisionType.forward != Vector3.zero)
    {
      normalized1 = collisionType.forward.normalized;
      rotation1 = Quaternion.LookRotation(normalized1);
      vector3_1 = rotation1 * Vector3.up;
      axis = vector3_1.normalized;
    }
    Quaternion rotation2 = rotation1;
    Vector3 localPosition = center1;
    Vector3 vector3_2 = MathUtility.TransformPoint(position, rotation2, localPosition);
    switch (collisionType)
    {
      case BoxCast boxCast:
        Vector3 halfExtents = Vector3.Scale(boxCast.size, entity.transform.lossyScale) / 2f;
        string empty1 = string.Empty;
        Vector3 drawMeshScale = Vector3.Scale(boxCast.size, entity.transform.lossyScale);
        minimumLength = TPS.RunTime.Utility.CheckOverlapBox(vector3_2, halfExtents, ref colliderArray, rotation1, layer, queryTriggerInteraction, empty1, drawMeshScale);
        break;
      case SphereCast collisionType1:
        float radius1 = collisionType1.radius.GetValue() * collisionType1.ColliderRadiusMultiplier(entity.transform);
        string empty2 = string.Empty;
        minimumLength = TPS.RunTime.Utility.CheckOverlapSphere(vector3_2, radius1, ref colliderArray, layer, queryTriggerInteraction, empty2);
        break;
      case HollowSphereCast collisionType2:
        float outerRadius = collisionType2.outsideRadius * collisionType2.ColliderRadiusMultiplier(entity.transform);
        float innerRadius = collisionType2.innerRadius * collisionType2.ColliderRadiusMultiplier(entity.transform);
        string empty3 = string.Empty;
        minimumLength = TPS.RunTime.Utility.CheckOverlapHollowSphere(vector3_2, outerRadius, innerRadius, ref colliderArray, layer, queryTriggerInteraction, empty3);
        break;
      case CapsuleCast capsuleCast:
        Vector3 point0_1;
        Vector3 point1_1;
        TPS.RunTime.Util.CapsuleColliderEndCaps(capsuleCast, entity.transform, vector3_2, rotation1, out point0_1, out point1_1);
        float radius2 = capsuleCast.radius * capsuleCast.ColliderRadiusMultiplier(entity.transform);
        string empty4 = string.Empty;
        minimumLength = TPS.RunTime.Utility.CheckOverlapCapsule(point0_1, point1_1, rotation1, radius2, ref colliderArray, layer, queryTriggerInteraction, empty4);
        break;
      case CylinderCast collisionType3:
        float angle1 = collisionType3.angle;
        float height = collisionType3.height;
        float num1 = collisionType3.radius * collisionType3.ColliderRadiusMultiplier(entity.transform);
        if ((double) Math.Abs(angle1 - 360f) < 0.01)
        {
          Vector3 center2 = collisionType3.center;
          Vector3 up = Vector3.up;
          float y = entity.transform.lossyScale.y;
          Vector3 point0_2 = MathUtility.TransformPoint(vector3_2, rotation1, Vector3.Scale(center2, entity.transform.lossyScale) + up * ((float) -((double) height * (double) y * 0.5) + num1));
          Vector3 point1_2 = point0_2 + rotation1 * up * (float) ((double) height * (double) y - (double) num1 * 2.0);
          string empty5 = string.Empty;
          minimumLength = Physics.OverlapCapsuleNonAlloc(point0_2, point1_2, num1, colliderArray, layer, queryTriggerInteraction);
          if (GlobalConfig.instance.drawGizmos)
            DrawInGame.DrawCapsuleAndHideDelayed(3f, (point0_2 + point1_2) / 2f, rotation1, Vector3.one, num1, Vector3.Magnitude(point1_2 - point0_2), DrawType.Outline, Color.gray, empty5);
          for (int index = 0; index < minimumLength; ++index)
          {
            if (!TPS.RunTime.Utility.IsInHalfSphereRange(colliderArray[index].transform.position, vector3_2, height))
              colliderArray[index] = (Collider) null;
          }
          break;
        }
        RaycastHit[] raycastHitArray = GameFramework.Pool.ArrayPool<RaycastHit>.Shared.Rent(100);
        Vector3 vector3_3 = axis * height / 2f;
        float num2 = (float) Mathf.Max((int) (20.0 / (double) num1), 2);
        float num3 = 0.5f;
        float num4;
        for (float a1 = 0.0f; (double) a1 < (double) angle1; a1 = num4 + num2)
        {
          num4 = Mathf.Min(a1, angle1);
          float num5;
          for (float a2 = 0.0f; (double) a2 < (double) height; a2 = num5 + num3)
          {
            float angle2 = num4 - angle1 / 2f;
            if ((double) a2 % (2.0 * (double) num3) != 0.0)
              angle2 = Mathf.Min(num4 + num2 / 2f, angle1) - angle1 / 2f;
            num5 = Mathf.Min(a2, height);
            Vector3 vector3_4 = vector3_2 - vector3_3 + axis * num5;
            Vector3 vector3_5 = Quaternion.AngleAxis(angle2, axis) * normalized1;
            Vector3 vector3_6 = vector3_5.normalized * num1;
            Vector3 vector3_7 = vector3_4 + vector3_6;
            int num6 = Physics.RaycastNonAlloc(vector3_7, -vector3_5, raycastHitArray, num1, layer, queryTriggerInteraction);
            if (num6 > 0)
            {
              bool flag = false;
              for (int index = 0; index < num6; ++index)
              {
                foreach (Collider collider in colliderArray)
                {
                  if (!((UnityEngine.Object) collider == (UnityEngine.Object) null))
                  {
                    if ((UnityEngine.Object) collider == (UnityEngine.Object) raycastHitArray[index].collider)
                    {
                      flag = true;
                      break;
                    }
                  }
                  else
                    break;
                }
                if (minimumLength < colliderArray.Length)
                {
                  if (!flag)
                  {
                    colliderArray[minimumLength] = (UnityEngine.Object) GameObjectExtensions.GetCachedComponent<HurtBox>(raycastHitArray[index].collider.gameObject) == (UnityEngine.Object) null ? raycastHitArray[index].transform.parent.GetComponentInChildren<HurtBox>()?.hurtCollider : raycastHitArray[index].collider;
                    ++minimumLength;
                  }
                  if (GlobalConfig.instance.drawGizmos)
                    DrawInGame.DrawLineAndHideDelayed(3f, vector3_7, raycastHitArray[index].point, Color.red);
                }
                else
                  break;
              }
            }
          }
        }
        GameFramework.Pool.ArrayPool<RaycastHit>.Shared.Return(raycastHitArray, true);
        if (GlobalConfig.instance.drawGizmos)
        {
          DrawInGame.DrawSemicircleAndHideDelayed(3f, vector3_2, rotation1, Vector3.one, angle1, num1, height, DrawType.Wire, Color.green, "SemicircleCollider");
          break;
        }
        break;
      case ConeCast collisionType4:
        float radius3 = collisionType4.slantHeight * collisionType4.ColliderRadiusMultiplier(entity.transform);
        float apexAngle = collisionType4.apexAngle;
        string empty6 = string.Empty;
        minimumLength = Physics.OverlapSphereNonAlloc(vector3_2, radius3, colliderArray, layer, queryTriggerInteraction);
        if (minimumLength > 0)
        {
          int index1 = 0;
          Collider[] array = GameFramework.Pool.ArrayPool<Collider>.Shared.Rent(minimumLength);
          for (int index2 = 0; index2 < minimumLength; ++index2)
          {
            Vector3 from = colliderArray[index2].bounds.center - vector3_2;
            vector3_1 = rotation1 * Vector3.forward;
            Vector3 normalized2 = vector3_1.normalized;
            if ((double) Vector3.Angle(from, normalized2) <= (double) apexAngle / 2.0)
            {
              array[index1] = colliderArray[index2];
              ++index1;
            }
          }
          minimumLength = index1;
          for (int index3 = 0; index3 < colliderArray.Length; ++index3)
            colliderArray[index3] = index3 < index1 ? array[index3] : (Collider) null;
          GameFramework.Pool.ArrayPool<Collider>.Shared.Return(array, true);
        }
        if (GlobalConfig.instance.drawGizmos)
        {
          DrawInGame.DrawConeAndHideDelayed(3f, vector3_2, rotation1, Vector3.one, apexAngle, radius3, DrawType.Wire, Color.green, empty6);
          break;
        }
        break;
    }
    if (colliderHashSet == null)
      colliderHashSet = IHashSetPool<Collider>.Get();
    colliderHashSet.Clear();
    if (minimumLength > 0)
    {
      int num7 = 0;
      for (int index = 0; index < minimumLength; ++index)
      {
        Collider collider = colliderArray[index];
        if (!((UnityEngine.Object) collider == (UnityEngine.Object) null) && (!eliminateSelf || !collider.transform.IsChildOf(entity.transform) && !((UnityEngine.Object) collider.gameObject == (UnityEngine.Object) entity)))
        {
          ++num7;
          colliderHashSet.Add(collider);
        }
      }
      if (num7 > 0)
        return true;
    }
    return false;
  }

  private static int CheckOverlapSphere(
    Vector3 position,
    float radius,
    ref Collider[] m_ColliderHit,
    int layerMask,
    QueryTriggerInteraction queryTriggerInteraction,
    string showName)
  {
    int num = Physics.OverlapSphereNonAlloc(position, radius, m_ColliderHit, layerMask, queryTriggerInteraction);
    if (!GlobalConfig.instance.drawGizmos)
      return num;
    DrawInGame.DrawSphereAndHideDelayed(3f, position, Quaternion.identity, Vector3.one, radius, DrawType.Outline, Color.gray, showName);
    return num;
  }

  private static int CheckOverlapCapsule(
    Vector3 point0,
    Vector3 point1,
    Quaternion rotation,
    float radius,
    ref Collider[] m_ColliderHit,
    int layerMask,
    QueryTriggerInteraction queryTriggerInteraction,
    string showName)
  {
    int num = Physics.OverlapCapsuleNonAlloc(point0, point1, radius, m_ColliderHit, layerMask, queryTriggerInteraction);
    if (!GlobalConfig.instance.drawGizmos)
      return num;
    Vector3 position = (point0 + point1) / 2f;
    float height = Vector3.Magnitude(point1 - point0);
    DrawInGame.DrawCapsuleAndHideDelayed(3f, position, rotation, Vector3.one, radius, height, DrawType.Outline, Color.gray, showName);
    return num;
  }

  private static int CheckOverlapBox(
    Vector3 position,
    Vector3 halfExtents,
    ref Collider[] m_ColliderHit,
    Quaternion rotation,
    int layerMask,
    QueryTriggerInteraction queryTriggerInteraction,
    string showName,
    Vector3 drawMeshScale)
  {
    int num = Physics.OverlapBoxNonAlloc(position, halfExtents, m_ColliderHit, rotation, layerMask, queryTriggerInteraction);
    if (!GlobalConfig.instance.drawGizmos)
      return num;
    DrawInGame.DrawCubeAndHideDelayed(3f, position, rotation, drawMeshScale, DrawType.Wire, Color.green, showName);
    return num;
  }

  private static int CheckOverlapHollowSphere(
    Vector3 position,
    float outerRadius,
    float innerRadius,
    ref Collider[] m_ColliderHit,
    int layerMask,
    QueryTriggerInteraction queryTriggerInteraction,
    string showName)
  {
    int num = Physics.OverlapSphereNonAlloc(position, outerRadius, m_ColliderHit, layerMask, queryTriggerInteraction);
    if (num > 0)
    {
      Collider[] colliderArray = GameFramework.Pool.ArrayPool<Collider>.Shared.Rent(10);
      if (Physics.OverlapSphereNonAlloc(position, innerRadius, colliderArray, layerMask, queryTriggerInteraction) > 0)
      {
        for (int index = 9; index >= 0; --index)
        {
          Collider collider = m_ColliderHit[index];
          if (!((UnityEngine.Object) collider == (UnityEngine.Object) null) && ((IEnumerable<Collider>) colliderArray).Contains<Collider>(collider))
            m_ColliderHit[index] = (Collider) null;
        }
        GameFramework.Pool.ArrayPool<Collider>.Shared.Return(colliderArray);
        num = 0;
        for (int index = 9; index >= 0; --index)
        {
          if ((UnityEngine.Object) m_ColliderHit[index] != (UnityEngine.Object) null)
            ++num;
        }
      }
      if (GlobalConfig.instance.drawGizmos)
      {
        DrawInGame.DrawSphereAndHideDelayed(3f, position, Quaternion.identity, Vector3.one, outerRadius, DrawType.Outline, Color.gray, "Outer " + showName);
        DrawInGame.DrawSphereAndHideDelayed(3f, position, Quaternion.identity, Vector3.one, innerRadius, DrawType.Outline, Color.green, "Inner " + showName);
      }
    }
    return num;
  }

  public static void ShowColliderSC(CollisionType collisionType, Quaternion rotation)
  {
    if (!GlobalConfig.instance.drawGizmos)
      return;
    Vector3 worldPosition = collisionType.dynamicWorldCenter.Value;
    SharedPVector3 dynamicCenter = collisionType.dynamicCenter;
    Vector3 vector3 = dynamicCenter != null ? dynamicCenter.Value : collisionType.center;
    Quaternion rotation1 = rotation;
    Vector3 localPosition = vector3;
    Vector3 position = MathUtility.TransformPoint(worldPosition, rotation1, localPosition);
    switch (collisionType.type)
    {
      case ColliderType.BoxCollider:
        DrawInGame.DrawCubeAndHideDelayed(3f, position, rotation, collisionType.Size, DrawType.Wire, Color.green, "Common BoxDamageCube");
        break;
      case ColliderType.SphereCollider:
        float radius = collisionType.radius;
        DrawInGame.DrawSphereAndHideDelayed(3f, position, rotation, Vector3.one, radius, DrawType.Outline, Color.gray, "CommonSphereDamageCollider");
        break;
      case ColliderType.HollowSphereCollider:
        float innerRadius = collisionType.innerRadius;
        DrawInGame.DrawSphereAndHideDelayed(3f, position, rotation, Vector3.one, innerRadius, DrawType.Outline, Color.gray, "HollowSphereCollider");
        break;
    }
  }

  public static void CheckBlock(Vector3 startPos, Collider[] colliders, int blockLayer)
  {
    if (colliders == null)
      return;
    RaycastHit hitInfo = TPS.RunTime.Utility.RaycastHitPool.Get();
    for (int index = 0; index < colliders.Length; ++index)
    {
      Collider collider = colliders[index];
      if (!((UnityEngine.Object) collider == (UnityEngine.Object) null))
      {
        Vector3 direction = TPS.RunTime.Utility.SafeClosestPoint(startPos, collider) - startPos;
        float sqrMagnitude = direction.sqrMagnitude;
        if ((double) sqrMagnitude >= 9.9999997473787516E-05)
        {
          float maxDistance = Mathf.Sqrt(sqrMagnitude);
          direction /= maxDistance;
          if (Physics.Raycast(startPos, direction, out hitInfo, maxDistance, blockLayer) && !((UnityEngine.Object) hitInfo.collider == (UnityEngine.Object) collider))
          {
            colliders[index] = (Collider) null;
            if (GlobalConfig.instance.drawLine)
              DrawInGame.DrawLineAndHideDelayed(3f, startPos, hitInfo.point, new Color(0.9804f, 0.549f, 0.2078f, 1f));
          }
        }
      }
    }
    TPS.RunTime.Utility.RaycastHitPool.Release(hitInfo);
  }

  public static void CheckBlock(Vector3 startPos, HashSet<Collider> colliders, int blockLayer)
  {
    if (colliders == null)
      return;
    HashSet<Collider> list = IHashSetPool<Collider>.Get();
    RaycastHit hitInfo = TPS.RunTime.Utility.RaycastHitPool.Get();
    foreach (Collider collider in colliders)
    {
      Vector3 direction = TPS.RunTime.Utility.SafeClosestPoint(startPos, collider) - startPos;
      float magnitude = direction.magnitude;
      if ((double) magnitude != 0.0 && Physics.Raycast(startPos, direction, out hitInfo, magnitude, blockLayer) && !((UnityEngine.Object) hitInfo.collider == (UnityEngine.Object) collider))
      {
        list.Add(collider);
        if (GlobalConfig.instance.drawLine)
          DrawInGame.DrawLineAndHideDelayed(3f, startPos, hitInfo.point, new Color(0.9804f, 0.549f, 0.2078f, 1f));
      }
    }
    foreach (Collider collider in list)
      colliders.Remove(collider);
    TPS.RunTime.Utility.RaycastHitPool.Release(hitInfo);
    IHashSetPool<Collider>.Release(list);
  }

  public static int AddInt(int a, int b, int max, int min)
  {
    if (a > 0 && b > 0 && b > int.MaxValue - a)
      return max;
    if (a < 0 && b < 0 && b < int.MinValue - a)
      return min;
    if (a + b > max)
      return max;
    return a + b < min ? min : a + b;
  }

  public static int MultInt(int a, float b, int max, int min)
  {
    if (a == 0 || (double) b == 0.0)
      return 0;
    if (a == 1)
      return Mathf.Clamp((int) Math.Round((double) b), min, max);
    if ((double) b == 1.0)
      return Mathf.Clamp(a, min, max);
    if ((double) Math.Abs(a) > 1000000.0 || (double) Math.Abs(b) > 1000000.0)
    {
      double a1 = (double) a * (double) b;
      if (a1 > (double) int.MaxValue)
        return max;
      return a1 < (double) int.MinValue ? min : Mathf.Clamp((int) Math.Round(a1), min, max);
    }
    float a2 = (float) a * b;
    if ((double) a2 > (double) max)
      return max;
    return (double) a2 < (double) min ? min : (int) Math.Round((double) a2);
  }

  public static string Add(string num1, string num2)
  {
    int num = num1.StartsWith("-") ? 1 : 0;
    bool flag = num2.StartsWith("-");
    string str1 = Regex.Replace(num1, "-", "");
    string str2 = Regex.Replace(num2, "-", "");
    return num != 0 ? (flag ? "-" + TPS.RunTime.Utility.Add(str1.ToCharArray(), str2.ToCharArray()) : TPS.RunTime.Utility.Sub(num2.ToCharArray(), str1.ToCharArray())) : (flag ? TPS.RunTime.Utility.Sub(num1.ToCharArray(), str2.ToCharArray()) : TPS.RunTime.Utility.Add(num1.ToCharArray(), num2.ToCharArray()));
  }

  public static string Add(int num1, string num2)
  {
    int num = num1 < 0 ? 1 : 0;
    bool flag = num2.StartsWith("-");
    string str1 = num1.ToString();
    string str2 = Regex.Replace(num2, "-", "");
    return num != 0 ? (flag ? "-" + TPS.RunTime.Utility.Add(str1.ToCharArray(), str2.ToCharArray()) : TPS.RunTime.Utility.Sub(num2.ToCharArray(), str1.ToCharArray())) : (flag ? TPS.RunTime.Utility.Sub(str1.ToCharArray(), str2.ToCharArray()) : TPS.RunTime.Utility.Add(str1.ToCharArray(), num2.ToCharArray()));
  }

  public static string Add(string num1, int num2)
  {
    int num = num1.StartsWith("-") ? 1 : 0;
    bool flag = num2 < 0;
    string str1 = Regex.Replace(num1, "-", "");
    string str2 = num2.ToString();
    return num != 0 ? (flag ? "-" + TPS.RunTime.Utility.Add(str1.ToCharArray(), str2.ToCharArray()) : TPS.RunTime.Utility.Sub(str2.ToCharArray(), str1.ToCharArray())) : (flag ? TPS.RunTime.Utility.Sub(num1.ToCharArray(), str2.ToCharArray()) : TPS.RunTime.Utility.Add(num1.ToCharArray(), str2.ToCharArray()));
  }

  public static string Add(char[] num1, char[] num2)
  {
    return TPS.RunTime.Utility.BigIntegerOperations.Add(num1, num2);
  }

  public static string Sub(string num1, string num2)
  {
    int num = num1.StartsWith("-") ? 1 : 0;
    bool flag = num2.StartsWith("-");
    string str1 = Regex.Replace(num1, "-", "");
    string str2 = Regex.Replace(num2, "-", "");
    return num != 0 ? (flag ? TPS.RunTime.Utility.Sub(str2.ToCharArray(), str1.ToCharArray()) : "-" + TPS.RunTime.Utility.Add(num2.ToCharArray(), str1.ToCharArray())) : (flag ? TPS.RunTime.Utility.Add(num1.ToCharArray(), str2.ToCharArray()) : TPS.RunTime.Utility.Sub(num1.ToCharArray(), num2.ToCharArray()));
  }

  private static string Sub(char[] num1, char[] num2)
  {
    string str1 = "";
    string str2 = "";
    int num3 = 0;
    int num4 = TPS.RunTime.Utility.num1BiggerThanNum2(num1, num2);
    if (num4 < 0)
    {
      char[] chArray = num1;
      num1 = num2;
      num2 = chArray;
      str2 += "-";
    }
    if (num4 == 0)
      return "0";
    if (num1.Length > num2.Length)
      num2 = TPS.RunTime.Utility.InitString(num1, num2);
    if (num1.Length < num2.Length)
      num1 = TPS.RunTime.Utility.InitString(num1, num2);
    for (int index = num1.Length - 1; index >= 0; --index)
    {
      int num5 = (int) num1[index] - (int) num2[index] - num3;
      num3 = 0;
      if (num5 < 0)
      {
        num5 += 10;
        num3 = 1;
      }
      str1 += num5.ToString();
    }
    for (int index = str1.Length - 1; index >= 0; --index)
      str2 += str1[index].ToString();
    return TPS.RunTime.Utility.RemoveZero(str2);
  }

  public static string Mult(char[] num1, char[] num2)
  {
    string str1 = "0";
    if (TPS.RunTime.Utility.num1BiggerThanNum2(num1, num2) < 0)
    {
      char[] chArray = num1;
      num1 = num2;
      num2 = chArray;
    }
    int num3 = 0;
    for (int index1 = 0; index1 < num2.Length; ++index1)
    {
      string str2 = "";
      string str3 = "";
      for (int index2 = num1.Length - 1; index2 >= 0; --index2)
      {
        int num4 = ((int) num1[index2] - 48 /*0x30*/) * ((int) num2[num2.Length - index1 - 1] - 48 /*0x30*/) + num3;
        num3 = 0;
        if (num4 >= 10)
        {
          int num5 = num4;
          num4 %= 10;
          num3 = num5 / 10;
        }
        str3 += num4.ToString();
      }
      if (num3 > 0)
        str3 += num3.ToString();
      for (int index3 = str3.Length - 1; index3 >= 0; --index3)
        str2 += str3[index3].ToString();
      for (int index4 = 0; index4 < index1; ++index4)
        str2 += "0";
      str1 = TPS.RunTime.Utility.Add(str1.ToCharArray(), str2.ToCharArray());
    }
    return str1;
  }

  public static string[] Des(char[] num1, char[] num2)
  {
    string[] strArray = new string[2];
    int num3 = TPS.RunTime.Utility.num1BiggerThanNum2(num1, num2);
    if (num3 < 0)
    {
      strArray[0] = "0";
      for (int index = 0; index < num1.Length; ++index)
      {
        // ISSUE: explicit reference operation
        // ^ref strArray[1] += num1[index].ToString();
        strArray[1] += num1[index].ToString();
      }
    }
    else if (num3 == 0)
    {
      strArray[0] = "1";
      strArray[1] = "0";
    }
    else
    {
      string str1 = "";
      string str2 = "";
      for (int index = 0; index < num2.Length; ++index)
        str1 += num1[index].ToString();
      int length = num2.Length;
      for (int index = num2.Length - 1; index < num1.Length - 1; ++index)
      {
        if (TPS.RunTime.Utility.num1BiggerThanNum2(str1.ToCharArray(), num2) < 0)
        {
          if (index + 1 != num1.Length)
            str1 += num1[index + 1].ToString();
          else
            break;
        }
        if (TPS.RunTime.Utility.num1BiggerThanNum2(str1.ToCharArray(), num2) < 0)
        {
          if (index + 1 != num1.Length)
          {
            str1 += num1[index + 1].ToString();
            str2 += "0";
          }
          else
            break;
        }
        else
        {
          if (TPS.RunTime.Utility.num1BiggerThanNum2(str1.ToCharArray(), num2) == 0)
          {
            str1 = "0";
            str2 += "1";
          }
          if (TPS.RunTime.Utility.num1BiggerThanNum2(str1.ToCharArray(), num2) > 0)
          {
            string str3 = "0";
            int num4 = 1;
            while (TPS.RunTime.Utility.num1BiggerThanNum2(str1.ToCharArray(), num2) >= 0)
            {
              str1 = TPS.RunTime.Utility.Sub(str1.ToCharArray(), num2);
              str3 = num4.ToString();
              ++num4;
            }
            str2 += str3;
          }
        }
      }
      strArray[0] = TPS.RunTime.Utility.RemoveZero(str2);
      strArray[1] = TPS.RunTime.Utility.RemoveZero(str1);
      if (strArray[1] == "")
        strArray[1] = "0";
    }
    return strArray;
  }

  public static char[] InitString(char[] a, char[] b)
  {
    int length1 = a.Length;
    int length2 = b.Length;
    char[] chArray = new char[Math.Max(length1, length2)];
    int num = Math.Abs(length1 - length2);
    for (int index = 0; index < Math.Max(length1, length2); ++index)
    {
      if (index < num)
      {
        chArray[index] = '0';
      }
      else
      {
        if (length1 > length2)
          chArray[index] = b[index - num];
        if (length1 < length2)
          chArray[index] = a[index - num];
      }
    }
    return chArray;
  }

  public static int num1BiggerThanNum2(char[] num1, char[] num2)
  {
    if (num1.Length > num2.Length)
      return 1;
    if (num1.Length < num2.Length)
      return -1;
    if (num1.Length == num2.Length)
    {
      for (int index = 0; index < num2.Length; ++index)
      {
        if ((int) num1[index] > (int) num2[index])
          return 1;
        if ((int) num1[index] < (int) num2[index])
          return -1;
      }
    }
    return 0;
  }

  public static string RemoveZero(string str)
  {
    string str1 = "";
    bool flag = false;
    for (int index = 0; index < str.Length; ++index)
    {
      if (str[index] != '0')
        flag = true;
      if (flag)
        str1 += str[index].ToString();
    }
    return str1;
  }

  public static GameObject GetByChooseTarget(
    SkillComponentBase com,
    ChooseTarget type,
    TPSData.PointType pointType = TPSData.PointType.Null)
  {
    switch (type)
    {
      case ChooseTarget.PlayerTarget:
        return Singleton<GameGlobalManager>.GetInstance().Character.GetPointGameObject(pointType);
      case ChooseTarget.AttackTarget:
        BeObject beObject = com.m_CasterObj.GetAttackTarget()?.beObject;
        if (!((UnityEngine.Object) beObject == (UnityEngine.Object) null))
          return beObject.GetPointGameObject(pointType);
        Debug.LogError((object) ("没有攻击目标 " + com.m_CasterObj.name));
        return (GameObject) null;
      case ChooseTarget.Self:
        return com.m_CasterObj.GetPointGameObject(pointType);
      case ChooseTarget.MaxCount:
        Debug.LogError((object) "技能组件配置错误：目前没有仇恨值系统");
        return (GameObject) null;
      default:
        Debug.LogError((object) "技能组件配置错误：没有指定目标类型");
        return (GameObject) null;
    }
  }

  public static bool ColliderCast(
    Vector3 startPos,
    Vector3 direction,
    Collider collider,
    int impactLayers,
    float maxDistance,
    out RaycastHit hitInfo)
  {
    float num = 0.01f;
    bool flag;
    switch (collider)
    {
      case SphereCollider sphereCollider:
        float radius1 = sphereCollider.radius * MathUtility.ColliderRadiusMultiplier((Collider) sphereCollider);
        flag = Physics.SphereCast(startPos, radius1, direction.normalized, out hitInfo, maxDistance + num, impactLayers, QueryTriggerInteraction.Ignore);
        break;
      case CapsuleCollider capsuleCollider:
        Transform transform1 = collider.gameObject.transform;
        Vector3 firstEndCap;
        Vector3 secondEndCap;
        MathUtility.CapsuleColliderEndCaps(capsuleCollider, startPos, transform1.rotation, out firstEndCap, out secondEndCap);
        float radius2 = capsuleCollider.radius * MathUtility.ColliderRadiusMultiplier((Collider) capsuleCollider);
        flag = Physics.CapsuleCast(firstEndCap, secondEndCap, radius2, direction.normalized, out hitInfo, maxDistance + num, impactLayers, QueryTriggerInteraction.Ignore);
        break;
      case BoxCollider boxCollider:
        Transform transform2 = collider.gameObject.transform;
        flag = Physics.BoxCast(transform2.TransformPoint(boxCollider.center), boxCollider.size / 4f, direction.normalized, out hitInfo, transform2.rotation, maxDistance + num, impactLayers, QueryTriggerInteraction.Ignore);
        break;
      default:
        flag = Physics.Raycast(startPos, direction.normalized, out hitInfo, maxDistance + num, impactLayers, QueryTriggerInteraction.Ignore);
        break;
    }
    return flag;
  }

  public static bool IsInNavMesh(Vector3 pos)
  {
    return ((NavGraph) AstarPath.active.data.navmesh).IsPointOnNavmesh(pos);
  }

  public static Vector3 OffsetPosByLocal(this Transform trans, Vector3 offset)
  {
    if ((UnityEngine.Object) trans.parent == (UnityEngine.Object) null)
      return trans.position + offset;
    Vector3 position = trans.localPosition + offset;
    return trans.TransformPoint(position);
  }

  public static Vector3 OffsetPosByZDir(Vector3 position, Vector3 zDir, Vector3 offset)
  {
    zDir.y = 0.0f;
    zDir = zDir.normalized;
    Vector3 up = Vector3.up;
    Vector3 vector3 = Quaternion.AngleAxis(90f, up) * zDir * offset.x + up * offset.y + zDir * offset.z;
    return position + vector3;
  }

  public static bool IsPossiblyVisible(GameObject followObject, UnityEngine.Camera cameraReference)
  {
    if (!((UnityEngine.Object) followObject != (UnityEngine.Object) null) || !((UnityEngine.Object) cameraReference != (UnityEngine.Object) null))
      return false;
    Vector3 position = followObject.transform.position;
    Vector2 viewportPoint = (Vector2) cameraReference.WorldToViewportPoint(position);
    return (double) Vector3.Dot(position - cameraReference.transform.position, cameraReference.transform.forward) > 0.0 && (double) viewportPoint.x >= 0.0 && (double) viewportPoint.x <= 1.0 && (double) viewportPoint.y >= 0.0 && (double) viewportPoint.y <= 1.0;
  }

  public static Vector3 GetGroundPos(this RichAI ai, Vector3 position)
  {
    Vector3 groundPos = position;
    if ((UnityEngine.Object) ai != (UnityEngine.Object) null)
    {
      float lastElevation;
      (ai.movementPlane).ToPlane(((Component) ai).transform.position, out lastElevation);
      groundPos = TPS.RunTime.Utility.RaycastPosition(ai, position, lastElevation);
    }
    return groundPos;
  }

  private static Vector3 RaycastPosition(RichAI ai, Vector3 position, float lastElevation)
  {
    float num1;
    (ai.movementPlane).ToPlane(position, out num1);
    float maxDistance = (float) ((double) ((Component) ai).transform.localScale.y * (double) ai.height * 0.5 + (double) Mathf.Max(0.0f, lastElevation - num1) + 2.0);
    Vector3 world = (ai.movementPlane).ToWorld(Vector2.zero, maxDistance);
    Debug.DrawLine(position, position + -world * maxDistance, Color.red, 5f, false);
    RaycastHit raycastHit = new RaycastHit();
    bool flag = false;
    float num2 = float.MaxValue;
    foreach (Vector3 rayOffset in TPS.RunTime.Utility.rayOffsets)
    {
      RaycastHit hitInfo;
      if (Physics.Raycast(position + rayOffset, -world, out hitInfo, maxDistance, (int) ai.groundMask, QueryTriggerInteraction.Ignore) && (double) hitInfo.distance < (double) num2)
      {
        raycastHit = hitInfo;
        num2 = hitInfo.distance;
        flag = true;
      }
    }
    return flag ? raycastHit.point : position;
  }

  public static List<int> GetWeaponList(int characterId)
  {
    List<WeaponSht> list = Singleton<ExcelDataLoader>.instance.GetList<WeaponSht>();
    List<int> weaponList = new List<int>();
    foreach (WeaponSht weaponSht in list)
      weaponList.Add(weaponSht.ID);
    return weaponList;
  }

  public static List<int> GetWeaponSkillList(int characterId)
  {
    int weaponId = TPS.RunTime.Utility.GetWeaponID(characterId);
    WeaponSht weaponSht = Singleton<ExcelDataLoader>.GetInstance().Get<WeaponSht>(weaponId);
    List<int> weaponSkillList = new List<int>();
    weaponSkillList.Add(weaponSht.SkillN1);
    weaponSkillList.Add(weaponSht.SkillN2);
    weaponSkillList.Add(weaponSht.Skill_AC);
    weaponSkillList.AddRange((IEnumerable<int>) weaponSht.SkillNList);
    return weaponSkillList;
  }

  public static int GetWeaponID(int characterId)
  {
    CharacterSht characterSht = Singleton<ExcelDataLoader>.GetInstance().Get<CharacterSht>(characterId);
    int defaultWeapon = characterSht.DefaultWeapon;
    ItemSht itemSht = Singleton<ExcelDataLoader>.instance.Get<ItemSht>(defaultWeapon);
    if (itemSht == null)
      Debug.LogError((object) ("编辑器保存报错 " + $"[characterID]:{characterSht.ID} [DefaultWeapon]:{defaultWeapon} 获取ItemSht 失败!"));
    return itemSht.LinkID;
  }

  public static List<int> GetSkillsIDByFrameSht(int ownerID)
  {
    return Singleton<ExcelDataLoader>.GetInstance().Get<CharacterSht>(ownerID).GetSkillsIDByFrameSht();
  }

  public static List<int> GetSkillsIDByFrameSht(this CharacterSht charSht)
  {
    List<int> skillsIdByFrameSht = new List<int>();
    for (int index = 0; index < charSht.FrameList.Length; ++index)
    {
      ItemSht itemSht = Singleton<ExcelDataLoader>.instance.Get<ItemSht>(charSht.FrameList[index]);
      if (itemSht != null)
      {
        FrameSht frameSht = Singleton<ExcelDataLoader>.instance.Get<FrameSht>(itemSht.LinkID);
        if (frameSht != null)
        {
          skillsIdByFrameSht.Add(frameSht.FrameRSkill);
          skillsIdByFrameSht.Add(frameSht.FrameASkill);
          skillsIdByFrameSht.Add(frameSht.Skill_A5);
          skillsIdByFrameSht.AddRange((IEnumerable<int>) frameSht.Skill_A4);
        }
      }
    }
    return skillsIdByFrameSht;
  }

  public static bool CompareNumber(CompareNumType compType, float compareNum, float targetNum)
  {
    float num = compareNum - targetNum;
    if ((double) num < 0.0 && (compType & CompareNumType.Less) != (CompareNumType) 0 || (double) num > 0.0 && (compType & CompareNumType.Greater) != (CompareNumType) 0)
      return true;
    return (double) num == 0.0 && (compType & CompareNumType.Equal) != 0;
  }

  public static bool IsPossiblyVisible(Vector3 worldPosition)
  {
    UnityEngine.Camera mainCamera = Singleton<CameraManager>.instance.MainCamera;
    Vector2 viewportPoint = (Vector2) mainCamera.WorldToViewportPoint(worldPosition);
    return (double) Vector3.Dot(worldPosition - mainCamera.transform.position, mainCamera.transform.forward) > 0.0 && (double) viewportPoint.x >= 0.0 && (double) viewportPoint.x <= 1.0 && (double) viewportPoint.y >= 0.0 && (double) viewportPoint.y <= 1.0;
  }

  public static Vector3 MoveToScreenEdge(Vector3 screenPos, float v)
  {
    float height = (float) Screen.height;
    float width = (float) Screen.width;
    Vector3 vector3_1 = new Vector3(width / 2f, height / 2f, 0.0f);
    Vector3 vector3_2 = screenPos - vector3_1;
    float num1 = height / width;
    double num2 = (double) Mathf.Abs(vector3_2.y / vector3_2.x);
    Vector3 vector3_3 = screenPos;
    float f1 = num2 <= (double) num1 ? vector3_1.x - v : vector3_1.y - v;
    float f2 = num2 <= (double) num1 ? vector3_3.x - vector3_1.x : vector3_3.y - vector3_1.y;
    vector3_3 = new Vector3(vector3_3.x, vector3_3.y, 0.0f);
    Vector3 vector3_4 = (vector3_3 - vector3_1) * (Mathf.Abs(f1) / Mathf.Abs(f2));
    return vector3_1 + vector3_4;
  }

  public static bool GetUnitListByExcelIDInAllUnit(
    List<BeUnit> list,
    int excelID,
    BeUnitQueryFilter filter)
  {
    System.Type idType = Singleton<ExcelDataLoader>.GetInstance().GetIDType(excelID);
    if (idType == typeof (CharacterSht))
      return Singleton<CharacterManager>.instance.GetBeUnitListByExcelID(list, excelID, filter);
    if (idType == typeof (AlliedSht))
      return Singleton<AlliedManager>.instance.GetBeUnitListByExcelID(list, excelID, filter);
    if (idType == typeof (EnemySht))
      return Singleton<EnemyManager>.instance.GetBeUnitListByExcelID(list, excelID, filter);
    return idType == typeof (InteractionSht) && Singleton<InteractiveManager>.instance.GetBeUnitListByExcelID(list, excelID, filter);
  }

  public static bool GetUnitListBySameAllUnitAfkGroup(List<BeUnit> list, BeUnit beUnit)
  {
    if (!(beUnit is AlliedUnit alliedUnit))
      return false;
    AfkTowerGroupType afkTowerGroupType1 = alliedUnit.AlliedSht.AfkTowerGroupType;
    IReadOnlyList<AlliedUnit> allUnit = Singleton<AlliedManager>.instance.GetAllUnit();
    for (int index = 0; index < ((IReadOnlyCollection<AlliedUnit>) allUnit).Count; ++index)
    {
      AfkTowerGroupType afkTowerGroupType2 = allUnit[index].AlliedSht.AfkTowerGroupType;
      if (afkTowerGroupType1 == afkTowerGroupType2)
        list.Add((BeUnit) allUnit[index]);
    }
    return true;
  }

  public static bool GetUnitListByAllAfkTower(List<BeUnit> list)
  {
    IReadOnlyList<AlliedUnit> allUnit = Singleton<AlliedManager>.instance.GetAllUnit();
    for (int index = 0; index < ((IReadOnlyCollection<AlliedUnit>) allUnit).Count; ++index)
    {
      if (allUnit[index].AlliedSht.AlliedType == CampType.AfkTower)
        list.Add((BeUnit) allUnit[index]);
    }
    return true;
  }

  public static List<BeUnit> GetUnitListByExcelIDInAllUnit(int excelID, bool ignoreDead = true)
  {
    System.Type idType = Singleton<ExcelDataLoader>.GetInstance().GetIDType(excelID);
    if (idType == typeof (CharacterSht))
      return Singleton<CharacterManager>.instance.GetBeUnitListByExcelID(excelID, ignoreDead);
    if (idType == typeof (AlliedSht))
      return Singleton<AlliedManager>.instance.GetBeUnitListByExcelID(excelID, ignoreDead);
    if (idType == typeof (EnemySht))
      return Singleton<EnemyManager>.instance.GetBeUnitListByExcelID(excelID, ignoreDead);
    return idType == typeof (InteractionSht) ? Singleton<InteractiveManager>.instance.GetBeUnitListByExcelID(excelID, ignoreDead) : (List<BeUnit>) null;
  }

  public static BeUnit GetUnitByLevelIDInAllUnit(int levelID, BeUnitQueryFilter filter)
  {
    return ((BeUnit) Singleton<EnemyManager>.instance.GetUnitByLevelID(levelID, filter) ?? (BeUnit) Singleton<AlliedManager>.instance.GetUnitByLevelID(levelID, filter)) ?? (BeUnit) Singleton<InteractiveManager>.instance.GetUnitByLevelID(levelID, filter);
  }

  public static BeUnit GetUnitByLevelIDInAllUnit(int levelID, bool reverse = false, bool ignoreDead = true)
  {
    return ((BeUnit) Singleton<EnemyManager>.instance.GetUnitByLevelID(levelID, reverse) ?? (BeUnit) Singleton<AlliedManager>.instance.GetUnitByLevelID(levelID, reverse)) ?? (BeUnit) Singleton<InteractiveManager>.instance.GetUnitByLevelID(levelID, reverse);
  }

  public static bool GetUnitListByLevelIDInAllUnit(
    List<BeUnit> beUnit,
    int levelID,
    BeUnitQueryFilter filter)
  {
    return Singleton<EnemyManager>.instance.GetBeUnitListByLevelID(beUnit, levelID, filter) || !Singleton<AlliedManager>.instance.GetBeUnitListByLevelID(beUnit, levelID, filter) || !Singleton<InteractiveManager>.instance.GetBeUnitListByLevelID(beUnit, levelID, filter);
  }

  public static BeUnit GetUnitByExcelIDInAllUnit(int excelID, BeUnitQueryFilter filter)
  {
    System.Type idType = Singleton<ExcelDataLoader>.GetInstance().GetIDType(excelID);
    if (idType == typeof (CharacterSht))
      return (BeUnit) Singleton<CharacterManager>.instance.GetUnitByExcelID(excelID, filter);
    if (idType == typeof (AlliedSht))
      return (BeUnit) Singleton<AlliedManager>.instance.GetUnitByExcelID(excelID, filter);
    if (idType == typeof (EnemySht))
      return (BeUnit) Singleton<EnemyManager>.instance.GetUnitByExcelID(excelID, filter);
    return idType == typeof (InteractionSht) ? (BeUnit) Singleton<InteractiveManager>.instance.GetUnitByExcelID(excelID, filter) : (BeUnit) null;
  }

  public static BeUnit GetUnitByExcelIDInAllUnit(int excelID, bool reverse = false)
  {
    System.Type idType = Singleton<ExcelDataLoader>.GetInstance().GetIDType(excelID);
    if (idType == typeof (CharacterSht))
      return (BeUnit) Singleton<CharacterManager>.instance.GetUnitByExcelID(excelID, reverse);
    if (idType == typeof (AlliedSht))
      return (BeUnit) Singleton<AlliedManager>.instance.GetUnitByExcelID(excelID, reverse);
    if (idType == typeof (EnemySht))
      return (BeUnit) Singleton<EnemyManager>.instance.GetUnitByExcelID(excelID, reverse);
    return idType == typeof (InteractionSht) ? (BeUnit) Singleton<InteractiveManager>.instance.GetUnitByExcelID(excelID, reverse) : (BeUnit) null;
  }

  public static string[] DelRepeatData(string[] array)
  {
    return ((IEnumerable<string>) array).GroupBy<string, string>((Func<string, string>) (p => p)).Select<IGrouping<string, string>, string>((Func<IGrouping<string, string>, string>) (p => p.Key)).ToArray<string>();
  }

  public static float Round(float value, int digits = 0)
  {
    if ((double) value == 0.0)
      return 0.0f;
    float num = Mathf.Pow(10f, (float) digits);
    return (float) Mathf.FloorToInt((double) value > 0.0 ? (float) ((double) value * (double) num + 0.5) : (float) ((double) value * (double) num - 0.5)) / num;
  }

  public static double Round(double value, int digits = 0)
  {
    if (value == 0.0)
      return 0.0;
    double num = Math.Pow(10.0, (double) digits);
    return Math.Floor(value > 0.0 ? value * num + 0.5 : value * num - 0.5) / num;
  }

  public static void InitBuffTag(BuffFlag[] buffFlags, ref BuffTag[] buffTags)
  {
    HashSet<BuffTag> list = IHashSetPool<BuffTag>.Get();
    foreach (BuffTag buffTag in buffTags)
      list.Add(buffTag);
    foreach (int buffFlag in buffFlags)
    {
      if (((InfinityFlags<BuffFlag>) (BuffFlag) buffFlag & GameConfigUtilities.StrongControlFlags) != 0)
        list.Add(BuffTag.StrongControl);
      if (((InfinityFlags<BuffFlag>) (BuffFlag) buffFlag & GameConfigUtilities.StealthFlags) != 0)
        list.Add(BuffTag.Stealth);
    }
    foreach (BuffTag buffTag in buffTags)
      list.Add(buffTag);
    foreach (BuffTag buffTag in buffTags)
    {
      foreach (BuffTag damageTag in GameConfigUtilities.DamageTags)
      {
        if (buffTag == damageTag)
          list.Add(BuffTag.Damage);
      }
    }
    foreach (BuffTag buffTag in buffTags)
    {
      foreach (BuffTag weakControlTag in GameConfigUtilities.WeakControlTags)
      {
        if (buffTag == weakControlTag)
          list.Add(BuffTag.WeakControl);
      }
    }
    foreach (BuffTag buffTag in buffTags)
    {
      foreach (BuffTag elementTag in GameConfigUtilities.ElementTags)
      {
        if (buffTag == elementTag)
          list.Add(BuffTag.Element);
      }
    }
    buffTags = new BuffTag[list.Count];
    int index = 0;
    foreach (BuffTag buffTag in list)
    {
      buffTags[index] = buffTag;
      ++index;
    }
    IHashSetPool<BuffTag>.Release(list);
  }

  public static int[] DistributeArray(int[] array)
  {
    Array.Sort<int>(array);
    int[] numArray = new int[array.Length];
    int num1;
    int num2 = (num1 = (array.Length - 1) / 2) + 1;
    for (int index = 0; index < array.Length; ++index)
    {
      if (index % 2 == 0)
        numArray[num1--] = array[index];
      else
        numArray[num2++] = array[index];
    }
    return numArray;
  }

  public static Dictionary<int, int[]> SplitArray(int n, int m)
  {
    Dictionary<int, int[]> dictionary = new Dictionary<int, int[]>();
    int num1 = n / m;
    int num2 = n % m;
    int num3 = 1;
    for (int key = 0; key < m; ++key)
    {
      int length = num1 + (num2 > 0 ? 1 : 0);
      --num2;
      int[] numArray = new int[length];
      for (int index = 0; index < length; ++index)
        numArray[index] = num3++;
      dictionary[key] = numArray;
    }
    return dictionary;
  }

  public static float Factorial(int n)
  {
    if (n == 0 || n == 1)
      return 1f;
    float num = 1f;
    for (int index = 2; index <= n; ++index)
      num *= (float) index;
    return num;
  }

  public static int GreatestCommonDivisor(int a, int b)
  {
    int num1;
    int num2;
    for (; b != 0; b = num1 % num2)
    {
      num1 = a;
      a = b;
      num2 = b;
    }
    return a;
  }

  public static int Choose(int n, int m)
  {
    if (m > n)
      return 0;
    if (m == 0 || m == n)
      return 1;
    int num1 = 0;
    int num2 = 0;
    int num3 = 1;
    int[] array1 = IArrayPool<int>.Get(10000);
    int[] array2 = IArrayPool<int>.Get(10000);
    if (m > n - m)
      m = n - m;
    for (int index = n - m + 1; index <= n; ++index)
      array1[num1++] = index;
    for (int index = 1; index < m; ++index)
      array2[num2++] = index;
    for (int index1 = 1; index1 < m; ++index1)
    {
      for (int index2 = 0; index2 < m; ++index2)
      {
        int num4 = TPS.RunTime.Utility.GreatestCommonDivisor(array1[index1], array2[index2]);
        array1[index1] = array1[index1] / num4;
        array2[index2] = array2[index2] / num4;
      }
    }
    for (int index = 0; index < m; ++index)
      num3 *= array1[index];
    IArrayPool<int>.Release(array1);
    IArrayPool<int>.Release(array2);
    return num3;
  }

  public static long QuickMod(long x, long n, long mod)
  {
    long num = 1;
    x %= mod;
    while (n > 0L)
    {
      if ((n & 1L) > 0L)
      {
        num = num * x % mod;
        --n;
      }
      n >>= 1;
      x = x * x % mod;
    }
    return num;
  }

  public static float BurstChoose(int n, int m, NativeArray<long> fac)
  {
    if (n < m)
      return 0.0f;
    return m == 0 || m == n ? 1f : (float) (fac[n] * TPS.RunTime.Utility.QuickMod(fac[m], 1000000005L, 1000000007L) % 1000000007L * TPS.RunTime.Utility.QuickMod(fac[n - m], 1000000005L, 1000000007L) % 1000000007L);
  }

  private static class RaycastHitPool
  {
    private static readonly Stack<RaycastHit> _pool = new Stack<RaycastHit>(32 /*0x20*/);

    public static RaycastHit Get()
    {
      return TPS.RunTime.Utility.RaycastHitPool._pool.Count > 0 ? TPS.RunTime.Utility.RaycastHitPool._pool.Pop() : new RaycastHit();
    }

    public static void Release(RaycastHit hit)
    {
      if (TPS.RunTime.Utility.RaycastHitPool._pool.Count >= 100)
        return;
      TPS.RunTime.Utility.RaycastHitPool._pool.Push(hit);
    }
  }

  public static class BigIntegerOperations
  {
    public static string Add(char[] num1, char[] num2)
    {
      (char[] chArray1, bool isNegative1) = TPS.RunTime.Utility.BigIntegerOperations.ParseNumber(num1);
      (char[] chArray2, bool isNegative2) = TPS.RunTime.Utility.BigIntegerOperations.ParseNumber(num2);
      if (isNegative1 == isNegative2)
      {
        string number = TPS.RunTime.Utility.BigIntegerOperations.AddUnsigned(chArray1, chArray2);
        return TPS.RunTime.Utility.BigIntegerOperations.FormatResult(number, isNegative1 && number != "0");
      }
      int num = TPS.RunTime.Utility.BigIntegerOperations.CompareUnsigned(chArray1, chArray2);
      if (num == 0)
        return "0";
      bool isNegative3 = num < 0 ? isNegative2 : isNegative1;
      return TPS.RunTime.Utility.BigIntegerOperations.FormatResult(TPS.RunTime.Utility.BigIntegerOperations.SubtractUnsigned(num > 0 ? chArray1 : chArray2, num > 0 ? chArray2 : chArray1), isNegative3);
    }

    private static string FormatResult(string number, bool isNegative)
    {
      return !isNegative ? number : "-" + number;
    }

    private static (char[] abs, bool isNegative) ParseNumber(char[] num)
    {
      if (num.Length == 0)
        return (new char[1]{ '0' }, false);
      int sourceIndex = 0;
      bool flag = false;
      if (num[0] == '-')
      {
        flag = true;
        sourceIndex = 1;
      }
      while (sourceIndex < num.Length && num[sourceIndex] == '0')
        ++sourceIndex;
      if (sourceIndex == num.Length)
        return (new char[1]{ '0' }, false);
      char[] destinationArray = new char[num.Length - sourceIndex];
      Array.Copy((Array) num, sourceIndex, (Array) destinationArray, 0, destinationArray.Length);
      return (destinationArray, flag);
    }

    private static int CompareUnsigned(char[] num1, char[] num2)
    {
      if (num1.Length != num2.Length)
        return num1.Length.CompareTo(num2.Length);
      for (int index = 0; index < num1.Length; ++index)
      {
        if ((int) num1[index] != (int) num2[index])
          return num1[index].CompareTo(num2[index]);
      }
      return 0;
    }

    private static string AddUnsigned(char[] num1, char[] num2)
    {
      int num3 = num1.Length - 1;
      int num4 = num2.Length - 1;
      int num5 = 0;
      StringBuilder sb = new StringBuilder(Math.Max(num1.Length, num2.Length) + 1);
      while (num3 >= 0 || num4 >= 0 || num5 > 0)
      {
        int num6 = (num3 >= 0 ? (int) num1[num3--] - 48 /*0x30*/ : 0) + (num4 >= 0 ? (int) num2[num4--] - 48 /*0x30*/ : 0) + num5;
        num5 = num6 / 10;
        sb.Append(num6 % 10);
      }
      return TPS.RunTime.Utility.BigIntegerOperations.ReverseAndTrim(sb);
    }

    private static string SubtractUnsigned(char[] larger, char[] smaller)
    {
      int num1 = larger.Length - 1;
      int num2 = smaller.Length - 1;
      int num3 = 0;
      StringBuilder sb = new StringBuilder(larger.Length);
      while (num1 >= 0 || num2 >= 0)
      {
        int num4 = num1 >= 0 ? (int) larger[num1--] - 48 /*0x30*/ : 0;
        int num5 = num2 >= 0 ? (int) smaller[num2--] - 48 /*0x30*/ : 0;
        int num6 = num4 - num3;
        num3 = 0;
        if (num6 < num5)
        {
          num6 += 10;
          num3 = 1;
        }
        sb.Append(num6 - num5);
      }
      return TPS.RunTime.Utility.BigIntegerOperations.ReverseAndTrim(sb);
    }

    private static string ReverseAndTrim(StringBuilder sb)
    {
      char[] chArray = new char[sb.Length];
      for (int index = 0; index < sb.Length; ++index)
        chArray[sb.Length - 1 - index] = sb[index];
      int startIndex = 0;
      while (startIndex < chArray.Length && chArray[startIndex] == '0')
        ++startIndex;
      return startIndex != chArray.Length ? new string(chArray, startIndex, chArray.Length - startIndex) : "0";
    }
  }
}

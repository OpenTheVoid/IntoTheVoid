// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.Movement.MovementUtility
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks.Movement;

public static class MovementUtility
{
  private static Dictionary<GameObject, Dictionary<System.Type, Component>> gameObjectComponentMap = new Dictionary<GameObject, Dictionary<System.Type, Component>>();
  private static Dictionary<GameObject, Dictionary<System.Type, Component>> gameObjectParentComponentMap = new Dictionary<GameObject, Dictionary<System.Type, Component>>();
  private static Dictionary<GameObject, Dictionary<System.Type, Component[]>> gameObjectComponentsMap = new Dictionary<GameObject, Dictionary<System.Type, Component[]>>();

  public static GameObject WithinSight(
    Transform transform,
    Vector3 positionOffset,
    float fieldOfViewAngle,
    float viewDistance,
    Collider[] overlapColliders,
    LayerMask objectLayerMask,
    Vector3 targetOffset,
    LayerMask ignoreLayerMask,
    bool useTargetBone,
    HumanBodyBones targetBone,
    bool drawDebugRay)
  {
    GameObject gameObject1 = (GameObject) null;
    int num1 = Physics.OverlapSphereNonAlloc(transform.TransformPoint(positionOffset), viewDistance, overlapColliders, (int) objectLayerMask, QueryTriggerInteraction.Ignore);
    if (num1 > 0)
    {
      float num2 = float.PositiveInfinity;
      for (int index = 0; index < num1; ++index)
      {
        float angle;
        GameObject gameObject2;
        if ((UnityEngine.Object) (gameObject2 = MovementUtility.WithinSight(transform, positionOffset, fieldOfViewAngle, viewDistance, overlapColliders[index].gameObject, targetOffset, false, 0.0f, out angle, (int) ignoreLayerMask, useTargetBone, targetBone, drawDebugRay)) != (UnityEngine.Object) null && (double) angle < (double) num2)
        {
          num2 = angle;
          gameObject1 = gameObject2;
        }
      }
    }
    return gameObject1;
  }

  public static GameObject WithinSight2D(
    Transform transform,
    Vector3 positionOffset,
    float fieldOfViewAngle,
    float viewDistance,
    Collider2D[] overlapColliders,
    LayerMask objectLayerMask,
    Vector3 targetOffset,
    float angleOffset2D,
    LayerMask ignoreLayerMask,
    bool drawDebugRay)
  {
    GameObject gameObject1 = (GameObject) null;
    int num1 = Physics2D.OverlapCircleNonAlloc((Vector2) transform.position, viewDistance, overlapColliders, (int) objectLayerMask);
    if (num1 > 0)
    {
      float num2 = float.PositiveInfinity;
      for (int index = 0; index < num1; ++index)
      {
        float angle;
        GameObject gameObject2;
        if ((UnityEngine.Object) (gameObject2 = MovementUtility.WithinSight(transform, positionOffset, fieldOfViewAngle, viewDistance, overlapColliders[index].gameObject, targetOffset, true, angleOffset2D, out angle, (int) ignoreLayerMask, false, HumanBodyBones.Hips, drawDebugRay)) != (UnityEngine.Object) null && (double) angle < (double) num2)
        {
          num2 = angle;
          gameObject1 = gameObject2;
        }
      }
    }
    return gameObject1;
  }

  public static GameObject WithinSight(
    Transform transform,
    Vector3 positionOffset,
    float fieldOfViewAngle,
    float viewDistance,
    GameObject targetObject,
    Vector3 targetOffset,
    LayerMask ignoreLayerMask,
    bool useTargetBone,
    HumanBodyBones targetBone,
    bool drawDebugRay)
  {
    return MovementUtility.WithinSight(transform, positionOffset, fieldOfViewAngle, viewDistance, targetObject, targetOffset, false, 0.0f, out float _, (int) ignoreLayerMask, useTargetBone, targetBone, drawDebugRay);
  }

  public static GameObject WithinSight2D(
    Transform transform,
    Vector3 positionOffset,
    float fieldOfViewAngle,
    float viewDistance,
    GameObject targetObject,
    Vector3 targetOffset,
    float angleOffset2D,
    LayerMask ignoreLayerMask,
    bool useTargetBone,
    HumanBodyBones targetBone,
    bool drawDebugRay)
  {
    return MovementUtility.WithinSight(transform, positionOffset, fieldOfViewAngle, viewDistance, targetObject, targetOffset, true, angleOffset2D, out float _, (int) ignoreLayerMask, useTargetBone, targetBone, drawDebugRay);
  }

  public static GameObject WithinSight(
    Transform transform,
    Vector3 positionOffset,
    float fieldOfViewAngle,
    float viewDistance,
    GameObject targetObject,
    Vector3 targetOffset,
    bool usePhysics2D,
    float angleOffset2D,
    out float angle,
    int ignoreLayerMask,
    bool useTargetBone,
    HumanBodyBones targetBone,
    bool drawDebugRay)
  {
    if ((UnityEngine.Object) targetObject == (UnityEngine.Object) null)
    {
      angle = 0.0f;
      return (GameObject) null;
    }
    Animator componentForType;
    if (useTargetBone && (UnityEngine.Object) (componentForType = MovementUtility.GetParentComponentForType<Animator>(targetObject)) != (UnityEngine.Object) null)
    {
      Transform boneTransform = componentForType.GetBoneTransform(targetBone);
      if ((UnityEngine.Object) boneTransform != (UnityEngine.Object) null)
        targetObject = boneTransform.gameObject;
    }
    Vector3 from = targetObject.transform.TransformPoint(targetOffset) - transform.TransformPoint(positionOffset);
    if (usePhysics2D)
    {
      Vector3 eulerAngles = transform.eulerAngles;
      eulerAngles.z -= angleOffset2D;
      angle = Vector3.Angle(from, Quaternion.Euler(eulerAngles) * Vector3.up);
      from.z = 0.0f;
    }
    else
    {
      angle = Vector3.Angle(from, transform.forward);
      from.y = 0.0f;
    }
    if ((double) from.magnitude < (double) viewDistance && (double) angle < (double) fieldOfViewAngle * 0.5)
    {
      Transform hitTransform = MovementUtility.LineOfSight(transform, positionOffset, targetObject, targetOffset, usePhysics2D, ignoreLayerMask, drawDebugRay);
      if ((UnityEngine.Object) hitTransform != (UnityEngine.Object) null)
      {
        if (MovementUtility.IsAncestor(targetObject.transform, hitTransform))
          return targetObject;
      }
      else if ((UnityEngine.Object) MovementUtility.GetComponentForType<Collider>(targetObject) == (UnityEngine.Object) null && (UnityEngine.Object) MovementUtility.GetComponentForType<Collider2D>(targetObject) == (UnityEngine.Object) null && targetObject.gameObject.activeSelf)
        return targetObject;
    }
    return (GameObject) null;
  }

  public static Transform LineOfSight(
    Transform transform,
    Vector3 positionOffset,
    GameObject targetObject,
    Vector3 targetOffset,
    bool usePhysics2D,
    int ignoreLayerMask,
    bool drawDebugRay)
  {
    Transform transform1 = (Transform) null;
    if (usePhysics2D)
    {
      RaycastHit2D raycastHit2D;
      if ((bool) (raycastHit2D = Physics2D.Linecast((Vector2) transform.TransformPoint(positionOffset), (Vector2) targetObject.transform.TransformPoint(targetOffset), ~ignoreLayerMask)))
        transform1 = raycastHit2D.transform;
    }
    else
    {
      RaycastHit hitInfo;
      if (Physics.Linecast(transform.TransformPoint(positionOffset), targetObject.transform.TransformPoint(targetOffset), out hitInfo, ~ignoreLayerMask, QueryTriggerInteraction.Ignore))
        transform1 = hitInfo.transform;
    }
    return transform1;
  }

  public static bool IsAncestor(Transform target, Transform hitTransform)
  {
    return hitTransform.IsChildOf(target) || target.IsChildOf(hitTransform);
  }

  public static GameObject WithinHearingRange(
    Transform transform,
    Vector3 positionOffset,
    float audibilityThreshold,
    float hearingRadius,
    Collider[] overlapColliders,
    LayerMask objectLayerMask)
  {
    GameObject gameObject1 = (GameObject) null;
    int num1 = Physics.OverlapSphereNonAlloc(transform.TransformPoint(positionOffset), hearingRadius, overlapColliders, (int) objectLayerMask, QueryTriggerInteraction.Ignore);
    if (num1 > 0)
    {
      float num2 = 0.0f;
      for (int index = 0; index < num1; ++index)
      {
        float audibility = 0.0f;
        GameObject gameObject2;
        if ((UnityEngine.Object) (gameObject2 = MovementUtility.WithinHearingRange(transform, positionOffset, audibilityThreshold, overlapColliders[index].gameObject, ref audibility)) != (UnityEngine.Object) null && (double) audibility > (double) num2)
        {
          num2 = audibility;
          gameObject1 = gameObject2;
        }
      }
    }
    return gameObject1;
  }

  public static GameObject WithinHearingRange2D(
    Transform transform,
    Vector3 positionOffset,
    float audibilityThreshold,
    float hearingRadius,
    Collider2D[] overlapColliders,
    LayerMask objectLayerMask)
  {
    GameObject gameObject1 = (GameObject) null;
    int num1 = Physics2D.OverlapCircleNonAlloc((Vector2) transform.TransformPoint(positionOffset), hearingRadius, overlapColliders, (int) objectLayerMask);
    if (num1 > 0)
    {
      float num2 = 0.0f;
      for (int index = 0; index < num1; ++index)
      {
        float audibility = 0.0f;
        GameObject gameObject2;
        if ((UnityEngine.Object) (gameObject2 = MovementUtility.WithinHearingRange(transform, positionOffset, audibilityThreshold, overlapColliders[index].gameObject, ref audibility)) != (UnityEngine.Object) null && (double) audibility > (double) num2)
        {
          num2 = audibility;
          gameObject1 = gameObject2;
        }
      }
    }
    return gameObject1;
  }

  public static GameObject WithinHearingRange(
    Transform transform,
    Vector3 positionOffset,
    float audibilityThreshold,
    GameObject targetObject)
  {
    float audibility = 0.0f;
    return MovementUtility.WithinHearingRange(transform, positionOffset, audibilityThreshold, targetObject, ref audibility);
  }

  public static GameObject WithinHearingRange(
    Transform transform,
    Vector3 positionOffset,
    float audibilityThreshold,
    GameObject targetObject,
    ref float audibility)
  {
    AudioSource[] componentsForType;
    if ((componentsForType = MovementUtility.GetComponentsForType<AudioSource>(targetObject)) != null)
    {
      for (int index = 0; index < componentsForType.Length; ++index)
      {
        if (componentsForType[index].isPlaying)
        {
          float num = Vector3.Distance(transform.position, targetObject.transform.position);
          audibility = componentsForType[index].rolloffMode != AudioRolloffMode.Logarithmic ? componentsForType[index].volume * Mathf.Clamp01((float) (((double) num - (double) componentsForType[index].minDistance) / ((double) componentsForType[index].maxDistance - (double) componentsForType[index].minDistance))) : (float) (1.0 / (1.0 + (double) componentsForType[index].maxDistance * ((double) num - 1.0)));
          if ((double) audibility > (double) audibilityThreshold)
            return targetObject;
        }
      }
    }
    return (GameObject) null;
  }

  public static void DrawLineOfSight(
    Transform transform,
    Vector3 positionOffset,
    float fieldOfViewAngle,
    float angleOffset,
    float viewDistance,
    bool usePhysics2D)
  {
  }

  public static T GetComponentForType<T>(GameObject target) where T : Component
  {
    Dictionary<System.Type, Component> dictionary;
    if (MovementUtility.gameObjectComponentMap.TryGetValue(target, out dictionary))
    {
      Component componentForType;
      if (dictionary.TryGetValue(typeof (T), out componentForType))
        return componentForType as T;
    }
    else
    {
      dictionary = new Dictionary<System.Type, Component>();
      MovementUtility.gameObjectComponentMap.Add(target, dictionary);
    }
    Component component = (Component) target.GetComponent<T>();
    dictionary.Add(typeof (T), component);
    return component as T;
  }

  public static T GetParentComponentForType<T>(GameObject target) where T : Component
  {
    Dictionary<System.Type, Component> dictionary;
    if (MovementUtility.gameObjectParentComponentMap.TryGetValue(target, out dictionary))
    {
      Component componentForType;
      if (dictionary.TryGetValue(typeof (T), out componentForType))
        return componentForType as T;
    }
    else
    {
      dictionary = new Dictionary<System.Type, Component>();
      MovementUtility.gameObjectParentComponentMap.Add(target, dictionary);
    }
    Component componentInParent = (Component) target.GetComponentInParent<T>();
    dictionary.Add(typeof (T), componentInParent);
    return componentInParent as T;
  }

  public static T[] GetComponentsForType<T>(GameObject target) where T : Component
  {
    Dictionary<System.Type, Component[]> dictionary;
    if (MovementUtility.gameObjectComponentsMap.TryGetValue(target, out dictionary))
    {
      Component[] componentsForType;
      if (dictionary.TryGetValue(typeof (T), out componentsForType))
        return componentsForType as T[];
    }
    else
    {
      dictionary = new Dictionary<System.Type, Component[]>();
      MovementUtility.gameObjectComponentsMap.Add(target, dictionary);
    }
    Component[] components = (Component[]) target.GetComponents<T>();
    dictionary.Add(typeof (T), components);
    return components as T[];
  }

  public static void ClearCache()
  {
    MovementUtility.gameObjectComponentMap.Clear();
    MovementUtility.gameObjectComponentsMap.Clear();
  }
}

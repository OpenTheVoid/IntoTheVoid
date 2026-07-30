// Decompiled with JetBrains decompiler
// Type: UnityExtension
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
public static class UnityExtension
{
  private static readonly List<Transform> s_CachedTransforms = new List<Transform>();

  public static T GetOrAddComponent<T>(this GameObject gameObject) where T : Component
  {
    T orAddComponent = gameObject.GetComponent<T>();
    if ((UnityEngine.Object) orAddComponent == (UnityEngine.Object) null)
      orAddComponent = gameObject.AddComponent<T>();
    return orAddComponent;
  }

  public static Component GetOrAddComponent(this GameObject gameObject, System.Type type)
  {
    Component orAddComponent = gameObject.GetComponent(type);
    if ((UnityEngine.Object) orAddComponent == (UnityEngine.Object) null)
      orAddComponent = gameObject.AddComponent(type);
    return orAddComponent;
  }

  public static bool InScene(this GameObject gameObject) => gameObject.scene.name != null;

  public static void SetLayerRecursively(this GameObject gameObject, int layer)
  {
    gameObject.GetComponentsInChildren<Transform>(true, UnityExtension.s_CachedTransforms);
    for (int index = 0; index < UnityExtension.s_CachedTransforms.Count; ++index)
      UnityExtension.s_CachedTransforms[index].gameObject.layer = layer;
    UnityExtension.s_CachedTransforms.Clear();
  }

  public static Vector2 ToVector2(this Vector3 vector3) => new Vector2(vector3.x, vector3.z);

  public static Vector3 ToVector3(this Vector2 vector2) => new Vector3(vector2.x, 0.0f, vector2.y);

  public static Vector3 ToVector3(this Vector2 vector2, float y)
  {
    return new Vector3(vector2.x, y, vector2.y);
  }

  public static void SetPositionX(this Transform transform, float newValue)
  {
    Vector3 position = transform.position with
    {
      x = newValue
    };
    transform.position = position;
  }

  public static void SetPositionY(this Transform transform, float newValue)
  {
    Vector3 position = transform.position with
    {
      y = newValue
    };
    transform.position = position;
  }

  public static void SetPositionZ(this Transform transform, float newValue)
  {
    Vector3 position = transform.position with
    {
      z = newValue
    };
    transform.position = position;
  }

  public static void AddPositionX(this Transform transform, float deltaValue)
  {
    Vector3 position = transform.position;
    position.x += deltaValue;
    transform.position = position;
  }

  public static void AddPositionY(this Transform transform, float deltaValue)
  {
    Vector3 position = transform.position;
    position.y += deltaValue;
    transform.position = position;
  }

  public static void AddPositionZ(this Transform transform, float deltaValue)
  {
    Vector3 position = transform.position;
    position.z += deltaValue;
    transform.position = position;
  }

  public static void SetLocalPositionX(this Transform transform, float newValue)
  {
    Vector3 localPosition = transform.localPosition with
    {
      x = newValue
    };
    transform.localPosition = localPosition;
  }

  public static void SetLocalPositionY(this Transform transform, float newValue)
  {
    Vector3 localPosition = transform.localPosition with
    {
      y = newValue
    };
    transform.localPosition = localPosition;
  }

  public static void SetLocalPositionZ(this Transform transform, float newValue)
  {
    Vector3 localPosition = transform.localPosition with
    {
      z = newValue
    };
    transform.localPosition = localPosition;
  }

  public static void AddLocalPositionX(this Transform transform, float deltaValue)
  {
    Vector3 localPosition = transform.localPosition;
    localPosition.x += deltaValue;
    transform.localPosition = localPosition;
  }

  public static void AddLocalPositionY(this Transform transform, float deltaValue)
  {
    Vector3 localPosition = transform.localPosition;
    localPosition.y += deltaValue;
    transform.localPosition = localPosition;
  }

  public static void AddLocalPositionZ(this Transform transform, float deltaValue)
  {
    Vector3 localPosition = transform.localPosition;
    localPosition.z += deltaValue;
    transform.localPosition = localPosition;
  }

  public static void SetLocalScaleX(this Transform transform, float newValue)
  {
    Vector3 localScale = transform.localScale with
    {
      x = newValue
    };
    transform.localScale = localScale;
  }

  public static void SetLocalScaleY(this Transform transform, float newValue)
  {
    Vector3 localScale = transform.localScale with
    {
      y = newValue
    };
    transform.localScale = localScale;
  }

  public static void SetLocalScaleZ(this Transform transform, float newValue)
  {
    Vector3 localScale = transform.localScale with
    {
      z = newValue
    };
    transform.localScale = localScale;
  }

  public static void AddLocalScaleX(this Transform transform, float deltaValue)
  {
    Vector3 localScale = transform.localScale;
    localScale.x += deltaValue;
    transform.localScale = localScale;
  }

  public static void AddLocalScaleY(this Transform transform, float deltaValue)
  {
    Vector3 localScale = transform.localScale;
    localScale.y += deltaValue;
    transform.localScale = localScale;
  }

  public static void AddLocalScaleZ(this Transform transform, float deltaValue)
  {
    Vector3 localScale = transform.localScale;
    localScale.z += deltaValue;
    transform.localScale = localScale;
  }

  public static Quaternion LookAt2D(this Transform transform, Vector2 lookAtPoint2D)
  {
    Vector3 vector3 = (lookAtPoint2D.ToVector3() - transform.position) with
    {
      y = 0.0f
    };
    return (double) vector3.magnitude > 0.0 ? Quaternion.LookRotation(vector3.normalized, Vector3.up) : transform.rotation;
  }
}

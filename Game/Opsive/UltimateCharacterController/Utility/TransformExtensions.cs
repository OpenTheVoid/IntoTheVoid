// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Utility.TransformExtensions
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Utility;

public static class TransformExtensions
{
  public static void SetParentOrigin(this Transform transform, Transform parent)
  {
    transform.parent = parent;
    transform.localPosition = Vector3.zero;
    transform.localRotation = Quaternion.identity;
    transform.localScale = Vector3.one;
  }

  public static void SetLayerRecursively(this Transform transform, int layer)
  {
    transform.gameObject.layer = layer;
    for (int index = 0; index < transform.childCount; ++index)
      transform.GetChild(index).SetLayerRecursively(layer);
  }

  public static T GetComponentInParentIncludeInactive<T>(this Transform transform) where T : Component
  {
    for (Transform transform1 = transform; (Object) transform1 != (Object) null; transform1 = transform1.parent)
    {
      T component;
      if ((Object) (component = transform1.GetComponent<T>()) != (Object) null)
        return component;
    }
    return default (T);
  }
}

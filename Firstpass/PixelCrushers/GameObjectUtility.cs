// Decompiled with JetBrains decompiler
// Type: PixelCrushers.GameObjectUtility
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Diagnostics;
using UnityEngine;
using UnityEngine.SceneManagement;

#nullable disable
namespace PixelCrushers;

public static class GameObjectUtility
{
  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_DEBUG_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  public static void SetObjName(GameObject obj, string objName)
  {
    if (!(bool) (Object) obj)
      return;
    obj.name = objName;
  }

  public static bool IsPrefab(GameObject go)
  {
    if ((Object) go == (Object) null || go.activeInHierarchy || (Object) go.transform.parent != (Object) null && go.transform.parent.gameObject.activeSelf)
      return false;
    foreach (Object @object in Object.FindObjectsOfType<GameObject>())
    {
      if (@object == (Object) go)
        return false;
    }
    return true;
  }

  public static GameObject GameObjectHardFind(string goName)
  {
    GameObject gameObject1 = GameObject.Find(goName);
    if ((Object) gameObject1 != (Object) null)
      return gameObject1;
    foreach (GameObject rootGameObject in SceneManager.GetActiveScene().GetRootGameObjects())
    {
      GameObject gameObject2 = GameObjectUtility.GameObjectSearchHierarchy(rootGameObject.transform, goName, string.Empty);
      if ((Object) gameObject2 != (Object) null)
        return gameObject2;
    }
    return (GameObject) null;
  }

  public static GameObject GameObjectHardFind(string goName, string tag)
  {
    foreach (GameObject gameObject in GameObject.FindGameObjectsWithTag(tag))
    {
      if (string.Equals(gameObject.name, goName))
        return gameObject;
    }
    foreach (GameObject rootGameObject in SceneManager.GetActiveScene().GetRootGameObjects())
    {
      GameObject gameObject = GameObjectUtility.GameObjectSearchHierarchy(rootGameObject.transform, goName, tag);
      if ((Object) gameObject != (Object) null)
        return gameObject;
    }
    return (GameObject) null;
  }

  private static GameObject GameObjectSearchHierarchy(Transform t, string goName, string tag)
  {
    if ((Object) t == (Object) null)
      return (GameObject) null;
    if (string.Equals(t.name, goName) && (string.IsNullOrEmpty(tag) || string.Equals(t.tag, tag)))
      return t.gameObject;
    foreach (Transform t1 in t)
    {
      GameObject gameObject = GameObjectUtility.GameObjectSearchHierarchy(t1, goName, tag);
      if ((Object) gameObject != (Object) null)
        return gameObject;
    }
    return (GameObject) null;
  }

  public static T GetComponentAnywhere<T>(GameObject gameObject) where T : Component
  {
    if (!(bool) (Object) gameObject)
      return default (T);
    T componentInChildren = gameObject.GetComponentInChildren<T>();
    if ((bool) (Object) componentInChildren)
      return componentInChildren;
    Transform parent = gameObject.transform.parent;
    for (int index = 0; !(bool) (Object) componentInChildren && (bool) (Object) parent && index < 256 /*0x0100*/; parent = parent.parent)
      componentInChildren = parent.GetComponentInChildren<T>();
    return componentInChildren;
  }

  public static float GetGameObjectHeight(GameObject gameObject)
  {
    CharacterController component1 = gameObject.GetComponent<CharacterController>();
    if ((Object) component1 != (Object) null)
      return component1.height;
    CapsuleCollider component2 = gameObject.GetComponent<CapsuleCollider>();
    if ((Object) component2 != (Object) null)
      return component2.height;
    BoxCollider component3 = gameObject.GetComponent<BoxCollider>();
    if ((Object) component3 != (Object) null)
      return component3.center.y + component3.size.y;
    SphereCollider component4 = gameObject.GetComponent<SphereCollider>();
    return (Object) component4 != (Object) null ? component4.center.y + component4.radius : 0.0f;
  }
}

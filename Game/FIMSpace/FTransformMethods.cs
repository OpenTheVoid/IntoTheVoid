// Decompiled with JetBrains decompiler
// Type: FIMSpace.FTransformMethods
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace FIMSpace;

public static class FTransformMethods
{
  public static Transform FindChildByNameInDepth(
    string name,
    Transform transform,
    bool findInDeactivated = true,
    string[] additionalContains = null)
  {
    if (transform.name == name)
      return transform;
    foreach (Transform componentsInChild in transform.GetComponentsInChildren<Transform>(findInDeactivated))
    {
      if (componentsInChild.name.ToLower().Contains(name.ToLower()))
      {
        bool flag = false;
        if (additionalContains == null || additionalContains.Length == 0)
        {
          flag = true;
        }
        else
        {
          for (int index = 0; index < additionalContains.Length; ++index)
          {
            if (componentsInChild.name.ToLower().Contains(additionalContains[index].ToLower()))
            {
              flag = true;
              break;
            }
          }
        }
        if (flag)
          return componentsInChild;
      }
    }
    return (Transform) null;
  }

  public static List<T> FindComponentsInAllChildren<T>(
    Transform transformToSearchIn,
    bool includeInactive = false)
    where T : Component
  {
    List<T> componentsInAllChildren = new List<T>();
    foreach (T component in transformToSearchIn.GetComponents<T>())
    {
      if ((bool) (Object) component)
        componentsInAllChildren.Add(component);
    }
    foreach (Component componentsInChild in transformToSearchIn.GetComponentsInChildren<Transform>(includeInactive))
    {
      T component = componentsInChild.GetComponent<T>();
      if ((bool) (Object) component)
        componentsInAllChildren.Add(component);
    }
    return componentsInAllChildren;
  }

  public static T FindComponentInAllChildren<T>(Transform transformToSearchIn) where T : Component
  {
    foreach (Component componentsInChild in transformToSearchIn.GetComponentsInChildren<Transform>())
    {
      T component = componentsInChild.GetComponent<T>();
      if ((bool) (Object) component)
        return component;
    }
    return default (T);
  }

  public static T FindComponentInAllParents<T>(Transform transformToSearchIn) where T : Component
  {
    Transform parent = transformToSearchIn.parent;
    for (int index = 0; index < 100; ++index)
    {
      T component = parent.GetComponent<T>();
      if ((bool) (Object) component)
        return component;
      parent = parent.parent;
      if ((Object) parent == (Object) null)
        return default (T);
    }
    return default (T);
  }

  public static void ChangeActiveChildrenInside(Transform parentOfThem, bool active)
  {
    for (int index = 0; index < parentOfThem.childCount; ++index)
      parentOfThem.GetChild(index).gameObject.SetActive(active);
  }

  public static void ChangeActiveThroughParentTo(
    Transform start,
    Transform end,
    bool active,
    bool changeParentsChildrenActivation = false)
  {
    start.gameObject.SetActive(active);
    Transform parent = start.parent;
    for (int index = 0; index < 100 && !((Object) parent == (Object) end) && !((Object) parent == (Object) null); ++index)
    {
      if (changeParentsChildrenActivation)
        FTransformMethods.ChangeActiveChildrenInside(parent, active);
      parent = parent.parent;
    }
  }
}

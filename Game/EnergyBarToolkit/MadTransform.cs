// Decompiled with JetBrains decompiler
// Type: EnergyBarToolkit.MadTransform
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace EnergyBarToolkit;

public class MadTransform
{
  public static bool registerUndo = true;

  public static bool instantiating { get; set; }

  public static T CreateChild<T>(Transform parent, string name, bool disabled = false) where T : Component
  {
    GameObject go;
    if (parent is RectTransform)
      go = new GameObject(name, new System.Type[1]
      {
        typeof (RectTransform)
      });
    else
      go = new GameObject(name);
    if (disabled)
      MadGameObject.SetActive(go, false);
    go.transform.parent = parent;
    go.transform.localRotation = Quaternion.identity;
    go.transform.localScale = Vector3.one;
    go.transform.localPosition = Vector3.zero;
    T child = go.GetComponent<T>();
    if ((UnityEngine.Object) child == (UnityEngine.Object) null)
      child = go.AddComponent<T>();
    if (MadTransform.registerUndo)
      MadUndo.RegisterCreatedObjectUndo((UnityEngine.Object) go, "Created " + name);
    return child;
  }

  public static T GetOrCreateChild<T>(Transform parent, string name) where T : Component
  {
    T obj;
    if ((UnityEngine.Object) parent != (UnityEngine.Object) null)
    {
      obj = MadTransform.FindChild<T>(parent, (MadTransform.Predicate<T>) (t => t.name == name), 0);
    }
    else
    {
      GameObject gameObject = GameObject.Find("/" + name);
      obj = !((UnityEngine.Object) gameObject != (UnityEngine.Object) null) ? default (T) : gameObject.GetComponent<T>();
    }
    return (UnityEngine.Object) obj != (UnityEngine.Object) null ? obj : MadTransform.CreateChild<T>(parent, name);
  }

  public static T CreateChild<T>(Transform parent, string name, T template) where T : Component
  {
    return MadTransform.CreateChild(parent, name, template.gameObject).GetComponent<T>();
  }

  public static T GetOrCreateChild<T>(Transform parent, string name, T template) where T : Component
  {
    T child = MadTransform.FindChild<T>(parent, (MadTransform.Predicate<T>) (t => t.name == name), 0);
    return (UnityEngine.Object) child != (UnityEngine.Object) null ? child : MadTransform.CreateChild<T>(parent, name, template);
  }

  public static GameObject CreateChild(Transform parent, string name)
  {
    GameObject child;
    if (parent is RectTransform)
      child = new GameObject(name, new System.Type[1]
      {
        typeof (RectTransform)
      });
    else
      child = new GameObject(name);
    child.transform.parent = parent;
    child.transform.localScale = Vector3.one;
    child.transform.localPosition = Vector3.zero;
    if (MadTransform.registerUndo)
      MadUndo.RegisterCreatedObjectUndo((UnityEngine.Object) child, "Created " + name);
    return child;
  }

  public static GameObject CreateChild(Transform parent, string name, GameObject template)
  {
    GameObject child = (GameObject) null;
    MadTransform.instantiating = true;
    try
    {
      child = UnityEngine.Object.Instantiate<GameObject>(template);
      child.transform.parent = parent;
      child.name = name;
      if (MadTransform.registerUndo)
        MadUndo.RegisterCreatedObjectUndo((UnityEngine.Object) child, "Created " + name);
    }
    finally
    {
      MadTransform.instantiating = false;
    }
    return child;
  }

  public static T FindChild<T>(Transform parent) where T : Component
  {
    return MadTransform.FindChild<T>(parent, (MadTransform.Predicate<T>) (t => true));
  }

  public static T FindChild<T>(Transform parent, int depth) where T : Component
  {
    return MadTransform.FindChild<T>(parent, (MadTransform.Predicate<T>) (t => true), depth);
  }

  public static T FindChild<T>(Transform parent, MadTransform.Predicate<T> predicate) where T : Component
  {
    return MadTransform.FindChild<T>(parent, predicate, int.MaxValue, 0);
  }

  public static T FindChild<T>(Transform parent, MadTransform.Predicate<T> predicate, int depth) where T : Component
  {
    return MadTransform.FindChild<T>(parent, predicate, depth, 0);
  }

  private static T FindChild<T>(
    Transform parent,
    MadTransform.Predicate<T> predicate,
    int depth,
    int currDepth)
    where T : Component
  {
    int childCount = parent.childCount;
    for (int index = 0; index < childCount; ++index)
    {
      Transform child1 = parent.GetChild(index);
      T component = child1.GetComponent<T>();
      if ((UnityEngine.Object) component != (UnityEngine.Object) null && predicate(component))
        return component;
      if (currDepth < depth)
      {
        T child2 = MadTransform.FindChild<T>(child1, predicate, depth, currDepth + 1);
        if ((UnityEngine.Object) child2 != (UnityEngine.Object) null)
          return child2;
      }
    }
    return default (T);
  }

  public static T FindChildWithName<T>(Transform parent, string name) where T : Component
  {
    return MadTransform.FindChild<T>(parent, (MadTransform.Predicate<T>) (t => t.name == name));
  }

  public static List<T> FindChildren<T>(Transform parent) where T : Component
  {
    return MadTransform.FindChildren<T>(parent, (MadTransform.Predicate<T>) (t => true));
  }

  public static List<T> FindChildren<T>(Transform parent, MadTransform.Predicate<T> predicate) where T : Component
  {
    return MadTransform.FindChildren<T>(parent, predicate, int.MaxValue);
  }

  public static List<T> FindChildren<T>(
    Transform parent,
    MadTransform.Predicate<T> predicate,
    int depth)
    where T : Component
  {
    return MadTransform.FindChildren<T>(parent, predicate, depth, 0);
  }

  private static List<T> FindChildren<T>(
    Transform parent,
    MadTransform.Predicate<T> predicate,
    int depth,
    int currDepth)
    where T : Component
  {
    List<T> children = new List<T>();
    int childCount = parent.childCount;
    for (int index = 0; index < childCount; ++index)
    {
      Transform child = parent.GetChild(index);
      T component = child.GetComponent<T>();
      if ((UnityEngine.Object) component != (UnityEngine.Object) null && predicate(component))
        children.Add(component);
      if (currDepth < depth)
        children.AddRange((IEnumerable<T>) MadTransform.FindChildren<T>(child, predicate, depth, currDepth + 1));
    }
    return children;
  }

  public static void FindChildren<T>(Transform parent, ref MadList<T> output) where T : Component
  {
    MadTransform.FindChildren<T>(parent, (MadTransform.Predicate<T>) (t => true), ref output);
  }

  public static void FindChildren<T>(
    Transform parent,
    MadTransform.Predicate<T> predicate,
    ref MadList<T> output)
    where T : Component
  {
    MadTransform.FindChildren<T>(parent, predicate, int.MaxValue, ref output);
  }

  public static void FindChildren<T>(
    Transform parent,
    MadTransform.Predicate<T> predicate,
    int depth,
    ref MadList<T> output)
    where T : Component
  {
    MadTransform.FindChildren<T>(parent, predicate, depth, 0, ref output);
  }

  private static void FindChildren<T>(
    Transform parent,
    MadTransform.Predicate<T> predicate,
    int depth,
    int currDepth,
    ref MadList<T> output)
    where T : Component
  {
    int childCount = parent.childCount;
    for (int index = 0; index < childCount; ++index)
    {
      Transform child = parent.GetChild(index);
      T component = child.GetComponent<T>();
      if ((UnityEngine.Object) component != (UnityEngine.Object) null && predicate(component))
        output.Add(component);
      if (currDepth < depth)
        MadTransform.FindChildren<T>(child, predicate, depth, currDepth + 1, ref output);
    }
  }

  public static T FindParent<T>(Transform t) where T : Component
  {
    return MadTransform.FindParent<T>(t, int.MaxValue);
  }

  public static T FindParent<T>(Transform t, int depth) where T : Component
  {
    return MadTransform.FindParent<T>(t, depth, (MadTransform.Predicate<T>) (c => true));
  }

  public static T FindParent<T>(Transform t, MadTransform.Predicate<T> predicate) where T : Component
  {
    return MadTransform.FindParent<T>(t, int.MaxValue, predicate);
  }

  public static T FindParent<T>(Transform t, int depth, MadTransform.Predicate<T> predicate) where T : Component
  {
    Transform parent = t.parent;
    for (int index = 0; (UnityEngine.Object) parent != (UnityEngine.Object) null && index <= depth; ++index)
    {
      T component = parent.GetComponent<T>();
      if ((UnityEngine.Object) component != (UnityEngine.Object) null && predicate(component))
        return component;
      parent = parent.parent;
    }
    return default (T);
  }

  public static void SetLocalScale(Transform transform, float scale)
  {
    MadTransform.SetLocalScale(transform, scale, scale, scale);
  }

  public static void SetLocalScale(Transform transform, float x, float y, float z)
  {
    MadTransform.SetLocalScale(transform, new Vector3(x, y, z));
  }

  public static void SetLocalScale(Transform transform, Vector3 localScale)
  {
    if (!Application.isPlaying && MadMath.Approximately(transform.localScale, localScale))
      return;
    transform.localScale = localScale;
  }

  public static void SetPosition(Transform transform, Vector3 position)
  {
    if (!Application.isPlaying && MadMath.Approximately(transform.position, position))
      return;
    transform.position = position;
  }

  public static void SetLocalPosition(Transform transform, Vector3 localPosition)
  {
    if (!Application.isPlaying && MadMath.Approximately(transform.localPosition, localPosition))
      return;
    transform.localPosition = localPosition;
  }

  public static void SetLocalEulerAngles(Transform transform, Vector3 localEulerAngles)
  {
    if (!Application.isPlaying && MadMath.Approximately(transform.localEulerAngles, localEulerAngles))
      return;
    transform.localEulerAngles = localEulerAngles;
  }

  public static void SetRotation(Transform transform, Quaternion rotation)
  {
    if (!Application.isPlaying && MadMath.Approximately(transform.rotation, rotation))
      return;
    transform.rotation = rotation;
  }

  public static void SetLocalRotation(Transform transform, Quaternion localRotation)
  {
    if (!Application.isPlaying && MadMath.Approximately(transform.localRotation, localRotation))
      return;
    transform.localRotation = localRotation;
  }

  public delegate bool Predicate<T>(T t);
}

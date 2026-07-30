// Decompiled with JetBrains decompiler
// Type: EnergyBarToolkit.ObjectFinder
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Reflection;
using UnityEngine;

#nullable disable
namespace EnergyBarToolkit;

[Serializable]
public class ObjectFinder
{
  public ObjectFinder.Method chosenMethod = ObjectFinder.Method.ByType;
  public string path;
  public string tag;
  public GameObject reference;
  public string typeString;
  public string assembly;

  public ObjectFinder(
    System.Type type,
    string defaultPath = "",
    string defaultTag = "",
    ObjectFinder.Method defaultMethod = ObjectFinder.Method.ByType)
  {
    this.path = defaultPath;
    this.tag = defaultTag;
    this.chosenMethod = defaultMethod;
    this.typeString = type.ToString();
    this.assembly = Assembly.GetExecutingAssembly().FullName;
  }

  public T Lookup<T>(UnityEngine.Object parent) where T : Component
  {
    switch (this.chosenMethod)
    {
      case ObjectFinder.Method.ByPath:
        GameObject go = GameObject.Find(this.path);
        if ((UnityEngine.Object) go != (UnityEngine.Object) null)
          return this.GetComponent<T>(go);
        ObjectFinder.LogError((object) ("Cannot find object on path " + this.path), parent);
        return default (T);
      case ObjectFinder.Method.ByTag:
        GameObject withTag = GameObject.FindWithTag(this.tag);
        if ((UnityEngine.Object) withTag != (UnityEngine.Object) null)
          return this.GetComponent<T>(withTag);
        ObjectFinder.LogError((object) ("Cannot find object by tag " + this.tag), parent);
        return default (T);
      case ObjectFinder.Method.ByType:
        System.Type type = this.GetType();
        UnityEngine.Object objectOfType = UnityEngine.Object.FindObjectOfType(type);
        if (objectOfType == (UnityEngine.Object) null)
          ObjectFinder.LogError((object) ("Cannot find object of type " + type?.ToString()), parent);
        return objectOfType as T;
      case ObjectFinder.Method.ByReference:
        return this.GetComponent<T>(this.reference);
      default:
        throw new ArgumentOutOfRangeException();
    }
  }

  private static void LogError(object message, UnityEngine.Object context)
  {
  }

  private T GetComponent<T>(GameObject go) where T : Component
  {
    T component = go.GetComponent<T>();
    if (!((UnityEngine.Object) component == (UnityEngine.Object) null))
      return component;
    ObjectFinder.LogError((object) $"Cannot find component {this.typeString} on {go?.ToString()}", (UnityEngine.Object) go);
    return component;
  }

  private new System.Type GetType() => System.Type.GetType($"{this.typeString}, {this.assembly}");

  [Flags]
  public enum Method
  {
    ByPath = 1,
    ByTag = 2,
    ByType = 4,
    ByReference = 8,
  }
}

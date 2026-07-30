// Decompiled with JetBrains decompiler
// Type: PixelCrushers.ScriptableObjectUtility
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

#nullable disable
namespace PixelCrushers;

public static class ScriptableObjectUtility
{
  public static T CreateScriptableObject<T>() where T : ScriptableObject
  {
    T instance = ScriptableObject.CreateInstance<T>();
    ScriptableObjectUtility.InitializeScriptableObject((ScriptableObject) instance);
    return instance;
  }

  public static ScriptableObject CreateScriptableObject(System.Type type)
  {
    ScriptableObject instance = ScriptableObject.CreateInstance(type);
    ScriptableObjectUtility.InitializeScriptableObject(instance);
    return instance;
  }

  public static void InitializeScriptableObject(ScriptableObject scriptableObject)
  {
    if ((UnityEngine.Object) scriptableObject == (UnityEngine.Object) null)
      return;
    MethodInfo method = scriptableObject.GetType().GetMethod("Initialize");
    if (!(method != (MethodInfo) null))
      return;
    method.Invoke((object) scriptableObject, (object[]) null);
  }

  public static List<T> CloneList<T>(List<T> original) where T : ScriptableObject
  {
    List<T> objList = new List<T>();
    if (original != null)
    {
      for (int index = 0; index < original.Count; ++index)
      {
        if ((object) original[index] != null)
        {
          objList.Add(UnityEngine.Object.Instantiate<T>(original[index]));
        }
        else
        {
          if (Debug.isDebugBuild)
            Debug.LogWarning((object) $"CloneList<{typeof (T).Name}>: Element {index.ToString()} is null.");
          objList.Add(default (T));
        }
      }
    }
    return objList;
  }
}

// Decompiled with JetBrains decompiler
// Type: UsuallyExtension
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Sirenix.Utilities;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using TPS.RunTime;
using TPS.RunTime.GameEvent;
using TPS.Spawner;
using TPSData;
using Unity.Profiling;
using UnityEngine;
using XLua;

#nullable disable
public static class UsuallyExtension
{
  private static readonly ProfilerMarker s_PreparePerfMarker = new ProfilerMarker("UsuallyExtension.AddComponent");
  public static int a = 0;

  public static IDictionary<TKey, TValue> AddOrReplace<TKey, TValue>(
    this IDictionary<TKey, TValue> dictionary,
    TKey key,
    TValue value)
  {
    if (dictionary == null)
    {
      LogManager.LogError("Dictionary is null");
      return (IDictionary<TKey, TValue>) null;
    }
    if (dictionary.ContainsKey(key))
      dictionary[key] = value;
    else
      dictionary.Add(new KeyValuePair<TKey, TValue>(key, value));
    return dictionary;
  }

  public static T SafeAddComponent<T>(this GameObject gameObject, bool deleteOrigin = false) where T : Component
  {
    if ((UnityEngine.Object) null == (UnityEngine.Object) gameObject)
      return default (T);
    T component = gameObject.GetComponent<T>();
    if ((UnityEngine.Object) null != (UnityEngine.Object) component)
    {
      if (!deleteOrigin)
        return component;
      UnityEngine.Object.Destroy((UnityEngine.Object) component);
    }
    return gameObject.AddComponent<T>();
  }

  public static void FindComponentsInChildren<T>(
    this Transform root,
    List<T> results,
    bool includeRoot = true)
    where T : Component
  {
    if (results == null)
      results = new List<T>();
    results.Clear();
    if (includeRoot)
    {
      T component = root.GetComponent<T>();
      if ((UnityEngine.Object) component != (UnityEngine.Object) null)
        results.Add(component);
    }
    UsuallyExtension.SearchRecursive<T>(root, results);
  }

  private static void SearchRecursive<T>(Transform parent, List<T> results) where T : Component
  {
    for (int index = 0; index < parent.childCount; ++index)
    {
      Transform child = parent.GetChild(index);
      T component = child.GetComponent<T>();
      if ((UnityEngine.Object) component != (UnityEngine.Object) null)
        results.Add(component);
      UsuallyExtension.SearchRecursive<T>(child, results);
    }
  }

  public static bool Contains(this string source, string value, StringComparison comparisonType)
  {
    return source.IndexOf(value, comparisonType) >= 0;
  }

  public static void Clear<T>(this ConcurrentQueue<T> queue)
  {
    do
      ;
    while (queue.TryDequeue(out T _));
  }

  public static LuaTable StringToByteByUTF8(this Encoding encod, string str)
  {
    Encoding.UTF8.GetBytes(str);
    return (LuaTable) null;
  }

  public static CharacterSht[] GetCharacterAllExcel(this CharacterSht chara)
  {
    return Singleton<ExcelDataLoader>.GetInstance().GetList<CharacterSht>().ToArray();
  }

  public static SpawnerPosType AreaToPosType(this TPSData.AreaType areaType)
  {
    SpawnerPosType posType = SpawnerPosType.Null;
    switch (areaType)
    {
      case TPSData.AreaType.Global:
      case TPSData.AreaType.Private:
        posType = SpawnerPosType.Bonds;
        break;
      case TPSData.AreaType.Player:
        posType = SpawnerPosType.Transform;
        break;
    }
    return posType;
  }

  public static void GetAllChildren(
    this Transform parent,
    ref List<Transform> transforms,
    bool includeSelf = false)
  {
    if (transforms == null)
      transforms = new List<Transform>();
    if (includeSelf)
      transforms.Add(parent);
    foreach (Transform parent1 in parent)
    {
      transforms.Add(parent1);
      parent1.GetAllChildren(ref transforms);
    }
  }

  public static Transform FindChildByName(this Transform rootObj, string findName)
  {
    ++UsuallyExtension.a;
    if (string.IsNullOrEmpty(findName))
    {
      LogManager.LogError("FindName is Empty");
      return (Transform) null;
    }
    if (rootObj.name == findName)
      return rootObj.transform;
    foreach (Transform rootObj1 in rootObj)
    {
      Transform childByName = rootObj1.FindChildByName(findName);
      if ((UnityEngine.Object) childByName != (UnityEngine.Object) null)
        return childByName;
    }
    return (Transform) null;
  }

  public static Transform FindChildRecursion(this Transform t, string name)
  {
    foreach (Transform t1 in t)
    {
      if (t1.name == name)
        return t1;
      Transform childRecursion = t1.FindChildRecursion(name);
      if ((UnityEngine.Object) childRecursion != (UnityEngine.Object) null)
        return childRecursion;
    }
    return (Transform) null;
  }

  public static Transform FindChildActive(this Transform t, string name)
  {
    Transform childActive = (Transform) null;
    foreach (Transform transform in t)
    {
      if (transform.name == name)
      {
        if (transform.gameObject.activeSelf)
        {
          childActive = transform;
          break;
        }
        if (!(bool) (UnityEngine.Object) childActive)
          childActive = transform;
      }
    }
    return childActive;
  }

  public static List<T> FindChildComponents<T>(this Transform t, ref List<T> list) where T : Component
  {
    if (list == null)
      list = new List<T>();
    foreach (Component component1 in t)
    {
      T component2 = component1.GetComponent<T>();
      if ((bool) (UnityEngine.Object) component2)
        list.Add(component2);
    }
    return list;
  }

  public static Transform FindChildActiveByStartName(this Transform t, string name)
  {
    Transform activeByStartName = (Transform) null;
    foreach (Transform transform in t)
    {
      if (transform.name.StartsWith(name, StringComparison.Ordinal))
      {
        if (transform.gameObject.activeSelf)
        {
          activeByStartName = transform;
          break;
        }
        if (!(bool) (UnityEngine.Object) activeByStartName)
          activeByStartName = transform;
      }
    }
    return activeByStartName;
  }

  public static Transform FindChildActiveByContinueName(this Transform t, string name)
  {
    Transform activeByContinueName = (Transform) null;
    foreach (Transform transform in t)
    {
      if (transform.name.Contains(name, StringComparison.Ordinal))
      {
        if (transform.gameObject.activeSelf)
        {
          activeByContinueName = transform;
          break;
        }
        if (!(bool) (UnityEngine.Object) activeByContinueName)
          activeByContinueName = transform;
      }
    }
    return activeByContinueName;
  }

  public static Transform FindChildActiveByFullName(this Transform t, string name)
  {
    Transform activeByFullName = (Transform) null;
    foreach (Transform transform in t)
    {
      if (transform.name == name)
      {
        if (transform.gameObject.activeSelf)
        {
          activeByFullName = transform;
          break;
        }
        if (!(bool) (UnityEngine.Object) activeByFullName)
          activeByFullName = transform;
      }
    }
    return activeByFullName;
  }

  public static T FindParentMonoComp<T>(this Transform t) where T : MonoBehaviour
  {
    T component = t.GetComponent<T>();
    if ((bool) (UnityEngine.Object) component)
      return component;
    return !((UnityEngine.Object) t.parent == (UnityEngine.Object) null) ? t.parent.FindParentMonoComp<T>() : default (T);
  }

  public static Transform FindParentByName(this Transform t, string name, bool toLower = false)
  {
    string str = t.name;
    if (toLower)
      str = str.ToLower();
    if (str.Equals(name))
      return t;
    Func<Transform, string, bool, Transform> func = new Func<Transform, string, bool, Transform>(UsuallyExtension.FindParentByName);
    return !((UnityEngine.Object) t.parent == (UnityEngine.Object) null) ? func(t.parent, name, toLower) : (Transform) null;
  }

  public static bool Evaluate(this CompareOperator opera, float curValue, float compareValue)
  {
    bool flag = false;
    switch (opera)
    {
      case CompareOperator.Equals:
        flag = (double) Math.Abs(curValue - compareValue) <= 0.0099999997764825821;
        break;
      case CompareOperator.LessThan:
        flag = (double) curValue < (double) compareValue;
        break;
      case CompareOperator.GreaterThan:
        flag = (double) curValue > (double) compareValue;
        break;
      case CompareOperator.LessThanOrEquals:
        flag = (double) curValue <= (double) compareValue;
        break;
      case CompareOperator.GreaterThanOrEquals:
        flag = (double) curValue >= (double) compareValue;
        break;
    }
    return flag;
  }

  public static string GetUnitConvertDes(this UnitConvert convertEnum, float num, bool isMod)
  {
    num.ToString((IFormatProvider) CultureInfo.InvariantCulture);
    string unitConvertDes;
    switch (convertEnum)
    {
      case UnitConvert.Multiply100Percent:
        unitConvertDes = (isMod ? Math.Round((double) num * 100.0, 2).ToString((IFormatProvider) CultureInfo.InvariantCulture) : (Math.Round((double) num, 2) * 100.0).ToString((IFormatProvider) CultureInfo.InvariantCulture)) + "%";
        break;
      case UnitConvert.Divide1000:
        unitConvertDes = Math.Round((double) num / 1000.0, 2).ToString((IFormatProvider) CultureInfo.InvariantCulture);
        break;
      default:
        unitConvertDes = Math.Round((double) num, 2).ToString((IFormatProvider) CultureInfo.InvariantCulture);
        break;
    }
    return unitConvertDes;
  }

  public static bool ArrayIsOutRange<T>(this T[] array, int index)
  {
    return LinqExtensions.IsNullOrEmpty<T>((IList<T>) array) || index < 0 || index >= array.Length;
  }

  public static void ReleaseLoopItems(this List<LoopItemData> loopItemDatas)
  {
    if (LinqExtensions.IsNullOrEmpty<LoopItemData>((IList<LoopItemData>) loopItemDatas))
      return;
    for (int index = 0; index < loopItemDatas.Count; ++index)
    {
      if (loopItemDatas[index] != null)
        ReferencePool.Release((IReference) loopItemDatas[index]);
    }
    loopItemDatas.Clear();
  }
}

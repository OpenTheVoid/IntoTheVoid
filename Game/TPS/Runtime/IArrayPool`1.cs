// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.IArrayPool`1
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Pathfinding.Util;
using Sirenix.Utilities;
using System.Collections.Generic;

#nullable disable
namespace TPS.RunTime;

public static class IArrayPool<T>
{
  public static T[] GetArrayWithCopy(T[] sourceArray)
  {
    if (LinqExtensions.IsNullOrEmpty<T>((IList<T>) sourceArray))
      return (T[]) null;
    T[] arrayWithCopy = IArrayPool<T>.Get(sourceArray.Length);
    if (arrayWithCopy == null)
      return (T[]) null;
    for (int index = 0; index < sourceArray.Length; ++index)
      arrayWithCopy[index] = sourceArray[index];
    return arrayWithCopy;
  }

  public static T[] GetArrayWithCopy(List<T> sourceArray)
  {
    if (LinqExtensions.IsNullOrEmpty<T>((IList<T>) sourceArray))
      return (T[]) null;
    T[] arrayWithCopy = IArrayPool<T>.Get(sourceArray.Count);
    if (arrayWithCopy == null)
      return (T[]) null;
    for (int index = 0; index < sourceArray.Count; ++index)
      arrayWithCopy[index] = sourceArray[index];
    return arrayWithCopy;
  }

  public static T[] Get(int minimumLength)
  {
    T[] objArray = Pathfinding.Util.ArrayPool<T>.Claim(minimumLength);
    for (int index = 0; index < objArray.Length; ++index)
      objArray[index] = default (T);
    return objArray;
  }

  public static void Release(T[] array)
  {
    if (array == null)
      return;
    for (int index = 0; index < array.Length; ++index)
      array[index] = default (T);
    Pathfinding.Util.ArrayPool<T>.Release(ref array, false);
  }
}

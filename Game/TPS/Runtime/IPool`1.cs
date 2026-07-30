// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.IPool`1
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Pathfinding.Util;
using Sirenix.Utilities;
using System.Collections.Generic;

#nullable disable
namespace TPS.RunTime;

public static class IPool<T>
{
  public static List<T> GetListWithCopy(List<T> sourceArray)
  {
    if (LinqExtensions.IsNullOrEmpty<T>((IList<T>) sourceArray))
      return (List<T>) null;
    List<T> listWithCopy = IPool<T>.Get();
    if (listWithCopy == null)
      return (List<T>) null;
    for (int index = 0; index < sourceArray.Count; ++index)
      listWithCopy.Add(sourceArray[index]);
    return listWithCopy;
  }

  public static List<T> Get() => ListPool<T>.Claim();

  public static List<T> Get(int count) => ListPool<T>.Claim(count);

  public static void Release(List<T> list)
  {
    if (list == null)
      return;
    ListPool<T>.Release(list);
  }
}

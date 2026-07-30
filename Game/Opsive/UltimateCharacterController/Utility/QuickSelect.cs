// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Utility.QuickSelect
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Utility;

public class QuickSelect
{
  public static T SmallestK<T>(T[] array, int arrayCount, int k, IComparer<T> comparer)
  {
    if (k > arrayCount - 1)
      k = arrayCount - 1;
    return QuickSelect.SmallestK<T>(array, 0, arrayCount - 1, k, comparer);
  }

  private static T SmallestK<T>(
    T[] array,
    int startIndex,
    int endIndex,
    int k,
    IComparer<T> comparer)
  {
    if (startIndex == endIndex)
      return array[startIndex];
    int index = QuickSelect.Partition<T>(array, startIndex, endIndex, comparer);
    if (index == k)
      return array[index];
    return index < k ? QuickSelect.SmallestK<T>(array, index + 1, endIndex, k, comparer) : QuickSelect.SmallestK<T>(array, startIndex, index - 1, k, comparer);
  }

  private static int Partition<T>(T[] array, int startIndex, int endIndex, IComparer<T> comparer)
  {
    int firstIndex1 = Random.Range(startIndex, endIndex + 1);
    T y = array[firstIndex1];
    QuickSelect.Swap<T>(array, firstIndex1, endIndex);
    int firstIndex2 = startIndex;
    for (int secondIndex = startIndex; secondIndex < endIndex; ++secondIndex)
    {
      if (comparer.Compare(array[secondIndex], y) < 0)
      {
        QuickSelect.Swap<T>(array, firstIndex2, secondIndex);
        ++firstIndex2;
      }
    }
    QuickSelect.Swap<T>(array, firstIndex2, endIndex);
    return firstIndex2;
  }

  private static void Swap<T>(T[] array, int firstIndex, int secondIndex)
  {
    T obj = array[firstIndex];
    array[firstIndex] = array[secondIndex];
    array[secondIndex] = obj;
  }
}

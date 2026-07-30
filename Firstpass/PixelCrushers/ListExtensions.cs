// Decompiled with JetBrains decompiler
// Type: PixelCrushers.ListExtensions
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace PixelCrushers;

public static class ListExtensions
{
  public static void AddSorted<T>(this List<T> @this, T item) where T : IComparable<T>
  {
    if (@this.Count == 0)
    {
      @this.Add(item);
    }
    else
    {
      T thi = @this[@this.Count - 1];
      if (thi.CompareTo(item) <= 0)
      {
        @this.Add(item);
      }
      else
      {
        thi = @this[0];
        if (thi.CompareTo(item) >= 0)
        {
          @this.Insert(0, item);
        }
        else
        {
          int index = @this.BinarySearch(item);
          if (index < 0)
            index = ~index;
          @this.Insert(index, item);
        }
      }
    }
  }
}

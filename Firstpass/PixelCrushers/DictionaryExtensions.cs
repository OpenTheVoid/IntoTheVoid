// Decompiled with JetBrains decompiler
// Type: PixelCrushers.DictionaryExtensions
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace PixelCrushers;

public static class DictionaryExtensions
{
  public static int RemoveAll<TKey, TValue>(
    this IDictionary<TKey, TValue> dictionary,
    Predicate<TKey> match)
  {
    if (dictionary == null || match == null)
      return 0;
    List<TKey> list = dictionary.Keys.Where<TKey>((Func<TKey, bool>) (k => match(k))).ToList<TKey>();
    if (list.Count > 0)
    {
      foreach (TKey key in list)
        dictionary.Remove(key);
    }
    return list.Count;
  }
}

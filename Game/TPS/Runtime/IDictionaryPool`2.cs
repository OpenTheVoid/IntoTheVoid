// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.IDictionaryPool`2
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine.Pool;

#nullable disable
namespace TPS.RunTime;

public static class IDictionaryPool<TKey, TValue>
{
  public static Dictionary<TKey, TValue> Get()
  {
    return CollectionPool<Dictionary<TKey, TValue>, KeyValuePair<TKey, TValue>>.Get();
  }

  public static void Release(Dictionary<TKey, TValue> dict)
  {
    if (dict == null)
      return;
    dict.Clear();
    CollectionPool<Dictionary<TKey, TValue>, KeyValuePair<TKey, TValue>>.Release(dict);
  }
}

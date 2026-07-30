// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.StringBuilderCache
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Text;

#nullable disable
namespace TPS.RunTime;

public static class StringBuilderCache
{
  [ThreadStatic]
  private static StringBuilder CachedInstance;

  public static StringBuilder Acquire(int capacity = 16 /*0x10*/)
  {
    if (StringBuilderCache.CachedInstance == null || StringBuilderCache.CachedInstance.Capacity < capacity)
      return new StringBuilder(capacity);
    StringBuilder cachedInstance = StringBuilderCache.CachedInstance;
    cachedInstance.Clear();
    return cachedInstance;
  }

  public static string GetStringAndRelease(StringBuilder sb)
  {
    string stringAndRelease = sb.ToString();
    StringBuilderCache.CachedInstance = sb;
    return stringAndRelease;
  }
}

// Decompiled with JetBrains decompiler
// Type: BestHTTP.Caching.HTTPCacheFileLock
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace BestHTTP.Caching;

internal sealed class HTTPCacheFileLock
{
  private static Dictionary<Uri, object> FileLocks = new Dictionary<Uri, object>();
  private static object SyncRoot = new object();

  internal static object Acquire(Uri uri)
  {
    lock (HTTPCacheFileLock.SyncRoot)
    {
      object obj;
      if (!HTTPCacheFileLock.FileLocks.TryGetValue(uri, out obj))
        HTTPCacheFileLock.FileLocks.Add(uri, obj = new object());
      return obj;
    }
  }

  internal static void Remove(Uri uri)
  {
    lock (HTTPCacheFileLock.SyncRoot)
    {
      if (!HTTPCacheFileLock.FileLocks.ContainsKey(uri))
        return;
      HTTPCacheFileLock.FileLocks.Remove(uri);
    }
  }

  internal static void Clear()
  {
    lock (HTTPCacheFileLock.SyncRoot)
      HTTPCacheFileLock.FileLocks.Clear();
  }
}

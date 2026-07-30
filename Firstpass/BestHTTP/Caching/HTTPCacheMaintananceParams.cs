// Decompiled with JetBrains decompiler
// Type: BestHTTP.Caching.HTTPCacheMaintananceParams
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;

#nullable disable
namespace BestHTTP.Caching;

public sealed class HTTPCacheMaintananceParams
{
  public TimeSpan DeleteOlder { get; private set; }

  public ulong MaxCacheSize { get; private set; }

  public HTTPCacheMaintananceParams(TimeSpan deleteOlder, ulong maxCacheSize)
  {
    this.DeleteOlder = deleteOlder;
    this.MaxCacheSize = maxCacheSize;
  }
}

// Decompiled with JetBrains decompiler
// Type: BestHTTP.Caching.UriComparer
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace BestHTTP.Caching;

public sealed class UriComparer : IEqualityComparer<Uri>
{
  public bool Equals(Uri x, Uri y)
  {
    return Uri.Compare(x, y, UriComponents.HttpRequestUrl, UriFormat.SafeUnescaped, StringComparison.Ordinal) == 0;
  }

  public int GetHashCode(Uri uri) => uri.ToString().GetHashCode();
}

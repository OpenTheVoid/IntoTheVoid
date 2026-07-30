// Decompiled with JetBrains decompiler
// Type: BestHTTP.Authentication.DigestStore
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace BestHTTP.Authentication;

internal static class DigestStore
{
  private static Dictionary<string, Digest> Digests = new Dictionary<string, Digest>();
  private static object Locker = new object();
  private static string[] SupportedAlgorithms = new string[2]
  {
    "digest",
    "basic"
  };

  internal static Digest Get(Uri uri)
  {
    lock (DigestStore.Locker)
    {
      Digest digest = (Digest) null;
      return DigestStore.Digests.TryGetValue(uri.Host, out digest) && !digest.IsUriProtected(uri) ? (Digest) null : digest;
    }
  }

  public static Digest GetOrCreate(Uri uri)
  {
    lock (DigestStore.Locker)
    {
      Digest digest = (Digest) null;
      if (!DigestStore.Digests.TryGetValue(uri.Host, out digest))
        DigestStore.Digests.Add(uri.Host, digest = new Digest(uri));
      return digest;
    }
  }

  public static void Remove(Uri uri)
  {
    lock (DigestStore.Locker)
      DigestStore.Digests.Remove(uri.Host);
  }

  public static string FindBest(List<string> authHeaders)
  {
    if (authHeaders == null || authHeaders.Count == 0)
      return string.Empty;
    List<string> stringList = new List<string>(authHeaders.Count);
    for (int index = 0; index < authHeaders.Count; ++index)
      stringList.Add(authHeaders[index].ToLower());
    for (int i = 0; i < DigestStore.SupportedAlgorithms.Length; ++i)
    {
      int index = stringList.FindIndex((Predicate<string>) (header => header.StartsWith(DigestStore.SupportedAlgorithms[i])));
      if (index != -1)
        return authHeaders[index];
    }
    return string.Empty;
  }
}

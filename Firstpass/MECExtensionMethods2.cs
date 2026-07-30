// Decompiled with JetBrains decompiler
// Type: MECExtensionMethods2
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using MEC;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

#nullable disable
public static class MECExtensionMethods2
{
  public static IEnumerator<float> CancelWith(
    this IEnumerator<float> coroutine,
    GameObject gameObject)
  {
    while (Timing.MainThread != Thread.CurrentThread || (bool) (Object) gameObject && gameObject.activeInHierarchy && coroutine.MoveNext())
      yield return coroutine.Current;
  }

  public static IEnumerator<float> CancelWith(
    this IEnumerator<float> coroutine,
    GameObject gameObject1,
    GameObject gameObject2)
  {
    while (Timing.MainThread != Thread.CurrentThread || (bool) (Object) gameObject1 && gameObject1.activeInHierarchy && (bool) (Object) gameObject2 && gameObject2.activeInHierarchy && coroutine.MoveNext())
      yield return coroutine.Current;
  }

  public static IEnumerator<float> CancelWith(
    this IEnumerator<float> coroutine,
    GameObject gameObject1,
    GameObject gameObject2,
    GameObject gameObject3)
  {
    while (Timing.MainThread != Thread.CurrentThread || (bool) (Object) gameObject1 && gameObject1.activeInHierarchy && (bool) (Object) gameObject2 && gameObject2.activeInHierarchy && (bool) (Object) gameObject3 && gameObject3.activeInHierarchy && coroutine.MoveNext())
      yield return coroutine.Current;
  }
}

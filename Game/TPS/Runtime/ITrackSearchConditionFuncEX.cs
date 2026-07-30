// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.ITrackSearchConditionFuncEX
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public static class ITrackSearchConditionFuncEX
{
  public static void SafeSetReferenceID(this ITrackSearchCondition[] list, int uid)
  {
    if (list == null)
      return;
    foreach (ITrackSearchCondition trackSearchCondition in list)
      trackSearchCondition?.SafeSetReferenceID(uid);
  }

  public static ITrackSearchCondition[] Copy(this ITrackSearchCondition[] list)
  {
    if (list == null)
      return (ITrackSearchCondition[]) null;
    ITrackSearchCondition[] trackSearchConditionArray = new ITrackSearchCondition[list.Length];
    for (int index = 0; index < list.Length; ++index)
      trackSearchConditionArray[index] = list[index]?.Copy();
    return trackSearchConditionArray;
  }

  public static void Release(this ITrackSearchCondition[] list)
  {
    if (list == null)
      return;
    foreach (ITrackSearchCondition reference in list)
    {
      if (reference != null)
        ((IReference) reference).Release();
    }
  }

  public static bool CanSearchFallback(
    this ITrackSearchCondition[] list,
    Transform transform,
    Vector3 targetPos)
  {
    return list == null || ((IEnumerable<ITrackSearchCondition>) list).Any<ITrackSearchCondition>((Func<ITrackSearchCondition, bool>) (t => t.CanSearch(transform, targetPos)));
  }
}

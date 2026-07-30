// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.ISelectGameObjectFunc.ITargetObjectFuncEX
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.ISelectGameObjectFunc;

public static class ITargetObjectFuncEX
{
  public static void SafeSetReferenceID(this ITargetObject[] list, int uid)
  {
    if (list == null)
      return;
    foreach (ITargetObject targetObject in list)
      targetObject?.SafeSetReferenceID(uid);
  }

  public static ITargetObject[] Copy(this ITargetObject[] list)
  {
    if (list == null)
      return (ITargetObject[]) null;
    ITargetObject[] targetObjectArray = new ITargetObject[list.Length];
    for (int index = 0; index < list.Length; ++index)
      targetObjectArray[index] = list[index]?.Copy();
    return targetObjectArray;
  }

  public static void Release(this ITargetObject[] list)
  {
    if (list == null)
      return;
    foreach (ITargetObject reference in list)
    {
      if (reference != null)
        ((IReference) reference).Release();
    }
  }

  public static bool TryGetFallbackTarget(
    this ITargetObject[] list,
    EntityUnit entityUnit,
    out Vector3 targetPos)
  {
    targetPos = Vector3.zero;
    if (list == null)
      return false;
    foreach (ITargetObject targetObject in list)
    {
      if (targetObject.TryGetTargetPosition(entityUnit, out targetPos))
        return true;
    }
    return false;
  }
}

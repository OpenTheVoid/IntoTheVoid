// Decompiled with JetBrains decompiler
// Type: CommonMergedBeObjectEx
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public static class CommonMergedBeObjectEx
{
  public static void SafeSetReferenceID(
    this CommonMergedBeGameObject.IBeGameObjectGroup[] BeObjects,
    int uid)
  {
    if (BeObjects == null)
      return;
    foreach (CommonMergedBeGameObject.IBeGameObjectGroup beObject in BeObjects)
      beObject?.SafeSetReferenceID(uid);
  }

  public static CommonMergedBeGameObject.IBeGameObjectGroup[] Copy(
    this CommonMergedBeGameObject.IBeGameObjectGroup[] BeObjects)
  {
    if (BeObjects == null)
      return (CommonMergedBeGameObject.IBeGameObjectGroup[]) null;
    CommonMergedBeGameObject.IBeGameObjectGroup[] beGameObjectGroupArray = new CommonMergedBeGameObject.IBeGameObjectGroup[BeObjects.Length];
    for (int index = 0; index < BeObjects.Length; ++index)
    {
      if (BeObjects[index] != null)
        beGameObjectGroupArray[index] = BeObjects[index]?.Copy();
    }
    return beGameObjectGroupArray;
  }

  public static void Release(
    this CommonMergedBeGameObject.IBeGameObjectGroup[] BeObjects)
  {
    if (BeObjects == null)
      return;
    for (int index = 0; index < BeObjects.Length; ++index)
    {
      if (BeObjects[index] != null)
      {
        CommonMergedBeGameObject.IBeGameObjectGroup beObject = BeObjects[index];
        if (beObject != null)
          ((IReference) beObject).Release();
      }
    }
  }

  public static List<GameObject> ToList(
    this CommonMergedBeGameObject.IBeGameObjectGroup[] BeObjects)
  {
    List<GameObject> list = new List<GameObject>(BeObjects.Length);
    foreach (CommonMergedBeGameObject.IBeGameObjectGroup beObject in BeObjects)
    {
      if (beObject.GetBeGameObject() != null)
        list.AddRange((IEnumerable<GameObject>) beObject.GetBeGameObject());
    }
    return list;
  }
}

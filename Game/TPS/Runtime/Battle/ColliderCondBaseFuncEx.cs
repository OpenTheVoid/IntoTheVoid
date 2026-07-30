// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.ColliderCondBaseFuncEx
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPS.RunTime.Battle;

public static class ColliderCondBaseFuncEx
{
  public static void SafeSetReferenceID(this IColliderCondBase[] list, int uid)
  {
    if (list == null)
      return;
    for (int index = 0; index < list.Length; ++index)
      list[index]?.SafeSetReferenceID(uid);
  }

  public static IColliderCondBase[] Copy(this IColliderCondBase[] list)
  {
    if (list == null)
      return (IColliderCondBase[]) null;
    IColliderCondBase[] colliderCondBaseArray = new IColliderCondBase[list.Length];
    for (int index = 0; index < list.Length; ++index)
      colliderCondBaseArray[index] = list[index]?.Copy();
    return colliderCondBaseArray;
  }

  public static void Release(this IColliderCondBase[] list)
  {
    if (list == null)
      return;
    for (int index = 0; index < list.Length; ++index)
    {
      IColliderCondBase reference = list[index];
      if (reference != null)
        ((IReference) reference).Release();
    }
  }
}

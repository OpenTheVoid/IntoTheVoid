// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.ITargetFuncEX
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPS.RunTime;

public static class ITargetFuncEX
{
  public static void SafeSetReferenceID(this ITarget[] list, int uid)
  {
    if (list == null)
      return;
    for (int index = 0; index < list.Length; ++index)
      list[index]?.SafeSetReferenceID(uid);
  }

  public static ITarget[] Copy(this ITarget[] list)
  {
    if (list == null)
      return (ITarget[]) null;
    ITarget[] targetArray = new ITarget[list.Length];
    for (int index = 0; index < list.Length; ++index)
      targetArray[index] = list[index]?.Copy();
    return targetArray;
  }

  public static void Release(this ITarget[] list)
  {
    if (list == null)
      return;
    for (int index = 0; index < list.Length; ++index)
    {
      ITarget reference = list[index];
      if (reference != null)
        ((IReference) reference).Release();
    }
  }
}

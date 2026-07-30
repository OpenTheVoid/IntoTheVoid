// Decompiled with JetBrains decompiler
// Type: WindowDataFuncEx
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public static class WindowDataFuncEx
{
  public static void SafeSetReferenceID(this IOpenWindowData[] list, int uid)
  {
    if (list == null)
      return;
    for (int index = 0; index < list.Length; ++index)
      list[index]?.SafeSetReferenceID(uid);
  }

  public static IOpenWindowData[] Copy(this IOpenWindowData[] list)
  {
    if (list == null)
      return (IOpenWindowData[]) null;
    IOpenWindowData[] openWindowDataArray = new IOpenWindowData[list.Length];
    for (int index = 0; index < list.Length; ++index)
      openWindowDataArray[index] = list[index]?.Copy();
    return openWindowDataArray;
  }

  public static void Release(this IOpenWindowData[] list)
  {
    if (list == null)
      return;
    for (int index = 0; index < list.Length; ++index)
    {
      IOpenWindowData reference = list[index];
      if (reference != null)
        ((IReference) reference).Release();
    }
  }
}

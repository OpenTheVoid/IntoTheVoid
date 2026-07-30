// Decompiled with JetBrains decompiler
// Type: GiveDmgUtilFilterFuncEx
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public static class GiveDmgUtilFilterFuncEx
{
  public static void SafeSetReferenceID(this IGiveUtilFilter[] list, int uid)
  {
    if (list == null)
      return;
    for (int index = 0; index < list.Length; ++index)
      list[index]?.SafeSetReferenceID(uid);
  }

  public static IGiveUtilFilter[] Copy(this IGiveUtilFilter[] list)
  {
    if (list == null)
      return (IGiveUtilFilter[]) null;
    IGiveUtilFilter[] giveUtilFilterArray = new IGiveUtilFilter[list.Length];
    for (int index = 0; index < list.Length; ++index)
      giveUtilFilterArray[index] = list[index]?.Copy();
    return giveUtilFilterArray;
  }

  public static void Release(this IGiveUtilFilter[] list)
  {
    if (list == null)
      return;
    for (int index = 0; index < list.Length; ++index)
    {
      IGiveUtilFilter reference = list[index];
      if (reference != null)
        ((IReference) reference).Release();
    }
  }

  public static bool BeFilter(this IGiveUtilFilter[] list, BeUnit beUnit)
  {
    foreach (IGiveUtilFilter giveUtilFilter in list)
    {
      if ((giveUtilFilter != null ? (giveUtilFilter.IsFilterUnit(beUnit) ? 1 : 0) : 0) != 0)
        return true;
    }
    return false;
  }
}

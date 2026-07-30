// Decompiled with JetBrains decompiler
// Type: CoverageFuncEX
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public static class CoverageFuncEX
{
  public static void SafeSetReferenceID(this CoverageGroup[] Group, int uid)
  {
    if (Group == null)
      return;
    for (int index = 0; index < Group.Length; ++index)
      Group[index]?.SafeSetReferenceID(uid);
  }

  public static CoverageGroup[] Copy(this CoverageGroup[] Group)
  {
    if (Group == null)
      return (CoverageGroup[]) null;
    CoverageGroup[] coverageGroupArray = new CoverageGroup[Group.Length];
    for (int index = 0; index < Group.Length; ++index)
      coverageGroupArray[index] = Group[index]?.Copy();
    return coverageGroupArray;
  }

  public static void Clear(this CoverageGroup[] Group)
  {
    if (Group == null)
      return;
    for (int index = 0; index < Group.Length; ++index)
    {
      CoverageGroup reference = Group[index];
      if (reference != null)
        ((IReference) reference).Release();
    }
  }
}

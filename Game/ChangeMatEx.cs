// Decompiled with JetBrains decompiler
// Type: ChangeMatEx
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public static class ChangeMatEx
{
  public static void SafeSetReferenceID(
    this CommonChangeRimLightingComponent.IChangeMat[] self,
    int uid)
  {
    foreach (CommonChangeRimLightingComponent.IChangeMat changeMat in self)
      changeMat?.SafeSetReferenceID(uid);
  }

  public static CommonChangeRimLightingComponent.IChangeMat[] Copy(
    this CommonChangeRimLightingComponent.IChangeMat[] self)
  {
    if (self == null)
      return (CommonChangeRimLightingComponent.IChangeMat[]) null;
    CommonChangeRimLightingComponent.IChangeMat[] changeMatArray = new CommonChangeRimLightingComponent.IChangeMat[self.Length];
    for (int index = 0; index < self.Length; ++index)
      changeMatArray[index] = self[index]?.Copy();
    return changeMatArray;
  }

  public static void Release(
    this CommonChangeRimLightingComponent.IChangeMat[] self)
  {
    foreach (CommonChangeRimLightingComponent.IChangeMat reference in self)
    {
      if (reference != null)
        ((IReference) reference).Release();
    }
  }
}

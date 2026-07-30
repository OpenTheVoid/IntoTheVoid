// Decompiled with JetBrains decompiler
// Type: CommonGetDirComponentGetDirEx
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public static class CommonGetDirComponentGetDirEx
{
  public static void SafeSetReferenceID(this CommonGetDirComponent.IGetDir[] self, int uid)
  {
    if (self == null)
      return;
    foreach (CommonGetDirComponent.IGetDir getDir in self)
      getDir?.SafeSetReferenceID(uid);
  }

  public static CommonGetDirComponent.IGetDir[] Copy(this CommonGetDirComponent.IGetDir[] self)
  {
    if (self == null)
      return (CommonGetDirComponent.IGetDir[]) null;
    CommonGetDirComponent.IGetDir[] getDirArray = IArrayPool<CommonGetDirComponent.IGetDir>.Get(self.Length);
    for (int index = 0; index < self.Length; ++index)
      getDirArray[index] = self[index]?.Copy();
    return getDirArray;
  }

  public static void Release(this CommonGetDirComponent.IGetDir[] self)
  {
    if (self == null)
      return;
    foreach (CommonGetDirComponent.IGetDir reference in self)
    {
      if (reference != null)
        ((IReference) reference).Release();
    }
    IArrayPool<CommonGetDirComponent.IGetDir>.Release(self);
  }
}

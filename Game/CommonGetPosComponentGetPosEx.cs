// Decompiled with JetBrains decompiler
// Type: CommonGetPosComponentGetPosEx
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public static class CommonGetPosComponentGetPosEx
{
  public static void SafeSetReferenceID(this CommonGetPosComponent.IGetPos[] self, int uid)
  {
    if (self == null)
      return;
    foreach (CommonGetPosComponent.IGetPos getPos in self)
      getPos?.SafeSetReferenceID(uid);
  }

  public static CommonGetPosComponent.IGetPos[] Copy(this CommonGetPosComponent.IGetPos[] self)
  {
    if (self == null)
      return (CommonGetPosComponent.IGetPos[]) null;
    CommonGetPosComponent.IGetPos[] getPosArray = new CommonGetPosComponent.IGetPos[self.Length];
    for (int index = 0; index < self.Length; ++index)
      getPosArray[index] = self[index]?.Copy();
    return getPosArray;
  }

  public static void Release(this CommonGetPosComponent.IGetPos[] self)
  {
    if (self == null)
      return;
    foreach (CommonGetPosComponent.IGetPos reference in self)
    {
      if (reference != null)
        ((IReference) reference).Release();
    }
  }
}

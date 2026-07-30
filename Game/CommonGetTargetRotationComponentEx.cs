// Decompiled with JetBrains decompiler
// Type: CommonGetTargetRotationComponentEx
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public static class CommonGetTargetRotationComponentEx
{
  public static void SafeSetReferenceID(
    this CommonGetTargetRotationComponent.IGetRotation[] self,
    int uid)
  {
    if (self == null)
      return;
    foreach (CommonGetTargetRotationComponent.IGetRotation getRotation in self)
      getRotation?.SafeSetReferenceID(uid);
  }

  public static CommonGetTargetRotationComponent.IGetRotation[] Copy(
    this CommonGetTargetRotationComponent.IGetRotation[] self)
  {
    if (self == null)
      return (CommonGetTargetRotationComponent.IGetRotation[]) null;
    CommonGetTargetRotationComponent.IGetRotation[] getRotationArray = new CommonGetTargetRotationComponent.IGetRotation[self.Length];
    for (int index = 0; index < self.Length; ++index)
      getRotationArray[index] = self[index]?.Copy();
    return getRotationArray;
  }

  public static void Release(
    this CommonGetTargetRotationComponent.IGetRotation[] self)
  {
    if (self == null)
      return;
    foreach (CommonGetTargetRotationComponent.IGetRotation reference in self)
    {
      if (reference != null)
        ((IReference) reference).Release();
    }
  }
}

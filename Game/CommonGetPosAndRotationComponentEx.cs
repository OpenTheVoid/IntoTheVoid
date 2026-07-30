// Decompiled with JetBrains decompiler
// Type: CommonGetPosAndRotationComponentEx
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Pool;
using TPS.RunTime;

#nullable disable
public static class CommonGetPosAndRotationComponentEx
{
  public static void SafeSetReferenceID(
    this CommonGetPosAndRotationComponent.IGetPosAndRotation[] self,
    int uid)
  {
    if (self == null)
      return;
    foreach (CommonGetPosAndRotationComponent.IGetPosAndRotation getPosAndRotation in self)
      getPosAndRotation?.SafeSetReferenceID(uid);
  }

  public static CommonGetPosAndRotationComponent.IGetPosAndRotation[] Copy(
    this CommonGetPosAndRotationComponent.IGetPosAndRotation[] self)
  {
    if (self == null)
      return (CommonGetPosAndRotationComponent.IGetPosAndRotation[]) null;
    CommonGetPosAndRotationComponent.IGetPosAndRotation[] getPosAndRotationArray = GameFramework.Pool.ArrayPool<CommonGetPosAndRotationComponent.IGetPosAndRotation>.Shared.Rent(self.Length);
    for (int index = 0; index < self.Length; ++index)
      getPosAndRotationArray[index] = self[index]?.Copy();
    return getPosAndRotationArray;
  }

  public static void Release(
    this CommonGetPosAndRotationComponent.IGetPosAndRotation[] self)
  {
    if (self == null)
      return;
    foreach (CommonGetPosAndRotationComponent.IGetPosAndRotation reference in self)
    {
      if (reference != null)
        ((IReference) reference).Release();
    }
    GameFramework.Pool.ArrayPool<CommonGetPosAndRotationComponent.IGetPosAndRotation>.Shared.Return(self, true);
  }
}

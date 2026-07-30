// Decompiled with JetBrains decompiler
// Type: SharedPFloatEx
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Pool;
using TPS.RunTime;

#nullable disable
public static class SharedPFloatEx
{
  public static void SafeSetReferenceID(this SharedPFloat[] self, int uid)
  {
    if (self == null)
      return;
    foreach (SharedPFloat sharedPfloat in self)
      sharedPfloat?.SafeSetReferenceID(uid);
  }

  public static SharedPFloat[] Copy(this SharedPFloat[] self)
  {
    if (self == null)
      return (SharedPFloat[]) null;
    SharedPFloat[] sharedPfloatArray = GameFramework.Pool.ArrayPool<SharedPFloat>.Shared.Rent(self.Length);
    for (int index = 0; index < self.Length; ++index)
      sharedPfloatArray[index] = self[index]?.Copy();
    return sharedPfloatArray;
  }

  public static void Release(this SharedPFloat[] self)
  {
    if (self == null)
      return;
    foreach (SharedPFloat reference in self)
    {
      if (reference != null)
        ((IReference) reference).Release();
    }
    GameFramework.Pool.ArrayPool<SharedPFloat>.Shared.Return(self, true);
  }
}

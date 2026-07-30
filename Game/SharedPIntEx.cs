// Decompiled with JetBrains decompiler
// Type: SharedPIntEx
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Pool;
using Sirenix.Utilities;
using System.Collections.Generic;
using TPS.RunTime;

#nullable disable
public static class SharedPIntEx
{
  public static void SafeSetReferenceID(this SharedPInt[] self, int uid)
  {
    if (self == null)
      return;
    foreach (SharedPInt sharedPint in self)
      sharedPint?.SafeSetReferenceID(uid);
  }

  public static SharedPInt[] Copy(this SharedPInt[] self)
  {
    if (self == null)
      return (SharedPInt[]) null;
    SharedPInt[] sharedPintArray = GameFramework.Pool.ArrayPool<SharedPInt>.Shared.Rent(self.Length);
    for (int index = 0; index < self.Length; ++index)
      sharedPintArray[index] = self[index]?.Copy();
    return sharedPintArray;
  }

  public static void Release(this SharedPInt[] self)
  {
    if (self == null)
      return;
    foreach (SharedPInt reference in self)
    {
      if (reference != null)
        ((IReference) reference).Release();
    }
    GameFramework.Pool.ArrayPool<SharedPInt>.Shared.Return(self, true);
  }

  public static void Copy2Array(this SharedPInt[] self, int[] newArray)
  {
    if (self == null || LinqExtensions.IsNullOrEmpty<int>((IList<int>) newArray))
      return;
    for (int index = 0; index < self.Length && newArray.Length > index; ++index)
    {
      SharedPInt sharedPint = self[index];
      if (sharedPint != null)
        newArray[index] = sharedPint.Value;
    }
  }
}

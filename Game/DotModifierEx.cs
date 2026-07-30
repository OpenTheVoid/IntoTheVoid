// Decompiled with JetBrains decompiler
// Type: DotModifierEx
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public static class DotModifierEx
{
  public static void SafeSetReferenceID(this IDotModifier[] self, int UID)
  {
    if (self == null)
      return;
    for (int index = 0; index < self.Length; ++index)
      self[index].SafeSetReferenceID(UID);
  }

  public static IDotModifier[] Copy(this IDotModifier[] self)
  {
    if (self == null)
      return (IDotModifier[]) null;
    IDotModifier[] dotModifierArray = new IDotModifier[self.Length];
    for (int index = 0; index < self.Length; ++index)
      dotModifierArray[index] = self[index].Copy();
    return dotModifierArray;
  }

  public static void Release(this IDotModifier[] self)
  {
    if (self == null)
      return;
    for (int index = 0; index < self.Length; ++index)
    {
      IDotModifier reference = self[index];
      if (reference != null)
        ((IReference) reference).Release();
    }
  }
}

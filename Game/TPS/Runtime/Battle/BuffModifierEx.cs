// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.BuffModifierEx
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPS.RunTime.Battle;

public static class BuffModifierEx
{
  public static void SafeSetReferenceID(this BuffModifier[] self, int UID)
  {
    if (self == null)
      return;
    for (int index = 0; index < self.Length; ++index)
      self[index].OnAwake(UID);
  }

  public static BuffModifier[] Copy(this BuffModifier[] self)
  {
    if (self == null)
      return (BuffModifier[]) null;
    BuffModifier[] buffModifierArray = new BuffModifier[self.Length];
    for (int index = 0; index < self.Length; ++index)
      buffModifierArray[index] = self[index].Copy();
    return buffModifierArray;
  }

  public static void Release(this BuffModifier[] self)
  {
    if (self == null)
      return;
    for (int index = 0; index < self.Length; ++index)
    {
      BuffModifier reference = self[index];
      if (reference != null)
        ((IReference) reference).Release();
    }
  }
}

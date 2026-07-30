// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.EffectChildEx
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPS.RunTime.Battle;

public static class EffectChildEx
{
  public static void SafeSetReferenceID(this EffectChild[] self, int UID)
  {
    if (self == null)
      return;
    for (int index = 0; index < self.Length; ++index)
      self[index].SafeSetReferenceID(UID);
  }

  public static EffectChild[] Copy(this EffectChild[] self)
  {
    if (self == null)
      return (EffectChild[]) null;
    EffectChild[] effectChildArray = new EffectChild[self.Length];
    for (int index = 0; index < self.Length; ++index)
      effectChildArray[index] = self[index].Copy();
    return effectChildArray;
  }

  public static void Release(this EffectChild[] self)
  {
    if (self == null)
      return;
    for (int index = 0; index < self.Length; ++index)
    {
      EffectChild reference = self[index];
      if (reference != null)
        ((IReference) reference).Release();
    }
  }

  public static void SafeSetReferenceID(this EffectChildData[] self, int UID)
  {
    if (self == null)
      return;
    for (int index = 0; index < self.Length; ++index)
      self[index].SafeSetReferenceID(UID);
  }

  public static EffectChildData[] Copy(this EffectChildData[] self)
  {
    if (self == null)
      return (EffectChildData[]) null;
    EffectChildData[] effectChildDataArray = new EffectChildData[self.Length];
    for (int index = 0; index < self.Length; ++index)
      effectChildDataArray[index] = self[index].Copy();
    return effectChildDataArray;
  }

  public static void Release(this EffectChildData[] self)
  {
    if (self == null)
      return;
    for (int index = 0; index < self.Length; ++index)
    {
      EffectChildData reference = self[index];
      if (reference != null)
        ((IReference) reference).Release();
    }
  }
}

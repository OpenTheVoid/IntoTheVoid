// Decompiled with JetBrains decompiler
// Type: BuffTierShowEx
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public static class BuffTierShowEx
{
  public static void SafeSetReferenceID(this BuffTierShowComponent.Tier[] self, int UID)
  {
    if (self == null)
      return;
    for (int index = 0; index < self.Length; ++index)
      self[index].OnAwake(UID);
  }

  public static BuffTierShowComponent.Tier[] Copy(this BuffTierShowComponent.Tier[] self)
  {
    if (self == null)
      return (BuffTierShowComponent.Tier[]) null;
    BuffTierShowComponent.Tier[] tierArray = new BuffTierShowComponent.Tier[self.Length];
    for (int index = 0; index < self.Length; ++index)
      tierArray[index] = self[index].Copy();
    return tierArray;
  }

  public static void Release(this BuffTierShowComponent.Tier[] self)
  {
    if (self == null)
      return;
    for (int index = 0; index < self.Length; ++index)
    {
      BuffTierShowComponent.Tier reference = self[index];
      if (reference != null)
        ((IReference) reference).Release();
    }
  }
}

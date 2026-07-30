// Decompiled with JetBrains decompiler
// Type: ModifyOtherBuffEx
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public static class ModifyOtherBuffEx
{
  public static void SafeSetReferenceID(
    this ModifyOtherBuffComponent.IModifyOtherBuff[] self,
    int uid)
  {
    foreach (ModifyOtherBuffComponent.IModifyOtherBuff modifyOtherBuff in self)
      modifyOtherBuff?.SafeSetReferenceID(uid);
  }

  public static ModifyOtherBuffComponent.IModifyOtherBuff[] Copy(
    this ModifyOtherBuffComponent.IModifyOtherBuff[] self)
  {
    if (self == null)
      return (ModifyOtherBuffComponent.IModifyOtherBuff[]) null;
    ModifyOtherBuffComponent.IModifyOtherBuff[] modifyOtherBuffArray = new ModifyOtherBuffComponent.IModifyOtherBuff[self.Length];
    for (int index = 0; index < self.Length; ++index)
      modifyOtherBuffArray[index] = self[index]?.Copy();
    return modifyOtherBuffArray;
  }

  public static void Release(
    this ModifyOtherBuffComponent.IModifyOtherBuff[] self)
  {
    foreach (ModifyOtherBuffComponent.IModifyOtherBuff reference in self)
    {
      if (reference != null)
        ((IReference) reference).Release();
    }
  }
}

// Decompiled with JetBrains decompiler
// Type: MaterialInfoEx
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public static class MaterialInfoEx
{
  public static void SafeSetReferenceID(
    this SetMaterialParamByCampComponent.MaterialInfo[] self,
    int UID)
  {
    if (self == null)
      return;
    for (int index = 0; index < self.Length; ++index)
      self[index].OnAwake(UID);
  }

  public static SetMaterialParamByCampComponent.MaterialInfo[] Copy(
    this SetMaterialParamByCampComponent.MaterialInfo[] self)
  {
    if (self == null)
      return (SetMaterialParamByCampComponent.MaterialInfo[]) null;
    SetMaterialParamByCampComponent.MaterialInfo[] materialInfoArray = new SetMaterialParamByCampComponent.MaterialInfo[self.Length];
    for (int index = 0; index < self.Length; ++index)
      materialInfoArray[index] = self[index].Copy();
    return materialInfoArray;
  }

  public static void Release(
    this SetMaterialParamByCampComponent.MaterialInfo[] self)
  {
    if (self == null)
      return;
    for (int index = 0; index < self.Length; ++index)
    {
      SetMaterialParamByCampComponent.MaterialInfo reference = self[index];
      if (reference != null)
        ((IReference) reference).Release();
    }
  }
}

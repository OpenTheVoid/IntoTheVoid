// Decompiled with JetBrains decompiler
// Type: EffectChangeMeshDataEx
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public static class EffectChangeMeshDataEx
{
  public static void SafeSetReferenceID(
    this CommonChangeEffectMeshComponent.IEffectChangeMesh[] self,
    int uid)
  {
    if (self == null)
      return;
    foreach (CommonChangeEffectMeshComponent.IEffectChangeMesh effectChangeMesh in self)
      effectChangeMesh?.SafeSetReferenceID(uid);
  }

  public static CommonChangeEffectMeshComponent.IEffectChangeMesh[] Copy(
    this CommonChangeEffectMeshComponent.IEffectChangeMesh[] self)
  {
    if (self == null)
      return (CommonChangeEffectMeshComponent.IEffectChangeMesh[]) null;
    CommonChangeEffectMeshComponent.IEffectChangeMesh[] effectChangeMeshArray = new CommonChangeEffectMeshComponent.IEffectChangeMesh[self.Length];
    for (int index = 0; index < self.Length; ++index)
      effectChangeMeshArray[index] = self[index]?.Copy();
    return effectChangeMeshArray;
  }

  public static void Release(
    this CommonChangeEffectMeshComponent.IEffectChangeMesh[] self)
  {
    if (self == null)
      return;
    foreach (CommonChangeEffectMeshComponent.IEffectChangeMesh reference in self)
    {
      if (reference != null)
        ((IReference) reference).Release();
    }
  }
}

// Decompiled with JetBrains decompiler
// Type: CreateEntityAfterCreateEntityCreateWaveEx
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
public static class CreateEntityAfterCreateEntityCreateWaveEx
{
  public static void SafeSetReferenceID(
    this CreateEntityAfterCreateEntity.CreateWave[] self,
    int uid)
  {
    if (self == null || self.Length == 0)
      return;
    foreach (CreateEntityAfterCreateEntity.CreateWave createWave in self)
      createWave?.SafeSetReferenceID(uid);
  }

  public static CreateEntityAfterCreateEntity.CreateWave[] Copy(
    this CreateEntityAfterCreateEntity.CreateWave[] self)
  {
    if (self == null)
      return (CreateEntityAfterCreateEntity.CreateWave[]) null;
    CreateEntityAfterCreateEntity.CreateWave[] createWaveArray = new CreateEntityAfterCreateEntity.CreateWave[self.Length];
    for (int index = 0; index < self.Length; ++index)
      createWaveArray[index] = self[index]?.Copy();
    return createWaveArray;
  }

  public static void Release(
    this CreateEntityAfterCreateEntity.CreateWave[] self)
  {
    if (self == null || self.Length == 0)
      return;
    foreach (CreateEntityAfterCreateEntity.CreateWave createWave in self)
      createWave?.Release();
  }
}

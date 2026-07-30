// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.RoomWaveConfigComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPS.RunTime.Battle;

public static class RoomWaveConfigComponent
{
  public static void SafeSetReferenceID(this WaveConfig[] self, int uid)
  {
    if (self == null)
      return;
    foreach (WaveConfig waveConfig in self)
      waveConfig?.SafeSetReferenceID(uid);
  }

  public static WaveConfig[] Copy(this WaveConfig[] self)
  {
    if (self == null)
      return (WaveConfig[]) null;
    WaveConfig[] waveConfigArray = new WaveConfig[self.Length];
    for (int index = 0; index < self.Length; ++index)
      waveConfigArray[index] = self[index]?.Copy();
    return waveConfigArray;
  }

  public static void Release(this WaveConfig[] self)
  {
    if (self == null)
      return;
    foreach (WaveConfig reference in self)
    {
      if (reference != null)
        ((IReference) reference).Release();
    }
  }
}

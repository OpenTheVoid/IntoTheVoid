// Decompiled with JetBrains decompiler
// Type: RoomEmyWaveFungusComponent_fungusConfig
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;

#nullable disable
public static class RoomEmyWaveFungusComponent_fungusConfig
{
  public static void SafeSetReferenceID(
    this RoomEmyWaveFungusComponent.WaveFungusConfig[] self,
    int uid)
  {
    if (self == null)
      return;
    foreach (RoomEmyWaveFungusComponent.WaveFungusConfig waveFungusConfig in self)
      waveFungusConfig?.SafeSetReferenceID(uid);
  }

  public static RoomEmyWaveFungusComponent.WaveFungusConfig[] Copy(
    this RoomEmyWaveFungusComponent.WaveFungusConfig[] self)
  {
    if (self == null)
      return (RoomEmyWaveFungusComponent.WaveFungusConfig[]) null;
    RoomEmyWaveFungusComponent.WaveFungusConfig[] waveFungusConfigArray = new RoomEmyWaveFungusComponent.WaveFungusConfig[self.Length];
    for (int index = 0; index < self.Length; ++index)
      waveFungusConfigArray[index] = self[index]?.Copy();
    return waveFungusConfigArray;
  }

  public static void Release(
    this RoomEmyWaveFungusComponent.WaveFungusConfig[] self)
  {
    if (self == null)
      return;
    foreach (RoomEmyWaveFungusComponent.WaveFungusConfig reference in self)
    {
      if (reference != null)
        ((IReference) reference).Release();
    }
  }
}

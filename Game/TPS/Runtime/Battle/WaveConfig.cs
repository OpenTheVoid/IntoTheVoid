// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.WaveConfig
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.Spawner;

#nullable disable
namespace TPS.RunTime.Battle;

public class WaveConfig : IReference
{
  public SharedPInt wave;
  public SharedPInt spawnerIndex;
  public WaveEvent waveEvent;

  public void SafeSetReferenceID(int uid)
  {
    this.wave?.SafeSetReferenceID(uid);
    this.spawnerIndex?.SafeSetReferenceID(uid);
  }

  public WaveConfig Copy()
  {
    return new WaveConfig()
    {
      wave = this.wave?.Copy(),
      spawnerIndex = this.spawnerIndex?.Copy(),
      waveEvent = this.waveEvent
    };
  }

  public void Clear()
  {
    SharedPInt wave = this.wave;
    if (wave != null)
      ((IReference) wave).Release();
    SharedPInt spawnerIndex = this.spawnerIndex;
    if (spawnerIndex == null)
      return;
    ((IReference) spawnerIndex).Release();
  }
}

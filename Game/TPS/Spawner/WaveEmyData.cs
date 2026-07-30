// Decompiled with JetBrains decompiler
// Type: TPS.Spawner.WaveEmyData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPSData;

#nullable disable
namespace TPS.Spawner;

public class WaveEmyData
{
  public int[] waves { get; private set; }

  public int[] counts { get; private set; }

  public EnemyArea[] areaNames { get; private set; }

  public int[] emyLvs { get; private set; }

  public WaveEmyData(int[] _waves, int[] _counts, EnemyArea[] _areaNames, int[] _emyLvs)
  {
    this.waves = _waves;
    this.counts = _counts;
    this.areaNames = _areaNames;
    this.emyLvs = _emyLvs;
  }

  public void ResetEmyLvs(int[] lvs) => this.emyLvs = lvs;
}

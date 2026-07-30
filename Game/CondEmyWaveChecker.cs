// Decompiled with JetBrains decompiler
// Type: CondEmyWaveChecker
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPS.RunTime.GameEvent;
using TPS.RunTime.Map;
using TPS.Spawner;

#nullable disable
public class CondEmyWaveChecker : ConditionBase
{
  public CompareOperator compareType;
  public SharedPInt targetWave;

  public override bool OnCondition()
  {
    if (this.targetWave == null)
      return false;
    IEnemySpawner emySpawner = Singleton<MapManager>.instance.activeRoom?.emySpawner;
    return emySpawner != null && this.compareType.Evaluate((float) emySpawner.hadWave, (float) this.targetWave.Value);
  }

  public override IConditionComponent Copy()
  {
    CondEmyWaveChecker condEmyWaveChecker = ReferencePool.Acquire<CondEmyWaveChecker>();
    condEmyWaveChecker.targetWave = this.targetWave?.Copy();
    condEmyWaveChecker.compareType = this.compareType;
    return (IConditionComponent) condEmyWaveChecker;
  }
}

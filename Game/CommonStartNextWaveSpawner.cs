// Decompiled with JetBrains decompiler
// Type: CommonStartNextWaveSpawner
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using TPS.RunTime;
using TPSData;

#nullable disable
public class CommonStartNextWaveSpawner : CommonComponentBase
{
  public SpawnerIncident spawnerIncident;

  public override void OnAwake(int uid)
  {
  }

  public override IComponent Copy()
  {
    CommonStartNextWaveSpawner startNextWaveSpawner = ReferencePool.Acquire<CommonStartNextWaveSpawner>();
    startNextWaveSpawner.spawnerIncident = this.spawnerIncident;
    return (IComponent) startNextWaveSpawner;
  }

  public override void Clear()
  {
  }

  public override bool OnEnter()
  {
    if (this.spawnerIncident < SpawnerIncident.MaxCount && this.spawnerIncident > SpawnerIncident.Null)
      Opsive.Shared.Events.EventHandler.ExecuteEvent<SpawnerIncident>("SpawnerStartNextWave", this.spawnerIncident);
    return true;
  }

  public override bool OnExit() => true;
}

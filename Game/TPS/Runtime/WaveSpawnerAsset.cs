// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.WaveSpawnerAsset
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

[Serializable]
public struct WaveSpawnerAsset
{
  public int WaveIndex;
  public SpawnerIncident[] IncidentJudge;
  public float TimeInverval;
  public float CountInterval;
  public float SpawnerInternal;
  public float StartDelay;
  public AppearType AppearType;
  public int AppearTimeLineIndex;
  public EnemySpawnAsset[] EnemySpawnAssets;
  public WaveEmyType WaveEmyType;
  public WaveContIntervalEvent[] WaveCountIntervalEvents;
  public WaveContIntervalEvent[] WaveEndEvents;
  public int tdSeekRootGroupUID;

  public bool ExistAppear
  {
    get => this.AppearType == AppearType.Airdrop && this.EnemySpawnAssets.Length != 0;
  }

  public Vector3 AppearTargetPos => this.EnemySpawnAssets[0].position;
}

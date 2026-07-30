// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.InteractionWaveSpawnerAsset
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;

#nullable disable
namespace TPS.RunTime;

[Serializable]
public struct InteractionWaveSpawnerAsset
{
  public SpawnerIncident[] IncidentJudge;
  public InteractionSpawnAsset[] InteractionSpawnAssets;
  public bool Repeatable;
  public bool RandomSpawnClick;
  public int RandomSpawnNum;
}

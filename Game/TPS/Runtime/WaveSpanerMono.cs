// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.WaveSpanerMono
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.OdinInspector;
using TPSData;
using UnityEngine;
using UnityEngine.Serialization;

#nullable disable
namespace TPS.RunTime;

public class WaveSpanerMono : SerializedMonoBehaviour
{
  public int WaveIndex;
  public SpawnerIncident[] IncidentJudge;
  public float TimeInverval;
  public float CountInterval;
  [FormerlySerializedAs("SpawnInternal")]
  [FormerlySerializedAs("SpawnerInternal")]
  public float SpawnInterval;
  public float StartDelay;
  [Header("演出类型")]
  public AppearType AppearType;
  [Header("演出TimeLine索引")]
  public int AppearTimelineIndex;
  public WaveEmyType WaveEmyType;
  [Header("塔防模式对应的路径ID")]
  public int tdSeekRootGroupUID;
  [Header("ContInterval Interval配置")]
  [SerializeField]
  public WaveContIntervalEvent[] WaveCountIntervalEvents;
  [Header("Wave End Event 配置")]
  [SerializeField]
  public WaveContIntervalEvent[] WaveEndEvents;

  public bool IsDefault()
  {
    return this.WaveIndex == 0 && this.IncidentJudge == null && (double) this.TimeInverval == 0.0 && (double) this.CountInterval == 0.0 && (double) this.SpawnInterval == 0.0 && (double) this.StartDelay == 0.0;
  }

  public void SetName() => ((Component) this).gameObject.name = $"Wave{this.WaveIndex}";
}

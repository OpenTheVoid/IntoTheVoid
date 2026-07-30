// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.CondRoomWaveCheck
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Sirenix.Utilities;
using System.Collections.Generic;
using TPS.RunTime.Map;
using TPSData;

#nullable disable
namespace TPS.RunTime.Battle;

public class CondRoomWaveCheck : ConditionBase
{
  public WaveConfig[] waveConfig;
  private List<int> hadWaveFungus;

  public override void OnAwake(int uid)
  {
    WaveConfig[] waveConfig = this.waveConfig;
    if (waveConfig == null)
      return;
    waveConfig.SafeSetReferenceID(uid);
  }

  public override IConditionComponent Copy()
  {
    CondRoomWaveCheck condRoomWaveCheck = ReferencePool.Acquire<CondRoomWaveCheck>();
    WaveConfig[] waveConfig = this.waveConfig;
    condRoomWaveCheck.waveConfig = waveConfig != null ? waveConfig.Copy() : (WaveConfig[]) null;
    return (IConditionComponent) condRoomWaveCheck;
  }

  public override void Clear()
  {
    this.hadWaveFungus?.Clear();
    WaveConfig[] waveConfig = this.waveConfig;
    if (waveConfig == null)
      return;
    waveConfig.Release();
  }

  public override bool OnCondition()
  {
    if (LinqExtensions.IsNullOrEmpty<WaveConfig>((IList<WaveConfig>) this.waveConfig))
    {
      LogManager.LogError($"CondRoomWaveCheck缺少配置 {typeof (RoomEmyWaveFungusComponent)}");
      return false;
    }
    RoomSht roomSht = Singleton<MapManager>.instance.activeRoom?.roomSht;
    if (roomSht == null || roomSht.EnemySpawner.IntArrayIsEmpty())
    {
      LogManager.LogError($"@正康 ID={roomSht?.ID}的EnemySpawner配置有问题");
      return false;
    }
    LevelSht levelSht = Singleton<LevelManager>.instance.levelSht;
    if (this.hadWaveFungus == null)
      this.hadWaveFungus = new List<int>();
    EventParams.OnRoomWaveChange onRoomWaveChange;
    if (!this.entity.beUnit.TryGetSubEventArg<EventParams.OnRoomWaveChange>(EntitySubTriggerEventType.OnRoomEmyWaveChange, out onRoomWaveChange))
      return false;
    int num = -1;
    for (int index = 0; index < this.waveConfig.Length; ++index)
    {
      WaveConfig waveConfig = this.waveConfig[index];
      if (waveConfig.spawnerIndex == null || waveConfig.wave == null)
        LogManager.LogError("@正康 <CondRoomWaveCheck> 实体配置错误");
      else if (waveConfig.spawnerIndex.Value < 0 || waveConfig.spawnerIndex.Value >= roomSht.EnemySpawner.Length)
        LogManager.LogError($"@正康  <CondRoomWaveCheck> ={waveConfig.spawnerIndex.Value}配置错误");
      else if (roomSht.EnemySpawner[waveConfig.spawnerIndex.Value] == onRoomWaveChange.spawnerID)
      {
        int? nullable = waveConfig.wave?.Value;
        int wave = onRoomWaveChange.wave;
        if ((nullable ?? default) == wave & nullable.HasValue && waveConfig.waveEvent == onRoomWaveChange.waveEvent)
        {
          num = index;
          break;
        }
      }
    }
    if (num <= -1)
      return false;
    List<int> hadWaveFungus = this.hadWaveFungus;
    // ISSUE: explicit non-virtual call
    if ((hadWaveFungus != null ? ((hadWaveFungus.Contains(num)) ? 1 : 0) : 1) != 0)
    {
      LogManager.LogError($"对话已触发过，不可重复触发 spawnerID={onRoomWaveChange.spawnerID},wave={onRoomWaveChange.wave},waveEvent={onRoomWaveChange.waveEvent}");
      return false;
    }
    this.hadWaveFungus?.Add(num);
    return true;
  }
}

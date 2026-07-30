// Decompiled with JetBrains decompiler
// Type: RoomEmyWaveFungusComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using MyInk;
using Opsive.Shared.Events;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.Map;
using TPS.Spawner;
using TPSData;

#nullable disable
public class RoomEmyWaveFungusComponent : EntityComponentBase
{
  public RoomEmyWaveFungusComponent.WaveFungusConfig[] fungusConfig;
  private List<int> hadWaveFungus;

  public override void OnAwake(int uid)
  {
    RoomEmyWaveFungusComponent.WaveFungusConfig[] fungusConfig = this.fungusConfig;
    if (fungusConfig == null)
      return;
    fungusConfig.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    RoomEmyWaveFungusComponent waveFungusComponent = ReferencePool.Acquire<RoomEmyWaveFungusComponent>();
    RoomEmyWaveFungusComponent.WaveFungusConfig[] fungusConfig = this.fungusConfig;
    waveFungusComponent.fungusConfig = fungusConfig != null ? fungusConfig.Copy() : (RoomEmyWaveFungusComponent.WaveFungusConfig[]) null;
    return (IComponent) waveFungusComponent;
  }

  public override void Clear()
  {
    RoomEmyWaveFungusComponent.WaveFungusConfig[] fungusConfig = this.fungusConfig;
    if (fungusConfig == null)
      return;
    fungusConfig.Release();
  }

  public override bool OnEnter()
  {
    if (LinqExtensions.IsNullOrEmpty<RoomEmyWaveFungusComponent.WaveFungusConfig>((IList<RoomEmyWaveFungusComponent.WaveFungusConfig>) this.fungusConfig))
    {
      LogManager.LogError($"对话组件缺少配置 {typeof (RoomEmyWaveFungusComponent)}");
      return false;
    }
    RoomBase activeRoom = Singleton<MapManager>.instance.activeRoom;
    if (activeRoom != null)
    {
      if (this.hadWaveFungus == null)
      {
        this.hadWaveFungus = new List<int>();
        Opsive.Shared.Events.EventHandler.RegisterEvent<int, int, WaveEvent>((object) activeRoom, "SpawnerEmyWaveChange", new Action<int, int, WaveEvent>(this.BattleWaveFungus));
      }
    }
    else
      LogManager.LogError("activeRoom ==null");
    return true;
  }

  public override bool OnExit()
  {
    this.hadWaveFungus?.Clear();
    this.hadWaveFungus = (List<int>) null;
    return true;
  }

  private void BattleWaveFungus(int spawnerID, int wave, WaveEvent waveEvent)
  {
    RoomSht roomSht = Singleton<MapManager>.instance.activeRoom?.roomSht;
    if (roomSht == null || roomSht.EnemySpawner.IntArrayIsEmpty() || roomSht.EnemySet.IntArrayIsEmpty())
    {
      LogManager.LogError($"@正康 ID={roomSht?.ID}的EnemySpawner配置有问题");
    }
    else
    {
      LevelSht levelSht = Singleton<LevelManager>.instance.levelSht;
      if (levelSht == null)
      {
        LogManager.LogError($"@正康 ID={levelSht?.ID}的FixedEnm配置有问题");
      }
      else
      {
        int index1 = -1;
        int num = 0;
        for (int index2 = 0; index2 < this.fungusConfig.Length; ++index2)
        {
          RoomEmyWaveFungusComponent.WaveFungusConfig waveFungusConfig = this.fungusConfig[index2];
          if (waveFungusConfig.spawnerIndex == null || waveFungusConfig.wave == null)
            LogManager.LogError("@正康 对话实体配置错误");
          else if (waveFungusConfig.spawnerIndex.Value < 0 || waveFungusConfig.spawnerIndex.Value >= roomSht.EnemySpawner.Length)
            LogManager.LogError($"@正康 对话实体spawnerIndex ={waveFungusConfig.spawnerIndex.Value}配置错误");
          else if (roomSht.EnemySpawner[waveFungusConfig.spawnerIndex.Value] == spawnerID)
          {
            SharedPInt wave1 = waveFungusConfig.wave;
            if ((wave1 != null ? (wave1.Value == wave ? 1 : 0) : 0) != 0 && waveFungusConfig.waveEvent == waveEvent)
            {
              SharedPInt fungusIndex = waveFungusConfig.fungusIndex;
              index1 = fungusIndex != null ? fungusIndex.Value : -1;
              num = index2;
              break;
            }
          }
        }
        if (index1 <= -1)
          return;
        List<int> hadWaveFungus = this.hadWaveFungus;
        // ISSUE: explicit non-virtual call
        if ((hadWaveFungus != null ? ((hadWaveFungus.Contains(num)) ? 1 : 0) : 1) != 0)
          LogManager.LogError($"对话已触发过，不可重复触发 spawnerID={spawnerID},wave={wave},waveEvent={waveEvent}");
        else if (index1 >= levelSht.BattleFunGus.Length)
        {
          LogManager.LogError($"@正康 RoomEmyWaveFungusComponent 对话索引配置越界 level:{levelSht.ID}, index={index1},allLength={levelSht.BattleFunGus.Length}");
        }
        else
        {
          int battleFunGu = levelSht.BattleFunGus[index1];
          if (battleFunGu == 0)
            return;
          FungusSht fungusSht = Singleton<ExcelDataLoader>.instance.Get<FungusSht>(battleFunGu);
          if (fungusSht == null)
            return;
          MonoSingleton<DialogueManager>.Instance.EnterDialogue(fungusSht, (Action) (() =>
          {
            if (waveEvent != WaveEvent.WaveEnd)
              return;
            Opsive.Shared.Events.EventHandler.ExecuteEvent<SpawnerIncident>("SpawnerStartNextWave", SpawnerIncident.DialogueEnd);
          }));
          this.hadWaveFungus?.Add(num);
        }
      }
    }
  }

  public class WaveFungusConfig : IReference
  {
    public SharedPInt wave;
    public SharedPInt spawnerIndex;
    public SharedPInt fungusIndex;
    public WaveEvent waveEvent;

    public void SafeSetReferenceID(int uid)
    {
      this.wave?.SafeSetReferenceID(uid);
      this.fungusIndex?.SafeSetReferenceID(uid);
      this.spawnerIndex?.SafeSetReferenceID(uid);
    }

    public RoomEmyWaveFungusComponent.WaveFungusConfig Copy()
    {
      return new RoomEmyWaveFungusComponent.WaveFungusConfig()
      {
        wave = this.wave?.Copy(),
        fungusIndex = this.fungusIndex?.Copy(),
        spawnerIndex = this.spawnerIndex?.Copy(),
        waveEvent = this.waveEvent
      };
    }

    public void Clear()
    {
      SharedPInt wave = this.wave;
      if (wave != null)
        ((IReference) wave).Release();
      SharedPInt fungusIndex = this.fungusIndex;
      if (fungusIndex != null)
        ((IReference) fungusIndex).Release();
      SharedPInt spawnerIndex = this.spawnerIndex;
      if (spawnerIndex == null)
        return;
      ((IReference) spawnerIndex).Release();
    }
  }
}

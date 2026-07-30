// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Level.LevelStalkerData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Google.Protobuf;
using Opsive.Shared.Events;
using Protos;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.Net;
using TPS.RunTime.Battle;
using TPS.RunTime.Map;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Level;

public class LevelStalkerData : ILevelStalkData
{
  private bool hadLaunchStalker;
  private IStalkerData stalkerData;
  private int stalkerCount;
  private float lastCheckTime;
  private List<EnemyUnit> stalkerEnemys;
  private StalkerConfig stalkerConfig;

  public float currentStalkerWeight
  {
    get
    {
      IStalkerData stalkerData = this.stalkerData;
      return stalkerData == null ? 0.0f : stalkerData.CurrentStalkerWeight;
    }
  }

  public LevelStalkerData()
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent("EnterFirstRoom", new Action(this.OnEnterFirstRoom));
    this.stalkerEnemys = new List<EnemyUnit>();
  }

  private void StalkerLaunch()
  {
    int stalkerFlag = Singleton<LevelManager>.instance.levelSht.StalkerFlag;
    if (this.hadLaunchStalker)
    {
      LogManager.LogError("已经启动了关卡恐惧迷影数据，不能重复启动");
    }
    else
    {
      try
      {
        this.hadLaunchStalker = true;
        if (this.stalkerConfig == null)
          this.stalkerConfig = new StalkerConfig();
        this.stalkerData = StalkerDataFactory.CreateStalkerData(stalkerFlag, this);
        this.stalkerData.Initialize();
        this.stalkerCount = 0;
        GameGlobalManager.s_OnApplicationUpdate += new Action<float>(this.Update);
        Opsive.Shared.Events.EventHandler.RegisterEvent<StalkerDropResponse>(NetRspType.StalkerDropResponse.ToString(), new Action<StalkerDropResponse>(this.OnStalkerResponse));
        Opsive.Shared.Events.EventHandler.RegisterEvent<int>("EnterRoom", new Action<int>(this.OnEnterRoom));
        Opsive.Shared.Events.EventHandler.RegisterEvent<CharacterUnit>("CharacterDead", new Action<CharacterUnit>(this.OnCharacterDead));
      }
      catch (Exception ex)
      {
        LogManager.LogError("StalkerLaunch 启动失败: " + ex.Message);
        this.hadLaunchStalker = false;
        this.stalkerData?.Dispose();
        this.stalkerData = (IStalkerData) null;
      }
    }
  }

  private void Update(float timer)
  {
    IStalkerData stalkerData = this.stalkerData;
    if ((stalkerData != null ? (stalkerData.IsReadyToSpawnStalkerEnemy ? 1 : 0) : 0) == 0 || (double) Time.time - (double) this.lastCheckTime <= 1.0 || (double) GameGlobalManager.GlobalTimeScale <= 0.0)
      return;
    this.lastCheckTime = Time.time;
    this.CheckNetAndGetStalkerSpawnerData();
  }

  public bool IsStalkerSpawn(float compWeight)
  {
    StalkerConfig stalkerConfig = this.stalkerConfig;
    if (stalkerConfig == null || !stalkerConfig.IsValid)
    {
      LogManager.LogError("StalkerConfig 配置无效");
      return false;
    }
    int index1 = -1;
    for (int index2 = 0; index2 < this.stalkerConfig.WeightSet.Length && (double) compWeight >= (double) this.stalkerConfig.WeightSet[index2]; ++index2)
      index1 = index2;
    if (index1 == -1 || index1 >= this.stalkerConfig.SpawnRate.Length)
      return false;
    float num = this.stalkerConfig.SpawnRate[index1];
    return GameFramework.Utility.Random.GetRandomDouble() <= (double) num && FightDataManager.GameState == TPS.RunTime.Battle.GameState.GameFight;
  }

  private void CheckNetAndGetStalkerSpawnerData()
  {
    Singleton<LevelManager>.instance.OpenNetReconnect(LevelNetCtrlType.StalkSpawn, new CallBack<bool>(this.OnReconnect));
  }

  private void OnReconnect(bool isConnected)
  {
    if (!isConnected || this.stalkerData == null || !this.hadLaunchStalker)
      return;
    NetworkManager.SendProtoMessage((IMessage) new StalkerDropRequest()
    {
      StalkerWeight = this.stalkerData.CurrentStalkerWeight
    });
  }

  private void OnStalkerResponse(StalkerDropResponse response)
  {
    if (!this.hadLaunchStalker)
      return;
    IStalkerData stalkerData = this.stalkerData;
    if (stalkerData != null)
    {
      if (stalkerData.IsReadyToSpawnStalkerEnemy)
      {
        try
        {
          Singleton<LevelManager>.instance.CloseNetReconnect(LevelNetCtrlType.StalkSpawn, new CallBack<bool>(this.OnReconnect));
          if (!this.hadLaunchStalker)
            return;
          this.stalkerData.ReceiveStalkerDropResponse(response);
          this.SpawnStalkerEnemy(response);
          return;
        }
        catch (Exception ex)
        {
          LogManager.LogError("OnStalkerResponse 处理响应失败: " + ex.Message);
          return;
        }
      }
    }
    LogManager.LogError("关卡鬼影迷踪数据没有准备好，不能接收掉落数据");
  }

  private void OnEnterRoom(int roomID)
  {
    if (LinqExtensions.IsNullOrEmpty<EnemyUnit>((IList<EnemyUnit>) this.stalkerEnemys))
      return;
    try
    {
      for (int index = this.stalkerEnemys.Count - 1; index >= 0; --index)
      {
        EnemyUnit stalkerEnemy = this.stalkerEnemys[index];
        if (stalkerEnemy == null || stalkerEnemy.Invalid())
          this.stalkerEnemys.RemoveAt(index);
        else if (stalkerEnemy.EnemyLevelSht == null || (UnityEngine.Object) stalkerEnemy.beObject.transform == (UnityEngine.Object) null)
        {
          this.stalkerEnemys.RemoveAt(index);
        }
        else
        {
          Vector3 spawnPos;
          if (!this.GetSpawnPosition(out spawnPos, stalkerEnemy.EnemyLevelSht.Fly == 1))
          {
            stalkerEnemy.NoTriggerDying();
          }
          else
          {
            stalkerEnemy.RoomBase = Singleton<MapManager>.instance.activeRoom;
            stalkerEnemy.beObject.transform.position = spawnPos;
            stalkerEnemy.beObject.ChangeAIState(true);
          }
        }
      }
    }
    catch (Exception ex)
    {
      LogManager.LogError(ex.Message);
    }
  }

  private void OnCharacterDead(CharacterUnit characterUnit) => this.KillAllStalkerEmy();

  private void OnEnterFirstRoom() => this.StalkerLaunch();

  private void SpawnStalkerEnemy(StalkerDropResponse response)
  {
    if (response != null && response.EnemyID <= 0)
      return;
    EnemyLevelSht enemyLevelSht = Singleton<ExcelDataLoader>.instance.Get<EnemyLevelSht>(response.EnemyID);
    if (enemyLevelSht == null)
    {
      LogManager.LogError($"SpawnStalkerEnemy 配置错误，EnemyID={response.EnemyID} 在EnemyLevelSht中没有找到");
    }
    else
    {
      ++this.stalkerCount;
      Vector3 spawnPos;
      if (!this.GetSpawnPosition(out spawnPos, enemyLevelSht.Fly == 1))
        return;
      int baseLevel = enemyLevelSht.BaseLevel;
      int[] enemyLevel1 = Singleton<MapManager>.instance.activeRoom?.roomSht?.EnemyLevel;
      if (enemyLevel1 == null || enemyLevel1.Length <= 2)
        LogManager.LogError($"SpawnStalkerEnemy 配置错误，RoomID={Singleton<MapManager>.instance.activeRoom?.roomSht?.ID}" + $" 的EnemyLevel:{Singleton<MapManager>.instance.activeRoom?.roomSht?.EnemyLevel}配置有问题");
      else
        baseLevel = enemyLevel1[2];
      int enemyLevel2 = this.GetEnemyLevel(baseLevel);
      EnemyUnit enemyAsync = Singleton<EnemyManager>.instance.CreateEnemyAsync(response.EnemyID, spawnPos, CallBack: (CreateBeObjectSuccessCallback) (beObj =>
      {
        if (!(bool) (UnityEngine.Object) beObj || this.hadLaunchStalker)
          return;
        beObj.OnRecycle();
      }), enemyLv: enemyLevel2);
      if (enemyAsync == null)
        return;
      enemyAsync.AddComp((IEnemyComponent) new StalkerComp(response.EnemyID, response.StalkerDrop));
      if (this.stalkerEnemys == null)
        this.stalkerEnemys = new List<EnemyUnit>();
      this.stalkerEnemys.Add(enemyAsync);
    }
  }

  public bool ExistStalkerEmy()
  {
    if (LinqExtensions.IsNullOrEmpty<EnemyUnit>((IList<EnemyUnit>) this.stalkerEnemys))
      return false;
    try
    {
      return this.stalkerEnemys.Any<EnemyUnit>((Func<EnemyUnit, bool>) (emy => emy != null && !emy.Invalid()));
    }
    catch (Exception ex)
    {
      LogManager.LogError(ex.Message);
      return false;
    }
  }

  public void SetStalkerWeight(float weight) => this.stalkerData?.SetStalkerWeight(weight);

  private bool GetSpawnPosition(out Vector3 spawnPos, bool isFly)
  {
    spawnPos = Vector3.zero;
    SelfObject characterObj = Singleton<CharacterManager>.instance.CharacterObj;
    if (!(bool) (UnityEngine.Object) characterObj)
      return false;
    spawnPos = Util.GetRandomPositionInRange(characterObj.transform.position);
    spawnPos = spawnPos.AstarPosFixed(isFly);
    return true;
  }

  private int GetEnemyLevel(int baseLevel)
  {
    return FormulaCalculate.GetStalkerEnemyLevel(this.stalkerCount, baseLevel);
  }

  private void KillAllStalkerEmy()
  {
    if (LinqExtensions.IsNullOrEmpty<EnemyUnit>((IList<EnemyUnit>) this.stalkerEnemys))
      return;
    foreach (EnemyUnit stalkerEnemy in this.stalkerEnemys)
    {
      try
      {
        if (stalkerEnemy != null)
        {
          if (!stalkerEnemy.isDestroyed)
            stalkerEnemy.OnRecycle();
        }
      }
      catch (Exception ex)
      {
        LogManager.LogError("Stalker 回收怪物失败: " + ex.Message);
      }
    }
    this.stalkerEnemys.Clear();
    this.stalkerEnemys = (List<EnemyUnit>) null;
  }

  public void Dispose()
  {
    try
    {
      Opsive.Shared.Events.EventHandler.UnregisterEvent("EnterFirstRoom", new Action(this.OnEnterFirstRoom));
      if (!this.hadLaunchStalker)
        return;
      this.stalkerData?.Dispose();
      this.KillAllStalkerEmy();
      this.hadLaunchStalker = false;
      Opsive.Shared.Events.EventHandler.UnregisterEvent<StalkerDropResponse>(NetRspType.StalkerDropResponse.ToString(), new Action<StalkerDropResponse>(this.OnStalkerResponse));
      Opsive.Shared.Events.EventHandler.UnregisterEvent<int>("EnterRoom", new Action<int>(this.OnEnterRoom));
      Opsive.Shared.Events.EventHandler.UnregisterEvent<CharacterUnit>("CharacterDead", new Action<CharacterUnit>(this.OnCharacterDead));
      GameGlobalManager.s_OnApplicationUpdate -= new Action<float>(this.Update);
    }
    catch (Exception ex)
    {
      LogManager.LogError("LevelStalkerData Dispose 失败: " + ex.Message);
    }
    finally
    {
      this.stalkerData = (IStalkerData) null;
    }
  }
}

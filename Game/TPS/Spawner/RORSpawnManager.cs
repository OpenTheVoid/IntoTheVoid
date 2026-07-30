// Decompiled with JetBrains decompiler
// Type: TPS.Spawner.RORSpawnManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Collections;
using MyInk;
using Opsive.Shared.Events;
using Protos;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Threading;
using TPS.Net;
using TPS.RunTime;
using TPS.RunTime.Battle;
using TPS.RunTime.Map;
using TPSData;
using UltimateSpawner.Spawning;
using UnityEngine;

#nullable disable
namespace TPS.Spawner;

public class RORSpawnManager : BattleSingletonBase<RORSpawnManager>
{
  private static int SpawnerUID;
  private static int SpawneWeightUID;
  private Dictionary<int, SpawnerBase> m_spawnerDict;
  private List<SpawnerBase> m_endSpawners;
  private static int UID;
  private List<EmySpawnerWaitData> m_emySpawnerWaitList;
  private int SpawnerWaitUID;
  private List<SpawnerIncident> spawnerIncidentList;
  private bool enemyShowvoc;
  private bool enemyShowvocISplayed;
  private bool bossShowvoc;
  private bool bossShowvocISplayed;
  private float lastCheckTime;
  private const float CheckInterTime = 1.5f;

  public Dictionary<int, SpawnerBase> spawnerDict => this.m_spawnerDict;

  public List<SpawnerBase> endSpawners => this.m_endSpawners;

  public bool bossIsClear { get; private set; }

  public override void Init()
  {
    this.m_spawnerDict = new Dictionary<int, SpawnerBase>();
    this.m_endSpawners = new List<SpawnerBase>();
    this.m_emySpawnerWaitList = new List<EmySpawnerWaitData>();
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, EnmType>("SpawnerEmyEvent", new Action<int, EnmType>(this.EnemySpawnListener));
    base.Init();
  }

  public override void OnEnter()
  {
    this.SetBossClear(false);
    this.SpawnerWaitUID = 0;
    MonoEventManager.s_OnApplicationQuit += new ApplicationVoidCallback(this.ClearAll);
    GameGlobalManager.s_OnApplicationUpdate += new Action<float>(this.Update);
    base.OnEnter();
    GlobalEvent.AddEvent((Enum) NetRspType.LevelEnemyDropResponse, new EventHandle(this.ReceiveSpawnerDropNetMsg));
    Opsive.Shared.Events.EventHandler.RegisterEvent<SpawnerIncident>("SpawnerStartNextWave", new Action<SpawnerIncident>(this.StartWaveEventFun));
  }

  protected override void OnExit()
  {
    base.OnExit();
    this.ClearAll();
    this.SpawnerWaitUID = 0;
    this.m_spawnerDict.Clear();
    this.m_endSpawners.Clear();
    LoopItemData.Dispose();
    MonoEventManager.s_OnApplicationQuit -= new ApplicationVoidCallback(this.ClearAll);
    GameGlobalManager.s_OnApplicationUpdate -= new Action<float>(this.Update);
    GlobalEvent.RemoveEvent((Enum) NetRspType.LevelEnemyDropResponse, new EventHandle(this.ReceiveSpawnerDropNetMsg));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<SpawnerIncident>("SpawnerStartNextWave", new Action<SpawnerIncident>(this.StartWaveEventFun));
  }

  public override void UnInit()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, EnmType>("SpawnerEmyEvent", new Action<int, EnmType>(this.EnemySpawnListener));
    base.UnInit();
  }

  private void EnemySpawnListener(int count, EnmType type)
  {
    if (this.bossShowvocISplayed)
      return;
    if (!this.bossShowvoc && type == EnmType.Epic)
      this.bossShowvoc = true;
    if (!this.enemyShowvoc && type != EnmType.Epic)
      this.enemyShowvoc = true;
    if (Singleton<MapManager>.instance.activeRoom.curRoomState == RoomState.FightEnd || MonoSingleton<DialogueManager>.GetInstance().GetIsPlaying() || (FightDataManager.HappenedState & TPS.RunTime.Battle.GameState.CutPlayEnd) == TPS.RunTime.Battle.GameState.Null)
      return;
    this.PlayEnemySpawnListenerStatus();
  }

  private void StartWaveEventFun(SpawnerIncident spawnerIncident)
  {
    lock (this.m_emySpawnerWaitList)
    {
      if (LinqExtensions.IsNullOrEmpty<EmySpawnerWaitData>((IList<EmySpawnerWaitData>) this.m_emySpawnerWaitList))
        return;
    }
    if (this.spawnerIncidentList == null)
      this.spawnerIncidentList = new List<SpawnerIncident>();
    this.spawnerIncidentList.Add(spawnerIncident);
  }

  public void ResetEnemySpawnListenerStatus()
  {
    this.enemyShowvocISplayed = false;
    this.bossShowvocISplayed = false;
    this.bossShowvoc = false;
    this.enemyShowvoc = false;
  }

  public void PlayEnemySpawnListenerStatus()
  {
    if (this.bossShowvocISplayed)
      return;
    RoomBase activeRoom = Singleton<MapManager>.GetInstance().activeRoom;
    if (activeRoom == null || activeRoom.roomSht == null || activeRoom.roomSht.NotEnemyShowVoc)
      return;
    if (this.bossShowvoc)
    {
      SelfUnit character = Singleton<CharacterManager>.GetInstance().Character;
      if (character == null || (UnityEngine.Object) character.beObject == (UnityEngine.Object) null)
        return;
      Singleton<AudioManager>.instance.PlayBeUnitVoc(61250258, gameObject: character.beObject.gameObject);
      this.bossShowvocISplayed = true;
    }
    else
    {
      if (!this.enemyShowvoc || this.enemyShowvocISplayed)
        return;
      SelfUnit character = Singleton<CharacterManager>.GetInstance().Character;
      if (character == null || (UnityEngine.Object) character.beObject == (UnityEngine.Object) null)
        return;
      Singleton<AudioManager>.instance.PlayBeUnitVoc(61250257, gameObject: character.beObject.gameObject);
      this.enemyShowvocISplayed = true;
    }
  }

  public int GetSpawnerUID() => ++RORSpawnManager.SpawnerUID;

  public int GetSpawnerWeightID() => ++RORSpawnManager.SpawneWeightUID;

  public void SetBossClear(bool isClear) => this.bossIsClear = isClear;

  public void EntitySpawner(SpawnerDataBase spawnerData, Action<SpawnerBase> cbFun)
  {
    if (spawnerData.spawnerType == SpawnerType.EnemySpawner)
    {
      this.SpawnerWaitUID = Interlocked.Increment(ref this.SpawnerWaitUID);
      EmySpawnerWaitData emySpawnerWaitData = new EmySpawnerWaitData(spawnerData, cbFun, this.SpawnerWaitUID);
      if (emySpawnerWaitData.emyLootSht != null)
      {
        lock (this.m_emySpawnerWaitList)
        {
          if (this.m_emySpawnerWaitList == null)
            this.m_emySpawnerWaitList = new List<EmySpawnerWaitData>();
          this.m_emySpawnerWaitList.Add(emySpawnerWaitData);
          return;
        }
      }
    }
    SpawnerBase spawner = this.GetSpawner(spawnerData);
    if (cbFun == null)
      return;
    cbFun(spawner);
  }

  private SpawnerBase GetSpawner(SpawnerDataBase spawnerData)
  {
    SpawnerBase spawner = this.SpawnerFactory(spawnerData);
    if (spawner != null)
      this.m_spawnerDict[spawner.UID] = spawner;
    return spawner;
  }

  private void Update(float timer)
  {
    if ((double) Time.time - (double) this.lastCheckTime <= 1.5)
      return;
    int count;
    lock (this.m_emySpawnerWaitList)
    {
      List<EmySpawnerWaitData> emySpawnerWaitList = this.m_emySpawnerWaitList;
      // ISSUE: explicit non-virtual call
      count = emySpawnerWaitList != null ? (emySpawnerWaitList.Count) : 0;
    }
    if (count > 0)
    {
      if ((double) GameGlobalManager.GlobalTimeScale <= 0.0)
        return;
      this.lastCheckTime = Time.time;
      this.CheckNetAndGetSpawnerDropData();
    }
    else
      this.spawnerIncidentList?.Clear();
  }

  private void CheckNetAndGetSpawnerDropData()
  {
    Singleton<LevelManager>.instance.OpenNetReconnect(LevelNetCtrlType.SpawnerModule, new CallBack<bool>(this.ReconnectFun));
  }

  private void ReconnectFun(bool isConnected)
  {
    if (!isConnected)
      return;
    lock (this.m_emySpawnerWaitList)
    {
      if (this.m_emySpawnerWaitList.Count <= 0)
        return;
      for (int index = 0; index < this.m_emySpawnerWaitList.Count; ++index)
      {
        EmySpawnerWaitData emySpawnerWait = this.m_emySpawnerWaitList[index];
        if (emySpawnerWait != null)
          NetworkManager.SendProtoMessage((IMessage) new LevelEnemyDropRequest()
          {
            EnemyLootID = emySpawnerWait.emyLootSht.ID,
            SeqID = emySpawnerWait.uid,
            LevelID = Singleton<LevelManager>.instance.levelID
          });
      }
    }
  }

  private void ReceiveSpawnerDropNetMsg(object[] objs)
  {
    try
    {
      lock (this.m_emySpawnerWaitList)
      {
        LevelEnemyDropResponse dropRes = objs[0] as LevelEnemyDropResponse;
        if (LinqExtensions.IsNullOrEmpty<EmySpawnerWaitData>((IList<EmySpawnerWaitData>) this.m_emySpawnerWaitList))
        {
          LogManager.SpawnerLogError($"获取掉落的Spawner数据已清空，可能战斗已经结束！ AllCount={this.m_emySpawnerWaitList?.Count},获取无效！！！");
        }
        else
        {
          List<EmySpawnerWaitData> emySpawnerWaitList = this.m_emySpawnerWaitList;
          int index = emySpawnerWaitList != null ? emySpawnerWaitList.FindIndex((Predicate<EmySpawnerWaitData>) (x => x.uid == dropRes.SeqID)) : -1;
          if (index < 0)
          {
            LogManager.SpawnerLogError($"没有找到ID={dropRes.SeqID}的Spawner数据， AllCount={this.m_emySpawnerWaitList?.Count}！！！");
          }
          else
          {
            EmySpawnerWaitData emySpawnerWait = this.m_emySpawnerWaitList[index];
            this.m_emySpawnerWaitList.Remove(emySpawnerWait);
            EnemyDropInfo bossDrop = dropRes.BossDrop;
            if (bossDrop != null)
            {
              MapField<int, SingleEnemyDrop> dropByPosition = bossDrop.DropByPosition;
              if (dropByPosition != null && dropByPosition.Count > 0)
                Singleton<LevelManager>.instance.AddBossDropData(dropRes.BossDrop);
            }
            SpawnerBase spawner = this.GetSpawner(emySpawnerWait.dataBase);
            if (spawner != null)
            {
              Singleton<LevelManager>.instance.AddEnemySpawnerDrop(spawner, dropRes);
              if (spawner is ISpawnerEnemy spawnerEnemy)
                spawnerEnemy.ReceiveCacheWaveEvent(this.spawnerIncidentList);
            }
            emySpawnerWait.InvokeFun(spawner);
            if (this.m_emySpawnerWaitList.Count > 0)
              return;
            Singleton<LevelManager>.instance.CloseNetReconnect(LevelNetCtrlType.SpawnerModule, new CallBack<bool>(this.ReconnectFun));
            this.spawnerIncidentList?.Clear();
          }
        }
      }
    }
    catch (Exception ex)
    {
      LogManager.LogError("获取Spawner掉落物品出错msg:" + ex.Message);
    }
  }

  private SpawnerBase SpawnerFactory(SpawnerDataBase spawnerData)
  {
    switch (spawnerData.spawnerType)
    {
      case SpawnerType.EnemySpawner:
        return spawnerData is EnemyGroupAssetSpawnerData ? (SpawnerBase) new ROREnemyGroupSpawner(spawnerData) : (SpawnerBase) new ROREnemySpawner(spawnerData);
      case SpawnerType.EntitySpawner:
        return (SpawnerBase) new ROREntitySpawner(spawnerData);
      case SpawnerType.InterSpawner:
        return (SpawnerBase) new RORInteractionSpawner(spawnerData);
      default:
        LogManager.SpawnerLogError($"Error 生成类型不对 type={spawnerData.spawnerType}");
        return (SpawnerBase) null;
    }
  }

  public bool GetSpawnerPosByArea(AreaCtrlInter areaCtrl, string areaName, ref Vector3 vec)
  {
    UltimateSpawner.Spawning.Spawner spawnerByAreaName = this.GetSpawnerByAreaName(areaCtrl, areaName);
    if ((UnityEngine.Object) spawnerByAreaName == (UnityEngine.Object) null)
      return false;
    SpawnLocation location = spawnerByAreaName.GetLocation();
    vec = location.SpawnPosition;
    return true;
  }

  public bool GetSpawnerRotByArea(AreaCtrlInter areaCtrl, string areaName, ref Quaternion rot)
  {
    UltimateSpawner.Spawning.Spawner spawnerByAreaName = this.GetSpawnerByAreaName(areaCtrl, areaName);
    if ((UnityEngine.Object) spawnerByAreaName == (UnityEngine.Object) null)
      return false;
    SpawnLocation location = spawnerByAreaName.GetLocation();
    rot = location.SpawnRotation;
    return true;
  }

  public UltimateSpawner.Spawning.Spawner GetSpawnerByAreaName(
    AreaCtrlInter areaCtrl,
    string areaName)
  {
    if (areaCtrl == null || string.IsNullOrEmpty(areaName))
      return (UltimateSpawner.Spawning.Spawner) null;
    SpawnerAreaInter spawnerGroupByName = areaCtrl.GetSpawnerGroupByName(areaName);
    if (spawnerGroupByName == null)
      return (UltimateSpawner.Spawning.Spawner) null;
    UltimateSpawner.Spawning.Spawner targetSpawner = spawnerGroupByName.GetTargetSpawner();
    return (UnityEngine.Object) targetSpawner != (UnityEngine.Object) null ? targetSpawner : (UltimateSpawner.Spawning.Spawner) null;
  }

  public bool EndSpawner(SpawnerBase spawner)
  {
    lock (this.m_spawnerDict)
    {
      if ((this.m_spawnerDict == null || this.m_spawnerDict.Count <= 0 ? 0 : (spawner != null ? 1 : 0)) == 0 || !this.m_spawnerDict.ContainsKey(spawner.UID))
        return false;
      SpawnerBase spawnerBase = this.m_spawnerDict[spawner.UID];
      if (spawnerBase == null)
        return false;
      this.m_endSpawners?.Add(spawnerBase);
      spawnerBase.EndSpawner();
      this.m_spawnerDict.Remove(spawner.UID);
      return true;
    }
  }

  public bool EndSpawner(int uid)
  {
    lock (this.m_spawnerDict)
    {
      SpawnerBase spawnerBase;
      if ((this.m_spawnerDict == null ? 0 : (this.m_spawnerDict.Count > 0 ? 1 : 0)) == 0 || !this.m_spawnerDict.TryGetValue(uid, out spawnerBase))
        return false;
      spawnerBase?.EndSpawner();
      this.m_spawnerDict.Remove(uid);
      this.m_endSpawners.Add(spawnerBase);
      return true;
    }
  }

  public void EndAll()
  {
    if ((this.m_spawnerDict == null ? 0 : (this.m_spawnerDict.Count > 0 ? 1 : 0)) == 0)
      return;
    foreach (KeyValuePair<int, SpawnerBase> keyValuePair in this.m_spawnerDict)
    {
      if (keyValuePair.Value != null)
      {
        keyValuePair.Value.EndSpawner();
        this.m_endSpawners.Add(keyValuePair.Value);
      }
    }
    this.m_spawnerDict?.Clear();
    this.StopSpawnerWaitData();
  }

  public void EndGroupSpawnerWithClearEmyByIndex(int index)
  {
    Dictionary<int, SpawnerBase> spawnerDict = this.m_spawnerDict;
    if ((spawnerDict == null ? 0 : (spawnerDict.Count > 0 ? 1 : 0)) == 0)
      return;
    int key = -1;
    foreach (KeyValuePair<int, SpawnerBase> keyValuePair in this.m_spawnerDict)
    {
      if (keyValuePair.Value is ROREnemyGroupSpawner enemyGroupSpawner && enemyGroupSpawner.groupIndex == index)
      {
        enemyGroupSpawner.enemyCalculateData?.SetAllEmyNoTriggerDead();
        keyValuePair.Value.EndSpawner();
        this.m_endSpawners.Add(keyValuePair.Value);
        key = keyValuePair.Key;
        break;
      }
    }
    if (key < 0)
      return;
    this.m_spawnerDict.Remove(key);
  }

  public void ClearEndSpawners()
  {
    for (int index = 0; index < this.m_endSpawners.Count; ++index)
    {
      if (this.m_endSpawners[index] != null)
      {
        this.m_endSpawners[index].Dispose();
        this.m_endSpawners[index] = (SpawnerBase) null;
      }
    }
    this.m_endSpawners.Clear();
  }

  public bool PauseSpawner(SpawnerBase spawnerItems)
  {
    SpawnerBase spawnerBase;
    if ((this.m_spawnerDict == null || this.m_spawnerDict.Count <= 0 ? 0 : (spawnerItems != null ? 1 : 0)) == 0 || !this.m_spawnerDict.TryGetValue(spawnerItems.UID, out spawnerBase))
      return false;
    spawnerBase?.PauseSpawner();
    return true;
  }

  public void PauseAll()
  {
    if ((this.m_spawnerDict == null ? 0 : (this.m_spawnerDict.Count > 0 ? 1 : 0)) == 0)
      return;
    Dictionary<int, SpawnerBase>.Enumerator enumerator = this.m_spawnerDict.GetEnumerator();
    while (enumerator.MoveNext())
      enumerator.Current.Value?.PauseSpawner();
    enumerator.Dispose();
  }

  public void ClearAll()
  {
    this.EndAll();
    this.m_spawnerDict.Clear();
    this.ClearEndSpawners();
    RORSpawnManager.SpawneWeightUID = 0;
    RORSpawnManager.SpawnerUID = 0;
  }

  private void StopSpawnerWaitData()
  {
    lock (this.m_emySpawnerWaitList)
    {
      this.m_emySpawnerWaitList?.ForEach((Action<EmySpawnerWaitData>) (x => x?.Dispose()));
      this.m_emySpawnerWaitList?.Clear();
    }
    this.spawnerIncidentList?.Clear();
  }
}

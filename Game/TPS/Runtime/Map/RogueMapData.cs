// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Map.RogueMapData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework.PreLoad;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.Lua;
using TPS.Spawner;
using TPSData;
using UniRx.Async;

#nullable disable
namespace TPS.RunTime.Map;

public class RogueMapData : MapInterface
{
  private List<RoomPoolSht> roomPools;
  private Dictionary<int, RogueBattlePreLoad> preloadDict;
  private RogueBattlePreLoad currentPreLoad;
  private Dictionary<int, List<(EnemyGroupAsset, int)>> enemyAssetDict;
  private Dictionary<int, List<LoopItemData>> doorPools;

  public int maxLayer => int.MaxValue;

  public BattleModeData battleModeData { get; private set; }

  private List<RogueRoomData> allRoomPools { get; set; }

  public bool canRepeatEnterSameRoom => true;

  public void InitialMapData(LevelSht levelSht)
  {
    int[] fixedRoom = levelSht.FixedRoom;
    if (this.allRoomPools == null)
    {
      int length = fixedRoom != null ? fixedRoom.Length : 0;
      List<RogueRoomData> rogueRoomDataList;
      this.allRoomPools = rogueRoomDataList = new List<RogueRoomData>(length);
    }
    for (int uid = 0; uid < fixedRoom.Length; ++uid)
    {
      RogueRoomData rogueRoomData = this.WrapRoomData(uid, fixedRoom[uid]);
      if (rogueRoomData != null)
        this.allRoomPools.Add(rogueRoomData);
    }
  }

  public void InitialModeData(LevelSht levelSht)
  {
    this.battleModeData = (BattleModeData) new RogueMode(levelSht);
    LuaCSharpBridgeUtil.DispatchInitBattleModelEvent(this.battleModeData.levelSht.LevelType);
  }

  private RogueRoomData WrapRoomData(int uid, int roomPoolID)
  {
    if (roomPoolID <= 0)
      return (RogueRoomData) null;
    RoomPoolSht sht = Singleton<ExcelDataLoader>.GetInstance().Get<RoomPoolSht>(roomPoolID);
    if (sht != null)
      return new RogueRoomData(uid, roomPoolID, sht, RoomEnterType.NeverEnter);
    LogManager.SpawnerLogError($"策划 没有发现ID={roomPoolID}的RoomPoolSht数据");
    return (RogueRoomData) null;
  }

  public IRoom GetRoomDataByIndex(int index)
  {
    if (LinqExtensions.IsNullOrEmpty<RogueRoomData>((IList<RogueRoomData>) this.allRoomPools))
    {
      LogManager.LogError("RogueMapData 房间信息出错");
      return (IRoom) null;
    }
    RogueRoomData allRoomPool = this.allRoomPools[0];
    if (index < 0 || index >= this.allRoomPools.Count)
      LogManager.LogError($"index 越界 {index}，count={this.allRoomPools.Count}");
    else
      allRoomPool = this.allRoomPools[index];
    return (IRoom) allRoomPool;
  }

  public bool GetTrapIndex(int roomIndex, out int index)
  {
    index = 0;
    ref int local = ref index;
    IRoom roomDataByIndex = this.GetRoomDataByIndex(roomIndex);
    int num = roomDataByIndex != null ? roomDataByIndex.GetTrapIndex() : -1;
    local = num;
    return index > 0;
  }

  public async UniTask PreLoadNextRoomEntity(int roomIndex)
  {
    if (roomIndex < 0 || roomIndex >= this.allRoomPools.Count)
    {
      LogManager.LogError($"[RogueMapData]=>PreLoadNextRoomEntity RoomIndex ={roomIndex} 越界");
    }
    else
    {
      RoomSht currentRoomSht = this.allRoomPools[roomIndex].currentRoomSht;
      if (currentRoomSht == null)
        return;
      if (this.preloadDict == null)
        this.preloadDict = new Dictionary<int, RogueBattlePreLoad>();
      if (this.preloadDict.ContainsKey(currentRoomSht.ID))
        return;
      this.currentPreLoad = new RogueBattlePreLoad(currentRoomSht);
      this.preloadDict[currentRoomSht.ID] = this.currentPreLoad;
      int num = await GameGlobalManager.LoadTask.Load() ? 1 : 0;
    }
  }

  public void GetRoomEmyGroup(int roomID, int index, Action<EnemyGroupAsset, int> cbFun)
  {
    RoomSht roomSht = Singleton<ExcelDataLoader>.instance.Get<RoomSht>(roomID);
    if (roomSht == null)
    {
      LogManager.LogError($"Dont Find Room Sht ID={roomID}");
    }
    else
    {
      if (this.enemyAssetDict == null)
        this.enemyAssetDict = new Dictionary<int, List<(EnemyGroupAsset, int)>>();
      if (!this.enemyAssetDict.TryGetValue(roomID, out List<(EnemyGroupAsset, int)> _))
      {
        UniRx.Async.UniTaskExtensions.Forget(this.LoadEnemyGroupAsset(roomSht, index, cbFun));
      }
      else
      {
        int resID;
        EnemyGroupAsset assetFromGroup = this.GetAssetFromGroup(roomID, index, out resID);
        if (cbFun == null)
          return;
        cbFun(assetFromGroup, resID);
      }
    }
  }

  public List<LoopItemData> GetDoorLoopData(int poolID, int count)
  {
    PoolSht poolData = Singleton<ExcelDataLoader>.instance.Get<PoolSht>(poolID);
    if (poolData == null)
      return (List<LoopItemData>) null;
    if (this.doorPools == null)
      this.doorPools = new Dictionary<int, List<LoopItemData>>();
    List<LoopItemData> list;
    if (!this.doorPools.TryGetValue(poolID, out list))
    {
      List<LoopItemData> loopItemDataList = LoopItemData.ConstructList<PoolSht>(poolData);
      if (LinqExtensions.IsNullOrEmpty<LoopItemData>((IList<LoopItemData>) loopItemDataList))
      {
        LogManager.LogError($"poolID={poolID} ConstructList Fail");
        return (List<LoopItemData>) null;
      }
      list = loopItemDataList;
      this.doorPools[poolID] = list;
    }
    return LinqExtensions.IsNullOrEmpty<LoopItemData>((IList<LoopItemData>) list) ? (List<LoopItemData>) null : RandomPool.GetSpawnerItems<LoopItemData>(list, count: count);
  }

  public void PutLoopItemToPool(int poolID, int loopItemID)
  {
    List<LoopItemData> loopItemDataList;
    if (!this.doorPools.TryGetValue(poolID, out loopItemDataList))
      return;
    for (int index = 0; index < loopItemDataList.Count; ++index)
    {
      if (loopItemDataList[index].UID == loopItemID)
        --loopItemDataList[index].hadSpawnerCount;
    }
  }

  private async UniTask LoadEnemyGroupAsset(
    RoomSht roomSht,
    int index,
    Action<EnemyGroupAsset, int> cbFun)
  {
    this.enemyAssetDict[roomSht.ID] = new List<(EnemyGroupAsset, int)>();
    int[] numArray = roomSht.EnemyGroup;
    for (int index1 = 0; index1 < numArray.Length; ++index1)
    {
      int groupID = numArray[index1];
      if (groupID > 0)
      {
        string assetFullPath = AssetPathUtility.GetAssetFullPath(groupID);
        if (!string.IsNullOrEmpty(assetFullPath))
        {
          EnemyGroupAsset enemyGroupAsset = await ResourceManager.LoadAssetsAsync<EnemyGroupAsset>(assetFullPath);
          if ((UnityEngine.Object) enemyGroupAsset != (UnityEngine.Object) null)
            this.enemyAssetDict[roomSht.ID].Add((enemyGroupAsset, groupID));
        }
      }
    }
    numArray = (int[]) null;
    int resID;
    EnemyGroupAsset assetFromGroup = this.GetAssetFromGroup(roomSht.ID, index, out resID);
    Action<EnemyGroupAsset, int> action = cbFun;
    if (action == null)
      return;
    action(assetFromGroup, resID);
  }

  private EnemyGroupAsset GetAssetFromGroup(int roomID, int index, out int resID)
  {
    resID = 0;
    List<(EnemyGroupAsset, int)> tupleList;
    if (!this.enemyAssetDict.TryGetValue(roomID, out tupleList) || LinqExtensions.IsNullOrEmpty<(EnemyGroupAsset, int)>((IList<(EnemyGroupAsset, int)>) tupleList) || index >= tupleList.Count)
      return (EnemyGroupAsset) null;
    resID = tupleList[index].Item2;
    return tupleList[index].Item1;
  }

  public bool IsEndRoom() => false;

  public void Dispose()
  {
    this.battleModeData?.Dispose();
    if (!LinqExtensions.IsNullOrEmpty<RogueRoomData>((IList<RogueRoomData>) this.allRoomPools))
    {
      foreach (RogueRoomData allRoomPool in this.allRoomPools)
        allRoomPool?.Dispose();
    }
    if (this.preloadDict != null)
    {
      foreach (KeyValuePair<int, RogueBattlePreLoad> keyValuePair in this.preloadDict)
        keyValuePair.Value?.BreakLoad();
      this.preloadDict.Clear();
    }
    this.RecycleEmyGroupAsset();
    Dictionary<int, List<LoopItemData>> doorPools = this.doorPools;
    if (doorPools == null)
      return;
    LinqExtensions.ForEach<KeyValuePair<int, List<LoopItemData>>>((IEnumerable<KeyValuePair<int, List<LoopItemData>>>) doorPools, (Action<KeyValuePair<int, List<LoopItemData>>>) (x =>
    {
      List<LoopItemData> loopItemDatas = x.Value;
      if (loopItemDatas == null)
        return;
      loopItemDatas.ReleaseLoopItems();
    }));
  }

  private void RecycleEmyGroupAsset()
  {
    if (this.enemyAssetDict == null)
      return;
    foreach (KeyValuePair<int, List<(EnemyGroupAsset, int)>> keyValuePair in this.enemyAssetDict)
    {
      if (!LinqExtensions.IsNullOrEmpty<(EnemyGroupAsset, int)>((IList<(EnemyGroupAsset, int)>) keyValuePair.Value))
      {
        for (int index = 0; index < keyValuePair.Value.Count; ++index)
        {
          if ((UnityEngine.Object) keyValuePair.Value[index].Item1 != (UnityEngine.Object) null)
            ResourceManager.UnloadAsset((object) keyValuePair.Value[index].Item1);
        }
        keyValuePair.Value.Clear();
      }
    }
    this.enemyAssetDict?.Clear();
    this.enemyAssetDict = (Dictionary<int, List<(EnemyGroupAsset, int)>>) null;
  }
}

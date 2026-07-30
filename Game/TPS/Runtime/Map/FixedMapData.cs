// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Map.FixedMapData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.Lua;
using TPSData;
using UniRx.Async;

#nullable disable
namespace TPS.RunTime.Map;

public class FixedMapData : MapInterface
{
  private Dictionary<int, int[]> roomEmysetDic;
  private Dictionary<int, List<(EnemyGroupAsset, int)>> enemyAssetDict;

  private List<RoomData> allRooms { get; set; }

  public int maxLayer => this.allRooms.Count;

  public bool canRepeatEnterSameRoom => false;

  public BattleModeData battleModeData { private set; get; }

  public void InitialMapData(LevelSht levelSht) => this.InitialRoomData(levelSht);

  private void InitialRoomData(LevelSht levelSht)
  {
    this.allRooms = new List<RoomData>();
    this.roomEmysetDic = new Dictionary<int, int[]>();
    this.enemyAssetDict = new Dictionary<int, List<(EnemyGroupAsset, int)>>();
    int[] fixedRoom = levelSht.FixedRoom;
    if (fixedRoom.IntArrayIsEmpty())
    {
      LogManager.LogError($"@策划 正康 [ Bug!!!  流程卡死] levelSht ID={levelSht.ID} 的 FixedRoom配置有问题");
    }
    else
    {
      int key = 0;
      for (int uid = 0; uid < fixedRoom.Length; ++uid)
      {
        RoomData roomData = this.WrapRoomData(uid, fixedRoom[uid]);
        if (roomData != null)
        {
          this.roomEmysetDic[key] = roomData.roomSht?.EnemySet;
          this.allRooms.Add(roomData);
          ++key;
        }
      }
    }
  }

  public RoomSht[] GetAllRoom()
  {
    return this.allRooms.Where<RoomData>((Func<RoomData, bool>) (x => x.IsValid)).Select<RoomData, RoomSht>((Func<RoomData, RoomSht>) (x => x.roomSht)).ToArray<RoomSht>();
  }

  private RoomData WrapRoomData(int uid, int roomID)
  {
    if (roomID <= 0)
      return (RoomData) null;
    RoomSht sht = Singleton<ExcelDataLoader>.GetInstance().Get<RoomSht>(roomID);
    if (sht != null)
      return new RoomData(uid, roomID, sht, RoomEnterType.NeverEnter);
    LogManager.SpawnerLogError($"策划 没有发现ID={roomID}的nRoomSht 数据");
    return (RoomData) null;
  }

  public async UniTask PreLoadNextRoomEntity(int roomIndex)
  {
    int num = await UniTask.DelayFrame(0);
  }

  public void SyncLoadAllEmyGroupAsset()
  {
    if (LinqExtensions.IsNullOrEmpty<RoomData>((IList<RoomData>) this.allRooms))
      return;
    if (this.enemyAssetDict == null)
      this.enemyAssetDict = new Dictionary<int, List<(EnemyGroupAsset, int)>>();
    foreach (RoomData allRoom in this.allRooms)
    {
      this.enemyAssetDict[allRoom.roomSht.ID] = new List<(EnemyGroupAsset, int)>();
      if (!LinqExtensions.IsNullOrEmpty<int>((IList<int>) allRoom.roomSht.EnemyGroup))
      {
        foreach (int resID in allRoom.roomSht.EnemyGroup)
        {
          if (resID > 0)
          {
            string assetFullPath = AssetPathUtility.GetAssetFullPath(resID);
            if (!string.IsNullOrEmpty(assetFullPath))
            {
              EnemyGroupAsset enemyGroupAsset = ResourceManager.LoadAssetSync<EnemyGroupAsset>(assetFullPath);
              if ((UnityEngine.Object) enemyGroupAsset != (UnityEngine.Object) null)
                this.enemyAssetDict[allRoom.roomSht.ID].Add((enemyGroupAsset, resID));
            }
          }
        }
      }
    }
  }

  public void GetGroupAssetEmy(ref Dictionary<int, int> dict)
  {
    foreach (KeyValuePair<int, List<(EnemyGroupAsset, int)>> keyValuePair in this.enemyAssetDict)
    {
      if (!LinqExtensions.IsNullOrEmpty<(EnemyGroupAsset, int)>((IList<(EnemyGroupAsset, int)>) keyValuePair.Value))
      {
        for (int index = 0; index < keyValuePair.Value.Count; ++index)
          keyValuePair.Value[index].Item1.GetAllEmy(ref dict);
      }
    }
  }

  public void GetRoomGroupAssetEmyByIndex(int roomID, int index, ref Dictionary<int, int> dict)
  {
    List<(EnemyGroupAsset, int)> tupleList;
    if (this.enemyAssetDict == null || !this.enemyAssetDict.TryGetValue(roomID, out tupleList) || LinqExtensions.IsNullOrEmpty<(EnemyGroupAsset, int)>((IList<(EnemyGroupAsset, int)>) tupleList) || index >= tupleList.Count)
      return;
    tupleList[index].Item1.GetAllEmy(ref dict);
  }

  public void GetRoomEmyGroup(int roomID, int index, Action<EnemyGroupAsset, int> cbFun)
  {
    List<(EnemyGroupAsset, int)> tupleList;
    if (this.enemyAssetDict.TryGetValue(roomID, out tupleList))
    {
      if (LinqExtensions.IsNullOrEmpty<(EnemyGroupAsset, int)>((IList<(EnemyGroupAsset, int)>) tupleList) || index >= tupleList.Count || cbFun == null)
        return;
      cbFun(tupleList[index].Item1, tupleList[index].Item2);
    }
    else
    {
      if (cbFun == null)
        return;
      cbFun((EnemyGroupAsset) null, 0);
    }
  }

  public RoomData GetEndRoom() => this.allRooms.LastOrDefault<RoomData>();

  public bool IsEndRoom()
  {
    RoomData endRoom = this.GetEndRoom();
    // ISSUE: explicit non-virtual call
    return endRoom != null && (endRoom.roomUseType) == RoomEnterType.HadEnter;
  }

  public IRoom GetRoomDataByIndex(int index)
  {
    if (LinqExtensions.IsNullOrEmpty<RoomData>((IList<RoomData>) this.allRooms))
    {
      LogManager.LogError("FixedMapData 房间信息出错");
      return (IRoom) null;
    }
    if (index >= 0 && index < this.allRooms.Count)
      return (IRoom) this.allRooms[index];
    LogManager.LogError($"index 越界 {index}，count={this.allRooms.Count}");
    return (IRoom) this.allRooms[0];
  }

  public Dictionary<int, int[]> GetMapAllRoomEmys() => this.roomEmysetDic;

  public int[] GetEmysetsByIndex(int index)
  {
    int[] emysetsByIndex;
    this.roomEmysetDic.TryGetValue(index, out emysetsByIndex);
    return emysetsByIndex;
  }

  public void InitialModeData(LevelSht levelSht)
  {
    this.battleModeData = BattleModeData.BattleModeFac(levelSht);
    LuaCSharpBridgeUtil.DispatchInitBattleModelEvent(this.battleModeData.levelSht.LevelType);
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

  public bool GetTrapIndex(int roomIndex, out int index)
  {
    index = 0;
    ref int local = ref index;
    IRoom roomDataByIndex = this.GetRoomDataByIndex(roomIndex);
    int num = roomDataByIndex != null ? roomDataByIndex.GetTrapIndex() : -1;
    local = num;
    return index >= 0;
  }

  public void Dispose()
  {
    this.allRooms?.Clear();
    this.allRooms = (List<RoomData>) null;
    this.roomEmysetDic?.Clear();
    this.roomEmysetDic = (Dictionary<int, int[]>) null;
    this.battleModeData?.Dispose();
    this.RecycleEmyGroupAsset();
  }
}

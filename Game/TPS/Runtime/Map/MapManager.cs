// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Map.MapManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using TPS.Lua;
using TPS.RunTime.Battle;
using TPS.RunTime.Quest;
using TPS.RunTime.Skill;
using TPS.Spawner;
using TPSData;
using UniRx.Async;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Map;

public class MapManager : BattleSingletonBase<MapManager>
{
  private MapLoadData mapLoadData;
  private MapInterface mapInterface;
  private MiniMapObject miniMap;
  public int m_BattleSoundsIndex = 1;
  public int m_PeaceSoundsIndex = 1;
  private INpcData m_currentNpcData;
  private string stateGroup;
  private string stateValue;
  public bool bgmPlaying;

  public int maxLayer => this.mapInterface.maxLayer;

  public int curRoomIndex { private set; get; }

  public RoomSht curRoomSht { private set; get; }

  public int HadResumeRegisterEventCount { get; private set; }

  public RoomBase activeRoom => this.mapLoadData?.curRoomBase;

  public bool inChangingRoom { get; private set; }

  public INpcData currentNpcData
  {
    get
    {
      return this.m_currentNpcData != null ? this.m_currentNpcData : (INpcData) this.activeRoom?.NPCData ?? this.m_currentNpcData;
    }
    set => this.m_currentNpcData = value;
  }

  public RoomBase lastRoom => this.mapLoadData?.lastRoomBase;

  public CharacterUnit character => (CharacterUnit) Singleton<CharacterManager>.instance.Character;

  public void SetMapCanvasActive(bool bShow) => this.miniMap?.CanvasCustomActive(bShow);

  public void SetMapCanvasUIActive(bool bShow) => this.miniMap?.CanvasUICustomActive(bShow);

  public void InitTestMiniMap()
  {
    this.miniMap = new MiniMapObject();
    this.miniMap.Init(62102680);
    this.miniMap.CanvasCustomActive(true);
    this.miniMap.NextRoom();
  }

  public void InitialMapData()
  {
    if (this.mapLoadData == null)
      this.mapLoadData = new MapLoadData();
    LevelSht levelSht = Singleton<LevelManager>.GetInstance().levelSht;
    if (levelSht == null)
    {
      LogManager.LogError("@策划 没有发现 LevelSht");
    }
    else
    {
      this.mapInterface = levelSht.LevelType == LevelType.Rogue ? (MapInterface) new RogueMapData() : (MapInterface) new FixedMapData();
      this.mapInterface.InitialMapData(levelSht);
      this.curRoomIndex = 0;
      this.curRoomSht = (RoomSht) null;
    }
  }

  public bool IsEndRoom()
  {
    MapInterface mapInterface = this.mapInterface;
    return mapInterface != null && mapInterface.IsEndRoom();
  }

  public BattleModeData GetBattleModeData() => this.mapInterface?.battleModeData;

  public int[] GetFixedMapEmyset(int index)
  {
    return this.mapInterface is FixedMapData mapInterface ? mapInterface.GetEmysetsByIndex(index) : (int[]) null;
  }

  public void GetRoomEmyGroupAsset(int roomID, int index, Action<EnemyGroupAsset, int> cbFun)
  {
    this.mapInterface?.GetRoomEmyGroup(roomID, index, cbFun);
  }

  public List<LoopItemData> GetRogueDoorLoopItems(int poolID, int count)
  {
    return this.mapInterface is RogueMapData mapInterface ? mapInterface.GetDoorLoopData(poolID, count) : (List<LoopItemData>) null;
  }

  public void PutLoopItemToPool(int poolID, int loopItemID)
  {
    if (!(this.mapInterface is RogueMapData mapInterface))
      return;
    mapInterface.PutLoopItemToPool(poolID, loopItemID);
  }

  public void SyncLoadAllEmyGroupAsset()
  {
    if (!(this.mapInterface is FixedMapData mapInterface))
      return;
    mapInterface.SyncLoadAllEmyGroupAsset();
  }

  public void DispatchRegisterObjectEvent()
  {
    ++this.HadResumeRegisterEventCount;
    Opsive.Shared.Events.EventHandler.ExecuteEvent("ResumeRoomRegisterObject");
  }

  public bool GetTrapIndex(out int index)
  {
    return this.mapInterface.GetTrapIndex(this.curRoomIndex, out index);
  }

  public RoomSht[] GetAllRoomRes()
  {
    return this.mapInterface is FixedMapData mapInterface ? mapInterface.GetAllRoom() : (RoomSht[]) null;
  }

  public async UniTask CharacterEnterFirstRoom()
  {
    this.HadResumeRegisterEventCount = 0;
    await this.CharacterEnterRoom(0);
    this.SetMapCanvasActive(false);
    this.mapInterface.InitialModeData(Singleton<LevelManager>.instance.levelSht);
    Opsive.Shared.Events.EventHandler.ExecuteEvent("EnterFirstRoom");
  }

  public async UniTask CharacterEnterRoom(
    int roomIndex,
    Action<bool> completeCbFunc = null,
    bool playTransitionEffect = false,
    int transtionType = 0,
    int transtionVal = 0)
  {
    RoomBase oldRoom;
    RoomSht roomSht;
    ILoadTransitionEffect transitionEffect;
    if (this.character == null || this.character.Invalid())
    {
      LogManager.SpawnerLogError("玩家数据丢失或已死亡");
      oldRoom = (RoomBase) null;
      roomSht = (RoomSht) null;
      transitionEffect = (ILoadTransitionEffect) null;
    }
    else if (this.activeRoom != null && this.curRoomIndex == roomIndex && !this.mapInterface.canRepeatEnterSameRoom)
    {
      LogManager.SpawnerLogError($"玩家已在当前房间中，无法重复进入roomIndex={roomIndex}");
      oldRoom = (RoomBase) null;
      roomSht = (RoomSht) null;
      transitionEffect = (ILoadTransitionEffect) null;
    }
    else
    {
      IRoom roomDataByIndex = this.mapInterface.GetRoomDataByIndex(roomIndex);
      if (roomDataByIndex == null)
      {
        LogManager.LogError($"@策划 无法切换到Index={roomIndex}的房间");
        oldRoom = (RoomBase) null;
        roomSht = (RoomSht) null;
        transitionEffect = (ILoadTransitionEffect) null;
      }
      else if (this.inChangingRoom)
      {
        LogManager.LogError("在切换房间中又收到了切换房间的消息");
        oldRoom = (RoomBase) null;
        roomSht = (RoomSht) null;
        transitionEffect = (ILoadTransitionEffect) null;
      }
      else
      {
        oldRoom = this.activeRoom;
        this.inChangingRoom = true;
        Singleton<MapManager>.instance.m_BattleSoundsIndex = 1;
        Singleton<MapManager>.instance.m_PeaceSoundsIndex = 1;
        roomDataByIndex.roomUseType = RoomEnterType.HadEnter;
        roomSht = roomDataByIndex.GetEnterRoomSht();
        this.curRoomSht = roomSht;
        this.curRoomIndex = roomIndex;
        transitionEffect = (ILoadTransitionEffect) null;
        if (playTransitionEffect)
          transitionEffect = await this.AwaitPlayTransitionEffect(roomSht, transtionType, transtionVal);
        bool bSuccess = false;
        if (this.mapLoadData != null)
        {
          this.mapInterface.PreLoadNextRoomEntity(roomIndex);
          bSuccess = await this.mapLoadData.CharacterEnterRoom(roomIndex, roomSht, Singleton<LevelManager>.instance.levelSht.LevelType, this.character);
        }
        if (bSuccess)
        {
          await this.mapInterface.PreLoadNextRoomEntity(roomIndex);
          await this.activeRoom.PerformerGroupLoad();
          if (oldRoom != null)
          {
            Opsive.Shared.Events.EventHandler.ExecuteEvent<int?>("ExitRoom", oldRoom.roomSht?.ID);
            RoomSht roomSht1 = oldRoom.roomSht;
            if ((roomSht1 != null ? (roomSht1.Backable ? 1 : 0) : 0) == 0)
              this.mapLoadData.DisposeRoom(oldRoom);
          }
          UniTask<int> uniTask = UniTask.DelayFrame(0);
          int num1 = await uniTask;
          if (transitionEffect != null)
          {
            Singleton<TimelineManager>.instance.TryExitRoomSwitchTimeline();
            await transitionEffect.WaitPlayEnd();
          }
          this.activeRoom.StartRoomLogic(this.character);
          this.RefreshMiniMap(roomSht);
          uniTask = UniTask.DelayFrame(0);
          int num2 = await uniTask;
          QuestEvent.EnterRoom(0, 0, 0, 0, 0);
          Opsive.Shared.Events.EventHandler.ExecuteEvent<int>("EnterRoom", roomSht.ID);
          LuaCSharpBridgeUtil.EnterNextRoom();
        }
        this.inChangingRoom = false;
        transitionEffect?.Dispose();
        SkillActiveFlagEx.RemoveFlag(SkillActiveFlag.BattleChangeRoom);
        Action<bool> action = completeCbFunc;
        if (action == null)
        {
          oldRoom = (RoomBase) null;
          roomSht = (RoomSht) null;
          transitionEffect = (ILoadTransitionEffect) null;
        }
        else
        {
          action(bSuccess);
          oldRoom = (RoomBase) null;
          roomSht = (RoomSht) null;
          transitionEffect = (ILoadTransitionEffect) null;
        }
      }
    }
  }

  public async UniTask ReStartEnterCurrentRoom(
    Action<bool> completeCbFunc = null,
    bool playTransitionEffect = false,
    int transtionType = 0,
    int transtionVal = 0)
  {
    RoomSht roomSht;
    ILoadTransitionEffect transitionEffect;
    if (this.character == null || this.character.Invalid())
    {
      LogManager.SpawnerLogError("玩家数据丢失或已死亡");
      roomSht = (RoomSht) null;
      transitionEffect = (ILoadTransitionEffect) null;
    }
    else if (this.inChangingRoom)
    {
      LogManager.LogError("在切换房间中又收到了切换房间的消息");
      roomSht = (RoomSht) null;
      transitionEffect = (ILoadTransitionEffect) null;
    }
    else
    {
      this.inChangingRoom = true;
      Singleton<MapManager>.instance.m_BattleSoundsIndex = 1;
      Singleton<MapManager>.instance.m_PeaceSoundsIndex = 1;
      roomSht = this.curRoomSht;
      transitionEffect = (ILoadTransitionEffect) null;
      if (playTransitionEffect)
        transitionEffect = await this.AwaitPlayTransitionEffect(roomSht, transtionType, transtionVal);
      bool bSuccess = false;
      if (this.mapLoadData != null)
        bSuccess = await this.mapLoadData.CharacterEnterRoom(this.curRoomIndex, roomSht, Singleton<LevelManager>.instance.levelSht.LevelType, this.character);
      if (bSuccess)
      {
        this.activeRoom.StartRoomLogic(this.character);
        this.RefreshMiniMap(roomSht);
        if (transitionEffect != null)
          await transitionEffect.WaitPlayEnd();
        QuestEvent.EnterRoom(0, 0, 0, 0, 0);
        Opsive.Shared.Events.EventHandler.ExecuteEvent<int>("EnterRoom", roomSht.ID);
        LuaCSharpBridgeUtil.EnterNextRoom();
      }
      this.inChangingRoom = false;
      transitionEffect?.Dispose();
      SkillActiveFlagEx.RemoveFlag(SkillActiveFlag.BattleChangeRoom);
      Action<bool> action = completeCbFunc;
      if (action == null)
      {
        roomSht = (RoomSht) null;
        transitionEffect = (ILoadTransitionEffect) null;
      }
      else
      {
        action(bSuccess);
        roomSht = (RoomSht) null;
        transitionEffect = (ILoadTransitionEffect) null;
      }
    }
  }

  private async UniTask<ILoadTransitionEffect> AwaitPlayTransitionEffect(
    RoomSht roomSht,
    int transtionType,
    int transtionVal)
  {
    ILoadTransitionEffect transitionEffect = (ILoadTransitionEffect) null;
    if (this.mapLoadData != null)
      transitionEffect = this.mapLoadData.PlayTransitionRoomEffect(roomSht, transtionType, transtionVal);
    SkillActiveFlagEx.AddFlag(SkillActiveFlag.BattleChangeRoom);
    if (transitionEffect != null)
      await transitionEffect.WaitLoadEnd();
    await UniTask.Delay(300, cancellationToken: GameGlobalManager.Token.Token);
    ILoadTransitionEffect transitionEffect1 = transitionEffect;
    transitionEffect = (ILoadTransitionEffect) null;
    return transitionEffect1;
  }

  private void RefreshMiniMap(RoomSht roomSht)
  {
    if (this.activeRoom == null)
      return;
    if (this.miniMap == null)
    {
      this.miniMap = new MiniMapObject();
      this.miniMap.Init(roomSht.ID);
    }
    this.miniMap.SetRoom(roomSht.ID);
    this.miniMap.NextRoom();
  }

  public void PlayerMusic(int id, int index)
  {
    Singleton<AudioManager>.instance.StopInkBGM();
    if (id == 0)
    {
      if (!string.IsNullOrEmpty(this.stateGroup))
        AkSoundEngine.SetState(this.stateGroup, "None");
      else
        Singleton<AudioManager>.instance.StopBGM();
    }
    else
    {
      AudioResAsset data = Singleton<AudioManager>.GetInstance().GetData(id);
      if ((UnityEngine.Object) data == (UnityEngine.Object) null)
        return;
      string config = data.GetConfig();
      if (config.StringIsNull())
        return;
      (this.stateGroup, this.stateValue) = data.GetBGMState(index);
      Singleton<AudioManager>.instance.SetState(this.stateGroup, this.stateValue);
      if (this.bgmPlaying)
        return;
      Singleton<AudioManager>.instance.PlayBGM(config);
      this.bgmPlaying = true;
    }
  }

  public void StopBGM()
  {
    this.bgmPlaying = false;
    Singleton<AudioManager>.instance.StopAMB();
    this.ClearBaseRTPC();
  }

  public void PlayerAmbientMusic(RoomSht roomSht)
  {
    Singleton<AudioManager>.instance.PlayAMB(roomSht.AmbientSounds);
  }

  public void SetRTPCByTime()
  {
    double num = DateTime.Now.TimeOfDay.TotalSeconds / 3600.0;
    Singleton<AudioManager>.GetInstance().SetRTPC("TimeState", (float) num);
  }

  public void SetBaseRTPC(RoomSht roomSht)
  {
    Singleton<AudioManager>.GetInstance().SetRTPC("room_size", (float) roomSht.BaseRTPC);
  }

  public void ClearBaseRTPC() => Singleton<AudioManager>.GetInstance().SetRTPC("room_size", 0.0f);

  public void CharacterExitBattle()
  {
  }

  protected override void OnExit()
  {
    this.StopBGM();
    if ((bool) (UnityEngine.Object) this.activeRoom?.areaCtrl)
      this.activeRoom?.areaCtrl.ResetSpawnerWeightData();
    this.mapLoadData?.Dispose();
    this.mapLoadData = (MapLoadData) null;
    this.mapInterface?.Dispose();
    this.mapInterface = (MapInterface) null;
    this.miniMap?.UnInit();
    this.miniMap = (MiniMapObject) null;
    this.currentNpcData = (INpcData) null;
  }

  public void SetBattlePass(bool isPass)
  {
    FightDataManager.SetGameState(isPass ? GameState.GamePass : GameState.GameDefeat);
  }

  public bool TryGetRimColor(out Color rimColor)
  {
    if (this.activeRoom != null)
      return this.activeRoom.TryGetRimColor(out rimColor);
    rimColor = Color.black;
    return false;
  }

  public bool GetPreLoadMapAllRoomEmys(Dictionary<int, int> emySpawnerDic)
  {
    if (!(this.mapInterface is FixedMapData mapInterface))
      return false;
    Dictionary<int, int[]> mapAllRoomEmys = mapInterface?.GetMapAllRoomEmys();
    // ISSUE: explicit non-virtual call
    if (mapAllRoomEmys == null || (mapAllRoomEmys.Count) <= 0)
      return false;
    foreach (KeyValuePair<int, int[]> keyValuePair in mapAllRoomEmys)
    {
      if (!keyValuePair.Value.IntArrayIsEmpty())
      {
        for (int index = 0; index < keyValuePair.Value.Length; ++index)
        {
          EnemySetSht emySet = Singleton<ExcelDataLoader>.instance.Get<EnemySetSht>(keyValuePair.Value[index]);
          if (emySet != null)
            emySet.GetEmySetShtAllEmyAndNum(ref emySpawnerDic);
        }
      }
    }
    mapInterface.GetGroupAssetEmy(ref emySpawnerDic);
    return true;
  }

  public void RegisterOnlyObject(OnlyObjectType objType, GameObject onlyObj)
  {
    this.activeRoom?.RegisterOnlyObject(objType, onlyObj);
  }

  public GameObject GetOnlyObject(OnlyObjectType objType)
  {
    return this.activeRoom?.GetOnlyObject(objType);
  }
}

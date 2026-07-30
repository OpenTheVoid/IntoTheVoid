// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Map.MapLoadData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using TPSData;
using TPSFramework;
using UniRx.Async;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Map;

public class MapLoadData
{
  private GameObject mapParentObj;
  private Dictionary<int, RoomBase> indexRoomDict;
  private const string groupName = "MapGroup";
  private Dictionary<int, ILoadTransitionEffect> transitionEffectDict = new Dictionary<int, ILoadTransitionEffect>()
  {
    {
      0,
      (ILoadTransitionEffect) new EffectPlay()
    },
    {
      1,
      (ILoadTransitionEffect) new CutScenePlay()
    },
    {
      2,
      (ILoadTransitionEffect) new TimeLinePlay()
    }
  };
  private NextMapPreLoad loadTask;

  public RoomBase curRoomBase { private set; get; }

  public RoomBase lastRoomBase { private set; get; }

  public MapLoadData()
  {
    this.curRoomBase = (RoomBase) null;
    this.indexRoomDict = new Dictionary<int, RoomBase>();
    EntityExtension.CheckMapGroup();
  }

  public ILoadTransitionEffect PlayTransitionRoomEffect(
    RoomSht roomSht,
    int transiationType,
    int transiationVal)
  {
    ILoadTransitionEffect transitionEffect;
    if (!this.transitionEffectDict.TryGetValue(transiationType, out transitionEffect) || transitionEffect == null)
      return (ILoadTransitionEffect) null;
    transitionEffect.Run(roomSht, transiationVal);
    return transitionEffect;
  }

  public async UniTask<bool> CharacterEnterRoom(
    int roomIndex,
    RoomSht roomSht,
    LevelType levelType,
    CharacterUnit chara)
  {
    MapLoadData mapLoadData = this;
    if (mapLoadData.curRoomBase == null)
    {
      Opsive.Shared.Events.EventHandler.RegisterEvent("OnLoadCutScene", new Action(mapLoadData.OnLoadCutScene));
      Opsive.Shared.Events.EventHandler.RegisterEvent("OnLoadCutSceneEnd", new Action(mapLoadData.OnLoadCutSceneEnd));
    }
    RoomBase curRoomBase = mapLoadData.curRoomBase;
    int resID = Singleton<LevelManager>.instance.GetRoomRes(roomSht);
    if (curRoomBase != null)
    {
      curRoomBase.CharacterExitRoom();
      await UniTask.Delay(200, cancellationToken: GameGlobalManager.Token.Token);
    }
    mapLoadData.curRoomBase = mapLoadData.GetRoom(roomSht, levelType);
    BaseObject logic = (await EntityExtension.ShowCommonEntityAsync(resID, "MapGroup")).Logic as BaseObject;
    if ((bool) (UnityEngine.Object) logic)
    {
      mapLoadData.curRoomBase.Init(logic);
      if (mapLoadData.indexRoomDict == null)
        mapLoadData.indexRoomDict = new Dictionary<int, RoomBase>();
      logic.Visible = true;
      logic.Name = $"{roomSht.ID.ToString()}_{resID.ToString()}";
      mapLoadData.SetRoomResParent(logic.gameObject);
      mapLoadData.lastRoomBase = mapLoadData.curRoomBase;
      mapLoadData.indexRoomDict[roomIndex] = mapLoadData.curRoomBase;
    }
    await mapLoadData.curRoomBase.PreSetEnterRomeData(chara);
    return true;
  }

  private void OnLoadCutScene()
  {
    if (!((UnityEngine.Object) this.mapParentObj != (UnityEngine.Object) null))
      return;
    this.mapParentObj.SetActive(false);
  }

  private void OnLoadCutSceneEnd()
  {
    if (!((UnityEngine.Object) this.mapParentObj != (UnityEngine.Object) null))
      return;
    this.mapParentObj.SetActive(true);
  }

  private RoomBase GetRoom(RoomSht roomSht, LevelType levelType)
  {
    switch (levelType)
    {
      case LevelType.Rogue:
        return (RoomBase) new RogueRoom(roomSht, this.curRoomBase == null);
      case LevelType.Defence:
        return (RoomBase) new DefenceRoom(roomSht, this.curRoomBase == null);
      case LevelType.Endless:
        return (RoomBase) new EndlessRoom(roomSht, this.curRoomBase == null);
      case LevelType.City:
        return (RoomBase) new CityRoom(roomSht, this.curRoomBase == null);
      default:
        return (RoomBase) new FixedRoom(roomSht, this.curRoomBase == null);
    }
  }

  public void Dispose()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent("OnLoadCutScene", new Action(this.OnLoadCutScene));
    Opsive.Shared.Events.EventHandler.UnregisterEvent("OnLoadCutSceneEnd", new Action(this.OnLoadCutSceneEnd));
    this.loadTask?.Clear();
    this.loadTask = (NextMapPreLoad) null;
    this.curRoomBase = (RoomBase) null;
    foreach (KeyValuePair<int, RoomBase> keyValuePair in this.indexRoomDict)
      keyValuePair.Value?.CleanUpRoom();
    this.indexRoomDict?.Clear();
    UnityEngine.Object.Destroy((UnityEngine.Object) this.mapParentObj);
  }

  public void DisposeRoom(RoomBase room)
  {
    if (room == null)
      return;
    int key = -1;
    foreach (KeyValuePair<int, RoomBase> keyValuePair in this.indexRoomDict)
    {
      if (keyValuePair.Value.Equals((object) room))
      {
        key = keyValuePair.Key;
        break;
      }
    }
    if (key < 0)
    {
      LogManager.LogError($"Dont Find DisposeRoom room={room?.roomSht?.ID}");
    }
    else
    {
      this.indexRoomDict.Remove(key);
      room.CleanUpRoom();
    }
  }

  private void SetRoomResParent(GameObject obj)
  {
    if (!(bool) (UnityEngine.Object) obj)
      return;
    if (!(bool) (UnityEngine.Object) this.mapParentObj)
      this.CreateMapRoot();
    obj.transform.SetParent(this.mapParentObj.transform);
    obj.transform.localPosition = Vector3.zero;
  }

  private void CreateMapRoot()
  {
    this.mapParentObj = new GameObject();
    this.mapParentObj.name = GameFramework.Utility.Text.Format<string>("[MAP]_{0}", Singleton<LevelManager>.instance.levelID.ToString());
    this.mapParentObj.SetActive(true);
    this.mapParentObj.transform.position = Vector3.zero;
  }
}

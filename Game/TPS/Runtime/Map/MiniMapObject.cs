// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Map.MiniMapObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using System;
using System.Collections.Generic;
using TPS.RunTime.Skill;
using TPSData;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace TPS.RunTime.Map;

public class MiniMapObject
{
  private int _room_ID;
  private List<MiniMapLayer> mapLayers;
  private GameObject _miniMap;
  private GameObject _mapCanvas;
  private Transform _contentRoot;
  private Transform _mapContent;
  private Transform _iconContent;
  private Button _mapBtn;
  private CoroutineHandle _updateEvent;
  private MiniMapObject.UpdateFlags _updateFlag;
  private float _lastUpdateTime;
  private const float UpdateInterval = 0.035f;
  private List<MiniMapIconGroupBase> _iconGroupList;
  private float maskRadius;
  private const int MaxUpdate = 20;
  private float roomScale;

  public void AddStatus(MiniMapObject.UpdateFlags status) => this._updateFlag |= status;

  public void RemoveStatus(MiniMapObject.UpdateFlags status) => this._updateFlag &= ~status;

  public bool HasStatus(MiniMapObject.UpdateFlags status) => (this._updateFlag & status) != 0;

  public void Init(int id)
  {
    this._room_ID = id;
    this.mapLayers = new List<MiniMapLayer>();
    if (!this.Find())
      return;
    this.ResetSize();
  }

  private bool Find()
  {
    Transform miniMapCanvas = Singleton<SkillUIManager>.instance.GetMiniMapCanvas();
    if ((UnityEngine.Object) miniMapCanvas == (UnityEngine.Object) null)
      return false;
    this._mapCanvas = miniMapCanvas.gameObject;
    this._miniMap = miniMapCanvas.Find("Root/MiniMap").gameObject;
    this._miniMap.CustomActive(true);
    RectTransform component = miniMapCanvas.Find("Root/MiniMap/MapMask").gameObject.GetComponent<RectTransform>();
    this._contentRoot = miniMapCanvas.Find("Root/MiniMap/MapMask/Root");
    this._mapContent = miniMapCanvas.Find("Root/MiniMap/MapMask/Root/MapContent");
    this._iconContent = miniMapCanvas.Find("Root/MiniMap/MapMask/Root/IconContent");
    this.maskRadius = component.rect.width;
    this._mapBtn = miniMapCanvas.Find("Root/MiniMap/Btn")?.gameObject.GetComponent<Button>();
    if ((bool) (UnityEngine.Object) this._mapBtn)
      this._mapBtn.onClick.AddListener((UnityAction) (() => GameEntry.Lua.OpenUIWindow(LuaWindowConfig.MaxMapWindow)));
    Singleton<MiniMapIconManager>.instance.SetParent(this._iconContent);
    Singleton<MiniMapIconManager>.instance.Init();
    this.InitIcon();
    this._updateEvent = Timing.CallContinuously((float) int.MaxValue, new Action(this.Update));
    return true;
  }

  public void UnInit()
  {
    this.RemoveStatus(MiniMapObject.UpdateFlags.UpdateCharacter);
    this.RemoveStatus(MiniMapObject.UpdateFlags.UpdateEnemy);
    this.RemoveStatus(MiniMapObject.UpdateFlags.UpdateAllied);
    this.RemoveStatus(MiniMapObject.UpdateFlags.UpdateEntity);
    this.RemoveStatus(MiniMapObject.UpdateFlags.UpdateQuest);
    this.RemoveStatus(MiniMapObject.UpdateFlags.UpdateTrack);
    Timing.KillCoroutines(this._updateEvent);
    this.ClearIcon();
    this._miniMap.CustomActive(false);
    if (this.mapLayers != null)
    {
      foreach (MiniMapLayer mapLayer in this.mapLayers)
        mapLayer.UnInit();
      this.mapLayers.Clear();
      this.mapLayers = (List<MiniMapLayer>) null;
    }
    Singleton<MiniMapIconManager>.instance.UnInit();
  }

  private void Update()
  {
    if ((double) Time.time - (double) this._lastUpdateTime < 0.035000000149011612)
      return;
    this._lastUpdateTime = Time.time;
    Vector2 yRange = Vector2.zero;
    foreach (MiniMapLayer mapLayer in this.mapLayers)
    {
      mapLayer.Update();
      if (mapLayer.IsIn())
        yRange = mapLayer.GetRange();
    }
    int count = 20;
    for (int index = 0; index < this._iconGroupList.Count; ++index)
    {
      MiniMapIconGroupBase iconGroup = this._iconGroupList[index];
      if (count > 0)
      {
        switch (iconGroup)
        {
          case CharacterIconGroup _:
            if (this.HasStatus(MiniMapObject.UpdateFlags.UpdateCharacter))
            {
              count = iconGroup.UpdateIcons(this.roomScale, count, yRange);
              continue;
            }
            continue;
          case EnemyIconGroup _:
            if (this.HasStatus(MiniMapObject.UpdateFlags.UpdateEnemy))
            {
              count = iconGroup.UpdateIcons(this.roomScale, count, yRange);
              continue;
            }
            continue;
          case AlliedIconGroup _:
            if (this.HasStatus(MiniMapObject.UpdateFlags.UpdateAllied))
            {
              count = iconGroup.UpdateIcons(this.roomScale, count, yRange);
              continue;
            }
            continue;
          case EntityIconGroup _:
            if (this.HasStatus(MiniMapObject.UpdateFlags.UpdateEntity))
            {
              count = iconGroup.UpdateIcons(this.roomScale, count, yRange);
              continue;
            }
            continue;
          case QuestIconGroup _:
            if (this.HasStatus(MiniMapObject.UpdateFlags.UpdateQuest))
            {
              count = iconGroup.UpdateIcons(this.roomScale, count, yRange);
              continue;
            }
            continue;
          case TrackIconGroup _:
            if (this.HasStatus(MiniMapObject.UpdateFlags.UpdateTrack))
            {
              count = iconGroup.UpdateIcons(this.roomScale, count, yRange);
              continue;
            }
            continue;
          default:
            continue;
        }
      }
    }
  }

  public void SetRoom(int id) => this._room_ID = id;

  public void NextRoom()
  {
    this.CleanIcon();
    this.RefreshByRoom();
  }

  public void CanvasCustomActive(bool bShow) => this._mapCanvas.CustomActive(bShow);

  public void CanvasUICustomActive(bool bShow) => this._mapCanvas.UICustomActive(bShow);

  private void InitIcon()
  {
    this._iconGroupList = new List<MiniMapIconGroupBase>()
    {
      (MiniMapIconGroupBase) new CharacterIconGroup(),
      (MiniMapIconGroupBase) new EnemyIconGroup(),
      (MiniMapIconGroupBase) new AlliedIconGroup(),
      (MiniMapIconGroupBase) new EntityIconGroup(),
      (MiniMapIconGroupBase) new QuestIconGroup(),
      (MiniMapIconGroupBase) new TrackIconGroup()
    };
    for (int index = 0; index < this._iconGroupList.Count; ++index)
    {
      MiniMapIconGroupBase iconGroup = this._iconGroupList[index];
      if (iconGroup != null)
      {
        iconGroup.root = this._contentRoot;
        iconGroup.iconContent = this._iconContent;
        iconGroup.Init();
      }
    }
  }

  private void ClearIcon()
  {
    for (int index = 0; index < this._iconGroupList.Count; ++index)
      this._iconGroupList[index]?.UnInit();
    this._iconGroupList.Clear();
    this._iconGroupList = (List<MiniMapIconGroupBase>) null;
  }

  private void CleanIcon()
  {
    for (int index = 0; index < this._iconGroupList.Count; ++index)
      this._iconGroupList[index]?.Clean();
  }

  private void RefreshByRoom()
  {
    if (this._room_ID == 0)
      return;
    RoomSht roomSht = Singleton<ExcelDataLoader>.GetInstance().Get<RoomSht>(this._room_ID);
    if (roomSht == null)
    {
      LogManager.LogError($"@策划 没有发现ID={this._room_ID}的 RoomSht");
    }
    else
    {
      this.roomScale = roomSht.BattleMinimapScale;
      foreach (int mapID in roomSht.MiniMapLink)
        this.CreateMapLayer(mapID);
      float maskRadius1 = this.maskRadius;
      float maskRadius2 = this.maskRadius;
      for (int index = 0; index < this._iconGroupList.Count; ++index)
      {
        MiniMapIconGroupBase iconGroup = this._iconGroupList[index];
        if (iconGroup != null)
        {
          iconGroup.maxHeight = maskRadius1;
          iconGroup.maxWidth = maskRadius2;
        }
      }
      this.AddStatus(MiniMapObject.UpdateFlags.UpdateCharacter);
      this.AddStatus(MiniMapObject.UpdateFlags.UpdateEnemy);
      this.AddStatus(MiniMapObject.UpdateFlags.UpdateAllied);
      this.AddStatus(MiniMapObject.UpdateFlags.UpdateEntity);
      this.AddStatus(MiniMapObject.UpdateFlags.UpdateQuest);
      this.AddStatus(MiniMapObject.UpdateFlags.UpdateTrack);
    }
  }

  private void CreateMapLayer(int mapID)
  {
    if (mapID == 0 || !this._mapContent.gameObject.activeSelf)
      return;
    MiniMapSht miniMapSht = Singleton<ExcelDataLoader>.GetInstance().Get<MiniMapSht>(mapID);
    if (miniMapSht == null)
    {
      LogManager.LogError($"@策划 没有发现ID = {mapID}的 MiniMapSht");
    }
    else
    {
      this._mapContent.localScale = Vector3.one * this.roomScale;
      MiniMapLayer miniMapLayer = new MiniMapLayer();
      miniMapLayer.Init(this._mapContent, miniMapSht);
      this.mapLayers.Add(miniMapLayer);
    }
  }

  private void ResetSize()
  {
    for (int index = 0; index < this._iconGroupList.Count; ++index)
      this._iconGroupList[index]?.ResetSize();
  }

  [Flags]
  public enum UpdateFlags
  {
    None = 0,
    UpdateCharacter = 1,
    UpdateEnemy = 2,
    UpdateAllied = 4,
    UpdateEntity = 8,
    UpdateQuest = 16, // 0x00000010
    UpdateTrack = 32, // 0x00000020
  }
}

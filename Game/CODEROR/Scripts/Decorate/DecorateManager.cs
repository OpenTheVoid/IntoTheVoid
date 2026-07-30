// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Decorate.DecorateManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using Google.Protobuf;
using Protos;
using System;
using System.Collections.Generic;
using TPS.Lua;
using TPS.Net;
using TPS.RunTime;
using TPS.RunTime.Quest;
using TPS.RunTime.Skill;
using TPSData;
using TPSFramework;
using UnityEngine;
using UnityEngine.Rendering.Universal;

#nullable disable
namespace CODEROR.Scripts.Decorate;

public class DecorateManager : Singleton<DecorateManager>
{
  public UnityEngine.Camera DecorateCamera;
  public CODEROR.Scripts.Decorate.DecorateCamera DecorateCameraScr;
  private ProductionManager _productionManager;
  private DecorateSwitchManager _decorateSwitchManager;
  public bool isFreePlacement = true;
  public bool IsPreview;
  private int _awaitRoomID;
  public DecorateRoom SelectedRoom;
  public DecorateFurniture SelectFurniture;
  private Dictionary<int, DecorateRoom> _decorateRooms;
  private Dictionary<int, DecorateFurniture> _decorateFurnitureEntity;
  private Dictionary<InteractiveUnit, DecorateFurniture> _decorateFurnitureUnit;
  public DecorateFurniture CameraSelFurniture;
  public string MySelfUID;
  public Vector2 JoystickDir = Vector2.zero;
  public Vector2 CameraRotDir = Vector2.zero;
  private Dictionary<int, int> _decorateCounts;
  private InteractiveUnit _SelGuildInteractive;
  private Dictionary<int, DecorateFurniture> _presetFurniture;
  private readonly Dictionary<int, List<DecorateFurniture>> _roomFurniture = new Dictionary<int, List<DecorateFurniture>>(2);
  private bool[] _layerCached;
  private bool _isFirst = true;

  public void OnEnter()
  {
    this.MySelfUID = Singleton<CharacterManager>.instance.accountData.uid;
    Singleton<URPRenderManager>.instance.DecorateOutlineEnable(false);
    int layer = LayerMask.NameToLayer("MiniMap_Door");
    this._layerCached = new bool[32 /*0x20*/];
    for (int layer2 = 0; layer2 < 32 /*0x20*/; ++layer2)
      this._layerCached[layer2] = Physics.GetIgnoreLayerCollision(layer, layer2);
    this.RegisterEvent();
  }

  protected override void OnExit()
  {
    this.UnRegisterEvent();
    this._productionManager?.Clear();
    this._productionManager = (ProductionManager) null;
    this._decorateSwitchManager?.Clear();
    this._decorateSwitchManager = (DecorateSwitchManager) null;
    this._decorateRooms?.Clear();
    this._decorateFurnitureEntity?.Clear();
    this._decorateFurnitureUnit?.Clear();
    this._decorateCounts?.Clear();
    this._presetFurniture?.Clear();
    this._roomFurniture.Clear();
    this.DecorationPreview(false);
    this.SelectedRoom = (DecorateRoom) null;
    this.SelectFurniture = (DecorateFurniture) null;
    this.CameraSelFurniture = (DecorateFurniture) null;
    this.SelGuildInteractive = (InteractiveUnit) null;
    this._isFirst = true;
  }

  public void InitGridSquareBuild(Transform transform)
  {
    if (!(bool) (UnityEngine.Object) transform)
      return;
    this.DecorateCamera = GridDecorateManager.Instance.DecorateCamera;
    if ((UnityEngine.Object) this.DecorateCamera == (UnityEngine.Object) null)
      return;
    this.DecorateCameraScr = this.DecorateCamera.GetComponent<CODEROR.Scripts.Decorate.DecorateCamera>();
    this.DecorateCamera.gameObject.CustomActive(false);
    DecorateRoom[] componentsInChildren = transform.GetComponentsInChildren<DecorateRoom>();
    if (componentsInChildren == null)
      return;
    this._decorateRooms = new Dictionary<int, DecorateRoom>(componentsInChildren.Length);
    int index1 = 0;
    for (int length = componentsInChildren.Length; index1 < length; ++index1)
    {
      DecorateRoom decorateRoom = componentsInChildren[index1];
      this._decorateRooms.TryAdd(decorateRoom.decorateRoomID, decorateRoom);
    }
    if (LuaCSharpBridgeUtil.GetIsMainCity())
    {
      this.SendGetFurnitureListReq(Singleton<RoomManagerDemo>.instance.GetRoomOwner());
      this._decorateSwitchManager = new DecorateSwitchManager();
      this._decorateSwitchManager.Init();
      this._productionManager = new ProductionManager();
      this._productionManager.Init();
      if (this._presetFurniture == null)
        this._presetFurniture = new Dictionary<int, DecorateFurniture>(5);
      Transform parent = transform.parent;
      List<BaseFurniturePropSht> list = Singleton<ExcelDataLoader>.instance.GetList<BaseFurniturePropSht>();
      int index2 = 0;
      for (int count = list.Count; index2 < count; ++index2)
      {
        BaseFurniturePropSht furniturePropSht = list[index2];
        Transform transform1 = parent.Find(furniturePropSht.FurPath);
        if ((UnityEngine.Object) transform1 != (UnityEngine.Object) null && (UnityEngine.Object) transform1.GetComponent<DecorateFurniture>() != (UnityEngine.Object) null)
        {
          transform1.gameObject.CustomActive(false);
          this._presetFurniture.Add(furniturePropSht.ID, transform1.GetComponent<DecorateFurniture>());
        }
      }
    }
    else
    {
      if (!LuaCSharpBridgeUtil.GetIsSceneGuild())
        return;
      this.SendGetFurnitureListReq(this.MySelfUID);
    }
  }

  private void RegisterEvent()
  {
    GlobalEvent.AddEvent((Enum) NetRspType.GetFurnitureListResponse, (EventHandle) (resp =>
    {
      if (!(resp[0] is GetFurnitureListResponse p2))
        return;
      this.SetFurnitureListInit(p2);
    }));
    GlobalEvent.AddEvent((Enum) NetRspType.PlacementOfFurnitureResponse, (EventHandle) (resp =>
    {
      if (!(resp[0] is PlacementOfFurnitureResponse p4))
        return;
      this.SetPlacementOfFurniture(p4);
      if (!LuaCSharpBridgeUtil.GetIsSceneGuild())
        return;
      GlobalEvent.DispatchEvent("RefreshDecorateStorage");
    }));
    GlobalEvent.AddEvent((Enum) NetRspType.PutAwayTheFurnitureResponse, (EventHandle) (resp =>
    {
      if (!(resp[0] is PutAwayTheFurnitureResponse furnitureResponse2))
        return;
      if (furnitureResponse2.UpdateInfo != null)
        GlobalEvent.DispatchEvent("RefreshUpdateInfoEvent", (object) furnitureResponse2);
      if (!LuaCSharpBridgeUtil.GetIsSceneGuild())
        return;
      GlobalEvent.DispatchEvent("RefreshDecorateStorage");
    }));
    GlobalEvent.AddEvent((Enum) NetRspType.GuildFurnitureInfoChangePush, (EventHandle) (resp =>
    {
      if (!(resp[0] is GuildFurnitureInfoChangePush furnitureInfoChangePush2) || !LuaCSharpBridgeUtil.GetIsSceneGuild())
        return;
      long seqId = furnitureInfoChangePush2.Item.SeqID;
      if (furnitureInfoChangePush2.Type == 1)
      {
        DecorateFurniture decorateFurniture;
        if (this.SelGuildInteractive != null && this._decorateFurnitureUnit.TryGetValue(this.SelGuildInteractive, out decorateFurniture) && decorateFurniture.FurnitureInfo.SeqID == seqId)
          GameEntry.Lua.CloseUIWindow(LuaWindowConfig.GuildFurBuildWindow);
        foreach (KeyValuePair<InteractiveUnit, DecorateFurniture> keyValuePair in this._decorateFurnitureUnit)
        {
          if (keyValuePair.Value.FurnitureInfo.SeqID == seqId)
          {
            this.HideEntityOrBeUnit(keyValuePair.Value);
            break;
          }
        }
      }
      else if (furnitureInfoChangePush2.Type == 0)
      {
        FurnitureBaseSht furnitureBaseSht = Singleton<ExcelDataLoader>.instance.Get<FurnitureBaseSht>(furnitureInfoChangePush2.Item.FurnitureID);
        FurnitureItem furnitureItem = furnitureInfoChangePush2.Item;
        foreach (DecorateFurniture decorateFurniture in this._decorateFurnitureUnit.Values)
        {
          if (decorateFurniture.FurnitureInfo.SeqID == furnitureInfoChangePush2.Item.SeqID)
          {
            if ((UnityEngine.Object) decorateFurniture == (UnityEngine.Object) this.CameraSelFurniture)
              this.CameraSelFurniture = (DecorateFurniture) null;
            decorateFurniture.FurnitureInfo = furnitureInfoChangePush2.Item;
            decorateFurniture.IsBlueprint = furnitureInfoChangePush2.Item.Param == -1L;
            decorateFurniture.InitFurniture();
            return;
          }
        }
        Singleton<InteractiveManager>.instance.Create(furnitureBaseSht.LinkInteractorID, Vector3.zero, Quaternion.identity, callBack: (TPS.RunTime.CreateBeObjectSuccessCallback) (beObject =>
        {
          if (!(bool) (UnityEngine.Object) beObject || !(beObject.beUnit is InteractiveUnit beUnit2))
            return;
          bool isBlueprint = furnitureItem.Param == -1L;
          DecorateFurniture decorateFurniture = this.InitFurniture(beUnit2, furnitureItem, furnitureItem.FurnitureID, isBlueprint ? 0L : furnitureItem.Param, isBlueprint);
          if ((UnityEngine.Object) decorateFurniture == (UnityEngine.Object) null)
            return;
          this._decorateFurnitureUnit.TryAdd(beUnit2, decorateFurniture);
          if (this._decorateCounts.TryAdd(decorateFurniture.FurnitureID, 1))
            return;
          ++this._decorateCounts[decorateFurniture.FurnitureID];
        }));
      }
      GlobalEvent.DispatchEvent("RefreshDecorateStorage");
    }));
  }

  public void UnRegisterEvent()
  {
    GlobalEvent.RemoveEvent((Enum) NetRspType.GetFurnitureListResponse);
    GlobalEvent.RemoveEvent((Enum) NetRspType.PlacementOfFurnitureResponse);
    GlobalEvent.RemoveEvent((Enum) NetRspType.PutAwayTheFurnitureResponse);
    GlobalEvent.RemoveEvent((Enum) NetRspType.GuildFurnitureInfoChangePush);
  }

  public void SendGetFurnitureListReq(string uid)
  {
    NetworkManager.SendProtoMessage((IMessage) new GetFurnitureListRequest()
    {
      Type = (LuaCSharpBridgeUtil.GetIsSceneGuild() ? 1 : 0),
      UID = uid
    });
  }

  public void SendPlacementOfFurnitureReq(FurnitureItem furniture, bool isPlay = true)
  {
    NetworkManager.SendProtoMessage((IMessage) new PlacementOfFurnitureRequest()
    {
      Type = (LuaCSharpBridgeUtil.GetIsSceneGuild() ? 1 : 0),
      Furniture = furniture
    });
    if (!isPlay)
      return;
    Singleton<AudioManager>.GetInstance().PlayVoice(61258507);
  }

  public void SendPutAwayTheFurnitureReq(long furnitureUid, bool isPlay = true)
  {
    NetworkManager.SendProtoMessage((IMessage) new PutAwayTheFurnitureRequest()
    {
      Type = (LuaCSharpBridgeUtil.GetIsSceneGuild() ? 1 : 0),
      SeqID = furnitureUid
    });
    if (!isPlay)
      return;
    Singleton<AudioManager>.GetInstance().PlayVoice(61258508);
  }

  private void SetFurnitureListInit(GetFurnitureListResponse p)
  {
    if (p.FurnitureItemList == null || p.FurnitureItemList.Count <= 0)
      return;
    int count = p.FurnitureItemList.Count;
    if (this._decorateFurnitureEntity == null)
      this._decorateFurnitureEntity = new Dictionary<int, DecorateFurniture>(count);
    if (this._decorateFurnitureUnit == null)
      this._decorateFurnitureUnit = new Dictionary<InteractiveUnit, DecorateFurniture>(count);
    if (this._decorateCounts == null)
      this._decorateCounts = new Dictionary<int, int>(2);
    for (int index = 0; index < count; ++index)
    {
      FurnitureItem furnitureItem = p.FurnitureItemList[index];
      FurnitureBaseSht furnitureBaseSht = Singleton<ExcelDataLoader>.instance.Get<FurnitureBaseSht>(furnitureItem.FurnitureID);
      if (furnitureBaseSht != null)
      {
        int furniturePropId = furnitureItem.FurniturePropId;
        if (furniturePropId != 0)
        {
          DecorateFurniture selectFurniture;
          if (this._presetFurniture.TryGetValue(furniturePropId, out selectFurniture))
          {
            DecorateFurniture decorateFurniture = this.InitFurniture(-furniturePropId, selectFurniture, furnitureItem, furnitureItem.FurnitureID);
            if (!((UnityEngine.Object) decorateFurniture == (UnityEngine.Object) null))
            {
              this._decorateFurnitureEntity.TryAdd(-furniturePropId, decorateFurniture);
              if (!this._decorateCounts.TryAdd(decorateFurniture.FurnitureID, 1))
                ++this._decorateCounts[decorateFurniture.FurnitureID];
            }
          }
        }
        else if (furnitureItem.Pos != null && furnitureItem.Rot != null)
        {
          if (furnitureBaseSht.LinkInteractorID != 0)
            Singleton<InteractiveManager>.instance.Create(furnitureBaseSht.LinkInteractorID, Vector3.zero, Quaternion.identity, callBack: (TPS.RunTime.CreateBeObjectSuccessCallback) (beObject =>
            {
              if (!(bool) (UnityEngine.Object) beObject || !(beObject.beUnit is InteractiveUnit beUnit2))
                return;
              bool isBlueprint = furnitureItem.Param == -1L;
              DecorateFurniture decorateFurniture = this.InitFurniture(beUnit2, furnitureItem, furnitureItem.FurnitureID, isBlueprint ? 0L : furnitureItem.Param, isBlueprint);
              if ((UnityEngine.Object) decorateFurniture == (UnityEngine.Object) null)
                return;
              this._decorateFurnitureUnit.TryAdd(beUnit2, decorateFurniture);
              if (isBlueprint || this._decorateCounts.TryAdd(decorateFurniture.FurnitureID, 1))
                return;
              ++this._decorateCounts[decorateFurniture.FurnitureID];
            }));
          else
            EntityExtension.ShowCommonEntity(furnitureBaseSht.LinkResourceID, (TPSFramework.CreateBeObjectSuccessCallback) (entity =>
            {
              DecorateFurniture decorateFurniture = this.InitFurniture(entity, furnitureItem, furnitureItem.FurnitureID);
              if ((UnityEngine.Object) decorateFurniture == (UnityEngine.Object) null)
                return;
              this._decorateFurnitureEntity.TryAdd(entity.Id, decorateFurniture);
              if (this._decorateCounts.TryAdd(decorateFurniture.FurnitureID, 1))
                return;
              ++this._decorateCounts[decorateFurniture.FurnitureID];
            }));
        }
      }
    }
  }

  private DecorateFurniture InitFurniture(
    int id,
    DecorateFurniture selectFurniture,
    FurnitureItem furnitureItem,
    int furnitureID)
  {
    if (furnitureItem.Pos == null)
    {
      Vector3 position = selectFurniture.transform.position;
      Vector3 eulerAngles = selectFurniture.transform.rotation.eulerAngles;
      furnitureItem.Pos = new Vec3()
      {
        X = position.x,
        Y = position.y,
        Z = position.z
      };
      furnitureItem.Rot = new Vec3()
      {
        X = eulerAngles.x,
        Y = eulerAngles.y,
        Z = eulerAngles.z
      };
    }
    selectFurniture.FurnitureID = furnitureID;
    selectFurniture.ID = id;
    selectFurniture.FurnitureInfo = furnitureItem;
    selectFurniture.InitFurniture();
    selectFurniture.gameObject.CustomActive(true);
    selectFurniture.SetPlacementMode(this.isFreePlacement);
    if (this.IsPreview)
      selectFurniture.SetLodActive(false);
    return selectFurniture;
  }

  private DecorateFurniture InitFurniture(
    CommonEntityObject entity,
    FurnitureItem furnitureItem,
    int furnitureID)
  {
    DecorateFurniture component = entity.gameObject.GetComponent<DecorateFurniture>();
    if (!(bool) (UnityEngine.Object) component)
    {
      Debug.LogError((object) $"家具配置上缺少了DecorateFurniture组件,家具ID是:{furnitureID.ToString()},@王玮楠");
      return (DecorateFurniture) null;
    }
    component.FurnitureID = furnitureID;
    component.ID = entity.Id;
    component.FurnitureInfo = furnitureItem;
    component.InitFurniture();
    component.SetPlacementMode(this.isFreePlacement);
    if (this.IsPreview)
      component.SetLodActive(false);
    return component;
  }

  private DecorateFurniture InitFurniture(
    InteractiveUnit beUnit,
    FurnitureItem furnitureItem,
    int furnitureID,
    long deviceUId,
    bool isBlueprint = false)
  {
    DecorateFurniture component = beUnit.beObject.gameObject.GetComponent<DecorateFurniture>();
    if (!(bool) (UnityEngine.Object) component)
    {
      Debug.LogError((object) $"家具配置上缺少了DecorateFurniture组件,家具ID是:{furnitureID.ToString()},@王玮楠");
      return (DecorateFurniture) null;
    }
    component.FurnitureID = furnitureID;
    component.InteractiveUnit = beUnit;
    component.FurnitureInfo = furnitureItem;
    component.DeviceUId = deviceUId;
    component.IsBlueprint = isBlueprint;
    component.InitFurniture();
    component.SetPlacementMode(this.isFreePlacement);
    if (this.IsPreview)
      component.SetLodActive(false);
    return component;
  }

  private void SetPlacementOfFurniture(PlacementOfFurnitureResponse p)
  {
    if (p.UpdateInfo != null)
      GlobalEvent.DispatchEvent("RefreshUpdateInfoEvent", (object) p);
    if (!((UnityEngine.Object) this.SelectFurniture != (UnityEngine.Object) null))
      return;
    if (this.SelectFurniture.InteractiveUnit != null)
    {
      QuestEvent.MainSceneBuildComplete(this.SelectFurniture.InteractiveUnit.ExcelID);
      if (this._decorateFurnitureUnit == null)
        this._decorateFurnitureUnit = new Dictionary<InteractiveUnit, DecorateFurniture>(2);
      this._decorateFurnitureUnit.TryAdd(this.SelectFurniture.InteractiveUnit, this.SelectFurniture);
    }
    else
    {
      QuestEvent.MainSceneBuildComplete(0);
      if (this._decorateFurnitureEntity == null)
        this._decorateFurnitureEntity = new Dictionary<int, DecorateFurniture>(2);
      this._decorateFurnitureEntity.TryAdd(this.SelectFurniture.ID, this.SelectFurniture);
    }
    this.SelectFurniture.FurnitureInfo = p.Item;
    this.SelectFurniture.InitFurniture();
    if (this._decorateCounts == null)
      this._decorateCounts = new Dictionary<int, int>(2);
    if (p.Item.Param != -1L && !this._decorateCounts.TryAdd(this.SelectFurniture.FurnitureID, 1))
      ++this._decorateCounts[this.SelectFurniture.FurnitureID];
    this.RefreshContainerType(this.SelectFurniture, false);
    this.SelectFurniture = (DecorateFurniture) null;
    this.SelectedRoom.SetAllGridActive(true);
  }

  public bool IsCameraInConstraint()
  {
    this._awaitRoomID = 0;
    UnityEngine.Camera mainCamera = Singleton<CameraManager>.instance?.MainCamera;
    if ((UnityEngine.Object) this.DecorateCamera == (UnityEngine.Object) null || this._decorateRooms == null || (UnityEngine.Object) mainCamera == (UnityEngine.Object) null)
      return false;
    Vector3 position1 = mainCamera.transform.position;
    foreach (KeyValuePair<int, DecorateRoom> decorateRoom1 in this._decorateRooms)
    {
      DecorateRoom decorateRoom2 = decorateRoom1.Value;
      Vector3 position2 = decorateRoom2.transform.position;
      bool flag;
      if (decorateRoom2.Type == 0)
      {
        Vector3 vector3 = decorateRoom2.boxSize * 0.5f;
        flag = (double) Mathf.Abs(position1.x - position2.x) <= (double) vector3.x && (double) Mathf.Abs(position1.y - position2.y) <= (double) vector3.y && (double) Mathf.Abs(position1.z - position2.z) <= (double) vector3.z;
      }
      else
      {
        Vector3 vector3 = position1 - position2;
        flag = (double) vector3.x * (double) vector3.x + (double) vector3.z * (double) vector3.z <= (double) decorateRoom2.circleRadius * (double) decorateRoom2.circleRadius && (double) Mathf.Abs(vector3.y) <= (double) decorateRoom2.circleHeight * 0.5;
      }
      if (flag)
      {
        this._awaitRoomID = decorateRoom1.Key;
        return true;
      }
    }
    return false;
  }

  public void SetPlacementMode(int mode)
  {
    this.isFreePlacement = mode == 1;
    if ((UnityEngine.Object) this.SelectedRoom == (UnityEngine.Object) null)
      return;
    this.SelectedRoom.SetPlacementMode(this.isFreePlacement);
    List<DecorateFurniture> decorateFurnitureList;
    if (!this._roomFurniture.TryGetValue(this.SelectedRoom.decorateRoomID, out decorateFurnitureList))
      return;
    foreach (DecorateFurniture decorateFurniture in decorateFurnitureList)
      decorateFurniture.SetPlacementMode(this.isFreePlacement);
  }

  private void AddToRoomCache(DecorateFurniture fur)
  {
    if ((UnityEngine.Object) fur == (UnityEngine.Object) null)
      return;
    int curRoomId = fur.CurRoomID;
    List<DecorateFurniture> decorateFurnitureList;
    if (!this._roomFurniture.TryGetValue(curRoomId, out decorateFurnitureList))
    {
      decorateFurnitureList = new List<DecorateFurniture>(64 /*0x40*/);
      this._roomFurniture[curRoomId] = decorateFurnitureList;
    }
    if (decorateFurnitureList.Contains(fur))
      return;
    decorateFurnitureList.Add(fur);
  }

  private void RemoveFromRoomCache(DecorateFurniture fur)
  {
    List<DecorateFurniture> decorateFurnitureList;
    if ((UnityEngine.Object) fur == (UnityEngine.Object) null || !this._roomFurniture.TryGetValue(fur.CurRoomID, out decorateFurnitureList))
      return;
    decorateFurnitureList.Remove(fur);
  }

  public void DecorationPreview(bool isActive)
  {
    if (isActive == this.IsPreview)
      return;
    if (isActive)
    {
      this.IsCameraInConstraint();
      DecorateRoom decorateRoom;
      if (!this._decorateRooms.TryGetValue(this._awaitRoomID, out decorateRoom))
      {
        this._awaitRoomID = 0;
        GameEntry.Lua.ShowTips(TipType.Announcement, 0, LanguageManager.GetText(43960001));
        GameEntry.Lua.CloseUIWindow(LuaWindowConfig.DecorateBaseBagWindow);
        return;
      }
      this.IsPreview = true;
      this.SetAllFollow();
      Singleton<CameraManager>.instance.AddCameraToStack(this.DecorateCamera, Singleton<CameraManager>.instance.GetCameraStackCount() - 1);
      this.SelectedRoom = decorateRoom;
      this.SelectedRoom.SetAllGridActive(true);
      this.DecorateCameraScr.StartCameraTween(decorateRoom.decorateRoomID);
      this.SetAllLodActive(false);
      GameEntry.Lua.OpenUIWindow(LuaWindowConfig.DecorateBaseBagWindow);
    }
    else
    {
      this.IsPreview = false;
      if ((UnityEngine.Object) this.SelectFurniture != (UnityEngine.Object) null)
      {
        this.RefreshContainerType(this.SelectFurniture, false);
        this.HideEntityOrBeUnit(this.SelectFurniture);
        this.SelectFurniture = (DecorateFurniture) null;
      }
      else if ((UnityEngine.Object) this.CameraSelFurniture != (UnityEngine.Object) null)
      {
        DecorateFurniture cameraSelFurniture = this.CameraSelFurniture;
        this.CameraSelFurniture = (DecorateFurniture) null;
        cameraSelFurniture.ClearInfo();
      }
      this.SetAllLodActive(true);
      this.SelectedRoom?.SetAllGridActive(false);
      this.SelectedRoom = (DecorateRoom) null;
      this.DecorateCameraScr.ChangeDecorationMode(0);
      Singleton<CameraManager>.instance.RmvCameraToStack(this.DecorateCamera);
      LuaCSharpBridgeUtil.GameResume();
    }
    this.SetPlayerLayerMgr(isActive);
    this.SetCameraMgrActive(!isActive);
    Singleton<URPRenderManager>.instance.DecorateOutlineEnable(this.IsPreview);
  }

  public void SetFurnitureRoomID(DecorateFurniture furniture)
  {
    if ((UnityEngine.Object) this.SelectedRoom != (UnityEngine.Object) null)
    {
      furniture.CurRoomID = this.SelectedRoom.decorateRoomID;
      this.AddToRoomCache(furniture);
    }
    else
    {
      Dictionary<int, DecorateRoom> decorateRooms = this._decorateRooms;
      // ISSUE: explicit non-virtual call
      if ((decorateRooms != null ? ((decorateRooms.Count) > 0 ? 1 : 0) : 0) == 0)
        return;
      Vector3 position = furniture.transform.position;
      foreach (KeyValuePair<int, DecorateRoom> decorateRoom in this._decorateRooms)
      {
        if (decorateRoom.Value.InsideTheBox(position))
        {
          furniture.CurRoomID = decorateRoom.Key;
          this.AddToRoomCache(furniture);
          break;
        }
      }
    }
  }

  private void SetAllLodActive(bool isActive)
  {
    List<DecorateFurniture> decorateFurnitureList;
    if ((UnityEngine.Object) this.SelectedRoom == (UnityEngine.Object) null || !this._roomFurniture.TryGetValue(this.SelectedRoom.decorateRoomID, out decorateFurnitureList))
      return;
    foreach (DecorateFurniture decorateFurniture in decorateFurnitureList)
      decorateFurniture.SetLodActive(isActive);
  }

  public void ChangeDecorateFollow(DecorateFurniture furniture, int type)
  {
    List<DecorateFurniture> decorateFurnitureList;
    if ((UnityEngine.Object) furniture == (UnityEngine.Object) null || furniture.containerType == DecorateContainerType.None || !this._roomFurniture.TryGetValue(this.SelectedRoom.decorateRoomID, out decorateFurnitureList))
      return;
    foreach (DecorateFurniture decorateFurniture in decorateFurnitureList)
      decorateFurniture.RefreshFollow(furniture, type);
  }

  public void SetAllFollow()
  {
    if (!this._isFirst)
      return;
    this._isFirst = false;
    if (this._decorateFurnitureEntity != null)
    {
      foreach (DecorateFurniture decorateFurniture in this._decorateFurnitureEntity.Values)
        decorateFurniture.SetFollowId();
    }
    if (this._decorateFurnitureUnit == null)
      return;
    foreach (DecorateFurniture decorateFurniture in this._decorateFurnitureUnit.Values)
      decorateFurniture.SetFollowId();
  }

  public void ChangeDecorationMode(
    bool isActive,
    bool isPc,
    int furnitureID = 0,
    long deviceUId = 0,
    bool isBlueprint = false)
  {
    if (!(bool) (UnityEngine.Object) this.SelectedRoom)
      return;
    this.DecorateCameraScr.ChangeDecorationMode(isActive ? 2 : 1, isPc);
    if (furnitureID != 0)
    {
      FurnitureBaseSht furnitureBaseSht = Singleton<ExcelDataLoader>.instance.Get<FurnitureBaseSht>(furnitureID);
      if (furnitureBaseSht.LinkInteractorID != 0)
        Singleton<InteractiveManager>.instance.Create(furnitureBaseSht.LinkInteractorID, Vector3.zero, Quaternion.identity, callBack: (TPS.RunTime.CreateBeObjectSuccessCallback) (beObject =>
        {
          if (!((UnityEngine.Object) beObject != (UnityEngine.Object) null) || !(beObject.beUnit is InteractiveUnit beUnit2))
            return;
          this.SelectFurniture = this.InitFurniture(beUnit2, (FurnitureItem) null, furnitureID, deviceUId, isBlueprint);
          this.SelectedRoom.SetTypeGridActive(this.SelectFurniture.furnitureType, this.SelectFurniture.specialType);
          this.RefreshContainerType(this.SelectFurniture, true);
        }));
      else
        EntityExtension.ShowCommonEntity(furnitureBaseSht.LinkResourceID, (TPSFramework.CreateBeObjectSuccessCallback) (entity =>
        {
          this.SelectFurniture = this.InitFurniture(entity, (FurnitureItem) null, furnitureID);
          this.SelectedRoom.SetTypeGridActive(this.SelectFurniture.furnitureType, this.SelectFurniture.specialType);
          this.RefreshContainerType(this.SelectFurniture, true);
        }));
    }
    else
    {
      if (!((UnityEngine.Object) this.SelectFurniture != (UnityEngine.Object) null))
        return;
      this.HideEntityOrBeUnit(this.SelectFurniture);
      this.SelectFurniture = (DecorateFurniture) null;
    }
  }

  public void RefreshContainerType(DecorateFurniture furniture, bool isActive)
  {
    if ((UnityEngine.Object) this.SelectedRoom == (UnityEngine.Object) null || (UnityEngine.Object) furniture == (UnityEngine.Object) null)
      return;
    if ((UnityEngine.Object) this.SelectFurniture != (UnityEngine.Object) null && (UnityEngine.Object) this.CameraSelFurniture != (UnityEngine.Object) null)
    {
      this.CameraSelFurniture.ClearInfo();
      this.CameraSelFurniture = (DecorateFurniture) null;
    }
    List<DecorateFurniture> decorateFurnitureList;
    if (furniture.specialType == DecorateSpecialType.None || !this._roomFurniture.TryGetValue(this.SelectedRoom.decorateRoomID, out decorateFurnitureList))
      return;
    foreach (DecorateFurniture decorateFurniture in decorateFurnitureList)
    {
      if ((UnityEngine.Object) furniture != (UnityEngine.Object) decorateFurniture)
        decorateFurniture.RefreshConType(furniture, isActive);
    }
  }

  public void StartMouseLeft()
  {
    if ((bool) (UnityEngine.Object) this.SelectFurniture)
    {
      this.DecorateSelFurniture();
    }
    else
    {
      if (!(bool) (UnityEngine.Object) this.CameraSelFurniture)
        return;
      this.GetAlreadyDecorated();
    }
  }

  public void StartMouseRight()
  {
    if ((bool) (UnityEngine.Object) this.SelectFurniture)
    {
      this.CancelFurniture();
    }
    else
    {
      if (!(bool) (UnityEngine.Object) this.CameraSelFurniture)
        return;
      this.StorageFurniture();
    }
  }

  private void GetAlreadyDecorated()
  {
    this.SelectFurniture = this.CameraSelFurniture;
    this.SelectFurniture.GetAlreadyDecorated();
    this.CameraSelFurniture = (DecorateFurniture) null;
    this.SelectedRoom.SetTypeGridActive(this.SelectFurniture.furnitureType, this.SelectFurniture.specialType);
    this.RefreshContainerType(this.SelectFurniture, true);
    this.ChangeDecorateFollow(this.SelectFurniture, 0);
    Singleton<AudioManager>.GetInstance().PlayVoice(61258509);
  }

  private void StorageFurniture()
  {
    DecorateFurniture selFurniture = this.CameraSelFurniture;
    GameEntry.Lua.ShowTips(TipType.CommonTips, 0, LanguageManager.GetText(43850199), (Action) (() =>
    {
      if (!(bool) (UnityEngine.Object) selFurniture)
        return;
      this.SendPutAwayTheFurnitureReq(selFurniture.FurnitureInfo.SeqID);
      this._productionManager?.SendProductionItemChangeReq(selFurniture.FurnitureInfo.Param);
      this.HideEntityOrBeUnit(selFurniture);
      this.CameraSelFurniture = (DecorateFurniture) null;
      this.ChangeDecorateFollow(selFurniture, 2);
    }), (Action) (() => { }));
  }

  public bool IsAlreadyDecorated()
  {
    return (bool) (UnityEngine.Object) this.SelectFurniture && this.SelectFurniture.IsAlreadyDecorated();
  }

  public void ResetDecoratePos()
  {
    if (!(bool) (UnityEngine.Object) this.SelectFurniture)
      return;
    if (this.IsAlreadyDecorated())
      this.SelectFurniture.ResetDecoratePos();
    else
      this.HideEntityOrBeUnit(this.SelectFurniture);
    this.RefreshContainerType(this.SelectFurniture, false);
    this.SelectFurniture = (DecorateFurniture) null;
    this.SelectedRoom.SetAllGridActive(true);
  }

  public void SetFurnitureRot(float rot) => this.SelectFurniture?.SetRotation(rot);

  public void DecorateSelFurniture()
  {
    if (this.SelectFurniture.IsDecorate())
    {
      this.SendPlacementOfFurnitureReq(this.SelectFurniture.GetFurnitureInfo());
      this.SelectFurniture.SetFollowId();
      if (!this.SelectFurniture.IsAlreadyDecorated())
        return;
      this.ChangeDecorateFollow(this.SelectFurniture, 1);
    }
    else
      GameEntry.Lua.ShowTips(TipType.Announcement, 0, LanguageManager.GetText(this.SelectFurniture.HasBarrier() ? 43850200 : 43960001));
  }

  public void CancelFurniture()
  {
    if (!((UnityEngine.Object) this.SelectFurniture != (UnityEngine.Object) null))
      return;
    if (this.SelectFurniture.IsAlreadyDecorated())
    {
      GameEntry.Lua.ShowTips(TipType.CommonTips, 0, LanguageManager.GetText(43850199), (Action) (() =>
      {
        this.SendPutAwayTheFurnitureReq(this.SelectFurniture.FurnitureInfo.SeqID);
        this._productionManager?.SendProductionItemChangeReq(this.SelectFurniture.FurnitureInfo.Param);
        this.RefreshContainerType(this.SelectFurniture, false);
        this.HideEntityOrBeUnit(this.SelectFurniture);
        this.ChangeDecorateFollow(this.SelectFurniture, 2);
        this.SelectFurniture = (DecorateFurniture) null;
        this.SelectedRoom.SetAllGridActive(true);
      }), (Action) (() => { }));
    }
    else
    {
      this.RefreshContainerType(this.SelectFurniture, false);
      this.HideEntityOrBeUnit(this.SelectFurniture);
      this.SelectFurniture = (DecorateFurniture) null;
      this.SelectedRoom.SetAllGridActive(true);
    }
  }

  private void HideEntityOrBeUnit(DecorateFurniture selectFurniture)
  {
    if ((UnityEngine.Object) selectFurniture != (UnityEngine.Object) null)
    {
      if (selectFurniture.InteractiveUnit != null)
      {
        InteractiveUnit interactiveUnit = selectFurniture.InteractiveUnit;
        if (this._decorateFurnitureUnit != null && this._decorateFurnitureUnit.ContainsKey(interactiveUnit))
        {
          this._decorateFurnitureUnit.Remove(interactiveUnit);
          int num;
          if (this._decorateCounts.TryGetValue(selectFurniture.FurnitureID, out num) && num > 0)
            --this._decorateCounts[selectFurniture.FurnitureID];
        }
        if ((bool) (UnityEngine.Object) interactiveUnit.beObject)
        {
          EntityUnit linkEntity = interactiveUnit.beObject.GetLinkEntity();
          interactiveUnit.OnDestroy();
          linkEntity?.SetDestroyed();
        }
      }
      else if (selectFurniture.ID != 0)
      {
        if (this._decorateFurnitureEntity != null && this._decorateFurnitureEntity.ContainsKey(selectFurniture.ID))
        {
          this._decorateFurnitureEntity.Remove(selectFurniture.ID);
          int num;
          if (this._decorateCounts.TryGetValue(selectFurniture.FurnitureID, out num) && num > 0)
            --this._decorateCounts[selectFurniture.FurnitureID];
          if (selectFurniture.FurnitureInfo != null && selectFurniture.FurnitureInfo.FurniturePropId != 0)
            selectFurniture.gameObject.CustomActive(false);
        }
        EntityExtension.HideEntityWithLoading(selectFurniture.ID);
      }
    }
    this.RemoveFromRoomCache(selectFurniture);
  }

  public bool IsShowFurBuildBtn()
  {
    return (UnityEngine.Object) this.CameraSelFurniture != (UnityEngine.Object) null && this.CameraSelFurniture.IsBlueprint;
  }

  public int ShowPlacementType()
  {
    if ((UnityEngine.Object) this.CameraSelFurniture != (UnityEngine.Object) null)
      return 1;
    return (UnityEngine.Object) this.SelectFurniture != (UnityEngine.Object) null ? 2 : 0;
  }

  public void OpenFurBuildWindow()
  {
    if ((UnityEngine.Object) this.CameraSelFurniture == (UnityEngine.Object) null || !this.CameraSelFurniture.IsBlueprint)
      return;
    this._SelGuildInteractive = this.CameraSelFurniture.InteractiveUnit;
    GameEntry.Lua.OpenUIWindow(LuaWindowConfig.GuildFurBuildWindow);
  }

  public void SetFirstRotation()
  {
    if (!((UnityEngine.Object) this.SelectFurniture != (UnityEngine.Object) null))
      return;
    this.SelectFurniture.SetFirstRotation();
  }

  public int GetFurnitureCount(int furnitureID)
  {
    int num;
    return this._decorateCounts != null && this._decorateCounts.TryGetValue(furnitureID, out num) ? num : 0;
  }

  private void SetPlayerLayerMgr(bool ignore)
  {
    int layer = LayerMask.NameToLayer("MiniMap_Door");
    int layer2 = 0;
    for (int length = this._layerCached.Length; layer2 < length; ++layer2)
    {
      if (!ignore)
        Physics.IgnoreLayerCollision(layer, layer2, this._layerCached[layer2]);
      else
        Physics.IgnoreLayerCollision(layer, layer2, false);
    }
    Transform playerCanvas = Singleton<SkillUIManager>.GetInstance().GetPlayerCanvas();
    if (!(bool) (UnityEngine.Object) playerCanvas)
      return;
    playerCanvas.gameObject.CustomActive(!ignore);
  }

  private void SetCameraMgrActive(bool isActive)
  {
    UnityEngine.Camera mainCamera = Singleton<CameraManager>.instance.MainCamera;
    if ((UnityEngine.Object) mainCamera == (UnityEngine.Object) null)
      return;
    Opsive.UltimateCharacterController.Camera.CameraController component = mainCamera.GetComponent<Opsive.UltimateCharacterController.Camera.CameraController>();
    if ((UnityEngine.Object) component != (UnityEngine.Object) null)
      component.enabled = isActive;
    this.DecorateCamera.gameObject.CustomActive(!isActive);
  }

  public int GetSelRoomId()
  {
    DecorateRoom selectedRoom = this.SelectedRoom;
    return selectedRoom == null ? 0 : selectedRoom.decorateRoomID;
  }

  public InteractiveUnit SelGuildInteractive
  {
    get => this._SelGuildInteractive;
    set => this._SelGuildInteractive = value;
  }

  public FurnitureItem GetGuildFurnitureItem()
  {
    DecorateFurniture decorateFurniture;
    return this.SelGuildInteractive != null && this._decorateFurnitureUnit.TryGetValue(this.SelGuildInteractive, out decorateFurniture) ? decorateFurniture.FurnitureInfo : (FurnitureItem) null;
  }

  public void SetGuildFurnitureItem(FurnitureItem item)
  {
    DecorateFurniture decorateFurniture;
    if (this.SelGuildInteractive == null || !this._decorateFurnitureUnit.TryGetValue(this.SelGuildInteractive, out decorateFurniture) || decorateFurniture.FurnitureInfo.SeqID != item.SeqID)
      return;
    decorateFurniture.FurnitureInfo = item;
    decorateFurniture.SetActiveGhostMat(false);
    if (!this._decorateCounts.TryAdd(item.FurnitureID, 1))
      ++this._decorateCounts[item.FurnitureID];
    this.SelGuildInteractive = (InteractiveUnit) null;
  }

  public void SetSelectUnit(InteractiveUnit selectUnit)
  {
    DecorateFurniture decorateFurniture;
    if (this._productionManager == null || this._decorateFurnitureUnit == null || !this._decorateFurnitureUnit.TryGetValue(selectUnit, out decorateFurniture))
      return;
    this._productionManager.SelectDeviceID = decorateFurniture.FurnitureInfo.Param;
  }

  public ProductionDevice GetSelectProduction()
  {
    return this._productionManager != null ? this._productionManager.GetProductionDevices(this._productionManager.SelectDeviceID) : (ProductionDevice) null;
  }

  public ProductionDevice GetProductionDevices(long deviceUId)
  {
    return this._productionManager?.GetProductionDevices(deviceUId);
  }

  public int GetCurrentFactoryLv()
  {
    ProductionManager productionManager = this._productionManager;
    return productionManager == null ? 1 : productionManager.Level;
  }

  public bool IsPutDeviceMax()
  {
    if (this._productionManager != null)
    {
      int currentFactoryLv = this.GetCurrentFactoryLv();
      int putCount = this.GetPutCount();
      ProductionFactorySht productionFactorySht;
      if (this._productionManager.FactoryShtDic.TryGetValue(currentFactoryLv, out productionFactorySht))
        return putCount >= productionFactorySht.MaxLimitNum;
    }
    return true;
  }

  public List<ProductionDevice> GetAssignDeviceList(int deviceID)
  {
    List<ProductionDevice> assignDeviceList = this._productionManager?.GetAssignDeviceList(deviceID, this._decorateFurnitureUnit);
    return assignDeviceList != null && assignDeviceList.Count > 0 ? assignDeviceList : (List<ProductionDevice>) null;
  }

  public int[] GetWorkAndMaxCount(int deviceID)
  {
    int[] counts = new int[2];
    return this._productionManager?.GetWorkAndMaxCount(deviceID, counts) ?? counts;
  }

  public int GetPutCount()
  {
    int putCount = 0;
    if (this._decorateFurnitureUnit != null)
    {
      foreach (DecorateFurniture decorateFurniture in this._decorateFurnitureUnit.Values)
      {
        if ((UnityEngine.Object) decorateFurniture != (UnityEngine.Object) null && decorateFurniture.DeviceUId != 0L)
          ++putCount;
      }
    }
    return putCount;
  }

  public void SendProductionClaimReq(long deviceUId)
  {
    this._productionManager?.SendProductionClaimReq(deviceUId);
  }

  public void RefreshEntity(long deviceUId, InteractiveUnit selectUnit)
  {
    if (selectUnit == null)
      return;
    this._productionManager?.RefreshEntity(deviceUId, selectUnit);
  }

  public List<ProductionDevice> GetAllDeviceList() => this._productionManager?.GetAllDeviceList();

  public void EnterSwitch()
  {
    Singleton<CameraManager>.instance.AddCameraToStack(this.DecorateCamera, Singleton<CameraManager>.instance.GetCameraStackCount() - 1);
    this.SetCameraMgrActive(false);
  }

  public void ChangeSelectScene(int belongTag)
  {
    this._decorateSwitchManager?.ChangeSelectScene(this.DecorateCamera.transform, belongTag);
  }

  public void ChangeSelectFurniture(int decorateSwitchID)
  {
    this._decorateSwitchManager?.ChangeSelectFurniture(decorateSwitchID);
  }

  public int GetCurrentSwitchID(int belongTag)
  {
    DecorateSwitchManager decorateSwitchManager = this._decorateSwitchManager;
    return decorateSwitchManager == null ? 0 : decorateSwitchManager.GetCurrentSwitchID(belongTag);
  }

  public int[] GetSwitchIDs() => this._decorateSwitchManager?.GetSwitchIDs();

  public void ExitSwitch()
  {
    Singleton<CameraManager>.instance.RmvCameraToStack(this.DecorateCamera);
    this.SetCameraMgrActive(true);
  }
}

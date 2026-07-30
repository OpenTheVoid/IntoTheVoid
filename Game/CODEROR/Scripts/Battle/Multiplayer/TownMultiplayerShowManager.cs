// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Multiplayer.TownMultiplayerShowManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using MEC;
using Protos;
using System;
using System.Collections.Generic;
using TPS.Lua;
using TPS.Net;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.Battle.Multiplayer;

public class TownMultiplayerShowManager
{
  private Dictionary<BeUnit, int> NetworkInteractDic = new Dictionary<BeUnit, int>(4);
  private Dictionary<int, BeUnit> NetworkInteractDic2 = new Dictionary<int, BeUnit>(4);
  private List<int> InteractOptions = new List<int>(4);
  private string SceneRoomID;
  private int selectUID;
  private int frame;
  private Camera cam;

  public TownMultiplayerShowManager() => this.AddEvent();

  public void Update()
  {
    if (this.frame <= 0)
    {
      this.frame = 5;
      this.RefreshSelectInfo();
    }
    else
      --this.frame;
  }

  public void SetSceneRoomID(string sceneRoomID) => this.SceneRoomID = sceneRoomID;

  private void AddEvent()
  {
    GlobalEvent.AddEvent((Enum) NetRspType.CreateTownInteractiveResponse, (EventHandle) (resp =>
    {
      if (!(resp[0] is CreateTownInteractiveResponse interactiveResponse2))
        return;
      this.CreateInteract(interactiveResponse2.TownInteractiveInfo);
    }));
    GlobalEvent.AddEvent((Enum) NetRspType.TownAllInteractivePush, (EventHandle) (resp =>
    {
      TownAllInteractivePush p = resp[0] as TownAllInteractivePush;
      if (p == null)
        return;
      bool flag = false;
      int num = 0;
      for (int count = p.TownInteractiveList.Count; num < count; ++num)
      {
        TownInteractiveInfo townInteractive = p.TownInteractiveList[num];
        this.CreateInteract(townInteractive);
        if (!townInteractive.Type.StringIsNull())
          flag = true;
      }
      if (!flag)
        return;
      Timing.CallDelayed(0.1f, (Action) (() =>
      {
        if (this.NetworkInteractDic == null || this.NetworkInteractDic.Count <= 0)
          return;
        this.DelayTrigger(p);
      }));
    }));
    GlobalEvent.AddEvent((Enum) NetRspType.TownSingleInteractivePush, (EventHandle) (resp =>
    {
      if (!(resp[0] is TownSingleInteractivePush singleInteractivePush2))
        return;
      switch (singleInteractivePush2.Type)
      {
        case 0:
          this.CreateInteract(singleInteractivePush2.TownInteractiveInfo);
          break;
        case 1:
          this.OperatorInteract(singleInteractivePush2.TownInteractiveInfo);
          break;
        case 2:
          this.DeleteInteract(singleInteractivePush2.TownInteractiveInfo);
          break;
      }
    }));
  }

  private void RemoveEvent()
  {
    GlobalEvent.RemoveEvent((Enum) NetRspType.CreateTownInteractiveResponse);
    GlobalEvent.RemoveEvent((Enum) NetRspType.TownAllInteractivePush);
    GlobalEvent.RemoveEvent((Enum) NetRspType.TownSingleInteractivePush);
  }

  public void OnDestroy()
  {
    this.RemoveEvent();
    foreach (KeyValuePair<BeUnit, int> keyValuePair in this.NetworkInteractDic)
    {
      if (!keyValuePair.Key.isDestroyed)
        keyValuePair.Key.OnDestroy();
    }
    this.NetworkInteractDic.Clear();
    this.NetworkInteractDic2.Clear();
    this.selectUID = 0;
    GlobalEvent.DispatchEvent("MultiplayerTownSelectInfo");
  }

  private void DelayTrigger(TownAllInteractivePush p)
  {
    int num = 0;
    for (int count = p.TownInteractiveList.Count; num < count; ++num)
      this.OperatorInteract(p.TownInteractiveList[num]);
  }

  private PlayerPosition GetPlayerPosInfo(Vector3 vector3)
  {
    return new PlayerPosition()
    {
      X = vector3.x,
      Y = vector3.y,
      Z = vector3.z
    };
  }

  public void TownInteractCreate(int levelID, Vector3 bornPos, Quaternion rot)
  {
    NetworkManager.SendProtoMessage((IMessage) new CreateTownInteractiveRequest()
    {
      SceneRoomID = this.SceneRoomID,
      InteractiveLevelID = levelID,
      Pos = this.GetPlayerPosInfo(bornPos),
      Rot = this.GetPlayerPosInfo(rot.eulerAngles)
    });
  }

  public void TownInteractOperate(BeUnit beUnit, EntityTriggerType eType)
  {
    int num;
    if (!this.NetworkInteractDic.TryGetValue(beUnit, out num))
      return;
    NetworkManager.SendProtoMessage((IMessage) new ChangeTownInteractiveRequest()
    {
      SceneRoomID = this.SceneRoomID,
      InteractiveUID = num,
      Type = eType.ToString()
    });
    if (this.InteractOptions.Contains(num))
      return;
    this.InteractOptions.Add(num);
  }

  public void TownInteractDelete(BeUnit beUnit)
  {
    int key;
    if (!this.NetworkInteractDic.TryGetValue(beUnit, out key))
      return;
    this.NetworkInteractDic.Remove(beUnit);
    this.NetworkInteractDic2.Remove(key);
    if (!this.InteractOptions.Contains(key))
      return;
    NetworkManager.SendProtoMessage((IMessage) new DeleteTownInteractiveRequest()
    {
      SceneRoomID = this.SceneRoomID,
      InteractiveUID = key
    });
  }

  public int GetInteractCount() => this.NetworkInteractDic.Count;

  private void CreateInteract(TownInteractiveInfo info)
  {
    if (this.NetworkInteractDic2.ContainsKey(info.InteractiveUID))
      return;
    Vector3 bornPos = new Vector3(info.Pos.X, info.Pos.Y, info.Pos.Z);
    Quaternion rot = Quaternion.Euler(new Vector3(info.Rot.X, info.Rot.Y, info.Rot.Z));
    InteractiveUnit key = Singleton<InteractiveManager>.instance.Create(info.InteractiveLevelID, bornPos, rot);
    if (key == null)
      return;
    this.NetworkInteractDic.Add((BeUnit) key, info.InteractiveUID);
    this.NetworkInteractDic2.Add(info.InteractiveUID, (BeUnit) key);
    this.OperatorInteract(info);
  }

  private void OperatorInteract(TownInteractiveInfo info)
  {
    EntityTriggerType result;
    BeUnit beUnit;
    if (info.Type.StringIsNull() || !Enum.TryParse<EntityTriggerType>(info.Type, out result) || !this.NetworkInteractDic2.TryGetValue(info.InteractiveUID, out beUnit) || !(beUnit is InteractiveUnit interactiveUnit) || !(bool) (UnityEngine.Object) interactiveUnit.beObject)
      return;
    EntityUnit linkEntity = interactiveUnit.beObject.GetLinkEntity();
    if (linkEntity == null)
      return;
    linkEntity.TriggerEvent(result, true);
    if (this.InteractOptions.Contains(info.InteractiveUID))
      return;
    this.InteractOptions.Add(info.InteractiveUID);
  }

  private void DeleteInteract(TownInteractiveInfo info)
  {
    BeUnit key;
    if (!this.NetworkInteractDic2.TryGetValue(info.InteractiveUID, out key))
      return;
    this.NetworkInteractDic.Remove(key);
    this.NetworkInteractDic2.Remove(info.InteractiveUID);
    if (this.InteractOptions.Contains(info.InteractiveUID))
    {
      this.InteractOptions.Remove(info.InteractiveUID);
    }
    else
    {
      if (!(key is InteractiveUnit interactiveUnit) || !(bool) (UnityEngine.Object) interactiveUnit.beObject)
        return;
      EntityUnit linkEntity = interactiveUnit.beObject.GetLinkEntity();
      key.OnDestroy();
      linkEntity?.SetDestroyed();
    }
  }

  public void UnRegisterObj(PlayerUnit unit)
  {
    if (unit.NetworkedId != this.selectUID)
      return;
    this.selectUID = 0;
    GlobalEvent.DispatchEvent("MultiplayerTownSelectInfo");
  }

  private void RefreshSelectInfo()
  {
    if ((UnityEngine.Object) this.cam == (UnityEngine.Object) null)
      this.cam = Camera.main;
    SelfObject characterObj = Singleton<CharacterManager>.instance.CharacterObj;
    if (characterObj.IsNull() || characterObj.transform.IsNull() || (UnityEngine.Object) this.cam == (UnityEngine.Object) null)
      return;
    RaycastHit hitInfo;
    if (Physics.Raycast(new Ray(this.cam.transform.position, this.cam.transform.forward), out hitInfo))
    {
      GameObject gameObject = hitInfo.collider.gameObject;
      if (gameObject.name == "HurtCollider" && (UnityEngine.Object) gameObject.transform.parent != (UnityEngine.Object) null)
      {
        Transform parent = (bool) (UnityEngine.Object) gameObject.transform.parent ? gameObject.transform.parent : (Transform) null;
        CharacterObject component = !(bool) (UnityEngine.Object) parent || !(bool) (UnityEngine.Object) parent.parent ? (CharacterObject) null : parent.parent.GetComponent<CharacterObject>();
        if ((bool) (UnityEngine.Object) component && component.beUnit.IsNetworkedPlayer() && this.GetIsShow(characterObj.transform, component.transform))
        {
          ItemData itemDataByCharacter = Singleton<LevelManager>.instance.GetCharaItemDataByCharacter((BeUnit) component.beUnit);
          if (itemDataByCharacter != null)
          {
            if (itemDataByCharacter.NetworkedId == this.selectUID)
              return;
            this.selectUID = itemDataByCharacter.NetworkedId;
            GlobalEvent.DispatchEvent("MultiplayerTownSelectInfo", (object) itemDataByCharacter);
            return;
          }
        }
      }
    }
    if (this.selectUID == 0)
      return;
    this.selectUID = 0;
    GlobalEvent.DispatchEvent("MultiplayerTownSelectInfo");
  }

  private bool GetIsShow(Transform myTransform, Transform playerTransform)
  {
    return (double) (int) Mathf.Abs(Vector3.Distance(myTransform.position, playerTransform.position)) <= 8.0;
  }
}

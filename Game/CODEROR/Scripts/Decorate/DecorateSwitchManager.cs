// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Decorate.DecorateSwitchManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Protos;
using System;
using System.Collections.Generic;
using TPS.Net;
using TPS.RunTime;
using TPSData;
using TPSFramework;
using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.Decorate;

public class DecorateSwitchManager
{
  private int[] _switchIDs;
  public int SelectBelongTag;
  private Dictionary<int, int> _entityIDDic;

  public void Init()
  {
    this._switchIDs = (int[]) GameConfigUtilities.DecorateSwitchDefault.Clone();
    this._entityIDDic = new Dictionary<int, int>(this._switchIDs.Length);
    this.RegisterEvent();
    this.GetDecorateInfoListRequest();
  }

  public void Clear()
  {
    this.UnRegisterEvent();
    this._entityIDDic?.Clear();
    this._entityIDDic = (Dictionary<int, int>) null;
  }

  private void RegisterEvent()
  {
    GlobalEvent.AddEvent((Enum) NetRspType.GetDecorateInfoListResponse, (EventHandle) (resp =>
    {
      if (!(resp[0] is GetDecorateInfoListResponse infoListResponse2))
        return;
      RepeatedField<DecorateInfo> decorateInfoList = infoListResponse2.DecorateInfoList;
      int num = 0;
      for (int count = decorateInfoList.Count; num < count; ++num)
      {
        if (decorateInfoList[num].Id != 0)
          this._switchIDs[decorateInfoList[num].BelongTag - 1] = decorateInfoList[num].Id;
      }
      this.RefreshAllEntity();
    }));
    GlobalEvent.AddEvent((Enum) NetRspType.ChangeDecorateResponse, (EventHandle) (resp =>
    {
      if (!(resp[0] is ChangeDecorateResponse decorateResponse2) || decorateResponse2.UpdateInfo == null)
        return;
      GlobalEvent.DispatchEvent("RefreshUpdateInfoEvent", (object) decorateResponse2);
    }));
  }

  public void UnRegisterEvent()
  {
    GlobalEvent.RemoveEvent((Enum) NetRspType.GetDecorateInfoListResponse);
    GlobalEvent.RemoveEvent((Enum) NetRspType.ChangeDecorateResponse);
  }

  public void GetDecorateInfoListRequest()
  {
    string roomOwner = Singleton<RoomManagerDemo>.instance.GetRoomOwner();
    NetworkManager.SendProtoMessage((IMessage) new Protos.GetDecorateInfoListRequest()
    {
      UID = roomOwner
    });
  }

  public void ChangeDecorateRequest(int id, int belongTag)
  {
    NetworkManager.SendProtoMessage((IMessage) new Protos.ChangeDecorateRequest()
    {
      Id = id,
      BelongTag = belongTag
    });
  }

  public void RefreshAllEntity()
  {
    int index = 0;
    for (int length = this._switchIDs.Length; index < length; ++index)
      this.CreateSingleEntity(this._switchIDs[index], index + 1);
  }

  public void CreateSingleEntity(int id, int belongTag)
  {
    if (!this._entityIDDic.TryAdd(id, 0))
      return;
    EntityExtension.ShowCommonEntity(Singleton<ExcelDataLoader>.instance.Get<DecorateSwitchSht>(id).LinkResourceID, (TPSFramework.CreateBeObjectSuccessCallback) (entity =>
    {
      if (!this._entityIDDic.ContainsKey(id))
      {
        EntityExtension.HideEntityWithLoading(entity.Id);
      }
      else
      {
        this._entityIDDic[id] = entity.Id;
        float[] decorateSwitchSetPos = GameConfigUtilities.DecorateSwitchSetPos;
        float[] decorateSwitchSetRot = GameConfigUtilities.DecorateSwitchSetRot;
        int index = (belongTag - 1) * 3;
        Quaternion quaternion = Quaternion.Euler(new Vector3(decorateSwitchSetRot[index], decorateSwitchSetRot[index + 1], decorateSwitchSetRot[index + 2]));
        entity.transform.rotation = quaternion;
        entity.transform.position = new Vector3(decorateSwitchSetPos[index], decorateSwitchSetPos[index + 1], decorateSwitchSetPos[index + 2]);
      }
    }));
  }

  public int[] GetSwitchIDs() => this._switchIDs;

  public void HideSingleEntity(int id)
  {
    if (!this._entityIDDic.Remove(id, out int uid) || uid == 0)
      return;
    EntityExtension.HideEntityWithLoading(uid);
  }

  public void ChangeSelectScene(Transform decorateTrans, int belongTag)
  {
    this.SelectBelongTag = belongTag;
    int index = (belongTag - 1) * 3;
    float[] decorateSwitchCamPos = GameConfigUtilities.DecorateSwitchCamPos;
    float[] decorateSwitchCamRot = GameConfigUtilities.DecorateSwitchCamRot;
    Quaternion quaternion = Quaternion.Euler(new Vector3(decorateSwitchCamRot[index], decorateSwitchCamRot[index + 1], decorateSwitchCamRot[index + 2]));
    decorateTrans.rotation = quaternion;
    decorateTrans.position = new Vector3(decorateSwitchCamPos[index], decorateSwitchCamPos[index + 1], decorateSwitchCamPos[index + 2]);
  }

  public void ChangeSelectFurniture(int decorateSwitchID)
  {
    this.HideSingleEntity(this._switchIDs[this.SelectBelongTag - 1]);
    this._switchIDs[this.SelectBelongTag - 1] = decorateSwitchID;
    this.CreateSingleEntity(decorateSwitchID, this.SelectBelongTag);
    this.ChangeDecorateRequest(decorateSwitchID, this.SelectBelongTag);
  }

  public int GetCurrentSwitchID(int belongTag) => this._switchIDs[belongTag - 1];
}

// Decompiled with JetBrains decompiler
// Type: TPS.Net.CityMsgProcessor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Protos;
using System;
using TPS.RunTime;



#nullable disable
namespace TPS.Net;

[ResProcessor]
public class CityMsgProcessor
{
  [ResMethod]
  private void GetCityNodeInfosResponseCB(CityNodeInfosResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.CityNodeInfosResponse, (object) response);
  }

  [ResMethod]
  private void SetNodeHiddenResponseCB(SetNodeHiddenResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.SetNodeHiddenResponse, (object) response);
  }

  [ResMethod]
  private void GetSettleDataResponseCB(SettleDataResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.SettleDataResponse, (object) response);
  }

  [ResMethod]
  private void IngameInteractionChangeResponseCB(IngameInteractionChangeResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.IngameInteractionChangeResponse, (object) response);
  }

  [ResMethod]
  private void GetLevelBeginResponseCB(LevelBeginResponse response)
  {
    Singleton<LevelManager>.instance.RecLevelBeginRes(response);
  }

  [ResMethod]
  private void GetLevelEnemyDropResponseCB(LevelEnemyDropResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.LevelEnemyDropResponse, (object) response);
  }

  [ResMethod]
  private void LevelResourceResponse(Protos.LevelResourceResponse response)
  {
    Singleton<LevelManager>.instance.RecLevelResourceRes(response);
  }

  [ResMethod]
  private void GetStalkerDropResponseCB(StalkerDropResponse response)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<StalkerDropResponse>(NetRspType.StalkerDropResponse.ToString(), response);
  }

  [ResMethod]
  private void SetStalkerWeightResponseCB(CheatStalkerWeightSetResponse response)
  {
    Singleton<LevelManager>.instance.SetCurrentStalkerWeight(response.Weight);
  }
}

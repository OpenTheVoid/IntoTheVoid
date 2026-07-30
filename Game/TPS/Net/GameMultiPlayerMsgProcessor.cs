// Decompiled with JetBrains decompiler
// Type: TPS.Net.GameMultiPlayerMsgProcessor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Protos;
using System;

#nullable disable
namespace TPS.Net;

[ResProcessor]
public class GameMultiPlayerMsgProcessor
{
  [ResMethod]
  private void InviteJoinSceneRoomResponseCB(InviteJoinSceneRoomResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.InviteJoinSceneRoomResponse, (object) response);
  }

  [ResMethod]
  private void InviteJoinSceneRoomPushCB(InviteJoinSceneRoomPush response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.InviteJoinSceneRoomPush, (object) response);
  }

  [ResMethod]
  private void InviteJoinBackSceneRoomPushCB(InviteJoinBackSceneRoomPush response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.InviteJoinBackSceneRoomPush, (object) response);
  }

  [ResMethod]
  private void SceneCreateGameRoomPushCB(SceneCreateGameRoomPush response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.SceneCreateGameRoomPush, (object) response);
  }

  [ResMethod]
  private void GetSceneRoomListResponseCB(GetSceneRoomListResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.GetSceneRoomListResponse, (object) response);
  }

  [ResMethod]
  private void JoinSceneRoomPosResponseCB(JoinSceneRoomPosResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.JoinSceneRoomPosResponse, (object) response);
  }

  [ResMethod]
  private void SceneRoomPlayerWeaponPlacementPushCB(SceneRoomPlayerWeaponPlacementPush response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.SceneRoomPlayerWeaponPlacementPush, (object) response);
  }

  [ResMethod]
  private void SceneRoomStatusPushCB(SceneRoomStatusPush response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.SceneRoomStatusPush, (object) response);
  }

  [ResMethod]
  private void LeaveSceneRoomPushCB(LeaveSceneRoomPush response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.LeaveSceneRoomPush, (object) response);
  }

  [ResMethod]
  private void EnterSceneRoomResponseCB(EnterSceneRoomResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.EnterSceneRoomResponse, (object) response);
  }

  [ResMethod]
  private void SceneRoomPlayerStatusPushCB(SceneRoomPlayerStatusPush response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.SceneRoomPlayerStatusPush, (object) response);
  }

  [ResMethod]
  private void InviteJoinBackSceneRoomResponseCB(InviteJoinBackSceneRoomResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.InviteJoinBackSceneRoomResponse, (object) response);
  }

  [ResMethod]
  private void SceneInteractiveStatusAllPushCB(SceneInteractiveStatusAllPush response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.SceneInteractiveStatusAllPush, (object) response);
  }

  [ResMethod]
  private void SceneInteractiveStatusChangePushCB(SceneInteractiveStatusChangePush response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.SceneInteractiveStatusChangePush, (object) response);
  }

  [ResMethod]
  private void CreateTownInteractiveResponseCB(CreateTownInteractiveResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.CreateTownInteractiveResponse, (object) response);
  }

  [ResMethod]
  private void TownAllInteractivePushCB(TownAllInteractivePush response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.TownAllInteractivePush, (object) response);
  }

  [ResMethod]
  private void TownSingleInteractivePushCB(TownSingleInteractivePush response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.TownSingleInteractivePush, (object) response);
  }

  [ResMethod]
  private void LeaveSceneRoomResponseCB(LeaveSceneRoomResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.LeaveSceneRoomResponse, (object) response);
  }

  [ResMethod]
  private void JoinSceneRoomResponseCB(JoinSceneRoomResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.JoinSceneRoomResponse, (object) response);
  }

  [ResMethod]
  private void StatusResponseCB(StatusResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.StatusResponse, (object) response);
  }

  [ResMethod]
  private void CreateSceneRoomResponseCB(CreateSceneRoomResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.CreateSceneRoomResponse, (object) response);
  }

  [ResMethod]
  [NotReflect]
  private void FrameUpdateCB(FrameUpdate response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.FrameUpdate, (object) response);
  }

  [ResMethod]
  private void SceneGameSettleDataPushCB(SceneGameSettleDataPush response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.SceneGameSettleDataPush, (object) response);
  }

  [ResMethod]
  private void ScenePlayerActionPushCB(ScenePlayerActionPush response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ScenePlayerActionPush, (object) response);
  }
}

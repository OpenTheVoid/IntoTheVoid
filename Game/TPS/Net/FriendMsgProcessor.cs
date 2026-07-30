// Decompiled with JetBrains decompiler
// Type: TPS.Net.FriendMsgProcessor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Protos;
using System;

#nullable disable
namespace TPS.Net;

[ResProcessor]
public class FriendMsgProcessor
{
  [ResMethod]
  private void SearchUserResponseCB(SearchUserResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.SearchUserResponse, (object) response);
  }

  [ResMethod]
  private void GetFriendListResponseCB(GetFriendListResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.GetFriendListResponse, (object) response);
  }

  [ResMethod]
  private void AddFriendResponseCB(AddFriendResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.AddFriendResponse, (object) response);
  }

  [ResMethod]
  private void FriendRequestPushResponseCB(FriendRequestPushResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.FriendRequestPushResponse, (object) response);
  }

  [ResMethod]
  private void AcceptFriendResponseCB(AcceptFriendResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.AcceptFriendResponse, (object) response);
  }

  [ResMethod]
  private void NewFriendPushResponseCB(NewFriendPushResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.NewFriendPushResponse, (object) response);
  }

  [ResMethod]
  private void RemoveFriendResponseCB(RemoveFriendResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.RemoveFriendResponse, (object) response);
  }

  [ResMethod]
  private void BlockFriendResponseCB(BlockFriendResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.BlockFriendResponse, (object) response);
  }

  [ResMethod]
  private void UnblockFriendResponseCB(UnblockFriendResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.UnblockFriendResponse, (object) response);
  }

  [ResMethod]
  private void GetRecentlyTeamPlayersResponseCB(GetRecentlyTeamPlayersResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.GetRecentlyTeamPlayersResponse, (object) response);
  }

  [ResMethod]
  private void SetFriendNotesResponseCB(SetFriendNotesResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.SetFriendNotesResponse, (object) response);
  }

  [ResMethod]
  private void GetFriendNotesResponseCB(GetFriendNotesResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.GetFriendNotesResponse, (object) response);
  }
}

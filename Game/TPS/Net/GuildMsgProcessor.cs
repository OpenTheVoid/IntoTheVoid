// Decompiled with JetBrains decompiler
// Type: TPS.Net.GuildMsgProcessor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Protos;
using System;

#nullable disable
namespace TPS.Net;

[ResProcessor]
public class GuildMsgProcessor
{
  [ResMethod]
  private void LoadGuildInfoResponseCB(LoadGuildInfoResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.LoadGuildInfoResponse, (object) response);
  }

  [ResMethod]
  private void GetGuildListResponseCB(GetGuildListResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.GetGuildListResponse, (object) response);
  }

  [ResMethod]
  private void SearchGuildInfoResponseCB(SearchGuildInfoResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.SearchGuildInfoResponse, (object) response);
  }

  [ResMethod]
  private void GetGuildMembersResponseCB(GetGuildMembersResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.GetGuildMembersResponse, (object) response);
  }

  [ResMethod]
  private void CreateGuildResponseCB(CreateGuildResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.CreateGuildResponse, (object) response);
  }

  [ResMethod]
  private void GetApplyGuildMemberListResponseCB(GetApplyGuildMemberListResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.GetApplyGuildMemberListResponse, (object) response);
  }

  [ResMethod]
  private void ApplyJoinGuildResponseCB(ApplyJoinGuildResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ApplyJoinGuildResponse, (object) response);
  }

  [ResMethod]
  private void ExitGuildResponseCB(ExitGuildResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ExitGuildResponse, (object) response);
  }

  [ResMethod]
  private void GetGuildRecordResponseCB(GetGuildRecordResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.GetGuildRecordResponse, (object) response);
  }

  [ResMethod]
  private void OperateGuildResponseCB(OperateGuildResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.OperateGuildResponse, (object) response);
  }

  [ResMethod]
  private void OperateGuildPushCB(OperateGuildPush response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.OperateGuildPush, (object) response);
  }

  [ResMethod]
  private void GetGuildItemListResponseCB(GetGuildItemListResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.GetGuildItemListResponse, (object) response);
  }

  [ResMethod]
  private void DonateGuildResponseCB(DonateGuildResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.DonateGuildResponse, (object) response);
  }

  [ResMethod]
  private void GetGuildDonateRecordResponseCB(GetGuildDonateRecordResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.GetGuildDonateRecordResponse, (object) response);
  }

  [ResMethod]
  private void GetGuildRepairListResponseCB(GetGuildRepairListResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.GetGuildRepairListResponse, (object) response);
  }

  [ResMethod]
  private void GuildRepairResponseCB(GuildRepairResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.GuildRepairResponse, (object) response);
  }

  [ResMethod]
  private void GuildRepairInfoPushCB(GuildRepairInfoPush response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.GuildRepairInfoPush, (object) response);
  }

  [ResMethod]
  private void GetGuildPointInfoResponseCB(GetGuildPointInfoResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.GetGuildPointInfoResponse, (object) response);
  }

  [ResMethod]
  private void GetGuildPointRewardResponseCB(GetGuildPointRewardResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.GetGuildPointRewardResponse, (object) response);
  }

  [ResMethod]
  private void GetGuildPointRankResponseCB(GetGuildPointRankResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.GetGuildPointRankResponse, (object) response);
  }

  [ResMethod]
  private void GMAddGuildPointResponseCB(GMAddGuildPointResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.GMAddGuildPointResponse, (object) response);
  }

  [ResMethod]
  private void GuildQuestRewardResponseCB(GuildQuestRewardResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.GuildQuestRewardResponse, (object) response);
  }

  [ResMethod]
  private void GuildSueResponseCB(GuildSueResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.GuildSueResponse, (object) response);
  }

  [ResMethod]
  private void GuildQuestDataPushCB(GuildQuestDataPush response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.GuildQuestDataPush, (object) response);
  }

  [ResMethod]
  private void GetGuildResearchInfoResponseCB(GetGuildResearchInfoResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.GetGuildResearchInfoResponse, (object) response);
  }

  [ResMethod]
  private void GuildResearchResponseCB(GuildResearchResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.GuildResearchResponse, (object) response);
  }

  [ResMethod]
  private void GuildResearchBuyResponseCB(GuildResearchBuyResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.GuildResearchBuyResponse, (object) response);
  }

  [ResMethod]
  private void GetGuildFurnitureBuildInfoResponseCB(GetGuildFurnitureBuildInfoResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.GetGuildFurnitureBuildInfoResponse, (object) response);
  }

  [ResMethod]
  private void GuildFurnitureBuildResponseCB(GuildFurnitureBuildResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.GuildFurnitureBuildResponse, (object) response);
  }

  [ResMethod]
  private void FurnitureInfoChangePushCB(GuildFurnitureInfoChangePush response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.GuildFurnitureInfoChangePush, (object) response);
  }

  [ResMethod]
  private void GMGuildRepairResponseCB(GMGuildRepairResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.GMGuildRepairResponse, (object) response);
  }
}

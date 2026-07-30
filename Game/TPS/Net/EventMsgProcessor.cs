// Decompiled with JetBrains decompiler
// Type: TPS.Net.EventMsgProcessor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Protos;
using System;

#nullable disable
namespace TPS.Net;

[ResProcessor]
public class EventMsgProcessor
{
  [ResMethod]
  private void EventListResponseCB(EventListResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.EventListResponse, (object) response);
  }

  [ResMethod]
  private void SevenDayCheckInfoResponseCB(SevenDaysCheckInfoResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.SevenDaysCheckInfoResponse, (object) response);
  }

  [ResMethod]
  private void SevenDaysCheckRewardResponseCB(SevenDaysCheckRewardResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.SevenDaysCheckRewardResponse, (object) response);
  }

  [ResMethod]
  private void RoadSRankIncentiveInfoResponseCB(RoadSRankIncentiveInfoResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.RoadSRankIncentiveInfoResponse, (object) response);
  }

  [ResMethod]
  private void RoadSRankIncentiveRewardResponseCB(RoadSRankIncentiveRewardResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.RoadSRankIncentiveRewardResponse, (object) response);
  }

  [ResMethod]
  private void ReservationRewardInfoResponseCB(ReservationRewardInfoResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ReservationRewardInfoResponse, (object) response);
  }

  [ResMethod]
  private void ReservationRewardResponseCB(ReservationRewardResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ReservationRewardResponse, (object) response);
  }

  [ResMethod]
  private void SocialMediaSharedInfoResponseCB(SocialMediaSharedInfoResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.SocialMediaSharedInfoResponse, (object) response);
  }

  [ResMethod]
  private void SocialMediaShareResponseCB(SocialMediaShareResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.SocialMediaShareResponse, (object) response);
  }

  [ResMethod]
  private void SocialMediaRewardResponseCB(SocialMediaRewardResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.SocialMediaRewardResponse, (object) response);
  }

  [ResMethod]
  private void NoobBookInfoResponseCB(NoobBookInfoResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.NoobBookInfoResponse, (object) response);
  }

  [ResMethod]
  private void NoobBookItemPushResponseCB(NoobBookItemPushResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.NoobBookItemPushResponse, (object) response);
  }

  [ResMethod]
  private void NoobBookItemsRewardResponseCB(NoobBookItemsRewardResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.NoobBookItemsRewardResponse, (object) response);
  }

  [ResMethod]
  private void MainNoobBookRewardResponseCB(MainNoobBookRewardResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.MainNoobBookRewardResponse, (object) response);
  }

  [ResMethod]
  private void RivenShopInfoResponseCB(RivenShopInfoResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.RivenShopInfoResponse, (object) response);
  }

  [ResMethod]
  private void RivenShopRefreshCheckResponseCB(RivenShopRefreshCheckResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.RivenShopRefreshCheckResponse, (object) response);
  }

  [ResMethod]
  private void EventChangeInfoResponseCB(EventChangeInfoResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.EventChangeInfoResponse, (object) response);
  }

  [ResMethod]
  private void AirEventInfoResponseCB(AirTypeEventInfoResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.AirTypeEventInfoResponse, (object) response);
  }

  [ResMethod]
  private void EventSingCheckInfoResponseCB(EventSingCheckInfoResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.EventSingCheckInfoResponse, (object) response);
  }

  [ResMethod]
  private void EventSingCheckRewardResponseCB(EventSingCheckRewardResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.EventSingCheckRewardResponse, (object) response);
  }

  [ResMethod]
  private void EventChangePushCB(EventChangePush response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.EventChangePush, (object) response);
  }

  [ResMethod]
  private void AirEventInfoPushCB(AirTypeEventInfoPush response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.AirTypeEventInfoPush, (object) response);
  }

  [ResMethod]
  private void StageEventInfoResponseCB(StageEventInfoResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.StageEventInfoResponse, (object) response);
  }

  [ResMethod]
  private void StageMissionRewardResponseCB(StageMissionRewardResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.StageMissionRewardResponse, (object) response);
  }

  [ResMethod]
  private void StageEventInfoPushCB(StageEventInfoPush response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.StageEventInfoPush, (object) response);
  }

  [ResMethod]
  private void StageEventTagPushCB(StageEventTagPush response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.StageEventTagPush, (object) response);
  }

  [ResMethod]
  private void EventMilestoneInfoResponseCB(EventMilestoneInfoResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.EventMilestoneInfoResponse, (object) response);
  }

  [ResMethod]
  private void EventMilestoneInfoPushCB(EventMilestoneInfoPush response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.EventMilestoneInfoPush, (object) response);
  }

  [ResMethod]
  private void EventBountyInfoResponseCB(EventBountyInfoResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.EventBountyInfoResponse, (object) response);
  }

  [ResMethod]
  private void EventAcceptBountyResponseCB(EventAcceptBountyResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.EventAcceptBountyResponse, (object) response);
  }

  [ResMethod]
  private void EventPickRandomBountyResponseCB(EventPickRandomBountyResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.EventPickRandomBountyResponse, (object) response);
  }

  [ResMethod]
  private void EventBountyTagPushCB(EventBountyTagPush response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.EventBountyTagPush, (object) response);
  }

  [ResMethod]
  private void EventBountyRewardResponseCB(EventBountyRewardResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.EventBountyRewardResponse, (object) response);
  }

  [ResMethod]
  private void GetMilestoneRewardResponseCB(GetMilestoneRewardResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.GetMilestoneRewardResponse, (object) response);
  }

  [ResMethod]
  private void EventCancelBountyResponseCB(EventCancelBountyResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.EventCancelBountyResponse, (object) response);
  }

  [ResMethod]
  private void SystemBoostInfoResponseCB(SystemBoostInfoResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.SystemBoostInfoResponse, (object) response);
  }

  [ResMethod]
  private void EventChooseMileTypeResponseCB(EventChooseMileTypeResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.EventChooseMileTypeResponse, (object) response);
  }

  [ResMethod]
  private void EventRedPointRefreshCheckResponseCB(EventRedPointRefreshCheckResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.EventRedPointRefreshCheckResponse, (object) response);
  }

  [ResMethod]
  private void CheatAddBountyResponseCB(CheatAddBountyResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.CheatAddBountyResponse, (object) response);
  }

  [ResMethod]
  private void LoginDeviceInfoResponseCB(LoginDeviceInfoResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.LoginDeviceInfoResponse, (object) response);
  }

  [ResMethod]
  private void LoginDevicePickResponseCB(LoginDevicePickResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.LoginDevicePickResponse, (object) response);
  }

  [ResMethod]
  private void GetMilestoneJoinRewardResponseCB(GetMilestoneJoinRewardResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.GetMilestoneJoinRewardResponse, (object) response);
  }
}

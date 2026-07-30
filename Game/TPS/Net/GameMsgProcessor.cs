// Decompiled with JetBrains decompiler
// Type: TPS.Net.GameMsgProcessor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CityInteractants;
using Protos;
using System;
using TPS.RunTime;

#nullable disable
namespace TPS.Net;

[ResProcessor]
public class GameMsgProcessor
{
  [ResMethod]
  private void GetEntryResponseCB(EntryResponse response)
  {
    if (AutoReconnectController.IsOpen)
      NetworkManager.ChangeNetState(NetworkState.EntryConnected);
    GlobalEvent.DispatchEvent((Enum) NetRspType.EntryResponse, (object) response);
  }

  [ResMethod]
  private void MonthPassCheckResponseCB(MonthPassCheckResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.MonthPassCheckResponse, (object) response);
  }

  [ResMethod]
  private void SetCurrentSquadResponseCB(SetCurrentSquadResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.SetCurrentSquadResponse, (object) response);
  }

  [ResMethod]
  private void GetPlayerDataResponseCB(PlayerDataResponse response)
  {
    NetworkManager.ChangeNetState(NetworkState.EntryConnected);
    GlobalEvent.DispatchEvent((Enum) NetRspType.PlayerDataResponse, (object) response);
  }

  [ResMethod]
  private void GetCurrencyPushResponseCB(CurrencyPushResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.CurrencyPushResponse, (object) response);
  }

  [ResMethod]
  private void GetChangeWeaponResponseCB(ChangeWeaponResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ChangeWeaponResponse, (object) response);
  }

  [ResMethod]
  private void GetChangeSquadInfoResponseCB(CharacterSquadInfoResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.CharacterSquadInfoResponse, (object) response);
  }

  [ResMethod]
  private void GetChangeSquadResponseCB(ChangeSquadResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ChangeSquadResponse, (object) response);
  }

  [ResMethod]
  private void NameSquadResponseCB(NameSquadResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.NameSquadResponse, (object) response);
  }

  [ResMethod]
  private void TowerSquadInfoResponseCB(TowerSquadInfoResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.TowerSquadInfoResponse, (object) response);
  }

  [ResMethod]
  private void SetTowerSquadNameResponseCB(SetTowerSquadNameResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.SetTowerSquadNameResponse, (object) response);
  }

  [ResMethod]
  private void SetTowerSquadResponseCB(SetTowerSquadResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.SetTowerSquadResponse, (object) response);
  }

  [ResMethod]
  private void SetCurrentTowerSquadResponseCB(SetCurrentTowerSquadResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.SetCurrentTowerSquadResponse, (object) response);
  }

  [ResMethod]
  private void LoadTowerResponseCB(LoadTowerResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.LoadTowerResponse, (object) response);
  }

  [ResMethod]
  private void UnloadTowerResponseCB(UnloadTowerResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.UnloadTowerResponse, (object) response);
  }

  [ResMethod]
  private void ExaminationReadyTimestampResponseCB(ExaminationReadyTimestampResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ExaminationReadyTimestampResponse, (object) response);
  }

  [ResMethod]
  private void ExaminationSettleResponseCB(ExaminationSettleResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ExaminationSettleResponse, (object) response);
  }

  [ResMethod]
  private void GetAtlasInfoResponseCB(GetAtlasInfoResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.GetAtlasInfoResponse, (object) response);
  }

  [ResMethod]
  private void GetEnemyKillInfoResponseCB(GetEnemyKillInfoResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.GetEnemyKillInfoResponse, (object) response);
  }

  [ResMethod]
  private void GetLibraryDataResponseCB(GetLibraryDataResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.GetLibraryDataResponse, (object) response);
  }

  [ResMethod]
  private void BackPackResponseCB(BackPackListResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.BackPackListResponse, (object) response);
  }

  [ResMethod]
  private void GetItemLockResponseCB(ItemLockResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ItemLockResponse, (object) response);
  }

  [ResMethod]
  private void AddBackItemResponseCB(AddBackItemResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.AddBackItemResponse, (object) response);
  }

  [ResMethod]
  private void BagItemProcessResponseCB(BagItemProcessResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.BagItemProcessResponse, (object) response);
  }

  [ResMethod]
  private void UseBackItemResponseCB(UseBackItemResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.UseBackItemResponse, (object) response);
  }

  [ResMethod]
  private void CraftResponseCB(CraftResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.CraftResponse, (object) response);
  }

  [ResMethod]
  private void CraftListResponseCB(CraftListResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.CraftListResponse, (object) response);
  }

  [ResMethod]
  private void CraftAccelerateResponseCB(CraftAccelerateResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.CraftAccelerateResponse, (object) response);
  }

  [ResMethod]
  private void CraftCancelResponseCB(CraftCancelResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.CraftCancelResponse, (object) response);
  }

  [ResMethod]
  private void CraftClaimResponseCB(CraftClaimResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.CraftClaimResponse, (object) response);
  }

  [ResMethod]
  private void MRItemCompletedRankResponseCB(MRItemCompletedRankResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.MRItemCompletedRankResponse, (object) response);
  }

  [ResMethod]
  private void PlayerCheckResponseCB(PlayerCheckResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.PlayerCheckResponse, (object) response);
  }

  [ResMethod]
  private void PlayerCheckChooseOptionalBoxResponseCB(PlayerCheckChooseOptionalBoxResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.PlayerCheckChooseOptionalBoxResponse, (object) response);
  }

  [ResMethod]
  private void GetCurrentShowCharacterResponseCB(GetCurrentShowCharacterResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.GetCurrentShowCharacterResponse, (object) response);
  }

  [ResMethod]
  private void SetCurrentShowCharacterResponseCB(SetCurrentShowCharacterResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.SetCurrentShowCharacterResponse, (object) response);
  }

  [ResMethod]
  private void FeatureResponseCB(FeatureResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.FeatureResponse, (object) response);
  }

  [ResMethod]
  private void KickPushResponseCB(KickPushResponse response)
  {
    AutoReconnectController.IsOpen = false;
    string str;
    GameEntry.Lua.ShowErrorCodeTips(response.Err.Metadata.TryGetValue("banned_timestamp", out str) ? str : string.Empty, int.Parse(response.Err.Code), (Action) (() => Singleton<CharacterManager>.instance.ReLoginToLaunch()));
  }

  [ResMethod]
  private void InteractionStateListResponseCB(InteractionStateListResponse response)
  {
    Singleton<NPCStateDataService>.GetInstance().InteractionStateListResponse(response);
    GlobalEvent.DispatchEvent((Enum) NetRspType.InteractionStateListResponse, (object) response);
  }

  [ResMethod]
  private void WellingInfoResponseCB(WellingInfoResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.WellingInfoResponse, (object) response);
  }

  [ResMethod]
  private void WellingPointRewardResponseCB(WellingPointRewardResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.WellingPointRewardResponse, (object) response);
  }

  [ResMethod]
  private void ItemDropWorldPoolResponseCB(ItemDropWorldPoolResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ItemDropWorldPoolResponse, (object) response);
  }

  [ResMethod]
  private void TalentTreeInfoResponseCB(TalentTreeInfoResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.TalentTreeInfoResponse, (object) response);
  }

  [ResMethod]
  private void UnlockTalentResponseCB(UnlockTalentResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.UnlockTalentResponse, (object) response);
  }

  [ResMethod]
  private void RogueSquadInfoResponseCB(RogueSquadInfoResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.RogueSquadInfoResponse, (object) response);
  }

  [ResMethod]
  private void ChangeRogueSquadResponseCB(ChangeRogueSquadResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ChangeRogueSquadResponse, (object) response);
  }

  [ResMethod]
  private void NpcExchangeInfoResponseCB(NpcExchangeInfoResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.NpcExchangeInfoResponse, (object) response);
  }

  [ResMethod]
  private void NpcExchangeResponseCB(NpcExchangeResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.NpcExchangeResponse, (object) response);
  }

  [ResMethod]
  private void WheelInfoResponseCB(WheelInfoResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.WheelInfoResponse, (object) response);
  }

  [ResMethod]
  private void SetWheelItemResponseCB(SetWheelItemResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.SetWheelItemResponse, (object) response);
  }

  [ResMethod]
  private void ActivationInfoResponseCB(ActivationInfoResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ActivationInfoResponse, (object) response);
  }

  [ResMethod]
  private void ActivationTagPushResponseCB(ActivationTagPushResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ActivationTagPushResponse, (object) response);
  }

  [ResMethod]
  private void ActivationTaskCompleteResponseCB(ActivationTaskCompleteResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ActivationTaskCompleteResponse, (object) response);
  }

  [ResMethod]
  private void ActivationRewardResponseCB(ActivationRewardResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ActivationRewardResponse, (object) response);
  }

  [ResMethod]
  private void AnnouncementInfoResponseCB(AnnouncementInfoResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.AnnouncementInfoResponse, (object) response);
  }

  [ResMethod]
  private void BroadcastInfoResponseCB(BroadcastInfoResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.BroadcastInfoResponse, (object) response);
  }

  [ResMethod]
  private void BroadcastPushResponseCB(BroadcastPushResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.BroadcastPushResponse, (object) response);
  }

  [ResMethod]
  private void FeedbackResponseCB(FeedbackResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.FeedbackResponse, (object) response);
  }

  [ResMethod]
  private void WeaponRackInfoResponseCB(WeaponRackInfoResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.WeaponRackInfoResponse, (object) response);
  }

  [ResMethod]
  private void WeaponRackLoadResponseCB(WeaponRackLoadResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.WeaponRackLoadResponse, (object) response);
  }

  [ResMethod]
  private void WeaponRackUnloadResponseCB(WeaponRackUnloadResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.WeaponRackUnloadResponse, (object) response);
  }

  [ResMethod]
  private void CubeUpgradeResponseCB(CubeUpgradeResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.CubeUpgradeResponse, (object) response);
  }

  [ResMethod]
  private void SpecialLevelNoticePushCB(SpecialLevelNoticePush response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.SpecialLevelNoticePush, (object) response);
  }

  [ResMethod]
  private void SpecialLevelInfoResponseCB(SpecialLevelInfoResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.SpecialLevelInfoResponse, (object) response);
  }

  [ResMethod]
  private void WeeklyQuestNoticePushCB(WeeklyQuestNoticePush response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.WeeklyQuestNoticePush, (object) response);
  }

  [ResMethod]
  private void WeeklyQuestInfoResponseCB(WeeklyQuestInfoResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.WeeklyQuestInfoResponse, (object) response);
  }

  [ResMethod]
  private void WeeklyQuestRefreshCheckResponseCB(WeeklyQuestRefreshCheckResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.WeeklyQuestRefreshCheckResponse, (object) response);
  }

  [ResMethod]
  private void ExchangeItemResponseCB(ExchangeItemResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ExchangeItemResponse, (object) response);
  }

  [ResMethod]
  private void GetFriendSettingResponseCB(GetFriendSettingResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.GetFriendSettingResponse, (object) response);
  }

  [ResMethod]
  private void SetFriendSettingResponseCB(SetFriendSettingResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.SetFriendSettingResponse, (object) response);
  }

  [ResMethod]
  private void NewYearInfoResponseCB(NewYearInfoResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.NewYearInfoResponse, (object) response);
  }

  [ResMethod]
  private void NewYearInfoPushCB(NewYearInfoPush response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.NewYearInfoPush, (object) response);
  }

  [ResMethod]
  private void RedeemResponseCB(RedeemResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.RedeemResponse, (object) response);
  }

  [ResMethod]
  private void LogOffResponseCB(LogOffResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.LogOffResponse, (object) response);
  }

  [ResMethod]
  private void EventNextDayPushCB(EventNextDayPush response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.EventNextDayPush, (object) response);
  }

  [ResMethod]
  private void ReportTokenResponseCB(ReportTokenResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ReportTokenResponse, (object) response);
  }

  [ResMethod]
  private void CurrencyExchangeResponseCB(CurrencyExchangeResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.CurrencyExchangeResponse, (object) response);
  }

  [ResMethod]
  private void SetFrameFavoriteResponseCB(SetFrameFavoriteResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.SetFrameFavoriteResponse, (object) response);
  }

  [ResMethod]
  private void ChangeFrameSkinResponseCB(ChangeFrameSkinResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ChangeFrameSkinResponse, (object) response);
  }

  [ResMethod]
  private void SkinChangeAccessoryResponseCB(SkinChangeAccessoryResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.SkinChangeAccessoryResponse, (object) response);
  }

  [ResMethod]
  private void SkinChangeColorResponseCB(SkinChangeColorResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.SkinChangeColorResponse, (object) response);
  }

  [ResMethod]
  private void GetAnnouncementResponseCB(GetAnnouncementResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.GetAnnouncementResponse, (object) response);
  }

  [ResMethod]
  private void OverrideStrikeInfoResponseCB(OverrideStrikeInfoResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.OverrideStrikeInfoResponse, (object) response);
  }

  [ResMethod]
  private void OverrideStrikeRefreshPushCB(OverrideStrikeRefreshPush response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.OverrideStrikeRefreshPush, (object) response);
  }

  [ResMethod]
  private void OverrideStrikeRefreshCheckResponseCB(OverrideStrikeRefreshCheckResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.OverrideStrikeRefreshCheckResponse, (object) response);
  }

  [ResMethod]
  private void AddQuestPoolPushCB(AddQuestPoolPush response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.AddQuestPoolPush, (object) response);
  }

  [ResMethod]
  private void FeatureChangePushCB(FeatureChangePush response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.FeatureChangePush, (object) response);
  }

  [ResMethod]
  private void PlayerDataUpdatePushCB(PlayerDataUpdatePush response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.PlayerDataUpdatePush, (object) response);
  }

  [ResMethod]
  private void MarketOrderAttentionListResponseCB(MarketOrderAttentionListResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.MarketOrderAttentionListResponse, (object) response);
  }

  [ResMethod]
  private void MarketOrderAttendResponseCB(MarketOrderAttendResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.MarketOrderAttendResponse, (object) response);
  }

  [ResMethod]
  private void MarketOrderUnfollowResponseCB(MarketOrderUnfollowResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.MarketOrderUnfollowResponse, (object) response);
  }

  [ResMethod]
  private void MarketAuctionAttentionListResponseCB(MarketAuctionAttentionListResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.MarketAuctionAttentionListResponse, (object) response);
  }

  [ResMethod]
  private void MarketAuctionAttendResponseCB(MarketAuctionAttendResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.MarketAuctionAttendResponse, (object) response);
  }

  [ResMethod]
  private void MarketAuctionUnfollowResponseCB(MarketAuctionUnfollowResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.MarketAuctionUnfollowResponse, (object) response);
  }

  [ResMethod]
  private void AlertEventInfoResponseCB(AlertEventInfoResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.AlertEventInfoResponse, (object) response);
  }

  [ResMethod]
  private void AlertEventPushCB(AlertEventPush response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.AlertEventPush, (object) response);
  }

  [ResMethod]
  private void AlertEventRefreshCheckResponseCB(AlertEventRefreshCheckResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.AlertEventRefreshCheckResponse, (object) response);
  }

  [ResMethod]
  private void SendPhoneVerificationCodeResponseCB(SendPhoneVerificationCodeResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.SendPhoneVerificationCodeResponse, (object) response);
  }

  [ResMethod]
  private void GetPhoneNumberBindInfoResponseCB(GetPhoneNumberBindInfoResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.GetPhoneNumberBindInfoResponse, (object) response);
  }

  [ResMethod]
  private void BindPhoneNumberResponseCB(BindPhoneNumberResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.BindPhoneNumberResponse, (object) response);
  }

  [ResMethod]
  private void UnBindPhoneNumberResponseCB(UnBindPhoneNumberResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.UnBindPhoneNumberResponse, (object) response);
  }

  [ResMethod]
  private void GetPhoneNumberBindRewardResponseCB(GetPhoneNumberBindRewardResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.GetPhoneNumberBindRewardResponse, (object) response);
  }

  [ResMethod]
  private void RoadSRankBreakResponseCB(RoadSRankBreakResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.RoadSRankBreakResponse, (object) response);
  }

  [ResMethod]
  private void RoadSRankBreakProgressResponseCB(RoadSRankBreakProgressResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.RoadSRankBreakProgressResponse, (object) response);
  }

  [ResMethod]
  private void ChangeFrameSkinAccessoryColorResponseCB(
    ChangeFrameSkinAccessoryColorResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.ChangeFrameSkinAccessoryColorResponse, (object) response);
  }

  [ResMethod]
  private void GetPersonalizationDataResponseCB(GetPersonalizationDataResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.GetPersonalizationDataResponse, (object) response);
  }

  [ResMethod]
  private void PersonalizationDataMsgPushCB(PersonalizationDataMsgPush response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.PersonalizationDataMsgPush, (object) response);
  }

  [ResMethod]
  private void TimedItemRefreshResponseCB(TimedItemRefreshResponse response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.TimedItemRefreshResponse, (object) response);
  }

  [ResMethod]
  private void SquadChangePushCB(SquadChangePush response)
  {
    GlobalEvent.DispatchEvent((Enum) NetRspType.SquadChangePush, (object) response);
  }
}

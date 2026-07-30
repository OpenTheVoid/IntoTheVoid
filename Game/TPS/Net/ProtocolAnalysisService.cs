// Decompiled with JetBrains decompiler
// Type: TPS.Net.ProtocolAnalysisService
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Protos;
using System;
using System.Collections.Generic;

#nullable disable
namespace TPS.Net;

public class ProtocolAnalysisService
{
  private static readonly Dictionary<string, MessageParser> MessageTypeMap = new Dictionary<string, MessageParser>()
  {
    {
      "1",
      (MessageParser) BackPackListResponse.Parser
    },
    {
      "2",
      (MessageParser) EntryResponse.Parser
    },
    {
      "3",
      (MessageParser) SetCurrentSquadResponse.Parser
    },
    {
      "4",
      (MessageParser) AddBackItemResponse.Parser
    },
    {
      "5",
      (MessageParser) BagItemProcessResponse.Parser
    },
    {
      "6",
      (MessageParser) PlayerDataResponse.Parser
    },
    {
      "gate.CurrencyDataPush",
      (MessageParser) CurrencyPushResponse.Parser
    },
    {
      "8",
      (MessageParser) ChangeWeaponResponse.Parser
    },
    {
      "9",
      (MessageParser) CharacterSquadInfoResponse.Parser
    },
    {
      "10",
      (MessageParser) ChangeSquadResponse.Parser
    },
    {
      "11",
      (MessageParser) ItemLockResponse.Parser
    },
    {
      "13",
      (MessageParser) CityNodeInfosResponse.Parser
    },
    {
      "14",
      (MessageParser) SettleDataResponse.Parser
    },
    {
      "15",
      (MessageParser) ModLvUpResponse.Parser
    },
    {
      "16",
      (MessageParser) ModChangeResponse.Parser
    },
    {
      "17",
      (MessageParser) ModUnloadResponse.Parser
    },
    {
      "18",
      (MessageParser) CheatUnlockCityResponse.Parser
    },
    {
      "19",
      (MessageParser) UseBackItemResponse.Parser
    },
    {
      "20",
      (MessageParser) QuestListResponse.Parser
    },
    {
      "gate.QuestPushResponse",
      (MessageParser) QuestPushResponse.Parser
    },
    {
      "22",
      (MessageParser) QuestRewardResponse.Parser
    },
    {
      "gate.QuestRefreshPushResponse",
      (MessageParser) QuestRefreshPushResponse.Parser
    },
    {
      "24",
      (MessageParser) ShopBuyResponse.Parser
    },
    {
      "gate.ShopRefreshPushResponse",
      (MessageParser) ShopRefreshPushResponse.Parser
    },
    {
      "26",
      (MessageParser) PlayerCheckResponse.Parser
    },
    {
      "27",
      (MessageParser) BattleQuestRewardResponse.Parser
    },
    {
      "28",
      (MessageParser) ExaminationReadyTimestampResponse.Parser
    },
    {
      "29",
      (MessageParser) ExaminationSettleResponse.Parser
    },
    {
      "30",
      (MessageParser) CheatAddMRResponse.Parser
    },
    {
      "31",
      (MessageParser) CraftResponse.Parser
    },
    {
      "32",
      (MessageParser) CraftListResponse.Parser
    },
    {
      "33",
      (MessageParser) CraftAccelerateResponse.Parser
    },
    {
      "34",
      (MessageParser) CheatAddEquipmentExpResponse.Parser
    },
    {
      "35",
      (MessageParser) CraftCancelResponse.Parser
    },
    {
      "36",
      (MessageParser) CraftClaimResponse.Parser
    },
    {
      "37",
      (MessageParser) CheatPlayerLvUpResponse.Parser
    },
    {
      "38",
      (MessageParser) CheatGraduateResponse.Parser
    },
    {
      "39",
      (MessageParser) TrackTaskResponse.Parser
    },
    {
      "40",
      (MessageParser) CancelTrackTaskResponse.Parser
    },
    {
      "41",
      (MessageParser) GetAtlasInfoResponse.Parser
    },
    {
      "42",
      (MessageParser) UseRewardChestItemResponse.Parser
    },
    {
      "43",
      (MessageParser) CheatAddRewardChestResponse.Parser
    },
    {
      "44",
      (MessageParser) SetQuestStepsResponse.Parser
    },
    {
      "45",
      (MessageParser) CheatSetQuestResponse.Parser
    },
    {
      "46",
      (MessageParser) ChooseQuestRewardResponse.Parser
    },
    {
      "47",
      (MessageParser) GetCurrentShowCharacterResponse.Parser
    },
    {
      "48",
      (MessageParser) SetCurrentShowCharacterResponse.Parser
    },
    {
      "49",
      (MessageParser) QuestTagStatResponse.Parser
    },
    {
      "50",
      (MessageParser) SetNodeHiddenResponse.Parser
    },
    {
      "51",
      (MessageParser) NameSquadResponse.Parser
    },
    {
      "52",
      (MessageParser) ItemTrackListResponse.Parser
    },
    {
      "53",
      (MessageParser) TrackItemResponse.Parser
    },
    {
      "54",
      (MessageParser) CancelTrackItemResponse.Parser
    },
    {
      "55",
      (MessageParser) MailFetchResponse.Parser
    },
    {
      "56",
      (MessageParser) MailReadResponse.Parser
    },
    {
      "57",
      (MessageParser) MailReceiveResponse.Parser
    },
    {
      "58",
      (MessageParser) MailDeleteResponse.Parser
    },
    {
      "59",
      (MessageParser) SendMessageResponse.Parser
    },
    {
      "gate.MessagePushResponse",
      (MessageParser) MessagePushResponse.Parser
    },
    {
      "61",
      (MessageParser) GetHistoryMessageResponse.Parser
    },
    {
      "62",
      (MessageParser) ReportMessageResponse.Parser
    },
    {
      "63",
      (MessageParser) SearchUserResponse.Parser
    },
    {
      "64",
      (MessageParser) GetFriendListResponse.Parser
    },
    {
      "65",
      (MessageParser) AddFriendResponse.Parser
    },
    {
      "66",
      (MessageParser) AcceptFriendResponse.Parser
    },
    {
      "gate.NewFriendPushResponse",
      (MessageParser) NewFriendPushResponse.Parser
    },
    {
      "68",
      (MessageParser) RemoveFriendResponse.Parser
    },
    {
      "69",
      (MessageParser) BlockFriendResponse.Parser
    },
    {
      "70",
      (MessageParser) UnblockFriendResponse.Parser
    },
    {
      "gate.FriendRequestPushResponse",
      (MessageParser) FriendRequestPushResponse.Parser
    },
    {
      "72",
      (MessageParser) GetRecentChatPlayerResponse.Parser
    },
    {
      "73",
      (MessageParser) ShopInfoResponse.Parser
    },
    {
      "74",
      (MessageParser) GrowthRebateGetResponse.Parser
    },
    {
      "gate.KickPushResponse",
      (MessageParser) KickPushResponse.Parser
    },
    {
      "76",
      (MessageParser) CheatSetSliceResponse.Parser
    },
    {
      "77",
      (MessageParser) ReceiveQuestRewardResponse.Parser
    },
    {
      "78",
      (MessageParser) GetProfileResponse.Parser
    },
    {
      "79",
      (MessageParser) SetProfileCharacterResponse.Parser
    },
    {
      "80",
      (MessageParser) SetAvatarResponse.Parser
    },
    {
      "81",
      (MessageParser) SetNicknameResponse.Parser
    },
    {
      "gate.ItemTrackPushResponse",
      (MessageParser) ItemTrackPushResponse.Parser
    },
    {
      "83",
      (MessageParser) FeatureResponse.Parser
    },
    {
      "84",
      (MessageParser) GetLibraryDataResponse.Parser
    },
    {
      "85",
      (MessageParser) ModRevealResponse.Parser
    },
    {
      "86",
      (MessageParser) ModRecastResponse.Parser
    },
    {
      "87",
      (MessageParser) ModCastResponse.Parser
    },
    {
      "88",
      (MessageParser) AddQuestPoolResponse.Parser
    },
    {
      "89",
      (MessageParser) GetEnemyKillInfoResponse.Parser
    },
    {
      "game.game.LogPushRequest",
      (MessageParser) LogPushResponse.Parser
    },
    {
      "91",
      (MessageParser) AchievementListResponse.Parser
    },
    {
      "92",
      (MessageParser) AchievementRewardResponse.Parser
    },
    {
      "93",
      (MessageParser) InteractionStateListResponse.Parser
    },
    {
      "gate.AchievementPushResponse",
      (MessageParser) AchievementPushResponse.Parser
    },
    {
      "95",
      (MessageParser) ServerTagListResponse.Parser
    },
    {
      "gate.ServerTagPushResponse",
      (MessageParser) ServerTagPushResponse.Parser
    },
    {
      "97",
      (MessageParser) QuestConditionAchievementPushResponse.Parser
    },
    {
      "98",
      (MessageParser) CheatSignInResponse.Parser
    },
    {
      "99",
      (MessageParser) SkinChangeColorResponse.Parser
    },
    {
      "100",
      (MessageParser) PolarizationResponse.Parser
    },
    {
      "101",
      (MessageParser) QuestStartResponse.Parser
    },
    {
      "102",
      (MessageParser) MRItemCompletedRankResponse.Parser
    },
    {
      "103",
      (MessageParser) WellingInfoResponse.Parser
    },
    {
      "104",
      (MessageParser) WellingPointRewardResponse.Parser
    },
    {
      "105",
      (MessageParser) CheatAddWellingPointsResponse.Parser
    },
    {
      "106",
      (MessageParser) TowerSquadInfoResponse.Parser
    },
    {
      "107",
      (MessageParser) SetTowerSquadNameResponse.Parser
    },
    {
      "108",
      (MessageParser) SetCurrentTowerSquadResponse.Parser
    },
    {
      "109",
      (MessageParser) LoadTowerResponse.Parser
    },
    {
      "110",
      (MessageParser) UnloadTowerResponse.Parser
    },
    {
      "111",
      (MessageParser) SetTowerSquadResponse.Parser
    },
    {
      "112",
      (MessageParser) WildOfferResponse.Parser
    },
    {
      "113",
      (MessageParser) WildOfferPurchaseResponse.Parser
    },
    {
      "114",
      (MessageParser) GambleInfoResponse.Parser
    },
    {
      "115",
      (MessageParser) GamblePlayResponse.Parser
    },
    {
      "gate.ItemDropWorldPoolResponse",
      (MessageParser) ItemDropWorldPoolResponse.Parser
    },
    {
      "117",
      (MessageParser) ItemDropWorldPoolResponse.Parser
    },
    {
      "118",
      (MessageParser) FakeGambleInfoResponse.Parser
    },
    {
      "119",
      (MessageParser) FakeGamblePlayResponse.Parser
    },
    {
      "120",
      (MessageParser) StepPushResponse.Parser
    },
    {
      "121",
      (MessageParser) CheatFullRankAllModResponse.Parser
    },
    {
      "122",
      (MessageParser) ProfileResponse.Parser
    },
    {
      "123",
      (MessageParser) ModAllUnloadResponse.Parser
    },
    {
      "124",
      (MessageParser) TalentTreeInfoResponse.Parser
    },
    {
      "125",
      (MessageParser) UnlockTalentResponse.Parser
    },
    {
      "126",
      (MessageParser) ReputationRankUpResponse.Parser
    },
    {
      "127",
      (MessageParser) IngameInteractionChangeResponse.Parser
    },
    {
      "128",
      (MessageParser) RoadSRankInfoResponse.Parser
    },
    {
      "129",
      (MessageParser) RoadSRankRewardResponse.Parser
    },
    {
      "130",
      (MessageParser) ReactorInfoResponse.Parser
    },
    {
      "131",
      (MessageParser) ReactorUpgradeResponse.Parser
    },
    {
      "132",
      (MessageParser) ReactorClaimResponse.Parser
    },
    {
      "133",
      (MessageParser) ReactorMaterialChangeResponse.Parser
    },
    {
      "134",
      (MessageParser) ReactorStuffRankUpResponse.Parser
    },
    {
      "135",
      (MessageParser) EventListResponse.Parser
    },
    {
      "136",
      (MessageParser) SevenDaysCheckInfoResponse.Parser
    },
    {
      "137",
      (MessageParser) SevenDaysCheckRewardResponse.Parser
    },
    {
      "138",
      (MessageParser) RoadSRankIncentiveInfoResponse.Parser
    },
    {
      "139",
      (MessageParser) RoadSRankIncentiveRewardResponse.Parser
    },
    {
      "140",
      (MessageParser) ReservationRewardInfoResponse.Parser
    },
    {
      "141",
      (MessageParser) ReservationRewardResponse.Parser
    },
    {
      "142",
      (MessageParser) SocialMediaSharedInfoResponse.Parser
    },
    {
      "143",
      (MessageParser) SocialMediaShareResponse.Parser
    },
    {
      "144",
      (MessageParser) NoobBookInfoResponse.Parser
    },
    {
      "145",
      (MessageParser) NoobBookItemsRewardResponse.Parser
    },
    {
      "146",
      (MessageParser) MainNoobBookRewardResponse.Parser
    },
    {
      "147",
      (MessageParser) RogueSquadInfoResponse.Parser
    },
    {
      "148",
      (MessageParser) ChangeRogueSquadResponse.Parser
    },
    {
      "149",
      (MessageParser) CheatUnlockAllEnemyResponse.Parser
    },
    {
      "gate.RoadSRankUpPushResponse",
      (MessageParser) RoadSRankUpPushResponse.Parser
    },
    {
      "151",
      (MessageParser) SocialMediaRewardResponse.Parser
    },
    {
      "152",
      (MessageParser) ChooseOptionalBoxItemResponse.Parser
    },
    {
      "153",
      (MessageParser) NpcExchangeInfoResponse.Parser
    },
    {
      "154",
      (MessageParser) NpcExchangeResponse.Parser
    },
    {
      "155",
      (MessageParser) RoadSRankAllRewardResponse.Parser
    },
    {
      "156",
      (MessageParser) CityExplorationInfoResponse.Parser
    },
    {
      "157",
      (MessageParser) ExplorationAreaRewardResponse.Parser
    },
    {
      "158",
      (MessageParser) ExplorationCityRewardResponse.Parser
    },
    {
      "159",
      (MessageParser) CheatAllEquipmentLvUpToMaxResponse.Parser
    },
    {
      "160",
      (MessageParser) CreatePaymentTmpResponse.Parser
    },
    {
      "gate.PaymentCompletePush",
      (MessageParser) PaymentCompletePush.Parser
    },
    {
      "162",
      (MessageParser) ActivityChapterInfoResponse.Parser
    },
    {
      "163",
      (MessageParser) BattlePassInfoResponse.Parser
    },
    {
      "164",
      (MessageParser) BattlePassRewardedInfoResponse.Parser
    },
    {
      "165",
      (MessageParser) BattlePassRewardResponse.Parser
    },
    {
      "166",
      (MessageParser) BattlePassTaskInfoResponse.Parser
    },
    {
      "167",
      (MessageParser) BattlePassTaskRewardResponse.Parser
    },
    {
      "168",
      (MessageParser) WheelInfoResponse.Parser
    },
    {
      "169",
      (MessageParser) SetWheelItemResponse.Parser
    },
    {
      "170",
      (MessageParser) ActivationInfoResponse.Parser
    },
    {
      "171",
      (MessageParser) ActivationTaskCompleteResponse.Parser
    },
    {
      "172",
      (MessageParser) ActivationRewardResponse.Parser
    },
    {
      "173",
      (MessageParser) SkinChangeAccessoryResponse.Parser
    },
    {
      "174",
      (MessageParser) AnnouncementInfoResponse.Parser
    },
    {
      "175",
      (MessageParser) ReputationTaskInfoResponse.Parser
    },
    {
      "176",
      (MessageParser) ReputationTaskRewardResponse.Parser
    },
    {
      "177",
      (MessageParser) RedPointListResponse.Parser
    },
    {
      "178",
      (MessageParser) RedPointCheckResponse.Parser
    },
    {
      "179",
      (MessageParser) RedPointMapInfoResponse.Parser
    },
    {
      "180",
      (MessageParser) ModSetLoadMapResponse.Parser
    },
    {
      "181",
      (MessageParser) FeedbackResponse.Parser
    },
    {
      "182",
      (MessageParser) LoadGuildInfoResponse.Parser
    },
    {
      "183",
      (MessageParser) GetGuildListResponse.Parser
    },
    {
      "184",
      (MessageParser) SearchGuildInfoResponse.Parser
    },
    {
      "185",
      (MessageParser) GetGuildMembersResponse.Parser
    },
    {
      "186",
      (MessageParser) CreateGuildResponse.Parser
    },
    {
      "187",
      (MessageParser) ApplyJoinGuildResponse.Parser
    },
    {
      "188",
      (MessageParser) OperateGuildResponse.Parser
    },
    {
      "gate.OperateGuildPush",
      (MessageParser) OperateGuildPush.Parser
    },
    {
      "190",
      (MessageParser) GetApplyGuildMemberListResponse.Parser
    },
    {
      "191",
      (MessageParser) ExitGuildResponse.Parser
    },
    {
      "192",
      (MessageParser) ReputationBindResponse.Parser
    },
    {
      "193",
      (MessageParser) WeaponRackInfoResponse.Parser
    },
    {
      "194",
      (MessageParser) WeaponRackLoadResponse.Parser
    },
    {
      "195",
      (MessageParser) WeaponRackUnloadResponse.Parser
    },
    {
      "196",
      (MessageParser) GetGuildItemListResponse.Parser
    },
    {
      "197",
      (MessageParser) DonateGuildResponse.Parser
    },
    {
      "198",
      (MessageParser) GetGuildDonateRecordResponse.Parser
    },
    {
      "199",
      (MessageParser) GambleGuaranteeRewardResponse.Parser
    },
    {
      "gate.GambleRefreshPush",
      (MessageParser) GambleRefreshPush.Parser
    },
    {
      "201",
      (MessageParser) GetGuildRepairListResponse.Parser
    },
    {
      "202",
      (MessageParser) GuildRepairResponse.Parser
    },
    {
      "203",
      (MessageParser) CubeUpgradeResponse.Parser
    },
    {
      "204",
      (MessageParser) EnterSceneRoomResponse.Parser
    },
    {
      "gate.SceneRoomPlayerStatusPush",
      (MessageParser) SceneRoomPlayerStatusPush.Parser
    },
    {
      "206",
      (MessageParser) SpecialLevelInfoResponse.Parser
    },
    {
      "207",
      (MessageParser) WeeklyQuestInfoResponse.Parser
    },
    {
      "208",
      (MessageParser) ModFullRankWithCoreResponse.Parser
    },
    {
      "209",
      (MessageParser) SetIntroduceResponse.Parser
    },
    {
      "gate.SpecialLevelInfoResponse",
      (MessageParser) SpecialLevelInfoResponse.Parser
    },
    {
      "gate.WeeklyQuestInfoResponse",
      (MessageParser) WeeklyQuestInfoResponse.Parser
    },
    {
      "212",
      (MessageParser) GetTeamIdResponse.Parser
    },
    {
      "213",
      (MessageParser) InviteTeamResponse.Parser
    },
    {
      "214",
      (MessageParser) InviteBackTeamResponse.Parser
    },
    {
      "215",
      (MessageParser) JoinTeamResponse.Parser
    },
    {
      "216",
      (MessageParser) EnterOtherTeamResponse.Parser
    },
    {
      "217",
      (MessageParser) OperateTeamResponse.Parser
    },
    {
      "gate.InviteTeamPush",
      (MessageParser) InviteTeamPush.Parser
    },
    {
      "gate.JoinTeamPush",
      (MessageParser) JoinTeamPush.Parser
    },
    {
      "gate.OperateTeamPush",
      (MessageParser) OperateTeamPush.Parser
    },
    {
      "gate.TeamInfoPush",
      (MessageParser) TeamInfoPush.Parser
    },
    {
      "222",
      (MessageParser) InviteJoinSceneRoomResponse.Parser
    },
    {
      "gate.InviteJoinSceneRoomPush",
      (MessageParser) InviteJoinSceneRoomPush.Parser
    },
    {
      "gate.SceneInteractiveStatusAllPush",
      (MessageParser) SceneInteractiveStatusAllPush.Parser
    },
    {
      "gate.SceneInteractiveStatusChangePush",
      (MessageParser) SceneInteractiveStatusChangePush.Parser
    },
    {
      "227",
      (MessageParser) SetUserIconResponse.Parser
    },
    {
      "228",
      (MessageParser) GetPersonalMarketHistoryResponse.Parser
    },
    {
      "229",
      (MessageParser) GetPersonalMarketOrderResponse.Parser
    },
    {
      "230",
      (MessageParser) PlaceMarketOrderResponse.Parser
    },
    {
      "231",
      (MessageParser) CancelMarketOrderResponse.Parser
    },
    {
      "232",
      (MessageParser) PurchaseMarketOrderResponse.Parser
    },
    {
      "233",
      (MessageParser) GetItemPriceLadderResponse.Parser
    },
    {
      "234",
      (MessageParser) CreateMarketAuctionResponse.Parser
    },
    {
      "235",
      (MessageParser) CancelMarketAuctionResponse.Parser
    },
    {
      "236",
      (MessageParser) BidMarketAuctionResponse.Parser
    },
    {
      "237",
      (MessageParser) GetPersonalMarketAuctionResponse.Parser
    },
    {
      "238",
      (MessageParser) SearchModMarketAuctionResponse.Parser
    },
    {
      "239",
      (MessageParser) SearchPetMarketAuctionResponse.Parser
    },
    {
      "gate.MarketOrderUpdatePush",
      (MessageParser) MarketOrderUpdatePush.Parser
    },
    {
      "gate.MarketAuctionCompletePush",
      (MessageParser) MarketAuctionCompletePush.Parser
    },
    {
      "242",
      (MessageParser) GetMarketAuctionInfoResponse.Parser
    },
    {
      "243",
      (MessageParser) CheatWildOfferResponse.Parser
    },
    {
      "244",
      (MessageParser) InviteJoinBackSceneRoomResponse.Parser
    },
    {
      "gate.InviteJoinBackSceneRoomPush",
      (MessageParser) InviteJoinBackSceneRoomPush.Parser
    },
    {
      "gate.SceneCreateGameRoomPush",
      (MessageParser) SceneCreateGameRoomPush.Parser
    },
    {
      "247",
      (MessageParser) PlayerCheckChooseOptionalBoxResponse.Parser
    },
    {
      "248",
      (MessageParser) AppleReceiptVerifyResponse.Parser
    },
    {
      "249",
      (MessageParser) GetSceneRoomListResponse.Parser
    },
    {
      "250",
      (MessageParser) GetFriendSettingResponse.Parser
    },
    {
      "251",
      (MessageParser) SetFriendSettingResponse.Parser
    },
    {
      "252",
      (MessageParser) ClearRedPointResponse.Parser
    },
    {
      "gate.RedPointPush",
      (MessageParser) RedPointPush.Parser
    },
    {
      "254",
      (MessageParser) SetUserIconFrameResponse.Parser
    },
    {
      "255",
      (MessageParser) SetUserThemeResponse.Parser
    },
    {
      "gate.GuildRepairInfoPush",
      (MessageParser) GuildRepairInfoPush.Parser
    },
    {
      "257",
      (MessageParser) NewYearInfoResponse.Parser
    },
    {
      "gate.NewYearInfoPush",
      (MessageParser) NewYearInfoPush.Parser
    },
    {
      "gate.TimestampSyncPush",
      (MessageParser) TimestampSyncPush.Parser
    },
    {
      "260",
      (MessageParser) JoinSceneRoomPosResponse.Parser
    },
    {
      "261",
      (MessageParser) ExchangeItemResponse.Parser
    },
    {
      "262",
      (MessageParser) RivenShopInfoResponse.Parser
    },
    {
      "gate.WeeklyQuestNoticePush",
      (MessageParser) WeeklyQuestNoticePush.Parser
    },
    {
      "264",
      (MessageParser) WeeklyQuestRefreshCheckResponse.Parser
    },
    {
      "265",
      (MessageParser) RivenShopRefreshCheckResponse.Parser
    },
    {
      "gate.RedPointMailPush",
      (MessageParser) RedPointMailPush.Parser
    },
    {
      "gate.SpecialLevelNoticePush",
      (MessageParser) SpecialLevelNoticePush.Parser
    },
    {
      "gate.EventChangePush",
      (MessageParser) EventChangePush.Parser
    },
    {
      "269",
      (MessageParser) EventChangeInfoResponse.Parser
    },
    {
      "270",
      (MessageParser) MonthPassCheckResponse.Parser
    },
    {
      "271",
      (MessageParser) RedeemResponse.Parser
    },
    {
      "272",
      (MessageParser) LogOffResponse.Parser
    },
    {
      "gate.ActivationTagPushResponse",
      (MessageParser) ActivationTagPushResponse.Parser
    },
    {
      "gate.NoobBookItemPushResponse",
      (MessageParser) NoobBookItemPushResponse.Parser
    },
    {
      "275",
      (MessageParser) CreateTownInteractiveResponse.Parser
    },
    {
      "gate.TownAllInteractivePush",
      (MessageParser) TownAllInteractivePush.Parser
    },
    {
      "gate.TownSingleInteractivePush",
      (MessageParser) TownSingleInteractivePush.Parser
    },
    {
      "280",
      (MessageParser) AirTypeEventInfoResponse.Parser
    },
    {
      "gate.AirTypeEventInfoPush",
      (MessageParser) AirTypeEventInfoPush.Parser
    },
    {
      "gate.SceneRoomPlayerWeaponPlacementPush",
      (MessageParser) SceneRoomPlayerWeaponPlacementPush.Parser
    },
    {
      "283",
      (MessageParser) BroadcastInfoResponse.Parser
    },
    {
      "gate.BroadcastPushResponse",
      (MessageParser) BroadcastPushResponse.Parser
    },
    {
      "285",
      (MessageParser) GetGuildRecordResponse.Parser
    },
    {
      "286",
      (MessageParser) GetMarketOrderItemLockResponse.Parser
    },
    {
      "287",
      (MessageParser) LevelBeginResponse.Parser
    },
    {
      "288",
      (MessageParser) LevelEnemyDropResponse.Parser
    },
    {
      "289",
      (MessageParser) SendTeamLoadSceneResponse.Parser
    },
    {
      "gate.TeamLoadScenePush",
      (MessageParser) TeamLoadScenePush.Parser
    },
    {
      "291",
      (MessageParser) EventSingCheckInfoResponse.Parser
    },
    {
      "292",
      (MessageParser) EventSingCheckRewardResponse.Parser
    },
    {
      "gate.EventNextDayPush",
      (MessageParser) EventNextDayPush.Parser
    },
    {
      "294",
      (MessageParser) GMTeamEnterLevelResponse.Parser
    },
    {
      "gate.MarketAuctionUpdatePush",
      (MessageParser) MarketAuctionUpdatePush.Parser
    },
    {
      "296",
      (MessageParser) GetBiddenAuctionResponse.Parser
    },
    {
      "297",
      (MessageParser) StageEventInfoResponse.Parser
    },
    {
      "298",
      (MessageParser) StageMissionRewardResponse.Parser
    },
    {
      "gate.StageEventInfoPush",
      (MessageParser) StageEventInfoPush.Parser
    },
    {
      "gate.StageEventTagPush",
      (MessageParser) StageEventTagPush.Parser
    },
    {
      "gate.BattlePassTagPushResponse",
      (MessageParser) BattlePassTagPushResponse.Parser
    },
    {
      "gate.ReputationTagPushResponse",
      (MessageParser) ReputationTagPushResponse.Parser
    },
    {
      "gate.MarketDailyActionCountPushResponse",
      (MessageParser) MarketDailyActionCountPushResponse.Parser
    },
    {
      "304",
      (MessageParser) MarketDailyActionCountResponse.Parser
    },
    {
      "305",
      (MessageParser) GetMarketStatusResponse.Parser
    },
    {
      "306",
      (MessageParser) DeleteRecentChatPlayerResponse.Parser
    },
    {
      "307",
      (MessageParser) LimitedShopInfoResponse.Parser
    },
    {
      "308",
      (MessageParser) LimitedShopBuyResponse.Parser
    },
    {
      "gate.MarketBidPassPushResponse",
      (MessageParser) MarketBidPassPushResponse.Parser
    },
    {
      "310",
      (MessageParser) ReportTokenResponse.Parser
    },
    {
      "gate.TeamMemberInfoUpdatePush",
      (MessageParser) TeamMemberInfoUpdatePush.Parser
    },
    {
      "gate.CreatePaymentResponse",
      (MessageParser) CreatePaymentResponse.Parser
    },
    {
      "313",
      (MessageParser) V2BattlePassInfoResponse.Parser
    },
    {
      "314",
      (MessageParser) V2BattlePassRewardResponse.Parser
    },
    {
      "315",
      (MessageParser) V2BattlePassTaskRewardResponse.Parser
    },
    {
      "gate.V2BattlePassTagPushResponse",
      (MessageParser) V2BattlePassTagPushResponse.Parser
    },
    {
      "317",
      (MessageParser) GetAnnouncementResponse.Parser
    },
    {
      "318",
      (MessageParser) CurrencyExchangeResponse.Parser
    },
    {
      "319",
      (MessageParser) EventMilestoneInfoResponse.Parser
    },
    {
      "gate.EventMilestoneInfoPush",
      (MessageParser) EventMilestoneInfoPush.Parser
    },
    {
      "321",
      (MessageParser) EventBountyInfoResponse.Parser
    },
    {
      "322",
      (MessageParser) EventAcceptBountyResponse.Parser
    },
    {
      "323",
      (MessageParser) EventPickRandomBountyResponse.Parser
    },
    {
      "gate.EventBountyTagPush",
      (MessageParser) EventBountyTagPush.Parser
    },
    {
      "325",
      (MessageParser) EventBountyRewardResponse.Parser
    },
    {
      "326",
      (MessageParser) GetMilestoneRewardResponse.Parser
    },
    {
      "327",
      (MessageParser) EventCancelBountyResponse.Parser
    },
    {
      "328",
      (MessageParser) EventRedPointRefreshCheckResponse.Parser
    },
    {
      "329",
      (MessageParser) CheatAddBountyResponse.Parser
    },
    {
      "330",
      (MessageParser) SystemBoostInfoResponse.Parser
    },
    {
      "331",
      (MessageParser) ChangeFrameSkinResponse.Parser
    },
    {
      "332",
      (MessageParser) SetFrameFavoriteResponse.Parser
    },
    {
      "333",
      (MessageParser) ActivityPickRewardResponse.Parser
    },
    {
      "334",
      (MessageParser) SettleActivityLevelResponse.Parser
    },
    {
      "335",
      (MessageParser) LevelResourceResponse.Parser
    },
    {
      "336",
      (MessageParser) OverrideStrikeInfoResponse.Parser
    },
    {
      "337",
      (MessageParser) OverrideStrikeRefreshCheckResponse.Parser
    },
    {
      "gate.OverrideStrikeRefreshPush",
      (MessageParser) OverrideStrikeRefreshPush.Parser
    },
    {
      "339",
      (MessageParser) StalkerDropResponse.Parser
    },
    {
      "340",
      (MessageParser) CheatStalkerWeightSetResponse.Parser
    },
    {
      "341",
      (MessageParser) MatchTeamAddResponse.Parser
    },
    {
      "342",
      (MessageParser) MatchTeamCancelResponse.Parser
    },
    {
      "343",
      (MessageParser) MatchTeamEnterLevelResponse.Parser
    },
    {
      "gate.TeamMatchInfoPush",
      (MessageParser) TeamMatchInfoPush.Parser
    },
    {
      "345",
      (MessageParser) ReportResponse.Parser
    },
    {
      "gate.AddQuestPoolPush",
      (MessageParser) AddQuestPoolPush.Parser
    },
    {
      "347",
      (MessageParser) CheatGetAllShownModResponse.Parser
    },
    {
      "gate.FeatureChangePush",
      (MessageParser) FeatureChangePush.Parser
    },
    {
      "gate.PlayerDataUpdatePush",
      (MessageParser) PlayerDataUpdatePush.Parser
    },
    {
      "350",
      (MessageParser) MarketOrderAttendResponse.Parser
    },
    {
      "351",
      (MessageParser) MarketOrderUnfollowResponse.Parser
    },
    {
      "352",
      (MessageParser) MarketAuctionAttentionListResponse.Parser
    },
    {
      "353",
      (MessageParser) MarketAuctionAttendResponse.Parser
    },
    {
      "354",
      (MessageParser) MarketAuctionUnfollowResponse.Parser
    },
    {
      "355",
      (MessageParser) MarketOrderAttentionListResponse.Parser
    },
    {
      "356",
      (MessageParser) AlertEventInfoResponse.Parser
    },
    {
      "gate.AlertEventPush",
      (MessageParser) AlertEventPush.Parser
    },
    {
      "358",
      (MessageParser) AlertEventRefreshCheckResponse.Parser
    },
    {
      "359",
      (MessageParser) CheatCustomizeRivenModResponse.Parser
    },
    {
      "360",
      (MessageParser) GetRecentlyTeamPlayersResponse.Parser
    },
    {
      "361",
      (MessageParser) SendPhoneVerificationCodeResponse.Parser
    },
    {
      "362",
      (MessageParser) GetPhoneNumberBindInfoResponse.Parser
    },
    {
      "363",
      (MessageParser) BindPhoneNumberResponse.Parser
    },
    {
      "364",
      (MessageParser) UnBindPhoneNumberResponse.Parser
    },
    {
      "365",
      (MessageParser) GetPhoneNumberBindRewardResponse.Parser
    },
    {
      "366",
      (MessageParser) RoadSRankBreakResponse.Parser
    },
    {
      "367",
      (MessageParser) RoadSRankBreakProgressResponse.Parser
    },
    {
      "368",
      (MessageParser) HuaweiPaymentVerifyResponse.Parser
    },
    {
      "369",
      (MessageParser) HonorPaymentVerifyResponse.Parser
    },
    {
      "370",
      (MessageParser) SwitchModCarrierResponse.Parser
    },
    {
      "371",
      (MessageParser) ChangeCarrierNameResponse.Parser
    },
    {
      "372",
      (MessageParser) SetFriendNotesResponse.Parser
    },
    {
      "373",
      (MessageParser) GetFriendNotesResponse.Parser
    },
    {
      "374",
      (MessageParser) QuestionnaireGetCompletedResponse.Parser
    },
    {
      "375",
      (MessageParser) QuestionnaireSubmitResponse.Parser
    },
    {
      "376",
      (MessageParser) FrameSkillLevelUpResponse.Parser
    },
    {
      "377",
      (MessageParser) FrameSetSlotSkillResponse.Parser
    },
    {
      "378",
      (MessageParser) FrameSkillRefreshResponse.Parser
    },
    {
      "379",
      (MessageParser) SmeltObjectResponse.Parser
    },
    {
      "380",
      (MessageParser) FrameSkillActiveResponse.Parser
    },
    {
      "381",
      (MessageParser) WeaponSlotActiveResponse.Parser
    },
    {
      "382",
      (MessageParser) WeaponSwitchAttachmentResponse.Parser
    },
    {
      "383",
      (MessageParser) ScienceTreeInfoResponse.Parser
    },
    {
      "384",
      (MessageParser) ScienceTreeActiveNodeResponse.Parser
    },
    {
      "gate.ScienceTreeUsefulPush",
      (MessageParser) ScienceTreeUsefulPush.Parser
    },
    {
      "386",
      (MessageParser) GetGuildResearchInfoResponse.Parser
    },
    {
      "387",
      (MessageParser) GuildResearchResponse.Parser
    },
    {
      "388",
      (MessageParser) GuildResearchBuyResponse.Parser
    },
    {
      "389",
      (MessageParser) VivoPaymentVerifyResponse.Parser
    },
    {
      "390",
      (MessageParser) CheatPolarizationResponse.Parser
    },
    {
      "391",
      (MessageParser) CheatFrameSkillAndWeaponSlotResponse.Parser
    },
    {
      "392",
      (MessageParser) GetChatExpressionFavoriteResponse.Parser
    },
    {
      "393",
      (MessageParser) SetChatExpressionFavoriteResponse.Parser
    },
    {
      "394",
      (MessageParser) ChangeFrameSkinAccessoryColorResponse.Parser
    },
    {
      "395",
      (MessageParser) ShopBuyMultipleResponse.Parser
    },
    {
      "396",
      (MessageParser) CheatSearchPointResponse.Parser
    },
    {
      "397",
      (MessageParser) SetUserTitleResponse.Parser
    },
    {
      "398",
      (MessageParser) GetPersonalizationDataResponse.Parser
    },
    {
      "gate.PersonalizationDataMsgPush",
      (MessageParser) PersonalizationDataMsgPush.Parser
    },
    {
      "400",
      (MessageParser) PetIncubationResponse.Parser
    },
    {
      "401",
      (MessageParser) PetIncubationAccelerateResponse.Parser
    },
    {
      "402",
      (MessageParser) PetIncubationClaimResponse.Parser
    },
    {
      "403",
      (MessageParser) PetTranscribeResponse.Parser
    },
    {
      "404",
      (MessageParser) PetTranscribeAccelerateResponse.Parser
    },
    {
      "405",
      (MessageParser) PetTranscribeClaimResponse.Parser
    },
    {
      "406",
      (MessageParser) PetFreeResponse.Parser
    },
    {
      "407",
      (MessageParser) PetIncubationTranscribeInfoResponse.Parser
    },
    {
      "408",
      (MessageParser) PetLockResponse.Parser
    },
    {
      "409",
      (MessageParser) NormalModTransformResponse.Parser
    },
    {
      "410",
      (MessageParser) RivenModTransformResponse.Parser
    },
    {
      "gate.MsgShowPush",
      (MessageParser) MsgShowPush.Parser
    },
    {
      "412",
      (MessageParser) CheatTransformNormalResponse.Parser
    },
    {
      "413",
      (MessageParser) CheatQuestShowMultiResponse.Parser
    },
    {
      "414",
      (MessageParser) CheatAddLostMailResponse.Parser
    },
    {
      "415",
      (MessageParser) LoginDeviceInfoResponse.Parser
    },
    {
      "416",
      (MessageParser) LoginDevicePickResponse.Parser
    },
    {
      "417",
      (MessageParser) ConveneInfoResponse.Parser
    },
    {
      "418",
      (MessageParser) GenerateCodeResponse.Parser
    },
    {
      "419",
      (MessageParser) UseInviteCodeResponse.Parser
    },
    {
      "gate.ConveneMissionPush",
      (MessageParser) ConveneMissionPush.Parser
    },
    {
      "gate.CalledUserPush",
      (MessageParser) CalledUserPush.Parser
    },
    {
      "422",
      (MessageParser) ConveneMissionCompleteResponse.Parser
    },
    {
      "423",
      (MessageParser) ConveneGetCalledRewardResponse.Parser
    },
    {
      "424",
      (MessageParser) BackInfoResponse.Parser
    },
    {
      "425",
      (MessageParser) BackSignCheckRewardResponse.Parser
    },
    {
      "426",
      (MessageParser) BackMissionCompleteResponse.Parser
    },
    {
      "gate.BackMissionDataPush",
      (MessageParser) BackMissionDataPush.Parser
    },
    {
      "gate.BackRechargeChangePush",
      (MessageParser) BackRechargeChangePush.Parser
    },
    {
      "429",
      (MessageParser) BackRechargeRewardPickResponse.Parser
    },
    {
      "gate.BackNewActivePush",
      (MessageParser) BackNewActivePush.Parser
    },
    {
      "431",
      (MessageParser) BackNewActiveRewardResponse.Parser
    },
    {
      "432",
      (MessageParser) BackMissionPickRewardResponse.Parser
    },
    {
      "433",
      (MessageParser) TimedItemRefreshResponse.Parser
    },
    {
      "434",
      (MessageParser) GMPetUpRankResponse.Parser
    },
    {
      "435",
      (MessageParser) CheatRoadSRankBreakResponse.Parser
    },
    {
      "436",
      (MessageParser) CheatPaymentFinishResponse.Parser
    },
    {
      "447",
      (MessageParser) CheatClearShopBuyInfoResponse.Parser
    },
    {
      "448",
      (MessageParser) CheatSetBackFlagResponse.Parser
    },
    {
      "449",
      (MessageParser) RechargeInfoResponse.Parser
    },
    {
      "gate.RechargeChangePush",
      (MessageParser) RechargeChangePush.Parser
    },
    {
      "451",
      (MessageParser) RechargeRewardPickResponse.Parser
    },
    {
      "452",
      (MessageParser) CheatGuildResearchResponse.Parser
    },
    {
      "453",
      (MessageParser) PetNameResponse.Parser
    },
    {
      "454",
      (MessageParser) EventChooseMileTypeResponse.Parser
    },
    {
      "455",
      (MessageParser) GetMilestoneJoinRewardResponse.Parser
    },
    {
      "456",
      (MessageParser) SearchSliceMarketAuctionResponse.Parser
    },
    {
      "457",
      (MessageParser) LostItemPackInfoResponse.Parser
    },
    {
      "458",
      (MessageParser) GetItemFromLostResponse.Parser
    },
    {
      "459",
      (MessageParser) DestroyItemInLostResponse.Parser
    },
    {
      "gate.LostPackAddPush",
      (MessageParser) LostPackAddPush.Parser
    },
    {
      "461",
      (MessageParser) CheatSetMileScoreResponse.Parser
    },
    {
      "462",
      (MessageParser) CheatChangeUserCampResponse.Parser
    },
    {
      "463",
      (MessageParser) CheatCompleteBountyResponse.Parser
    },
    {
      "464",
      (MessageParser) PurchaseRivenModInfoResponse.Parser
    },
    {
      "465",
      (MessageParser) PurchaseModResponse.Parser
    },
    {
      "gate.PurchaseInfoChangedPush",
      (MessageParser) PurchaseInfoChangedPush.Parser
    },
    {
      "gate.SquadChangePush",
      (MessageParser) SquadChangePush.Parser
    },
    {
      "468",
      (MessageParser) SteamPaymentVerifyResponse.Parser
    },
    {
      "1578813870",
      (MessageParser) CheatCleanBagResponse.Parser
    },
    {
      "game.SceneGameSettleDataPush",
      (MessageParser) SceneGameSettleDataPush.Parser
    },
    {
      "1607069610",
      (MessageParser) GetDecorateInfoListResponse.Parser
    },
    {
      "583184542",
      (MessageParser) ChangeDecorateResponse.Parser
    },
    {
      "52603878",
      (MessageParser) GetFurnitureListResponse.Parser
    },
    {
      "681587223",
      (MessageParser) PlacementOfFurnitureResponse.Parser
    },
    {
      "2093470458",
      (MessageParser) PutAwayTheFurnitureResponse.Parser
    },
    {
      "1141723378",
      (MessageParser) StatusResponse.Parser
    },
    {
      "gate.StatusResponse",
      (MessageParser) StatusResponse.Parser
    },
    {
      "gate.FrameUpdate",
      (MessageParser) FrameUpdate.Parser
    },
    {
      "gate.SceneRoomStatusPush",
      (MessageParser) SceneRoomStatusPush.Parser
    },
    {
      "280036125",
      (MessageParser) CreateSceneRoomResponse.Parser
    },
    {
      "102678026",
      (MessageParser) JoinSceneRoomResponse.Parser
    },
    {
      "1739799933",
      (MessageParser) LeaveSceneRoomResponse.Parser
    },
    {
      "gate.LeaveSceneRoomPush",
      (MessageParser) LeaveSceneRoomPush.Parser
    },
    {
      "371843316",
      (MessageParser) SceneMoveResponse.Parser
    },
    {
      "917244817",
      (MessageParser) ScenePlayerActionResponse.Parser
    },
    {
      "gate.ScenePlayerActionPush",
      (MessageParser) ScenePlayerActionPush.Parser
    },
    {
      "247608259",
      (MessageParser) GetGuildPointInfoResponse.Parser
    },
    {
      "8320007",
      (MessageParser) GetGuildPointRewardResponse.Parser
    },
    {
      "1301055267",
      (MessageParser) GetGuildPointRankResponse.Parser
    },
    {
      "884736479",
      (MessageParser) GuildQuestRewardResponse.Parser
    },
    {
      "1175299963",
      (MessageParser) GMAddGuildPointResponse.Parser
    },
    {
      "gate.GuildQuestDataPush",
      (MessageParser) GuildQuestDataPush.Parser
    },
    {
      "280135731",
      (MessageParser) GuildSueResponse.Parser
    },
    {
      "1457422090",
      (MessageParser) GetGuildFurnitureBuildInfoResponse.Parser
    },
    {
      "1672222993",
      (MessageParser) GuildFurnitureBuildResponse.Parser
    },
    {
      "gate.GuildFurnitureInfoChangePush",
      (MessageParser) GuildFurnitureInfoChangePush.Parser
    },
    {
      "439235051",
      (MessageParser) GMGuildRepairResponse.Parser
    },
    {
      "771809917",
      (MessageParser) GetProductionInfoResponse.Parser
    },
    {
      "1951875276",
      (MessageParser) ProductionFactoryUpgradeResponse.Parser
    },
    {
      "1290295596",
      (MessageParser) ProductionDeviceUpgradeResponse.Parser
    },
    {
      "456393628",
      (MessageParser) ProductionClaimResponse.Parser
    },
    {
      "155465448",
      (MessageParser) ProductionItemChangeResponse.Parser
    },
    {
      "gate.ProductionInfoMsgPush",
      (MessageParser) ProductionInfoMsgPush.Parser
    }
  };

  public static MessageParser GetMessageParser(string messageId)
  {
    MessageParser messageParser;
    return ProtocolAnalysisService.MessageTypeMap.TryGetValue(messageId, out messageParser) ? messageParser : (MessageParser) null;
  }

  public static void SendCommand(IMessage imessage)
  {
    switch (imessage)
    {
      case BackPackListRequest _:
        ProtocolAnalysisService.SendProtos_BackPackListRequest(imessage);
        break;
      case SetCurrentSquadRequest _:
        ProtocolAnalysisService.SendProtos_SetCurrentSquadRequest(imessage);
        break;
      case AddBackItemRequest _:
        ProtocolAnalysisService.SendProtos_AddBackItemRequest(imessage);
        break;
      case BagItemProcessRequest _:
        ProtocolAnalysisService.SendProtos_BagItemProcessRequest(imessage);
        break;
      case PlayerDataRequest _:
        ProtocolAnalysisService.SendProtos_PlayerDataRequest(imessage);
        break;
      case ChangeWeaponRequest _:
        ProtocolAnalysisService.SendProtos_ChangeWeaponRequest(imessage);
        break;
      case CharacterSquadInfoRequest _:
        ProtocolAnalysisService.SendProtos_CharacterSquadInfoRequest(imessage);
        break;
      case ChangeSquadRequest _:
        ProtocolAnalysisService.SendProtos_ChangeSquadRequest(imessage);
        break;
      case ItemLockRequest _:
        ProtocolAnalysisService.SendProtos_ItemLockRequest(imessage);
        break;
      case Generic10ArgsLog _:
        ProtocolAnalysisService.SendProtos_Generic10ArgsLog(imessage);
        break;
      case CityNodeInfosRequest _:
        ProtocolAnalysisService.SendProtos_CityNodeInfosRequest(imessage);
        break;
      case SettleDataRequest _:
        ProtocolAnalysisService.SendProtos_SettleDataRequest(imessage);
        break;
      case ModLvUpRequest _:
        ProtocolAnalysisService.SendProtos_ModLvUpRequest(imessage);
        break;
      case ModChangeRequest _:
        ProtocolAnalysisService.SendProtos_ModChangeRequest(imessage);
        break;
      case ModUnloadRequest _:
        ProtocolAnalysisService.SendProtos_ModUnloadRequest(imessage);
        break;
      case CheatUnlockCityRequest _:
        ProtocolAnalysisService.SendProtos_CheatUnlockCityRequest(imessage);
        break;
      case UseBackItemRequest _:
        ProtocolAnalysisService.SendProtos_UseBackItemRequest(imessage);
        break;
      case QuestListRequest _:
        ProtocolAnalysisService.SendProtos_QuestListRequest(imessage);
        break;
      case QuestRewardRequest _:
        ProtocolAnalysisService.SendProtos_QuestRewardRequest(imessage);
        break;
      case ShopBuyRequest _:
        ProtocolAnalysisService.SendProtos_ShopBuyRequest(imessage);
        break;
      case PlayerCheckRequest _:
        ProtocolAnalysisService.SendProtos_PlayerCheckRequest(imessage);
        break;
      case BattleQuestRewardRequest _:
        ProtocolAnalysisService.SendProtos_BattleQuestRewardRequest(imessage);
        break;
      case ExaminationReadyTimestampRequest _:
        ProtocolAnalysisService.SendProtos_ExaminationReadyTimestampRequest(imessage);
        break;
      case ExaminationSettleRequest _:
        ProtocolAnalysisService.SendProtos_ExaminationSettleRequest(imessage);
        break;
      case CheatAddMRRequest _:
        ProtocolAnalysisService.SendProtos_CheatAddMRRequest(imessage);
        break;
      case CraftRequest _:
        ProtocolAnalysisService.SendProtos_CraftRequest(imessage);
        break;
      case CraftListRequest _:
        ProtocolAnalysisService.SendProtos_CraftListRequest(imessage);
        break;
      case CraftAccelerateRequest _:
        ProtocolAnalysisService.SendProtos_CraftAccelerateRequest(imessage);
        break;
      case CheatAddEquipmentExpRequest _:
        ProtocolAnalysisService.SendProtos_CheatAddEquipmentExpRequest(imessage);
        break;
      case CraftCancelRequest _:
        ProtocolAnalysisService.SendProtos_CraftCancelRequest(imessage);
        break;
      case CraftClaimRequest _:
        ProtocolAnalysisService.SendProtos_CraftClaimRequest(imessage);
        break;
      case CheatPlayerLvUpRequest _:
        ProtocolAnalysisService.SendProtos_CheatPlayerLvUpRequest(imessage);
        break;
      case CheatGraduateRequest _:
        ProtocolAnalysisService.SendProtos_CheatGraduateRequest(imessage);
        break;
      case TrackTaskRequest _:
        ProtocolAnalysisService.SendProtos_TrackTaskRequest(imessage);
        break;
      case CancelTrackTaskRequest _:
        ProtocolAnalysisService.SendProtos_CancelTrackTaskRequest(imessage);
        break;
      case GetAtlasInfoRequest _:
        ProtocolAnalysisService.SendProtos_GetAtlasInfoRequest(imessage);
        break;
      case UseRewardChestItemRequest _:
        ProtocolAnalysisService.SendProtos_UseRewardChestItemRequest(imessage);
        break;
      case CheatAddRewardChestRequest _:
        ProtocolAnalysisService.SendProtos_CheatAddRewardChestRequest(imessage);
        break;
      case SetQuestStepsRequest _:
        ProtocolAnalysisService.SendProtos_SetQuestStepsRequest(imessage);
        break;
      case CheatSetQuestRequest _:
        ProtocolAnalysisService.SendProtos_CheatSetQuestRequest(imessage);
        break;
      case ChooseQuestRewardRequest _:
        ProtocolAnalysisService.SendProtos_ChooseQuestRewardRequest(imessage);
        break;
      case GetCurrentShowCharacterRequest _:
        ProtocolAnalysisService.SendProtos_GetCurrentShowCharacterRequest(imessage);
        break;
      case SetCurrentShowCharacterRequest _:
        ProtocolAnalysisService.SendProtos_SetCurrentShowCharacterRequest(imessage);
        break;
      case QuestTagStatRequest _:
        ProtocolAnalysisService.SendProtos_QuestTagStatRequest(imessage);
        break;
      case SetNodeHiddenRequest _:
        ProtocolAnalysisService.SendProtos_SetNodeHiddenRequest(imessage);
        break;
      case NameSquadRequest _:
        ProtocolAnalysisService.SendProtos_NameSquadRequest(imessage);
        break;
      case ItemTrackListRequest _:
        ProtocolAnalysisService.SendProtos_ItemTrackListRequest(imessage);
        break;
      case TrackItemRequest _:
        ProtocolAnalysisService.SendProtos_TrackItemRequest(imessage);
        break;
      case CancelTrackItemRequest _:
        ProtocolAnalysisService.SendProtos_CancelTrackItemRequest(imessage);
        break;
      case MailFetchRequest _:
        ProtocolAnalysisService.SendProtos_MailFetchRequest(imessage);
        break;
      case MailReadRequest _:
        ProtocolAnalysisService.SendProtos_MailReadRequest(imessage);
        break;
      case MailReceiveRequest _:
        ProtocolAnalysisService.SendProtos_MailReceiveRequest(imessage);
        break;
      case MailDeleteRequest _:
        ProtocolAnalysisService.SendProtos_MailDeleteRequest(imessage);
        break;
      case SendMessageRequest _:
        ProtocolAnalysisService.SendProtos_SendMessageRequest(imessage);
        break;
      case GetHistoryMessageRequest _:
        ProtocolAnalysisService.SendProtos_GetHistoryMessageRequest(imessage);
        break;
      case ReportMessageRequest _:
        ProtocolAnalysisService.SendProtos_ReportMessageRequest(imessage);
        break;
      case SearchUserRequest _:
        ProtocolAnalysisService.SendProtos_SearchUserRequest(imessage);
        break;
      case GetFriendListRequest _:
        ProtocolAnalysisService.SendProtos_GetFriendListRequest(imessage);
        break;
      case AddFriendRequest _:
        ProtocolAnalysisService.SendProtos_AddFriendRequest(imessage);
        break;
      case AcceptFriendRequest _:
        ProtocolAnalysisService.SendProtos_AcceptFriendRequest(imessage);
        break;
      case RemoveFriendRequest _:
        ProtocolAnalysisService.SendProtos_RemoveFriendRequest(imessage);
        break;
      case BlockFriendRequest _:
        ProtocolAnalysisService.SendProtos_BlockFriendRequest(imessage);
        break;
      case UnblockFriendRequest _:
        ProtocolAnalysisService.SendProtos_UnblockFriendRequest(imessage);
        break;
      case GetRecentChatPlayerRequest _:
        ProtocolAnalysisService.SendProtos_GetRecentChatPlayerRequest(imessage);
        break;
      case ShopInfoRequest _:
        ProtocolAnalysisService.SendProtos_ShopInfoRequest(imessage);
        break;
      case GrowthRebateGetRequest _:
        ProtocolAnalysisService.SendProtos_GrowthRebateGetRequest(imessage);
        break;
      case CheatSetSliceRequest _:
        ProtocolAnalysisService.SendProtos_CheatSetSliceRequest(imessage);
        break;
      case ReceiveQuestRewardRequest _:
        ProtocolAnalysisService.SendProtos_ReceiveQuestRewardRequest(imessage);
        break;
      case GetProfileRequest _:
        ProtocolAnalysisService.SendProtos_GetProfileRequest(imessage);
        break;
      case SetProfileCharacterRequest _:
        ProtocolAnalysisService.SendProtos_SetProfileCharacterRequest(imessage);
        break;
      case SetAvatarRequest _:
        ProtocolAnalysisService.SendProtos_SetAvatarRequest(imessage);
        break;
      case SetNicknameRequest _:
        ProtocolAnalysisService.SendProtos_SetNicknameRequest(imessage);
        break;
      case FeatureRequest _:
        ProtocolAnalysisService.SendProtos_FeatureRequest(imessage);
        break;
      case GetLibraryDataRequest _:
        ProtocolAnalysisService.SendProtos_GetLibraryDataRequest(imessage);
        break;
      case ModRevealRequest _:
        ProtocolAnalysisService.SendProtos_ModRevealRequest(imessage);
        break;
      case ModRecastRequest _:
        ProtocolAnalysisService.SendProtos_ModRecastRequest(imessage);
        break;
      case ModCastRequest _:
        ProtocolAnalysisService.SendProtos_ModCastRequest(imessage);
        break;
      case AddQuestPoolRequest _:
        ProtocolAnalysisService.SendProtos_AddQuestPoolRequest(imessage);
        break;
      case GetEnemyKillInfoRequest _:
        ProtocolAnalysisService.SendProtos_GetEnemyKillInfoRequest(imessage);
        break;
      case LogPushRequest _:
        ProtocolAnalysisService.SendProtos_LogPushRequest(imessage);
        break;
      case AchievementListRequest _:
        ProtocolAnalysisService.SendProtos_AchievementListRequest(imessage);
        break;
      case AchievementRewardRequest _:
        ProtocolAnalysisService.SendProtos_AchievementRewardRequest(imessage);
        break;
      case InteractionStateListRequest _:
        ProtocolAnalysisService.SendProtos_InteractionStateListRequest(imessage);
        break;
      case ServerTagListRequest _:
        ProtocolAnalysisService.SendProtos_ServerTagListRequest(imessage);
        break;
      case QuestConditionAchievementPushRequest _:
        ProtocolAnalysisService.SendProtos_QuestConditionAchievementPushRequest(imessage);
        break;
      case CheatSignInRequest _:
        ProtocolAnalysisService.SendProtos_CheatSignInRequest(imessage);
        break;
      case SkinChangeColorRequest _:
        ProtocolAnalysisService.SendProtos_SkinChangeColorRequest(imessage);
        break;
      case PolarizationRequest _:
        ProtocolAnalysisService.SendProtos_PolarizationRequest(imessage);
        break;
      case QuestStartRequest _:
        ProtocolAnalysisService.SendProtos_QuestStartRequest(imessage);
        break;
      case MRItemCompletedRankRequest _:
        ProtocolAnalysisService.SendProtos_MRItemCompletedRankRequest(imessage);
        break;
      case WellingInfoRequest _:
        ProtocolAnalysisService.SendProtos_WellingInfoRequest(imessage);
        break;
      case WellingPointRewardRequest _:
        ProtocolAnalysisService.SendProtos_WellingPointRewardRequest(imessage);
        break;
      case CheatAddWellingPointsRequest _:
        ProtocolAnalysisService.SendProtos_CheatAddWellingPointsRequest(imessage);
        break;
      case TowerSquadInfoRequest _:
        ProtocolAnalysisService.SendProtos_TowerSquadInfoRequest(imessage);
        break;
      case SetTowerSquadNameRequest _:
        ProtocolAnalysisService.SendProtos_SetTowerSquadNameRequest(imessage);
        break;
      case SetCurrentTowerSquadRequest _:
        ProtocolAnalysisService.SendProtos_SetCurrentTowerSquadRequest(imessage);
        break;
      case LoadTowerRequest _:
        ProtocolAnalysisService.SendProtos_LoadTowerRequest(imessage);
        break;
      case UnloadTowerRequest _:
        ProtocolAnalysisService.SendProtos_UnloadTowerRequest(imessage);
        break;
      case SetTowerSquadRequest _:
        ProtocolAnalysisService.SendProtos_SetTowerSquadRequest(imessage);
        break;
      case WildOfferRequest _:
        ProtocolAnalysisService.SendProtos_WildOfferRequest(imessage);
        break;
      case WildOfferPurchaseRequest _:
        ProtocolAnalysisService.SendProtos_WildOfferPurchaseRequest(imessage);
        break;
      case GambleInfoRequest _:
        ProtocolAnalysisService.SendProtos_GambleInfoRequest(imessage);
        break;
      case GamblePlayRequest _:
        ProtocolAnalysisService.SendProtos_GamblePlayRequest(imessage);
        break;
      case ItemDropWorldPoolRequest _:
        ProtocolAnalysisService.SendProtos_ItemDropWorldPoolRequest(imessage);
        break;
      case FakeGambleInfoRequest _:
        ProtocolAnalysisService.SendProtos_FakeGambleInfoRequest(imessage);
        break;
      case FakeGamblePlayRequest _:
        ProtocolAnalysisService.SendProtos_FakeGamblePlayRequest(imessage);
        break;
      case StepPushRequest _:
        ProtocolAnalysisService.SendProtos_StepPushRequest(imessage);
        break;
      case CheatFullRankAllModRequest _:
        ProtocolAnalysisService.SendProtos_CheatFullRankAllModRequest(imessage);
        break;
      case ProfileRequest _:
        ProtocolAnalysisService.SendProtos_ProfileRequest(imessage);
        break;
      case ModAllUnloadRequest _:
        ProtocolAnalysisService.SendProtos_ModAllUnloadRequest(imessage);
        break;
      case TalentTreeInfoRequest _:
        ProtocolAnalysisService.SendProtos_TalentTreeInfoRequest(imessage);
        break;
      case UnlockTalentRequest _:
        ProtocolAnalysisService.SendProtos_UnlockTalentRequest(imessage);
        break;
      case ReputationRankUpRequest _:
        ProtocolAnalysisService.SendProtos_ReputationRankUpRequest(imessage);
        break;
      case IngameInteractionChangeRequest _:
        ProtocolAnalysisService.SendProtos_IngameInteractionChangeRequest(imessage);
        break;
      case RoadSRankInfoRequest _:
        ProtocolAnalysisService.SendProtos_RoadSRankInfoRequest(imessage);
        break;
      case RoadSRankRewardRequest _:
        ProtocolAnalysisService.SendProtos_RoadSRankRewardRequest(imessage);
        break;
      case ReactorInfoRequest _:
        ProtocolAnalysisService.SendProtos_ReactorInfoRequest(imessage);
        break;
      case ReactorUpgradeRequest _:
        ProtocolAnalysisService.SendProtos_ReactorUpgradeRequest(imessage);
        break;
      case ReactorClaimRequest _:
        ProtocolAnalysisService.SendProtos_ReactorClaimRequest(imessage);
        break;
      case ReactorMaterialChangeRequest _:
        ProtocolAnalysisService.SendProtos_ReactorMaterialChangeRequest(imessage);
        break;
      case ReactorStuffRankUpRequest _:
        ProtocolAnalysisService.SendProtos_ReactorStuffRankUpRequest(imessage);
        break;
      case EventListRequest _:
        ProtocolAnalysisService.SendProtos_EventListRequest(imessage);
        break;
      case SevenDaysCheckInfoRequest _:
        ProtocolAnalysisService.SendProtos_SevenDaysCheckInfoRequest(imessage);
        break;
      case SevenDaysCheckRewardRequest _:
        ProtocolAnalysisService.SendProtos_SevenDaysCheckRewardRequest(imessage);
        break;
      case RoadSRankIncentiveInfoRequest _:
        ProtocolAnalysisService.SendProtos_RoadSRankIncentiveInfoRequest(imessage);
        break;
      case RoadSRankIncentiveRewardRequest _:
        ProtocolAnalysisService.SendProtos_RoadSRankIncentiveRewardRequest(imessage);
        break;
      case ReservationRewardInfoRequest _:
        ProtocolAnalysisService.SendProtos_ReservationRewardInfoRequest(imessage);
        break;
      case ReservationRewardRequest _:
        ProtocolAnalysisService.SendProtos_ReservationRewardRequest(imessage);
        break;
      case SocialMediaSharedInfoRequest _:
        ProtocolAnalysisService.SendProtos_SocialMediaSharedInfoRequest(imessage);
        break;
      case SocialMediaShareRequest _:
        ProtocolAnalysisService.SendProtos_SocialMediaShareRequest(imessage);
        break;
      case NoobBookInfoRequest _:
        ProtocolAnalysisService.SendProtos_NoobBookInfoRequest(imessage);
        break;
      case NoobBookItemsRewardRequest _:
        ProtocolAnalysisService.SendProtos_NoobBookItemsRewardRequest(imessage);
        break;
      case MainNoobBookRewardRequest _:
        ProtocolAnalysisService.SendProtos_MainNoobBookRewardRequest(imessage);
        break;
      case RogueSquadInfoRequest _:
        ProtocolAnalysisService.SendProtos_RogueSquadInfoRequest(imessage);
        break;
      case ChangeRogueSquadRequest _:
        ProtocolAnalysisService.SendProtos_ChangeRogueSquadRequest(imessage);
        break;
      case CheatUnlockAllEnemyRequest _:
        ProtocolAnalysisService.SendProtos_CheatUnlockAllEnemyRequest(imessage);
        break;
      case SocialMediaRewardRequest _:
        ProtocolAnalysisService.SendProtos_SocialMediaRewardRequest(imessage);
        break;
      case ChooseOptionalBoxItemRequest _:
        ProtocolAnalysisService.SendProtos_ChooseOptionalBoxItemRequest(imessage);
        break;
      case NpcExchangeInfoRequest _:
        ProtocolAnalysisService.SendProtos_NpcExchangeInfoRequest(imessage);
        break;
      case NpcExchangeRequest _:
        ProtocolAnalysisService.SendProtos_NpcExchangeRequest(imessage);
        break;
      case RoadSRankAllRewardRequest _:
        ProtocolAnalysisService.SendProtos_RoadSRankAllRewardRequest(imessage);
        break;
      case CityExplorationInfoRequest _:
        ProtocolAnalysisService.SendProtos_CityExplorationInfoRequest(imessage);
        break;
      case ExplorationAreaRewardRequest _:
        ProtocolAnalysisService.SendProtos_ExplorationAreaRewardRequest(imessage);
        break;
      case ExplorationCityRewardRequest _:
        ProtocolAnalysisService.SendProtos_ExplorationCityRewardRequest(imessage);
        break;
      case CheatAllEquipmentLvUpToMaxRequest _:
        ProtocolAnalysisService.SendProtos_CheatAllEquipmentLvUpToMaxRequest(imessage);
        break;
      case CreatePaymentRequest _:
        ProtocolAnalysisService.SendProtos_CreatePaymentRequest(imessage);
        break;
      case ActivityChapterInfoRequest _:
        ProtocolAnalysisService.SendProtos_ActivityChapterInfoRequest(imessage);
        break;
      case BattlePassInfoRequest _:
        ProtocolAnalysisService.SendProtos_BattlePassInfoRequest(imessage);
        break;
      case BattlePassRewardedInfoRequest _:
        ProtocolAnalysisService.SendProtos_BattlePassRewardedInfoRequest(imessage);
        break;
      case BattlePassRewardRequest _:
        ProtocolAnalysisService.SendProtos_BattlePassRewardRequest(imessage);
        break;
      case BattlePassTaskInfoRequest _:
        ProtocolAnalysisService.SendProtos_BattlePassTaskInfoRequest(imessage);
        break;
      case BattlePassTaskRewardRequest _:
        ProtocolAnalysisService.SendProtos_BattlePassTaskRewardRequest(imessage);
        break;
      case WheelInfoRequest _:
        ProtocolAnalysisService.SendProtos_WheelInfoRequest(imessage);
        break;
      case SetWheelItemRequest _:
        ProtocolAnalysisService.SendProtos_SetWheelItemRequest(imessage);
        break;
      case ActivationInfoRequest _:
        ProtocolAnalysisService.SendProtos_ActivationInfoRequest(imessage);
        break;
      case ActivationTaskCompleteRequest _:
        ProtocolAnalysisService.SendProtos_ActivationTaskCompleteRequest(imessage);
        break;
      case ActivationRewardRequest _:
        ProtocolAnalysisService.SendProtos_ActivationRewardRequest(imessage);
        break;
      case SkinChangeAccessoryRequest _:
        ProtocolAnalysisService.SendProtos_SkinChangeAccessoryRequest(imessage);
        break;
      case AnnouncementInfoRequest _:
        ProtocolAnalysisService.SendProtos_AnnouncementInfoRequest(imessage);
        break;
      case ReputationTaskInfoRequest _:
        ProtocolAnalysisService.SendProtos_ReputationTaskInfoRequest(imessage);
        break;
      case ReputationTaskRewardRequest _:
        ProtocolAnalysisService.SendProtos_ReputationTaskRewardRequest(imessage);
        break;
      case RedPointListRequest _:
        ProtocolAnalysisService.SendProtos_RedPointListRequest(imessage);
        break;
      case RedPointCheckRequest _:
        ProtocolAnalysisService.SendProtos_RedPointCheckRequest(imessage);
        break;
      case RedPointMapInfoRequest _:
        ProtocolAnalysisService.SendProtos_RedPointMapInfoRequest(imessage);
        break;
      case ModSetLoadMapRequest _:
        ProtocolAnalysisService.SendProtos_ModSetLoadMapRequest(imessage);
        break;
      case FeedbackRequest _:
        ProtocolAnalysisService.SendProtos_FeedbackRequest(imessage);
        break;
      case LoadGuildInfoRequest _:
        ProtocolAnalysisService.SendProtos_LoadGuildInfoRequest(imessage);
        break;
      case GetGuildListRequest _:
        ProtocolAnalysisService.SendProtos_GetGuildListRequest(imessage);
        break;
      case SearchGuildInfoRequest _:
        ProtocolAnalysisService.SendProtos_SearchGuildInfoRequest(imessage);
        break;
      case GetGuildMembersRequest _:
        ProtocolAnalysisService.SendProtos_GetGuildMembersRequest(imessage);
        break;
      case CreateGuildRequest _:
        ProtocolAnalysisService.SendProtos_CreateGuildRequest(imessage);
        break;
      case ApplyJoinGuildRequest _:
        ProtocolAnalysisService.SendProtos_ApplyJoinGuildRequest(imessage);
        break;
      case OperateGuildRequest _:
        ProtocolAnalysisService.SendProtos_OperateGuildRequest(imessage);
        break;
      case GetApplyGuildMemberListRequest _:
        ProtocolAnalysisService.SendProtos_GetApplyGuildMemberListRequest(imessage);
        break;
      case ExitGuildRequest _:
        ProtocolAnalysisService.SendProtos_ExitGuildRequest(imessage);
        break;
      case ReputationBindRequest _:
        ProtocolAnalysisService.SendProtos_ReputationBindRequest(imessage);
        break;
      case WeaponRackInfoRequest _:
        ProtocolAnalysisService.SendProtos_WeaponRackInfoRequest(imessage);
        break;
      case WeaponRackLoadRequest _:
        ProtocolAnalysisService.SendProtos_WeaponRackLoadRequest(imessage);
        break;
      case WeaponRackUnloadRequest _:
        ProtocolAnalysisService.SendProtos_WeaponRackUnloadRequest(imessage);
        break;
      case GetGuildItemListRequest _:
        ProtocolAnalysisService.SendProtos_GetGuildItemListRequest(imessage);
        break;
      case DonateGuildRequest _:
        ProtocolAnalysisService.SendProtos_DonateGuildRequest(imessage);
        break;
      case GetGuildDonateRecordRequest _:
        ProtocolAnalysisService.SendProtos_GetGuildDonateRecordRequest(imessage);
        break;
      case GambleGuaranteeRewardRequest _:
        ProtocolAnalysisService.SendProtos_GambleGuaranteeRewardRequest(imessage);
        break;
      case GetGuildRepairListRequest _:
        ProtocolAnalysisService.SendProtos_GetGuildRepairListRequest(imessage);
        break;
      case GuildRepairRequest _:
        ProtocolAnalysisService.SendProtos_GuildRepairRequest(imessage);
        break;
      case CubeUpgradeRequest _:
        ProtocolAnalysisService.SendProtos_CubeUpgradeRequest(imessage);
        break;
      case EnterSceneRoomRequest _:
        ProtocolAnalysisService.SendProtos_EnterSceneRoomRequest(imessage);
        break;
      case SpecialLevelInfoRequest _:
        ProtocolAnalysisService.SendProtos_SpecialLevelInfoRequest(imessage);
        break;
      case WeeklyQuestInfoRequest _:
        ProtocolAnalysisService.SendProtos_WeeklyQuestInfoRequest(imessage);
        break;
      case ModFullRankWithCoreRequest _:
        ProtocolAnalysisService.SendProtos_ModFullRankWithCoreRequest(imessage);
        break;
      case SetIntroduceRequest _:
        ProtocolAnalysisService.SendProtos_SetIntroduceRequest(imessage);
        break;
      case GetTeamIdRequest _:
        ProtocolAnalysisService.SendProtos_GetTeamIdRequest(imessage);
        break;
      case InviteTeamRequest _:
        ProtocolAnalysisService.SendProtos_InviteTeamRequest(imessage);
        break;
      case InviteBackTeamRequest _:
        ProtocolAnalysisService.SendProtos_InviteBackTeamRequest(imessage);
        break;
      case JoinTeamRequest _:
        ProtocolAnalysisService.SendProtos_JoinTeamRequest(imessage);
        break;
      case EnterOtherTeamRequest _:
        ProtocolAnalysisService.SendProtos_EnterOtherTeamRequest(imessage);
        break;
      case OperateTeamRequest _:
        ProtocolAnalysisService.SendProtos_OperateTeamRequest(imessage);
        break;
      case InviteJoinSceneRoomRequest _:
        ProtocolAnalysisService.SendProtos_InviteJoinSceneRoomRequest(imessage);
        break;
      case SceneInteractiveChangeRequest _:
        ProtocolAnalysisService.SendProtos_SceneInteractiveChangeRequest(imessage);
        break;
      case SetUserIconRequest _:
        ProtocolAnalysisService.SendProtos_SetUserIconRequest(imessage);
        break;
      case GetPersonalMarketHistoryRequest _:
        ProtocolAnalysisService.SendProtos_GetPersonalMarketHistoryRequest(imessage);
        break;
      case GetPersonalMarketOrderRequest _:
        ProtocolAnalysisService.SendProtos_GetPersonalMarketOrderRequest(imessage);
        break;
      case PlaceMarketOrderRequest _:
        ProtocolAnalysisService.SendProtos_PlaceMarketOrderRequest(imessage);
        break;
      case CancelMarketOrderRequest _:
        ProtocolAnalysisService.SendProtos_CancelMarketOrderRequest(imessage);
        break;
      case PurchaseMarketOrderRequest _:
        ProtocolAnalysisService.SendProtos_PurchaseMarketOrderRequest(imessage);
        break;
      case GetItemPriceLadderRequest _:
        ProtocolAnalysisService.SendProtos_GetItemPriceLadderRequest(imessage);
        break;
      case CreateMarketAuctionRequest _:
        ProtocolAnalysisService.SendProtos_CreateMarketAuctionRequest(imessage);
        break;
      case CancelMarketAuctionRequest _:
        ProtocolAnalysisService.SendProtos_CancelMarketAuctionRequest(imessage);
        break;
      case BidMarketAuctionRequest _:
        ProtocolAnalysisService.SendProtos_BidMarketAuctionRequest(imessage);
        break;
      case GetPersonalMarketAuctionRequest _:
        ProtocolAnalysisService.SendProtos_GetPersonalMarketAuctionRequest(imessage);
        break;
      case SearchModMarketAuctionRequest _:
        ProtocolAnalysisService.SendProtos_SearchModMarketAuctionRequest(imessage);
        break;
      case SearchPetMarketAuctionRequest _:
        ProtocolAnalysisService.SendProtos_SearchPetMarketAuctionRequest(imessage);
        break;
      case GetMarketAuctionInfoRequest _:
        ProtocolAnalysisService.SendProtos_GetMarketAuctionInfoRequest(imessage);
        break;
      case CheatWildOfferRequest _:
        ProtocolAnalysisService.SendProtos_CheatWildOfferRequest(imessage);
        break;
      case InviteJoinBackSceneRoomRequest _:
        ProtocolAnalysisService.SendProtos_InviteJoinBackSceneRoomRequest(imessage);
        break;
      case PlayerCheckChooseOptionalBoxRequest _:
        ProtocolAnalysisService.SendProtos_PlayerCheckChooseOptionalBoxRequest(imessage);
        break;
      case AppleReceiptVerifyRequest _:
        ProtocolAnalysisService.SendProtos_AppleReceiptVerifyRequest(imessage);
        break;
      case GetSceneRoomListRequest _:
        ProtocolAnalysisService.SendProtos_GetSceneRoomListRequest(imessage);
        break;
      case GetFriendSettingRequest _:
        ProtocolAnalysisService.SendProtos_GetFriendSettingRequest(imessage);
        break;
      case SetFriendSettingRequest _:
        ProtocolAnalysisService.SendProtos_SetFriendSettingRequest(imessage);
        break;
      case ClearRedPointRequest _:
        ProtocolAnalysisService.SendProtos_ClearRedPointRequest(imessage);
        break;
      case SetUserIconFrameRequest _:
        ProtocolAnalysisService.SendProtos_SetUserIconFrameRequest(imessage);
        break;
      case SetUserThemeRequest _:
        ProtocolAnalysisService.SendProtos_SetUserThemeRequest(imessage);
        break;
      case NewYearInfoRequest _:
        ProtocolAnalysisService.SendProtos_NewYearInfoRequest(imessage);
        break;
      case JoinSceneRoomPosRequest _:
        ProtocolAnalysisService.SendProtos_JoinSceneRoomPosRequest(imessage);
        break;
      case ExchangeItemRequest _:
        ProtocolAnalysisService.SendProtos_ExchangeItemRequest(imessage);
        break;
      case RivenShopInfoRequest _:
        ProtocolAnalysisService.SendProtos_RivenShopInfoRequest(imessage);
        break;
      case WeeklyQuestRefreshCheckRequest _:
        ProtocolAnalysisService.SendProtos_WeeklyQuestRefreshCheckRequest(imessage);
        break;
      case RivenShopRefreshCheckRequest _:
        ProtocolAnalysisService.SendProtos_RivenShopRefreshCheckRequest(imessage);
        break;
      case EventChangeInfoRequest _:
        ProtocolAnalysisService.SendProtos_EventChangeInfoRequest(imessage);
        break;
      case MonthPassCheckRequest _:
        ProtocolAnalysisService.SendProtos_MonthPassCheckRequest(imessage);
        break;
      case RedeemRequest _:
        ProtocolAnalysisService.SendProtos_RedeemRequest(imessage);
        break;
      case LogOffRequest _:
        ProtocolAnalysisService.SendProtos_LogOffRequest(imessage);
        break;
      case CreateTownInteractiveRequest _:
        ProtocolAnalysisService.SendProtos_CreateTownInteractiveRequest(imessage);
        break;
      case ChangeTownInteractiveRequest _:
        ProtocolAnalysisService.SendProtos_ChangeTownInteractiveRequest(imessage);
        break;
      case DeleteTownInteractiveRequest _:
        ProtocolAnalysisService.SendProtos_DeleteTownInteractiveRequest(imessage);
        break;
      case AirTypeEventInfoRequest _:
        ProtocolAnalysisService.SendProtos_AirTypeEventInfoRequest(imessage);
        break;
      case BroadcastInfoRequest _:
        ProtocolAnalysisService.SendProtos_BroadcastInfoRequest(imessage);
        break;
      case GetGuildRecordRequest _:
        ProtocolAnalysisService.SendProtos_GetGuildRecordRequest(imessage);
        break;
      case GetMarketOrderItemLockRequest _:
        ProtocolAnalysisService.SendProtos_GetMarketOrderItemLockRequest(imessage);
        break;
      case LevelBeginRequest _:
        ProtocolAnalysisService.SendProtos_LevelBeginRequest(imessage);
        break;
      case LevelEnemyDropRequest _:
        ProtocolAnalysisService.SendProtos_LevelEnemyDropRequest(imessage);
        break;
      case SendTeamLoadSceneRequest _:
        ProtocolAnalysisService.SendProtos_SendTeamLoadSceneRequest(imessage);
        break;
      case EventSingCheckInfoRequest _:
        ProtocolAnalysisService.SendProtos_EventSingCheckInfoRequest(imessage);
        break;
      case EventSingCheckRewardRequest _:
        ProtocolAnalysisService.SendProtos_EventSingCheckRewardRequest(imessage);
        break;
      case GMTeamEnterLevelRequest _:
        ProtocolAnalysisService.SendProtos_GMTeamEnterLevelRequest(imessage);
        break;
      case GetBiddenAuctionRequest _:
        ProtocolAnalysisService.SendProtos_GetBiddenAuctionRequest(imessage);
        break;
      case StageEventInfoRequest _:
        ProtocolAnalysisService.SendProtos_StageEventInfoRequest(imessage);
        break;
      case StageMissionRewardRequest _:
        ProtocolAnalysisService.SendProtos_StageMissionRewardRequest(imessage);
        break;
      case MarketDailyActionCountRequest _:
        ProtocolAnalysisService.SendProtos_MarketDailyActionCountRequest(imessage);
        break;
      case GetMarketStatusRequest _:
        ProtocolAnalysisService.SendProtos_GetMarketStatusRequest(imessage);
        break;
      case DeleteRecentChatPlayerRequest _:
        ProtocolAnalysisService.SendProtos_DeleteRecentChatPlayerRequest(imessage);
        break;
      case LimitedShopInfoRequest _:
        ProtocolAnalysisService.SendProtos_LimitedShopInfoRequest(imessage);
        break;
      case LimitedShopBuyRequest _:
        ProtocolAnalysisService.SendProtos_LimitedShopBuyRequest(imessage);
        break;
      case ReportTokenRequest _:
        ProtocolAnalysisService.SendProtos_ReportTokenRequest(imessage);
        break;
      case V2BattlePassInfoRequest _:
        ProtocolAnalysisService.SendProtos_V2BattlePassInfoRequest(imessage);
        break;
      case V2BattlePassRewardRequest _:
        ProtocolAnalysisService.SendProtos_V2BattlePassRewardRequest(imessage);
        break;
      case V2BattlePassTaskRewardRequest _:
        ProtocolAnalysisService.SendProtos_V2BattlePassTaskRewardRequest(imessage);
        break;
      case GetAnnouncementRequest _:
        ProtocolAnalysisService.SendProtos_GetAnnouncementRequest(imessage);
        break;
      case CurrencyExchangeRequest _:
        ProtocolAnalysisService.SendProtos_CurrencyExchangeRequest(imessage);
        break;
      case EventMilestoneInfoRequest _:
        ProtocolAnalysisService.SendProtos_EventMilestoneInfoRequest(imessage);
        break;
      case EventBountyInfoRequest _:
        ProtocolAnalysisService.SendProtos_EventBountyInfoRequest(imessage);
        break;
      case EventAcceptBountyRequest _:
        ProtocolAnalysisService.SendProtos_EventAcceptBountyRequest(imessage);
        break;
      case EventPickRandomBountyRequest _:
        ProtocolAnalysisService.SendProtos_EventPickRandomBountyRequest(imessage);
        break;
      case EventBountyRewardRequest _:
        ProtocolAnalysisService.SendProtos_EventBountyRewardRequest(imessage);
        break;
      case GetMilestoneRewardRequest _:
        ProtocolAnalysisService.SendProtos_GetMilestoneRewardRequest(imessage);
        break;
      case EventCancelBountyRequest _:
        ProtocolAnalysisService.SendProtos_EventCancelBountyRequest(imessage);
        break;
      case EventRedPointRefreshCheckRequest _:
        ProtocolAnalysisService.SendProtos_EventRedPointRefreshCheckRequest(imessage);
        break;
      case CheatAddBountyRequest _:
        ProtocolAnalysisService.SendProtos_CheatAddBountyRequest(imessage);
        break;
      case SystemBoostInfoRequest _:
        ProtocolAnalysisService.SendProtos_SystemBoostInfoRequest(imessage);
        break;
      case ChangeFrameSkinRequest _:
        ProtocolAnalysisService.SendProtos_ChangeFrameSkinRequest(imessage);
        break;
      case SetFrameFavoriteRequest _:
        ProtocolAnalysisService.SendProtos_SetFrameFavoriteRequest(imessage);
        break;
      case ActivityPickRewardRequest _:
        ProtocolAnalysisService.SendProtos_ActivityPickRewardRequest(imessage);
        break;
      case SettleActivityLevelRequest _:
        ProtocolAnalysisService.SendProtos_SettleActivityLevelRequest(imessage);
        break;
      case LevelResourceRequest _:
        ProtocolAnalysisService.SendProtos_LevelResourceRequest(imessage);
        break;
      case OverrideStrikeInfoRequest _:
        ProtocolAnalysisService.SendProtos_OverrideStrikeInfoRequest(imessage);
        break;
      case OverrideStrikeRefreshCheckRequest _:
        ProtocolAnalysisService.SendProtos_OverrideStrikeRefreshCheckRequest(imessage);
        break;
      case StalkerDropRequest _:
        ProtocolAnalysisService.SendProtos_StalkerDropRequest(imessage);
        break;
      case CheatStalkerWeightSetRequest _:
        ProtocolAnalysisService.SendProtos_CheatStalkerWeightSetRequest(imessage);
        break;
      case MatchTeamAddRequest _:
        ProtocolAnalysisService.SendProtos_MatchTeamAddRequest(imessage);
        break;
      case MatchTeamCancelRequest _:
        ProtocolAnalysisService.SendProtos_MatchTeamCancelRequest(imessage);
        break;
      case MatchTeamEnterLevelRequest _:
        ProtocolAnalysisService.SendProtos_MatchTeamEnterLevelRequest(imessage);
        break;
      case ReportRequest _:
        ProtocolAnalysisService.SendProtos_ReportRequest(imessage);
        break;
      case CheatGetAllShownModRequest _:
        ProtocolAnalysisService.SendProtos_CheatGetAllShownModRequest(imessage);
        break;
      case MarketOrderAttendRequest _:
        ProtocolAnalysisService.SendProtos_MarketOrderAttendRequest(imessage);
        break;
      case MarketOrderUnfollowRequest _:
        ProtocolAnalysisService.SendProtos_MarketOrderUnfollowRequest(imessage);
        break;
      case MarketAuctionAttentionListRequest _:
        ProtocolAnalysisService.SendProtos_MarketAuctionAttentionListRequest(imessage);
        break;
      case MarketAuctionAttendRequest _:
        ProtocolAnalysisService.SendProtos_MarketAuctionAttendRequest(imessage);
        break;
      case MarketAuctionUnfollowRequest _:
        ProtocolAnalysisService.SendProtos_MarketAuctionUnfollowRequest(imessage);
        break;
      case MarketOrderAttentionListRequest _:
        ProtocolAnalysisService.SendProtos_MarketOrderAttentionListRequest(imessage);
        break;
      case AlertEventInfoRequest _:
        ProtocolAnalysisService.SendProtos_AlertEventInfoRequest(imessage);
        break;
      case AlertEventRefreshCheckRequest _:
        ProtocolAnalysisService.SendProtos_AlertEventRefreshCheckRequest(imessage);
        break;
      case CheatCustomizeRivenModRequest _:
        ProtocolAnalysisService.SendProtos_CheatCustomizeRivenModRequest(imessage);
        break;
      case GetRecentlyTeamPlayersRequest _:
        ProtocolAnalysisService.SendProtos_GetRecentlyTeamPlayersRequest(imessage);
        break;
      case SendPhoneVerificationCodeRequest _:
        ProtocolAnalysisService.SendProtos_SendPhoneVerificationCodeRequest(imessage);
        break;
      case GetPhoneNumberBindInfoRequest _:
        ProtocolAnalysisService.SendProtos_GetPhoneNumberBindInfoRequest(imessage);
        break;
      case BindPhoneNumberRequest _:
        ProtocolAnalysisService.SendProtos_BindPhoneNumberRequest(imessage);
        break;
      case UnBindPhoneNumberRequest _:
        ProtocolAnalysisService.SendProtos_UnBindPhoneNumberRequest(imessage);
        break;
      case GetPhoneNumberBindRewardRequest _:
        ProtocolAnalysisService.SendProtos_GetPhoneNumberBindRewardRequest(imessage);
        break;
      case RoadSRankBreakRequest _:
        ProtocolAnalysisService.SendProtos_RoadSRankBreakRequest(imessage);
        break;
      case RoadSRankBreakProgressRequest _:
        ProtocolAnalysisService.SendProtos_RoadSRankBreakProgressRequest(imessage);
        break;
      case HuaweiPaymentVerifyRequest _:
        ProtocolAnalysisService.SendProtos_HuaweiPaymentVerifyRequest(imessage);
        break;
      case HonorPaymentVerifyRequest _:
        ProtocolAnalysisService.SendProtos_HonorPaymentVerifyRequest(imessage);
        break;
      case SwitchModCarrierRequest _:
        ProtocolAnalysisService.SendProtos_SwitchModCarrierRequest(imessage);
        break;
      case ChangeCarrierNameRequest _:
        ProtocolAnalysisService.SendProtos_ChangeCarrierNameRequest(imessage);
        break;
      case SetFriendNotesRequest _:
        ProtocolAnalysisService.SendProtos_SetFriendNotesRequest(imessage);
        break;
      case GetFriendNotesRequest _:
        ProtocolAnalysisService.SendProtos_GetFriendNotesRequest(imessage);
        break;
      case QuestionnaireGetCompletedRequest _:
        ProtocolAnalysisService.SendProtos_QuestionnaireGetCompletedRequest(imessage);
        break;
      case QuestionnaireSubmitRequest _:
        ProtocolAnalysisService.SendProtos_QuestionnaireSubmitRequest(imessage);
        break;
      case FrameSkillLevelUpRequest _:
        ProtocolAnalysisService.SendProtos_FrameSkillLevelUpRequest(imessage);
        break;
      case FrameSetSlotSkillRequest _:
        ProtocolAnalysisService.SendProtos_FrameSetSlotSkillRequest(imessage);
        break;
      case FrameSkillRefreshRequest _:
        ProtocolAnalysisService.SendProtos_FrameSkillRefreshRequest(imessage);
        break;
      case SmeltObjectRequest _:
        ProtocolAnalysisService.SendProtos_SmeltObjectRequest(imessage);
        break;
      case FrameSkillActiveRequest _:
        ProtocolAnalysisService.SendProtos_FrameSkillActiveRequest(imessage);
        break;
      case WeaponSlotActiveRequest _:
        ProtocolAnalysisService.SendProtos_WeaponSlotActiveRequest(imessage);
        break;
      case WeaponSwitchAttachmentRequest _:
        ProtocolAnalysisService.SendProtos_WeaponSwitchAttachmentRequest(imessage);
        break;
      case ScienceTreeInfoRequest _:
        ProtocolAnalysisService.SendProtos_ScienceTreeInfoRequest(imessage);
        break;
      case ScienceTreeActiveNodeRequest _:
        ProtocolAnalysisService.SendProtos_ScienceTreeActiveNodeRequest(imessage);
        break;
      case GetGuildResearchInfoRequest _:
        ProtocolAnalysisService.SendProtos_GetGuildResearchInfoRequest(imessage);
        break;
      case GuildResearchRequest _:
        ProtocolAnalysisService.SendProtos_GuildResearchRequest(imessage);
        break;
      case GuildResearchBuyRequest _:
        ProtocolAnalysisService.SendProtos_GuildResearchBuyRequest(imessage);
        break;
      case VivoPaymentVerifyRequest _:
        ProtocolAnalysisService.SendProtos_VivoPaymentVerifyRequest(imessage);
        break;
      case CheatPolarizationRequest _:
        ProtocolAnalysisService.SendProtos_CheatPolarizationRequest(imessage);
        break;
      case CheatFrameSkillAndWeaponSlotRequest _:
        ProtocolAnalysisService.SendProtos_CheatFrameSkillAndWeaponSlotRequest(imessage);
        break;
      case GetChatExpressionFavoriteRequest _:
        ProtocolAnalysisService.SendProtos_GetChatExpressionFavoriteRequest(imessage);
        break;
      case SetChatExpressionFavoriteRequest _:
        ProtocolAnalysisService.SendProtos_SetChatExpressionFavoriteRequest(imessage);
        break;
      case ChangeFrameSkinAccessoryColorRequest _:
        ProtocolAnalysisService.SendProtos_ChangeFrameSkinAccessoryColorRequest(imessage);
        break;
      case ShopBuyMultipleRequest _:
        ProtocolAnalysisService.SendProtos_ShopBuyMultipleRequest(imessage);
        break;
      case CheatSearchPointRequest _:
        ProtocolAnalysisService.SendProtos_CheatSearchPointRequest(imessage);
        break;
      case SetUserTitleRequest _:
        ProtocolAnalysisService.SendProtos_SetUserTitleRequest(imessage);
        break;
      case GetPersonalizationDataRequest _:
        ProtocolAnalysisService.SendProtos_GetPersonalizationDataRequest(imessage);
        break;
      case PetIncubationRequest _:
        ProtocolAnalysisService.SendProtos_PetIncubationRequest(imessage);
        break;
      case PetIncubationAccelerateRequest _:
        ProtocolAnalysisService.SendProtos_PetIncubationAccelerateRequest(imessage);
        break;
      case PetIncubationClaimRequest _:
        ProtocolAnalysisService.SendProtos_PetIncubationClaimRequest(imessage);
        break;
      case PetTranscribeRequest _:
        ProtocolAnalysisService.SendProtos_PetTranscribeRequest(imessage);
        break;
      case PetTranscribeAccelerateRequest _:
        ProtocolAnalysisService.SendProtos_PetTranscribeAccelerateRequest(imessage);
        break;
      case PetTranscribeClaimRequest _:
        ProtocolAnalysisService.SendProtos_PetTranscribeClaimRequest(imessage);
        break;
      case PetFreeRequest _:
        ProtocolAnalysisService.SendProtos_PetFreeRequest(imessage);
        break;
      case PetIncubationTranscribeInfoRequest _:
        ProtocolAnalysisService.SendProtos_PetIncubationTranscribeInfoRequest(imessage);
        break;
      case PetLockRequest _:
        ProtocolAnalysisService.SendProtos_PetLockRequest(imessage);
        break;
      case NormalModTransformRequest _:
        ProtocolAnalysisService.SendProtos_NormalModTransformRequest(imessage);
        break;
      case RivenModTransformRequest _:
        ProtocolAnalysisService.SendProtos_RivenModTransformRequest(imessage);
        break;
      case CheatTransformNormalRequest _:
        ProtocolAnalysisService.SendProtos_CheatTransformNormalRequest(imessage);
        break;
      case CheatQuestShowMultiRequest _:
        ProtocolAnalysisService.SendProtos_CheatQuestShowMultiRequest(imessage);
        break;
      case CheatAddLostMailRequest _:
        ProtocolAnalysisService.SendProtos_CheatAddLostMailRequest(imessage);
        break;
      case LoginDeviceInfoRequest _:
        ProtocolAnalysisService.SendProtos_LoginDeviceInfoRequest(imessage);
        break;
      case LoginDevicePickRequest _:
        ProtocolAnalysisService.SendProtos_LoginDevicePickRequest(imessage);
        break;
      case ConveneInfoRequest _:
        ProtocolAnalysisService.SendProtos_ConveneInfoRequest(imessage);
        break;
      case GenerateCodeRequest _:
        ProtocolAnalysisService.SendProtos_GenerateCodeRequest(imessage);
        break;
      case UseInviteCodeRequest _:
        ProtocolAnalysisService.SendProtos_UseInviteCodeRequest(imessage);
        break;
      case ConveneMissionCompleteRequest _:
        ProtocolAnalysisService.SendProtos_ConveneMissionCompleteRequest(imessage);
        break;
      case ConveneGetCalledRewardRequest _:
        ProtocolAnalysisService.SendProtos_ConveneGetCalledRewardRequest(imessage);
        break;
      case BackInfoRequest _:
        ProtocolAnalysisService.SendProtos_BackInfoRequest(imessage);
        break;
      case BackSignCheckRewardRequest _:
        ProtocolAnalysisService.SendProtos_BackSignCheckRewardRequest(imessage);
        break;
      case BackMissionCompleteRequest _:
        ProtocolAnalysisService.SendProtos_BackMissionCompleteRequest(imessage);
        break;
      case BackRechargeRewardPickRequest _:
        ProtocolAnalysisService.SendProtos_BackRechargeRewardPickRequest(imessage);
        break;
      case BackNewActiveRewardRequest _:
        ProtocolAnalysisService.SendProtos_BackNewActiveRewardRequest(imessage);
        break;
      case BackMissionPickRewardRequest _:
        ProtocolAnalysisService.SendProtos_BackMissionPickRewardRequest(imessage);
        break;
      case TimedItemRefreshRequest _:
        ProtocolAnalysisService.SendProtos_TimedItemRefreshRequest(imessage);
        break;
      case GMPetUpRankRequest _:
        ProtocolAnalysisService.SendProtos_GMPetUpRankRequest(imessage);
        break;
      case CheatRoadSRankBreakRequest _:
        ProtocolAnalysisService.SendProtos_CheatRoadSRankBreakRequest(imessage);
        break;
      case CheatPaymentFinishRequest _:
        ProtocolAnalysisService.SendProtos_CheatPaymentFinishRequest(imessage);
        break;
      case CheatClearShopBuyInfoRequest _:
        ProtocolAnalysisService.SendProtos_CheatClearShopBuyInfoRequest(imessage);
        break;
      case CheatSetBackFlagRequest _:
        ProtocolAnalysisService.SendProtos_CheatSetBackFlagRequest(imessage);
        break;
      case RechargeInfoRequest _:
        ProtocolAnalysisService.SendProtos_RechargeInfoRequest(imessage);
        break;
      case RechargeRewardPickRequest _:
        ProtocolAnalysisService.SendProtos_RechargeRewardPickRequest(imessage);
        break;
      case CheatGuildResearchRequest _:
        ProtocolAnalysisService.SendProtos_CheatGuildResearchRequest(imessage);
        break;
      case PetNameRequest _:
        ProtocolAnalysisService.SendProtos_PetNameRequest(imessage);
        break;
      case EventChooseMileTypeRequest _:
        ProtocolAnalysisService.SendProtos_EventChooseMileTypeRequest(imessage);
        break;
      case GetMilestoneJoinRewardRequest _:
        ProtocolAnalysisService.SendProtos_GetMilestoneJoinRewardRequest(imessage);
        break;
      case SearchSliceMarketAuctionRequest _:
        ProtocolAnalysisService.SendProtos_SearchSliceMarketAuctionRequest(imessage);
        break;
      case LostItemPackInfoRequest _:
        ProtocolAnalysisService.SendProtos_LostItemPackInfoRequest(imessage);
        break;
      case GetItemFromLostRequest _:
        ProtocolAnalysisService.SendProtos_GetItemFromLostRequest(imessage);
        break;
      case DestroyItemInLostRequest _:
        ProtocolAnalysisService.SendProtos_DestroyItemInLostRequest(imessage);
        break;
      case CheatSetMileScoreRequest _:
        ProtocolAnalysisService.SendProtos_CheatSetMileScoreRequest(imessage);
        break;
      case CheatChangeUserCampRequest _:
        ProtocolAnalysisService.SendProtos_CheatChangeUserCampRequest(imessage);
        break;
      case CheatCompleteBountyRequest _:
        ProtocolAnalysisService.SendProtos_CheatCompleteBountyRequest(imessage);
        break;
      case PurchaseRivenModInfoRequest _:
        ProtocolAnalysisService.SendProtos_PurchaseRivenModInfoRequest(imessage);
        break;
      case PurchaseModRequest _:
        ProtocolAnalysisService.SendProtos_PurchaseModRequest(imessage);
        break;
      case SteamPaymentVerifyRequest _:
        ProtocolAnalysisService.SendProtos_SteamPaymentVerifyRequest(imessage);
        break;
      case CheatCleanBagRequest _:
        ProtocolAnalysisService.SendProtos_CheatCleanBagRequest(imessage);
        break;
      case GetDecorateInfoListRequest _:
        ProtocolAnalysisService.SendProtos_GetDecorateInfoListRequest(imessage);
        break;
      case ChangeDecorateRequest _:
        ProtocolAnalysisService.SendProtos_ChangeDecorateRequest(imessage);
        break;
      case GetFurnitureListRequest _:
        ProtocolAnalysisService.SendProtos_GetFurnitureListRequest(imessage);
        break;
      case PlacementOfFurnitureRequest _:
        ProtocolAnalysisService.SendProtos_PlacementOfFurnitureRequest(imessage);
        break;
      case PutAwayTheFurnitureRequest _:
        ProtocolAnalysisService.SendProtos_PutAwayTheFurnitureRequest(imessage);
        break;
      case StatusRequest _:
        ProtocolAnalysisService.SendProtos_StatusRequest(imessage);
        break;
      case PlayerAction _:
        ProtocolAnalysisService.SendProtos_PlayerAction(imessage);
        break;
      case CreateSceneRoomRequest _:
        ProtocolAnalysisService.SendProtos_CreateSceneRoomRequest(imessage);
        break;
      case JoinSceneRoomRequest _:
        ProtocolAnalysisService.SendProtos_JoinSceneRoomRequest(imessage);
        break;
      case LeaveSceneRoomRequest _:
        ProtocolAnalysisService.SendProtos_LeaveSceneRoomRequest(imessage);
        break;
      case SceneMoveRequest _:
        ProtocolAnalysisService.SendProtos_SceneMoveRequest(imessage);
        break;
      case ScenePlayerActionRequest _:
        ProtocolAnalysisService.SendProtos_ScenePlayerActionRequest(imessage);
        break;
      case GetGuildPointInfoRequest _:
        ProtocolAnalysisService.SendProtos_GetGuildPointInfoRequest(imessage);
        break;
      case GetGuildPointRewardRequest _:
        ProtocolAnalysisService.SendProtos_GetGuildPointRewardRequest(imessage);
        break;
      case GetGuildPointRankRequest _:
        ProtocolAnalysisService.SendProtos_GetGuildPointRankRequest(imessage);
        break;
      case GuildQuestRewardRequest _:
        ProtocolAnalysisService.SendProtos_GuildQuestRewardRequest(imessage);
        break;
      case GMAddGuildPointRequest _:
        ProtocolAnalysisService.SendProtos_GMAddGuildPointRequest(imessage);
        break;
      case GuildSueRequest _:
        ProtocolAnalysisService.SendProtos_GuildSueRequest(imessage);
        break;
      case GetGuildFurnitureBuildInfoRequest _:
        ProtocolAnalysisService.SendProtos_GetGuildFurnitureBuildInfoRequest(imessage);
        break;
      case GuildFurnitureBuildRequest _:
        ProtocolAnalysisService.SendProtos_GuildFurnitureBuildRequest(imessage);
        break;
      case GMGuildRepairRequest _:
        ProtocolAnalysisService.SendProtos_GMGuildRepairRequest(imessage);
        break;
      case GetProductionInfoRequest _:
        ProtocolAnalysisService.SendProtos_GetProductionInfoRequest(imessage);
        break;
      case ProductionFactoryUpgradeRequest _:
        ProtocolAnalysisService.SendProtos_ProductionFactoryUpgradeRequest(imessage);
        break;
      case ProductionDeviceUpgradeRequest _:
        ProtocolAnalysisService.SendProtos_ProductionDeviceUpgradeRequest(imessage);
        break;
      case ProductionClaimRequest _:
        ProtocolAnalysisService.SendProtos_ProductionClaimRequest(imessage);
        break;
      case ProductionItemChangeRequest _:
        ProtocolAnalysisService.SendProtos_ProductionItemChangeRequest(imessage);
        break;
      default:
        throw new Exception("SendCommand Exception : 不支持的消息类型!");
    }
  }

  public static void SendEmptyCommand(int msgID)
  {
    if (msgID == 2)
    {
      NetworkManager.SendMessage(new Contract()
      {
        type = 0,
        id = 2U,
        route = "gate.Entry",
        data = (byte[]) null
      }, PacketType.Data);
    }
    else
    {
      if (msgID != 1199539086)
        throw new Exception("SendCommand Exception :没有对应的消息类型!");
      NetworkManager.SendMessage(new Contract()
      {
        type = 0,
        id = 1199539086U,
        route = "scene.SceneInteractiveChangeRequest{",
        data = (byte[]) null
      }, PacketType.Data);
    }
  }

  private static void SendProtos_BackPackListRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as BackPackListRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 1U,
      route = "game.game.BackPackListRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_SetCurrentSquadRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as SetCurrentSquadRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 3U,
      route = "game.game.SetCurrentSquadRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_AddBackItemRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as AddBackItemRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 4U,
      route = "game.game.AddBackItemRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_BagItemProcessRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as BagItemProcessRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 5U,
      route = "game.game.BagItemProcessRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_PlayerDataRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as PlayerDataRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 6U,
      route = "game.game.PlayerDataRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_ChangeWeaponRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as ChangeWeaponRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 8U,
      route = "game.game.ChangeWeaponRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_CharacterSquadInfoRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as CharacterSquadInfoRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 9U,
      route = "game.game.CharacterSquadInfoRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_ChangeSquadRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as ChangeSquadRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 10U,
      route = "game.game.ChangeSquadRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_ItemLockRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as ItemLockRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 11U,
      route = "game.game.ItemLockRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_Generic10ArgsLog(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as Generic10ArgsLog));
    NetworkManager.SendMessage(new Contract()
    {
      type = 1,
      id = 12U,
      route = "game.game.Generic10ArgsLog",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_CityNodeInfosRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as CityNodeInfosRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 13U,
      route = "game.game.CityNodeInfosRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_SettleDataRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as SettleDataRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 14U,
      route = "game.game.SettleDataRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_ModLvUpRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as ModLvUpRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 15U,
      route = "game.game.ModLvUpRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_ModChangeRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as ModChangeRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 16U /*0x10*/,
      route = "game.game.ModChangeRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_ModUnloadRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as ModUnloadRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 17U,
      route = "game.game.ModUnloadRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_CheatUnlockCityRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as CheatUnlockCityRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 18U,
      route = "game.game.CheatUnlockCityRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_UseBackItemRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as UseBackItemRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 19U,
      route = "game.game.UseBackItemRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_QuestListRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as QuestListRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 20U,
      route = "game.game.QuestListRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_QuestRewardRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as QuestRewardRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 22U,
      route = "game.game.QuestRewardRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_ShopBuyRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as ShopBuyRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 24U,
      route = "game.game.ShopBuyRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_PlayerCheckRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as PlayerCheckRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 26U,
      route = "game.game.PlayerCheckRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_BattleQuestRewardRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as BattleQuestRewardRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 27U,
      route = "game.game.BattleQuestRewardRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_ExaminationReadyTimestampRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as ExaminationReadyTimestampRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 28U,
      route = "game.game.ExaminationReadyTimestampRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_ExaminationSettleRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as ExaminationSettleRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 29U,
      route = "game.game.ExaminationSettleRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_CheatAddMRRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as CheatAddMRRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 30U,
      route = "game.game.CheatAddMRRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_CraftRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as CraftRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 31U /*0x1F*/,
      route = "game.game.CraftRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_CraftListRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as CraftListRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 32U /*0x20*/,
      route = "game.game.CraftListRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_CraftAccelerateRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as CraftAccelerateRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 33U,
      route = "game.game.CraftAccelerateRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_CheatAddEquipmentExpRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as CheatAddEquipmentExpRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 34U,
      route = "game.game.CheatAddEquipmentExpRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_CraftCancelRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as CraftCancelRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 35U,
      route = "game.game.CraftCancelRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_CraftClaimRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as CraftClaimRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 36U,
      route = "game.game.CraftClaimRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_CheatPlayerLvUpRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as CheatPlayerLvUpRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 37U,
      route = "game.game.CheatPlayerLvUpRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_CheatGraduateRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as CheatGraduateRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 38U,
      route = "game.game.CheatGraduateRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_TrackTaskRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as TrackTaskRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 39U,
      route = "game.game.TrackTaskRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_CancelTrackTaskRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as CancelTrackTaskRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 40U,
      route = "game.game.CancelTrackTaskRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_GetAtlasInfoRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as GetAtlasInfoRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 41U,
      route = "game.game.GetAtlasInfoRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_UseRewardChestItemRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as UseRewardChestItemRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 42U,
      route = "game.game.UseRewardChestItemRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_CheatAddRewardChestRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as CheatAddRewardChestRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 43U,
      route = "game.game.CheatAddRewardChestRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_SetQuestStepsRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as SetQuestStepsRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 44U,
      route = "game.game.SetQuestStepsRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_CheatSetQuestRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as CheatSetQuestRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 45U,
      route = "game.game.CheatSetQuestRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_ChooseQuestRewardRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as ChooseQuestRewardRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 46U,
      route = "game.game.ChooseQuestRewardRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_GetCurrentShowCharacterRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as GetCurrentShowCharacterRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 47U,
      route = "game.game.GetCurrentShowCharacterRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_SetCurrentShowCharacterRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as SetCurrentShowCharacterRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 48U /*0x30*/,
      route = "game.game.SetCurrentShowCharacterRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_QuestTagStatRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as QuestTagStatRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 49U,
      route = "game.game.QuestTagStatRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_SetNodeHiddenRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as SetNodeHiddenRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 50U,
      route = "game.game.SetNodeHiddenRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_NameSquadRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as NameSquadRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 51U,
      route = "game.game.NameSquadRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_ItemTrackListRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as ItemTrackListRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 52U,
      route = "game.game.ItemTrackListRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_TrackItemRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as TrackItemRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 53U,
      route = "game.game.TrackItemRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_CancelTrackItemRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as CancelTrackItemRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 54U,
      route = "game.game.CancelTrackItemRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_MailFetchRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as MailFetchRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 55U,
      route = "game.game.MailFetchRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_MailReadRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as MailReadRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 56U,
      route = "game.game.MailReadRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_MailReceiveRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as MailReceiveRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 57U,
      route = "game.game.MailReceiveRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_MailDeleteRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as MailDeleteRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 58U,
      route = "game.game.MailDeleteRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_SendMessageRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as SendMessageRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 59U,
      route = "gate.SendMessageRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_GetHistoryMessageRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as GetHistoryMessageRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 61U,
      route = "game.game.GetHistoryMessageRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_ReportMessageRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as ReportMessageRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 62U,
      route = "game.game.ReportMessageRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_SearchUserRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as SearchUserRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 63U /*0x3F*/,
      route = "game.game.SearchUserRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_GetFriendListRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as GetFriendListRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 64U /*0x40*/,
      route = "game.game.GetFriendListRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_AddFriendRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as AddFriendRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 65U,
      route = "game.game.AddFriendRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_AcceptFriendRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as AcceptFriendRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 66U,
      route = "game.game.AcceptFriendRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_RemoveFriendRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as RemoveFriendRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 68U,
      route = "game.game.RemoveFriendRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_BlockFriendRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as BlockFriendRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 69U,
      route = "game.game.BlockFriendRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_UnblockFriendRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as UnblockFriendRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 70U,
      route = "game.game.UnblockFriendRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_GetRecentChatPlayerRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as GetRecentChatPlayerRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 72U,
      route = "game.game.GetRecentChatPlayerRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_ShopInfoRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as ShopInfoRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 73U,
      route = "game.game.ShopInfoRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_GrowthRebateGetRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as GrowthRebateGetRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 74U,
      route = "game.game.GrowthRebateGetRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_CheatSetSliceRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as CheatSetSliceRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 76U,
      route = "game.game.CheatSetSliceRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_ReceiveQuestRewardRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as ReceiveQuestRewardRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 77U,
      route = "game.game.ReceiveQuestRewardRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_GetProfileRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as GetProfileRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 78U,
      route = "game.game.GetProfileRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_SetProfileCharacterRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as SetProfileCharacterRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 79U,
      route = "game.game.SetProfileCharacterRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_SetAvatarRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as SetAvatarRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 80U /*0x50*/,
      route = "game.game.SetAvatarRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_SetNicknameRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as SetNicknameRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 81U,
      route = "game.game.SetNicknameRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_FeatureRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as FeatureRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 83U,
      route = "game.game.FeatureRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_GetLibraryDataRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as GetLibraryDataRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 84U,
      route = "game.game.GetLibraryDataRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_ModRevealRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as ModRevealRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 85U,
      route = "game.game.ModRevealRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_ModRecastRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as ModRecastRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 86U,
      route = "game.game.ModRecastRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_ModCastRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as ModCastRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 87U,
      route = "game.game.ModCastRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_AddQuestPoolRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as AddQuestPoolRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 88U,
      route = "game.game.AddQuestPoolRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_GetEnemyKillInfoRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as GetEnemyKillInfoRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 89U,
      route = "game.game.GetEnemyKillInfoRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_LogPushRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as LogPushRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 90U,
      route = "game.game.LogPushRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_AchievementListRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as AchievementListRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 91U,
      route = "game.game.AchievementListRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_AchievementRewardRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as AchievementRewardRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 92U,
      route = "game.game.AchievementRewardRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_InteractionStateListRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as InteractionStateListRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 93U,
      route = "game.game.InteractionStateListRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_ServerTagListRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as ServerTagListRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 95U,
      route = "game.game.ServerTagListRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_QuestConditionAchievementPushRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as QuestConditionAchievementPushRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 97U,
      route = "game.game.QuestConditionAchievementPushRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_CheatSignInRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as CheatSignInRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 98U,
      route = "game.game.CheatSignInRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_SkinChangeColorRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as SkinChangeColorRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 99U,
      route = "game.game.SkinChangeColorRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_PolarizationRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as PolarizationRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 100U,
      route = "game.game.PolarizationRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_QuestStartRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as QuestStartRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 101U,
      route = "game.game.QuestStartRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_MRItemCompletedRankRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as MRItemCompletedRankRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 102U,
      route = "game.game.MRItemCompletedRankRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_WellingInfoRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as WellingInfoRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 103U,
      route = "game.game.WellingInfoRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_WellingPointRewardRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as WellingPointRewardRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 104U,
      route = "game.game.WellingPointRewardRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_CheatAddWellingPointsRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as CheatAddWellingPointsRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 105U,
      route = "game.game.CheatAddWellingPointsRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_TowerSquadInfoRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as TowerSquadInfoRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 106U,
      route = "game.game.TowerSquadInfoRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_SetTowerSquadNameRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as SetTowerSquadNameRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 107U,
      route = "game.game.SetTowerSquadNameRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_SetCurrentTowerSquadRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as SetCurrentTowerSquadRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 108U,
      route = "game.game.SetCurrentTowerSquadRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_LoadTowerRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as LoadTowerRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 109U,
      route = "game.game.LoadTowerRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_UnloadTowerRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as UnloadTowerRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 110U,
      route = "game.game.UnloadTowerRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_SetTowerSquadRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as SetTowerSquadRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 111U,
      route = "game.game.SetTowerSquadRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_WildOfferRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as WildOfferRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 112U /*0x70*/,
      route = "game.game.WildOfferRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_WildOfferPurchaseRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as WildOfferPurchaseRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 113U,
      route = "game.game.WildOfferPurchaseRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_GambleInfoRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as GambleInfoRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 114U,
      route = "game.game.GambleInfoRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_GamblePlayRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as GamblePlayRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 115U,
      route = "game.game.GamblePlayRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_ItemDropWorldPoolRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as ItemDropWorldPoolRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 117U,
      route = "game.game.ItemDropWorldPoolRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_FakeGambleInfoRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as FakeGambleInfoRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 118U,
      route = "game.game.FakeGambleInfoRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_FakeGamblePlayRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as FakeGamblePlayRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 119U,
      route = "game.game.FakeGamblePlayRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_StepPushRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as StepPushRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 120U,
      route = "game.game.StepPushRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_CheatFullRankAllModRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as CheatFullRankAllModRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 121U,
      route = "game.game.CheatFullRankAllModRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_ProfileRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as ProfileRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 122U,
      route = "gate.ProfileRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_ModAllUnloadRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as ModAllUnloadRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 123U,
      route = "game.game.ModAllUnloadRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_TalentTreeInfoRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as TalentTreeInfoRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 124U,
      route = "game.game.TalentTreeInfoRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_UnlockTalentRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as UnlockTalentRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 125U,
      route = "game.game.UnlockTalentRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_ReputationRankUpRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as ReputationRankUpRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 126U,
      route = "game.game.ReputationRankUpRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_IngameInteractionChangeRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as IngameInteractionChangeRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = (uint) sbyte.MaxValue,
      route = "game.game.IngameInteractionChangeRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_RoadSRankInfoRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as RoadSRankInfoRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 128U /*0x80*/,
      route = "game.game.RoadSRankInfoRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_RoadSRankRewardRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as RoadSRankRewardRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 129U,
      route = "game.game.RoadSRankRewardRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_ReactorInfoRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as ReactorInfoRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 130U,
      route = "game.game.ReactorInfoRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_ReactorUpgradeRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as ReactorUpgradeRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 131U,
      route = "game.game.ReactorUpgradeRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_ReactorClaimRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as ReactorClaimRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 132U,
      route = "game.game.ReactorClaimRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_ReactorMaterialChangeRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as ReactorMaterialChangeRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 133U,
      route = "game.game.ReactorMaterialChangeRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_ReactorStuffRankUpRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as ReactorStuffRankUpRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 134U,
      route = "game.game.ReactorStuffRankUpRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_EventListRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as EventListRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 135U,
      route = "game.game.EventListRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_SevenDaysCheckInfoRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as SevenDaysCheckInfoRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 136U,
      route = "game.game.SevenDaysCheckInfoRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_SevenDaysCheckRewardRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as SevenDaysCheckRewardRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 137U,
      route = "game.game.SevenDaysCheckRewardRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_RoadSRankIncentiveInfoRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as RoadSRankIncentiveInfoRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 138U,
      route = "game.game.RoadSRankIncentiveInfoRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_RoadSRankIncentiveRewardRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as RoadSRankIncentiveRewardRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 139U,
      route = "game.game.RoadSRankIncentiveRewardRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_ReservationRewardInfoRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as ReservationRewardInfoRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 140U,
      route = "game.game.ReservationRewardInfoRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_ReservationRewardRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as ReservationRewardRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 141U,
      route = "game.game.ReservationRewardRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_SocialMediaSharedInfoRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as SocialMediaSharedInfoRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 142U,
      route = "game.game.SocialMediaSharedInfoRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_SocialMediaShareRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as SocialMediaShareRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 143U,
      route = "game.game.SocialMediaShareRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_NoobBookInfoRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as NoobBookInfoRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 144U /*0x90*/,
      route = "game.game.NoobBookInfoRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_NoobBookItemsRewardRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as NoobBookItemsRewardRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 145U,
      route = "game.game.NoobBookItemsRewardRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_MainNoobBookRewardRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as MainNoobBookRewardRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 146U,
      route = "game.game.MainNoobBookRewardRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_RogueSquadInfoRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as RogueSquadInfoRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 147U,
      route = "game.game.RogueSquadInfoRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_ChangeRogueSquadRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as ChangeRogueSquadRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 148U,
      route = "game.game.ChangeRogueSquadRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_CheatUnlockAllEnemyRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as CheatUnlockAllEnemyRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 149U,
      route = "game.game.CheatUnlockAllEnemyRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_SocialMediaRewardRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as SocialMediaRewardRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 151U,
      route = "game.game.SocialMediaRewardRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_ChooseOptionalBoxItemRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as ChooseOptionalBoxItemRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 152U,
      route = "game.game.ChooseOptionalBoxItemRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_NpcExchangeInfoRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as NpcExchangeInfoRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 153U,
      route = "game.game.NpcExchangeInfoRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_NpcExchangeRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as NpcExchangeRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 154U,
      route = "game.game.NpcExchangeRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_RoadSRankAllRewardRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as RoadSRankAllRewardRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 155U,
      route = "game.game.RoadSRankAllRewardRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_CityExplorationInfoRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as CityExplorationInfoRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 156U,
      route = "game.game.CityExplorationInfoRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_ExplorationAreaRewardRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as ExplorationAreaRewardRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 157U,
      route = "game.game.ExplorationAreaRewardRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_ExplorationCityRewardRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as ExplorationCityRewardRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 158U,
      route = "game.game.ExplorationCityRewardRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_CheatAllEquipmentLvUpToMaxRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as CheatAllEquipmentLvUpToMaxRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 159U,
      route = "game.game.CheatAllEquipmentLvUpToMaxRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_CreatePaymentRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as CreatePaymentRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 160U /*0xA0*/,
      route = "game.game.CreatePaymentRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_ActivityChapterInfoRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as ActivityChapterInfoRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 162U,
      route = "game.game.ActivityChapterInfoRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_BattlePassInfoRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as BattlePassInfoRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 163U,
      route = "game.game.BattlePassInfoRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_BattlePassRewardedInfoRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as BattlePassRewardedInfoRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 164U,
      route = "game.game.BattlePassRewardedInfoRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_BattlePassRewardRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as BattlePassRewardRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 165U,
      route = "game.game.BattlePassRewardRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_BattlePassTaskInfoRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as BattlePassTaskInfoRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 166U,
      route = "game.game.BattlePassTaskInfoRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_BattlePassTaskRewardRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as BattlePassTaskRewardRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 167U,
      route = "game.game.BattlePassTaskRewardRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_WheelInfoRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as WheelInfoRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 168U,
      route = "game.game.WheelInfoRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_SetWheelItemRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as SetWheelItemRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 169U,
      route = "game.game.SetWheelItemRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_ActivationInfoRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as ActivationInfoRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 170U,
      route = "game.game.ActivationInfoRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_ActivationTaskCompleteRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as ActivationTaskCompleteRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 171U,
      route = "game.game.ActivationTaskCompleteRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_ActivationRewardRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as ActivationRewardRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 172U,
      route = "game.game.ActivationRewardRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_SkinChangeAccessoryRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as SkinChangeAccessoryRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 173U,
      route = "game.game.SkinChangeAccessoryRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_AnnouncementInfoRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as AnnouncementInfoRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 174U,
      route = "game.game.AnnouncementInfoRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_ReputationTaskInfoRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as ReputationTaskInfoRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 175U,
      route = "game.game.ReputationTaskInfoRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_ReputationTaskRewardRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as ReputationTaskRewardRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 176U /*0xB0*/,
      route = "game.game.ReputationTaskRewardRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_RedPointListRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as RedPointListRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 177U,
      route = "game.game.RedPointListRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_RedPointCheckRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as RedPointCheckRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 178U,
      route = "game.game.RedPointCheckRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_RedPointMapInfoRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as RedPointMapInfoRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 179U,
      route = "game.game.RedPointMapInfoRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_ModSetLoadMapRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as ModSetLoadMapRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 180U,
      route = "game.game.ModSetLoadMapRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_FeedbackRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as FeedbackRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 181U,
      route = "game.game.FeedbackRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_LoadGuildInfoRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as LoadGuildInfoRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 182U,
      route = "game.game.LoadGuildInfoRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_GetGuildListRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as GetGuildListRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 183U,
      route = "game.game.GetGuildListRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_SearchGuildInfoRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as SearchGuildInfoRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 184U,
      route = "game.game.SearchGuildInfoRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_GetGuildMembersRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as GetGuildMembersRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 185U,
      route = "game.game.GetGuildMembersRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_CreateGuildRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as CreateGuildRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 186U,
      route = "game.game.CreateGuildRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_ApplyJoinGuildRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as ApplyJoinGuildRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 187U,
      route = "game.game.ApplyJoinGuildRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_OperateGuildRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as OperateGuildRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 188U,
      route = "game.game.OperateGuildRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_GetApplyGuildMemberListRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as GetApplyGuildMemberListRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 190U,
      route = "game.game.GetApplyGuildMemberListRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_ExitGuildRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as ExitGuildRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 191U,
      route = "game.game.ExitGuildRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_ReputationBindRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as ReputationBindRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 192U /*0xC0*/,
      route = "game.game.ReputationBindRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_WeaponRackInfoRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as WeaponRackInfoRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 193U,
      route = "game.game.WeaponRackInfoRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_WeaponRackLoadRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as WeaponRackLoadRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 194U,
      route = "game.game.WeaponRackLoadRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_WeaponRackUnloadRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as WeaponRackUnloadRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 195U,
      route = "game.game.WeaponRackUnloadRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_GetGuildItemListRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as GetGuildItemListRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 196U,
      route = "game.game.GetGuildItemListRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_DonateGuildRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as DonateGuildRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 197U,
      route = "game.game.DonateGuildRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_GetGuildDonateRecordRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as GetGuildDonateRecordRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 198U,
      route = "game.game.GetGuildDonateRecordRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_GambleGuaranteeRewardRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as GambleGuaranteeRewardRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 199U,
      route = "game.game.GambleGuaranteeRewardRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_GetGuildRepairListRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as GetGuildRepairListRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 201U,
      route = "game.game.GetGuildRepairListRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_GuildRepairRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as GuildRepairRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 202U,
      route = "game.game.GuildRepairRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_CubeUpgradeRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as CubeUpgradeRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 203U,
      route = "game.game.CubeUpgradeRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_EnterSceneRoomRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as EnterSceneRoomRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 204U,
      route = "gate.EnterSceneRoomRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_SpecialLevelInfoRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as SpecialLevelInfoRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 206U,
      route = "game.game.SpecialLevelInfoRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_WeeklyQuestInfoRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as WeeklyQuestInfoRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 207U,
      route = "game.game.WeeklyQuestInfoRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_ModFullRankWithCoreRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as ModFullRankWithCoreRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 208U /*0xD0*/,
      route = "game.game.ModFullRankWithCoreRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_SetIntroduceRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as SetIntroduceRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 209U,
      route = "game.game.SetIntroduceRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_GetTeamIdRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as GetTeamIdRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 212U,
      route = "game.game.GetTeamIdRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_InviteTeamRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as InviteTeamRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 213U,
      route = "game.game.InviteTeamRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_InviteBackTeamRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as InviteBackTeamRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 214U,
      route = "game.game.InviteBackTeamRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_JoinTeamRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as JoinTeamRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 215U,
      route = "game.game.JoinTeamRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_EnterOtherTeamRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as EnterOtherTeamRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 216U,
      route = "game.game.EnterOtherTeamRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_OperateTeamRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as OperateTeamRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 217U,
      route = "game.game.OperateTeamRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_InviteJoinSceneRoomRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as InviteJoinSceneRoomRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 222U,
      route = "game.game.InviteJoinSceneRoomRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_SceneInteractiveChangeRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as SceneInteractiveChangeRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 224U /*0xE0*/,
      route = "scene.scene.SceneInteractiveChangeRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_SetUserIconRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as SetUserIconRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 227U,
      route = "game.game.SetUserIconRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_GetPersonalMarketHistoryRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as GetPersonalMarketHistoryRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 228U,
      route = "interactive.interactive.GetPersonalMarketHistoryRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_GetPersonalMarketOrderRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as GetPersonalMarketOrderRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 229U,
      route = "interactive.interactive.GetPersonalMarketOrderRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_PlaceMarketOrderRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as PlaceMarketOrderRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 230U,
      route = "game.game.PlaceMarketOrderRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_CancelMarketOrderRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as CancelMarketOrderRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 231U,
      route = "game.game.CancelMarketOrderRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_PurchaseMarketOrderRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as PurchaseMarketOrderRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 232U,
      route = "game.game.PurchaseMarketOrderRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_GetItemPriceLadderRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as GetItemPriceLadderRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 233U,
      route = "interactive.interactive.GetItemPriceLadderRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_CreateMarketAuctionRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as CreateMarketAuctionRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 234U,
      route = "game.game.CreateMarketAuctionRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_CancelMarketAuctionRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as CancelMarketAuctionRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 235U,
      route = "game.game.CancelMarketAuctionRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_BidMarketAuctionRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as BidMarketAuctionRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 236U,
      route = "game.game.BidMarketAuctionRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_GetPersonalMarketAuctionRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as GetPersonalMarketAuctionRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 237U,
      route = "interactive.interactive.GetPersonalMarketAuctionRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_SearchModMarketAuctionRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as SearchModMarketAuctionRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 238U,
      route = "interactive.interactive.SearchModMarketAuctionRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_SearchPetMarketAuctionRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as SearchPetMarketAuctionRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 239U,
      route = "interactive.interactive.SearchPetMarketAuctionRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_GetMarketAuctionInfoRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as GetMarketAuctionInfoRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 242U,
      route = "interactive.interactive.GetMarketAuctionInfoRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_CheatWildOfferRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as CheatWildOfferRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 243U,
      route = "game.game.CheatWildOfferRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_InviteJoinBackSceneRoomRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as InviteJoinBackSceneRoomRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 244U,
      route = "game.game.InviteJoinBackSceneRoomRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_PlayerCheckChooseOptionalBoxRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as PlayerCheckChooseOptionalBoxRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 247U,
      route = "game.game.PlayerCheckChooseOptionalBoxRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_AppleReceiptVerifyRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as AppleReceiptVerifyRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 248U,
      route = "game.game.AppleReceiptVerifyRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_GetSceneRoomListRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as GetSceneRoomListRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 249U,
      route = "gate.GetSceneRoomListRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_GetFriendSettingRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as GetFriendSettingRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 250U,
      route = "game.game.GetFriendSettingRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_SetFriendSettingRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as SetFriendSettingRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 251U,
      route = "game.game.SetFriendSettingRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_ClearRedPointRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as ClearRedPointRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 252U,
      route = "game.game.ClearRedPointRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_SetUserIconFrameRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as SetUserIconFrameRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 254U,
      route = "game.game.SetUserIconFrameRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_SetUserThemeRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as SetUserThemeRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = (uint) byte.MaxValue,
      route = "game.game.SetUserThemeRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_NewYearInfoRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as NewYearInfoRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 257U,
      route = "game.game.NewYearInfoRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_JoinSceneRoomPosRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as JoinSceneRoomPosRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 260U,
      route = "gate.JoinSceneRoomPosRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_ExchangeItemRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as ExchangeItemRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 261U,
      route = "game.game.ExchangeItemRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_RivenShopInfoRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as RivenShopInfoRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 262U,
      route = "game.game.RivenShopInfoRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_WeeklyQuestRefreshCheckRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as WeeklyQuestRefreshCheckRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 264U,
      route = "game.game.WeeklyQuestRefreshCheckRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_RivenShopRefreshCheckRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as RivenShopRefreshCheckRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 265U,
      route = "game.game.RivenShopRefreshCheckRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_EventChangeInfoRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as EventChangeInfoRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 269U,
      route = "game.game.EventChangeInfoRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_MonthPassCheckRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as MonthPassCheckRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 270U,
      route = "game.game.MonthPassCheckRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_RedeemRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as RedeemRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 271U,
      route = "game.game.RedeemRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_LogOffRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as LogOffRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 272U,
      route = "game.game.LogOffRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_CreateTownInteractiveRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as CreateTownInteractiveRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 275U,
      route = "scene.scene.CreateTownInteractiveRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_ChangeTownInteractiveRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as ChangeTownInteractiveRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 276U,
      route = "scene.scene.ChangeTownInteractiveRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_DeleteTownInteractiveRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as DeleteTownInteractiveRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 277U,
      route = "scene.scene.DeleteTownInteractiveRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_AirTypeEventInfoRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as AirTypeEventInfoRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 280U,
      route = "game.game.AirTypeEventInfoRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_BroadcastInfoRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as BroadcastInfoRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 283U,
      route = "game.game.BroadcastInfoRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_GetGuildRecordRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as GetGuildRecordRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 285U,
      route = "game.game.GetGuildRecordRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_GetMarketOrderItemLockRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as GetMarketOrderItemLockRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 286U,
      route = "interactive.interactive.GetMarketOrderItemLockRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_LevelBeginRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as LevelBeginRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 287U,
      route = "game.game.LevelBeginRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_LevelEnemyDropRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as LevelEnemyDropRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 288U,
      route = "game.game.LevelEnemyDropRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_SendTeamLoadSceneRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as SendTeamLoadSceneRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 289U,
      route = "game.game.SendTeamLoadSceneRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_EventSingCheckInfoRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as EventSingCheckInfoRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 291U,
      route = "game.game.EventSingCheckInfoRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_EventSingCheckRewardRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as EventSingCheckRewardRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 292U,
      route = "game.game.EventSingCheckRewardRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_GMTeamEnterLevelRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as GMTeamEnterLevelRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 294U,
      route = "game.game.GMTeamEnterLevelRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_GetBiddenAuctionRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as GetBiddenAuctionRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 296U,
      route = "interactive.interactive.GetBiddenAuctionRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_StageEventInfoRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as StageEventInfoRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 297U,
      route = "game.game.StageEventInfoRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_StageMissionRewardRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as StageMissionRewardRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 298U,
      route = "game.game.StageMissionRewardRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_MarketDailyActionCountRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as MarketDailyActionCountRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 304U,
      route = "interactive.interactive.MarketDailyActionCountRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_GetMarketStatusRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as GetMarketStatusRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 305U,
      route = "interactive.interactive.GetMarketStatusRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_DeleteRecentChatPlayerRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as DeleteRecentChatPlayerRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 306U,
      route = "game.game.DeleteRecentChatPlayerRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_LimitedShopInfoRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as LimitedShopInfoRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 307U,
      route = "game.game.LimitedShopInfoRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_LimitedShopBuyRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as LimitedShopBuyRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 308U,
      route = "game.game.LimitedShopBuyRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_ReportTokenRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as ReportTokenRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 310U,
      route = "game.game.ReportTokenRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_V2BattlePassInfoRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as V2BattlePassInfoRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 313U,
      route = "game.game.V2BattlePassInfoRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_V2BattlePassRewardRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as V2BattlePassRewardRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 314U,
      route = "game.game.V2BattlePassRewardRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_V2BattlePassTaskRewardRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as V2BattlePassTaskRewardRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 315U,
      route = "game.game.V2BattlePassTaskRewardRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_GetAnnouncementRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as GetAnnouncementRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 317U,
      route = "game.game.GetAnnouncementRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_CurrencyExchangeRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as CurrencyExchangeRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 318U,
      route = "game.game.CurrencyExchangeRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_EventMilestoneInfoRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as EventMilestoneInfoRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 319U,
      route = "game.game.EventMilestoneInfoRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_EventBountyInfoRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as EventBountyInfoRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 321U,
      route = "game.game.EventBountyInfoRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_EventAcceptBountyRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as EventAcceptBountyRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 322U,
      route = "game.game.EventAcceptBountyRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_EventPickRandomBountyRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as EventPickRandomBountyRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 323U,
      route = "game.game.EventPickRandomBountyRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_EventBountyRewardRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as EventBountyRewardRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 325U,
      route = "game.game.EventBountyRewardRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_GetMilestoneRewardRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as GetMilestoneRewardRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 326U,
      route = "game.game.GetMilestoneRewardRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_EventCancelBountyRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as EventCancelBountyRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 327U,
      route = "game.game.EventCancelBountyRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_EventRedPointRefreshCheckRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as EventRedPointRefreshCheckRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 328U,
      route = "game.game.EventRedPointRefreshCheckRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_CheatAddBountyRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as CheatAddBountyRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 329U,
      route = "game.game.CheatAddBountyRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_SystemBoostInfoRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as SystemBoostInfoRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 330U,
      route = "game.game.SystemBoostInfoRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_ChangeFrameSkinRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as ChangeFrameSkinRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 331U,
      route = "game.game.ChangeFrameSkinRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_SetFrameFavoriteRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as SetFrameFavoriteRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 332U,
      route = "game.game.SetFrameFavoriteRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_ActivityPickRewardRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as ActivityPickRewardRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 333U,
      route = "game.game.ActivityPickRewardRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_SettleActivityLevelRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as SettleActivityLevelRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 334U,
      route = "game.game.SettleActivityLevelRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_LevelResourceRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as LevelResourceRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 335U,
      route = "game.game.LevelResourceRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_OverrideStrikeInfoRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as OverrideStrikeInfoRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 336U,
      route = "game.game.OverrideStrikeInfoRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_OverrideStrikeRefreshCheckRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as OverrideStrikeRefreshCheckRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 337U,
      route = "game.game.OverrideStrikeRefreshCheckRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_StalkerDropRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as StalkerDropRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 339U,
      route = "game.game.StalkerDropRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_CheatStalkerWeightSetRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as CheatStalkerWeightSetRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 340U,
      route = "game.game.CheatStalkerWeightSetRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_MatchTeamAddRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as MatchTeamAddRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 341U,
      route = "game.game.MatchTeamAddRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_MatchTeamCancelRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as MatchTeamCancelRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 342U,
      route = "game.game.MatchTeamCancelRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_MatchTeamEnterLevelRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as MatchTeamEnterLevelRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 343U,
      route = "game.game.MatchTeamEnterLevelRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_ReportRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as ReportRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 345U,
      route = "game.game.ReportRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_CheatGetAllShownModRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as CheatGetAllShownModRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 347U,
      route = "game.game.CheatGetAllShownModRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_MarketOrderAttendRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as MarketOrderAttendRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 350U,
      route = "game.game.MarketOrderAttendRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_MarketOrderUnfollowRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as MarketOrderUnfollowRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 351U,
      route = "game.game.MarketOrderUnfollowRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_MarketAuctionAttentionListRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as MarketAuctionAttentionListRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 352U,
      route = "game.game.MarketAuctionAttentionListRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_MarketAuctionAttendRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as MarketAuctionAttendRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 353U,
      route = "game.game.MarketAuctionAttendRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_MarketAuctionUnfollowRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as MarketAuctionUnfollowRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 354U,
      route = "game.game.MarketAuctionUnfollowRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_MarketOrderAttentionListRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as MarketOrderAttentionListRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 355U,
      route = "game.game.MarketOrderAttentionListRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_AlertEventInfoRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as AlertEventInfoRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 356U,
      route = "game.game.AlertEventInfoRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_AlertEventRefreshCheckRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as AlertEventRefreshCheckRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 358U,
      route = "game.game.AlertEventRefreshCheckRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_CheatCustomizeRivenModRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as CheatCustomizeRivenModRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 359U,
      route = "game.game.CheatCustomizeRivenModRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_GetRecentlyTeamPlayersRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as GetRecentlyTeamPlayersRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 360U,
      route = "game.game.GetRecentlyTeamPlayersRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_SendPhoneVerificationCodeRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as SendPhoneVerificationCodeRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 361U,
      route = "game.game.SendPhoneVerificationCodeRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_GetPhoneNumberBindInfoRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as GetPhoneNumberBindInfoRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 362U,
      route = "game.game.GetPhoneNumberBindInfoRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_BindPhoneNumberRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as BindPhoneNumberRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 363U,
      route = "game.game.BindPhoneNumberRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_UnBindPhoneNumberRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as UnBindPhoneNumberRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 364U,
      route = "game.game.UnBindPhoneNumberRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_GetPhoneNumberBindRewardRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as GetPhoneNumberBindRewardRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 365U,
      route = "game.game.GetPhoneNumberBindRewardRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_RoadSRankBreakRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as RoadSRankBreakRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 366U,
      route = "game.game.RoadSRankBreakRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_RoadSRankBreakProgressRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as RoadSRankBreakProgressRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 367U,
      route = "game.game.RoadSRankBreakProgressRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_HuaweiPaymentVerifyRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as HuaweiPaymentVerifyRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 368U,
      route = "game.game.HuaweiPaymentVerifyRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_HonorPaymentVerifyRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as HonorPaymentVerifyRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 369U,
      route = "game.game.HonorPaymentVerifyRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_SwitchModCarrierRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as SwitchModCarrierRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 370U,
      route = "game.game.SwitchModCarrierRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_ChangeCarrierNameRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as ChangeCarrierNameRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 371U,
      route = "game.game.ChangeCarrierNameRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_SetFriendNotesRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as SetFriendNotesRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 372U,
      route = "game.game.SetFriendNotesRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_GetFriendNotesRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as GetFriendNotesRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 373U,
      route = "game.game.GetFriendNotesRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_QuestionnaireGetCompletedRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as QuestionnaireGetCompletedRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 374U,
      route = "game.game.QuestionnaireGetCompletedRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_QuestionnaireSubmitRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as QuestionnaireSubmitRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 375U,
      route = "game.game.QuestionnaireSubmitRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_FrameSkillLevelUpRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as FrameSkillLevelUpRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 376U,
      route = "game.game.FrameSkillLevelUpRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_FrameSetSlotSkillRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as FrameSetSlotSkillRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 377U,
      route = "game.game.FrameSetSlotSkillRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_FrameSkillRefreshRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as FrameSkillRefreshRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 378U,
      route = "game.game.FrameSkillRefreshRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_SmeltObjectRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as SmeltObjectRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 379U,
      route = "game.game.SmeltObjectRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_FrameSkillActiveRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as FrameSkillActiveRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 380U,
      route = "game.game.FrameSkillActiveRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_WeaponSlotActiveRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as WeaponSlotActiveRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 381U,
      route = "game.game.WeaponSlotActiveRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_WeaponSwitchAttachmentRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as WeaponSwitchAttachmentRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 382U,
      route = "game.game.WeaponSwitchAttachmentRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_ScienceTreeInfoRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as ScienceTreeInfoRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 383U,
      route = "game.game.ScienceTreeInfoRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_ScienceTreeActiveNodeRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as ScienceTreeActiveNodeRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 384U,
      route = "game.game.ScienceTreeActiveNodeRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_GetGuildResearchInfoRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as GetGuildResearchInfoRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 386U,
      route = "game.game.GetGuildResearchInfoRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_GuildResearchRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as GuildResearchRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 387U,
      route = "game.game.GuildResearchRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_GuildResearchBuyRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as GuildResearchBuyRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 388U,
      route = "game.game.GuildResearchBuyRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_VivoPaymentVerifyRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as VivoPaymentVerifyRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 389U,
      route = "game.game.VivoPaymentVerifyRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_CheatPolarizationRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as CheatPolarizationRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 390U,
      route = "game.game.CheatPolarizationRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_CheatFrameSkillAndWeaponSlotRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as CheatFrameSkillAndWeaponSlotRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 391U,
      route = "game.game.CheatFrameSkillAndWeaponSlotRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_GetChatExpressionFavoriteRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as GetChatExpressionFavoriteRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 392U,
      route = "game.game.GetChatExpressionFavoriteRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_SetChatExpressionFavoriteRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as SetChatExpressionFavoriteRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 393U,
      route = "game.game.SetChatExpressionFavoriteRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_ChangeFrameSkinAccessoryColorRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as ChangeFrameSkinAccessoryColorRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 394U,
      route = "game.game.ChangeFrameSkinAccessoryColorRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_ShopBuyMultipleRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as ShopBuyMultipleRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 395U,
      route = "game.game.ShopBuyMultipleRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_CheatSearchPointRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as CheatSearchPointRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 396U,
      route = "game.game.CheatSearchPointRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_SetUserTitleRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as SetUserTitleRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 397U,
      route = "game.game.SetUserTitleRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_GetPersonalizationDataRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as GetPersonalizationDataRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 398U,
      route = "game.game.GetPersonalizationDataRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_PetIncubationRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as PetIncubationRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 400U,
      route = "game.game.PetIncubationRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_PetIncubationAccelerateRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as PetIncubationAccelerateRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 401U,
      route = "game.game.PetIncubationAccelerateRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_PetIncubationClaimRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as PetIncubationClaimRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 402U,
      route = "game.game.PetIncubationClaimRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_PetTranscribeRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as PetTranscribeRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 403U,
      route = "game.game.PetTranscribeRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_PetTranscribeAccelerateRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as PetTranscribeAccelerateRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 404U,
      route = "game.game.PetTranscribeAccelerateRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_PetTranscribeClaimRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as PetTranscribeClaimRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 405U,
      route = "game.game.PetTranscribeClaimRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_PetFreeRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as PetFreeRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 406U,
      route = "game.game.PetFreeRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_PetIncubationTranscribeInfoRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as PetIncubationTranscribeInfoRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 407U,
      route = "game.game.PetIncubationTranscribeInfoRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_PetLockRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as PetLockRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 408U,
      route = "game.game.PetLockRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_NormalModTransformRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as NormalModTransformRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 409U,
      route = "game.game.NormalModTransformRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_RivenModTransformRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as RivenModTransformRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 410U,
      route = "game.game.RivenModTransformRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_CheatTransformNormalRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as CheatTransformNormalRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 412U,
      route = "game.game.CheatTransformNormalRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_CheatQuestShowMultiRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as CheatQuestShowMultiRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 413U,
      route = "game.game.CheatQuestShowMultiRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_CheatAddLostMailRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as CheatAddLostMailRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 414U,
      route = "game.game.CheatAddLostMailRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_LoginDeviceInfoRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as LoginDeviceInfoRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 415U,
      route = "game.game.LoginDeviceInfoRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_LoginDevicePickRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as LoginDevicePickRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 416U,
      route = "game.game.LoginDevicePickRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_ConveneInfoRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as ConveneInfoRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 417U,
      route = "game.game.ConveneInfoRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_GenerateCodeRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as GenerateCodeRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 418U,
      route = "game.game.GenerateCodeRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_UseInviteCodeRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as UseInviteCodeRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 419U,
      route = "game.game.UseInviteCodeRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_ConveneMissionCompleteRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as ConveneMissionCompleteRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 422U,
      route = "game.game.ConveneMissionCompleteRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_ConveneGetCalledRewardRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as ConveneGetCalledRewardRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 423U,
      route = "game.game.ConveneGetCalledRewardRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_BackInfoRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as BackInfoRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 424U,
      route = "game.game.BackInfoRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_BackSignCheckRewardRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as BackSignCheckRewardRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 425U,
      route = "game.game.BackSignCheckRewardRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_BackMissionCompleteRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as BackMissionCompleteRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 426U,
      route = "game.game.BackMissionCompleteRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_BackRechargeRewardPickRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as BackRechargeRewardPickRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 429U,
      route = "game.game.BackRechargeRewardPickRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_BackNewActiveRewardRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as BackNewActiveRewardRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 431U,
      route = "game.game.BackNewActiveRewardRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_BackMissionPickRewardRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as BackMissionPickRewardRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 432U,
      route = "game.game.BackMissionPickRewardRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_TimedItemRefreshRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as TimedItemRefreshRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 433U,
      route = "game.game.TimedItemRefreshRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_GMPetUpRankRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as GMPetUpRankRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 434U,
      route = "game.game.GMPetUpRankRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_CheatRoadSRankBreakRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as CheatRoadSRankBreakRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 435U,
      route = "game.game.CheatRoadSRankBreakRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_CheatPaymentFinishRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as CheatPaymentFinishRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 436U,
      route = "game.game.CheatPaymentFinishRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_CheatClearShopBuyInfoRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as CheatClearShopBuyInfoRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 447U,
      route = "game.game.CheatClearShopBuyInfoRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_CheatSetBackFlagRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as CheatSetBackFlagRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 448U,
      route = "game.game.CheatSetBackFlagRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_RechargeInfoRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as RechargeInfoRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 449U,
      route = "game.game.RechargeInfoRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_RechargeRewardPickRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as RechargeRewardPickRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 451U,
      route = "game.game.RechargeRewardPickRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_CheatGuildResearchRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as CheatGuildResearchRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 452U,
      route = "game.game.CheatGuildResearchRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_PetNameRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as PetNameRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 453U,
      route = "game.game.PetNameRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_EventChooseMileTypeRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as EventChooseMileTypeRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 454U,
      route = "game.game.EventChooseMileTypeRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_GetMilestoneJoinRewardRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as GetMilestoneJoinRewardRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 455U,
      route = "game.game.GetMilestoneJoinRewardRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_SearchSliceMarketAuctionRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as SearchSliceMarketAuctionRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 456U,
      route = "interactive.interactive.SearchSliceMarketAuctionRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_LostItemPackInfoRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as LostItemPackInfoRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 457U,
      route = "game.game.LostItemPackInfoRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_GetItemFromLostRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as GetItemFromLostRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 458U,
      route = "game.game.GetItemFromLostRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_DestroyItemInLostRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as DestroyItemInLostRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 459U,
      route = "game.game.DestroyItemInLostRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_CheatSetMileScoreRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as CheatSetMileScoreRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 461U,
      route = "game.game.CheatSetMileScoreRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_CheatChangeUserCampRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as CheatChangeUserCampRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 462U,
      route = "game.game.CheatChangeUserCampRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_CheatCompleteBountyRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as CheatCompleteBountyRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 463U,
      route = "game.game.CheatCompleteBountyRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_PurchaseRivenModInfoRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as PurchaseRivenModInfoRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 464U,
      route = "game.game.PurchaseRivenModInfoRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_PurchaseModRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as PurchaseModRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 465U,
      route = "game.game.PurchaseModRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_SteamPaymentVerifyRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as SteamPaymentVerifyRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 468U,
      route = "game.game.SteamPaymentVerifyRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_CheatCleanBagRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as CheatCleanBagRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 1578813870U,
      route = "game.game.CheatCleanBagRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_GetDecorateInfoListRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as GetDecorateInfoListRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 1607069610U,
      route = "game.game.GetDecorateInfoListRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_ChangeDecorateRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as ChangeDecorateRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 583184542U,
      route = "game.game.ChangeDecorateRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_GetFurnitureListRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as GetFurnitureListRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 52603878U,
      route = "game.game.GetFurnitureListRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_PlacementOfFurnitureRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as PlacementOfFurnitureRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 681587223U,
      route = "game.game.PlacementOfFurnitureRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_PutAwayTheFurnitureRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as PutAwayTheFurnitureRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 2093470458U,
      route = "game.game.PutAwayTheFurnitureRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_StatusRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as StatusRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 1141723378U,
      route = "scene.scene.StatusRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_PlayerAction(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as PlayerAction));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 441564157U,
      route = "scene.scene.PlayerAction",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_CreateSceneRoomRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as CreateSceneRoomRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 280036125U,
      route = "gate.CreateSceneRoomRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_JoinSceneRoomRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as JoinSceneRoomRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 102678026U,
      route = "gate.JoinSceneRoomRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_LeaveSceneRoomRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as LeaveSceneRoomRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 1739799933U,
      route = "gate.LeaveSceneRoomRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_SceneMoveRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as SceneMoveRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 371843316U,
      route = "scene.scene.SceneMoveRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_ScenePlayerActionRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as ScenePlayerActionRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 917244817U,
      route = "scene.scene.ScenePlayerActionRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_GetGuildPointInfoRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as GetGuildPointInfoRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 247608259U,
      route = "game.game.GetGuildPointInfoRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_GetGuildPointRewardRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as GetGuildPointRewardRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 8320007U,
      route = "game.game.GetGuildPointRewardRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_GetGuildPointRankRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as GetGuildPointRankRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 1301055267U,
      route = "game.game.GetGuildPointRankRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_GuildQuestRewardRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as GuildQuestRewardRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 884736479U,
      route = "game.game.GuildQuestRewardRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_GMAddGuildPointRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as GMAddGuildPointRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 1175299963U,
      route = "game.game.GMAddGuildPointRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_GuildSueRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as GuildSueRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 280135731U,
      route = "game.game.GuildSueRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_GetGuildFurnitureBuildInfoRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as GetGuildFurnitureBuildInfoRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 1457422090U,
      route = "game.game.GetGuildFurnitureBuildInfoRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_GuildFurnitureBuildRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as GuildFurnitureBuildRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 1672222993U,
      route = "game.game.GuildFurnitureBuildRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_GMGuildRepairRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as GMGuildRepairRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 439235051U,
      route = "game.game.GMGuildRepairRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_GetProductionInfoRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as GetProductionInfoRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 771809917U,
      route = "game.game.GetProductionInfoRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_ProductionFactoryUpgradeRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as ProductionFactoryUpgradeRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 1951875276U,
      route = "game.game.ProductionFactoryUpgradeRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_ProductionDeviceUpgradeRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as ProductionDeviceUpgradeRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 1290295596U,
      route = "game.game.ProductionDeviceUpgradeRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_ProductionClaimRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as ProductionClaimRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 456393628U,
      route = "game.game.ProductionClaimRequest",
      data = byteArray
    }, PacketType.Data);
  }

  private static void SendProtos_ProductionItemChangeRequest(IMessage msg)
  {
    byte[] byteArray = MessageExtensions.ToByteArray((IMessage) (msg as ProductionItemChangeRequest));
    NetworkManager.SendMessage(new Contract()
    {
      type = 0,
      id = 155465448U,
      route = "game.game.ProductionItemChangeRequest",
      data = byteArray
    }, PacketType.Data);
  }
}

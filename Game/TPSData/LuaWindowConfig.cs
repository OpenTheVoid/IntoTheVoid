// Decompiled with JetBrains decompiler
// Type: TPSData.LuaWindowConfig
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
namespace TPSData;

public class LuaWindowConfig
{
  public static readonly Dictionary<int, string> IdToWinDict = new Dictionary<int, string>()
  {
    {
      1,
      nameof (WaitingWindow)
    },
    {
      2,
      nameof (UserAgreementWindow)
    },
    {
      3,
      nameof (TutorialWindow)
    },
    {
      4,
      nameof (TeamChooseWindow)
    },
    {
      5,
      nameof (StorageWindow)
    },
    {
      6,
      nameof (ShopWindow)
    },
    {
      7,
      nameof (RoleWindow)
    },
    {
      8,
      nameof (RewardChestWindow)
    },
    {
      9,
      nameof (PushTipWindow)
    },
    {
      10,
      nameof (PopTipWindow)
    },
    {
      11,
      nameof (PopTipNumWindow)
    },
    {
      12,
      nameof (PopInputBoxWindow)
    },
    {
      13,
      nameof (OnlyTipWindow)
    },
    {
      14,
      nameof (MarketWindow)
    },
    {
      15,
      nameof (MapWindow)
    },
    {
      16 /*0x10*/,
      nameof (MainWindow_Roam)
    },
    {
      17,
      nameof (PadWindow)
    },
    {
      18,
      nameof (MainWindow_Battle)
    },
    {
      19,
      nameof (MainSettingWindow)
    },
    {
      20,
      nameof (MailWindow)
    },
    {
      21,
      nameof (LoginWindow)
    },
    {
      22,
      nameof (LoadingWindow)
    },
    {
      23,
      nameof (LevelUpWindow)
    },
    {
      24,
      nameof (JourneyWindow)
    },
    {
      25,
      nameof (ItemTipsWindow)
    },
    {
      26,
      nameof (GameBattleWindow)
    },
    {
      27,
      nameof (GameBattle_ToWaveWindow)
    },
    {
      28,
      nameof (GameBattle_ToHomeWindow)
    },
    {
      29,
      nameof (GameBattle_BagWindow)
    },
    {
      30,
      nameof (GameBattle_RelicShopWindow)
    },
    {
      31 /*0x1F*/,
      nameof (GameBattle_QuestRewardWindow)
    },
    {
      32 /*0x20*/,
      nameof (GameBattle_ToMapWindow)
    },
    {
      33,
      nameof (GameBattle_ToMapNoobWindow)
    },
    {
      34,
      nameof (FriendWindow)
    },
    {
      35,
      nameof (CustomButtonWindow)
    },
    {
      36,
      nameof (CraftWindow)
    },
    {
      37,
      nameof (DailyCheckWindow)
    },
    {
      38,
      nameof (ChatWindow)
    },
    {
      39,
      nameof (CalculateWindow)
    },
    {
      40,
      nameof (Calculate_RedemptionWindow)
    },
    {
      41,
      nameof (AwardItemWindow)
    },
    {
      42,
      nameof (QuestNavigationWindow)
    },
    {
      43,
      nameof (MRExamWindow)
    },
    {
      44,
      nameof (PersonalCardWindow)
    },
    {
      45,
      nameof (SocialCardWindow)
    },
    {
      46,
      nameof (RenameWindow)
    },
    {
      47,
      nameof (ModWindow)
    },
    {
      48 /*0x30*/,
      nameof (EquipChangeWindow)
    },
    {
      49,
      nameof (CraftItemShowWindow)
    },
    {
      50,
      nameof (ModUpgradeWindow)
    },
    {
      51,
      nameof (ItemShowWindow)
    },
    {
      52,
      nameof (ContractWindow)
    },
    {
      53,
      nameof (QuestStartTipWindow)
    },
    {
      54,
      nameof (IngamePuzzleWindow)
    },
    {
      55,
      nameof (MechaWindow)
    },
    {
      56,
      nameof (ServantWindow)
    },
    {
      57,
      nameof (LevelWindow)
    },
    {
      58,
      nameof (AchievementWindow)
    },
    {
      59,
      nameof (ModPolarWindow)
    },
    {
      60,
      nameof (MRProgressWindow)
    },
    {
      61,
      nameof (IDVerifyWindow)
    },
    {
      62,
      nameof (ShopItemWindow)
    },
    {
      63 /*0x3F*/,
      nameof (WellingWindow)
    },
    {
      64 /*0x40*/,
      nameof (TrainingSetupWindow)
    },
    {
      65,
      nameof (PlotWindow)
    },
    {
      66,
      nameof (MarketItemWindow)
    },
    {
      67,
      nameof (BattlePassWindow)
    },
    {
      68,
      nameof (SpecialTeamChooseWindow)
    },
    {
      69,
      nameof (TowerWindow)
    },
    {
      70,
      nameof (TowerPurchaseWindow)
    },
    {
      71,
      nameof (WildOfferWindow)
    },
    {
      72,
      nameof (SystemWindow)
    },
    {
      73,
      nameof (SlotMachineRewardWindow)
    },
    {
      74,
      nameof (PetWindow)
    },
    {
      75,
      nameof (ShoppingTipsWindow)
    },
    {
      76,
      nameof (GameBattle_ToPdaNoobWindow)
    },
    {
      77,
      nameof (QTEPlayWindow)
    },
    {
      78,
      nameof (ProfileWindow)
    },
    {
      79,
      nameof (FakeGachaWindow)
    },
    {
      80 /*0x50*/,
      nameof (AttributeDescribeWindow)
    },
    {
      81,
      nameof (OptonChooseWindow)
    },
    {
      82,
      nameof (ComicWindow)
    },
    {
      83,
      nameof (WallaceWindow)
    },
    {
      84,
      nameof (ReputationBoardsWindow)
    },
    {
      85,
      nameof (ReputationWindow)
    },
    {
      86,
      nameof (Tutorial_CustomButtonWindow)
    },
    {
      87,
      nameof (Tutorial_PlayerLevelWindow)
    },
    {
      88,
      nameof (Tutorial_OptionChooseWindow)
    },
    {
      89,
      nameof (WindowPrefabShtDraft)
    },
    {
      90,
      nameof (RoadSWindow)
    },
    {
      91,
      nameof (VoidWeeklyWindow)
    },
    {
      92,
      nameof (ReactorWindow)
    },
    {
      93,
      nameof (EventWindow)
    },
    {
      94,
      nameof (CollectionWindow)
    },
    {
      95,
      nameof (PayWindow)
    },
    {
      96 /*0x60*/,
      nameof (HandBookWindow)
    },
    {
      97,
      nameof (SoftTutorialWindow)
    },
    {
      98,
      nameof (TargetPracticeWindow)
    },
    {
      99,
      nameof (WheelWindow)
    },
    {
      100,
      nameof (WheelSettingWindow)
    },
    {
      101,
      nameof (CutscenePlayWindow)
    },
    {
      102,
      nameof (MediaPlayWindow)
    },
    {
      103,
      nameof (MediaLoadingWindow)
    },
    {
      104,
      nameof (MRWindow)
    },
    {
      105,
      nameof (TimelineWindow)
    },
    {
      106,
      nameof (BoardWindow)
    },
    {
      107,
      nameof (SkillDetailWindow)
    },
    {
      108,
      nameof (BattleCacheTipWindow)
    },
    {
      109,
      nameof (Tutorial_GuideTipWindow)
    },
    {
      110,
      nameof (PetEggWindow)
    },
    {
      111,
      nameof (GuildNoneWindow)
    },
    {
      112 /*0x70*/,
      nameof (GuildCreateWindow)
    },
    {
      113,
      nameof (GuildInfoWindow)
    },
    {
      114,
      nameof (GuildInWindow)
    },
    {
      115,
      nameof (GuildSearchWindow)
    },
    {
      116,
      nameof (GuildSingleSearchWindow)
    },
    {
      117,
      nameof (BagWindow)
    },
    {
      118,
      nameof (GuildHeadWindow)
    },
    {
      119,
      nameof (MaxMapWindow)
    },
    {
      120,
      nameof (CommonInputWindow)
    },
    {
      121,
      nameof (WeaponRackWindow)
    },
    {
      122,
      nameof (GuildDonateWindow)
    },
    {
      123,
      nameof (GuildStorageWindow)
    },
    {
      124,
      nameof (DisplayWindow)
    },
    {
      125,
      nameof (TradeWindow)
    },
    {
      126,
      nameof (PurchaseWindow)
    },
    {
      (int) sbyte.MaxValue,
      nameof (GuildRepairWindow)
    },
    {
      128 /*0x80*/,
      nameof (EventBoardWindow)
    },
    {
      129,
      nameof (SupportGroupWindow)
    },
    {
      130,
      nameof (CraftVideoWindow)
    },
    {
      131,
      nameof (GameBattle_TargetPracticeWindow)
    },
    {
      132,
      nameof (InviteFriendWindow)
    },
    {
      133,
      nameof (ConfirmPopWindow)
    },
    {
      134,
      nameof (NoobQuestStageWindow)
    },
    {
      135,
      nameof (ActivityRewardWindow)
    },
    {
      136,
      nameof (PlayerCardWindow)
    },
    {
      137,
      nameof (NumberInputWindow)
    },
    {
      138,
      nameof (EnemyWindow)
    },
    {
      139,
      nameof (ItemCollectionWindow)
    },
    {
      140,
      nameof (ArchiveStoryWindow)
    },
    {
      141,
      nameof (SnakeNewYearWindow)
    },
    {
      142,
      nameof (GuildUpgradeWindow)
    },
    {
      143,
      nameof (RuleTipsWindow)
    },
    {
      144 /*0x90*/,
      nameof (ShareWindow)
    },
    {
      145,
      nameof (CheatExamListWindow)
    },
    {
      146,
      nameof (ExamCalculateWindow)
    },
    {
      147,
      nameof (ModUpgrade_UpgradeWindow)
    },
    {
      148,
      nameof (ModUpgrade_UnveilWindow)
    },
    {
      149,
      nameof (ModUpgrade_RerollWindow)
    },
    {
      150,
      nameof (ModTryWindow)
    },
    {
      151,
      nameof (BattleDropWindow)
    },
    {
      152,
      nameof (ItemPurchaseWindow)
    },
    {
      153,
      nameof (ModBiddingWindow)
    },
    {
      154,
      nameof (ModBiddingPopWindow)
    },
    {
      155,
      nameof (ItemPurchasePopWindow)
    },
    {
      156,
      nameof (DisplayItemPopWindow)
    },
    {
      157,
      nameof (DisplayModPopWindow)
    },
    {
      158,
      nameof (PayExchangeWindow)
    },
    {
      159,
      nameof (RivenShopInWindow)
    },
    {
      160 /*0xA0*/,
      nameof (RivenShopOutWindow)
    },
    {
      161,
      nameof (WheelBuildWindow)
    },
    {
      162,
      nameof (PayDiscountWindow)
    },
    {
      163,
      nameof (RoleVividWindow)
    },
    {
      164,
      nameof (BoostWindow)
    },
    {
      165,
      nameof (MonthPassWindow)
    },
    {
      166,
      nameof (MonthPassGetWindow)
    },
    {
      167,
      nameof (PayPopWindow)
    },
    {
      168,
      nameof (GiftKeyWindow)
    },
    {
      169,
      nameof (SlotMachine_OptionalTicketAwardWindow)
    },
    {
      170,
      nameof (AierShopWindow)
    },
    {
      171,
      nameof (TradeFilterWindow)
    },
    {
      172,
      nameof (EventDungeonRewardWindow)
    },
    {
      173,
      nameof (TradeExchangeFilterWindow)
    },
    {
      174,
      nameof (ShowActionWindow)
    },
    {
      175,
      nameof (RolePosterWindow)
    },
    {
      176 /*0xB0*/,
      nameof (WeaponVividWindow)
    },
    {
      177,
      nameof (JulieShopWindow)
    },
    {
      178,
      nameof (JulieMissionWindow)
    },
    {
      179,
      nameof (TradeStuffFilterWindow)
    },
    {
      180,
      nameof (BroadcastWindow)
    },
    {
      181,
      nameof (EventShopWindow)
    },
    {
      182,
      nameof (ModFilterWindow)
    },
    {
      183,
      nameof (TheDeadBountyWindow)
    },
    {
      184,
      nameof (TheDeadMissionWindow)
    },
    {
      185,
      nameof (TheDeadLandMarkWindow)
    },
    {
      186,
      nameof (QuickChangeWindow)
    },
    {
      187,
      nameof (MapBountyWindow)
    },
    {
      188,
      nameof (MachineRecordWindow)
    },
    {
      189,
      nameof (FrameExteriorWindow)
    },
    {
      190,
      nameof (BP_BuyRankWindow)
    },
    {
      191,
      nameof (BP_AdvanceSaleWindow)
    },
    {
      192 /*0xC0*/,
      nameof (FrameActionWindow)
    },
    {
      193,
      nameof (DecorateBaseChooseWindow)
    },
    {
      194,
      nameof (NewPolicyCheckWindow)
    },
    {
      195,
      nameof (DecorateBaseBagWindow)
    },
    {
      196,
      nameof (BlackMarketWindow)
    },
    {
      197,
      nameof (AccusationWindow)
    },
    {
      198,
      nameof (BattlePassAnimWindow)
    },
    {
      199,
      nameof (PopBlockTipWindow)
    },
    {
      200,
      nameof (EventMissionWindow)
    },
    {
      201,
      nameof (ProductionListWindow)
    },
    {
      202,
      nameof (ProductionRoomWindow)
    },
    {
      203,
      nameof (ProductionControlWindow)
    },
    {
      204,
      nameof (BattlePassVideoWindow)
    },
    {
      205,
      nameof (ResearchMainWindow)
    },
    {
      206,
      nameof (ResearchStorageWindow)
    },
    {
      207,
      nameof (RoleResearchWindow)
    },
    {
      208 /*0xD0*/,
      nameof (ConfirmRefiningWindow)
    },
    {
      209,
      nameof (SkillLevelUpWindow)
    },
    {
      210,
      nameof (AccessoryUnlockTipWindow)
    },
    {
      211,
      nameof (LevelUpDownWindow)
    },
    {
      212,
      nameof (CustomInGameInfoWindow)
    },
    {
      213,
      nameof (QuestTipWindow)
    },
    {
      214,
      nameof (LevelUpTipWindow)
    },
    {
      215,
      nameof (RankUpTipWindow)
    },
    {
      216,
      nameof (AchieveCompleteTipWindow)
    },
    {
      217,
      nameof (FuelMaxTipWindow)
    },
    {
      218,
      nameof (StepCompleteTipWindow)
    },
    {
      219,
      nameof (TechTreeWindow)
    },
    {
      220,
      nameof (PopWaringWindow)
    },
    {
      221,
      nameof (WeaponResearchWindow)
    },
    {
      222,
      nameof (ResearchConfirmWindow)
    },
    {
      223,
      nameof (QuestionWindow)
    },
    {
      224 /*0xE0*/,
      nameof (TowerLevelWindow)
    },
    {
      225,
      nameof (ShareModSetWindow)
    },
    {
      226,
      nameof (ShareFrameExteriorSetWindow)
    },
    {
      227,
      nameof (AfkTowerArrangementWindow)
    },
    {
      228,
      nameof (AfkTowerWindow)
    },
    {
      229,
      nameof (PopInputWindow)
    },
    {
      230,
      nameof (ModSelectSummerWindow)
    },
    {
      231,
      nameof (GuildResearchWindow)
    },
    {
      232,
      nameof (ResearchFilterWindow)
    },
    {
      233,
      nameof (QuestionShowWindow)
    },
    {
      234,
      nameof (TeamMemberSelectWindow)
    },
    {
      235,
      nameof (PetMainWindow)
    },
    {
      236,
      nameof (PetHatchWindow)
    },
    {
      237,
      nameof (PetCraftWindow)
    },
    {
      238,
      nameof (GuildBuildWindow)
    },
    {
      239,
      nameof (GuildResearchDonateWindow)
    },
    {
      240 /*0xF0*/,
      nameof (ModExchangeWindow)
    },
    {
      241,
      nameof (ModExchangeFilterWindow)
    },
    {
      242,
      nameof (GuildFurBuildWindow)
    },
    {
      243,
      nameof (ReturnEventWindow)
    },
    {
      244,
      nameof (DungeonLevelWindow)
    },
    {
      245,
      nameof (ServerLogWindow)
    },
    {
      246,
      nameof (ReturnRewardWindow)
    },
    {
      247,
      nameof (ShopPackageWindow)
    },
    {
      248,
      nameof (InvitedPlayerWindow)
    },
    {
      249,
      nameof (ShareShoppingTipsWindow)
    },
    {
      250,
      nameof (TimelineMaskWindow)
    },
    {
      251,
      nameof (ConfirmRefiningModWindow)
    },
    {
      252,
      nameof (PetInputNameWindow)
    },
    {
      253,
      nameof (RefiningModSelectNumWindow)
    },
    {
      254,
      nameof (AdvertiseWindow)
    },
    {
      (int) byte.MaxValue,
      nameof (DecorateSwitchWindow)
    },
    {
      256 /*0x0100*/,
      nameof (AlchemyWindow)
    },
    {
      257,
      nameof (HorseYearBountyWindow)
    },
    {
      258,
      nameof (HorseYearCampWindow)
    },
    {
      259,
      nameof (HorseYearCampRankWindow)
    },
    {
      260,
      nameof (OrderSubmissionCheckWindow)
    },
    {
      261,
      nameof (OrderSubmissionWindow)
    },
    {
      262,
      nameof (OrderSubmissionShopWindow)
    },
    {
      263,
      nameof (ConfirmOrderSubmissionWindow)
    },
    {
      264,
      nameof (PetShowNameWindow)
    },
    {
      265,
      nameof (TeamSupportSelectWindow)
    },
    {
      266,
      nameof (PopConfirmWindow)
    },
    {
      267,
      nameof (ShopItemQuickSelectWindow)
    },
    {
      268,
      nameof (DisplayPetPopWindow)
    },
    {
      269,
      nameof (PetBiddingWindow)
    },
    {
      270,
      nameof (PetBiddingPopWindow)
    },
    {
      271,
      nameof (BrandInfoWindow)
    },
    {
      272,
      nameof (JourneyMapWindow)
    },
    {
      273,
      nameof (AccessoryShopWindow)
    },
    {
      274,
      nameof (StorageTipsWindow)
    }
  };
  private static readonly Dictionary<int, WindowPreloadType> IdToPreloadType = new Dictionary<int, WindowPreloadType>()
  {
    {
      6,
      WindowPreloadType.All
    },
    {
      7,
      WindowPreloadType.All
    },
    {
      47,
      WindowPreloadType.All
    }
  };
  public static readonly Dictionary<int, bool> ExistPCDict = new Dictionary<int, bool>()
  {
    {
      1,
      false
    },
    {
      2,
      false
    },
    {
      3,
      false
    },
    {
      4,
      false
    },
    {
      5,
      true
    },
    {
      6,
      true
    },
    {
      7,
      true
    },
    {
      8,
      true
    },
    {
      9,
      false
    },
    {
      10,
      false
    },
    {
      11,
      false
    },
    {
      12,
      false
    },
    {
      13,
      false
    },
    {
      14,
      false
    },
    {
      15,
      false
    },
    {
      16 /*0x10*/,
      true
    },
    {
      17,
      true
    },
    {
      18,
      false
    },
    {
      19,
      true
    },
    {
      20,
      false
    },
    {
      21,
      true
    },
    {
      22,
      false
    },
    {
      23,
      true
    },
    {
      24,
      false
    },
    {
      25,
      true
    },
    {
      26,
      false
    },
    {
      27,
      false
    },
    {
      28,
      false
    },
    {
      29,
      false
    },
    {
      30,
      false
    },
    {
      31 /*0x1F*/,
      false
    },
    {
      32 /*0x20*/,
      false
    },
    {
      33,
      false
    },
    {
      34,
      true
    },
    {
      35,
      false
    },
    {
      36,
      true
    },
    {
      37,
      false
    },
    {
      38,
      true
    },
    {
      39,
      true
    },
    {
      40,
      false
    },
    {
      41,
      false
    },
    {
      42,
      true
    },
    {
      43,
      false
    },
    {
      44,
      false
    },
    {
      45,
      false
    },
    {
      46,
      false
    },
    {
      47,
      true
    },
    {
      48 /*0x30*/,
      false
    },
    {
      49,
      false
    },
    {
      50,
      true
    },
    {
      51,
      false
    },
    {
      52,
      false
    },
    {
      53,
      true
    },
    {
      54,
      false
    },
    {
      55,
      false
    },
    {
      56,
      false
    },
    {
      57,
      true
    },
    {
      58,
      false
    },
    {
      59,
      false
    },
    {
      60,
      false
    },
    {
      61,
      false
    },
    {
      62,
      false
    },
    {
      63 /*0x3F*/,
      false
    },
    {
      64 /*0x40*/,
      false
    },
    {
      65,
      false
    },
    {
      66,
      false
    },
    {
      67,
      false
    },
    {
      68,
      false
    },
    {
      69,
      false
    },
    {
      70,
      false
    },
    {
      71,
      false
    },
    {
      72,
      false
    },
    {
      73,
      true
    },
    {
      74,
      false
    },
    {
      75,
      false
    },
    {
      76,
      false
    },
    {
      77,
      false
    },
    {
      78,
      true
    },
    {
      79,
      false
    },
    {
      80 /*0x50*/,
      false
    },
    {
      81,
      false
    },
    {
      82,
      false
    },
    {
      83,
      false
    },
    {
      84,
      false
    },
    {
      85,
      false
    },
    {
      86,
      false
    },
    {
      87,
      false
    },
    {
      88,
      false
    },
    {
      89,
      false
    },
    {
      90,
      false
    },
    {
      91,
      false
    },
    {
      92,
      false
    },
    {
      93,
      false
    },
    {
      94,
      false
    },
    {
      95,
      false
    },
    {
      96 /*0x60*/,
      true
    },
    {
      97,
      false
    },
    {
      98,
      true
    },
    {
      99,
      false
    },
    {
      100,
      false
    },
    {
      101,
      false
    },
    {
      102,
      false
    },
    {
      103,
      false
    },
    {
      104,
      false
    },
    {
      105,
      false
    },
    {
      106,
      false
    },
    {
      107,
      false
    },
    {
      108,
      false
    },
    {
      109,
      false
    },
    {
      110,
      false
    },
    {
      111,
      false
    },
    {
      112 /*0x70*/,
      false
    },
    {
      113,
      false
    },
    {
      114,
      false
    },
    {
      115,
      false
    },
    {
      116,
      false
    },
    {
      117,
      true
    },
    {
      118,
      false
    },
    {
      119,
      false
    },
    {
      120,
      false
    },
    {
      121,
      false
    },
    {
      122,
      false
    },
    {
      123,
      false
    },
    {
      124,
      false
    },
    {
      125,
      false
    },
    {
      126,
      false
    },
    {
      (int) sbyte.MaxValue,
      false
    },
    {
      128 /*0x80*/,
      false
    },
    {
      129,
      true
    },
    {
      130,
      false
    },
    {
      131,
      false
    },
    {
      132,
      false
    },
    {
      133,
      false
    },
    {
      134,
      false
    },
    {
      135,
      false
    },
    {
      136,
      false
    },
    {
      137,
      false
    },
    {
      138,
      false
    },
    {
      139,
      false
    },
    {
      140,
      false
    },
    {
      141,
      false
    },
    {
      142,
      false
    },
    {
      143,
      false
    },
    {
      144 /*0x90*/,
      false
    },
    {
      145,
      false
    },
    {
      146,
      false
    },
    {
      147,
      true
    },
    {
      148,
      true
    },
    {
      149,
      true
    },
    {
      150,
      false
    },
    {
      151,
      false
    },
    {
      152,
      false
    },
    {
      153,
      false
    },
    {
      154,
      false
    },
    {
      155,
      false
    },
    {
      156,
      false
    },
    {
      157,
      false
    },
    {
      158,
      false
    },
    {
      159,
      false
    },
    {
      160 /*0xA0*/,
      false
    },
    {
      161,
      false
    },
    {
      162,
      false
    },
    {
      163,
      false
    },
    {
      164,
      false
    },
    {
      165,
      false
    },
    {
      166,
      false
    },
    {
      167,
      false
    },
    {
      168,
      false
    },
    {
      169,
      false
    },
    {
      170,
      false
    },
    {
      171,
      false
    },
    {
      172,
      false
    },
    {
      173,
      false
    },
    {
      174,
      false
    },
    {
      175,
      false
    },
    {
      176 /*0xB0*/,
      false
    },
    {
      177,
      false
    },
    {
      178,
      false
    },
    {
      179,
      false
    },
    {
      180,
      false
    },
    {
      181,
      false
    },
    {
      182,
      true
    },
    {
      183,
      false
    },
    {
      184,
      false
    },
    {
      185,
      false
    },
    {
      186,
      false
    },
    {
      187,
      false
    },
    {
      188,
      false
    },
    {
      189,
      true
    },
    {
      190,
      false
    },
    {
      191,
      false
    },
    {
      192 /*0xC0*/,
      true
    },
    {
      193,
      false
    },
    {
      194,
      false
    },
    {
      195,
      true
    },
    {
      196,
      false
    },
    {
      197,
      false
    },
    {
      198,
      false
    },
    {
      199,
      false
    },
    {
      200,
      false
    },
    {
      201,
      false
    },
    {
      202,
      false
    },
    {
      203,
      false
    },
    {
      204,
      false
    },
    {
      205,
      false
    },
    {
      206,
      false
    },
    {
      207,
      false
    },
    {
      208 /*0xD0*/,
      false
    },
    {
      209,
      false
    },
    {
      210,
      false
    },
    {
      211,
      false
    },
    {
      212,
      false
    },
    {
      213,
      false
    },
    {
      214,
      false
    },
    {
      215,
      false
    },
    {
      216,
      false
    },
    {
      217,
      false
    },
    {
      218,
      false
    },
    {
      219,
      false
    },
    {
      220,
      false
    },
    {
      221,
      false
    },
    {
      222,
      false
    },
    {
      223,
      false
    },
    {
      224 /*0xE0*/,
      false
    },
    {
      225,
      false
    },
    {
      226,
      false
    },
    {
      227,
      false
    },
    {
      228,
      false
    },
    {
      229,
      false
    },
    {
      230,
      false
    },
    {
      231,
      false
    },
    {
      232,
      false
    },
    {
      233,
      false
    },
    {
      234,
      false
    },
    {
      235,
      false
    },
    {
      236,
      false
    },
    {
      237,
      false
    },
    {
      238,
      false
    },
    {
      239,
      false
    },
    {
      240 /*0xF0*/,
      false
    },
    {
      241,
      false
    },
    {
      242,
      false
    },
    {
      243,
      false
    },
    {
      244,
      true
    },
    {
      245,
      false
    },
    {
      246,
      false
    },
    {
      247,
      false
    },
    {
      248,
      false
    },
    {
      249,
      false
    },
    {
      250,
      false
    },
    {
      251,
      false
    },
    {
      252,
      false
    },
    {
      253,
      false
    },
    {
      254,
      false
    },
    {
      (int) byte.MaxValue,
      false
    },
    {
      256 /*0x0100*/,
      false
    },
    {
      257,
      false
    },
    {
      258,
      false
    },
    {
      259,
      false
    },
    {
      260,
      false
    },
    {
      261,
      false
    },
    {
      262,
      false
    },
    {
      263,
      false
    },
    {
      264,
      false
    },
    {
      265,
      false
    },
    {
      266,
      false
    },
    {
      267,
      false
    },
    {
      268,
      false
    },
    {
      269,
      false
    },
    {
      270,
      false
    },
    {
      271,
      false
    },
    {
      272,
      false
    },
    {
      273,
      true
    },
    {
      274,
      false
    }
  };
  public static readonly Dictionary<int, WindowPreloadStageType> IdToPreloadStageType = new Dictionary<int, WindowPreloadStageType>()
  {
    {
      6,
      WindowPreloadStageType.NotInGrid
    },
    {
      7,
      WindowPreloadStageType.NotInGrid
    },
    {
      47,
      WindowPreloadStageType.NotInGrid
    }
  };
  public static readonly int WaitingWindow = 1;
  public static readonly int UserAgreementWindow = 2;
  public static readonly int TutorialWindow = 3;
  public static readonly int TeamChooseWindow = 4;
  public static readonly int StorageWindow = 5;
  public static readonly int ShopWindow = 6;
  public static readonly int RoleWindow = 7;
  public static readonly int RewardChestWindow = 8;
  public static readonly int PushTipWindow = 9;
  public static readonly int PopTipWindow = 10;
  public static readonly int PopTipNumWindow = 11;
  public static readonly int PopInputBoxWindow = 12;
  public static readonly int OnlyTipWindow = 13;
  public static readonly int MarketWindow = 14;
  public static readonly int MapWindow = 15;
  public static readonly int MainWindow_Roam = 16 /*0x10*/;
  public static readonly int PadWindow = 17;
  public static readonly int MainWindow_Battle = 18;
  public static readonly int MainSettingWindow = 19;
  public static readonly int MailWindow = 20;
  public static readonly int LoginWindow = 21;
  public static readonly int LoadingWindow = 22;
  public static readonly int LevelUpWindow = 23;
  public static readonly int JourneyWindow = 24;
  public static readonly int ItemTipsWindow = 25;
  public static readonly int GameBattleWindow = 26;
  public static readonly int GameBattle_ToWaveWindow = 27;
  public static readonly int GameBattle_ToHomeWindow = 28;
  public static readonly int GameBattle_BagWindow = 29;
  public static readonly int GameBattle_RelicShopWindow = 30;
  public static readonly int GameBattle_QuestRewardWindow = 31 /*0x1F*/;
  public static readonly int GameBattle_ToMapWindow = 32 /*0x20*/;
  public static readonly int GameBattle_ToMapNoobWindow = 33;
  public static readonly int FriendWindow = 34;
  public static readonly int CustomButtonWindow = 35;
  public static readonly int CraftWindow = 36;
  public static readonly int DailyCheckWindow = 37;
  public static readonly int ChatWindow = 38;
  public static readonly int CalculateWindow = 39;
  public static readonly int Calculate_RedemptionWindow = 40;
  public static readonly int AwardItemWindow = 41;
  public static readonly int QuestNavigationWindow = 42;
  public static readonly int MRExamWindow = 43;
  public static readonly int PersonalCardWindow = 44;
  public static readonly int SocialCardWindow = 45;
  public static readonly int RenameWindow = 46;
  public static readonly int ModWindow = 47;
  public static readonly int EquipChangeWindow = 48 /*0x30*/;
  public static readonly int CraftItemShowWindow = 49;
  public static readonly int ModUpgradeWindow = 50;
  public static readonly int ItemShowWindow = 51;
  public static readonly int ContractWindow = 52;
  public static readonly int QuestStartTipWindow = 53;
  public static readonly int IngamePuzzleWindow = 54;
  public static readonly int MechaWindow = 55;
  public static readonly int ServantWindow = 56;
  public static readonly int LevelWindow = 57;
  public static readonly int AchievementWindow = 58;
  public static readonly int ModPolarWindow = 59;
  public static readonly int MRProgressWindow = 60;
  public static readonly int IDVerifyWindow = 61;
  public static readonly int ShopItemWindow = 62;
  public static readonly int WellingWindow = 63 /*0x3F*/;
  public static readonly int TrainingSetupWindow = 64 /*0x40*/;
  public static readonly int PlotWindow = 65;
  public static readonly int MarketItemWindow = 66;
  public static readonly int BattlePassWindow = 67;
  public static readonly int SpecialTeamChooseWindow = 68;
  public static readonly int TowerWindow = 69;
  public static readonly int TowerPurchaseWindow = 70;
  public static readonly int WildOfferWindow = 71;
  public static readonly int SystemWindow = 72;
  public static readonly int SlotMachineRewardWindow = 73;
  public static readonly int PetWindow = 74;
  public static readonly int ShoppingTipsWindow = 75;
  public static readonly int GameBattle_ToPdaNoobWindow = 76;
  public static readonly int QTEPlayWindow = 77;
  public static readonly int ProfileWindow = 78;
  public static readonly int FakeGachaWindow = 79;
  public static readonly int AttributeDescribeWindow = 80 /*0x50*/;
  public static readonly int OptonChooseWindow = 81;
  public static readonly int ComicWindow = 82;
  public static readonly int WallaceWindow = 83;
  public static readonly int ReputationBoardsWindow = 84;
  public static readonly int ReputationWindow = 85;
  public static readonly int Tutorial_CustomButtonWindow = 86;
  public static readonly int Tutorial_PlayerLevelWindow = 87;
  public static readonly int Tutorial_OptionChooseWindow = 88;
  public static readonly int WindowPrefabShtDraft = 89;
  public static readonly int RoadSWindow = 90;
  public static readonly int VoidWeeklyWindow = 91;
  public static readonly int ReactorWindow = 92;
  public static readonly int EventWindow = 93;
  public static readonly int CollectionWindow = 94;
  public static readonly int PayWindow = 95;
  public static readonly int HandBookWindow = 96 /*0x60*/;
  public static readonly int SoftTutorialWindow = 97;
  public static readonly int TargetPracticeWindow = 98;
  public static readonly int WheelWindow = 99;
  public static readonly int WheelSettingWindow = 100;
  public static readonly int CutscenePlayWindow = 101;
  public static readonly int MediaPlayWindow = 102;
  public static readonly int MediaLoadingWindow = 103;
  public static readonly int MRWindow = 104;
  public static readonly int TimelineWindow = 105;
  public static readonly int BoardWindow = 106;
  public static readonly int SkillDetailWindow = 107;
  public static readonly int BattleCacheTipWindow = 108;
  public static readonly int Tutorial_GuideTipWindow = 109;
  public static readonly int PetEggWindow = 110;
  public static readonly int GuildNoneWindow = 111;
  public static readonly int GuildCreateWindow = 112 /*0x70*/;
  public static readonly int GuildInfoWindow = 113;
  public static readonly int GuildInWindow = 114;
  public static readonly int GuildSearchWindow = 115;
  public static readonly int GuildSingleSearchWindow = 116;
  public static readonly int BagWindow = 117;
  public static readonly int GuildHeadWindow = 118;
  public static readonly int MaxMapWindow = 119;
  public static readonly int CommonInputWindow = 120;
  public static readonly int WeaponRackWindow = 121;
  public static readonly int GuildDonateWindow = 122;
  public static readonly int GuildStorageWindow = 123;
  public static readonly int DisplayWindow = 124;
  public static readonly int TradeWindow = 125;
  public static readonly int PurchaseWindow = 126;
  public static readonly int GuildRepairWindow = (int) sbyte.MaxValue;
  public static readonly int EventBoardWindow = 128 /*0x80*/;
  public static readonly int SupportGroupWindow = 129;
  public static readonly int CraftVideoWindow = 130;
  public static readonly int GameBattle_TargetPracticeWindow = 131;
  public static readonly int InviteFriendWindow = 132;
  public static readonly int ConfirmPopWindow = 133;
  public static readonly int NoobQuestStageWindow = 134;
  public static readonly int ActivityRewardWindow = 135;
  public static readonly int PlayerCardWindow = 136;
  public static readonly int NumberInputWindow = 137;
  public static readonly int EnemyWindow = 138;
  public static readonly int ItemCollectionWindow = 139;
  public static readonly int ArchiveStoryWindow = 140;
  public static readonly int SnakeNewYearWindow = 141;
  public static readonly int GuildUpgradeWindow = 142;
  public static readonly int RuleTipsWindow = 143;
  public static readonly int ShareWindow = 144 /*0x90*/;
  public static readonly int CheatExamListWindow = 145;
  public static readonly int ExamCalculateWindow = 146;
  public static readonly int ModUpgrade_UpgradeWindow = 147;
  public static readonly int ModUpgrade_UnveilWindow = 148;
  public static readonly int ModUpgrade_RerollWindow = 149;
  public static readonly int ModTryWindow = 150;
  public static readonly int BattleDropWindow = 151;
  public static readonly int ItemPurchaseWindow = 152;
  public static readonly int ModBiddingWindow = 153;
  public static readonly int ModBiddingPopWindow = 154;
  public static readonly int ItemPurchasePopWindow = 155;
  public static readonly int DisplayItemPopWindow = 156;
  public static readonly int DisplayModPopWindow = 157;
  public static readonly int PayExchangeWindow = 158;
  public static readonly int RivenShopInWindow = 159;
  public static readonly int RivenShopOutWindow = 160 /*0xA0*/;
  public static readonly int WheelBuildWindow = 161;
  public static readonly int PayDiscountWindow = 162;
  public static readonly int RoleVividWindow = 163;
  public static readonly int BoostWindow = 164;
  public static readonly int MonthPassWindow = 165;
  public static readonly int MonthPassGetWindow = 166;
  public static readonly int PayPopWindow = 167;
  public static readonly int GiftKeyWindow = 168;
  public static readonly int SlotMachine_OptionalTicketAwardWindow = 169;
  public static readonly int AierShopWindow = 170;
  public static readonly int TradeFilterWindow = 171;
  public static readonly int EventDungeonRewardWindow = 172;
  public static readonly int TradeExchangeFilterWindow = 173;
  public static readonly int ShowActionWindow = 174;
  public static readonly int RolePosterWindow = 175;
  public static readonly int WeaponVividWindow = 176 /*0xB0*/;
  public static readonly int JulieShopWindow = 177;
  public static readonly int JulieMissionWindow = 178;
  public static readonly int TradeStuffFilterWindow = 179;
  public static readonly int BroadcastWindow = 180;
  public static readonly int EventShopWindow = 181;
  public static readonly int ModFilterWindow = 182;
  public static readonly int TheDeadBountyWindow = 183;
  public static readonly int TheDeadMissionWindow = 184;
  public static readonly int TheDeadLandMarkWindow = 185;
  public static readonly int QuickChangeWindow = 186;
  public static readonly int MapBountyWindow = 187;
  public static readonly int MachineRecordWindow = 188;
  public static readonly int FrameExteriorWindow = 189;
  public static readonly int BP_BuyRankWindow = 190;
  public static readonly int BP_AdvanceSaleWindow = 191;
  public static readonly int FrameActionWindow = 192 /*0xC0*/;
  public static readonly int DecorateBaseChooseWindow = 193;
  public static readonly int NewPolicyCheckWindow = 194;
  public static readonly int DecorateBaseBagWindow = 195;
  public static readonly int BlackMarketWindow = 196;
  public static readonly int AccusationWindow = 197;
  public static readonly int BattlePassAnimWindow = 198;
  public static readonly int PopBlockTipWindow = 199;
  public static readonly int EventMissionWindow = 200;
  public static readonly int ProductionListWindow = 201;
  public static readonly int ProductionRoomWindow = 202;
  public static readonly int ProductionControlWindow = 203;
  public static readonly int BattlePassVideoWindow = 204;
  public static readonly int ResearchMainWindow = 205;
  public static readonly int ResearchStorageWindow = 206;
  public static readonly int RoleResearchWindow = 207;
  public static readonly int ConfirmRefiningWindow = 208 /*0xD0*/;
  public static readonly int SkillLevelUpWindow = 209;
  public static readonly int AccessoryUnlockTipWindow = 210;
  public static readonly int LevelUpDownWindow = 211;
  public static readonly int CustomInGameInfoWindow = 212;
  public static readonly int QuestTipWindow = 213;
  public static readonly int LevelUpTipWindow = 214;
  public static readonly int RankUpTipWindow = 215;
  public static readonly int AchieveCompleteTipWindow = 216;
  public static readonly int FuelMaxTipWindow = 217;
  public static readonly int StepCompleteTipWindow = 218;
  public static readonly int TechTreeWindow = 219;
  public static readonly int PopWaringWindow = 220;
  public static readonly int WeaponResearchWindow = 221;
  public static readonly int ResearchConfirmWindow = 222;
  public static readonly int QuestionWindow = 223;
  public static readonly int TowerLevelWindow = 224 /*0xE0*/;
  public static readonly int ShareModSetWindow = 225;
  public static readonly int ShareFrameExteriorSetWindow = 226;
  public static readonly int AfkTowerArrangementWindow = 227;
  public static readonly int AfkTowerWindow = 228;
  public static readonly int PopInputWindow = 229;
  public static readonly int ModSelectSummerWindow = 230;
  public static readonly int GuildResearchWindow = 231;
  public static readonly int ResearchFilterWindow = 232;
  public static readonly int QuestionShowWindow = 233;
  public static readonly int TeamMemberSelectWindow = 234;
  public static readonly int PetMainWindow = 235;
  public static readonly int PetHatchWindow = 236;
  public static readonly int PetCraftWindow = 237;
  public static readonly int GuildBuildWindow = 238;
  public static readonly int GuildResearchDonateWindow = 239;
  public static readonly int ModExchangeWindow = 240 /*0xF0*/;
  public static readonly int ModExchangeFilterWindow = 241;
  public static readonly int GuildFurBuildWindow = 242;
  public static readonly int ReturnEventWindow = 243;
  public static readonly int DungeonLevelWindow = 244;
  public static readonly int ServerLogWindow = 245;
  public static readonly int ReturnRewardWindow = 246;
  public static readonly int ShopPackageWindow = 247;
  public static readonly int InvitedPlayerWindow = 248;
  public static readonly int ShareShoppingTipsWindow = 249;
  public static readonly int TimelineMaskWindow = 250;
  public static readonly int ConfirmRefiningModWindow = 251;
  public static readonly int PetInputNameWindow = 252;
  public static readonly int RefiningModSelectNumWindow = 253;
  public static readonly int AdvertiseWindow = 254;
  public static readonly int DecorateSwitchWindow = (int) byte.MaxValue;
  public static readonly int AlchemyWindow = 256 /*0x0100*/;
  public static readonly int HorseYearBountyWindow = 257;
  public static readonly int HorseYearCampWindow = 258;
  public static readonly int HorseYearCampRankWindow = 259;
  public static readonly int OrderSubmissionCheckWindow = 260;
  public static readonly int OrderSubmissionWindow = 261;
  public static readonly int OrderSubmissionShopWindow = 262;
  public static readonly int ConfirmOrderSubmissionWindow = 263;
  public static readonly int PetShowNameWindow = 264;
  public static readonly int TeamSupportSelectWindow = 265;
  public static readonly int PopConfirmWindow = 266;
  public static readonly int ShopItemQuickSelectWindow = 267;
  public static readonly int DisplayPetPopWindow = 268;
  public static readonly int PetBiddingWindow = 269;
  public static readonly int PetBiddingPopWindow = 270;
  public static readonly int BrandInfoWindow = 271;
  public static readonly int JourneyMapWindow = 272;
  public static readonly int AccessoryShopWindow = 273;
  public static readonly int StorageTipsWindow = 274;

  public static bool GetWindowNameByID(int id, out string winName)
  {
    return LuaWindowConfig.IdToWinDict.TryGetValue(id, out winName);
  }

  public static bool ExistPcConfig(int windID)
  {
    return CollectionExtensions.GetValueOrDefault<int, bool>((IReadOnlyDictionary<int, bool>) LuaWindowConfig.ExistPCDict, windID, false);
  }

  public static WindowPreloadType GetPreloadTypeByID(int id)
  {
    WindowPreloadType windowPreloadType;
    return LuaWindowConfig.IdToPreloadType.TryGetValue(id, out windowPreloadType) ? windowPreloadType : WindowPreloadType.None;
  }

  public static WindowPreloadStageType GetPreloadStageTypeByID(int id)
  {
    WindowPreloadStageType preloadStageType;
    return LuaWindowConfig.IdToPreloadStageType.TryGetValue(id, out preloadStageType) ? preloadStageType : WindowPreloadStageType.None;
  }

  public static bool GetWindowIDByName(string winName, out int winID)
  {
    winID = 0;
    foreach (KeyValuePair<int, string> keyValuePair in LuaWindowConfig.IdToWinDict)
    {
      if (keyValuePair.Value == winName)
      {
        winID = keyValuePair.Key;
        return true;
      }
    }
    LogManager.LogError("Dont Find Window Name=" + winName);
    return false;
  }
}

// Decompiled with JetBrains decompiler
// Type: TPSData.ScheduleRunMode
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using XLua;

#nullable disable
namespace TPSData;

[LuaCallCSharp(GenFlag.No)]
public enum ScheduleRunMode
{
  Null,
  Chapter,
  ChapterHighTiems,
  QuestDataReset,
  RefreshItemShop,
  RefreshQuotaShop,
  DiscountShop,
  EventShop,
  MonthlyCheck,
  JointSpecialNode,
  RandomSpecialNode,
  RefreshLevelValidity,
  RefreshCycleQuest,
  ClearQuestTag,
  RandomVoidFissure,
  RefreshContract,
  ClearContractReward,
  ReplaceSpcialNode,
  ClearWellingPoint,
  BattlePass,
  BPWeeklyQuest,
  ClearBPNormalQuestExp,
  Contract,
  WorldPool,
  RandomSpecialLevel,
  RandomQuestPool,
  RefreshQuestPool,
  NewYear,
  NewYearShop,
  RivenShop,
  ItemLoopCounter,
  WeeklyBoost,
  PrimeTheme,
  CheckInActivity,
  MarketOpen,
  MarketOrderCancel,
  MultiStageActivity,
  JulieShop,
  AuctionOpen,
  RandomLimitedSpecialLevel,
  ShopDiscount,
  ShopAvaliableLimit,
  RewardLevel,
  BlackMarket,
  NightmareLevel,
  SortieLevel,
  ArbitrationLevel,
  InvitePlayerActivity,
  InfiniteActivity,
  InfiniteActivityShop,
  OrderSubmissionShop,
  RGLTeamRefresh,
  MaxCount,
}

// Decompiled with JetBrains decompiler
// Type: TPSData.ScheduleType
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using XLua;

#nullable disable
namespace TPSData;

[LuaCallCSharp(GenFlag.No)]
public enum ScheduleType
{
  Null,
  MonthlyCheck,
  Quest,
  Shop,
  SpecialLevelPool,
  QuestPool,
  ClearData,
  Welling,
  BattlePass,
  Gamble,
  ItemPool,
  QuestShow,
  SpecialLevel,
  Event,
  RivenShop,
  WeeklyBoost,
  PrimeTheme,
  CheckInActivity,
  MarketOpen,
  MarketOrderCancel,
  AuctionOpen,
  ShopDiscount,
  ShopAvaliableLimit,
  RGLTeamRefresh,
  MaxCount,
}

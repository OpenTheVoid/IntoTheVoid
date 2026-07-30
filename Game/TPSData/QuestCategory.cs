// Decompiled with JetBrains decompiler
// Type: TPSData.QuestCategory
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using XLua;

#nullable disable
namespace TPSData;

[LuaCallCSharp(GenFlag.No)]
public enum QuestCategory
{
  Null,
  Daily,
  Weekly,
  DailyActivity,
  WeeklyActivity,
  Adventure,
  AdventureActivity,
  Main,
  Side,
  Guide,
  Season,
  Cycle,
  CharStory,
  Contract,
  SpecialSide,
  BPWeekly,
  BPNormal,
  BPFreeChallenge,
  BPAdvancedChallenge,
  ContractUltra,
  AReputation,
  BReputation,
  CReputation,
  ParadoxZone,
  MaxCount,
}

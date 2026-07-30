// Decompiled with JetBrains decompiler
// Type: TPSData.NodeType
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using XLua;

#nullable disable
namespace TPSData;

[LuaCallCSharp(GenFlag.No)]
public enum NodeType
{
  Null,
  Normal,
  Story,
  Special,
  JointSpecial,
  RandomSpecial,
  UniSpecial,
  Exam,
  OnlyStory,
  OnlyQuest,
  OnlyNormal,
  OnlyFunGus,
  Contract,
  Junction,
  Town,
  ExtraQuest,
  SideStory,
  SpecialSideStory,
  AngelStrike,
  ParadoxZone,
  TagLinked,
  OnlineLevel_Team,
  OverrideStrike,
  RewardLevel,
  SortieLevel,
  NightmareLevel,
  ArbitrationLevel,
  AFKTowerDefence,
  MaxCount,
}

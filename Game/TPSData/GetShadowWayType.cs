// Decompiled with JetBrains decompiler
// Type: TPSData.GetShadowWayType
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using XLua;

#nullable disable
namespace TPSData;

[LuaCallCSharp(GenFlag.No)]
public enum GetShadowWayType
{
  Null,
  PDABtn,
  Roads_Rank,
  Roads_Rank_Btn,
  Roads_BreakQuest,
  Roads_BreakQuest_Btn,
  GetStageInfo,
  GetJunctionInfo,
  ScrollViewFirstElement,
  ResearchSysItemLink_BtnOn,
  ResearchSysItemLink_BtnOff,
  GetTechRRTabItem,
  GetTechTreeNodeItem,
  GetTechGuideCostItem,
  GetTreeTabGuideItem,
  GetLoopItem_ShadowWay,
  GetNode_ShadowWay,
  GetAuraSlot_ShadowWay,
  MaxCount,
}

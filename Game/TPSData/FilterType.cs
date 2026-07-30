// Decompiled with JetBrains decompiler
// Type: TPSData.FilterType
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using XLua;

#nullable disable
namespace TPSData;

[LuaCallCSharp(GenFlag.No)]
public enum FilterType
{
  Null,
  Filter_WeaponType,
  Filter_Rare,
  Filter_MaxRank,
  Filter_Owned,
  Filter_PolarityType,
  Filter_Character,
  Filter_ItemCategory,
  Filter_SupportGroup,
  Filter_CurrentChest,
  Filter_ChestFilter,
  Filter_ModCategory,
  MaxCount,
}

// Decompiled with JetBrains decompiler
// Type: TPSData.SystemAttributeFixType
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using XLua;

#nullable disable
namespace TPSData;

[LuaCallCSharp(GenFlag.No)]
public enum SystemAttributeFixType
{
  Null,
  ChargeWeaponElementFlagDmgFix,
  ChargeDmgRangeFix,
  ChargeCritFix,
  ChargeCritMultFix,
  ChargeTriggerRateFix,
  RangeWeaponElementFlagDmgFix,
  RangeDmgRangeFix,
  RangeCritFix,
  RangeCritMultFix,
  RangeTriggerRateFix,
  MaxCount,
}

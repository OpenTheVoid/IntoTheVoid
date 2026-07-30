// Decompiled with JetBrains decompiler
// Type: TPSData.SkillCost
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using XLua;

#nullable disable
namespace TPSData;

[LuaCallCSharp(GenFlag.No)]
public enum SkillCost
{
  Null,
  None,
  Hp,
  Energy,
  Gold,
  EnergyTELMT0,
  EnergyTELMT1,
  EnergyTELMT2,
  EnergyTELMT3,
  EnergyTELMT4,
  EnergyTELMT5,
  EnergyTELMT6,
  CustomEnergy,
  Ammo,
  Stamina,
  Fuel,
  MaxCount,
}

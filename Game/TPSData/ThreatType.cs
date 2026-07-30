// Decompiled with JetBrains decompiler
// Type: TPSData.ThreatType
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using XLua;

#nullable disable
namespace TPSData;

[LuaCallCSharp(GenFlag.No)]
public enum ThreatType
{
  Null,
  Enemy1,
  CharacterBuild1,
  Allied1,
  CharacterBuild2,
  Allied2,
  Allied3,
  Confusion1,
  TowerDefNormal,
  TowerDefIce,
  TowerDefPoison,
  TianLC,
  AimBuff13149367,
  Global1,
  AimBuff13149389,
  AimBuff13149390,
  Allied4,
  Taunted1,
  Erosion1,
  AimAlliedBuild1,
  ZCTestThreat,
  AfkTower,
  Pet1,
  MaxCount,
}

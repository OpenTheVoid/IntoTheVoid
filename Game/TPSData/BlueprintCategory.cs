// Decompiled with JetBrains decompiler
// Type: TPSData.BlueprintCategory
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using XLua;

#nullable disable
namespace TPSData;

[LuaCallCSharp(GenFlag.No)]
public enum BlueprintCategory
{
  Null,
  WeaponBlueprint,
  FrameBlueprint,
  MechaBlueprint,
  ServantBlueprint,
  OtherBlueprint,
  TowerBlueprint,
  AccessoryBlueprint,
  WeaponPartBlueprint,
  FurnitureBlueprint,
  MaxCount,
}

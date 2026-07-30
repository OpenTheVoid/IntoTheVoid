// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Attributes.FriendCampUnitType
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using XLua;

#nullable disable
namespace TPS.RunTime.Attributes;

[LuaCallCSharp(GenFlag.No)]
public enum FriendCampUnitType
{
  Null,
  NormalCharacter,
  TempCharacter,
  TestCharacter,
  SystemPreviewCharacter,
  MechaCharacter,
  TempMechaCharacter,
  TestMechaCharacter,
  Allied,
  TestAllied,
  Tower,
  SharedTower,
  NetworkedPlayer,
  SharedCharacter,
  Pet,
}

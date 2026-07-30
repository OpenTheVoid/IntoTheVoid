// Decompiled with JetBrains decompiler
// Type: TPSData.nRoomFlag
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using XLua;

#nullable disable
namespace TPSData;

[Flags]
[LuaCallCSharp(GenFlag.No)]
public enum nRoomFlag
{
  Null = 0,
  Start = 1,
  Fight = 2,
  Peace = 4,
  BossRecovery = 8,
  Treasure = 16, // 0x00000010
  BossFight = 32, // 0x00000020
  Shop = 64, // 0x00000040
  EliteFight = 128, // 0x00000080
}

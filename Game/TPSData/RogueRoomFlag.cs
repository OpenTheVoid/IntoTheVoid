// Decompiled with JetBrains decompiler
// Type: TPSData.RogueRoomFlag
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using XLua;

#nullable disable
namespace TPSData;

[Flags]
[LuaCallCSharp(GenFlag.No)]
public enum RogueRoomFlag
{
  Null = 0,
  Start = 1,
  End = 2,
  Fight = 4,
  Fight_Main = 8,
  Peace = 16, // 0x00000010
  Peace_Main = 32, // 0x00000020
  Peace_Side = 64, // 0x00000040
}

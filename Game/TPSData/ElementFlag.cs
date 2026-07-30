// Decompiled with JetBrains decompiler
// Type: TPSData.ElementFlag
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using XLua;

#nullable disable
namespace TPSData;

[Flags]
[LuaCallCSharp(GenFlag.No)]
public enum ElementFlag
{
  Null = 0,
  ELMT0 = 1,
  ELMT1 = 2,
  ELMT2 = 4,
  ELMT3 = 8,
  ELMT4 = 16, // 0x00000010
  ELMT5 = 32, // 0x00000020
  ELMT6 = 64, // 0x00000040
  ELMT7 = 128, // 0x00000080
  ELMT8 = 256, // 0x00000100
  ELMT9 = 512, // 0x00000200
  ELMT10 = 1024, // 0x00000400
}

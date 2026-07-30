// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.AccessoryType
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using XLua;

#nullable disable
namespace TPS.RunTime;

[LuaCallCSharp(GenFlag.No)]
[Flags]
public enum AccessoryType
{
  Tail = 1,
  Helmet = 2,
  Cloak = 4,
  Circlet = 8,
  Afterimage = 16, // 0x00000010
  Suspension = 32, // 0x00000020
  Phantom = 64, // 0x00000040
  Wing = 128, // 0x00000080
  Frame = 4096, // 0x00001000
  CommonAcc = Wing | Phantom | Suspension | Afterimage | Circlet | Cloak | Helmet | Tail, // 0x000000FF
  All = CommonAcc | Frame, // 0x000010FF
  AdvanceMat = All, // 0x000010FF
  usingCommonAcc = CommonAcc, // 0x000000FF
}

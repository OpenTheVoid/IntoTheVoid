// Decompiled with JetBrains decompiler
// Type: TPSData.InteractionInfoFlag
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using XLua;

#nullable disable
namespace TPSData;

[Flags]
[LuaCallCSharp(GenFlag.No)]
public enum InteractionInfoFlag
{
  Null = 0,
  Hp = 1,
  Name = 2,
  TargetA = 4,
  TargetB = 8,
  TargetC = 16, // 0x00000010
  TargetD = 32, // 0x00000020
  Process = 64, // 0x00000040
  LowPower = 128, // 0x00000080
}

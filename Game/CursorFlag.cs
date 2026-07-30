// Decompiled with JetBrains decompiler
// Type: CursorFlag
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using XLua;

#nullable disable
[Flags]
[LuaCallCSharp(GenFlag.No)]
public enum CursorFlag
{
  none = 0,
  System = 1,
  Video = 2,
  CutScene = 4,
  Dialogue = 8,
  SettingUI = 16, // 0x00000010
  Keycode = 32, // 0x00000020
  CheatCommand = 64, // 0x00000040
  Cinema = 128, // 0x00000080
  Wheel = 256, // 0x00000100
  GuideMask = 512, // 0x00000200
  Chat = 1024, // 0x00000400
  QuestDetailUI = 2048, // 0x00000800
  ReviveUI = 4096, // 0x00001000
  SupportWheel = 8192, // 0x00002000
}

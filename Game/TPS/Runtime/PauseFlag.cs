// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.PauseFlag
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace TPS.RunTime;

[Flags]
public enum PauseFlag
{
  none = 0,
  UI = 1,
  Dialogue = 2,
  Component = 4,
  TimeLine = 8,
  Common = 16, // 0x00000010
  Media = 32, // 0x00000020
  CutScene = 64, // 0x00000040
  Cinema = 128, // 0x00000080
  Chat = 256, // 0x00000100
}

// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.TimelineState
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace TPS.RunTime;

[Flags]
public enum TimelineState
{
  Null = 0,
  Ready = 1,
  Loading = 4,
  Loaded = 8,
  Playing = 16, // 0x00000010
  Paused = 32, // 0x00000020
  Stopped = 64, // 0x00000040
  Unloaded = 128, // 0x00000080
  Error = 256, // 0x00000100
}

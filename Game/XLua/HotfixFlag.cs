// Decompiled with JetBrains decompiler
// Type: XLua.HotfixFlag
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace XLua;

[Flags]
public enum HotfixFlag
{
  Stateless = 0,
  [Obsolete("use xlua.util.state instead!", true)] Stateful = 1,
  ValueTypeBoxing = 2,
  IgnoreProperty = 4,
  IgnoreNotPublic = 8,
  Inline = 16, // 0x00000010
  IntKey = 32, // 0x00000020
  AdaptByDelegate = 64, // 0x00000040
  IgnoreCompilerGenerated = 128, // 0x00000080
  NoBaseProxy = 256, // 0x00000100
}

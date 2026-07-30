// Decompiled with JetBrains decompiler
// Type: LOGTYPE
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
[Flags]
public enum LOGTYPE
{
  Null = 0,
  Entity = 2,
  Spawner = 4,
  Buff = 8,
  Skill = 16, // 0x00000010
  Debug = 32, // 0x00000020
  Net = 64, // 0x00000040
  Lua = 128, // 0x00000080
  Map = 256, // 0x00000100
  Formula = 512, // 0x00000200
  Animator = 1024, // 0x00000400
  AI = 2048, // 0x00000800
  Level = 4096, // 0x00001000
  Move = 8192, // 0x00002000
  LevelDrop = 16384, // 0x00004000
}

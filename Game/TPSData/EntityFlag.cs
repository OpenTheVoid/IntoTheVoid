// Decompiled with JetBrains decompiler
// Type: TPSData.EntityFlag
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using XLua;

#nullable disable
namespace TPSData;

[Flags]
[LuaCallCSharp(GenFlag.No)]
public enum EntityFlag
{
  Null = 0,
  Boom = 1,
  AreaChangSheng = 2,
  Air = 4,
  EnemyProject = 8,
  Altar = 16, // 0x00000010
  Treasure = 32, // 0x00000020
  Beacon = 64, // 0x00000040
  MoQiang = 128, // 0x00000080
  Anti10030 = 256, // 0x00000100
  CollectionBase = 512, // 0x00000200
  PlayerProjectiles = 1024, // 0x00000400
  Anti10027 = 2048, // 0x00000800
  Anti40014 = 4096, // 0x00001000
  BOSSProject = 8192, // 0x00002000
  DeadWater = 16384, // 0x00004000
  PlayerEntity = 32768, // 0x00008000
  wanlongmeiREntity = 65536, // 0x00010000
  Anti00056 = 131072, // 0x00020000
  Surroundball = 262144, // 0x00040000
  IceThorn = 524288, // 0x00080000
  NoRoomDelete = 1048576, // 0x00100000
  Tower = 2097152, // 0x00200000
  Anti30131 = 4194304, // 0x00400000
  Anti50003 = 8388608, // 0x00800000
  Trap = 16777216, // 0x01000000
  Barrier = 33554432, // 0x02000000
  Anti00259 = 67108864, // 0x04000000
  ELMT3Field = 134217728, // 0x08000000
  Anti00190 = 268435456, // 0x10000000
  Halo = 536870912, // 0x20000000
  Anti00118 = 1073741824, // 0x40000000
}

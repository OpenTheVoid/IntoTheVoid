// Decompiled with JetBrains decompiler
// Type: TPSData.BuffFlag
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using XLua;

#nullable disable
namespace TPSData;

[Flags]
[LuaCallCSharp(GenFlag.No)]
public enum BuffFlag
{
  Null = 0,
  StrongControl = 1,
  WeakControl = 2,
  Burn = 4,
  Poison = 8,
  Shock = 16, // 0x00000010
  InCar = 32, // 0x00000020
  HitResist = 64, // 0x00000040
  Ffocus = 128, // 0x00000080
  Stun = 256, // 0x00000100
  Root = 512, // 0x00000200
  Silence = 1024, // 0x00000400
  Invincible = 2048, // 0x00000800
  Invisible = 4096, // 0x00001000
  UnArm = 8192, // 0x00002000
  RelicDmg = 16384, // 0x00004000
  Relic = 32768, // 0x00008000
  DontBeAdsorption = 65536, // 0x00010000
  DontBeBeatBack = 131072, // 0x00020000
  EnemyShield = 262144, // 0x00040000
  Resurgence = 524288, // 0x00080000
  Frozen = 1048576, // 0x00100000
  InfiniteStamina = 2097152, // 0x00200000
  DontAutoFire = 4194304, // 0x00400000
  Glide = 8388608, // 0x00800000
  InfiniteBullet = 16777216, // 0x01000000
  LockedUp = 33554432, // 0x02000000
  SynchronousMove = 67108864, // 0x04000000
  SynchronousRot = 134217728, // 0x08000000
  EnergyBall = 268435456, // 0x10000000
  ImmuneFalt = 536870912, // 0x20000000
  BlockAccuracy = 1073741824, // 0x40000000
  InfiniteEnergy = -32, // 0xFFFFFFE0
  InfiniteFuel = -33, // 0xFFFFFFDF
  InfiniteCD = -34, // 0xFFFFFFDE
  Confusion = -35, // 0xFFFFFFDD
  CutElem = -36, // 0xFFFFFFDC
  IceElem = -37, // 0xFFFFFFDB
  ElcElem = -38, // 0xFFFFFFDA
  FireElem = -39, // 0xFFFFFFD9
  ToxinElem = -40, // 0xFFFFFFD8
  GasElem = -41, // 0xFFFFFFD7
  RadiElem = -42, // 0xFFFFFFD6
  PoisonElem = -43, // 0xFFFFFFD5
  MagneticElem = -44, // 0xFFFFFFD4
  EtherElem = -45, // 0xFFFFFFD3
  VirusElem = -46, // 0xFFFFFFD2
  IgnoreFuelAddition = -47, // 0xFFFFFFD1
  ExecuteShow = -48, // 0xFFFFFFD0
  BlockInputCamera = -49, // 0xFFFFFFCF
  HideHPBar = -50, // 0xFFFFFFCE
  Execute = -51, // 0xFFFFFFCD
  Taunted = -52, // 0xFFFFFFCC
  SkillSilence = -53, // 0xFFFFFFCB
  TransformationState = -54, // 0xFFFFFFCA
  Environment = -55, // 0xFFFFFFC9
  NoAutoFire = -56, // 0xFFFFFFC8
  LockWeakPoint = -57, // 0xFFFFFFC7
  SkillA4CD0 = -58, // 0xFFFFFFC6
  Skill_Henshin = -59, // 0xFFFFFFC5
  PauseShdRec = -60, // 0xFFFFFFC4
}

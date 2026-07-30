// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.DamageFlag
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace TPS.RunTime;

[Flags]
public enum DamageFlag
{
  Null = 0,
  Critical = 1,
  Seckill = 2,
  FixedDmg = 4,
  PenetrateShield = 8,
  DontTriggerOnHit = 16, // 0x00000010
  PlayDecalAudio = 32, // 0x00000020
  DontPlayHitAudio = 64, // 0x00000040
  DontPlayWeaknessEffects = 128, // 0x00000080
  DontShowGloss = 256, // 0x00000100
  InFocusState = 512, // 0x00000200
  NoSource = 1024, // 0x00000400
  WeaponCharge = 2048, // 0x00000800
  WeaponRange = 4096, // 0x00001000
  CanMaxDamage = 8192, // 0x00002000
}

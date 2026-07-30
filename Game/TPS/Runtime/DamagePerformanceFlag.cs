// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.DamagePerformanceFlag
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace TPS.RunTime;

[Flags]
public enum DamagePerformanceFlag
{
  Null = 0,
  BeHitEffect = 1,
  Decal = 2,
  WeaknessEffect = 4,
  EnvHitEffect = 8,
  EnvHitDecal = 16, // 0x00000010
  DontMergeText = 32, // 0x00000020
}

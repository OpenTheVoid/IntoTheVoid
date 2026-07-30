// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EffectFlag
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace TPS.RunTime;

[Flags]
public enum EffectFlag
{
  None = 0,
  DelayDestroyIsFollow = 1,
  FollowTeam = 2,
  ChildFollow = 4,
  FollowRotation = 8,
  NeedRotationOffset = 16, // 0x00000010
  IndependentLife = 32, // 0x00000020
  IgnoreGlobalTimeScale = 64, // 0x00000040
  DistanceCheck = 128, // 0x00000080
  VisibleWithCreator = 256, // 0x00000100
  ForceFollow = 512, // 0x00000200
  Independent = 1024, // 0x00000400
  FollowScale = 2048, // 0x00000800
  FollowCreatorScale = 4096, // 0x00001000
}

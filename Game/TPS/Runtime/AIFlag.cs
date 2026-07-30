// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.AIFlag
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace TPS.RunTime;

[Flags]
public enum AIFlag
{
  None = 0,
  Elite = 1,
  Alpha = 2,
  BeHit = 4,
  BeAim = 8,
  CanFly = 16, // 0x00000010
  GroundOffset = 32, // 0x00000020
}

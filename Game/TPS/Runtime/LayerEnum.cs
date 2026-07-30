// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.LayerEnum
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace TPS.RunTime;

[Flags]
public enum LayerEnum
{
  None = 0,
  MovingPlatform = 1,
  Character = 2,
  SubCharacter = 4,
  Enemy = 8,
  Wall = 16, // 0x00000010
  InteractiveObject = 32, // 0x00000020
  Visual = 64, // 0x00000040
  Bullet = 128, // 0x00000080
  BeUnitObstacle = 256, // 0x00000100
  BulletObstacle = 512, // 0x00000200
  FlyGround = 1024, // 0x00000400
  AirWall = 2048, // 0x00000800
}

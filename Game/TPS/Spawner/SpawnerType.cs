// Decompiled with JetBrains decompiler
// Type: TPS.Spawner.SpawnerType
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace TPS.Spawner;

[Flags]
public enum SpawnerType
{
  Null = 0,
  EnemySpawner = 1,
  EntitySpawner = 2,
  InterSpawner = 4,
  OtherSpawner = InterSpawner, // 0x00000004
  ValidSpawner = OtherSpawner | EntitySpawner | EnemySpawner, // 0x00000007
}

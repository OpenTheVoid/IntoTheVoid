// Decompiled with JetBrains decompiler
// Type: TPS.Spawner.SpawnerState
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace TPS.Spawner;

[Flags]
public enum SpawnerState
{
  Readly = 1,
  Spawning = 2,
  ResumeSpawn = 4,
  Pause = 8,
  End = 16, // 0x00000010
  AllSpawning = ResumeSpawn | Spawning, // 0x00000006
  NotSpawning = End | Pause, // 0x00000018
}

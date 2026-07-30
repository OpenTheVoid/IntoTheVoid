// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.GameState
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace TPS.RunTime.Battle;

[Flags]
public enum GameState
{
  Null = 0,
  GameReady = 1,
  GameFight = 2,
  GamePause = 4,
  GamePass = 8,
  GameBreak = 16, // 0x00000010
  GameDefeat = 32, // 0x00000020
  GameEnd = 64, // 0x00000040
  CutPlay = 128, // 0x00000080
  GameNetReconnect = 256, // 0x00000100
  GameCalculate = 512, // 0x00000200
  EndlessWaveContinue = 1024, // 0x00000400
  CutPlayEnd = 8192, // 0x00002000
  GameVictoryCameraMove = 16384, // 0x00004000
  FightEnd = GameVictoryCameraMove | GameEnd | GameDefeat | GamePass, // 0x00004068
  FightFail = GameEnd | GameDefeat, // 0x00000060
  JustOnceState = FightFail | GamePass, // 0x00000068
}

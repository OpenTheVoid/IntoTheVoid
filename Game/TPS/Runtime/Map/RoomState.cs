// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Map.RoomState
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace TPS.RunTime.Map;

[Flags]
public enum RoomState
{
  Null = 0,
  ReadlyFight = 1,
  Fighting = 2,
  FightingPause = 4,
  FightEnd = 8,
  Peace = FightEnd | FightingPause | ReadlyFight, // 0x0000000D
}

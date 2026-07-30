// Decompiled with JetBrains decompiler
// Type: TPSData.TargetFlag
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using XLua;

#nullable disable
namespace TPSData;

[Flags]
[LuaCallCSharp(GenFlag.No)]
public enum TargetFlag
{
  Null = 0,
  Player = 1,
  Drone = 2,
  Team = 4,
  Owner = 8,
}

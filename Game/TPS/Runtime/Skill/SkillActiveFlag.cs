// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Skill.SkillActiveFlag
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace TPS.RunTime.Skill;

[Flags]
public enum SkillActiveFlag
{
  NUll = 0,
  UI = 1,
  TimeLine = 2,
  Dialogue = 4,
  Cinema = 8,
  BattleChangeRoom = 16, // 0x00000010
}

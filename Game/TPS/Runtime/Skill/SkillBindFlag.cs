// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Skill.SkillBindFlag
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace TPS.RunTime.Skill;

[Flags]
public enum SkillBindFlag
{
  None = 0,
  BindBtn = 1,
  BtnActive = 2,
  AddAttr = 4,
  WaitBtnUp = 8,
  MechaBtn = 16, // 0x00000010
  ButtonUp = 32, // 0x00000020
}

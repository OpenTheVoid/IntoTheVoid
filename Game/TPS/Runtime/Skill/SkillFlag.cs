// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Skill.SkillFlag
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace TPS.RunTime.Skill;

[Flags]
public enum SkillFlag
{
  NUll = 0,
  AutoFire = 1,
  BlockSkill = 2,
  SkillCDOneSecond = 4,
  SkillNoConsume = 8,
  SkillBlockAimAssist = 16, // 0x00000010
  SkillResetLockPosition = 32, // 0x00000020
  SkillBlockInputMove = 64, // 0x00000040
  SkillBlockInputRotate = 128, // 0x00000080
  SkillBlockInputCamera = 256, // 0x00000100
  SkillResetLockCameraRotate = 512, // 0x00000200
  SkillResetCameraRotateRatio = 1024, // 0x00000400
  SkillSetFootIK = 2048, // 0x00000800
  SkillBlockJump = 4096, // 0x00001000
  SkillBlockFootStepAudio = 8192, // 0x00002000
  IgnoreBlockSkill = 16384, // 0x00004000
  IgnoreInput = 32768, // 0x00008000
  Max = SkillBlockAimAssist, // 0x00000010
}

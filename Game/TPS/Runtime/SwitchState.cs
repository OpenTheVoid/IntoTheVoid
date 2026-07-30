// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SwitchState
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.RunTime;

public enum SwitchState : ushort
{
  Normal = 0,
  Idle = 10, // 0x000A
  Run = 20, // 0x0014
  Aim = 30, // 0x001E
  Combat = 40, // 0x0028
  Fly = 50, // 0x0032
  Focus = 60, // 0x003C
  FocusMove = 61, // 0x003D
  NoOtherSkillIdle = 70, // 0x0046
  NoOtherSkill = 71, // 0x0047
  WithFire = 72, // 0x0048
  Combat2 = 80, // 0x0050
}

// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SkillControlTriggerType
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace TPS.RunTime;

[Flags]
public enum SkillControlTriggerType
{
  None = 0,
  ButtonDownEvent = 1,
  ButtonUpEvent = 2,
  ButtonDownState = 4,
  ButtonUpState = 8,
  Interval = 16, // 0x00000010
  DoublePress = 32, // 0x00000020
  RealButtonUpState = 64, // 0x00000040
  RealButtonDownState = 128, // 0x00000080
}

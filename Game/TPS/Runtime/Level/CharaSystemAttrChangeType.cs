// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Level.CharaSystemAttrChangeType
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace TPS.RunTime.Level;

[Flags]
public enum CharaSystemAttrChangeType
{
  Null = 0,
  ModChange = 1,
  WeaponChange = 2,
  SkillChange = 4,
  All = SkillChange | WeaponChange | ModChange, // 0x00000007
  UnitFlag = SkillChange | WeaponChange, // 0x00000006
}

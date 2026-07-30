// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.TargetType
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace TPS.RunTime.Battle;

[Serializable]
public enum TargetType : byte
{
  当前攻击目标 = 0,
  当前攻击我的目标 = 1,
  施法者 = 4,
  当前上场角色 = 5,
  Drone = 7,
  当前Entity自身 = 8,
  当前Buff目标 = 9,
  获取当前玩家攻击目标 = 10, // 0x0A
  获取实体攻击目标 = 11, // 0x0B
  TeamUnit = 12, // 0x0C
  无目标 = 13, // 0x0D
  机甲单位 = 14, // 0x0E
  替补角色 = 15, // 0x0F
  全部角色 = 16, // 0x10
  目标创造者 = 17, // 0x11
  当前场下角色 = 18, // 0x12
  实体Entity创建者 = 19, // 0x13
  宠物 = 20, // 0x14
}

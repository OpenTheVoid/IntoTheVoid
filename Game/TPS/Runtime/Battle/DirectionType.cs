// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.DirectionType
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.RunTime.Battle;

public enum DirectionType : byte
{
  玩家准星朝向 = 0,
  玩家身体朝向 = 1,
  玩家面部朝向 = 2,
  Entity正前方 = 3,
  玩家朝攻击目标方向 = 4,
  Entity正右方 = 5,
  施法者朝攻击目标方向 = 7,
  摇杆输入方向 = 8,
  施法者正前方 = 9,
  玩家准星朝向在水平面的投影 = 10, // 0x0A
  施法者正后方 = 11, // 0x0B
  指向准心点 = 12, // 0x0C
  实体朝向玩家在水平面的投影 = 13, // 0x0D
  施法者朝实体方向 = 14, // 0x0E
  施法者朝实体方向在水平面的投影 = 15, // 0x0F
  实体朝施法者方向 = 16, // 0x10
  实体朝施法者方向在水平面的投影 = 17, // 0x11
  摇杆输入方向无输入则是当前单位朝向 = 18, // 0x12
  动态目标 = 19, // 0x13
}

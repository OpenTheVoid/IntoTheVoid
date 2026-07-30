// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EffectRotationType
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.RunTime;

public enum EffectRotationType
{
  玩家准星朝向 = 0,
  玩家当前身体朝向 = 1,
  玩家朝攻击目标方向 = 4,
  固定朝上 = 5,
  实体方向 = 6,
  固定零 = 7,
  施法者当前身体朝向 = 8,
  施法者朝向玩家方向 = 9,
  当前挂点方向 = 10, // 0x0000000A
}

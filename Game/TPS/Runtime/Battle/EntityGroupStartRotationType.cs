// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.EntityGroupStartRotationType
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.RunTime.Battle;

public enum EntityGroupStartRotationType : byte
{
  玩家准星朝向 = 0,
  施法者当前身体朝向 = 1,
  投射物自身方向 = 2,
  施法者朝攻击目标方向 = 4,
  固定朝上 = 5,
  自定义World方向 = 6,
  固定零 = 7,
  自定义旋转 = 8,
  当前挂点方向 = 9,
}

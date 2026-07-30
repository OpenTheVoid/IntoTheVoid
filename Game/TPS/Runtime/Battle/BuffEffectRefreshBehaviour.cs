// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.BuffEffectRefreshBehaviour
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.RunTime.Battle;

public enum BuffEffectRefreshBehaviour : byte
{
  不删除旧的特效_And_创建新的特效,
  不删除旧的特效_And_将旧的特效延长,
  全局_不删除旧的特效_And_将旧的特效重新播放,
  全局_不删除旧的特效_And_只刷新特效属性,
}

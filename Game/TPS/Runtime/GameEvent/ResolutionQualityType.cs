// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.ResolutionQualityType
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPSLuaFramework.GameSettingAttribute;

#nullable disable
namespace TPS.RunTime.GameEvent;

public enum ResolutionQualityType
{
  [UILabelText("低")] Low,
  [UILabelText("中等")] Middle,
  [UILabelText("高")] High,
  [UILabelText("极高(移动端不要选)")] Highest,
  [UILabelText("超级高")] UltraHigh,
  [UILabelText("无敌高")] InvincibleHigh,
  [UILabelText("超级无敌高")] UltraInvincibleHigh,
}

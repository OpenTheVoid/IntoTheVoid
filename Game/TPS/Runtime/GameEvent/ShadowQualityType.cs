// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.ShadowQualityType
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPSLuaFramework.GameSettingAttribute;

#nullable disable
namespace TPS.RunTime.GameEvent;

public enum ShadowQualityType
{
  [UILabelText("关闭")] Low,
  [UILabelText("低")] Middle,
  [UILabelText("中等")] High,
  [UIShowIf(UIShowIfAttribute.Platform.PC), UILabelText("高")] VeryHigh,
}

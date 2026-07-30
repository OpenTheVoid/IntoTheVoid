// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GraphicsQualityType
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPSLuaFramework.GameSettingAttribute;

#nullable disable
namespace TPS.RunTime.GameEvent;

public enum GraphicsQualityType
{
  Lowes,
  [UILabelText("低")] Low,
  [UILabelText("中等")] Middle,
  [UILabelText("高")] High,
  [UIShowIf(UIShowIfAttribute.Platform.PC), UILabelText("极致")] Highest,
}

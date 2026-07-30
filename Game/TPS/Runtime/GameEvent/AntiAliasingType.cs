// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.AntiAliasingType
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPSLuaFramework.GameSettingAttribute;

#nullable disable
namespace TPS.RunTime.GameEvent;

public enum AntiAliasingType
{
  [UILabelText("Fxaa", "Smaa")] Fxaa,
  [UILabelText("Taa")] Taa,
  [UIShowIf(UIShowIfAttribute.Platform.PC), UILabelText("Msaa2X")] Msaa2X,
  [UIShowIf(UIShowIfAttribute.Platform.PC), UILabelText("Msaa4X")] Msaa4X,
  [UIShowIf(UIShowIfAttribute.Platform.PC), UILabelText("Msaa8X")] Msaa8X,
  [UILabelText("关闭")] None,
}

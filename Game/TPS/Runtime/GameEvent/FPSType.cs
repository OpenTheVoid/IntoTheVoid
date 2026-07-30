// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.FPSType
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPSLuaFramework.GameSettingAttribute;

#nullable disable
namespace TPS.RunTime.GameEvent;

public enum FPSType
{
  [UILabelText("30")] Low,
  [UILabelText("45")] Middle,
  [UIShowIf(UIShowIfAttribute.DevicePerformanceComparer.GE, DevicePerformanceLevel.Mid), UILabelText("60")] High,
  [UIShowIf(UIShowIfAttribute.DevicePerformanceComparer.GE, DevicePerformanceLevel.Mid), UILabelText("90")] Highest,
  [UIShowIf(UIShowIfAttribute.DevicePerformanceComparer.GE, DevicePerformanceLevel.Mid), UIShowIf(UIShowIfAttribute.Platform.PC), UILabelText("120")] Level4,
  [UIShowIf(UIShowIfAttribute.DevicePerformanceComparer.GE, DevicePerformanceLevel.Mid), UIShowIf(UIShowIfAttribute.Platform.PC), UILabelText("不限制")] Level5,
}

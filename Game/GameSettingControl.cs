// Decompiled with JetBrains decompiler
// Type: GameSettingControl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime.GameEvent;
using TPSLuaFramework.GameSettingAttribute;
using UnityEngine;
using XLua;

#nullable disable
[LuaCallCSharp(GenFlag.No)]
[Serializable]
public class GameSettingControl
{
  [UISettingPage("ToggleControl")]
  [UIStyle(UIStyleEnum.Choice)]
  [UIShowIf(UIShowIfAttribute.Platform.Mobile)]
  [UIBoxGroup("按键设置")]
  [UILabelText("摇杆设置")]
  public JoystickType JoystickType;
  [UISettingPage("ToggleSensitivity")]
  [UIBoxGroup("全局灵敏度")]
  [UITipsBtn(43193600)]
  [UIStyle(UIStyleEnum.Choice)]
  [UILabelText("全局灵敏度")]
  public GlobalSensitiveType GlobalSensitivity;
  [UISettingPage("ToggleSensitivity")]
  [UIBoxGroup("全局灵敏度")]
  [UITipsBtn(43193601)]
  [UIStyle(UIStyleEnum.Slider)]
  [UILabelText("垂直灵敏度缩放")]
  [Range(1f, 300f)]
  public int VerticalSensitiveScale;
  [UISettingPage("ToggleSensitivity")]
  [UIBoxGroup("镜头灵敏度")]
  [UIStyle(UIStyleEnum.Slider)]
  [UILabelText("不开镜时")]
  [Range(1f, 100f)]
  public int CameraSensitive;
  [UISettingPage("ToggleSensitivity")]
  [UIBoxGroup("镜头灵敏度")]
  [UIStyle(UIStyleEnum.Slider)]
  [UILabelText("开镜时")]
  [Range(1f, 100f)]
  public int CameraSensitiveFocus;
  [UISettingPage("ToggleSensitivity")]
  [UIBoxGroup("镜头灵敏度")]
  [UIStyle(UIStyleEnum.Slider)]
  [UILabelText("2.5倍镜")]
  [Range(1f, 100f)]
  public int CameraSensitiveSniperFocus2half;
  [UISettingPage("ToggleSensitivity")]
  [UIBoxGroup("镜头灵敏度")]
  [UIStyle(UIStyleEnum.Slider)]
  [UILabelText("3倍镜")]
  [Range(1f, 100f)]
  public int CameraSensitiveSniperFocus3;
  [UISettingPage("ToggleSensitivity")]
  [UIBoxGroup("镜头灵敏度")]
  [UIStyle(UIStyleEnum.Slider)]
  [UILabelText("4倍镜")]
  [Range(1f, 100f)]
  public int CameraSensitiveSniperFocus4;
  [UISettingPage("ToggleSensitivity")]
  [UIBoxGroup("镜头灵敏度")]
  [UIStyle(UIStyleEnum.Slider)]
  [UILabelText("6倍镜")]
  [Range(1f, 100f)]
  public int CameraSensitiveSniperFocus6;
  [UISettingPage("ToggleSensitivity")]
  [UIBoxGroup("开火灵敏度")]
  [UIStyle(UIStyleEnum.Slider)]
  [UILabelText("不开镜时")]
  [Range(1f, 100f)]
  public int FireSensitive;
  [UISettingPage("ToggleSensitivity")]
  [UIBoxGroup("开火灵敏度")]
  [UIStyle(UIStyleEnum.Slider)]
  [UILabelText("开镜时")]
  [Range(1f, 100f)]
  public int FireSensitiveFocus;
  [UISettingPage("ToggleSensitivity")]
  [UIBoxGroup("开火灵敏度")]
  [UIStyle(UIStyleEnum.Slider)]
  [UILabelText("2.5倍镜")]
  [Range(1f, 100f)]
  public int SniperFireSensitiveFocus2half;
  [UISettingPage("ToggleSensitivity")]
  [UIBoxGroup("开火灵敏度")]
  [UIStyle(UIStyleEnum.Slider)]
  [UILabelText("3倍镜")]
  [Range(1f, 100f)]
  public int SniperFireSensitiveFocus3;
  [UISettingPage("ToggleSensitivity")]
  [UIBoxGroup("开火灵敏度")]
  [UIStyle(UIStyleEnum.Slider)]
  [UILabelText("4倍镜")]
  [Range(1f, 100f)]
  public int SniperFireSensitiveFocus4;
  [UISettingPage("ToggleSensitivity")]
  [UIBoxGroup("开火灵敏度")]
  [UIStyle(UIStyleEnum.Slider)]
  [UILabelText("6倍镜")]
  [Range(1f, 100f)]
  public int SniperFireSensitiveFocus6;
  [UISettingPage("ToggleControl")]
  [UIBoxGroup("转向模式")]
  [UITipsBtn(43193602)]
  [UIStyle(UIStyleEnum.Choice)]
  [UILabelText("转向加速模式")]
  public AccelerateType AccelerateType;
  [UISettingPage("ToggleControl")]
  [UIBoxGroup("转向模式")]
  [UIStyle(UIStyleEnum.Slider)]
  [UIShowIf("AccelerateType", new object[] {AccelerateType.DistanceAcc, AccelerateType.SpeedAcc})]
  [UILabelText("水平加速幅度")]
  [Range(0.0f, 100f)]
  public int HorizontalAccAmplitude;
  [UISettingPage("ToggleControl")]
  [UIBoxGroup("陀螺仪")]
  [UIStyle(UIStyleEnum.Switch)]
  [UIShowIf(UIShowIfAttribute.Platform.Mobile)]
  [UILabelText("开启陀螺仪")]
  public bool GyroOpen;
  [UISettingPage("ToggleControl")]
  [UIStyle(UIStyleEnum.Switch)]
  [UIShowIf(UIShowIfAttribute.Platform.Mobile)]
  [UIShowIf("GyroOpen", true)]
  [UILabelText("陀螺仪水平反向")]
  public bool GyroHorizontalReverse;
  [UISettingPage("ToggleControl")]
  [UIStyle(UIStyleEnum.Switch)]
  [UIShowIf(UIShowIfAttribute.Platform.Mobile)]
  [UIShowIf("GyroOpen", true)]
  [UILabelText("陀螺仪垂直反向")]
  public bool GyroVerticalReverse;
  [UISettingPage("ToggleSensitivity")]
  [UIBoxGroup("陀螺仪灵敏度")]
  [UIShowIf(UIShowIfAttribute.Platform.Mobile)]
  [UIStyle(UIStyleEnum.Slider)]
  [UILabelText("不开镜时")]
  [Range(1f, 100f)]
  public int GyroSensitive;
  [UISettingPage("ToggleSensitivity")]
  [UIBoxGroup("陀螺仪灵敏度")]
  [UIShowIf(UIShowIfAttribute.Platform.Mobile)]
  [UIStyle(UIStyleEnum.Slider)]
  [UILabelText("开镜时")]
  [Range(1f, 100f)]
  public int GyroSensitiveFocus;
  [UISettingPage("ToggleSensitivity")]
  [UIBoxGroup("陀螺仪灵敏度")]
  [UIShowIf(UIShowIfAttribute.Platform.Mobile)]
  [UIStyle(UIStyleEnum.Slider)]
  [UILabelText("2.5倍镜")]
  [Range(1f, 100f)]
  public int GyroSensitiveSniperFocus2half;
  [UISettingPage("ToggleSensitivity")]
  [UIBoxGroup("陀螺仪灵敏度")]
  [UIShowIf(UIShowIfAttribute.Platform.Mobile)]
  [UIStyle(UIStyleEnum.Slider)]
  [UILabelText("3倍镜")]
  [Range(1f, 100f)]
  public int GyroSensitiveSniperFocus3;
  [UISettingPage("ToggleSensitivity")]
  [UIBoxGroup("陀螺仪灵敏度")]
  [UIShowIf(UIShowIfAttribute.Platform.Mobile)]
  [UIStyle(UIStyleEnum.Slider)]
  [UILabelText("4倍镜")]
  [Range(1f, 100f)]
  public int GyroSensitiveSniperFocus4;
  [UISettingPage("ToggleSensitivity")]
  [UIBoxGroup("陀螺仪灵敏度")]
  [UIShowIf(UIShowIfAttribute.Platform.Mobile)]
  [UIStyle(UIStyleEnum.Slider)]
  [UILabelText("6倍镜")]
  [Range(1f, 100f)]
  public int GyroSensitiveSniperFocus6;
  [UISettingPage("ToggleSensitivity")]
  [UIBoxGroup("陀螺仪开火灵敏度")]
  [UIShowIf(UIShowIfAttribute.Platform.Mobile)]
  [UIStyle(UIStyleEnum.Slider)]
  [UILabelText("不开镜时")]
  [Range(1f, 100f)]
  public int GyroFireSensitive;
  [UISettingPage("ToggleSensitivity")]
  [UIBoxGroup("陀螺仪开火灵敏度")]
  [UIShowIf(UIShowIfAttribute.Platform.Mobile)]
  [UIStyle(UIStyleEnum.Slider)]
  [UILabelText("开镜时")]
  [Range(1f, 100f)]
  public int GyroFireSensitiveFocus;
  [UISettingPage("ToggleSensitivity")]
  [UIBoxGroup("陀螺仪开火灵敏度")]
  [UIShowIf(UIShowIfAttribute.Platform.Mobile)]
  [UIStyle(UIStyleEnum.Slider)]
  [UILabelText("2.5倍镜")]
  [Range(1f, 100f)]
  public int GyroFireSensitiveSniperFocus2half;
  [UISettingPage("ToggleSensitivity")]
  [UIBoxGroup("陀螺仪开火灵敏度")]
  [UIShowIf(UIShowIfAttribute.Platform.Mobile)]
  [UIStyle(UIStyleEnum.Slider)]
  [UILabelText("3倍镜")]
  [Range(1f, 100f)]
  public int GyroFireSensitiveSniperFocus3;
  [UISettingPage("ToggleSensitivity")]
  [UIBoxGroup("陀螺仪开火灵敏度")]
  [UIShowIf(UIShowIfAttribute.Platform.Mobile)]
  [UIStyle(UIStyleEnum.Slider)]
  [UILabelText("4倍镜")]
  [Range(1f, 100f)]
  public int GyroFireSensitiveSniperFocus4;
  [UISettingPage("ToggleSensitivity")]
  [UIBoxGroup("陀螺仪开火灵敏度")]
  [UIShowIf(UIShowIfAttribute.Platform.Mobile)]
  [UIStyle(UIStyleEnum.Slider)]
  [UILabelText("6倍镜")]
  [Range(1f, 100f)]
  public int GyroFireSensitiveSniperFocus6;
  [UISettingPage("ToggleSensitivity")]
  [UIBoxGroup("陀螺仪垂直灵敏度")]
  [UIShowIf(UIShowIfAttribute.Platform.Mobile)]
  [UIStyle(UIStyleEnum.Slider)]
  [UILabelText("陀螺仪垂直灵敏度缩放")]
  [Range(1f, 300f)]
  public int GyroVerticalSensitiveScale;
  [UISettingPage("ToggleControl")]
  [UIBoxGroup("辅助功能")]
  [UIStyle(UIStyleEnum.Switch)]
  [UIShowIf(UIShowIfAttribute.Platform.PC)]
  [UILabelText("一键开镜")]
  public bool ClickFocus;
  [UISettingPage("ToggleControl")]
  [UIBoxGroup("辅助功能")]
  [UIStyle(UIStyleEnum.Switch)]
  [UIShowIf(UIShowIfAttribute.Platform.PC)]
  [UIShowIf("ClickFocus", true)]
  [UILabelText("使用技能时退出开镜")]
  public bool AutoExitFocusBySkill;
  [UISettingPage("ToggleControl")]
  [UIBoxGroup("辅助功能")]
  [UIStyle(UIStyleEnum.Switch)]
  [UILabelText("栓动狙击枪退出开镜")]
  public bool AutoExitFocusBySniper;
  [UISettingPage("ToggleControl")]
  [UIBoxGroup("辅助功能")]
  [UIStyle(UIStyleEnum.Choice)]
  [UILabelText("技能蓄力")]
  public ChargeType ChargeType;
  [UISettingPage("ToggleControl")]
  [UIStyle(UIStyleEnum.Choice)]
  [UIShowIf(UIShowIfAttribute.Platform.Mobile)]
  [UILabelText("开镜按钮模式")]
  public ClickFocusMobileType ClickFocusMobileType;
  [UISettingPage("ToggleControl")]
  [UIBoxGroup("辅助功能")]
  [UIStyle(UIStyleEnum.Choice)]
  [UIShowIf(UIShowIfAttribute.Platform.Mobile)]
  [UITipsBtn(43193603)]
  [UILabelText("开镜模式")]
  public ClickFocusMobileMode ClickFocusMobileMode;
  [UISettingPage("ToggleControl")]
  [UIStyle(UIStyleEnum.Switch)]
  [UILabelText("自动开火开关")]
  public bool AutoFire;
  [UISettingPage("ToggleControl")]
  [UIShowIf("AutoFire", true)]
  [UIStyle(UIStyleEnum.Switch)]
  [UILabelText("交互物自动开火开关")]
  public bool InteractionAutoFire;
  [UISettingPage("ToggleControl")]
  [UIShowIf("AutoFire", true)]
  [UIStyle(UIStyleEnum.Switch)]
  [UILabelText("开镜自动开火开关")]
  public bool FocusStateAutoFire;
  [UISettingPage("ToggleControl")]
  [UIShowIf("AutoFire", true)]
  [UIStyle(UIStyleEnum.Switch)]
  [UILabelText("狙击开镜自动开火开关")]
  public bool SniperFocusStateAutoFire;
  [UISettingPage("ToggleControl")]
  [UIShowIf("AutoFire", true)]
  [UIStyle(UIStyleEnum.Switch)]
  [UILabelText("蓄力开火开关")]
  public bool ChargeShootAutoFire;
  [UISettingPage("ToggleControl")]
  [UIStyle(UIStyleEnum.Choice)]
  [UILabelText("辅助瞄准磁力")]
  public AimAssistType AimAssistType;
  [UISettingPage("ToggleControl")]
  [UIStyle(UIStyleEnum.Choice)]
  [UILabelText("辅助瞄准阻力")]
  public AimAssistDampType AimAssistDampType;
  [UISettingPage("ToggleControl")]
  [UIStyle(UIStyleEnum.Choice)]
  [UILabelText("辅助瞄准开镜吸附")]
  public AimAssistFireAdsorbType AimAssistFireAdsorbType;
}

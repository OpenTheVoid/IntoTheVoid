// Decompiled with JetBrains decompiler
// Type: ControlFreak2.BuiltInGamepadProfileBankOSX
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace ControlFreak2;

public class BuiltInGamepadProfileBankOSX : BuiltInGamepadProfileBank
{
  public BuiltInGamepadProfileBankOSX()
  {
    this.profiles = new GamepadProfile[4]
    {
      new GamepadProfile("MOGA", "Unknown Moga 2 HID", GamepadProfile.ProfileMode.Normal, (string) null, (string) null, GamepadProfile.JoystickSource.Axes(0, true, 1, false), GamepadProfile.JoystickSource.Axes(2, true, 3, false), GamepadProfile.JoystickSource.Axes(4, true, 5, false), GamepadProfile.KeySource.Key(0), GamepadProfile.KeySource.Key(1), GamepadProfile.KeySource.Key(2), GamepadProfile.KeySource.Key(3), GamepadProfile.KeySource.Key(6), GamepadProfile.KeySource.Key(7), GamepadProfile.KeySource.Key(4), GamepadProfile.KeySource.Key(5), GamepadProfile.KeySource.PlusAxis(6), GamepadProfile.KeySource.PlusAxis(7), GamepadProfile.KeySource.Key(8), GamepadProfile.KeySource.Key(9)),
      new GamepadProfile("MOGA", "Moga", GamepadProfile.ProfileMode.Regex, (string) null, (string) null, GamepadProfile.JoystickSource.Axes(0, true, 1, false), GamepadProfile.JoystickSource.Axes(2, true, 3, false), GamepadProfile.JoystickSource.Axes(4, true, 5, false), GamepadProfile.KeySource.Key(0), GamepadProfile.KeySource.Key(1), GamepadProfile.KeySource.Key(2), GamepadProfile.KeySource.Key(3), GamepadProfile.KeySource.Key(6), GamepadProfile.KeySource.Key(7), GamepadProfile.KeySource.Key(4), GamepadProfile.KeySource.Key(5), GamepadProfile.KeySource.PlusAxis(6), GamepadProfile.KeySource.PlusAxis(7), GamepadProfile.KeySource.Key(8), GamepadProfile.KeySource.Key(9)),
      new GamepadProfile("DualShock 3", "Sony PLAYSTATION(R)3 Controller", GamepadProfile.ProfileMode.Normal, (string) null, (string) null, GamepadProfile.JoystickSource.Axes(0, true, 1, false), GamepadProfile.JoystickSource.Axes(2, true, 3, false), GamepadProfile.JoystickSource.Dpad(4, 5, 6, 7), GamepadProfile.KeySource.Key(14), GamepadProfile.KeySource.Key(13), GamepadProfile.KeySource.Key(12), GamepadProfile.KeySource.Key(15), GamepadProfile.KeySource.Key(0), GamepadProfile.KeySource.Key(3), GamepadProfile.KeySource.Key(10), GamepadProfile.KeySource.Key(11), GamepadProfile.KeySource.Key(8), GamepadProfile.KeySource.Key(9), GamepadProfile.KeySource.Key(1), GamepadProfile.KeySource.Key(2)),
      new GamepadProfile("PSX", "Twin USB Joystick", GamepadProfile.ProfileMode.Regex, (string) null, (string) null, GamepadProfile.JoystickSource.Axes(2, true, 3, false), GamepadProfile.JoystickSource.Axes(1, true, 0, false), GamepadProfile.JoystickSource.Axes(8, true, 9, false), GamepadProfile.KeySource.Key(2), GamepadProfile.KeySource.Key(1), GamepadProfile.KeySource.Key(0), GamepadProfile.KeySource.Key(3), GamepadProfile.KeySource.Key(8), GamepadProfile.KeySource.Key(9), GamepadProfile.KeySource.Key(6), GamepadProfile.KeySource.Key(7), GamepadProfile.KeySource.Key(4), GamepadProfile.KeySource.Key(5), GamepadProfile.KeySource.Key(10), GamepadProfile.KeySource.Key(11))
    };
  }
}

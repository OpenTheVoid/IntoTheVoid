// Decompiled with JetBrains decompiler
// Type: ControlFreak2.BuiltInGamepadProfileBank
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace ControlFreak2;

public abstract class BuiltInGamepadProfileBank
{
  private static BuiltInGamepadProfileBank mInst;
  protected GamepadProfile[] profiles;
  protected GamepadProfile genericProfile;

  public static GamepadProfile GetProfile(string deviceName)
  {
    return BuiltInGamepadProfileBank.Inst()?.FindProfile(deviceName);
  }

  public static GamepadProfile GetGenericProfile()
  {
    return BuiltInGamepadProfileBank.Inst()?.GetInternalGenericProfile();
  }

  protected virtual GamepadProfile GetInternalGenericProfile()
  {
    if (this.genericProfile == null)
      this.genericProfile = (GamepadProfile) new GamepadProfile.GenericProfile();
    return this.genericProfile;
  }

  protected virtual GamepadProfile FindProfile(string deviceName)
  {
    return this.FindInternalProfile(deviceName);
  }

  protected GamepadProfile FindInternalProfile(string deviceName)
  {
    if (this.profiles == null || this.profiles.Length == 0)
      return (GamepadProfile) null;
    for (int index = 0; index < this.profiles.Length; ++index)
    {
      if (this.profiles[index] != null && this.profiles[index].IsCompatible(deviceName))
        return this.profiles[index];
    }
    return (GamepadProfile) null;
  }

  private static BuiltInGamepadProfileBank Inst()
  {
    if (BuiltInGamepadProfileBank.mInst != null)
      return BuiltInGamepadProfileBank.mInst;
    switch (Application.platform)
    {
      case RuntimePlatform.OSXEditor:
      case RuntimePlatform.OSXPlayer:
        BuiltInGamepadProfileBank.mInst = (BuiltInGamepadProfileBank) new BuiltInGamepadProfileBankOSX();
        break;
      case RuntimePlatform.WindowsPlayer:
      case RuntimePlatform.WindowsEditor:
      case RuntimePlatform.MetroPlayerX86:
      case RuntimePlatform.MetroPlayerX64:
      case RuntimePlatform.MetroPlayerARM:
        BuiltInGamepadProfileBank.mInst = (BuiltInGamepadProfileBank) new BuiltInGamepadProfileBankWin();
        break;
      case RuntimePlatform.IPhonePlayer:
      case RuntimePlatform.tvOS:
        BuiltInGamepadProfileBank.mInst = (BuiltInGamepadProfileBank) new BuiltInGamepadProfileBankIOS();
        break;
      case RuntimePlatform.Android:
        BuiltInGamepadProfileBank.mInst = (BuiltInGamepadProfileBank) new BuiltInGamepadProfileBankAndroid();
        break;
      case RuntimePlatform.LinuxPlayer:
        BuiltInGamepadProfileBank.mInst = (BuiltInGamepadProfileBank) new BuiltInGamepadProfileBankLinux();
        break;
      case RuntimePlatform.WebGLPlayer:
        BuiltInGamepadProfileBank.mInst = (BuiltInGamepadProfileBank) new BuiltInGamepadProfileBankWebGL();
        break;
    }
    return BuiltInGamepadProfileBank.mInst;
  }
}

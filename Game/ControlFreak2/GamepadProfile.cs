// Decompiled with JetBrains decompiler
// Type: ControlFreak2.GamepadProfile
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Text.RegularExpressions;

#nullable disable
namespace ControlFreak2;

[Serializable]
public class GamepadProfile
{
  public const int CAP_DPAD = 1;
  public const int CAP_LEFT_STICK = 2;
  public const int CAP_RIGHT_STICK = 4;
  public const int CAP_START = 8;
  public const int CAP_SELECT = 16 /*0x10*/;
  public const int CAP_SHOULDER_KEYS = 32 /*0x20*/;
  public const int CAP_ANALOG_TRIGGERS = 64 /*0x40*/;
  public const int CAP_PRESSABLE_STICKS = 128 /*0x80*/;
  public string name;
  public string joystickIdentifier;
  public GamepadProfile.ProfileMode profileMode;
  public string unityVerFrom;
  public string unityVerTo;
  public GamepadProfile.JoystickSource leftStick;
  public GamepadProfile.JoystickSource rightStick;
  public GamepadProfile.JoystickSource dpad;
  public GamepadProfile.KeySource keyFaceU;
  public GamepadProfile.KeySource keyFaceR;
  public GamepadProfile.KeySource keyFaceD;
  public GamepadProfile.KeySource keyFaceL;
  public GamepadProfile.KeySource keyStart;
  public GamepadProfile.KeySource keySelect;
  public GamepadProfile.KeySource keyL1;
  public GamepadProfile.KeySource keyR1;
  public GamepadProfile.KeySource keyL2;
  public GamepadProfile.KeySource keyR2;
  public GamepadProfile.KeySource keyL3;
  public GamepadProfile.KeySource keyR3;

  public GamepadProfile()
  {
    this.name = "New Profile";
    this.joystickIdentifier = "Device Identifier";
    this.profileMode = GamepadProfile.ProfileMode.Normal;
    this.unityVerFrom = "4.7";
    this.unityVerTo = "9.9";
    this.dpad = new GamepadProfile.JoystickSource();
    this.leftStick = new GamepadProfile.JoystickSource();
    this.rightStick = new GamepadProfile.JoystickSource();
    this.keyFaceU = GamepadProfile.KeySource.Empty();
    this.keyFaceR = GamepadProfile.KeySource.Empty();
    this.keyFaceD = GamepadProfile.KeySource.Empty();
    this.keyFaceL = GamepadProfile.KeySource.Empty();
    this.keyStart = GamepadProfile.KeySource.Empty();
    this.keySelect = GamepadProfile.KeySource.Empty();
    this.keyL1 = GamepadProfile.KeySource.Empty();
    this.keyR1 = GamepadProfile.KeySource.Empty();
    this.keyL2 = GamepadProfile.KeySource.Empty();
    this.keyR2 = GamepadProfile.KeySource.Empty();
    this.keyL3 = GamepadProfile.KeySource.Empty();
    this.keyR3 = GamepadProfile.KeySource.Empty();
  }

  public bool IsCompatible(string deviceName)
  {
    if (this.profileMode == GamepadProfile.ProfileMode.Normal)
    {
      if (deviceName.IndexOf(this.joystickIdentifier, StringComparison.OrdinalIgnoreCase) < 0)
        return false;
    }
    else if (this.profileMode == GamepadProfile.ProfileMode.Regex && !Regex.IsMatch(deviceName, this.joystickIdentifier, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant))
      return false;
    return true;
  }

  public void AddSupportedVersion(string unityVer)
  {
    if (string.IsNullOrEmpty(unityVer) || this.unityVerTo.CompareTo(unityVer) >= 0)
      return;
    this.unityVerTo = unityVer;
  }

  public GamepadProfile.JoystickSource GetJoystickSource(int id)
  {
    GamepadProfile.JoystickSource joystickSource = (GamepadProfile.JoystickSource) null;
    switch (id)
    {
      case 0:
        joystickSource = this.leftStick;
        break;
      case 1:
        joystickSource = this.rightStick;
        break;
      case 2:
        joystickSource = this.dpad;
        break;
    }
    return joystickSource;
  }

  public GamepadProfile.KeySource GetKeySource(int id)
  {
    GamepadProfile.KeySource keySource = (GamepadProfile.KeySource) null;
    switch (id)
    {
      case 0:
        keySource = this.keyFaceD;
        break;
      case 1:
        keySource = this.keyFaceR;
        break;
      case 2:
        keySource = this.keyFaceU;
        break;
      case 3:
        keySource = this.keyFaceL;
        break;
      case 4:
        keySource = this.keyStart;
        break;
      case 5:
        keySource = this.keySelect;
        break;
      case 6:
        keySource = this.keyL1;
        break;
      case 7:
        keySource = this.keyR1;
        break;
      case 8:
        keySource = this.keyL2;
        break;
      case 9:
        keySource = this.keyR2;
        break;
      case 10:
        keySource = this.keyL3;
        break;
      case 11:
        keySource = this.keyR3;
        break;
    }
    return keySource;
  }

  public bool IsDuplicateOf(GamepadProfile profile)
  {
    if (!this.joystickIdentifier.Equals(profile.joystickIdentifier, StringComparison.OrdinalIgnoreCase))
      return false;
    for (int id = 0; id < 12; ++id)
    {
      if (!this.GetKeySource(id).IsDuplicateOf(profile.GetKeySource(id)))
        return false;
    }
    for (int id = 0; id < 3; ++id)
    {
      if (!this.GetJoystickSource(id).IsDuplicateOf(profile.GetJoystickSource(id)))
        return false;
    }
    return true;
  }

  public GamepadProfile(
    string name,
    string deviceIdentifier,
    GamepadProfile.ProfileMode profileMode,
    string unityVerFrom,
    string unityVerTo,
    GamepadProfile.JoystickSource leftStick,
    GamepadProfile.JoystickSource rightStick,
    GamepadProfile.JoystickSource dpad,
    GamepadProfile.KeySource keyFaceD,
    GamepadProfile.KeySource keyFaceR,
    GamepadProfile.KeySource keyFaceL,
    GamepadProfile.KeySource keyFaceU,
    GamepadProfile.KeySource keySelect,
    GamepadProfile.KeySource keyStart,
    GamepadProfile.KeySource keyL1,
    GamepadProfile.KeySource keyR1,
    GamepadProfile.KeySource keyL2,
    GamepadProfile.KeySource keyR2,
    GamepadProfile.KeySource keyL3,
    GamepadProfile.KeySource keyR3)
  {
    this.name = name;
    this.joystickIdentifier = deviceIdentifier;
    this.profileMode = profileMode;
    this.unityVerFrom = string.IsNullOrEmpty(unityVerFrom) ? "4.3" : unityVerFrom;
    this.unityVerTo = string.IsNullOrEmpty(unityVerTo) ? "9.9" : unityVerTo;
    this.leftStick = leftStick != null ? leftStick : GamepadProfile.JoystickSource.Empty();
    this.rightStick = rightStick != null ? rightStick : GamepadProfile.JoystickSource.Empty();
    this.dpad = dpad != null ? dpad : GamepadProfile.JoystickSource.Empty();
    this.keyFaceU = keyFaceU != null ? keyFaceU : GamepadProfile.KeySource.Empty();
    this.keyFaceR = keyFaceR != null ? keyFaceR : GamepadProfile.KeySource.Empty();
    this.keyFaceD = keyFaceD != null ? keyFaceD : GamepadProfile.KeySource.Empty();
    this.keyFaceL = keyFaceL != null ? keyFaceL : GamepadProfile.KeySource.Empty();
    this.keyStart = keyStart != null ? keyStart : GamepadProfile.KeySource.Empty();
    this.keySelect = keySelect != null ? keySelect : GamepadProfile.KeySource.Empty();
    this.keyL1 = keyL1 != null ? keyL1 : GamepadProfile.KeySource.Empty();
    this.keyR1 = keyR1 != null ? keyR1 : GamepadProfile.KeySource.Empty();
    this.keyL2 = keyL2 != null ? keyL2 : GamepadProfile.KeySource.Empty();
    this.keyR2 = keyR2 != null ? keyR2 : GamepadProfile.KeySource.Empty();
    this.keyL3 = keyL3 != null ? keyL3 : GamepadProfile.KeySource.Empty();
    this.keyR3 = keyR3 != null ? keyR3 : GamepadProfile.KeySource.Empty();
  }

  public enum DeviceType
  {
    Unknown,
    PS3,
    PS4,
    Xbox360,
    XboxOne,
    MOGA,
    OUYA,
  }

  public enum ProfileMode
  {
    Normal,
    Regex,
  }

  [Serializable]
  public class JoystickSource
  {
    public GamepadProfile.KeySource keyU;
    public GamepadProfile.KeySource keyD;
    public GamepadProfile.KeySource keyR;
    public GamepadProfile.KeySource keyL;

    public JoystickSource()
    {
      this.keyD = new GamepadProfile.KeySource();
      this.keyU = new GamepadProfile.KeySource();
      this.keyL = new GamepadProfile.KeySource();
      this.keyR = new GamepadProfile.KeySource();
    }

    public static GamepadProfile.JoystickSource Dpad(int keyU, int keyR, int keyD, int keyL)
    {
      GamepadProfile.JoystickSource joystickSource = new GamepadProfile.JoystickSource();
      joystickSource.keyD.SetKey(keyD);
      joystickSource.keyU.SetKey(keyU);
      joystickSource.keyL.SetKey(keyL);
      joystickSource.keyR.SetKey(keyR);
      return joystickSource;
    }

    public static GamepadProfile.JoystickSource Axes(
      int horzAxisId,
      bool horzPositiveRight,
      int vertAxisId,
      bool vertPositiveUp)
    {
      GamepadProfile.JoystickSource joystickSource = new GamepadProfile.JoystickSource();
      joystickSource.keyR.SetAxis(horzAxisId, horzPositiveRight);
      joystickSource.keyL.SetAxis(horzAxisId, horzPositiveRight);
      joystickSource.keyU.SetAxis(vertAxisId, vertPositiveUp);
      joystickSource.keyD.SetAxis(vertAxisId, vertPositiveUp);
      return joystickSource;
    }

    public bool IsDuplicateOf(GamepadProfile.JoystickSource a)
    {
      return this.keyD.IsDuplicateOf(a.keyD) && this.keyU.IsDuplicateOf(a.keyU) && this.keyL.IsDuplicateOf(a.keyL) && this.keyR.IsDuplicateOf(a.keyR);
    }

    public static GamepadProfile.JoystickSource Empty() => new GamepadProfile.JoystickSource();
  }

  [Serializable]
  public class KeySource
  {
    public int keyId;
    public int axisId;
    public bool axisSign;

    public KeySource()
    {
      this.keyId = -1;
      this.axisId = -1;
      this.axisSign = true;
    }

    public bool IsEmpty() => this.keyId < 0 && this.axisId < 0;

    public bool IsDuplicateOf(GamepadProfile.KeySource a)
    {
      return this.keyId == a.keyId && this.axisId == a.axisId && this.axisSign == a.axisSign;
    }

    public void Clear()
    {
      this.axisId = -1;
      this.keyId = -1;
      this.axisSign = true;
    }

    public void SetKey(int keyId)
    {
      this.keyId = keyId;
      this.axisId = -1;
      this.axisSign = true;
    }

    public void SetAxis(int axisId, bool axisSign)
    {
      this.keyId = -1;
      this.axisId = axisId;
      this.axisSign = axisSign;
    }

    private KeySource(int keyId, int axisId, bool axisSign)
    {
      this.axisId = axisId;
      this.keyId = keyId;
      this.axisSign = axisSign;
    }

    public static GamepadProfile.KeySource Key(int keyId)
    {
      return new GamepadProfile.KeySource(keyId, -1, true);
    }

    public static GamepadProfile.KeySource PlusAxis(int axisId)
    {
      return new GamepadProfile.KeySource(-1, axisId, true);
    }

    public static GamepadProfile.KeySource MinusAxis(int axisId)
    {
      return new GamepadProfile.KeySource(-1, axisId, false);
    }

    public static GamepadProfile.KeySource KeyAndPlusAxis(int keyId, int axisId)
    {
      return new GamepadProfile.KeySource(keyId, axisId, true);
    }

    public static GamepadProfile.KeySource KeyAndMinusAxis(int keyId, int axisId)
    {
      return new GamepadProfile.KeySource(keyId, axisId, false);
    }

    public static GamepadProfile.KeySource Empty() => new GamepadProfile.KeySource(-1, -1, true);
  }

  public class GenericProfile : GamepadProfile
  {
    public GenericProfile()
      : base("Generic Gamepad", "", GamepadProfile.ProfileMode.Normal, (string) null, (string) null, GamepadProfile.JoystickSource.Axes(0, true, 1, false), GamepadProfile.JoystickSource.Empty(), GamepadProfile.JoystickSource.Empty(), GamepadProfile.KeySource.Key(0), GamepadProfile.KeySource.Key(1), GamepadProfile.KeySource.Empty(), GamepadProfile.KeySource.Empty(), GamepadProfile.KeySource.Empty(), GamepadProfile.KeySource.Empty(), GamepadProfile.KeySource.Empty(), GamepadProfile.KeySource.Empty(), GamepadProfile.KeySource.Empty(), GamepadProfile.KeySource.Empty(), GamepadProfile.KeySource.Empty(), GamepadProfile.KeySource.Empty())
    {
    }

    public GenericProfile(
      GamepadProfile.JoystickSource leftStick,
      GamepadProfile.JoystickSource rightStick,
      GamepadProfile.JoystickSource dpad,
      GamepadProfile.KeySource keyFaceD,
      GamepadProfile.KeySource keyFaceR,
      GamepadProfile.KeySource keyFaceL,
      GamepadProfile.KeySource keyFaceU,
      GamepadProfile.KeySource keySelect,
      GamepadProfile.KeySource keyStart,
      GamepadProfile.KeySource keyL1,
      GamepadProfile.KeySource keyR1,
      GamepadProfile.KeySource keyL2,
      GamepadProfile.KeySource keyR2,
      GamepadProfile.KeySource keyL3,
      GamepadProfile.KeySource keyR3)
      : base("Generic Gamepad", "", GamepadProfile.ProfileMode.Normal, (string) null, (string) null, leftStick, rightStick, dpad, keyFaceD, keyFaceR, keyFaceL, keyFaceU, keySelect, keyStart, keyL1, keyR1, keyL2, keyR2, keyL3, keyR3)
    {
    }
  }
}

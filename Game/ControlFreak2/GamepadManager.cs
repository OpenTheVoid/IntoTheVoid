// Decompiled with JetBrains decompiler
// Type: ControlFreak2.GamepadManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using ControlFreak2.Internal;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace ControlFreak2;

public class GamepadManager : ComponentBase
{
  public const int MAX_JOYSTICKS = 4;
  public const int MAX_INTERNAL_AXES = 10;
  public const int MAX_INTERNAL_KEYS = 20;
  public const int GamepadStickCount = 3;
  public const int GamepadKeyCount = 12;
  private CustomGamepadProfileBank customProfileBank;
  public bool dontDestroyOnLoad;
  public float connectionCheckInterval;
  private float elapsedSinceLastConnectionCheck;
  [NonSerialized]
  private JoystickConfig fallbackDpadConfig;
  [NonSerialized]
  private JoystickConfig fallbackLeftStickConfig;
  [NonSerialized]
  private JoystickConfig fallbackRightStickConfig;
  [NonSerialized]
  private AnalogConfig fallbackLeftTriggerAnalogConfig;
  [NonSerialized]
  private AnalogConfig fallbackRightTriggerAnalogConfig;
  private List<GamepadManager.Gamepad> activeGamepads;
  private List<GamepadManager.Gamepad> freeGamepads;
  private List<GamepadManager.Gamepad> connectedGamepads;
  private GamepadManager.Gamepad gamepadsCombined;
  private int activeGamepadNum;
  private string[] deviceConnections;

  public static GamepadManager activeManager { get; private set; }

  public static event GamepadManager.OnDisconnectionCallback onGamepadDisconnected;

  public static event GamepadManager.OnDisconnectionCallback onGamepadDisactivated;

  public static event GamepadManager.OnConnectionChnageCallback onGamepadConnected;

  public static event GamepadManager.OnConnectionChnageCallback onGamepadActivated;

  public static event Action onChange;

  public static string GetJoyAxisName(int joyId, int axisId)
  {
    return joyId < 0 || joyId >= 4 || axisId < 0 || axisId >= 10 ? string.Empty : $"cfJ{joyId.ToString()}{axisId.ToString()}";
  }

  public static KeyCode GetJoyKeyCode(int joyId, int keyId)
  {
    KeyCode keyCode;
    switch (joyId)
    {
      case 0:
        keyCode = KeyCode.Joystick1Button0;
        break;
      case 1:
        keyCode = KeyCode.Joystick2Button0;
        break;
      case 2:
        keyCode = KeyCode.Joystick3Button0;
        break;
      case 3:
        keyCode = KeyCode.Joystick4Button0;
        break;
      default:
        return KeyCode.None;
    }
    return keyId < 0 || keyId >= 20 ? KeyCode.None : keyCode + keyId;
  }

  public GamepadManager()
  {
    this.customProfileBank = new CustomGamepadProfileBank();
    this.dontDestroyOnLoad = false;
    this.connectionCheckInterval = 1f;
    this.elapsedSinceLastConnectionCheck = 10000f;
    this.fallbackDpadConfig = new JoystickConfig();
    this.fallbackDpadConfig.stickMode = JoystickConfig.StickMode.Digital8;
    this.fallbackDpadConfig.analogDeadZone = 0.3f;
    this.fallbackLeftStickConfig = new JoystickConfig();
    this.fallbackLeftStickConfig.stickMode = JoystickConfig.StickMode.Analog;
    this.fallbackLeftStickConfig.analogDeadZone = 0.3f;
    this.fallbackRightStickConfig = new JoystickConfig();
    this.fallbackRightStickConfig.stickMode = JoystickConfig.StickMode.Analog;
    this.fallbackRightStickConfig.analogDeadZone = 0.3f;
    this.fallbackLeftTriggerAnalogConfig = new AnalogConfig();
    this.fallbackLeftTriggerAnalogConfig.analogDeadZone = 0.2f;
    this.fallbackRightTriggerAnalogConfig = new AnalogConfig();
    this.fallbackRightTriggerAnalogConfig.analogDeadZone = 0.2f;
    this.gamepadsCombined = new GamepadManager.Gamepad(this);
    this.freeGamepads = new List<GamepadManager.Gamepad>(4);
    this.activeGamepads = new List<GamepadManager.Gamepad>(4);
    this.connectedGamepads = new List<GamepadManager.Gamepad>(4);
    this.activeGamepadNum = 0;
    for (int index = 0; index < 4; ++index)
      this.freeGamepads.Add(new GamepadManager.Gamepad(this));
  }

  protected override void OnInitComponent() => this.customProfileBank.Load();

  protected override void OnDestroyComponent()
  {
  }

  protected override void OnEnableComponent()
  {
    if ((UnityEngine.Object) GamepadManager.activeManager == (UnityEngine.Object) null)
    {
      this.SetAsMain();
      if (!this.dontDestroyOnLoad || CFUtils.editorStopped)
        return;
      UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) this);
    }
    else
    {
      if (!((UnityEngine.Object) GamepadManager.activeManager != (UnityEngine.Object) this) || CFUtils.editorStopped)
        return;
      this.enabled = false;
    }
  }

  public bool IsMain() => (UnityEngine.Object) GamepadManager.activeManager == (UnityEngine.Object) this;

  public void SetAsMain()
  {
    this.enabled = true;
    if (this.IsMain())
      return;
    if ((UnityEngine.Object) GamepadManager.activeManager != (UnityEngine.Object) null)
      GamepadManager.activeManager.RemoveAsMain();
    GamepadManager.activeManager = this;
    CF2Input.onActiveRigChange += new Action(this.OnActiveRigChange);
    this.OnActiveRigChange();
  }

  public void RemoveAsMain()
  {
    if ((UnityEngine.Object) GamepadManager.activeManager == (UnityEngine.Object) this)
      GamepadManager.activeManager = (GamepadManager) null;
    CF2Input.onActiveRigChange -= new Action(this.OnActiveRigChange);
  }

  public CustomGamepadProfileBank GetCustomProfileBank() => this.customProfileBank;

  protected override void OnDisableComponent()
  {
    for (int index = 0; index < this.activeGamepads.Count; ++index)
    {
      GamepadManager.Gamepad activeGamepad = this.activeGamepads[index];
      if (activeGamepad != null)
        this.DisconnectGamepad(activeGamepad, GamepadManager.DisconnectionReason.ManagerDisabled);
    }
    if (!this.IsMain())
      return;
    if (GamepadManager.onChange != null)
      GamepadManager.onChange();
    this.RemoveAsMain();
  }

  private void OnActiveRigChange()
  {
    this.gamepadsCombined.SetRig(CF2Input.activeRig);
    for (int index = 0; index < this.freeGamepads.Count; ++index)
      this.freeGamepads[index].SetRig(CF2Input.activeRig);
    for (int index = 0; index < this.connectedGamepads.Count; ++index)
      this.connectedGamepads[index].SetRig(CF2Input.activeRig);
  }

  private void Update()
  {
    this.CheckJoystickConnections();
    for (int index = 0; index < this.connectedGamepads.Count; ++index)
      this.connectedGamepads[index].Update();
    for (int index = 0; index < this.activeGamepads.Count; ++index)
    {
      GamepadManager.Gamepad activeGamepad = this.activeGamepads[index];
      if (activeGamepad != null && !activeGamepad.IsBlocked())
        this.gamepadsCombined.ApplyGamepadState(activeGamepad);
    }
    this.gamepadsCombined.Update();
    InputRig activeRig = CF2Input.activeRig;
    if (!((UnityEngine.Object) activeRig != (UnityEngine.Object) null))
      return;
    this.ApplyToRig(activeRig);
  }

  private void ApplyToRig(InputRig rig)
  {
    if ((UnityEngine.Object) rig == (UnityEngine.Object) null)
      return;
    for (int index = 0; index < this.activeGamepads.Count; ++index)
    {
      GamepadManager.Gamepad activeGamepad = this.activeGamepads[index];
      if (activeGamepad != null && !activeGamepad.IsBlocked() && rig.gamepads.Length > index)
        rig.gamepads[index].SyncGamepad(activeGamepad, rig);
    }
    rig.anyGamepad.SyncGamepad(this.gamepadsCombined, rig);
  }

  private void CheckJoystickConnections()
  {
    this.CheckUnactivatedGamepads();
    if ((double) (this.elapsedSinceLastConnectionCheck += Time.unscaledDeltaTime) < (double) this.connectionCheckInterval)
      return;
    this.ConnectJoysticks();
  }

  private string GetConnectedDeviceName(int internalJoyId)
  {
    return this.deviceConnections == null || internalJoyId < 0 || internalJoyId >= this.deviceConnections.Length || this.deviceConnections[internalJoyId] == null || this.deviceConnections[internalJoyId].Length == 0 ? string.Empty : this.deviceConnections[internalJoyId];
  }

  private GamepadManager.Gamepad AddConnectedGamepad()
  {
    if (this.freeGamepads.Count <= 0)
      return (GamepadManager.Gamepad) null;
    GamepadManager.Gamepad freeGamepad = this.freeGamepads[this.freeGamepads.Count - 1];
    this.freeGamepads.RemoveAt(this.freeGamepads.Count - 1);
    this.connectedGamepads.Add(freeGamepad);
    return freeGamepad;
  }

  private GamepadManager.Gamepad FindDisconnectedGamepad(int internalJoyId, string deviceName)
  {
    GamepadManager.Gamepad gamepad1 = (GamepadManager.Gamepad) null;
    GamepadManager.Gamepad gamepad2 = (GamepadManager.Gamepad) null;
    for (int index = 0; index < this.connectedGamepads.Count; ++index)
    {
      GamepadManager.Gamepad connectedGamepad = this.connectedGamepads[index];
      if (!connectedGamepad.IsConnected())
      {
        if (gamepad1 == null)
          gamepad1 = connectedGamepad;
        if (connectedGamepad.GetInternalJoyName() == deviceName)
        {
          if (internalJoyId == connectedGamepad.GetInternalJoyId())
            return connectedGamepad;
          if (gamepad2 == null)
            gamepad2 = connectedGamepad;
        }
      }
    }
    return gamepad2 ?? gamepad1;
  }

  private void ActivateGamepad(GamepadManager.Gamepad g)
  {
    if (g == null)
      return;
    int slot1 = -1;
    int slot2 = g.GetSlot();
    if (slot2 >= 0 && slot2 < this.activeGamepads.Count && this.activeGamepads[slot2] == null)
    {
      this.activeGamepads[slot2] = g;
      slot1 = slot2;
    }
    if (slot1 < 0)
    {
      for (int index = 0; index < this.activeGamepads.Count; ++index)
      {
        if (this.activeGamepads[index] == null)
        {
          this.activeGamepads[index] = g;
          slot1 = index;
          break;
        }
      }
      if (slot1 < 0)
      {
        slot1 = this.activeGamepads.Count;
        this.activeGamepads.Add(g);
      }
    }
    if (slot1 < 0)
      return;
    g.OnActivate(slot1);
    this.CountActiveGamepads();
    if (!this.IsMain() || GamepadManager.onGamepadActivated == null)
      return;
    GamepadManager.onGamepadActivated(g);
  }

  private void DisactivateGamepad(
    GamepadManager.Gamepad g,
    GamepadManager.DisconnectionReason reason)
  {
    if (g == null || !g.IsActivated())
      return;
    if (this.IsMain() && GamepadManager.onGamepadDisactivated != null)
      GamepadManager.onGamepadDisactivated(g, reason);
    g.OnDisactivate();
    int index = this.activeGamepads.IndexOf(g);
    if (index < 0)
      return;
    this.activeGamepads[index] = (GamepadManager.Gamepad) null;
    this.CountActiveGamepads();
  }

  private void CountActiveGamepads()
  {
    this.activeGamepadNum = 0;
    for (int index = 0; index < this.activeGamepads.Count; ++index)
    {
      if (this.activeGamepads[index] != null)
        ++this.activeGamepadNum;
    }
  }

  private void DisconnectGamepad(
    GamepadManager.Gamepad g,
    GamepadManager.DisconnectionReason reason)
  {
    if (g.IsActivated())
      this.DisactivateGamepad(g, reason);
    if (this.IsMain() && GamepadManager.onGamepadDisconnected != null)
      GamepadManager.onGamepadDisconnected(g, reason);
    g.OnDisconnect();
  }

  private void ConnectJoysticks()
  {
    this.elapsedSinceLastConnectionCheck = 0.0f;
    this.deviceConnections = Input.GetJoystickNames();
    bool flag = false;
    int num1 = 0;
    int num2 = 0;
    for (int index = 0; index < this.connectedGamepads.Count; ++index)
    {
      GamepadManager.Gamepad connectedGamepad = this.connectedGamepads[index];
      if (!connectedGamepad.IsConnected())
        num2 |= 1 << index;
      else if (this.GetConnectedDeviceName(connectedGamepad.GetInternalJoyId()) == connectedGamepad.GetInternalJoyName())
      {
        num1 |= 1 << connectedGamepad.GetInternalJoyId();
      }
      else
      {
        flag = true;
        this.DisconnectGamepad(connectedGamepad, GamepadManager.DisconnectionReason.Disconnection);
      }
    }
    for (int internalJoyId = 0; internalJoyId < 4; ++internalJoyId)
    {
      string connectedDeviceName = this.GetConnectedDeviceName(internalJoyId);
      if (!string.IsNullOrEmpty(connectedDeviceName) && (num1 & 1 << internalJoyId) == 0)
      {
        GamepadManager.Gamepad gamepad = this.FindDisconnectedGamepad(internalJoyId, connectedDeviceName) ?? this.AddConnectedGamepad();
        if (gamepad != null)
        {
          flag = true;
          gamepad.ConnectToJoy(internalJoyId, connectedDeviceName);
          GamepadProfile profileForDevice = this.GetProfileForDevice(connectedDeviceName);
          if (profileForDevice != null)
            gamepad.SetProfile(profileForDevice);
          if (this.IsMain() && GamepadManager.onGamepadConnected != null)
            GamepadManager.onGamepadConnected(gamepad);
        }
      }
    }
    if (!flag || !this.IsMain() || GamepadManager.onChange == null)
      return;
    GamepadManager.onChange();
  }

  private void CheckUnactivatedGamepads()
  {
    bool flag = false;
    for (int index = 0; index < this.connectedGamepads.Count; ++index)
    {
      GamepadManager.Gamepad connectedGamepad = this.connectedGamepads[index];
      if (connectedGamepad.IsConnected() && connectedGamepad.IsSupported() && !connectedGamepad.IsBlocked() && !connectedGamepad.IsActivated() && connectedGamepad.AnyInternalKeyOrAxisPressed())
      {
        flag = true;
        this.ActivateGamepad(connectedGamepad);
      }
    }
    if (!(this.IsMain() & flag) || GamepadManager.onChange == null)
      return;
    GamepadManager.onChange();
  }

  public int GetGamepadSlotCount() => this.activeGamepads.Count;

  public int GetActiveGamepadCount() => this.activeGamepadNum;

  public GamepadManager.Gamepad GetGamepadAtSlot(int slot)
  {
    return slot >= 0 && slot < this.activeGamepads.Count ? this.activeGamepads[slot] : (GamepadManager.Gamepad) null;
  }

  public GamepadManager.Gamepad GetCombinedGamepad() => this.gamepadsCombined;

  public int GetConnectedGamepadCount() => this.connectedGamepads.Count;

  public GamepadManager.Gamepad GetConnectedGamepad(int index)
  {
    return index >= 0 && index < this.connectedGamepads.Count ? this.connectedGamepads[index] : (GamepadManager.Gamepad) null;
  }

  public void DisactivateGamepads()
  {
    for (int index = 0; index < this.activeGamepads.Count; ++index)
    {
      GamepadManager.Gamepad activeGamepad = this.activeGamepads[index];
      if (activeGamepad != null)
        this.DisactivateGamepad(activeGamepad, GamepadManager.DisconnectionReason.MassDisactivation);
    }
    if (!this.IsMain() || GamepadManager.onChange == null)
      return;
    GamepadManager.onChange();
  }

  private GamepadProfile GetProfileForDevice(string joyDevice)
  {
    GamepadProfile profileForDevice = (GamepadProfile) null;
    if (this.customProfileBank != null)
      profileForDevice = this.customProfileBank.GetProfile(joyDevice);
    if (profileForDevice == null)
      profileForDevice = BuiltInGamepadProfileBank.GetProfile(joyDevice);
    if (profileForDevice == null)
      profileForDevice = BuiltInGamepadProfileBank.GetGenericProfile();
    return profileForDevice;
  }

  public delegate void OnConnectionChnageCallback(GamepadManager.Gamepad gamepad);

  public delegate void OnDisconnectionCallback(
    GamepadManager.Gamepad gamepad,
    GamepadManager.DisconnectionReason reason);

  public enum GamepadStick
  {
    LeftAnalog,
    RightAnalog,
    Dpad,
  }

  public enum GamepadKey
  {
    FaceBottom,
    FaceRight,
    FaceTop,
    FaceLeft,
    Start,
    Select,
    L1,
    R1,
    L2,
    R2,
    L3,
    R3,
  }

  public enum DisconnectionReason
  {
    MassDisactivation,
    Disactivation,
    Disconnection,
    ManagerDisabled,
  }

  public class Gamepad
  {
    private GamepadManager manager;
    private GamepadProfile profile;
    private bool isActivated;
    private bool isConnected;
    private bool isBlocked;
    private string internalJoyName;
    private int internalJoyId;
    private int slot;
    public GamepadManager.Gamepad.JoyState leftStick;
    public GamepadManager.Gamepad.JoyState rightStick;
    public GamepadManager.Gamepad.JoyState dpad;
    public GamepadManager.Gamepad.KeyState[] keys;
    private GamepadManager.Gamepad.InternalAxisState[] internalAxes;
    private GamepadManager.Gamepad.InternalKeyState[] internalKeys;

    public Gamepad(GamepadManager manager)
    {
      this.manager = manager;
      this.internalAxes = new GamepadManager.Gamepad.InternalAxisState[10];
      this.internalKeys = new GamepadManager.Gamepad.InternalKeyState[20];
      for (int index = 0; index < this.internalAxes.Length; ++index)
        this.internalAxes[index] = new GamepadManager.Gamepad.InternalAxisState();
      for (int index = 0; index < this.internalKeys.Length; ++index)
        this.internalKeys[index] = new GamepadManager.Gamepad.InternalKeyState();
      this.leftStick = new GamepadManager.Gamepad.JoyState(this, manager.fallbackLeftStickConfig);
      this.rightStick = new GamepadManager.Gamepad.JoyState(this, manager.fallbackRightStickConfig);
      this.dpad = new GamepadManager.Gamepad.JoyState(this, manager.fallbackDpadConfig);
      this.keys = new GamepadManager.Gamepad.KeyState[12];
      for (int index = 0; index < this.keys.Length; ++index)
      {
        switch (index)
        {
          case 6:
          case 8:
            this.keys[index] = new GamepadManager.Gamepad.KeyState(this, true, manager.fallbackLeftTriggerAnalogConfig);
            break;
          case 7:
          case 9:
            this.keys[index] = new GamepadManager.Gamepad.KeyState(this, true, manager.fallbackRightTriggerAnalogConfig);
            break;
          default:
            this.keys[index] = new GamepadManager.Gamepad.KeyState(this, false);
            break;
        }
      }
      this.OnDisconnect();
    }

    public bool IsConnected() => this.isConnected;

    public bool IsActivated() => this.isActivated;

    public bool IsSupported() => this.profile != null;

    public int GetSlot() => this.slot;

    public string GetInternalJoyName() => this.internalJoyName;

    public int GetInternalJoyId() => this.internalJoyId;

    public string GetProfileName() => this.profile == null ? string.Empty : this.profile.name;

    public void Block(bool block) => this.isBlocked = block;

    public bool IsBlocked() => this.isBlocked;

    public void SetRig(InputRig rig)
    {
      this.leftStick.SetConfig((UnityEngine.Object) rig != (UnityEngine.Object) null ? rig.leftStickConfig : this.manager.fallbackLeftStickConfig);
      this.rightStick.SetConfig((UnityEngine.Object) rig != (UnityEngine.Object) null ? rig.rightStickConfig : this.manager.fallbackRightStickConfig);
      this.dpad.SetConfig((UnityEngine.Object) rig != (UnityEngine.Object) null ? rig.dpadConfig : this.manager.fallbackDpadConfig);
      this.keys[6].SetConfig((UnityEngine.Object) rig != (UnityEngine.Object) null ? rig.leftTriggerAnalogConfig : this.manager.fallbackLeftTriggerAnalogConfig);
      this.keys[8].SetConfig((UnityEngine.Object) rig != (UnityEngine.Object) null ? rig.leftTriggerAnalogConfig : this.manager.fallbackLeftTriggerAnalogConfig);
      this.keys[7].SetConfig((UnityEngine.Object) rig != (UnityEngine.Object) null ? rig.rightTriggerAnalogConfig : this.manager.fallbackRightTriggerAnalogConfig);
      this.keys[9].SetConfig((UnityEngine.Object) rig != (UnityEngine.Object) null ? rig.rightTriggerAnalogConfig : this.manager.fallbackRightTriggerAnalogConfig);
    }

    public void ConnectToJoy(int internalJoyId, string joyName)
    {
      this.profile = (GamepadProfile) null;
      this.isActivated = false;
      this.profile = (GamepadProfile) null;
      this.isBlocked = false;
      if (internalJoyId >= 0)
      {
        this.internalJoyId = internalJoyId;
        this.internalJoyName = joyName;
        this.isConnected = true;
      }
      else
        this.isConnected = false;
      for (int axisId = 0; axisId < this.internalAxes.Length; ++axisId)
        this.internalAxes[axisId].ConnectToHardwareAxis(internalJoyId, axisId);
      for (int keyId = 0; keyId < this.internalKeys.Length; ++keyId)
        this.internalKeys[keyId].ConnectToHardwareKey(internalJoyId, keyId);
      this.Reset();
    }

    public void OnDisconnect() => this.ConnectToJoy(-1, string.Empty);

    public void OnActivate(int slot)
    {
      this.slot = slot;
      this.isActivated = true;
      this.Reset();
    }

    public void OnDisactivate()
    {
      this.isActivated = false;
      this.Reset();
    }

    public GamepadProfile GetProfile() => this.profile;

    public void SetProfile(GamepadProfile profile)
    {
      this.profile = profile;
      this.leftStick.ConnectToJoy(profile?.leftStick);
      this.rightStick.ConnectToJoy(profile?.rightStick);
      this.dpad.ConnectToJoy(profile?.dpad);
      for (int id = 0; id < this.keys.Length; ++id)
        this.keys[id].ConnectToJoy(profile?.GetKeySource(id));
      this.Reset();
    }

    public void Reset()
    {
      this.leftStick.Reset();
      this.rightStick.Reset();
      this.dpad.Reset();
      for (int index = 0; index < this.keys.Length; ++index)
        this.keys[index].Reset();
      for (int index = 0; index < this.internalAxes.Length; ++index)
        this.internalAxes[index].Reset();
      for (int index = 0; index < this.internalKeys.Length; ++index)
        this.internalKeys[index].Reset();
    }

    public bool GetKey(GamepadManager.GamepadKey key) => this.keys[(int) key].GetDigital();

    public bool GetKeyDown(GamepadManager.GamepadKey key) => this.keys[(int) key].GetDigitalDown();

    public bool GetKeyUp(GamepadManager.GamepadKey key) => this.keys[(int) key].GetDigitalUp();

    public float GetKeyAnalog(GamepadManager.GamepadKey key) => this.keys[(int) key].GetAnalog();

    public Vector2 GetStickVec(GamepadManager.GamepadStick s) => this.GetStick(s).GetVector();

    public Dir GetStickDir8(GamepadManager.GamepadStick s) => this.GetStick(s).GetDir8();

    public Dir GetStickDir4(GamepadManager.GamepadStick s) => this.GetStick(s).GetDir4();

    public Dir GetStickDir(GamepadManager.GamepadStick s) => this.GetStick(s).GetDir();

    public JoystickState GetStick(GamepadManager.GamepadStick s)
    {
      if (s == GamepadManager.GamepadStick.LeftAnalog)
        return this.leftStick.state;
      return s == GamepadManager.GamepadStick.RightAnalog ? this.rightStick.state : this.dpad.state;
    }

    public bool GetInternalKeyState(int keyId)
    {
      return keyId >= 0 && keyId < this.internalKeys.Length && this.internalKeys[keyId].GetState();
    }

    public float GetInternalAxisAnalog(int axisId)
    {
      return axisId < 0 || axisId >= this.internalAxes.Length ? 0.0f : this.internalAxes[axisId].GetVal();
    }

    public int GetInternalAxisDigital(int axisId)
    {
      return axisId < 0 || axisId >= this.internalAxes.Length ? 0 : this.internalAxes[axisId].GetDigital();
    }

    public bool IsInternalAxisFullyAnalog(int axisId)
    {
      return axisId >= 0 && axisId < this.internalAxes.Length && this.internalAxes[axisId].IsFullyAnalog();
    }

    public bool AnyInternalKeyOrAxisPressed()
    {
      return this.AnyInternalKeyPressed() || this.AnyInternalAxisPressed();
    }

    public bool AnyInternalKeyPressed()
    {
      for (int index = 0; index < this.internalKeys.Length; ++index)
      {
        if (this.internalKeys[index].GetState())
          return true;
      }
      return false;
    }

    public bool AnyInternalAxisPressed()
    {
      for (int index = 0; index < this.internalAxes.Length; ++index)
      {
        if (this.internalAxes[index].GetDigital() != 0)
          return true;
      }
      return false;
    }

    public int GetPressedInternalKey(int start = 0)
    {
      for (int pressedInternalKey = start; pressedInternalKey < this.internalKeys.Length; ++pressedInternalKey)
      {
        if (this.internalKeys[pressedInternalKey].GetState())
          return pressedInternalKey;
      }
      return -1;
    }

    public int GetPressedInternalAxis(out bool positiveSide, int start = 0)
    {
      for (int pressedInternalAxis = start; pressedInternalAxis < this.internalAxes.Length; ++pressedInternalAxis)
      {
        int digital = this.internalAxes[pressedInternalAxis].GetDigital();
        if (digital != 0)
        {
          positiveSide = digital > 0;
          return pressedInternalAxis;
        }
      }
      positiveSide = false;
      return -1;
    }

    public void Update()
    {
      if (this.IsConnected())
      {
        for (int index = 0; index < this.internalKeys.Length; ++index)
          this.internalKeys[index].Update();
        for (int index = 0; index < this.internalAxes.Length; ++index)
          this.internalAxes[index].Update();
      }
      this.leftStick.Update();
      this.rightStick.Update();
      this.dpad.Update();
      for (int index = 0; index < this.keys.Length; ++index)
        this.keys[index].Update();
    }

    public void ApplyGamepadState(GamepadManager.Gamepad g)
    {
      if (g == null)
        return;
      this.leftStick.state.ApplyState(g.leftStick.state);
      this.rightStick.state.ApplyState(g.rightStick.state);
      this.dpad.state.ApplyState(g.dpad.state);
      for (int index = 0; index < this.keys.Length; ++index)
      {
        this.keys[index].SetDigital(g.keys[index].GetDigitalRaw());
        this.keys[index].SetAnalog(g.keys[index].GetAnalogRaw());
      }
    }

    public class JoyState
    {
      private GamepadManager.Gamepad gamepad;
      public JoystickState state;
      private bool isConnectedToHardware;
      private int srcAxisIdL;
      private int srcAxisIdR;
      private int srcAxisIdU;
      private int srcAxisIdD;
      private bool srcAxisFlipL;
      private bool srcAxisFlipR;
      private bool srcAxisFlipU;
      private bool srcAxisFlipD;
      private int srcKeyU;
      private int srcKeyR;
      private int srcKeyD;
      private int srcKeyL;

      public JoyState(GamepadManager.Gamepad gamepad, JoystickConfig config)
      {
        this.gamepad = gamepad;
        this.state = new JoystickState(config);
        this.isConnectedToHardware = false;
      }

      public void SetConfig(JoystickConfig config) => this.state.SetConfig(config);

      public void Reset() => this.state.Reset();

      public void Update()
      {
        this.ReadHardwareState();
        this.state.Update();
      }

      private float GetCompositeAnalogVal(
        int posAxisId,
        bool posFlip,
        int negAxisId,
        bool negFlip)
      {
        if (posAxisId >= 0 && posAxisId == negAxisId)
        {
          float internalAxisAnalog = this.gamepad.GetInternalAxisAnalog(posAxisId);
          return !posFlip ? internalAxisAnalog : -internalAxisAnalog;
        }
        float num1 = this.gamepad.GetInternalAxisAnalog(posAxisId);
        if (posFlip)
          num1 = -num1;
        float num2 = this.gamepad.GetInternalAxisAnalog(negAxisId);
        if (negFlip)
          num2 = -num2;
        return Mathf.Clamp(num1, 0.0f, 1f) + Mathf.Clamp(num2, -1f, 0.0f);
      }

      private void ReadHardwareState()
      {
        if (!this.isConnectedToHardware)
          return;
        Vector2 zero = Vector2.zero with
        {
          x = this.GetCompositeAnalogVal(this.srcAxisIdR, this.srcAxisFlipR, this.srcAxisIdL, this.srcAxisFlipL),
          y = this.GetCompositeAnalogVal(this.srcAxisIdU, this.srcAxisFlipU, this.srcAxisIdD, this.srcAxisFlipD)
        };
        bool digiU = this.srcKeyU >= 0 && this.gamepad.GetInternalKeyState(this.srcKeyU);
        bool digiD = this.srcKeyD >= 0 && this.gamepad.GetInternalKeyState(this.srcKeyD);
        bool digiR = this.srcKeyR >= 0 && this.gamepad.GetInternalKeyState(this.srcKeyR);
        bool digiL = this.srcKeyL >= 0 && this.gamepad.GetInternalKeyState(this.srcKeyL);
        this.state.ApplyClampedVec(zero, JoystickConfig.ClampMode.Square);
        this.state.ApplyDigital(digiU, digiR, digiD, digiL);
      }

      public void ConnectToJoy(GamepadProfile.JoystickSource joySrc)
      {
        this.isConnectedToHardware = joySrc != null;
        if (joySrc != null)
        {
          this.srcAxisIdL = joySrc.keyL.axisId;
          this.srcAxisFlipL = !joySrc.keyL.axisSign;
          this.srcAxisIdR = joySrc.keyR.axisId;
          this.srcAxisFlipR = !joySrc.keyR.axisSign;
          this.srcAxisIdU = joySrc.keyU.axisId;
          this.srcAxisFlipU = !joySrc.keyU.axisSign;
          this.srcAxisIdD = joySrc.keyD.axisId;
          this.srcAxisFlipD = !joySrc.keyD.axisSign;
          this.srcKeyL = joySrc.keyL.keyId;
          this.srcKeyR = joySrc.keyR.keyId;
          this.srcKeyU = joySrc.keyU.keyId;
          this.srcKeyD = joySrc.keyD.keyId;
        }
        this.Reset();
      }

      public void SyncJoyState(JoystickStateBinding bind, InputRig rig)
      {
        bind.SyncJoyState(this.state, rig);
      }
    }

    public class KeyState
    {
      private GamepadManager.Gamepad gamepad;
      private bool isTrigger;
      private AnalogConfig analogConfig;
      public bool isConnectedToHardware;
      private float frAnalog;
      private bool frDigital;
      private float analogCur;
      private float analogRawCur;
      private bool digiCurRaw;
      private bool digiCur;
      private bool digiPrev;
      private int srcAxisId;
      private int srcKeyId;
      private bool srcAxisSign;

      public KeyState(GamepadManager.Gamepad gamepad, bool isTrigger, AnalogConfig analogConfig = null)
      {
        this.gamepad = gamepad;
        this.isTrigger = isTrigger;
        this.analogConfig = analogConfig;
        this.isConnectedToHardware = false;
        this.Reset();
      }

      public void SetConfig(AnalogConfig config) => this.analogConfig = config;

      public void SetDigital(bool state)
      {
        if (!state)
          return;
        this.frDigital = true;
      }

      public void SetAnalog(float val)
      {
        if ((double) val <= (double) this.frAnalog)
          return;
        this.frAnalog = Mathf.Clamp01(val);
      }

      public bool GetDigitalRaw() => this.digiCurRaw;

      public bool GetDigital() => this.digiCur;

      public bool GetDigitalDown() => this.digiCur && !this.digiPrev;

      public bool GetDigitalUp() => !this.digiCur && this.digiPrev;

      public float GetAnalog() => this.analogCur;

      public float GetAnalogRaw() => this.analogRawCur;

      public bool IsTrigger() => this.isTrigger;

      public void Reset()
      {
        this.analogCur = 0.0f;
        this.analogRawCur = 0.0f;
        this.digiCur = false;
        this.digiPrev = false;
        this.digiCurRaw = false;
        this.frAnalog = 0.0f;
        this.frDigital = false;
      }

      public void Update()
      {
        this.ReadHardwareState();
        this.digiPrev = this.digiCur;
        this.digiCurRaw = this.frDigital;
        this.analogRawCur = this.frAnalog;
        this.frAnalog = 0.0f;
        this.frDigital = false;
        if (this.analogConfig != null)
        {
          this.analogCur = this.analogConfig.GetAnalogVal(this.digiCurRaw ? 1f : this.analogRawCur);
          this.digiCur = this.digiCurRaw || this.analogConfig.GetDigitalVal(this.analogRawCur, this.digiPrev);
        }
        else
        {
          this.analogCur = this.digiCurRaw ? 1f : this.analogRawCur;
          this.digiCur = this.digiCurRaw || (double) this.analogRawCur > 0.5;
        }
      }

      private void ReadHardwareState()
      {
        if (!this.isConnectedToHardware)
          return;
        bool state = this.srcKeyId >= 0 && this.gamepad.GetInternalKeyState(this.srcKeyId);
        float val = 0.0f;
        if (this.srcAxisId >= 0)
        {
          float internalAxisAnalog = this.gamepad.GetInternalAxisAnalog(this.srcAxisId);
          val = Mathf.Clamp01(this.srcAxisSign ? internalAxisAnalog : -internalAxisAnalog);
        }
        this.SetAnalog(val);
        this.SetDigital(state);
      }

      public void ConnectToJoy(GamepadProfile.KeySource src)
      {
        this.isConnectedToHardware = src != null;
        this.srcAxisId = -1;
        this.srcKeyId = -1;
        if (src != null)
        {
          this.srcKeyId = src.keyId;
          this.srcAxisId = src.axisId;
          this.srcAxisSign = src.axisSign;
        }
        this.Reset();
      }

      public void SyncDigital(DigitalBinding bind, InputRig rig)
      {
        if (!this.GetDigital())
          return;
        bind.Sync(true, rig);
      }

      public void SyncAnalog(AxisBinding bind, InputRig rig)
      {
        bind.SyncFloat(this.GetAnalog(), InputRig.InputSource.Analog, rig);
        bind.SyncFloat(this.GetDigitalRaw() ? 1f : 0.0f, InputRig.InputSource.Digital, rig);
      }
    }

    private class InternalKeyState
    {
      private KeyCode key;
      public bool stateCur;
      public bool statePrev;
      public bool isReadyToUse;

      public InternalKeyState()
      {
        this.isReadyToUse = false;
        this.stateCur = false;
        this.stateCur = false;
        this.key = KeyCode.None;
      }

      public bool GetState() => this.isReadyToUse && this.stateCur;

      public void Reset()
      {
        this.stateCur = this.statePrev = false;
        this.isReadyToUse = false;
      }

      public void Update()
      {
        this.statePrev = this.stateCur;
        this.ReadHardwareState();
        if (this.isReadyToUse || this.stateCur)
          return;
        this.isReadyToUse = true;
      }

      private void ReadHardwareState()
      {
        this.stateCur = this.key != KeyCode.None && Input.GetKey(this.key);
      }

      public void ConnectToHardwareKey(int joyId, int keyId)
      {
        this.key = GamepadManager.GetJoyKeyCode(joyId, keyId);
        this.Reset();
      }
    }

    private class InternalAxisState
    {
      private string axisName;
      public float valCur;
      public float valPrev;
      public bool isReadyToUse;
      public bool trueAnalogRange;

      public InternalAxisState()
      {
        this.isReadyToUse = false;
        this.valCur = this.valPrev = 0.0f;
        this.axisName = string.Empty;
        this.trueAnalogRange = false;
      }

      public float GetVal() => !this.isReadyToUse ? 0.0f : this.valCur;

      public int GetDigital()
      {
        if (!this.isReadyToUse || (double) Mathf.Abs(this.valCur) <= 0.5)
          return 0;
        return (double) this.valCur <= 0.0 ? -1 : 1;
      }

      public void Reset()
      {
        this.valCur = this.valPrev = 0.0f;
        this.isReadyToUse = false;
        this.trueAnalogRange = false;
      }

      public void Update()
      {
        this.valPrev = this.valCur;
        this.ReadHardwareState();
        if (this.isReadyToUse || (double) Mathf.Abs(this.valCur) >= 0.10000000149011612)
          return;
        this.isReadyToUse = true;
      }

      public void SetVal(float v)
      {
        this.valCur = v;
        if (this.trueAnalogRange || (double) Mathf.Abs(v) <= 0.0099999997764825821 || (double) Mathf.Abs(v) >= 0.99000000953674316)
          return;
        this.trueAnalogRange = true;
      }

      private void ReadHardwareState()
      {
        this.SetVal(string.IsNullOrEmpty(this.axisName) ? 0.0f : Input.GetAxisRaw(this.axisName));
      }

      public void ConnectToHardwareAxis(int joyId, int axisId)
      {
        this.axisName = GamepadManager.GetJoyAxisName(joyId, axisId);
        this.Reset();
      }

      public bool IsFullyAnalog() => this.trueAnalogRange;
    }
  }
}

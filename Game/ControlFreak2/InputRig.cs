// Decompiled with JetBrains decompiler
// Type: ControlFreak2.InputRig
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using ControlFreak2.Internal;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

#nullable disable
namespace ControlFreak2;

public class InputRig : ComponentBase, IBindingContainer
{
  public const string CF_EMPTY_AXIS = "cfEmpty";
  public const string CF_SCROLL_WHEEL_X_AXIS = "cfScroll0";
  public const string CF_SCROLL_WHEEL_Y_AXIS = "cfScroll1";
  public const string CF_MOUSE_DELTA_X_AXIS = "cfMouseX";
  public const string CF_MOUSE_DELTA_Y_AXIS = "cfMouseY";
  public const string DEFAULT_LEFT_STICK_NAME = "LeftStick";
  public const string DEFAULT_RIGHT_STICK_NAME = "RightStick";
  public const string DEFAULT_VERT_SCROLL_WHEEL_NAME = "Mouse ScrollWheel";
  public const string DEFAULT_HORZ_SCROLL_WHEEL_NAME = "Mouse ScrollWheel Secondary";
  public static bool _globalInput = true;
  public static bool reset = true;
  public bool autoActivate = true;
  public bool overrideActiveRig = true;
  public bool hideWhenDisactivated = true;
  public bool disableWhenDisactivated;
  public bool hideWhenTouchScreenIsUnused = true;
  public float hideWhenTouchScreenIsUnusedDelay;
  public bool hideWhenGamepadIsActivated = true;
  public float hideWhenGamepadIsActivatedDelay;
  public float fingerRadiusInCm = 0.25f;
  public bool swipeOverFromNothing;
  public float controlBaseAlphaAnimDuration = 0.5f;
  public float animatorMaxAnimDuration = 0.2f;
  public float ninetyDegTurnMouseDelta = 500f;
  public float ninetyDegTurnTouchSwipeInCm = 4f;
  public float ninetyDegTurnAnalogDuration = 0.75f;
  public float virtualScreenDiameterInches = 4f;
  public int scrollStepsPerNinetyDegTurn = 10;
  public const float TOUCH_SMOOTHING_MAX_TIME = 0.1f;
  [NonSerialized]
  private float elapsedSinceLastTouch;
  [NonSerialized]
  private bool touchControlsSleeping;
  public InputRig.VirtualJoystickConfigCollection joysticks;
  public InputRig.AxisConfigCollection axes;
  public List<KeyCode> keyboardBlockedCodes;
  [NonSerialized]
  private BitArray keysPrev;
  [NonSerialized]
  private BitArray keysCur;
  [NonSerialized]
  private BitArray keysNext;
  [NonSerialized]
  private BitArray keysMuted;
  [NonSerialized]
  private BitArray keysBlocked;
  [NonSerialized]
  private bool keysNextSomeDown;
  [NonSerialized]
  private bool keysNextSomeOn;
  [NonSerialized]
  private bool keysCurSomeOn;
  [NonSerialized]
  private bool keysCurSomeDown;
  public JoystickConfig dpadConfig;
  public JoystickConfig leftStickConfig;
  public JoystickConfig rightStickConfig;
  public AnalogConfig leftTriggerAnalogConfig;
  public AnalogConfig rightTriggerAnalogConfig;
  public InputRig.GamepadConfig[] gamepads;
  public InputRig.GamepadConfig anyGamepad;
  public InputRig.RigSwitchCollection rigSwitches;
  public InputRig.AutomaticInputConfigCollection autoInputList;
  [NonSerialized]
  private List<TouchControl> touchControls;
  public InputRig.TiltConfig tilt;
  public InputRig.MouseConfig mouseConfig;
  public InputRig.ScrollWheelState scrollWheel;
  private FixedTimeStepController fixedTimeStep;
  private const float MAX_DELTA_TIME = 0.2f;
  private const float DELTA_TIME_SMOOTHING_FACTOR = 0.1f;
  private const float DELTA_TIME_SMOOTHING_TIME = 1f;
  private const int FIXED_FPS = 120;
  private bool touchControlsHidden;
  private float analogToEmuMouseScale;
  private float analogToUniversalScale;
  private float analogToRawDeltaScale;
  private float scrollToEmuMouseScale;
  private float scrollToUniversalScale;
  private float mousePointsToUniversalScale;
  private float touchPixelsToEmuMouseScale;
  private float touchPixelsToUniversalScale;
  private int storedHorzRes;
  private int storedVertRes;
  private float storedDPCM;
  private const int MAX_EMU_TOUCHES = 8;
  private List<InputRig.EmulatedTouchState> emuTouches;
  private List<InputRig.EmulatedTouchState> emuTouchesOrdered;
  private InputRig.Touch[] emuOutputTouches;
  private bool emuOutputTouchesDirty;

  public event Action onSwitchesChanged;

  public event Action onAddExtraInput;

  public static event Action onAddExtraInputToActiveRig;

  public static bool globalInput
  {
    get => InputRig._globalInput;
    set
    {
      if (InputRig._globalInput && !value)
      {
        InputRig.reset = true;
        if ((UnityEngine.Object) CF2Input.activeRig != (UnityEngine.Object) null)
        {
          CF2Input.activeRig.ResetState();
          CF2Input.activeRig.MuteUntilRelease();
          CF2Input.activeRig.Update();
        }
      }
      InputRig._globalInput = value;
    }
  }

  public void OnActivateRig()
  {
    if (!this.hideWhenDisactivated)
      return;
    this.ShowOrHideTouchControls(true, false);
  }

  public void OnDisactivateRig()
  {
    if (this.disableWhenDisactivated)
    {
      this.gameObject.CustomActive(false);
    }
    else
    {
      if (!this.hideWhenDisactivated)
        return;
      this.ShowOrHideTouchControls(false, false);
    }
  }

  public bool TriggerButtonByEnum(InputRig.NamedConfigEnum configEnum, bool pressed = true)
  {
    int num = (int) configEnum;
    for (int index = 0; index < this.axes.list.Count; ++index)
    {
      InputRig.AxisConfig axisConfig = this.axes.list[index];
      if (axisConfig.Enum == num)
      {
        axisConfig.SetDigital(pressed);
        return true;
      }
    }
    return false;
  }

  public InputRig() => this.BasicConstructor();

  public void PreAdd(string inputName, KeyCode keyCode, KeyCode keyCode2 = KeyCode.None)
  {
    this.axes.list.Add(InputRig.AxisConfig.CreateDigital(inputName, keyCode, keyCode2));
  }

  private void BasicConstructor()
  {
    this.fixedTimeStep = new FixedTimeStepController(120);
    this.ninetyDegTurnMouseDelta = 500f;
    this.ninetyDegTurnTouchSwipeInCm = 4f;
    this.ninetyDegTurnAnalogDuration = 0.75f;
    this.virtualScreenDiameterInches = 4f;
    this.hideWhenDisactivated = true;
    this.hideWhenTouchScreenIsUnused = true;
    this.hideWhenTouchScreenIsUnusedDelay = 10f;
    this.hideWhenGamepadIsActivated = true;
    this.hideWhenGamepadIsActivatedDelay = 5f;
    this.rigSwitches = new InputRig.RigSwitchCollection(this);
    this.InitEmuTouches();
    this.touchControls = new List<TouchControl>(32 /*0x20*/);
    int length = CFUtils.GetEnumMaxValue(typeof (KeyCode)) + 1;
    this.keysCur = new BitArray(length);
    this.keysPrev = new BitArray(length);
    this.keysNext = new BitArray(length);
    this.keysBlocked = new BitArray(length);
    this.keysMuted = new BitArray(length);
    this.joysticks = new InputRig.VirtualJoystickConfigCollection(this, 1);
    this.axes = new InputRig.AxisConfigCollection(this, 16 /*0x10*/);
    this.axes.list.Clear();
    this.axes.list.Add(InputRig.AxisConfig.CreateSignedAnalog("Horizontal", KeyCode.D, KeyCode.A));
    this.axes.list.Add(InputRig.AxisConfig.CreateSignedAnalog("Vertical", KeyCode.W, KeyCode.S));
    this.axes.list.Add(InputRig.AxisConfig.CreateDelta("Mouse X", KeyCode.None, KeyCode.None));
    this.axes.list.Add(InputRig.AxisConfig.CreateDelta("Mouse Y", KeyCode.None, KeyCode.None));
    this.axes.list.Add(InputRig.AxisConfig.CreateScrollWheel("Mouse ScrollWheel", KeyCode.None, KeyCode.None));
    this.axes.list.Add(InputRig.AxisConfig.CreateScrollWheel("Mouse ScrollWheel Secondary", KeyCode.None, KeyCode.None));
    this.axes.list.Add(InputRig.AxisConfig.CreateDigital("Fire1", KeyCode.LeftShift));
    this.axes.list.Add(InputRig.AxisConfig.CreateDigital("Fire2", KeyCode.LeftControl));
    this.axes.list.Add(InputRig.AxisConfig.CreateDigital("Jump", KeyCode.Space));
    this.keyboardBlockedCodes = new List<KeyCode>(16 /*0x10*/);
    this.dpadConfig = new JoystickConfig();
    this.dpadConfig.stickMode = JoystickConfig.StickMode.Digital8;
    this.dpadConfig.analogDeadZone = 0.3f;
    this.dpadConfig.angularMagnet = 0.0f;
    this.dpadConfig.digitalDetectionMode = JoystickConfig.DigitalDetectionMode.Joystick;
    this.leftStickConfig = new JoystickConfig();
    this.leftStickConfig.stickMode = JoystickConfig.StickMode.Analog;
    this.leftStickConfig.analogDeadZone = 0.3f;
    this.leftStickConfig.analogEndZone = 0.7f;
    this.leftStickConfig.angularMagnet = 0.5f;
    this.leftStickConfig.digitalDetectionMode = JoystickConfig.DigitalDetectionMode.Joystick;
    this.rightStickConfig = new JoystickConfig();
    this.rightStickConfig.stickMode = JoystickConfig.StickMode.Analog;
    this.rightStickConfig.analogDeadZone = 0.3f;
    this.rightStickConfig.analogEndZone = 0.7f;
    this.rightStickConfig.angularMagnet = 0.5f;
    this.rightStickConfig.digitalDetectionMode = JoystickConfig.DigitalDetectionMode.Joystick;
    this.leftTriggerAnalogConfig = new AnalogConfig();
    this.leftTriggerAnalogConfig.analogDeadZone = 0.2f;
    this.rightTriggerAnalogConfig = new AnalogConfig();
    this.rightTriggerAnalogConfig.analogDeadZone = 0.2f;
    this.anyGamepad = new InputRig.GamepadConfig(this);
    this.gamepads = new InputRig.GamepadConfig[4];
    for (int index = 0; index < this.gamepads.Length; ++index)
      this.gamepads[index] = new InputRig.GamepadConfig(this);
    this.anyGamepad.enabled = true;
    this.anyGamepad.leftStickStateBinding.horzAxisBinding.AddTarget().SetSingleAxis("Horizontal", false);
    this.anyGamepad.leftStickStateBinding.vertAxisBinding.AddTarget().SetSingleAxis("Vertical", false);
    this.anyGamepad.leftStickStateBinding.enabled = true;
    this.anyGamepad.leftStickStateBinding.horzAxisBinding.enabled = true;
    this.anyGamepad.leftStickStateBinding.vertAxisBinding.enabled = true;
    this.anyGamepad.rightStickStateBinding.horzAxisBinding.AddTarget().SetSingleAxis("Mouse X", false);
    this.anyGamepad.rightStickStateBinding.vertAxisBinding.AddTarget().SetSingleAxis("Mouse Y", false);
    this.anyGamepad.rightStickStateBinding.enabled = true;
    this.anyGamepad.rightStickStateBinding.horzAxisBinding.enabled = true;
    this.anyGamepad.rightStickStateBinding.vertAxisBinding.enabled = true;
    this.anyGamepad.dpadStateBinding.horzAxisBinding.AddTarget().SetSingleAxis("Horizontal", false);
    this.anyGamepad.dpadStateBinding.vertAxisBinding.AddTarget().SetSingleAxis("Vertical", false);
    this.anyGamepad.dpadStateBinding.enabled = true;
    this.anyGamepad.dpadStateBinding.horzAxisBinding.enabled = true;
    this.anyGamepad.dpadStateBinding.vertAxisBinding.enabled = true;
    this.anyGamepad.digiFaceDownBinding.enabled = true;
    this.anyGamepad.digiFaceDownBinding.AddAxis().SetAxis("Fire1", true);
    this.anyGamepad.digiFaceRightBinding.enabled = true;
    this.anyGamepad.digiFaceRightBinding.AddAxis().SetAxis("Jump", true);
    this.anyGamepad.digiFaceLeftBinding.enabled = true;
    this.anyGamepad.digiFaceLeftBinding.AddAxis().SetAxis("Fire2", true);
    this.anyGamepad.digiFaceUpBinding.enabled = true;
    this.anyGamepad.digiFaceUpBinding.AddAxis().SetAxis("Fire3", true);
    this.anyGamepad.digiR1Binding.enabled = true;
    this.anyGamepad.digiR1Binding.AddAxis().SetAxis("Fire1", true);
    this.anyGamepad.digiR2Binding.enabled = true;
    this.anyGamepad.digiR2Binding.AddAxis().SetAxis("Fire1", true);
    this.anyGamepad.digiL1Binding.enabled = true;
    this.anyGamepad.digiL1Binding.AddAxis().SetAxis("Fire2", true);
    this.anyGamepad.digiL2Binding.enabled = true;
    this.anyGamepad.digiL2Binding.AddAxis().SetAxis("Fire2", true);
    this.tilt = new InputRig.TiltConfig(this);
    this.mouseConfig = new InputRig.MouseConfig(this);
    this.scrollWheel = new InputRig.ScrollWheelState(this);
    this.autoInputList = new InputRig.AutomaticInputConfigCollection(this);
  }

  protected override void OnInitComponent()
  {
    this.autoInputList.SetRig(this);
    this.ResetState();
    this.ResetAllSwitches(true);
    this.InvalidateBlockedKeys();
  }

  protected override void OnDestroyComponent()
  {
    if (this.touchControls == null)
      return;
    int count = this.touchControls.Count;
    for (int index = 0; index < count; ++index)
    {
      TouchControl touchControl = this.touchControls[index];
      if ((UnityEngine.Object) touchControl != (UnityEngine.Object) null)
        touchControl.SetRig((InputRig) null);
    }
  }

  protected override void OnEnableComponent()
  {
    if (this.autoActivate && ((UnityEngine.Object) CF2Input.activeRig == (UnityEngine.Object) null || this.overrideActiveRig))
      CF2Input.activeRig = this;
    EventSystem eventSystem = EventSystem.current;
    if ((UnityEngine.Object) eventSystem == (UnityEngine.Object) null)
      eventSystem = UnityEngine.Object.FindObjectOfType<EventSystem>();
    if ((UnityEngine.Object) eventSystem != (UnityEngine.Object) null)
    {
      MonoBehaviour component = (MonoBehaviour) eventSystem.GetComponent<StandaloneInputModule>();
      if ((UnityEngine.Object) component != (UnityEngine.Object) null && component.enabled)
        component.enabled = false;
    }
    this.fixedTimeStep.Reset();
    this.ResetState();
    this.MuteUntilRelease();
    if (CFUtils.editorStopped)
      return;
    CF2Input.onMobileModeChange += new Action(this.OnMobileModeChange);
    CFCursor.onLockStateChange += new Action(this.OnCursorLockStateChange);
  }

  protected override void OnDisableComponent()
  {
    if ((UnityEngine.Object) CF2Input.activeRig == (UnityEngine.Object) this)
      CF2Input.activeRig = (InputRig) null;
    this.ResetState();
    if (CFUtils.editorStopped)
      return;
    CF2Input.onMobileModeChange -= new Action(this.OnMobileModeChange);
    CFCursor.onLockStateChange -= new Action(this.OnCursorLockStateChange);
  }

  private void OnMobileModeChange() => this.SyncDisablingConditions(false);

  private void OnCursorLockStateChange() => this.SyncDisablingConditions(false);

  private void OnApplicationPause(bool paused)
  {
    int count = this.touchControls.Count;
    for (int index = 0; index < count; ++index)
    {
      TouchControl touchControl = this.touchControls[index];
      if ((UnityEngine.Object) touchControl != (UnityEngine.Object) null)
        touchControl.ReleaseAllTouches();
    }
  }

  private void Update()
  {
    this.fixedTimeStep.Update(CFUtils.realDeltaTimeClamped);
    if (!this.IsInitialized)
      return;
    if (InputRig.reset)
    {
      InputRig.reset = false;
      this.ResetState();
      this.MuteUntilRelease();
    }
    if (!InputRig.globalInput || !IInputProxyBase.IsActive)
      return;
    this.UpdateConfigs();
  }

  public void ResetState()
  {
    if (!this.IsInitialized)
      return;
    this.tilt.Reset();
    this.mouseConfig.Reset();
    this.scrollWheel.Reset();
    this.ResetEmuTouches();
    this.joysticks.ResetAll();
    this.axes.ResetAll();
    this.MuteUntilRelease();
    this.keysCur.SetAll(false);
    this.keysPrev.SetAll(false);
    this.keysNext.SetAll(false);
    this.keysMuted.SetAll(true);
    this.keysCurSomeDown = false;
    this.keysCurSomeOn = false;
    this.keysNextSomeDown = false;
    this.keysNextSomeOn = false;
    this.InvalidateBlockedKeys();
    for (int index = 0; index < this.touchControls.Count; ++index)
    {
      TouchControl touchControl = this.touchControls[index];
      if ((UnityEngine.Object) touchControl != (UnityEngine.Object) null)
        touchControl.ResetControl();
    }
  }

  public void MuteUntilRelease()
  {
    this.axes.MuteAllUntilRelease();
    this.keysPrev.SetAll(false);
    this.keysCur.SetAll(false);
    this.keysMuted.SetAll(true);
  }

  private void UpdateConfigs()
  {
    this.CheckResolution();
    if (!this.touchControlsSleeping)
    {
      float num = -1f;
      if (this.hideWhenTouchScreenIsUnused)
        num = this.hideWhenTouchScreenIsUnusedDelay;
      if (this.hideWhenGamepadIsActivated && (UnityEngine.Object) GamepadManager.activeManager != (UnityEngine.Object) null && GamepadManager.activeManager.GetActiveGamepadCount() > 0)
      {
        if ((double) num < 0.0)
          num = this.hideWhenGamepadIsActivatedDelay;
        else if ((double) this.hideWhenGamepadIsActivatedDelay < (double) num)
          num = this.hideWhenGamepadIsActivatedDelay;
      }
      if ((double) num > 0.0)
      {
        this.elapsedSinceLastTouch += CFUtils.realDeltaTimeClamped;
        if ((double) this.elapsedSinceLastTouch > (double) num)
          this.PutTouchControlsToSleep();
      }
    }
    else if (!this.hideWhenTouchScreenIsUnused && this.hideWhenGamepadIsActivated && (UnityEngine.Object) GamepadManager.activeManager != (UnityEngine.Object) null && GamepadManager.activeManager.GetActiveGamepadCount() == 0)
      this.WakeTouchControlsUp();
    this.ApplySwitches(false);
    for (int index = 0; index < this.touchControls.Count; ++index)
      this.touchControls[index].UpdateControl();
    this.tilt.Update();
    this.mouseConfig.Update();
    this.scrollWheel.Update();
    this.joysticks.Update(this);
    this.axes.ApplyKeyboardInput();
    if ((UnityEngine.Object) this == (UnityEngine.Object) CF2Input.activeRig && InputRig.onAddExtraInputToActiveRig != null)
      InputRig.onAddExtraInputToActiveRig();
    if (this.onAddExtraInput != null)
      this.onAddExtraInput();
    this.autoInputList.Update(this);
    this.axes.Update(this);
    this.UpdateKeyCodes();
    this.UpdateEmuTouches();
  }

  private void UpdateKeyCodes()
  {
    BitArray keysPrev = this.keysPrev;
    this.keysPrev = this.keysCur;
    this.keysCur = this.keysNext;
    this.keysNext = keysPrev;
    this.keysNext.SetAll(false);
    this.keysMuted.And(this.keysCur);
    this.keysMuted.Not();
    this.keysCur.And(this.keysMuted);
    this.keysMuted.Not();
    this.keysCurSomeDown = this.keysNextSomeDown;
    this.keysCurSomeOn = this.keysNextSomeOn;
    this.keysNextSomeDown = false;
    this.keysNextSomeOn = false;
  }

  private void InvalidateBlockedKeys()
  {
    this.keysBlocked.SetAll(false);
    for (int index = 0; index < this.keyboardBlockedCodes.Count; ++index)
    {
      int keyboardBlockedCode = (int) this.keyboardBlockedCodes[index];
      if (keyboardBlockedCode >= 0 && keyboardBlockedCode < this.keysBlocked.Length)
        this.keysBlocked[keyboardBlockedCode] = true;
    }
  }

  public static bool GetSourceKeyState(KeyCode key)
  {
    return key != KeyCode.None && (!CF2Input.IsInMobileMode() || key < KeyCode.Mouse0 || key > KeyCode.Mouse6) && Input.GetKey(key);
  }

  public static bool IsMouseKeyCode(KeyCode key) => key >= KeyCode.Mouse0 && key <= KeyCode.Mouse6;

  public void AddControl(TouchControl c)
  {
    if (!this.CanBeUsed(false))
      return;
    this.touchControls.Add(c);
  }

  public void RemoveControl(TouchControl c)
  {
    if (!this.CanBeUsed(false) || this.touchControls == null)
      return;
    this.touchControls.Remove(c);
  }

  public List<TouchControl> GetTouchControls() => this.touchControls;

  public TouchControl FindTouchControl(string name)
  {
    return this.touchControls.Find((Predicate<TouchControl>) (x => x.name.Equals(name, StringComparison.OrdinalIgnoreCase)));
  }

  public void ShowOrHideTouchControls(bool show, bool skipAnim)
  {
    if (this.touchControlsHidden == !show)
      return;
    this.touchControlsHidden = !show;
    this.SyncDisablingConditions(skipAnim);
    if (!((UnityEngine.Object) GamepadManager.activeManager == (UnityEngine.Object) null) && GamepadManager.activeManager.GetActiveGamepadCount() != 0 || !show || !this.AreTouchControlsSleeping())
      return;
    this.WakeTouchControlsUp();
  }

  public bool AreTouchControlsHiddenManually() => this.touchControlsHidden;

  public bool AreTouchControlsSleeping() => this.touchControlsSleeping;

  public void WakeTouchControlsUp()
  {
    this.elapsedSinceLastTouch = 0.0f;
    if (!this.touchControlsSleeping)
      return;
    this.touchControlsSleeping = false;
    this.SyncDisablingConditions(false);
  }

  public void PutTouchControlsToSleep()
  {
    this.touchControlsSleeping = true;
    this.SyncDisablingConditions(false);
  }

  public bool AreTouchControlsVisible() => !this.touchControlsSleeping && !this.touchControlsHidden;

  private void SyncDisablingConditions(bool noAnim)
  {
    int count = this.touchControls.Count;
    for (int index = 0; index < count; ++index)
    {
      TouchControl touchControl = this.touchControls[index];
      if ((UnityEngine.Object) touchControl != (UnityEngine.Object) null)
        touchControl.SyncDisablingConditions(noAnim);
    }
    this.tilt.OnDisablingConditionsChange();
    this.autoInputList.OnDisablingConditionsChange();
  }

  public static bool IsTiltAvailable() => TiltState.IsAvailable();

  public bool IsTiltCalibrated() => this.tilt.tiltState.IsCalibrated();

  public void CalibrateTilt() => this.tilt.tiltState.Calibate();

  public void ResetTilt() => this.tilt.Reset();

  public bool GetSwitchState(string name, ref int cachedId, bool fallbackVal)
  {
    return this.rigSwitches.GetSwitchState(name, ref cachedId, fallbackVal);
  }

  public bool GetSwitchState(string name, bool fallbackVal)
  {
    return this.rigSwitches.GetSwitchState(name, fallbackVal);
  }

  public void SetSwitchState(string name, ref int cachedId, bool state)
  {
    this.rigSwitches.SetSwitchState(name, ref cachedId, state);
  }

  public void SetSwitchState(string name, bool state)
  {
    this.rigSwitches.SetSwitchState(name, state);
  }

  public void SetAllSwitches(bool state) => this.rigSwitches.SetAll(state);

  public void ResetSwitch(string name, ref int cachedId)
  {
    this.rigSwitches.ResetSwitch(name, ref cachedId);
  }

  public void ResetSwitch(string name) => this.rigSwitches.ResetSwitch(name);

  public void ResetAllSwitches(bool skipAnim)
  {
    this.rigSwitches.Reset();
    if (!skipAnim)
      return;
    this.ApplySwitches(true);
  }

  public bool IsSwitchDefined(string name, ref int cachedId)
  {
    return this.rigSwitches.Get(name, ref cachedId) != null;
  }

  public bool IsSwitchDefined(string name) => this.rigSwitches.Get(name) != null;

  public void ApplySwitches(bool skipAnim)
  {
    if (!this.rigSwitches.changed)
      return;
    this.SyncDisablingConditions(skipAnim);
    this.rigSwitches.changed = false;
    if (this.onSwitchesChanged == null)
      return;
    this.onSwitchesChanged();
  }

  public void ResetInputAxes() => this.MuteUntilRelease();

  public bool IsAxisDefined(string name, ref int cachedId)
  {
    return this.axes.Get(name, ref cachedId) != null;
  }

  public bool IsAxisDefined(string name) => this.axes.Get(name) != null;

  public float GetAxis(string axisName)
  {
    InputRig.AxisConfig axisConfig = this.axes.Get(axisName);
    return axisConfig == null ? 0.0f : axisConfig.GetAnalog();
  }

  public float GetAxis(string axisName, ref int cachedId)
  {
    InputRig.AxisConfig axisConfig = this.axes.Get(axisName, ref cachedId);
    return axisConfig == null ? 0.0f : axisConfig.GetAnalog();
  }

  public float GetAxisRaw(string axisName)
  {
    InputRig.AxisConfig axisConfig = this.axes.Get(axisName);
    return axisConfig == null ? 0.0f : axisConfig.GetAnalogRaw();
  }

  public float GetAxisRaw(string axisName, ref int cachedId)
  {
    InputRig.AxisConfig axisConfig = this.axes.Get(axisName, ref cachedId);
    return axisConfig == null ? 0.0f : axisConfig.GetAnalogRaw();
  }

  public bool GetButton(string axisName)
  {
    InputRig.AxisConfig axisConfig = this.axes.Get(axisName);
    return axisConfig != null && axisConfig.GetButton();
  }

  public bool GetButton(string axisName, ref int cachedId)
  {
    InputRig.AxisConfig axisConfig = this.axes.Get(axisName, ref cachedId);
    return axisConfig != null && axisConfig.GetButton();
  }

  public bool GetButtonDown(string axisName)
  {
    InputRig.AxisConfig axisConfig = this.axes.Get(axisName);
    return axisConfig != null && axisConfig.GetButtonDown();
  }

  public bool GetButtonDown(string axisName, ref int cachedId)
  {
    InputRig.AxisConfig axisConfig = this.axes.Get(axisName, ref cachedId);
    return axisConfig != null && axisConfig.GetButtonDown();
  }

  public bool GetButtonUp(string axisName)
  {
    InputRig.AxisConfig axisConfig = this.axes.Get(axisName);
    return axisConfig != null && axisConfig.GetButtonUp();
  }

  public bool GetButtonUp(string axisName, ref int cachedId)
  {
    InputRig.AxisConfig axisConfig = this.axes.Get(axisName, ref cachedId);
    return axisConfig != null && axisConfig.GetButtonUp();
  }

  public TouchButtonCDSpriteBase GetCDSprite(string axisName)
  {
    if (string.IsNullOrEmpty(axisName) || this.touchControls.Count <= 0)
      return (TouchButtonCDSpriteBase) null;
    for (int index = 0; index < this.touchControls.Count; ++index)
    {
      if (this.touchControls[index].IsBoundToAxis(axisName, this) && (UnityEngine.Object) this.touchControls[index].cdSpriteBase != (UnityEngine.Object) null)
        return this.touchControls[index].cdSpriteBase;
    }
    return (TouchButtonCDSpriteBase) null;
  }

  public bool GetKey(KeyCode keyCode)
  {
    if (keyCode < KeyCode.None || keyCode >= (KeyCode) this.keysCur.Length || !IInputProxyBase.IsActive)
      return false;
    if (this.keysCur.Get((int) keyCode))
      return true;
    return !this.keysBlocked[(int) keyCode] && (!CF2Input.IsInMobileMode() || !InputRig.IsMouseKeyCode(keyCode)) && Input.GetKey(keyCode);
  }

  public bool GetKeyDown(KeyCode keyCode)
  {
    if (keyCode < KeyCode.None || keyCode >= (KeyCode) this.keysCur.Length || !IInputProxyBase.IsActive)
      return false;
    int index = (int) keyCode;
    if (!this.keysPrev.Get(index) && this.keysCur.Get(index))
      return true;
    return !this.keysBlocked[index] && (!CF2Input.IsInMobileMode() || !InputRig.IsMouseKeyCode(keyCode)) && Input.GetKeyDown(keyCode);
  }

  public bool GetKeyUp(KeyCode keyCode)
  {
    if (keyCode < KeyCode.None || keyCode >= (KeyCode) this.keysCur.Length)
      return false;
    int index = (int) keyCode;
    if (this.keysPrev.Get(index) && !this.keysCur.Get(index))
      return true;
    return !this.keysBlocked[index] && (!CF2Input.IsInMobileMode() || !InputRig.IsMouseKeyCode(keyCode)) && Input.GetKeyUp(keyCode);
  }

  public bool GetKey(string keyName) => this.GetKey(InputRig.NameToKeyCode(keyName));

  public bool GetKeyDown(string keyName) => this.GetKeyDown(InputRig.NameToKeyCode(keyName));

  public bool GetKeyUp(string keyName) => this.GetKeyUp(InputRig.NameToKeyCode(keyName));

  public bool AnyKey() => this.keysCurSomeOn || Input.anyKey;

  public bool AnyKeyDown() => this.keysCurSomeDown || Input.anyKeyDown;

  public bool GetMouseButton(int mouseButton)
  {
    return mouseButton >= 0 && mouseButton <= 6 && this.GetKey((KeyCode) (323 + mouseButton));
  }

  public bool GetMouseButtonDown(int mouseButton)
  {
    return mouseButton >= 0 && mouseButton <= 6 && this.GetKeyDown((KeyCode) (323 + mouseButton));
  }

  public bool GetMouseButtonUp(int mouseButton)
  {
    return mouseButton >= 0 && mouseButton <= 6 && this.GetKeyUp((KeyCode) (323 + mouseButton));
  }

  public bool IsAxisAvailableOnMobile(string axisName)
  {
    for (int index = 0; index < this.touchControls.Count; ++index)
    {
      if (this.touchControls[index].IsBoundToAxis(axisName, this))
        return true;
    }
    return false;
  }

  public bool IsKeyAvailableOnMobile(KeyCode keyCode)
  {
    for (int index = 0; index < this.touchControls.Count; ++index)
    {
      if (this.touchControls[index].IsBoundToKey(keyCode, this))
        return true;
    }
    for (int index = 0; index < this.axes.list.Count; ++index)
    {
      InputRig.AxisConfig axisConfig = this.axes.list[index];
      if (axisConfig.DoesAffectKeyCode(keyCode) && this.IsAxisAvailableOnMobile(axisConfig.name))
        return true;
    }
    return false;
  }

  public bool IsTouchEmulatedOnMobile()
  {
    for (int index = 0; index < this.touchControls.Count; ++index)
    {
      if (this.touchControls[index].IsEmulatingTouches())
        return true;
    }
    return false;
  }

  public bool IsMousePositionEmulatedOnMobile()
  {
    for (int index = 0; index < this.touchControls.Count; ++index)
    {
      if (this.touchControls[index].IsEmulatingMousePosition())
        return true;
    }
    return false;
  }

  public bool IsScrollWheelEmulatedOnMobile()
  {
    if (!this.scrollWheel.vertScrollDeltaBinding.deltaBinding.enabled)
      return false;
    AxisBinding.TargetElem target = this.scrollWheel.vertScrollDeltaBinding.deltaBinding.GetTarget(0);
    return target != null && !target.separateAxes && this.IsAxisAvailableOnMobile(target.singleAxis);
  }

  public bool IsJoystickDefined(string name, ref int cachedId)
  {
    return this.joysticks.Get(name, ref cachedId) != null;
  }

  public bool IsJoystickDefined(string name) => this.joysticks.Get(name) != null;

  public JoystickState GetJoystickState(string name, ref int cachedId)
  {
    return this.joysticks.Get(name, ref cachedId)?.joystickState;
  }

  public static KeyCode MouseButtonToKey(int mouseButton)
  {
    return mouseButton < 0 || mouseButton > 6 ? KeyCode.Mouse0 : (KeyCode) (323 + mouseButton);
  }

  public int axisConfigCount => this.axes.list.Count;

  public InputRig.AxisConfig GetAxisConfig(int id)
  {
    return id < 0 || id >= this.axes.list.Count ? (InputRig.AxisConfig) null : this.axes.list[id];
  }

  public InputRig.AxisConfig GetAxisConfig(string name, ref int cachedId)
  {
    return this.axes.Get(name, ref cachedId);
  }

  public InputRig.AxisConfig GetAxisConfig(string name) => this.axes.Get(name);

  public void SetAxis(string name, ref int cachedId, float v, InputRig.InputSource source)
  {
    this.axes.Get(name, ref cachedId)?.Set(v, source);
  }

  public void SetAxisScroll(string name, ref int cachedId, int v)
  {
    this.axes.Get(name, ref cachedId)?.SetScrollDelta(v);
  }

  public void SetAxisDigital(string name, ref int cachedId, bool negSide)
  {
    this.axes.Get(name, ref cachedId)?.SetSignedDigital(!negSide);
  }

  public void SetJoystickState(string name, ref int joyId, JoystickState state)
  {
    this.joysticks.Get(name, ref joyId)?.SetState(state);
  }

  public void SetKeyCode(KeyCode keyCode)
  {
    if (keyCode == KeyCode.None)
      return;
    int index = (int) keyCode;
    this.keysNext.Set(index, true);
    if (!this.keysCur[index])
      this.keysNextSomeDown = true;
    this.keysNextSomeOn = true;
  }

  public bool GetNextFrameKeyState(KeyCode key) => this.keysNext[(int) key];

  public void RecalcPixelConversionParams() => this.CheckResolution(true);

  private void CheckResolution(bool forceRecalc = false)
  {
    float num = CFScreen.dpcm;
    if (!forceRecalc && this.storedHorzRes != 0 && this.storedHorzRes == Screen.width && this.storedVertRes == Screen.height && (double) this.storedDPCM >= 1.0 && (double) this.storedDPCM == (double) num)
      return;
    this.storedHorzRes = Screen.width;
    this.storedVertRes = Screen.height;
    this.storedDPCM = num;
    if (!Application.isMobilePlatform || (double) num <= 1.0)
      num = Mathf.Sqrt((float) (this.storedHorzRes * this.storedHorzRes + this.storedVertRes * this.storedVertRes)) / (this.virtualScreenDiameterInches * 2.54f);
    this.touchPixelsToEmuMouseScale = (double) num < 1.0 ? 0.0f : this.ninetyDegTurnMouseDelta / (this.ninetyDegTurnTouchSwipeInCm * num);
    this.mousePointsToUniversalScale = (double) this.ninetyDegTurnMouseDelta == 0.0 ? 0.0f : 1f / this.ninetyDegTurnMouseDelta;
    this.touchPixelsToUniversalScale = (double) num < 1.0 ? 0.0f : (float) (1.0 / ((double) this.ninetyDegTurnTouchSwipeInCm * (double) num));
    this.analogToEmuMouseScale = this.ninetyDegTurnMouseDelta / this.ninetyDegTurnAnalogDuration;
    this.analogToUniversalScale = 1f / this.ninetyDegTurnAnalogDuration;
    this.analogToRawDeltaScale = this.ninetyDegTurnMouseDelta / this.ninetyDegTurnAnalogDuration;
    this.scrollToEmuMouseScale = this.ninetyDegTurnMouseDelta / (float) this.scrollStepsPerNinetyDegTurn;
    this.scrollToUniversalScale = 1f / (float) this.scrollStepsPerNinetyDegTurn;
  }

  public float TransformMousePointDelta(float mousePoints, InputRig.DeltaTransformMode mode)
  {
    if (mode == InputRig.DeltaTransformMode.Universal)
      return mousePoints * this.mousePointsToUniversalScale;
    return mousePoints;
  }

  public float TransformTouchPixelDelta(float touchPix, InputRig.DeltaTransformMode mode)
  {
    if (mode == InputRig.DeltaTransformMode.Universal)
      return touchPix * this.touchPixelsToUniversalScale;
    return mode == InputRig.DeltaTransformMode.EmulateMouse ? touchPix * this.touchPixelsToEmuMouseScale : touchPix;
  }

  public float TransformNormalizedDelta(float normDelta, InputRig.DeltaTransformMode mode)
  {
    switch (mode)
    {
      case InputRig.DeltaTransformMode.Universal:
        return normDelta;
      case InputRig.DeltaTransformMode.EmulateMouse:
        return normDelta * this.ninetyDegTurnMouseDelta;
      case InputRig.DeltaTransformMode.Raw:
        return normDelta * this.ninetyDegTurnMouseDelta;
      default:
        return normDelta;
    }
  }

  public float TransformScrollDelta(float scrollDelta, InputRig.DeltaTransformMode mode)
  {
    switch (mode)
    {
      case InputRig.DeltaTransformMode.Universal:
        return scrollDelta * this.scrollToUniversalScale;
      case InputRig.DeltaTransformMode.EmulateMouse:
        return scrollDelta * this.scrollToEmuMouseScale;
      case InputRig.DeltaTransformMode.Raw:
        return scrollDelta * this.scrollToEmuMouseScale;
      default:
        return scrollDelta;
    }
  }

  public float TransformAnalogDelta(float analogVal, InputRig.DeltaTransformMode mode)
  {
    switch (mode)
    {
      case InputRig.DeltaTransformMode.Universal:
        return analogVal * this.analogToUniversalScale;
      case InputRig.DeltaTransformMode.EmulateMouse:
        return analogVal * this.analogToEmuMouseScale;
      case InputRig.DeltaTransformMode.Raw:
        return analogVal * this.analogToRawDeltaScale;
      default:
        return analogVal;
    }
  }

  public void GetSubBindingDescriptions(
    BindingDescriptionList descList,
    UnityEngine.Object undoObject,
    string parentMenuPath)
  {
    this.mouseConfig.GetSubBindingDescriptions(descList, (UnityEngine.Object) this, parentMenuPath + "Mouse/");
    this.tilt.GetSubBindingDescriptions(descList, (UnityEngine.Object) this, parentMenuPath + "Tilt/");
    this.scrollWheel.GetSubBindingDescriptions(descList, (UnityEngine.Object) this, parentMenuPath + "Mouse Scroll Wheel/");
    this.anyGamepad.GetSubBindingDescriptions(descList, (UnityEngine.Object) this, parentMenuPath + "Gamepads/Combined Gamepad/");
    for (int index = 0; index < this.gamepads.Length; ++index)
      this.gamepads[index].GetSubBindingDescriptions(descList, (UnityEngine.Object) this, $"{parentMenuPath}Gamepads/Gamepad {(index + 1).ToString()}/");
    for (int index = 0; index < this.joysticks.list.Count; ++index)
      this.joysticks.list[index].GetSubBindingDescriptions(descList, (UnityEngine.Object) this, $"{parentMenuPath}Virtual Joysticks/Joystick [{this.joysticks.list[index].name}]/");
  }

  public bool IsBoundToKey(KeyCode key, InputRig rig)
  {
    if (this.mouseConfig.IsBoundToKey(key, rig) || this.tilt.IsBoundToKey(key, rig) || this.scrollWheel.IsBoundToKey(key, rig) || this.anyGamepad.IsBoundToKey(key, rig))
      return true;
    for (int index = 0; index < this.gamepads.Length; ++index)
    {
      if (this.gamepads[index].IsBoundToKey(key, rig))
        return true;
    }
    for (int index = 0; index < this.joysticks.list.Count; ++index)
    {
      if (this.joysticks.list[index].IsBoundToKey(key, rig))
        return true;
    }
    return false;
  }

  public bool IsBoundToAxis(string axisName, InputRig rig)
  {
    if (this.mouseConfig.IsBoundToAxis(axisName, rig) || this.tilt.IsBoundToAxis(axisName, rig) || this.scrollWheel.IsBoundToAxis(axisName, rig) || this.anyGamepad.IsBoundToAxis(axisName, rig))
      return true;
    for (int index = 0; index < this.gamepads.Length; ++index)
    {
      if (this.gamepads[index].IsBoundToAxis(axisName, rig))
        return true;
    }
    for (int index = 0; index < this.joysticks.list.Count; ++index)
    {
      if (this.joysticks.list[index].IsBoundToAxis(axisName, rig))
        return true;
    }
    return false;
  }

  public bool IsEmulatingTouches()
  {
    if (this.mouseConfig.IsEmulatingTouches() || this.tilt.IsEmulatingTouches() || this.scrollWheel.IsEmulatingTouches() || this.anyGamepad.IsEmulatingTouches())
      return true;
    for (int index = 0; index < this.gamepads.Length; ++index)
    {
      if (this.gamepads[index].IsEmulatingTouches())
        return true;
    }
    for (int index = 0; index < this.joysticks.list.Count; ++index)
    {
      if (this.joysticks.list[index].IsEmulatingTouches())
        return true;
    }
    return false;
  }

  public bool IsEmulatingMousePosition()
  {
    if (this.mouseConfig.IsEmulatingMousePosition() || this.tilt.IsEmulatingMousePosition() || this.scrollWheel.IsEmulatingMousePosition() || this.anyGamepad.IsEmulatingMousePosition())
      return true;
    for (int index = 0; index < this.gamepads.Length; ++index)
    {
      if (this.gamepads[index].IsEmulatingMousePosition())
        return true;
    }
    for (int index = 0; index < this.joysticks.list.Count; ++index)
    {
      if (this.joysticks.list[index].IsEmulatingMousePosition())
        return true;
    }
    return false;
  }

  private void InitEmuTouches()
  {
    this.emuTouches = new List<InputRig.EmulatedTouchState>(8);
    this.emuTouchesOrdered = new List<InputRig.EmulatedTouchState>(8);
    for (int fingerId = 0; fingerId < 8; ++fingerId)
      this.emuTouches.Add(new InputRig.EmulatedTouchState(fingerId));
  }

  public int InternalStartEmuTouch(Vector2 pos)
  {
    for (int index = 0; index < this.emuTouches.Count; ++index)
    {
      InputRig.EmulatedTouchState emuTouch = this.emuTouches[index];
      if (!emuTouch.IsUsed())
      {
        emuTouch.Start(pos);
        return index;
      }
    }
    return -1;
  }

  public void InternalEndEmuTouch(int emuTouchId, bool cancel)
  {
    if (emuTouchId < 0 || emuTouchId >= this.emuTouches.Count)
      return;
    this.emuTouches[emuTouchId].EndTouch(cancel);
  }

  public void InternalUpdateEmuTouch(int emuTouchId, Vector2 pos)
  {
    if (emuTouchId < 0 || emuTouchId >= this.emuTouches.Count)
      return;
    this.emuTouches[emuTouchId].UpdatePos(pos);
  }

  public InputRig.Touch[] GetEmuTouchArray()
  {
    if (this.emuOutputTouchesDirty || this.emuOutputTouches == null)
    {
      if (this.emuOutputTouches == null || this.emuTouchesOrdered.Count != this.emuOutputTouches.Length)
        this.emuOutputTouches = new InputRig.Touch[this.emuTouchesOrdered.Count];
      for (int index = 0; index < this.emuTouchesOrdered.Count; ++index)
        this.emuOutputTouches[index] = this.emuTouchesOrdered[index].outputTouch;
      this.emuOutputTouchesDirty = false;
    }
    return this.emuOutputTouches;
  }

  public int GetEmuTouchCount() => this.emuTouchesOrdered.Count;

  public InputRig.Touch GetEmuTouch(int i)
  {
    return i < 0 || i >= this.emuTouchesOrdered.Count ? InputRig.Touch.Dummy : this.emuTouchesOrdered[i].outputTouch;
  }

  private void ResetEmuTouches()
  {
    for (int index = 0; index < this.emuTouches.Count; ++index)
      this.emuTouches[index].Reset();
  }

  private void UpdateEmuTouches()
  {
    this.emuTouchesOrdered.Clear();
    for (int index = 0; index < this.emuTouches.Count; ++index)
    {
      InputRig.EmulatedTouchState emuTouch = this.emuTouches[index];
      emuTouch.Update();
      if (emuTouch.IsActive())
        this.emuTouchesOrdered.Add(emuTouch);
    }
    this.emuOutputTouchesDirty = true;
  }

  public void SyncEmuTouch(TouchGestureBasicState touch, ref int emuTouchId)
  {
    if (touch == null)
      return;
    if (touch.JustPressedRaw())
      emuTouchId = this.InternalStartEmuTouch(touch.GetStartPos());
    else if (touch.JustReleasedRaw())
    {
      this.InternalEndEmuTouch(emuTouchId, false);
      emuTouchId = -1;
    }
    if (!touch.PressedRaw())
      return;
    this.InternalUpdateEmuTouch(emuTouchId, touch.GetCurPosRaw());
  }

  public static KeyCode NameToKeyCode(string keyName)
  {
    if (keyName.Length == 1)
    {
      char ch = keyName[0];
      if (ch >= 'a' && ch <= 'z')
        return (KeyCode) (97 + ((int) ch - 97));
      if (ch >= 'A' && ch <= 'Z')
        return (KeyCode) (97 + ((int) ch - 65));
      if (ch >= '0' && ch <= '9')
        return (KeyCode) (48 /*0x30*/ + ((int) ch - 48 /*0x30*/));
    }
    StringComparison comparisonType = StringComparison.OrdinalIgnoreCase;
    if (keyName.Equals("enter", comparisonType) || keyName.Equals("return", comparisonType))
      return KeyCode.Return;
    if (keyName.Equals("space", comparisonType) || keyName.Equals("spacebar", comparisonType) || keyName.Equals(" ", comparisonType))
      return KeyCode.Space;
    if (keyName.Equals("esc", comparisonType) || keyName.Equals("escape", comparisonType))
      return KeyCode.Escape;
    if (keyName.Equals("left", comparisonType))
      return KeyCode.LeftArrow;
    if (keyName.Equals("right", comparisonType))
      return KeyCode.RightArrow;
    if (keyName.Equals("up", comparisonType))
      return KeyCode.UpArrow;
    if (keyName.Equals("down", comparisonType))
      return KeyCode.DownArrow;
    if (keyName.Equals("Left Arrow", comparisonType))
      return KeyCode.LeftArrow;
    if (keyName.Equals("Right Arrow", comparisonType))
      return KeyCode.RightArrow;
    if (keyName.Equals("Up Arrow", comparisonType))
      return KeyCode.UpArrow;
    if (keyName.Equals("Down Arrow", comparisonType))
      return KeyCode.DownArrow;
    if (keyName.Equals("Arrow Left", comparisonType))
      return KeyCode.LeftArrow;
    if (keyName.Equals("Arrow Right", comparisonType))
      return KeyCode.RightArrow;
    if (keyName.Equals("Arrow Up", comparisonType))
      return KeyCode.UpArrow;
    if (keyName.Equals("Arrow Down", comparisonType))
      return KeyCode.DownArrow;
    if (keyName.Equals("Page Down", comparisonType) || keyName.Equals("PageDown", comparisonType) || keyName.Equals("PgDwn", comparisonType))
      return KeyCode.PageDown;
    if (keyName.Equals("Page Up", comparisonType) || keyName.Equals("PageUp", comparisonType) || keyName.Equals("PgUp", comparisonType))
      return KeyCode.PageUp;
    if (keyName.Equals("alt", comparisonType) || keyName.Equals("L alt", comparisonType) || keyName.Equals("Left alt", comparisonType))
      return KeyCode.LeftAlt;
    if (keyName.Equals("R alt", comparisonType) || keyName.Equals("Right alt", comparisonType))
      return KeyCode.RightAlt;
    if (keyName.Equals("control", comparisonType) || keyName.Equals("L control", comparisonType) || keyName.Equals("Left control", comparisonType))
      return KeyCode.LeftControl;
    if (keyName.Equals("R control", comparisonType) || keyName.Equals("Right control", comparisonType))
      return KeyCode.RightControl;
    if (keyName.Equals("ctrl", comparisonType) || keyName.Equals("L ctrl", comparisonType) || keyName.Equals("Left ctrl", comparisonType))
      return KeyCode.LeftControl;
    if (keyName.Equals("R ctrl", comparisonType) || keyName.Equals("Right ctrl", comparisonType))
      return KeyCode.RightControl;
    if (keyName.Equals("shift", comparisonType) || keyName.Equals("L shift", comparisonType) || keyName.Equals("Left shift", comparisonType))
      return KeyCode.LeftShift;
    if (keyName.Equals("R shift", comparisonType) || keyName.Equals("Right shift", comparisonType))
      return KeyCode.RightShift;
    if (keyName.Equals("Caps Lock", comparisonType) || keyName.Equals("CapsLock", comparisonType) || keyName.Equals("Caps", comparisonType))
      return KeyCode.CapsLock;
    if (keyName.Equals("tab", comparisonType))
      return KeyCode.Tab;
    if (keyName.Equals("/", comparisonType) || keyName.Equals("backslash", comparisonType))
      return KeyCode.Backslash;
    if (keyName.Equals("\\", comparisonType) || keyName.Equals("slash", comparisonType))
      return KeyCode.Slash;
    if (keyName.Equals("[", comparisonType))
      return KeyCode.LeftBracket;
    if (keyName.Equals("]", comparisonType))
      return KeyCode.RightBracket;
    if (keyName.Equals(".", comparisonType))
      return KeyCode.Comma;
    if (keyName.Equals(",", comparisonType))
      return KeyCode.Colon;
    if (keyName.Equals("'", comparisonType))
      return KeyCode.Quote;
    if (keyName.Equals(";", comparisonType))
      return KeyCode.Semicolon;
    if (keyName.Equals("mouse 0", comparisonType))
      return KeyCode.Mouse0;
    if (keyName.Equals("mouse 1", comparisonType))
      return KeyCode.Mouse1;
    if (keyName.Equals("mouse 2", comparisonType))
      return KeyCode.Mouse2;
    if (keyName.Equals("mouse 3", comparisonType))
      return KeyCode.Mouse3;
    if (keyName.Equals("mouse 4", comparisonType))
      return KeyCode.Mouse4;
    if (keyName.Equals("left mouse", comparisonType))
      return KeyCode.Mouse0;
    if (keyName.Equals("right mouse", comparisonType))
      return KeyCode.Mouse1;
    if (keyName.Equals("LMB", comparisonType))
      return KeyCode.Mouse0;
    if (keyName.Equals("RMB", comparisonType))
      return KeyCode.Mouse1;
    if (keyName.Equals("MMB", comparisonType))
      return KeyCode.Mouse2;
    if (keyName.Equals("F1", comparisonType))
      return KeyCode.F1;
    if (keyName.Equals("F2", comparisonType))
      return KeyCode.F2;
    if (keyName.Equals("F3", comparisonType))
      return KeyCode.F3;
    if (keyName.Equals("F4", comparisonType))
      return KeyCode.F4;
    if (keyName.Equals("F5", comparisonType))
      return KeyCode.F5;
    if (keyName.Equals("F6", comparisonType))
      return KeyCode.F6;
    if (keyName.Equals("F7", comparisonType))
      return KeyCode.F7;
    if (keyName.Equals("F8", comparisonType))
      return KeyCode.F8;
    if (keyName.Equals("F9", comparisonType))
      return KeyCode.F9;
    if (keyName.Equals("F10", comparisonType))
      return KeyCode.F10;
    if (keyName.Equals("F11", comparisonType))
      return KeyCode.F11;
    return keyName.Equals("F12", comparisonType) ? KeyCode.F12 : KeyCode.None;
  }

  public struct Touch
  {
    public TouchPhase phase;
    public float deltaTime;
    public int fingerId;
    public int tapCount;
    public Vector2 position;
    public Vector2 rawPosition;
    public Vector2 deltaPosition;
    public float altitudeAngle;
    public float azimuthAngle;
    public float maximumPossiblePressure;
    public float pressure;
    public float radius;
    public float radiusVariance;
    public TouchType type;
    public static InputRig.Touch Dummy = new InputRig.Touch();
    public static InputRig.Touch[] EmptyArray;
    private static InputRig.Touch[] mTranslatedArray;

    static Touch()
    {
      InputRig.Touch.Dummy.phase = TouchPhase.Canceled;
      InputRig.Touch.EmptyArray = new InputRig.Touch[0];
    }

    public Touch(UnityEngine.Touch t)
    {
      this.phase = t.phase;
      this.deltaTime = t.deltaTime;
      this.fingerId = t.fingerId;
      this.tapCount = t.tapCount;
      this.position = t.position;
      this.rawPosition = t.rawPosition;
      this.deltaPosition = t.deltaPosition;
      this.altitudeAngle = 0.0f;
      this.azimuthAngle = 0.0f;
      this.maximumPossiblePressure = 1f;
      this.pressure = 1f;
      this.radius = 1f;
      this.radiusVariance = 0.0f;
      this.type = TouchType.Direct;
    }

    public static InputRig.Touch[] TranslateUnityTouches(UnityEngine.Touch[] tarr)
    {
      if (tarr == null || tarr.Length == 0)
        return InputRig.Touch.EmptyArray;
      if (InputRig.Touch.mTranslatedArray == null || tarr.Length != InputRig.Touch.mTranslatedArray.Length)
        InputRig.Touch.mTranslatedArray = new InputRig.Touch[tarr.Length];
      for (int index = 0; index < tarr.Length; ++index)
        InputRig.Touch.mTranslatedArray[index] = new InputRig.Touch(tarr[index]);
      return InputRig.Touch.mTranslatedArray;
    }
  }

  private class EmulatedTouchState
  {
    private int fingerId;
    public TouchGestureBasicState touch;
    public InputRig.Touch outputTouch;
    private bool isUsed;
    private bool updatedThisFrame;

    public EmulatedTouchState() => this.Reset();

    public bool IsUsed() => this.isUsed;

    public bool IsActive() => this.touch.PressedRaw() || this.touch.JustReleasedRaw();

    public void Start(Vector2 pos)
    {
      this.isUsed = true;
      this.updatedThisFrame = true;
      this.touch.OnTouchStart(pos, pos, 0.0f, false, false, 1f);
    }

    public void UpdatePos(Vector2 pos)
    {
      this.updatedThisFrame = true;
      this.touch.OnTouchMove(pos);
    }

    public void EndTouch(bool cancel)
    {
      this.updatedThisFrame = true;
      this.isUsed = false;
      this.touch.OnTouchEnd(cancel);
    }

    public EmulatedTouchState(int fingerId)
    {
      this.fingerId = fingerId;
      this.touch = new TouchGestureBasicState();
      this.outputTouch = new InputRig.Touch();
    }

    public void Reset()
    {
      this.isUsed = false;
      this.touch.Reset();
      this.SyncOutputTouch();
    }

    private void SyncOutputTouch()
    {
      this.outputTouch.fingerId = this.fingerId;
      this.outputTouch.deltaTime = Time.unscaledDeltaTime;
      this.outputTouch.tapCount = 0;
      this.outputTouch.phase = !this.touch.JustPressedRaw() ? (!this.touch.JustReleasedRaw() ? (!this.touch.PressedRaw() ? TouchPhase.Canceled : ((double) this.touch.GetDeltaVecRaw().sqrMagnitude > 1.0 / 1000.0 ? TouchPhase.Moved : TouchPhase.Stationary)) : TouchPhase.Ended) : TouchPhase.Began;
      this.outputTouch.position = this.outputTouch.rawPosition = this.touch.GetCurPosRaw();
      this.outputTouch.deltaPosition = this.touch.GetDeltaVecRaw();
    }

    public void Update()
    {
      if (this.isUsed && !this.updatedThisFrame)
        this.EndTouch(false);
      this.touch.Update();
      this.SyncOutputTouch();
      this.updatedThisFrame = false;
    }
  }

  [Serializable]
  public class RigSwitchCollection(InputRig rig) : InputRig.NamedConfigCollection<InputRig.RigSwitch>(rig, 4)
  {
    private bool _changed;

    public bool changed
    {
      get => this._changed;
      set => this._changed = value;
    }

    public InputRig.RigSwitch Add(string name, bool undoable)
    {
      InputRig.RigSwitch rigSwitch1 = this.Get(name);
      if (rigSwitch1 != null)
        return rigSwitch1;
      InputRig.RigSwitch rigSwitch2 = new InputRig.RigSwitch();
      rigSwitch2.name = name;
      this.list.Add(rigSwitch2);
      return rigSwitch2;
    }

    public void SetSwitchState(string name, ref int cachedId, bool state)
    {
      InputRig.RigSwitch rigSwitch = this.Get(name, ref cachedId);
      if (rigSwitch == null)
        return;
      if (rigSwitch.GetState() != state)
        this.changed = true;
      rigSwitch.SetState(state);
    }

    public void SetSwitchState(string name, bool state)
    {
      int cachedId = 0;
      this.SetSwitchState(name, ref cachedId, state);
    }

    public bool GetSwitchState(string name, ref int cachedId, bool fallbackValue)
    {
      InputRig.RigSwitch rigSwitch = this.Get(name, ref cachedId);
      return rigSwitch != null ? rigSwitch.GetState() : fallbackValue;
    }

    public bool GetSwitchState(string name, bool fallbackValue)
    {
      InputRig.RigSwitch rigSwitch = this.Get(name);
      return rigSwitch != null ? rigSwitch.GetState() : fallbackValue;
    }

    public bool ToggleSwitchState(string name, ref int cachedId, bool fallbackValue)
    {
      InputRig.RigSwitch rigSwitch = this.Get(name, ref cachedId);
      if (rigSwitch == null)
        return fallbackValue;
      this.changed = true;
      return rigSwitch.ToggleState();
    }

    public bool ToggleSwitchState(string name, bool fallbackValue)
    {
      int cachedId = 0;
      return this.ToggleSwitchState(name, ref cachedId, fallbackValue);
    }

    public void SetAll(bool state)
    {
      for (int index = 0; index < this.list.Count; ++index)
      {
        InputRig.RigSwitch rigSwitch = this.list[index];
        if (rigSwitch.GetState() != state)
        {
          this.changed = true;
          rigSwitch.SetState(state);
        }
      }
    }

    public void ResetSwitch(string name, ref int cachedId)
    {
      InputRig.RigSwitch rigSwitch = this.Get(name, ref cachedId);
      if (rigSwitch == null || rigSwitch.GetState() == rigSwitch.defaultState)
        return;
      this.changed = true;
      rigSwitch.SetState(rigSwitch.defaultState);
    }

    public void ResetSwitch(string name)
    {
      int cachedId = 0;
      this.ResetSwitch(name, ref cachedId);
    }

    public void Reset()
    {
      for (int index = 0; index < this.list.Count; ++index)
      {
        InputRig.RigSwitch rigSwitch = this.list[index];
        if (rigSwitch.GetState() != rigSwitch.defaultState)
        {
          this.changed = true;
          rigSwitch.SetState(rigSwitch.defaultState);
        }
      }
    }

    public int GetSwitchId(string name)
    {
      int cachedId = -1;
      return this.Get(name, ref cachedId) != null ? cachedId : -1;
    }
  }

  [Serializable]
  public class RigSwitch : InputRig.NamedConfigElement
  {
    public bool defaultState;
    private bool state;

    public RigSwitch()
    {
    }

    public RigSwitch(string name) => this.name = name;

    public void SetState(bool state) => this.state = state;

    public bool GetState() => this.state;

    public bool ToggleState() => this.state = !this.state;

    public override void Reset() => this.state = this.defaultState;
  }

  [Serializable]
  public class GamepadConfig : IBindingContainer
  {
    public bool enabled;
    public DigitalBinding digiFaceDownBinding;
    public DigitalBinding digiFaceRightBinding;
    public DigitalBinding digiFaceLeftBinding;
    public DigitalBinding digiFaceUpBinding;
    public DigitalBinding digiStartBinding;
    public DigitalBinding digiSelectBinding;
    public DigitalBinding digiL1Binding;
    public DigitalBinding digiR1Binding;
    public DigitalBinding digiL2Binding;
    public DigitalBinding digiR2Binding;
    public DigitalBinding digiL3Binding;
    public DigitalBinding digiR3Binding;
    public AxisBinding analogL2Binding;
    public AxisBinding analogR2Binding;
    public JoystickStateBinding leftStickStateBinding;
    public JoystickStateBinding rightStickStateBinding;
    public JoystickStateBinding dpadStateBinding;
    [NonSerialized]
    private JoystickState leftStickState;
    [NonSerialized]
    private JoystickState rigthStickState;
    [NonSerialized]
    private JoystickState dpadState;

    private void BasicConstructor(InputRig rig)
    {
      this.enabled = false;
      this.digiFaceDownBinding = new DigitalBinding();
      this.digiFaceRightBinding = new DigitalBinding();
      this.digiFaceLeftBinding = new DigitalBinding();
      this.digiFaceUpBinding = new DigitalBinding();
      this.digiStartBinding = new DigitalBinding();
      this.digiSelectBinding = new DigitalBinding();
      this.digiL1Binding = new DigitalBinding();
      this.digiR1Binding = new DigitalBinding();
      this.digiL2Binding = new DigitalBinding();
      this.digiR2Binding = new DigitalBinding();
      this.digiL3Binding = new DigitalBinding();
      this.digiR3Binding = new DigitalBinding();
      this.analogL2Binding = new AxisBinding();
      this.analogR2Binding = new AxisBinding();
      this.leftStickStateBinding = new JoystickStateBinding();
      this.rightStickStateBinding = new JoystickStateBinding();
      this.dpadStateBinding = new JoystickStateBinding();
    }

    public GamepadConfig(InputRig rig) => this.BasicConstructor(rig);

    public void SyncGamepad(GamepadManager.Gamepad gamepad, InputRig rig)
    {
      if (!this.enabled || gamepad == null)
        return;
      gamepad.leftStick.SyncJoyState(this.leftStickStateBinding, rig);
      gamepad.rightStick.SyncJoyState(this.rightStickStateBinding, rig);
      gamepad.dpad.SyncJoyState(this.dpadStateBinding, rig);
      gamepad.keys[0].SyncDigital(this.digiFaceDownBinding, rig);
      gamepad.keys[1].SyncDigital(this.digiFaceRightBinding, rig);
      gamepad.keys[3].SyncDigital(this.digiFaceLeftBinding, rig);
      gamepad.keys[2].SyncDigital(this.digiFaceUpBinding, rig);
      gamepad.keys[4].SyncDigital(this.digiStartBinding, rig);
      gamepad.keys[5].SyncDigital(this.digiSelectBinding, rig);
      gamepad.keys[6].SyncDigital(this.digiL1Binding, rig);
      gamepad.keys[7].SyncDigital(this.digiR1Binding, rig);
      gamepad.keys[8].SyncDigital(this.digiL2Binding, rig);
      gamepad.keys[9].SyncDigital(this.digiR2Binding, rig);
      gamepad.keys[10].SyncDigital(this.digiL3Binding, rig);
      gamepad.keys[11].SyncDigital(this.digiR3Binding, rig);
      gamepad.keys[8].SyncAnalog(this.analogL2Binding, rig);
      gamepad.keys[9].SyncAnalog(this.analogR2Binding, rig);
    }

    public void GetSubBindingDescriptions(
      BindingDescriptionList descList,
      UnityEngine.Object undoObject,
      string parentMenuPath)
    {
      descList.Add((InputBindingBase) this.digiFaceDownBinding, "Bottom Face Button", parentMenuPath, undoObject);
      descList.Add((InputBindingBase) this.digiFaceRightBinding, "Right Face Button", parentMenuPath, undoObject);
      descList.Add((InputBindingBase) this.digiFaceUpBinding, "Top Face Button", parentMenuPath, undoObject);
      descList.Add((InputBindingBase) this.digiFaceLeftBinding, "Left Face Button", parentMenuPath, undoObject);
      descList.Add((InputBindingBase) this.digiL1Binding, "L1", parentMenuPath, undoObject);
      descList.Add((InputBindingBase) this.digiR1Binding, "R1", parentMenuPath, undoObject);
      descList.Add((InputBindingBase) this.digiL2Binding, "L2 (Digital)", parentMenuPath, undoObject);
      descList.Add((InputBindingBase) this.digiR2Binding, "R2 (Digital)", parentMenuPath, undoObject);
      descList.Add((InputBindingBase) this.analogL2Binding, "L2 (Analog)", parentMenuPath, undoObject);
      descList.Add((InputBindingBase) this.analogR2Binding, "R2 (Analog)", parentMenuPath, undoObject);
      descList.Add((InputBindingBase) this.digiL3Binding, "L3", parentMenuPath, undoObject);
      descList.Add((InputBindingBase) this.digiR3Binding, "R3", parentMenuPath, undoObject);
      descList.Add((InputBindingBase) this.digiStartBinding, "Start", parentMenuPath, undoObject);
      descList.Add((InputBindingBase) this.digiSelectBinding, "Select (Back)", parentMenuPath, undoObject);
      descList.Add((InputBindingBase) this.dpadStateBinding, "D-Pad State", parentMenuPath, undoObject);
      descList.Add((InputBindingBase) this.leftStickStateBinding, "Left Stick State", parentMenuPath, undoObject);
      descList.Add((InputBindingBase) this.rightStickStateBinding, "Right Stick State", parentMenuPath, undoObject);
    }

    public bool IsBoundToKey(KeyCode key, InputRig rig)
    {
      return this.digiFaceDownBinding.IsBoundToKey(key, rig) || this.digiFaceRightBinding.IsBoundToKey(key, rig) || this.digiFaceUpBinding.IsBoundToKey(key, rig) || this.digiFaceLeftBinding.IsBoundToKey(key, rig) || this.digiL1Binding.IsBoundToKey(key, rig) || this.digiR1Binding.IsBoundToKey(key, rig) || this.digiL2Binding.IsBoundToKey(key, rig) || this.digiR2Binding.IsBoundToKey(key, rig) || this.analogL2Binding.IsBoundToKey(key, rig) || this.analogR2Binding.IsBoundToKey(key, rig) || this.digiL3Binding.IsBoundToKey(key, rig) || this.digiR3Binding.IsBoundToKey(key, rig) || this.digiStartBinding.IsBoundToKey(key, rig) || this.digiSelectBinding.IsBoundToKey(key, rig) || this.dpadStateBinding.IsBoundToKey(key, rig) || this.leftStickStateBinding.IsBoundToKey(key, rig) || this.rightStickStateBinding.IsBoundToKey(key, rig);
    }

    public bool IsBoundToAxis(string axisName, InputRig rig)
    {
      return this.digiFaceDownBinding.IsBoundToAxis(axisName, rig) || this.digiFaceRightBinding.IsBoundToAxis(axisName, rig) || this.digiFaceUpBinding.IsBoundToAxis(axisName, rig) || this.digiFaceLeftBinding.IsBoundToAxis(axisName, rig) || this.digiL1Binding.IsBoundToAxis(axisName, rig) || this.digiR1Binding.IsBoundToAxis(axisName, rig) || this.digiL2Binding.IsBoundToAxis(axisName, rig) || this.digiR2Binding.IsBoundToAxis(axisName, rig) || this.analogL2Binding.IsBoundToAxis(axisName, rig) || this.analogR2Binding.IsBoundToAxis(axisName, rig) || this.digiL3Binding.IsBoundToAxis(axisName, rig) || this.digiR3Binding.IsBoundToAxis(axisName, rig) || this.digiStartBinding.IsBoundToAxis(axisName, rig) || this.digiSelectBinding.IsBoundToAxis(axisName, rig) || this.dpadStateBinding.IsBoundToAxis(axisName, rig) || this.leftStickStateBinding.IsBoundToAxis(axisName, rig) || this.rightStickStateBinding.IsBoundToAxis(axisName, rig);
    }

    public bool IsEmulatingTouches()
    {
      return this.digiFaceDownBinding.IsEmulatingTouches() || this.digiFaceRightBinding.IsEmulatingTouches() || this.digiFaceUpBinding.IsEmulatingTouches() || this.digiFaceLeftBinding.IsEmulatingTouches() || this.digiL1Binding.IsEmulatingTouches() || this.digiR1Binding.IsEmulatingTouches() || this.digiL2Binding.IsEmulatingTouches() || this.digiR2Binding.IsEmulatingTouches() || this.analogL2Binding.IsEmulatingTouches() || this.analogR2Binding.IsEmulatingTouches() || this.digiL3Binding.IsEmulatingTouches() || this.digiR3Binding.IsEmulatingTouches() || this.digiStartBinding.IsEmulatingTouches() || this.digiSelectBinding.IsEmulatingTouches() || this.dpadStateBinding.IsEmulatingTouches() || this.leftStickStateBinding.IsEmulatingTouches() || this.rightStickStateBinding.IsEmulatingTouches();
    }

    public bool IsEmulatingMousePosition()
    {
      return this.digiFaceDownBinding.IsEmulatingMousePosition() || this.digiFaceRightBinding.IsEmulatingMousePosition() || this.digiFaceUpBinding.IsEmulatingMousePosition() || this.digiFaceLeftBinding.IsEmulatingMousePosition() || this.digiL1Binding.IsEmulatingMousePosition() || this.digiR1Binding.IsEmulatingMousePosition() || this.digiL2Binding.IsEmulatingMousePosition() || this.digiR2Binding.IsEmulatingMousePosition() || this.analogL2Binding.IsEmulatingMousePosition() || this.analogR2Binding.IsEmulatingMousePosition() || this.digiL3Binding.IsEmulatingMousePosition() || this.digiR3Binding.IsEmulatingMousePosition() || this.digiStartBinding.IsEmulatingMousePosition() || this.digiSelectBinding.IsEmulatingMousePosition() || this.dpadStateBinding.IsEmulatingMousePosition() || this.leftStickStateBinding.IsEmulatingMousePosition() || this.rightStickStateBinding.IsEmulatingMousePosition();
    }
  }

  [Serializable]
  public class VirtualJoystickConfig : InputRig.NamedConfigElement, IBindingContainer
  {
    public bool disableOnMobile;
    public JoystickConfig joystickConfig;
    public JoystickState joystickState;
    public KeyCode keyboardUp;
    public KeyCode keyboardRight;
    public KeyCode keyboardDown;
    public KeyCode keyboardLeft;
    public JoystickStateBinding joyStateBinding;

    private void BasicConstructor()
    {
      this.name = "Joystick";
      this.keyboardUp = KeyCode.W;
      this.keyboardRight = KeyCode.D;
      this.keyboardDown = KeyCode.S;
      this.keyboardLeft = KeyCode.A;
      if (this.joystickConfig == null)
        this.joystickConfig = new JoystickConfig();
      this.joystickState = new JoystickState(this.joystickConfig);
      this.joyStateBinding = new JoystickStateBinding();
    }

    public VirtualJoystickConfig() => this.BasicConstructor();

    public VirtualJoystickConfig(
      string targetName,
      KeyCode keyUp,
      KeyCode keyRight,
      KeyCode keyDown,
      KeyCode keyLeft)
    {
      this.BasicConstructor();
      this.name = targetName;
      this.keyboardUp = keyUp;
      this.keyboardRight = keyRight;
      this.keyboardDown = keyDown;
      this.keyboardLeft = keyLeft;
    }

    public override void Reset() => this.joystickState.Reset();

    public override void Update(InputRig rig)
    {
      this.joystickState.ApplyDigital(InputRig.GetSourceKeyState(this.keyboardUp), InputRig.GetSourceKeyState(this.keyboardRight), InputRig.GetSourceKeyState(this.keyboardDown), InputRig.GetSourceKeyState(this.keyboardLeft));
      this.joystickState.Update();
      this.joyStateBinding.SyncJoyState(this.joystickState, rig);
    }

    public void SetState(JoystickState state)
    {
      if (this.joystickState == null)
        return;
      this.joystickState.ApplyState(state);
    }

    public bool IsBoundToAxis(string axisName, InputRig rig)
    {
      return this.joyStateBinding.IsBoundToAxis(axisName, rig);
    }

    public bool IsBoundToKey(KeyCode key, InputRig rig)
    {
      return this.joyStateBinding.IsBoundToKey(key, rig);
    }

    public bool IsEmulatingTouches() => false;

    public bool IsEmulatingMousePosition() => false;

    public void GetSubBindingDescriptions(
      BindingDescriptionList descList,
      UnityEngine.Object undoObject,
      string parentMenuPath)
    {
      descList.Add((InputBindingBase) this.joyStateBinding, "Joystick State", parentMenuPath, undoObject);
    }
  }

  [Serializable]
  public class VirtualJoystickConfigCollection(InputRig rig, int capacity) : 
    InputRig.NamedConfigCollection<InputRig.VirtualJoystickConfig>(rig, capacity)
  {
    public InputRig.VirtualJoystickConfig Add(string name, bool undoable)
    {
      InputRig.VirtualJoystickConfig virtualJoystickConfig1 = this.Get(name);
      if (virtualJoystickConfig1 != null)
        return virtualJoystickConfig1;
      InputRig.VirtualJoystickConfig virtualJoystickConfig2 = new InputRig.VirtualJoystickConfig();
      virtualJoystickConfig2.name = name;
      this.list.Add(virtualJoystickConfig2);
      return virtualJoystickConfig2;
    }
  }

  public enum AxisType
  {
    UnsignedAnalog,
    SignedAnalog,
    Digital,
    ScrollWheel,
    Delta,
  }

  public enum InputSource
  {
    Digital,
    Analog,
    MouseDelta,
    TouchDelta,
    NormalizedDelta,
    Scroll,
  }

  public enum DeltaTransformMode
  {
    Universal,
    EmulateMouse,
    Raw,
  }

  [Serializable]
  public class AxisConfig : InputRig.NamedConfigElement
  {
    public InputRig.AxisType axisType;
    public InputRig.DeltaTransformMode deltaMode;
    public bool snap;
    public float scale;
    public bool affectSourceKeys;
    public KeyCode affectedKeyPositive;
    public KeyCode affectedKeyNegative;
    public KeyCode keyboardPositive;
    public KeyCode keyboardPositiveAlt0;
    public KeyCode keyboardPositiveAlt1;
    public KeyCode keyboardPositiveAlt2;
    public KeyCode keyboardNegative;
    public KeyCode keyboardNegativeAlt0;
    public KeyCode keyboardNegativeAlt1;
    public KeyCode keyboardNegativeAlt2;
    public float analogToDigitalThresh;
    public float rawSmoothingTime;
    public float smoothingTime;
    public float digitalToAnalogAccelTime;
    public float digitalToAnalogDecelTime;
    public bool digitalToScrollAutoRepeat;
    public float digitalToScrollRepeatInterval;
    public float digitalToScrollDelay;
    public float scrollToAnalogSmoothingTime;
    public float scrollToAnalogStepDuration;
    public float scrollToDeltaSmoothingTime;
    private float valRaw;
    private float val;
    private int scrollPrev;
    private int scrollCur;
    private bool digiCur;
    private bool digiPrev;
    private bool muteUntilRelease;
    private float digitalToAnalogVal;
    private bool analogToDigitalNegCur;
    private bool analogToDigitalPosCur;
    private float valSmoothVel;
    private float valRawSmoothVel;
    private float scrollToAnalogTimeRemaining;
    private float scrollToAnalogValue;
    private int scrollToDigitalClicksRemaining;
    private bool scrollToDigitalClickOn;
    private float deltaAccumTarget;
    private float deltaAccumSmoothCur;
    private float deltaAccumSmoothPrev;
    private float deltaAccumRawCur;
    private float deltaAccumRawPrev;
    private float scrollElapsedSinceChange;
    private bool digiToScrollPositivePrev;
    private bool digiToScrollNegativePrev;
    private bool digiToScrollDelayPhase;
    private float lastDeltaTime;

    public bool frDigitalPos { get; protected set; }

    public bool frDigitalNeg { get; protected set; }

    public float frAnalogPos { get; protected set; }

    public float frAnalogNeg { get; protected set; }

    public float frMouseDeltaPos { get; protected set; }

    public float frMouseDeltaNeg { get; protected set; }

    public float frTouchDeltaPos { get; protected set; }

    public float frTouchDeltaNeg { get; protected set; }

    public float frNormalizedDeltaPos { get; protected set; }

    public float frNormalizedDeltaNeg { get; protected set; }

    public int frScrollDelta { get; protected set; }

    public AxisConfig()
    {
      this.name = "Axis";
      this.axisType = InputRig.AxisType.Digital;
      this.deltaMode = InputRig.DeltaTransformMode.EmulateMouse;
      this.keyboardPositive = KeyCode.None;
      this.keyboardNegative = KeyCode.None;
      this.rawSmoothingTime = 0.0f;
      this.smoothingTime = 0.0f;
      this.analogToDigitalThresh = 0.125f;
      this.digitalToAnalogAccelTime = 0.25f;
      this.digitalToAnalogDecelTime = 0.25f;
      this.scrollToAnalogSmoothingTime = 0.1f;
      this.scale = 1f;
      this.affectSourceKeys = true;
      this.digitalToScrollRepeatInterval = 0.5f;
      this.digitalToScrollDelay = 1f;
      this.digitalToScrollAutoRepeat = true;
      this.scrollToAnalogStepDuration = 0.1f;
      this.scrollToAnalogSmoothingTime = 0.05f;
      this.scrollToDeltaSmoothingTime = 0.1f;
      this.Reset();
    }

    public static InputRig.AxisConfig CreateDigital(string name, KeyCode key, KeyCode key2 = KeyCode.None)
    {
      InputRig.AxisConfig digital = new InputRig.AxisConfig();
      digital.name = name;
      digital.axisType = InputRig.AxisType.Digital;
      digital.keyboardPositive = key;
      digital.keyboardPositiveAlt0 = key2;
      digital.keyboardNegative = KeyCode.None;
      return digital;
    }

    public static InputRig.AxisConfig CreateScrollWheel(
      string name,
      KeyCode keyPositive,
      KeyCode keyNegative)
    {
      InputRig.AxisConfig scrollWheel = new InputRig.AxisConfig();
      scrollWheel.name = name;
      scrollWheel.axisType = InputRig.AxisType.ScrollWheel;
      scrollWheel.keyboardPositive = keyPositive;
      scrollWheel.keyboardNegative = keyNegative;
      return scrollWheel;
    }

    public static InputRig.AxisConfig CreateAnalog(string name, KeyCode keyPositive)
    {
      InputRig.AxisConfig analog = new InputRig.AxisConfig();
      analog.name = name;
      analog.axisType = InputRig.AxisType.UnsignedAnalog;
      analog.keyboardPositive = keyPositive;
      analog.keyboardNegative = KeyCode.None;
      return analog;
    }

    public static InputRig.AxisConfig CreateSignedAnalog(
      string name,
      KeyCode keyPositive,
      KeyCode keyNegative)
    {
      InputRig.AxisConfig signedAnalog = new InputRig.AxisConfig();
      signedAnalog.name = name;
      signedAnalog.axisType = InputRig.AxisType.SignedAnalog;
      signedAnalog.keyboardPositive = keyPositive;
      signedAnalog.keyboardNegative = keyNegative;
      return signedAnalog;
    }

    public static InputRig.AxisConfig CreateDelta(
      string name,
      KeyCode keyPositive,
      KeyCode keyNegative)
    {
      InputRig.AxisConfig delta = new InputRig.AxisConfig();
      delta.name = name;
      delta.axisType = InputRig.AxisType.Delta;
      delta.keyboardPositive = keyPositive;
      delta.keyboardNegative = keyNegative;
      return delta;
    }

    public override void Reset()
    {
      this.val = 0.0f;
      this.valRaw = 0.0f;
      this.valSmoothVel = 0.0f;
      this.valRawSmoothVel = 0.0f;
      this.frAnalogPos = 0.0f;
      this.frAnalogNeg = 0.0f;
      this.frDigitalNeg = false;
      this.frDigitalPos = false;
      this.frMouseDeltaPos = 0.0f;
      this.frMouseDeltaNeg = 0.0f;
      this.frTouchDeltaPos = 0.0f;
      this.frTouchDeltaNeg = 0.0f;
      this.frNormalizedDeltaPos = 0.0f;
      this.frNormalizedDeltaNeg = 0.0f;
      this.deltaAccumTarget = 0.0f;
      this.deltaAccumSmoothCur = 0.0f;
      this.deltaAccumSmoothPrev = 0.0f;
      this.deltaAccumRawCur = 0.0f;
      this.deltaAccumRawPrev = 0.0f;
      this.digiToScrollPositivePrev = false;
      this.digiToScrollNegativePrev = false;
      this.digiToScrollDelayPhase = true;
      this.scrollElapsedSinceChange = 0.0f;
    }

    public void MuteUntilRelease() => this.muteUntilRelease = true;

    public bool IsMuted() => this.muteUntilRelease;

    public void ApplyKeyboardInput()
    {
      if (InputRig.GetSourceKeyState(this.keyboardPositive) || InputRig.GetSourceKeyState(this.keyboardPositiveAlt0) || InputRig.GetSourceKeyState(this.keyboardPositiveAlt1) || InputRig.GetSourceKeyState(this.keyboardPositiveAlt2))
        this.SetSignedDigital(true);
      if (!InputRig.GetSourceKeyState(this.keyboardNegative) && !InputRig.GetSourceKeyState(this.keyboardNegativeAlt0) && !InputRig.GetSourceKeyState(this.keyboardNegativeAlt1) && !InputRig.GetSourceKeyState(this.keyboardNegativeAlt2))
        return;
      this.SetSignedDigital(false);
    }

    public float GetLastDeltaTime() => this.lastDeltaTime;

    public override void Update(InputRig rig)
    {
      this.lastDeltaTime = CFUtils.realDeltaTime;
      this.scrollPrev = this.scrollCur;
      this.digiPrev = this.digiCur;
      this.analogToDigitalNegCur = (double) this.frAnalogPos + (double) this.frAnalogNeg < -(double) this.analogToDigitalThresh;
      this.analogToDigitalPosCur = (double) this.frAnalogPos + (double) this.frAnalogNeg > (double) this.analogToDigitalThresh;
      float num1 = (float) ((this.frDigitalNeg ? -1 : 0) + (this.frDigitalPos ? 1 : 0));
      float secondsPerUnit = this.frDigitalNeg || this.frDigitalPos ? this.digitalToAnalogAccelTime : this.digitalToAnalogDecelTime;
      if (this.snap && (double) Mathf.Abs(num1) > 0.10000000149011612 && (double) num1 >= 0.0 != (double) this.digitalToAnalogVal >= 0.0)
        this.digitalToAnalogVal = 0.0f;
      this.digitalToAnalogVal = CFUtils.MoveTowards(this.digitalToAnalogVal, num1, secondsPerUnit, CFUtils.realDeltaTime, 0.01f);
      float num2 = Mathf.Clamp(CFUtils.ApplyDeltaInput(this.frAnalogNeg + this.frAnalogPos, this.digitalToAnalogVal), -1f, 1f);
      switch (this.axisType)
      {
        case InputRig.AxisType.UnsignedAnalog:
        case InputRig.AxisType.SignedAnalog:
          if ((double) this.scrollToAnalogTimeRemaining != 0.0)
            this.scrollToAnalogTimeRemaining = Mathf.MoveTowards(this.scrollToAnalogTimeRemaining, 0.0f, CFUtils.realDeltaTimeClamped);
          if (this.frScrollDelta != 0)
            this.scrollToAnalogTimeRemaining += (float) this.frScrollDelta * this.scrollToAnalogStepDuration;
          if ((double) this.scrollToAnalogTimeRemaining != 0.0 || (double) this.scrollToAnalogValue != 0.0)
          {
            this.scrollToAnalogValue = CFUtils.SmoothTowards(this.scrollToAnalogValue, (double) this.scrollToAnalogTimeRemaining == 0.0 ? 0.0f : ((double) this.scrollToAnalogTimeRemaining < 0.0 ? -1f : 1f), this.scrollToAnalogSmoothingTime, CFUtils.realDeltaTimeClamped, 1f / 1000f);
            num2 = CFUtils.ApplyDeltaInput(num2, this.scrollToAnalogValue);
          }
          this.digiCur = this.frDigitalNeg || this.frDigitalPos || this.analogToDigitalNegCur || this.analogToDigitalPosCur || (double) this.scrollToAnalogTimeRemaining != 0.0;
          if (this.axisType == InputRig.AxisType.UnsignedAnalog && (double) num2 < 0.0)
            num2 = 0.0f;
          this.valRaw = CFUtils.SmoothDamp(this.valRaw, num2, ref this.valRawSmoothVel, this.rawSmoothingTime, CFUtils.realDeltaTime, 1f / 1000f);
          this.val = CFUtils.SmoothDamp(this.val, num2, ref this.valSmoothVel, this.smoothingTime, CFUtils.realDeltaTime, 1f / 1000f);
          break;
        case InputRig.AxisType.Digital:
          this.scrollToDigitalClicksRemaining += this.frScrollDelta;
          if (this.scrollToDigitalClickOn)
            this.scrollToDigitalClickOn = false;
          else if (this.scrollToDigitalClicksRemaining != 0)
          {
            this.scrollToDigitalClickOn = true;
            if (this.scrollToDigitalClicksRemaining > 0)
            {
              --this.scrollToDigitalClicksRemaining;
              this.frDigitalPos = true;
            }
            else
            {
              ++this.scrollToDigitalClicksRemaining;
              this.frDigitalNeg = true;
            }
          }
          this.digiCur = this.frDigitalNeg || this.frDigitalPos || this.analogToDigitalNegCur || this.analogToDigitalPosCur || this.scrollToDigitalClickOn;
          this.val = this.valRaw = this.digiCur ? 1f : 0.0f;
          break;
        case InputRig.AxisType.ScrollWheel:
          bool flag1 = this.frDigitalPos || this.analogToDigitalPosCur;
          bool flag2 = this.frDigitalNeg || this.analogToDigitalNegCur;
          int delta = (flag1 ? 1 : 0) + (flag2 ? -1 : 0);
          if (this.frScrollDelta != 0 || flag1 != this.digiToScrollPositivePrev || flag2 != this.digiToScrollNegativePrev)
          {
            this.digiToScrollDelayPhase = true;
            this.scrollElapsedSinceChange = 0.0f;
            if (delta != 0 && !this.digiToScrollNegativePrev && !this.digiToScrollPositivePrev)
              this.frScrollDelta = CFUtils.ApplyDeltaInputInt(this.frScrollDelta, delta);
          }
          else if (this.digitalToScrollAutoRepeat && delta != 0)
          {
            this.scrollElapsedSinceChange += CFUtils.realDeltaTimeClamped;
            if ((double) this.scrollElapsedSinceChange > (this.digiToScrollDelayPhase ? (double) this.digitalToScrollDelay : (double) this.digitalToScrollRepeatInterval))
            {
              this.digiToScrollDelayPhase = false;
              this.scrollElapsedSinceChange = 0.0f;
              this.frScrollDelta = CFUtils.ApplyDeltaInputInt(this.frScrollDelta, delta);
            }
          }
          this.digiToScrollPositivePrev = flag1;
          this.digiToScrollNegativePrev = flag2;
          this.scrollCur += this.frScrollDelta;
          this.val = this.valRaw = (float) (this.scrollCur - this.scrollPrev);
          this.digiCur = this.frScrollDelta != 0;
          break;
        case InputRig.AxisType.Delta:
          float accum = CFUtils.ApplyDeltaInput(CFUtils.ApplyDeltaInput(CFUtils.ApplyDeltaInput(rig.TransformTouchPixelDelta(this.frTouchDeltaPos + this.frTouchDeltaNeg, this.deltaMode), rig.TransformMousePointDelta(this.frMouseDeltaPos + this.frMouseDeltaNeg, this.deltaMode)), rig.TransformNormalizedDelta(this.frNormalizedDeltaPos + this.frNormalizedDeltaNeg, this.deltaMode)), rig.TransformScrollDelta((float) this.frScrollDelta, this.deltaMode));
          for (int index = 0; index < rig.fixedTimeStep.GetFrameSteps(); ++index)
            accum = CFUtils.ApplyDeltaInput(accum, rig.TransformAnalogDelta(num2 * rig.fixedTimeStep.GetDeltaTime(), this.deltaMode));
          this.deltaAccumRawPrev = this.deltaAccumRawCur;
          this.deltaAccumTarget += accum;
          this.deltaAccumSmoothPrev = this.deltaAccumSmoothCur;
          this.deltaAccumSmoothCur = CFUtils.SmoothDamp(this.deltaAccumSmoothCur, this.deltaAccumTarget, ref this.valSmoothVel, this.smoothingTime, CFUtils.realDeltaTime, 1E-05f);
          this.deltaAccumRawPrev = this.deltaAccumRawCur;
          this.deltaAccumRawCur = CFUtils.SmoothDamp(this.deltaAccumRawCur, this.deltaAccumTarget, ref this.valRawSmoothVel, this.rawSmoothingTime, CFUtils.realDeltaTime, 1E-05f);
          this.val = this.deltaAccumSmoothCur - this.deltaAccumSmoothPrev;
          this.valRaw = this.deltaAccumRawCur - this.deltaAccumRawPrev;
          break;
      }
      if (this.muteUntilRelease)
      {
        this.val = 0.0f;
        this.valRaw = 0.0f;
        this.valRawSmoothVel = 0.0f;
        this.valSmoothVel = 0.0f;
        this.digiCur = false;
        this.digiPrev = false;
        this.digitalToAnalogVal = 0.0f;
        if (!this.frDigitalNeg && !this.frDigitalPos && !this.analogToDigitalNegCur && !this.analogToDigitalPosCur && this.frScrollDelta == 0)
          this.muteUntilRelease = false;
        if (this.axisType == InputRig.AxisType.Delta)
          this.muteUntilRelease = false;
      }
      if (this.analogToDigitalNegCur || this.frDigitalNeg)
      {
        if (this.affectSourceKeys)
        {
          rig.SetKeyCode(this.affectedKeyNegative);
        }
        else
        {
          rig.SetKeyCode(this.keyboardNegative);
          rig.SetKeyCode(this.keyboardNegativeAlt0);
          rig.SetKeyCode(this.keyboardNegativeAlt1);
          rig.SetKeyCode(this.keyboardNegativeAlt2);
        }
      }
      if (this.analogToDigitalPosCur || this.frDigitalPos)
      {
        if (this.affectSourceKeys)
        {
          rig.SetKeyCode(this.affectedKeyPositive);
        }
        else
        {
          rig.SetKeyCode(this.keyboardPositive);
          rig.SetKeyCode(this.keyboardPositiveAlt0);
          rig.SetKeyCode(this.keyboardPositiveAlt1);
          rig.SetKeyCode(this.keyboardPositiveAlt2);
        }
      }
      this.frAnalogPos = 0.0f;
      this.frAnalogNeg = 0.0f;
      this.frMouseDeltaPos = 0.0f;
      this.frMouseDeltaNeg = 0.0f;
      this.frTouchDeltaPos = 0.0f;
      this.frTouchDeltaNeg = 0.0f;
      this.frNormalizedDeltaPos = 0.0f;
      this.frNormalizedDeltaNeg = 0.0f;
      this.frScrollDelta = 0;
      this.frDigitalPos = false;
      this.frDigitalNeg = false;
    }

    public void Set(float v, InputRig.InputSource source)
    {
      switch (source)
      {
        case InputRig.InputSource.Digital:
          if ((double) Mathf.Abs(v) <= 0.5)
            break;
          this.SetSignedDigital((double) v >= 0.0);
          break;
        case InputRig.InputSource.Analog:
          this.SetAnalog(v);
          break;
        case InputRig.InputSource.MouseDelta:
          this.SetMouseDelta(v);
          break;
        case InputRig.InputSource.TouchDelta:
          this.SetTouchDelta(v);
          break;
        case InputRig.InputSource.NormalizedDelta:
          this.SetNormalizedDelta(v);
          break;
        case InputRig.InputSource.Scroll:
          this.SetScrollDelta(Mathf.RoundToInt(v));
          break;
      }
    }

    public void SetAnalog(float v)
    {
      this.frAnalogPos = CFUtils.ApplyPositveDeltaInput(this.frAnalogPos, v);
      this.frAnalogNeg = CFUtils.ApplyNegativeDeltaInput(this.frAnalogNeg, v);
    }

    public void SetDigital(bool digital) => this.frDigitalPos = digital;

    public void SetSignedDigital(bool vpositive)
    {
      if (vpositive)
        this.frDigitalPos = true;
      else
        this.frDigitalNeg = true;
    }

    public void SetScrollDelta(int scrollDelta)
    {
      this.frScrollDelta = CFUtils.ApplyDeltaInputInt(this.frScrollDelta, scrollDelta);
    }

    public void SetTouchDelta(float touchDelta)
    {
      this.frTouchDeltaPos = CFUtils.ApplyPositveDeltaInput(this.frTouchDeltaPos, touchDelta);
      this.frTouchDeltaNeg = CFUtils.ApplyNegativeDeltaInput(this.frTouchDeltaNeg, touchDelta);
    }

    public void SetMouseDelta(float mouseDelta)
    {
      this.frMouseDeltaPos = CFUtils.ApplyPositveDeltaInput(this.frMouseDeltaPos, mouseDelta);
      this.frMouseDeltaNeg = CFUtils.ApplyNegativeDeltaInput(this.frMouseDeltaNeg, mouseDelta);
    }

    public void SetNormalizedDelta(float normalizedDelta)
    {
      this.frNormalizedDeltaPos = CFUtils.ApplyPositveDeltaInput(this.frNormalizedDeltaPos, normalizedDelta);
      this.frNormalizedDeltaNeg = CFUtils.ApplyNegativeDeltaInput(this.frNormalizedDeltaNeg, normalizedDelta);
    }

    public float GetAnalog()
    {
      return this.axisType != InputRig.AxisType.ScrollWheel ? this.val * this.scale : this.val;
    }

    public float GetAnalogRaw()
    {
      return this.axisType != InputRig.AxisType.ScrollWheel ? this.valRaw * this.scale : this.valRaw;
    }

    public bool IsControlledByInput()
    {
      return this.frDigitalNeg || this.frDigitalPos || (double) Mathf.Abs(this.frAnalogNeg) > 1.0 / 1000.0 || (double) Mathf.Abs(this.frAnalogPos) > 1.0 / 1000.0 || (double) Mathf.Abs(this.frMouseDeltaNeg) > 1.0 / 1000.0 || (double) Mathf.Abs(this.frMouseDeltaPos) > 1.0 / 1000.0 || (double) Mathf.Abs(this.frNormalizedDeltaNeg) > 1.0 / 1000.0 || (double) Mathf.Abs(this.frNormalizedDeltaPos) > 1.0 / 1000.0 || (double) Mathf.Abs(this.frTouchDeltaNeg) > 1.0 / 1000.0 || (double) Mathf.Abs(this.frTouchDeltaPos) > 1.0 / 1000.0 || this.frScrollDelta != 0;
    }

    public bool GetButton() => this.digiCur;

    public bool GetButtonDown() => !this.digiPrev && this.digiCur;

    public bool GetButtonUp() => this.digiPrev && !this.digiCur;

    public int GetSupportedInputSourceMask()
    {
      int supportedInputSourceMask = 0;
      switch (this.axisType)
      {
        case InputRig.AxisType.UnsignedAnalog:
        case InputRig.AxisType.SignedAnalog:
          supportedInputSourceMask = 35;
          break;
        case InputRig.AxisType.Digital:
          supportedInputSourceMask = 35;
          break;
        case InputRig.AxisType.ScrollWheel:
          supportedInputSourceMask = 35;
          break;
        case InputRig.AxisType.Delta:
          supportedInputSourceMask = 63 /*0x3F*/;
          break;
      }
      return supportedInputSourceMask;
    }

    public bool DoesSupportInputSource(InputRig.InputSource source)
    {
      return (this.GetSupportedInputSourceMask() & 1 << (int) (source & (InputRig.InputSource) 31 /*0x1F*/)) != 0;
    }

    private bool IsSignedAxis()
    {
      return this.axisType == InputRig.AxisType.Delta || this.axisType == InputRig.AxisType.ScrollWheel || this.axisType == InputRig.AxisType.SignedAnalog;
    }

    public bool DoesAffectKeyCode(KeyCode key)
    {
      if (!this.affectSourceKeys)
      {
        if (this.affectedKeyPositive == key || this.IsSignedAxis() && this.affectedKeyNegative == key)
          return true;
      }
      else if (key == this.keyboardPositive || key == this.keyboardPositiveAlt0 || key == this.keyboardPositiveAlt1 || key == this.keyboardPositiveAlt2 || this.IsSignedAxis() && (key == this.keyboardNegative || key == this.keyboardNegativeAlt0 || key == this.keyboardNegativeAlt1 || key == this.keyboardNegativeAlt2))
        return true;
      return false;
    }
  }

  [Serializable]
  public class AxisConfigCollection(InputRig rig, int capacity) : 
    InputRig.NamedConfigCollection<InputRig.AxisConfig>(rig, capacity)
  {
    public InputRig.AxisConfig Add(string name, InputRig.AxisType axisType, bool undoable)
    {
      InputRig.AxisConfig axisConfig1 = this.Get(name);
      if (axisConfig1 != null)
        return axisConfig1;
      InputRig.AxisConfig axisConfig2 = new InputRig.AxisConfig();
      axisConfig2.name = name;
      axisConfig2.axisType = axisType;
      this.list.Add(axisConfig2);
      return axisConfig2;
    }

    public void ApplyKeyboardInput()
    {
      for (int index = 0; index < this.list.Count; ++index)
        this.list[index].ApplyKeyboardInput();
    }

    public void MuteAllUntilRelease()
    {
      for (int index = 0; index < this.list.Count; ++index)
        this.list[index].MuteUntilRelease();
    }
  }

  [Serializable]
  public class AutomaticInputConfig : InputRig.NamedConfigElement
  {
    public DigitalBinding targetBinding;
    public DisablingConditionSet disablingConditions;
    [NonSerialized]
    private bool disabledByConditions;
    public List<InputRig.AutomaticInputConfig.RelatedAxis> relatedAxisList;
    public List<InputRig.AutomaticInputConfig.RelatedKey> relatedKeyList;

    public AutomaticInputConfig()
    {
      this.targetBinding = new DigitalBinding();
      this.disabledByConditions = false;
      this.relatedAxisList = new List<InputRig.AutomaticInputConfig.RelatedAxis>();
      this.relatedKeyList = new List<InputRig.AutomaticInputConfig.RelatedKey>();
      this.disablingConditions = new DisablingConditionSet((InputRig) null);
      this.disablingConditions.mobileModeRelation = DisablingConditionSet.MobileModeRelation.EnabledOnlyInMobileMode;
    }

    public void SetRig(InputRig rig)
    {
      this.disablingConditions.SetRig(rig);
      this.OnDisablingConditionsChange();
    }

    public void OnDisablingConditionsChange()
    {
      this.disabledByConditions = this.disablingConditions.IsInEffect();
    }

    public override void Update(InputRig rig)
    {
      if (this.disabledByConditions)
        return;
      for (int index = 0; index < this.relatedKeyList.Count; ++index)
      {
        if (!this.relatedKeyList[index].IsEnabling(rig))
          return;
      }
      for (int index = 0; index < this.relatedAxisList.Count; ++index)
      {
        if (!this.relatedAxisList[index].IsEnabling(rig))
          return;
      }
      this.targetBinding.Sync(true, rig, true);
    }

    [Serializable]
    public class RelatedAxis
    {
      public string axisName;
      public bool mustBeControlledByInput;
      private int axisId;

      public RelatedAxis() => this.axisName = string.Empty;

      public bool IsEnabling(InputRig rig)
      {
        InputRig.AxisConfig axisConfig = rig.GetAxisConfig(this.axisName, ref this.axisId);
        return axisConfig == null || axisConfig.IsControlledByInput() == this.mustBeControlledByInput;
      }
    }

    [Serializable]
    public class RelatedKey
    {
      public KeyCode key;
      public bool mustBeControlledByInput;

      public bool IsEnabling(InputRig rig)
      {
        return this.key == KeyCode.None || rig.GetKey(this.key) == this.mustBeControlledByInput;
      }
    }
  }

  [Serializable]
  public class AutomaticInputConfigCollection(InputRig rig) : 
    InputRig.NamedConfigCollection<InputRig.AutomaticInputConfig>(rig, 0)
  {
    public void SetRig(InputRig rig)
    {
      for (int index = 0; index < this.list.Count; ++index)
        this.list[index].SetRig(rig);
    }

    public InputRig.AutomaticInputConfig Add(string name, bool createUndo)
    {
      InputRig.AutomaticInputConfig automaticInputConfig = new InputRig.AutomaticInputConfig();
      automaticInputConfig.name = name;
      automaticInputConfig.SetRig(this.rig);
      this.list.Add(automaticInputConfig);
      return automaticInputConfig;
    }

    public void OnDisablingConditionsChange()
    {
      for (int index = 0; index < this.list.Count; ++index)
        this.list[index].OnDisablingConditionsChange();
    }
  }

  public enum NamedConfigEnum
  {
    None,
    Jump,
    Fire1,
    MouseScrollWheel,
    Vertical,
    Horizontal,
    MouseY,
    MouseX,
    Skill_N,
    Action,
    Fire3,
    FocusState,
    FocusGear,
    ScrollWheel,
    DashRun,
    ChangeSpeeds,
    SpeedChange,
    Skill_Team_QTE1,
    Skill_Team_QTE2,
    Reload1,
    JumpFly,
    FlyDown,
    SupportWheel,
  }

  public static class NamedConfigConfig
  {
    public static Dictionary<string, int> StringToEnum = new Dictionary<string, int>()
    {
      {
        "Jump",
        1
      },
      {
        "Fire1",
        2
      },
      {
        "Mouse ScrollWheel",
        3
      },
      {
        "Vertical",
        4
      },
      {
        "Horizontal",
        5
      },
      {
        "Mouse Y",
        6
      },
      {
        "Mouse X",
        7
      },
      {
        "Skill_N",
        8
      },
      {
        "Action",
        9
      },
      {
        "Fire3",
        10
      },
      {
        "FocusState",
        11
      },
      {
        "FocusGear",
        12
      },
      {
        "SupportWheel",
        22
      },
      {
        "Mouse ScrollWheel Secondary",
        13
      },
      {
        "DashRun",
        14
      },
      {
        "Change Speeds",
        15
      },
      {
        "SpeedChange",
        16 /*0x10*/
      },
      {
        "Skill_Team_QTE1",
        17
      },
      {
        "Skill_Team_QTE2",
        18
      },
      {
        "Reload1",
        19
      },
      {
        "JumpFly",
        20
      },
      {
        "FlyDown",
        21
      }
    };
    public static Dictionary<string, int> StringToInt = new Dictionary<string, int>();
  }

  public class NamedConfigElement
  {
    public string name;
    private static Dictionary<string, int> s_nameToEnumCache = new Dictionary<string, int>(128 /*0x80*/);
    private static Dictionary<int, HashSet<int>> s_enumEqualsCache = new Dictionary<int, HashSet<int>>(128 /*0x80*/);

    public int Enum { get; set; }

    public bool NameEqual(string axisName)
    {
      if (axisName == null)
        return false;
      if (this.Enum == 0)
      {
        int num1;
        if (InputRig.NamedConfigConfig.StringToEnum.TryGetValue(this.name, out num1))
        {
          this.Enum = num1;
        }
        else
        {
          int num2;
          if (InputRig.NamedConfigConfig.StringToInt.TryGetValue(this.name, out num2))
          {
            this.Enum = num2;
          }
          else
          {
            int result;
            if (int.TryParse(this.name, out result))
            {
              InputRig.NamedConfigConfig.StringToInt[this.name] = result;
              this.Enum = result;
            }
            else
              Debug.LogError((object) $"未录入{this.name} 需添加 NamedConfigConfig.StringToEnum 字典中");
          }
        }
      }
      int num3;
      if (!InputRig.NamedConfigElement.s_nameToEnumCache.TryGetValue(axisName, out num3))
      {
        int num4;
        if (InputRig.NamedConfigConfig.StringToEnum.TryGetValue(axisName, out num4))
        {
          num3 = num4;
        }
        else
        {
          int result;
          if (int.TryParse(axisName, out result))
          {
            num3 = result;
          }
          else
          {
            num3 = axisName.GetHashCode();
            Debug.LogWarning((object) $"未录入{axisName} 需添加 NamedConfigConfig.StringToEnum 字典中");
          }
        }
        InputRig.NamedConfigElement.s_nameToEnumCache[axisName] = num3;
      }
      HashSet<int> intSet;
      if (!InputRig.NamedConfigElement.s_enumEqualsCache.TryGetValue(this.Enum, out intSet))
      {
        intSet = new HashSet<int>();
        InputRig.NamedConfigElement.s_enumEqualsCache[this.Enum] = intSet;
      }
      if (intSet.Contains(num3))
        return true;
      if (intSet.Contains(-num3))
        return false;
      int num5 = this.Enum == num3 ? 1 : 0;
      if (num5 != 0)
      {
        intSet.Add(num3);
        return num5 != 0;
      }
      intSet.Add(-num3);
      return num5 != 0;
    }

    public virtual void Reset()
    {
    }

    public virtual void Update(InputRig rig)
    {
    }
  }

  [Serializable]
  public class NamedConfigCollection<T> where T : InputRig.NamedConfigElement, new()
  {
    public List<T> list;
    public Dictionary<string, T> cache;
    [NonSerialized]
    protected InputRig rig;
    private Dictionary<int, T> _hashCache = new Dictionary<int, T>(64 /*0x40*/);

    public NamedConfigCollection(InputRig rig, int capacity)
    {
      this.rig = rig;
      this.list = new List<T>(capacity);
      this.cache = new Dictionary<string, T>(capacity);
    }

    public void ResetAll()
    {
      int count = this.list.Count;
      for (int index = 0; index < count; ++index)
        this.list[index].Reset();
    }

    public void Update(InputRig rig)
    {
      int count = this.list.Count;
      for (int index = 0; index < count; ++index)
        this.list[index].Update(rig);
    }

    public T Get(string name, ref int cachedId)
    {
      if (cachedId >= 0 && cachedId < this.list.Count)
        return this.list[cachedId];
      int count = this.list.Count;
      for (int index = 0; index < count; ++index)
      {
        if (this.list[index].NameEqual(name))
        {
          cachedId = index;
          return this.list[index];
        }
      }
      return default (T);
    }

    public T Get(string name)
    {
      if (name == null)
        return default (T);
      int hashCode = name.GetHashCode();
      T obj1;
      if (this._hashCache.TryGetValue(hashCode, out obj1))
        return obj1;
      T obj2;
      if (this.cache.TryGetValue(name, out obj2))
      {
        this._hashCache[hashCode] = obj2;
        return obj2;
      }
      int count = this.list.Count;
      for (int index = 0; index < count; ++index)
      {
        if (this.list[index].NameEqual(name))
        {
          obj2 = this.list[index];
          this.cache[name] = obj2;
          this._hashCache[hashCode] = obj2;
          return obj2;
        }
      }
      return default (T);
    }
  }

  [Serializable]
  public class TiltConfig : IBindingContainer
  {
    [NonSerialized]
    private InputRig rig;
    public TiltState tiltState;
    private int digitalRollDirection;
    private int digitalPitchDirection;
    private bool disabledByRigSwitches;
    public DisablingConditionSet disablingConditions;
    public AnalogConfig rollAnalogConfig;
    public AnalogConfig pitchAnalogConfig;
    public AxisBinding rollBinding;
    public AxisBinding pitchBinding;
    public DigitalBinding rollLeftBinding;
    public DigitalBinding rollRightBinding;
    public DigitalBinding pitchForwardBinding;
    public DigitalBinding pitchBackwardBinding;

    public TiltConfig(InputRig rig)
    {
      this.rig = rig;
      this.tiltState = new TiltState();
      this.rollAnalogConfig = new AnalogConfig();
      this.pitchAnalogConfig = new AnalogConfig();
      this.rollAnalogConfig.analogDeadZone = 0.3f;
      this.pitchAnalogConfig.analogDeadZone = 0.3f;
      this.disablingConditions = new DisablingConditionSet(rig);
      this.disablingConditions.disableWhenCursorIsUnlocked = false;
      this.disablingConditions.disableWhenTouchScreenInactive = false;
      this.disablingConditions.mobileModeRelation = DisablingConditionSet.MobileModeRelation.EnabledOnlyInMobileMode;
      this.rollBinding = new AxisBinding("Horizontal", false);
      this.pitchBinding = new AxisBinding("Vertical", false);
      this.rollLeftBinding = new DigitalBinding();
      this.rollRightBinding = new DigitalBinding();
      this.pitchForwardBinding = new DigitalBinding();
      this.pitchBackwardBinding = new DigitalBinding();
    }

    public void Reset()
    {
      this.digitalPitchDirection = 0;
      this.digitalRollDirection = 0;
      this.tiltState.Reset();
      this.OnDisablingConditionsChange();
    }

    public void OnDisablingConditionsChange()
    {
      this.disabledByRigSwitches = this.disablingConditions.IsInEffect();
    }

    public bool IsEnabled() => !this.disabledByRigSwitches;

    public void Update()
    {
      this.tiltState.InternalApplyVector(Input.acceleration);
      this.tiltState.Update();
      Vector2 analog = this.tiltState.GetAnalog();
      this.digitalRollDirection = this.rollAnalogConfig.GetSignedDigitalVal(analog.x, this.digitalRollDirection);
      this.digitalPitchDirection = this.pitchAnalogConfig.GetSignedDigitalVal(analog.y, this.digitalPitchDirection);
      if (!this.IsEnabled())
        return;
      if (this.rollBinding.enabled)
        this.rollBinding.SyncFloat(this.rollAnalogConfig.GetAnalogVal(analog.x), InputRig.InputSource.Analog, this.rig);
      if (this.pitchBinding.enabled)
        this.pitchBinding.SyncFloat(this.pitchAnalogConfig.GetAnalogVal(analog.y), InputRig.InputSource.Analog, this.rig);
      if (this.digitalRollDirection != 0)
        (this.digitalRollDirection < 0 ? this.rollLeftBinding : this.rollRightBinding).Sync(true, this.rig);
      if (this.digitalPitchDirection == 0)
        return;
      (this.digitalPitchDirection < 0 ? this.pitchBackwardBinding : this.pitchForwardBinding).Sync(true, this.rig);
    }

    public bool IsBoundToAxis(string axisName, InputRig rig)
    {
      return this.rollBinding.IsBoundToAxis(axisName, rig) || this.pitchBinding.IsBoundToAxis(axisName, rig) || this.rollLeftBinding.IsBoundToAxis(axisName, rig) || this.rollRightBinding.IsBoundToAxis(axisName, rig) || this.pitchForwardBinding.IsBoundToAxis(axisName, rig) || this.pitchBackwardBinding.IsBoundToAxis(axisName, rig);
    }

    public bool IsBoundToKey(KeyCode key, InputRig rig)
    {
      return this.rollBinding.IsBoundToKey(key, rig) || this.pitchBinding.IsBoundToKey(key, rig) || this.rollLeftBinding.IsBoundToKey(key, rig) || this.rollRightBinding.IsBoundToKey(key, rig) || this.pitchForwardBinding.IsBoundToKey(key, rig) || this.pitchBackwardBinding.IsBoundToKey(key, rig);
    }

    public bool IsEmulatingTouches() => false;

    public bool IsEmulatingMousePosition() => false;

    public void GetSubBindingDescriptions(
      BindingDescriptionList descList,
      UnityEngine.Object undoObject,
      string parentMenuPath)
    {
      descList.Add(this.rollBinding, InputRig.InputSource.Analog, "Roll Angle (Analog)", parentMenuPath, undoObject);
      descList.Add(this.pitchBinding, InputRig.InputSource.Analog, "Pitch Angle (Analog)", parentMenuPath, undoObject);
      descList.Add((InputBindingBase) this.rollLeftBinding, "Roll Left (Digital)", parentMenuPath, undoObject);
      descList.Add((InputBindingBase) this.rollRightBinding, "Roll Right (Digital)", parentMenuPath, undoObject);
      descList.Add((InputBindingBase) this.pitchForwardBinding, "Pitch Forward (Digital)", parentMenuPath, undoObject);
      descList.Add((InputBindingBase) this.pitchBackwardBinding, "Pitch Backward (Digital)", parentMenuPath, undoObject);
    }
  }

  [Serializable]
  public class ScrollWheelState : IBindingContainer
  {
    private InputRig rig;
    public ScrollDeltaBinding horzScrollDeltaBinding;
    public ScrollDeltaBinding vertScrollDeltaBinding;
    private Vector2 _lastMouseScroll;
    private bool _hasScrollInput;

    public ScrollWheelState(InputRig rig)
    {
      this.rig = rig;
      this.vertScrollDeltaBinding = new ScrollDeltaBinding("Mouse ScrollWheel", true);
      this.horzScrollDeltaBinding = new ScrollDeltaBinding("Mouse ScrollWheel Secondary", true);
    }

    public void Reset()
    {
      this._lastMouseScroll = Vector2.zero;
      this._hasScrollInput = false;
    }

    public void Update()
    {
      Vector2 mouseScrollDelta = Input.mouseScrollDelta;
      if (mouseScrollDelta == Vector2.zero && this._lastMouseScroll == Vector2.zero && !this._hasScrollInput)
        return;
      this._lastMouseScroll = mouseScrollDelta;
      this._hasScrollInput = mouseScrollDelta != Vector2.zero;
      if ((double) mouseScrollDelta.x != 0.0 || this.horzScrollDeltaBinding.deltaBinding.enabled)
        this.horzScrollDeltaBinding.SyncScrollDelta(Mathf.RoundToInt(mouseScrollDelta.x), this.rig);
      if ((double) mouseScrollDelta.y == 0.0 && !this.vertScrollDeltaBinding.deltaBinding.enabled)
        return;
      this.vertScrollDeltaBinding.SyncScrollDelta(Mathf.RoundToInt(mouseScrollDelta.y), this.rig);
    }

    public Vector2 GetDelta()
    {
      Vector2 mouseScrollDelta = Input.mouseScrollDelta;
      if ((UnityEngine.Object) this.rig == (UnityEngine.Object) null)
        return mouseScrollDelta;
      if (this.horzScrollDeltaBinding.deltaBinding.enabled)
        mouseScrollDelta.x = this.horzScrollDeltaBinding.deltaBinding.GetAxis(this.rig);
      if (this.vertScrollDeltaBinding.deltaBinding.enabled)
        mouseScrollDelta.y = this.vertScrollDeltaBinding.deltaBinding.GetAxis(this.rig);
      return mouseScrollDelta;
    }

    public bool IsBoundToAxis(string axisName, InputRig rig)
    {
      return this.horzScrollDeltaBinding.IsBoundToAxis(axisName, rig) || this.vertScrollDeltaBinding.IsBoundToAxis(axisName, rig);
    }

    public bool IsBoundToKey(KeyCode key, InputRig rig)
    {
      return this.horzScrollDeltaBinding.IsBoundToKey(key, rig) || this.vertScrollDeltaBinding.IsBoundToKey(key, rig);
    }

    public bool IsEmulatingTouches() => false;

    public bool IsEmulatingMousePosition() => false;

    public void GetSubBindingDescriptions(
      BindingDescriptionList descList,
      UnityEngine.Object undoObject,
      string parentMenuPath)
    {
      descList.Add((InputBindingBase) this.vertScrollDeltaBinding, "Vertical/Primary Scroll Wheel Delta", parentMenuPath, undoObject);
      descList.Add((InputBindingBase) this.horzScrollDeltaBinding, "Horizontal/Secondary Scroll Wheel Delta", parentMenuPath, undoObject);
    }
  }

  [Serializable]
  public class MouseConfig : IBindingContainer
  {
    private InputRig rig;
    public AxisBinding horzDeltaBinding;
    public AxisBinding vertDeltaBinding;
    private Vector2 mousePos;
    private Vector2 frMousePos;
    private int frMousePosPrio;

    public MouseConfig(InputRig rig)
    {
      this.rig = rig;
      this.horzDeltaBinding = new AxisBinding("Mouse X", false);
      this.vertDeltaBinding = new AxisBinding("Mouse Y", false);
    }

    public void Reset()
    {
    }

    public void SetPosition(Vector2 pos, int prio)
    {
      if (prio <= this.frMousePosPrio)
        return;
      this.frMousePos = pos;
      this.frMousePosPrio = prio;
    }

    public Vector3 GetPosition() => (Vector3) this.mousePos;

    private bool IsMouseDeltaUsable()
    {
      if (!CF2Input.IsInMobileMode())
        return true;
      return Input.touchSupported && Input.mousePresent && !Input.simulateMouseWithTouches && CFCursor.lockState == CursorLockMode.Locked;
    }

    private bool IsMousePositionUsable()
    {
      if (!CF2Input.IsInMobileMode())
        return true;
      return Input.touchSupported && Input.mousePresent && !Input.simulateMouseWithTouches && CFCursor.lockState != CursorLockMode.Locked;
    }

    public void Update()
    {
      if (this.IsMouseDeltaUsable())
      {
        this.horzDeltaBinding.SyncFloat(Input.GetAxisRaw("cfMouseX"), InputRig.InputSource.MouseDelta, this.rig);
        this.vertDeltaBinding.SyncFloat(Input.GetAxisRaw("cfMouseY"), InputRig.InputSource.MouseDelta, this.rig);
      }
      if (this.IsMousePositionUsable())
        this.SetPosition((Vector2) Input.mousePosition, -1);
      this.mousePos = this.frMousePos;
      this.frMousePosPrio = -10;
    }

    public bool IsBoundToAxis(string axisName, InputRig rig)
    {
      return this.horzDeltaBinding.IsBoundToAxis(axisName, rig) || this.vertDeltaBinding.IsBoundToAxis(axisName, rig);
    }

    public bool IsBoundToKey(KeyCode key, InputRig rig)
    {
      return this.horzDeltaBinding.IsBoundToKey(key, rig) || this.vertDeltaBinding.IsBoundToKey(key, rig);
    }

    public bool IsEmulatingTouches() => false;

    public bool IsEmulatingMousePosition() => false;

    public void GetSubBindingDescriptions(
      BindingDescriptionList descList,
      UnityEngine.Object undoObject,
      string parentMenuPath)
    {
      descList.Add(this.horzDeltaBinding, InputRig.InputSource.MouseDelta, "Horz. Mouse Delta", parentMenuPath, undoObject);
      descList.Add(this.vertDeltaBinding, InputRig.InputSource.MouseDelta, "Vert. Mouse Delta", parentMenuPath, undoObject);
    }
  }
}

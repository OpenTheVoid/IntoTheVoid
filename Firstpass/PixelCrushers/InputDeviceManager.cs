// Decompiled with JetBrains decompiler
// Type: PixelCrushers.InputDeviceManager
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

#nullable disable
namespace PixelCrushers;

[AddComponentMenu("")]
public class InputDeviceManager : MonoBehaviour
{
  [Tooltip("Current input mode.")]
  public InputDevice inputDevice;
  [Tooltip("If any of these keycodes are pressed, current device is joystick.")]
  public KeyCode[] joystickKeyCodesToCheck = new KeyCode[4]
  {
    KeyCode.JoystickButton0,
    KeyCode.JoystickButton1,
    KeyCode.JoystickButton2,
    KeyCode.JoystickButton7
  };
  [Tooltip("If any of these buttons are pressed, current device is joystick. Must be defined in Input Manager.")]
  public string[] joystickButtonsToCheck = new string[0];
  [Tooltip("If any of these axes are greater than Joystick Axis Threshold, current device is joystick. Must be defined in Input Manager.")]
  public string[] joystickAxesToCheck = new string[0];
  [Tooltip("Joystick axis values must be above this threshold to switch to joystick mode.")]
  public float joystickAxisThreshold = 0.5f;
  [Tooltip("If any of these buttons are pressed, current device is keyboard (unless device is currently mouse).")]
  public string[] keyButtonsToCheck = new string[0];
  [Tooltip("If any of these keys are pressed, current device is keyboard (unless device is currently mouse).")]
  public KeyCode[] keyCodesToCheck = new KeyCode[1]
  {
    KeyCode.Escape
  };
  [Tooltip("Always enable joystick/keyboard navigation even in Mouse mode.")]
  public bool alwaysAutoFocus;
  [Tooltip("Switch to mouse control if player clicks mouse buttons or moves mouse.")]
  public bool detectMouseControl = true;
  [Tooltip("If mouse moves more than this, current device is mouse.")]
  public float mouseMoveThreshold = 0.1f;
  [Tooltip("Hide cursor in joystick/key mode, show in mouse mode.")]
  public bool controlCursorState = true;
  [Tooltip("When paused and device is mouse, make sure cursor is visible.")]
  public bool enforceCursorOnPause;
  [Tooltip("Enable GraphicRaycasters (which detect cursor clicks on UI elements) only when device is mouse.")]
  public bool controlGraphicRaycasters;
  [Tooltip("If any of these keycodes are pressed, go back to the previous menu.")]
  public KeyCode[] backKeyCodes = new KeyCode[1]
  {
    KeyCode.JoystickButton1
  };
  [Tooltip("If any of these buttons are pressed, go back to the previous menu.")]
  public string[] backButtons = new string[1]{ "Cancel" };
  [Tooltip("'Submit' input button defined on Event System.")]
  public string submitButton = "Submit";
  [Tooltip("Survive scene changes and only allow one instance.")]
  public bool singleton = true;
  public UnityEvent onUseKeyboard = new UnityEvent();
  public UnityEvent onUseJoystick = new UnityEvent();
  public UnityEvent onUseMouse = new UnityEvent();
  public UnityEvent onUseTouch = new UnityEvent();
  public InputDeviceManager.GetButtonDownDelegate GetButtonDown;
  public InputDeviceManager.GetButtonDownDelegate GetButtonUp;
  public InputDeviceManager.GetAxisDelegate GetInputAxis;
  private Vector3 m_lastMousePosition;
  private bool m_ignoreMouse;
  private static InputDeviceManager m_instance;

  public static InputDeviceManager instance
  {
    get => InputDeviceManager.m_instance;
    set => InputDeviceManager.m_instance = value;
  }

  public static InputDevice currentInputDevice
  {
    get
    {
      return !((UnityEngine.Object) InputDeviceManager.m_instance != (UnityEngine.Object) null) ? InputDevice.Joystick : InputDeviceManager.m_instance.inputDevice;
    }
  }

  public static bool deviceUsesCursor => InputDeviceManager.currentInputDevice == InputDevice.Mouse;

  public static bool autoFocus
  {
    get
    {
      return (UnityEngine.Object) InputDeviceManager.instance != (UnityEngine.Object) null && InputDeviceManager.instance.alwaysAutoFocus || InputDeviceManager.currentInputDevice == InputDevice.Joystick || InputDeviceManager.currentInputDevice == InputDevice.Keyboard;
    }
  }

  public static bool isBackButtonDown
  {
    get
    {
      return (UnityEngine.Object) InputDeviceManager.m_instance != (UnityEngine.Object) null && InputDeviceManager.m_instance.IsBackButtonDown();
    }
  }

  public static bool IsButtonDown(string buttonName)
  {
    return !((UnityEngine.Object) InputDeviceManager.m_instance != (UnityEngine.Object) null) || InputDeviceManager.m_instance.GetButtonDown == null ? InputDeviceManager.DefaultGetButtonDown(buttonName) : InputDeviceManager.m_instance.GetButtonDown(buttonName);
  }

  public static bool IsButtonUp(string buttonName)
  {
    return !((UnityEngine.Object) InputDeviceManager.m_instance != (UnityEngine.Object) null) || InputDeviceManager.m_instance.GetButtonUp == null ? InputDeviceManager.DefaultGetButtonUp(buttonName) : InputDeviceManager.m_instance.GetButtonUp(buttonName);
  }

  public static bool IsKeyDown(KeyCode keyCode) => InputDeviceManager.DefaultGetKeyDown(keyCode);

  public static bool IsAnyKeyDown() => InputDeviceManager.DefaultGetAnyKeyDown();

  public static float GetAxis(string axisName)
  {
    return !((UnityEngine.Object) InputDeviceManager.m_instance != (UnityEngine.Object) null) || InputDeviceManager.m_instance.GetInputAxis == null ? InputDeviceManager.DefaultGetAxis(axisName) : InputDeviceManager.m_instance.GetInputAxis(axisName);
  }

  public static Vector3 GetMousePosition() => InputDeviceManager.DefaultGetMousePosition();

  public void Awake()
  {
    if ((UnityEngine.Object) InputDeviceManager.m_instance != (UnityEngine.Object) null && this.singleton)
    {
      UnityEngine.Object.Destroy((UnityEngine.Object) this.gameObject);
    }
    else
    {
      InputDeviceManager.m_instance = this;
      this.GetButtonDown = new InputDeviceManager.GetButtonDownDelegate(InputDeviceManager.DefaultGetButtonDown);
      this.GetButtonUp = new InputDeviceManager.GetButtonDownDelegate(InputDeviceManager.DefaultGetButtonUp);
      this.GetInputAxis = new InputDeviceManager.GetAxisDelegate(InputDeviceManager.DefaultGetAxis);
      if (this.singleton)
      {
        this.transform.SetParent((Transform) null);
        UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) this.gameObject);
      }
    }
    SceneManager.sceneLoaded += new UnityAction<Scene, LoadSceneMode>(this.OnSceneLoaded);
  }

  public void OnDestroy()
  {
    SceneManager.sceneLoaded -= new UnityAction<Scene, LoadSceneMode>(this.OnSceneLoaded);
  }

  public void Start()
  {
    this.m_lastMousePosition = InputDeviceManager.GetMousePosition();
    this.SetInputDevice(this.inputDevice);
    this.BrieflyIgnoreMouseMovement();
  }

  private void OnSceneLoaded(Scene scene, LoadSceneMode mode) => this.BrieflyIgnoreMouseMovement();

  public void SetInputDevice(InputDevice newDevice)
  {
    this.inputDevice = newDevice;
    this.SetCursor(InputDeviceManager.deviceUsesCursor);
    this.SetGraphicRaycasters(InputDeviceManager.deviceUsesCursor);
    switch (this.inputDevice)
    {
      case InputDevice.Joystick:
        this.onUseJoystick.Invoke();
        break;
      case InputDevice.Keyboard:
        this.onUseKeyboard.Invoke();
        break;
      case InputDevice.Mouse:
        EventSystem current = EventSystem.current;
        Selectable component = !((UnityEngine.Object) current != (UnityEngine.Object) null) || !((UnityEngine.Object) current.currentSelectedGameObject != (UnityEngine.Object) null) ? (Selectable) null : current.currentSelectedGameObject.GetComponent<Selectable>();
        if ((UnityEngine.Object) component != (UnityEngine.Object) null)
          component.OnDeselect((BaseEventData) null);
        this.onUseMouse.Invoke();
        break;
      case InputDevice.Touch:
        this.onUseTouch.Invoke();
        break;
    }
  }

  private void SetGraphicRaycasters(bool deviceUsesCursor)
  {
    if (!this.controlGraphicRaycasters)
      return;
    foreach (Behaviour behaviour in UnityEngine.Object.FindObjectsOfType<GraphicRaycaster>())
      behaviour.enabled = deviceUsesCursor;
  }

  public void Update()
  {
    switch (this.inputDevice)
    {
      case InputDevice.Joystick:
        if (this.IsUsingMouse())
        {
          this.SetInputDevice(InputDevice.Mouse);
          break;
        }
        if (!this.IsUsingKeyboard())
          break;
        this.SetInputDevice(InputDevice.Mouse);
        break;
      case InputDevice.Keyboard:
        if (this.IsUsingMouse())
        {
          this.SetInputDevice(InputDevice.Mouse);
          break;
        }
        if (!this.IsUsingJoystick())
          break;
        this.SetInputDevice(InputDevice.Joystick);
        break;
      case InputDevice.Mouse:
        if (!this.IsUsingJoystick())
          break;
        this.SetInputDevice(InputDevice.Joystick);
        break;
      case InputDevice.Touch:
        if (this.IsUsingMouse())
        {
          this.SetInputDevice(InputDevice.Mouse);
          break;
        }
        if (!this.IsUsingKeyboard())
          break;
        this.SetInputDevice(InputDevice.Mouse);
        break;
    }
  }

  public bool IsUsingJoystick()
  {
    try
    {
      for (int index = 0; index < this.joystickKeyCodesToCheck.Length; ++index)
      {
        if (InputDeviceManager.IsKeyDown(this.joystickKeyCodesToCheck[index]))
          return true;
      }
      for (int index = 0; index < this.joystickButtonsToCheck.Length; ++index)
      {
        if (this.GetButtonDown(this.joystickButtonsToCheck[index]))
          return true;
      }
      for (int index = 0; index < this.joystickAxesToCheck.Length; ++index)
      {
        if ((double) Mathf.Abs(InputDeviceManager.DefaultGetAxis(this.joystickAxesToCheck[index])) > (double) this.joystickAxisThreshold)
          return true;
      }
    }
    catch (ArgumentException ex)
    {
      Debug.LogError((object) $"Some input settings listed on the Input Device Manager component are missing from Unity's Input Manager. To automatically add them, inspect the Input Device Manager component on the GameObject '{this.name}' and click the 'Add Input Definitions' button at the bottom.\n{ex.Message}", (UnityEngine.Object) this);
    }
    return false;
  }

  public bool IsUsingMouse()
  {
    if (!this.detectMouseControl)
      return false;
    if (InputDeviceManager.DefaultGetMouseButtonDown(0) || InputDeviceManager.DefaultGetMouseButtonDown(1))
      return true;
    Vector3 mousePosition = InputDeviceManager.DefaultGetMousePosition();
    int num = this.m_ignoreMouse ? 0 : ((double) Mathf.Abs(mousePosition.x - this.m_lastMousePosition.x) > (double) this.mouseMoveThreshold ? 1 : ((double) Mathf.Abs(mousePosition.y - this.m_lastMousePosition.y) > (double) this.mouseMoveThreshold ? 1 : 0));
    this.m_lastMousePosition = mousePosition;
    return num != 0;
  }

  public void BrieflyIgnoreMouseMovement()
  {
    this.StartCoroutine(this.BrieflyIgnoreMouseMovementCoroutine());
  }

  private IEnumerator BrieflyIgnoreMouseMovementCoroutine()
  {
    this.m_ignoreMouse = true;
    yield return (object) new WaitForSeconds(0.5f);
    this.m_ignoreMouse = false;
    this.m_lastMousePosition = InputDeviceManager.DefaultGetMousePosition();
    if (InputDeviceManager.deviceUsesCursor)
      this.SetCursor(true);
  }

  public bool IsUsingKeyboard()
  {
    try
    {
      for (int index = 0; index < this.keyCodesToCheck.Length; ++index)
      {
        if (InputDeviceManager.DefaultGetKeyDown(this.keyCodesToCheck[index]))
          return true;
      }
      for (int index = 0; index < this.keyButtonsToCheck.Length; ++index)
      {
        if (this.GetButtonDown(this.keyButtonsToCheck[index]))
          return true;
      }
    }
    catch (ArgumentException ex)
    {
      Debug.LogError((object) ("Some input settings listed on the Input Device Manager component are missing from Unity's Input Manager. To automatically add them, inspect the Input Device Manager component and click the 'Add Input Definitions' button at the bottom.\n" + ex.Message), (UnityEngine.Object) this);
    }
    return false;
  }

  public bool IsBackButtonDown()
  {
    try
    {
      for (int index = 0; index < this.backKeyCodes.Length; ++index)
      {
        if (InputDeviceManager.DefaultGetKeyDown(this.backKeyCodes[index]))
          return true;
      }
      for (int index = 0; index < this.backButtons.Length; ++index)
      {
        if (this.GetButtonDown(this.backButtons[index]))
          return true;
      }
    }
    catch (ArgumentException ex)
    {
      Debug.LogError((object) ("Some input settings listed on the Input Device Manager component are missing from Unity's Input Manager. To automatically add them, inspect the Input Device Manager component and click the 'Add Input Definitions' button at the bottom.\n" + ex.Message), (UnityEngine.Object) this);
    }
    return false;
  }

  public void SetCursor(bool visible)
  {
    if (!this.controlCursorState)
      return;
    this.ForceCursor(visible);
  }

  public void ForceCursor(bool visible)
  {
    Cursor.visible = visible;
    Cursor.lockState = visible ? CursorLockMode.None : CursorLockMode.Locked;
    this.StartCoroutine(this.ForceCursorAfterOneFrameCoroutine(visible));
  }

  private IEnumerator ForceCursorAfterOneFrameCoroutine(bool visible)
  {
    yield return (object) new WaitForEndOfFrame();
    Cursor.visible = visible;
    Cursor.lockState = visible ? CursorLockMode.None : CursorLockMode.Locked;
  }

  public static bool DefaultGetKeyDown(KeyCode keyCode) => Input.GetKeyDown(keyCode);

  public static bool DefaultGetAnyKeyDown() => Input.anyKeyDown;

  public static bool DefaultGetButtonDown(string buttonName)
  {
    try
    {
      return !string.IsNullOrEmpty(buttonName) && Input.GetButtonDown(buttonName);
    }
    catch (ArgumentException ex)
    {
      return false;
    }
  }

  public static bool DefaultGetButtonUp(string buttonName)
  {
    try
    {
      return !string.IsNullOrEmpty(buttonName) && Input.GetButtonUp(buttonName);
    }
    catch (ArgumentException ex)
    {
      return false;
    }
  }

  public static float DefaultGetAxis(string axisName)
  {
    try
    {
      return string.IsNullOrEmpty(axisName) ? 0.0f : Input.GetAxis(axisName);
    }
    catch (ArgumentException ex)
    {
      return 0.0f;
    }
  }

  public static Vector3 DefaultGetMousePosition() => Input.mousePosition;

  public static bool DefaultGetMouseButtonDown(int buttonNumber)
  {
    return Input.GetMouseButtonDown(buttonNumber);
  }

  public delegate bool GetButtonDownDelegate(string buttonName);

  public delegate float GetAxisDelegate(string axisName);
}

// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.ControllerManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.DualShock;
using UnityEngine.InputSystem.XInput;
using UnityEngine.UI;

#nullable disable
namespace Michsky.UI.Hex;

[DefaultExecutionOrder(-100)]
[DisallowMultipleComponent]
public class ControllerManager : MonoBehaviour
{
  public static ControllerManager instance;
  public ControllerPresetManager presetManager;
  public GameObject firstSelected;
  public List<PanelManager> panels = new List<PanelManager>();
  public List<ButtonManager> buttons = new List<ButtonManager>();
  public List<SpotButtonManager> spotButtons = new List<SpotButtonManager>();
  public List<ShopButtonManager> shopButtons = new List<ShopButtonManager>();
  public List<SettingsElement> settingsElements = new List<SettingsElement>();
  [Tooltip("Objects in this list will be enabled when the gamepad is un-plugged.")]
  public List<GameObject> keyboardObjects = new List<GameObject>();
  [Tooltip("Objects in this list will be enabled when the gamepad is plugged.")]
  public List<GameObject> gamepadObjects = new List<GameObject>();
  public List<HotkeyEvent> hotkeyObjects = new List<HotkeyEvent>();
  [Tooltip("Checks for input changes each frame.")]
  public bool alwaysUpdate = true;
  public bool affectCursor = true;
  public InputAction gamepadHotkey;
  private Vector3 cursorPos;
  private Vector3 lastCursorPos;
  private Navigation customNav;
  [HideInInspector]
  public int currentManagerIndex;
  [HideInInspector]
  public bool gamepadConnected;
  [HideInInspector]
  public bool gamepadEnabled;
  [HideInInspector]
  public bool keyboardEnabled;
  [HideInInspector]
  public float hAxis;
  [HideInInspector]
  public float vAxis;
  [HideInInspector]
  public string currentController;
  [HideInInspector]
  public ControllerPreset currentControllerPreset;

  private void Awake() => ControllerManager.instance = this;

  private void Start() => this.InitInput();

  private void Update()
  {
    if (!this.alwaysUpdate)
      return;
    this.CheckForController();
    this.CheckForEmptyObject();
  }

  private void InitInput()
  {
    this.gamepadHotkey.Enable();
    if (Gamepad.current == null)
    {
      this.gamepadConnected = false;
      this.SwitchToKeyboard();
    }
    else
    {
      this.gamepadConnected = true;
      this.SwitchToGamepad();
    }
  }

  private void CheckForEmptyObject()
  {
    if (!this.gamepadEnabled || (Object) EventSystem.current.currentSelectedGameObject != (Object) null && EventSystem.current.currentSelectedGameObject.activeInHierarchy || !this.gamepadHotkey.triggered || this.panels.Count == 0)
      return;
    this.SelectUIObject(this.panels[this.currentManagerIndex].panels[this.panels[this.currentManagerIndex].currentPanelIndex].firstSelected);
  }

  public void CheckForController()
  {
    if (Gamepad.current == null)
    {
      this.gamepadConnected = false;
    }
    else
    {
      this.gamepadConnected = true;
      this.hAxis = Gamepad.current.rightStick.x.ReadValue();
      this.vAxis = Gamepad.current.rightStick.y.ReadValue();
    }
    this.cursorPos = (Vector3) Mouse.current.position.ReadValue();
    if (this.gamepadConnected && this.gamepadEnabled && !this.keyboardEnabled && this.cursorPos != this.lastCursorPos)
      this.SwitchToKeyboard();
    else if (this.gamepadConnected && !this.gamepadEnabled && this.keyboardEnabled && this.gamepadHotkey.triggered)
    {
      this.SwitchToGamepad();
    }
    else
    {
      if (this.gamepadConnected || this.keyboardEnabled)
        return;
      this.SwitchToKeyboard();
    }
  }

  private void CheckForCurrentObject()
  {
    if (!((Object) EventSystem.current.currentSelectedGameObject == (Object) null) && EventSystem.current.currentSelectedGameObject.activeInHierarchy || this.panels.Count == 0)
      return;
    this.SelectUIObject(this.panels[this.currentManagerIndex].panels[this.panels[this.currentManagerIndex].currentPanelIndex].firstSelected);
  }

  public void SwitchToGamepad()
  {
    if (this.affectCursor)
      Cursor.visible = false;
    for (int index = 0; index < this.keyboardObjects.Count; ++index)
    {
      if (!((Object) this.keyboardObjects[index] == (Object) null))
        this.keyboardObjects[index].SetActive(false);
    }
    for (int index = 0; index < this.gamepadObjects.Count; ++index)
    {
      if (!((Object) this.gamepadObjects[index] == (Object) null))
      {
        this.gamepadObjects[index].SetActive(true);
        LayoutRebuilder.ForceRebuildLayoutImmediate(this.gamepadObjects[index].GetComponentInParent<RectTransform>());
      }
    }
    this.customNav.mode = Navigation.Mode.Automatic;
    for (int index = 0; index < this.buttons.Count; ++index)
    {
      if ((Object) this.buttons[index] != (Object) null && !this.buttons[index].useUINavigation)
        this.buttons[index].AddUINavigation();
    }
    for (int index = 0; index < this.spotButtons.Count; ++index)
    {
      if ((Object) this.spotButtons[index] != (Object) null && !this.spotButtons[index].useUINavigation)
        this.spotButtons[index].AddUINavigation();
    }
    for (int index = 0; index < this.shopButtons.Count; ++index)
    {
      if ((Object) this.shopButtons[index] != (Object) null && !this.shopButtons[index].useUINavigation)
        this.shopButtons[index].AddUINavigation();
    }
    for (int index = 0; index < this.settingsElements.Count; ++index)
    {
      if ((Object) this.settingsElements[index] != (Object) null && !this.settingsElements[index].useUINavigation)
        this.settingsElements[index].AddUINavigation();
    }
    this.gamepadEnabled = true;
    this.keyboardEnabled = false;
    this.lastCursorPos = (Vector3) Mouse.current.position.ReadValue();
    this.CheckForGamepadType();
    this.CheckForCurrentObject();
  }

  private void CheckForGamepadType()
  {
    this.currentController = Gamepad.current.displayName;
    switch (Gamepad.current)
    {
      case XInputController _ when (Object) this.presetManager != (Object) null && (Object) this.presetManager.xboxPreset != (Object) null:
        this.currentControllerPreset = this.presetManager.xboxPreset;
        break;
      case DualSenseGamepadHID _ when (Object) this.presetManager != (Object) null && (Object) this.presetManager.dualsensePreset != (Object) null:
        this.currentControllerPreset = this.presetManager.dualsensePreset;
        break;
      default:
        for (int index = 0; index < this.presetManager.customPresets.Count; ++index)
        {
          if (this.currentController == this.presetManager.customPresets[index].controllerName)
          {
            this.currentControllerPreset = this.presetManager.customPresets[index];
            break;
          }
        }
        break;
    }
    foreach (HotkeyEvent hotkeyEvent in this.hotkeyObjects.ToArray())
    {
      if (!((Object) hotkeyEvent == (Object) null))
      {
        hotkeyEvent.controllerPreset = this.currentControllerPreset;
        hotkeyEvent.UpdateUI();
      }
    }
  }

  public void SwitchToKeyboard()
  {
    if (this.affectCursor)
      Cursor.visible = true;
    if ((Object) this.presetManager != (Object) null && (Object) this.presetManager.keyboardPreset != (Object) null)
    {
      this.currentControllerPreset = this.presetManager.keyboardPreset;
      foreach (HotkeyEvent hotkeyEvent in this.hotkeyObjects.ToArray())
      {
        if (!((Object) hotkeyEvent == (Object) null))
        {
          hotkeyEvent.controllerPreset = this.currentControllerPreset;
          hotkeyEvent.UpdateUI();
        }
      }
    }
    for (int index = 0; index < this.gamepadObjects.Count; ++index)
    {
      if (!((Object) this.gamepadObjects[index] == (Object) null))
        this.gamepadObjects[index].SetActive(false);
    }
    for (int index = 0; index < this.keyboardObjects.Count; ++index)
    {
      if (!((Object) this.keyboardObjects[index] == (Object) null))
      {
        this.keyboardObjects[index].SetActive(true);
        LayoutRebuilder.ForceRebuildLayoutImmediate(this.keyboardObjects[index].GetComponentInParent<RectTransform>());
      }
    }
    this.customNav.mode = Navigation.Mode.None;
    for (int index = 0; index < this.buttons.Count; ++index)
    {
      if ((Object) this.buttons[index] != (Object) null && !this.buttons[index].useUINavigation)
        this.buttons[index].DisableUINavigation();
    }
    for (int index = 0; index < this.spotButtons.Count; ++index)
    {
      if ((Object) this.spotButtons[index] != (Object) null && !this.spotButtons[index].useUINavigation)
        this.spotButtons[index].DisableUINavigation();
    }
    for (int index = 0; index < this.shopButtons.Count; ++index)
    {
      if ((Object) this.shopButtons[index] != (Object) null && !this.shopButtons[index].useUINavigation)
        this.shopButtons[index].DisableUINavigation();
    }
    for (int index = 0; index < this.settingsElements.Count; ++index)
    {
      if ((Object) this.settingsElements[index] != (Object) null && !this.settingsElements[index].useUINavigation)
        this.settingsElements[index].DisableUINavigation();
    }
    this.gamepadEnabled = false;
    this.keyboardEnabled = true;
  }

  public void SelectUIObject(GameObject tempObj)
  {
    if (!this.gamepadEnabled || (Object) tempObj == (Object) null)
      return;
    EventSystem.current.SetSelectedGameObject(tempObj.gameObject);
  }
}

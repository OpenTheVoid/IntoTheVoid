// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Input.UnityInput
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Input.VirtualControls;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Opsive.UltimateCharacterController.Input;

public class UnityInput : PlayerInput
{
  [Tooltip("Specifies if any input type should be forced.")]
  [SerializeField]
  protected UnityInput.ForceInputType m_ForceInput;
  [Tooltip("Should the cursor be disabled?")]
  [SerializeField]
  protected bool m_DisableCursor = true;
  [Tooltip("Should the cursor be enabled when the escape key is pressed?")]
  [SerializeField]
  protected bool m_EnableCursorWithEscape = true;
  [Tooltip("If the cursor is enabled with escape should the look vector be prevented from updating?")]
  [SerializeField]
  protected bool m_PreventLookVectorChanges = true;
  [Tooltip("The joystick is considered up when the raw value is less than the specified threshold.")]
  [Range(0.0f, 1f)]
  [SerializeField]
  protected float m_JoystickUpThreshold = 1f;
  private InputBase m_Input;
  private bool m_UseVirtualInput;
  private HashSet<string> m_JoystickDownSet;
  private HashSet<string> m_ToAddJoystickDownSet;
  private HashSet<string> m_ToRemoveJoystickDownSet;

  public bool DisableCursor
  {
    get => this.m_DisableCursor;
    set
    {
      if (this.m_Input is VirtualInput)
        this.m_DisableCursor = false;
      this.m_DisableCursor = value;
      if (this.m_DisableCursor && Cursor.visible)
      {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
      }
      else
      {
        if (this.m_DisableCursor || Cursor.visible)
          return;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
      }
    }
  }

  public bool EnableCursorWithEscape
  {
    get => this.m_EnableCursorWithEscape;
    set => this.m_EnableCursorWithEscape = value;
  }

  public bool PreventLookMovementWithEscape
  {
    get => this.m_PreventLookVectorChanges;
    set => this.m_PreventLookVectorChanges = value;
  }

  public float JoystickUpThreshold
  {
    get => this.m_JoystickUpThreshold;
    set => this.m_JoystickUpThreshold = value;
  }

  protected override void Awake()
  {
    base.Awake();
    this.m_UseVirtualInput = this.m_ForceInput == UnityInput.ForceInputType.Virtual;
    if (this.m_UseVirtualInput)
    {
      this.m_Input = (InputBase) new VirtualInput();
      this.m_DisableCursor = false;
    }
    else
      this.m_Input = (InputBase) new StandaloneInput();
    this.m_Input.Initialize((PlayerInput) this);
  }

  private void OnEnable()
  {
    if (this.m_UseVirtualInput || !this.m_DisableCursor)
      return;
    Cursor.lockState = CursorLockMode.Locked;
    Cursor.visible = false;
  }

  public bool RegisterVirtualControlsManager(VirtualControlsManager virtualControlsManager)
  {
    if (!(this.m_Input is VirtualInput))
      return false;
    (this.m_Input as VirtualInput).RegisterVirtualControlsManager(virtualControlsManager);
    return true;
  }

  public void UnegisterVirtualControlsManager()
  {
    if (!(this.m_Input is VirtualInput))
      return;
    (this.m_Input as VirtualInput).UnregisterVirtualControlsManager();
  }

  private void LateUpdate()
  {
    if (this.m_UseVirtualInput)
      return;
    if (this.IsControllerConnected())
    {
      if (this.m_JoystickDownSet != null)
      {
        foreach (string joystickDown in this.m_JoystickDownSet)
        {
          if ((double) Mathf.Abs(this.m_Input.GetAxisRaw(joystickDown)) < (double) this.m_JoystickUpThreshold)
            this.m_ToRemoveJoystickDownSet.Add(joystickDown);
        }
        foreach (string removeJoystickDown in this.m_ToRemoveJoystickDownSet)
          this.m_JoystickDownSet.Remove(removeJoystickDown);
        this.m_ToRemoveJoystickDownSet.Clear();
      }
      if (this.m_ToAddJoystickDownSet != null && this.m_ToAddJoystickDownSet.Count > 0)
      {
        if (this.m_JoystickDownSet == null)
        {
          this.m_JoystickDownSet = new HashSet<string>();
          this.m_ToRemoveJoystickDownSet = new HashSet<string>();
        }
        foreach (string toAddJoystickDown in this.m_ToAddJoystickDownSet)
          this.m_JoystickDownSet.Add(toAddJoystickDown);
        this.m_ToAddJoystickDownSet.Clear();
      }
    }
    if (this.m_EnableCursorWithEscape && UnityEngine.Input.GetKeyDown(KeyCode.Escape))
    {
      Cursor.lockState = CursorLockMode.None;
      Cursor.visible = true;
      if (!this.m_PreventLookVectorChanges)
        return;
      this.OnApplicationFocus(false);
    }
    else
    {
      if (!Cursor.visible || !this.m_DisableCursor || this.IsPointerOverUI() || !UnityEngine.Input.GetKeyDown(KeyCode.Mouse0) && !UnityEngine.Input.GetKeyDown(KeyCode.Mouse1))
        return;
      Cursor.lockState = CursorLockMode.Locked;
      Cursor.visible = false;
      if (!this.m_PreventLookVectorChanges)
        return;
      this.OnApplicationFocus(true);
    }
  }

  protected override bool GetButtonInternal(string name)
  {
    if (this.m_Input.GetButton(name, InputBase.ButtonAction.GetButton))
      return true;
    if (!this.IsControllerConnected() || (double) Mathf.Abs(this.m_Input.GetAxisRaw(name)) != 1.0)
      return false;
    if (this.m_JoystickDownSet == null || !this.m_JoystickDownSet.Contains(name))
    {
      if (this.m_ToAddJoystickDownSet == null)
        this.m_ToAddJoystickDownSet = new HashSet<string>();
      this.m_ToAddJoystickDownSet.Add(name);
    }
    return true;
  }

  protected override bool GetButtonDownInternal(string name)
  {
    if (!this.IsControllerConnected() || (double) Mathf.Abs(this.m_Input.GetAxisRaw(name)) != 1.0)
      return this.m_Input.GetButton(name, InputBase.ButtonAction.GetButtonDown);
    if (this.m_JoystickDownSet != null && this.m_JoystickDownSet.Contains(name))
      return false;
    if (this.m_ToAddJoystickDownSet == null)
      this.m_ToAddJoystickDownSet = new HashSet<string>();
    this.m_ToAddJoystickDownSet.Add(name);
    return true;
  }

  protected override bool GetButtonUpInternal(string name)
  {
    if (!this.IsControllerConnected())
      return this.m_Input.GetButton(name, InputBase.ButtonAction.GetButtonUp);
    if ((double) Mathf.Abs(this.m_Input.GetAxisRaw(name)) == 1.0 && (this.m_JoystickDownSet == null || !this.m_JoystickDownSet.Contains(name)))
    {
      if (this.m_ToAddJoystickDownSet == null)
        this.m_ToAddJoystickDownSet = new HashSet<string>();
      this.m_ToAddJoystickDownSet.Add(name);
      return false;
    }
    return this.m_JoystickDownSet != null && this.m_JoystickDownSet.Contains(name) && (double) this.m_Input.GetAxisRaw(name) < (double) this.m_JoystickUpThreshold;
  }

  protected override float GetAxisInternal(string name) => this.m_Input.GetAxis(name);

  protected override float GetAxisRawInternal(string name) => this.m_Input.GetAxisRaw(name);

  public override bool IsPointerOverUI()
  {
    return !(this.m_Input is VirtualInput) && base.IsPointerOverUI();
  }

  protected override void EnableGameplayInput(bool enable)
  {
    base.EnableGameplayInput(enable);
    if (!enable || !this.m_DisableCursor)
      return;
    Cursor.lockState = CursorLockMode.Locked;
    Cursor.visible = false;
  }

  protected override void OnApplicationFocus(bool hasFocus)
  {
    base.OnApplicationFocus(hasFocus);
    if (!(this.enabled & hasFocus) || !this.m_DisableCursor)
      return;
    Cursor.lockState = CursorLockMode.Locked;
    Cursor.visible = false;
  }

  public enum ForceInputType
  {
    None,
    Standalone,
    Virtual,
  }
}

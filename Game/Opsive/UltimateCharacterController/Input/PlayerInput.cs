// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Input.PlayerInput
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using CODEROR.Scripts.Battle.Multiplayer.ActionMessages;
using CODEROR.Scripts.Battle.Multiplayer.Input;
using ControlFreak2;
using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Events;
using Opsive.UltimateCharacterController.StateSystem;
using Opsive.UltimateCharacterController.Utility;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;
using UnityEngine.EventSystems;



#nullable disable
namespace Opsive.UltimateCharacterController.Input;

public abstract class PlayerInput : StateBehavior
{
  [Tooltip("The name of the horizontal camera input mapping.")]
  [SerializeField]
  protected string m_HorizontalLookInputName = "Mouse X";
  [Tooltip("The name of the vertical camera input mapping.")]
  [SerializeField]
  protected string m_VerticalLookInputName = "Mouse Y";
  [Tooltip("Specifies how the look vector is assigned.")]
  [SerializeField]
  protected PlayerInput.LookVectorMode m_LookVectorMode;
  [Tooltip("If using look smoothing, specifies how sensitive the mouse is. The higher the value the more sensitive.")]
  [SerializeField]
  protected Vector2 m_LookSensitivity = new Vector2(2f, 2f);
  [Tooltip("If using look smoothing, specifies a multiplier to apply to the LookSensitivity value.")]
  [SerializeField]
  protected float m_LookSensitivityMultiplier = 1f;
  [Tooltip("If using look smoothing, the amount of history to store of previous look values.")]
  [SerializeField]
  protected int m_SmoothLookSteps = 20;
  [Tooltip("If using look smoothing, specifies how much weight each element should have on the total smoothed value (range 0-1).")]
  [SerializeField]
  protected float m_SmoothLookWeight = 0.5f;
  [Tooltip("If using look smoothing, specifies an exponent to give a smoother feel with smaller inputs.")]
  [SerializeField]
  protected float m_SmoothExponent = 1.05f;
  [Tooltip("If using look smoothing, specifies a maximum acceleration value of the smoothed look value (0 to disable).")]
  [SerializeField]
  protected float m_LookAccelerationThreshold = 0.4f;
  [Tooltip("The rate (in seconds) the component checks to determine if a controller is connected.")]
  [SerializeField]
  protected float m_ControllerConnectedCheckRate = 1f;
  [Tooltip("The state that should be activated when a controller is connected.")]
  [SerializeField]
  protected string m_ConnectedControllerState = "ConnectedController";
  [Tooltip("Unity event invoked when the gameplay input is enabled or disabled.")]
  [SerializeField]
  protected UnityBoolEvent m_EnableGamplayInputEvent;
  private Vector2[] m_SmoothLookBuffer;
  private int m_SmoothLookBufferIndex;
  private int m_SmoothLookBufferCount;
  protected Vector2 m_RawLookVector;
  protected Vector2 m_CurrentLookVector;
  private float m_TimeScale = 1f;
  private bool m_ControllerConnected;
  private Dictionary<string, float> m_ButtonDownTime;
  private Dictionary<string, float> m_ButtonUpTime;
  private ScheduledEventBase m_ControllerCheckEvent;
  private bool m_AllowInput = true;
  private bool m_Death;
  private GyroInput _gyroInput;
  private Dictionary<string, float> m_ButtonLongPressTime;
  private PlayerInput.InputLookVectorAccumulator inputLookVectorAccumulator = new PlayerInput.InputLookVectorAccumulator();

  public string HorizontalLookInputName
  {
    get => this.m_HorizontalLookInputName;
    set => this.m_HorizontalLookInputName = value;
  }

  public string VerticalLookInputName
  {
    get => this.m_VerticalLookInputName;
    set => this.m_VerticalLookInputName = value;
  }

  public PlayerInput.LookVectorMode LookMode
  {
    get => this.m_LookVectorMode;
    set
    {
      this.m_LookVectorMode = value;
      if (this.m_LookVectorMode != PlayerInput.LookVectorMode.Smoothed || this.m_SmoothLookBuffer != null)
        return;
      this.m_SmoothLookBuffer = new Vector2[this.m_SmoothLookSteps];
    }
  }

  public Vector2 LookSensitivity
  {
    get => this.m_LookSensitivity;
    set => this.m_LookSensitivity = value;
  }

  public float LookSensitivityMultiplier
  {
    get => this.m_LookSensitivityMultiplier;
    set => this.m_LookSensitivityMultiplier = value;
  }

  public int SmoothLookSteps
  {
    get => this.m_SmoothLookSteps;
    set => this.m_SmoothLookSteps = value;
  }

  public float SmoothLookWeight
  {
    get => this.m_SmoothLookWeight;
    set => this.m_SmoothLookWeight = value;
  }

  public float SmoothExponent
  {
    get => this.m_SmoothExponent;
    set => this.m_SmoothExponent = value;
  }

  public float LookAccelerationThreshold
  {
    get => this.m_LookAccelerationThreshold;
    set => this.m_LookAccelerationThreshold = value;
  }

  public float ControllerConnectedCheckRate
  {
    get => this.m_ControllerConnectedCheckRate;
    set => this.m_ControllerConnectedCheckRate = value;
  }

  public string ConnectedControllerState
  {
    get => this.m_ConnectedControllerState;
    set => this.m_ConnectedControllerState = value;
  }

  public UnityBoolEvent EnableGameplayInputEvent
  {
    get => this.m_EnableGamplayInputEvent;
    set => this.m_EnableGamplayInputEvent = value;
  }

  public Vector2 RawLookVector
  {
    set => this.m_RawLookVector = value;
  }

  public Vector2 CurrentLookVector
  {
    set => this.m_CurrentLookVector = value;
  }

  public bool ControllerConnected => this.m_ControllerConnected;

  public bool lockLookVector { get; set; }

  protected override void Awake()
  {
    base.Awake();
    if (this.m_LookVectorMode == PlayerInput.LookVectorMode.Smoothed)
      this.m_SmoothLookBuffer = new Vector2[this.m_SmoothLookSteps];
    Opsive.Shared.Events.EventHandler.RegisterEvent<float>((object) this.gameObject, "OnCharacterChangeTimeScale", new Action<float>(this.ChangeTimeScale));
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool>((object) this.gameObject, "OnEnableGameplayInput", new Action<bool>(this.EnableGameplayInput));
    Opsive.Shared.Events.EventHandler.RegisterEvent<Vector3, Vector3, GameObject>((object) this.gameObject, "OnDeath", new Action<Vector3, Vector3, GameObject>(this.OnDeath));
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.gameObject, "OnRespawn", new Action(this.OnRespawn));
    this._gyroInput = new GyroInput();
    this.CheckForController();
  }

  public bool GetButton(string name) => this.GetButtonInternal(name);

  protected virtual bool GetButtonInternal(string name) => false;

  public bool GetButtonDown(string name) => this.GetButtonDownInternal(name);

  public object GetCDSprite(string name) => this.GetCDSpriteBaseInternal(name);

  protected virtual bool GetButtonDownInternal(string name) => false;

  protected virtual object GetCDSpriteBaseInternal(string name) => (object) null;

  public bool GetButtonUp(string name) => this.GetButtonUpInternal(name);

  protected virtual bool GetButtonUpInternal(string name) => false;

  public bool GetDoublePress(string name) => this.GetDoublePress(name, 0.2f);

  public bool GetDoublePress(string name, float duration = 0.2f)
  {
    if (this.GetButtonDown(name))
    {
      if (this.m_ButtonDownTime == null)
        this.m_ButtonDownTime = new Dictionary<string, float>();
      float num = -1f;
      if (this.m_ButtonDownTime.TryGetValue(name, out num))
      {
        if ((double) num != (double) Time.unscaledTime && (double) num + (double) duration > (double) Time.unscaledTime)
          return true;
        this.m_ButtonDownTime[name] = Time.unscaledTime;
      }
      else
        this.m_ButtonDownTime.Add(name, Time.unscaledTime);
    }
    return false;
  }

  protected virtual bool GetDoublePressInternal(string name) => false;

  public bool GetTap(string name)
  {
    float num = -1f;
    if (this.GetButton(name))
    {
      if (this.m_ButtonDownTime == null)
        this.m_ButtonDownTime = new Dictionary<string, float>();
      if (!this.m_ButtonDownTime.ContainsKey(name))
        this.m_ButtonDownTime.Add(name, Time.unscaledTime);
    }
    else if (this.m_ButtonDownTime != null && this.m_ButtonDownTime.TryGetValue(name, out num))
    {
      this.m_ButtonDownTime.Remove(name);
      if ((double) num != (double) Time.unscaledTime && (double) num + 0.20000000298023224 > (double) Time.unscaledTime)
        return true;
    }
    return false;
  }

  public void ClearButtonDownTime(string name)
  {
    if (this.m_ButtonDownTime == null)
      return;
    this.m_ButtonDownTime[name] = Time.unscaledTime;
  }

  public bool GetLongPress(string name, float duration, bool waitForRelease)
  {
    if (this.m_ButtonDownTime == null)
      this.m_ButtonDownTime = new Dictionary<string, float>();
    if (this.m_ButtonUpTime == null)
      this.m_ButtonUpTime = new Dictionary<string, float>();
    if (this.GetButtonInternal(name))
    {
      float num1 = -1f;
      if (this.m_ButtonDownTime.TryGetValue(name, out num1))
      {
        float num2 = -1f;
        this.m_ButtonUpTime.TryGetValue(name, out num2);
        if ((double) num2 > (double) num1)
          this.m_ButtonDownTime[name] = num1 = Time.unscaledTime;
        if (!waitForRelease)
          return (double) num1 + (double) duration <= (double) Time.unscaledTime;
      }
      else
        this.m_ButtonDownTime.Add(name, Time.unscaledTime);
    }
    else
    {
      float num3 = -1f;
      if (this.m_ButtonUpTime.TryGetValue(name, out num3))
      {
        float num4 = -1f;
        this.m_ButtonDownTime.TryGetValue(name, out num4);
        if ((double) num4 > (double) num3)
        {
          this.m_ButtonUpTime[name] = num3 = Time.unscaledTime;
          if (waitForRelease)
            return (double) num4 + (double) duration <= (double) Time.unscaledTime;
        }
      }
      else
        this.m_ButtonUpTime.Add(name, Time.unscaledTime);
    }
    return false;
  }

  public bool GetPerLongPress(string name, float duration)
  {
    if (this.m_ButtonDownTime == null)
      this.m_ButtonDownTime = new Dictionary<string, float>();
    if (this.m_ButtonUpTime == null)
      this.m_ButtonUpTime = new Dictionary<string, float>();
    if (this.m_ButtonLongPressTime == null)
      this.m_ButtonLongPressTime = new Dictionary<string, float>();
    if (this.GetButtonInternal(name))
    {
      float unscaledTime1;
      if (this.m_ButtonLongPressTime.TryGetValue(name, out unscaledTime1))
      {
        float unscaledTime2;
        if (this.m_ButtonDownTime.TryGetValue(name, out unscaledTime2))
        {
          float num;
          this.m_ButtonUpTime.TryGetValue(name, out num);
          if ((double) num > (double) unscaledTime2)
            this.m_ButtonDownTime[name] = unscaledTime2 = Time.unscaledTime;
          if ((double) unscaledTime2 > (double) unscaledTime1)
            this.m_ButtonLongPressTime[name] = unscaledTime1 = Time.unscaledTime;
          if ((double) unscaledTime1 + (double) duration <= (double) Time.unscaledTime)
          {
            this.m_ButtonLongPressTime[name] = Time.unscaledTime;
            return true;
          }
        }
        else
          this.m_ButtonDownTime.Add(name, Time.unscaledTime);
      }
      else
        this.m_ButtonLongPressTime.Add(name, Time.unscaledTime);
    }
    else
    {
      float num1;
      if (this.m_ButtonUpTime.TryGetValue(name, out num1))
      {
        float num2;
        this.m_ButtonDownTime.TryGetValue(name, out num2);
        if ((double) num2 > (double) num1)
        {
          float unscaledTime;
          this.m_ButtonUpTime[name] = unscaledTime = Time.unscaledTime;
        }
      }
      else
        this.m_ButtonUpTime.Add(name, Time.unscaledTime);
    }
    return false;
  }

  public float GetAxis(string name) => this.GetAxisInternal(name);

  protected virtual float GetAxisInternal(string name) => 0.0f;

  public float GetAxisRaw(string name) => this.GetAxisRawInternal(name);

  protected virtual float GetAxisRawInternal(string name) => 0.0f;

  public bool IsControllerConnected() => this.m_ControllerConnected;

  public bool IsCursorVisible() => Cursor.visible;

  public virtual Vector2 GetMousePosition() => (Vector2) UnityEngine.Input.mousePosition;

  private void CheckForController()
  {
    string[] joystickNames = UnityEngine.Input.GetJoystickNames();
    bool flag = false;
    foreach (string str in joystickNames)
    {
      if (!string.IsNullOrEmpty(str))
      {
        flag = true;
        break;
      }
    }
    if (this.m_ControllerConnected != flag)
    {
      this.m_ControllerConnected = flag;
      if (!string.IsNullOrEmpty(this.m_ConnectedControllerState))
        StateManager.SetState(this.gameObject, this.m_ConnectedControllerState, this.m_ControllerConnected);
      Opsive.Shared.Events.EventHandler.ExecuteEvent<bool>((object) this.gameObject, "OnInputControllerConnected", this.m_ControllerConnected);
    }
    if ((double) this.m_ControllerConnectedCheckRate <= 0.0 || this.m_ControllerCheckEvent != null && this.m_ControllerCheckEvent.Active)
      return;
    this.m_ControllerCheckEvent = SchedulerBase.Schedule(this.m_ControllerConnectedCheckRate, new Action(this.CheckForController));
  }

  public void Update()
  {
    this.inputLookVectorAccumulator.ApplyAccToRawLookVector(new Vector2(this.GetAxisRaw(this.m_HorizontalLookInputName), this.GetAxisRaw(this.m_VerticalLookInputName)));
  }

  public void CaptureFrameInput(InputFrameData data)
  {
    if (Singleton<RoomManagerDemo>.instance.IsStopSkill)
      return;
    List<InputRig.AxisConfig> list = CF2Input.activeRig.axes.list;
    data.buttonState.Clear();
    for (int index = 0; index < list.Count; ++index)
    {
      InputRig.AxisConfig axisConfig = list[index];
      VirtualInputManager.BtnState btnState;
      if (VirtualInputManager.TakeBtnState(axisConfig.name, out btnState))
      {
        int num = (btnState.down ? 1 : 0) | (btnState.dirty ? 2 : 0);
        if (btnState.dirty)
          data.buttonState[axisConfig.name] = num;
      }
    }
    float axis1 = this.GetAxis(this.m_HorizontalLookInputName);
    float axis2 = this.GetAxis(this.m_VerticalLookInputName);
    data.mouseX = axis1;
    data.mouseY = axis2;
    data.autoFireState = Singleton<CharacterManager>.instance.Character.HasState(StateFlag.AutoFire);
    float axis3 = this.GetAxis("Horizontal");
    float axis4 = this.GetAxis("Vertical");
    data.hors = axis3;
    data.vers = axis4;
    Vector2 lookVector = this.GetLookVector(true);
    data.lookVector = (Vector3) lookVector;
    UnityEngine.Camera main = UnityEngine.Camera.main;
    if ((UnityEngine.Object) main != (UnityEngine.Object) null)
    {
      Transform transform = Singleton<CharacterManager>.instance.CharacterObj.transform;
      Vector3 vector3 = Quaternion.Inverse(transform.rotation) * (main.transform.position - transform.position);
      Vector3 eulerAngles = main.transform.eulerAngles;
      data.camLocalPos = vector3;
      data.camRot = eulerAngles;
    }
    data.crossHairDir = TPS.RunTime.Utility.CrossDirection();
  }

  private void FixedUpdate()
  {
    if (this.lockLookVector)
      return;
    if (InputManager.InputUpdate)
    {
      this.m_RawLookVector.x = this.GetAxisRaw(this.m_HorizontalLookInputName);
      this.m_RawLookVector.y = this.GetAxisRaw(this.m_VerticalLookInputName);
      this.inputLookVectorAccumulator.TakeAccumulatedLookVector();
    }
    else
      this.m_RawLookVector = this.inputLookVectorAccumulator.TakeAccumulatedLookVector();
    if (this.m_LookVectorMode == PlayerInput.LookVectorMode.Smoothed)
    {
      this.m_SmoothLookBuffer[this.m_SmoothLookBufferIndex].x = this.m_RawLookVector.x;
      this.m_SmoothLookBuffer[this.m_SmoothLookBufferIndex].y = this.m_RawLookVector.y;
      if (this.m_SmoothLookBufferCount < this.m_SmoothLookBufferIndex + 1)
        this.m_SmoothLookBufferCount = this.m_SmoothLookBufferIndex + 1;
      float num1 = 1f;
      Vector2 zero = Vector2.zero;
      float b = 0.0f;
      float num2 = this.m_TimeScale * TimeUtility.FramerateDeltaTime;
      for (int index1 = 0; index1 < this.m_SmoothLookBufferCount; ++index1)
      {
        int index2 = this.m_SmoothLookBufferIndex - index1;
        if (index2 < 0)
          index2 = this.m_SmoothLookBufferCount + this.m_SmoothLookBufferIndex - index1;
        zero += this.m_SmoothLookBuffer[index2] * num1;
        b += num1;
        if ((double) num2 > 0.0)
          num1 *= this.m_SmoothLookWeight / num2;
      }
      this.m_SmoothLookBufferIndex = (this.m_SmoothLookBufferIndex + 1) % this.m_SmoothLookBuffer.Length;
      float num3 = Mathf.Max(1f, b);
      this.m_CurrentLookVector = zero / num3;
      float num4 = 0.0f;
      if ((double) this.m_LookAccelerationThreshold > 0.0 && (double) num2 != 0.0)
      {
        double num5 = (double) Mathf.Abs(this.m_CurrentLookVector.x);
        float num6 = Mathf.Abs(this.m_CurrentLookVector.y);
        num4 = Mathf.Sqrt((float) (num5 * num5 + (double) num6 * (double) num6)) / num2;
        if ((double) num4 > (double) this.m_LookAccelerationThreshold)
          num4 = this.m_LookAccelerationThreshold;
      }
      this.m_CurrentLookVector.x *= (this.m_LookSensitivity.x * this.m_LookSensitivityMultiplier + num4) * TimeUtility.FramerateDeltaTime;
      this.m_CurrentLookVector.y *= (this.m_LookSensitivity.y * this.m_LookSensitivityMultiplier + num4) * TimeUtility.FramerateDeltaTime;
      this.m_CurrentLookVector.x = Mathf.Sign(this.m_CurrentLookVector.x) * Mathf.Pow(Mathf.Abs(this.m_CurrentLookVector.x), this.m_SmoothExponent);
      this.m_CurrentLookVector.y = Mathf.Sign(this.m_CurrentLookVector.y) * Mathf.Pow(Mathf.Abs(this.m_CurrentLookVector.y), this.m_SmoothExponent);
    }
    else if (this.m_LookVectorMode == PlayerInput.LookVectorMode.UnitySmoothed)
    {
      this.m_CurrentLookVector.x = this.GetAxis(this.m_HorizontalLookInputName);
      this.m_CurrentLookVector.y = this.GetAxis(this.m_VerticalLookInputName);
    }
    else if (this.m_LookVectorMode == PlayerInput.LookVectorMode.Raw)
      this.m_CurrentLookVector = this.m_RawLookVector;
    this._gyroInput?.TakeEffect(ref this.m_CurrentLookVector);
  }

  public virtual Vector2 GetLookVector(bool smoothed)
  {
    return smoothed ? this.m_CurrentLookVector : this.m_RawLookVector;
  }

  public virtual bool IsPointerOverUI()
  {
    return (UnityEngine.Object) EventSystem.current != (UnityEngine.Object) null && EventSystem.current.IsPointerOverGameObject();
  }

  private void ChangeTimeScale(float timeScale) => this.m_TimeScale = timeScale;

  protected virtual void EnableGameplayInput(bool enable)
  {
    this.m_AllowInput = enable;
    this.enabled = this.m_AllowInput && !this.m_Death;
    if (this.enabled && !Application.isFocused)
      this.OnApplicationFocus(true);
    else if (!this.enabled)
      this.m_RawLookVector = this.m_CurrentLookVector = (Vector2) Vector3.zero;
    if (this.m_EnableGamplayInputEvent == null)
      return;
    this.m_EnableGamplayInputEvent.Invoke(enable);
  }

  private void OnDeath(Vector3 position, Vector3 force, GameObject attacker)
  {
    this.m_Death = true;
    this.enabled = this.m_AllowInput && !this.m_Death;
  }

  private void OnRespawn()
  {
    this.m_Death = false;
    this.enabled = this.m_AllowInput && !this.m_Death;
  }

  protected virtual void OnApplicationFocus(bool hasFocus)
  {
    if (Application.isFocused)
      this.CheckForController();
    else
      this.m_CurrentLookVector = (Vector2) Vector3.zero;
  }

  private void OnDestroy()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<float>((object) this.gameObject, "OnCharacterChangeTimeScale", new Action<float>(this.ChangeTimeScale));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>((object) this.gameObject, "OnEnableGameplayInput", new Action<bool>(this.EnableGameplayInput));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<Vector3, Vector3, GameObject>((object) this.gameObject, "OnDeath", new Action<Vector3, Vector3, GameObject>(this.OnDeath));
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.gameObject, "OnRespawn", new Action(this.OnRespawn));
    this._gyroInput?.Dispose();
    if (this.m_ControllerCheckEvent == null)
      return;
    SchedulerBase.Cancel(this.m_ControllerCheckEvent);
    this.m_ControllerCheckEvent = (ScheduledEventBase) null;
  }

  public enum LookVectorMode
  {
    Smoothed,
    UnitySmoothed,
    Raw,
    Manual,
  }

  private class InputLookVectorAccumulator
  {
    private Vector2 accumulatedLookVector;
    private Vector2 preFrameVec;
    private const float lastFrameFactor = 0.3f;
    private const float thisFrameFactor = 0.7f;
    private int firstFrameCounter;

    public void ApplyAccToRawLookVector(Vector2 delta) => this.accumulatedLookVector += delta;

    private Vector2 NonFirstFrameVec()
    {
      return this.preFrameVec * 0.3f + this.accumulatedLookVector * 0.7f;
    }

    private Vector2 FirstFrameVec()
    {
      float num = 3f;
      float time = this.accumulatedLookVector.magnitude - num;
      if ((double) time > 0.0)
      {
        AnimationCurve inputFirstFrameCurve = Singleton<GameSettingManager>.instance.settingAsset.CamInputFirstFrameCurve;
        this.accumulatedLookVector = inputFirstFrameCurve != null ? this.accumulatedLookVector.normalized * (num + inputFirstFrameCurve.Evaluate(time)) : this.accumulatedLookVector.normalized * (num + 0.7f * time);
      }
      return this.accumulatedLookVector;
    }

    public void Reset()
    {
      this.firstFrameCounter = 0;
      this.accumulatedLookVector = Vector2.zero;
    }

    public Vector2 TakeAccumulatedLookVector()
    {
      Vector2 vector2 = new Vector2();
      Vector2 accumulatedLookVector;
      if (this.preFrameVec != new Vector2())
      {
        this.firstFrameCounter = 0;
        accumulatedLookVector = this.NonFirstFrameVec();
      }
      else
      {
        ++this.firstFrameCounter;
        if (this.firstFrameCounter >= 5)
        {
          if ((double) this.accumulatedLookVector.magnitude > 0.0)
          {
            this.firstFrameCounter = 0;
            accumulatedLookVector = this.FirstFrameVec();
          }
          else
          {
            this.firstFrameCounter = 5;
            accumulatedLookVector = this.NonFirstFrameVec();
          }
        }
        else
          accumulatedLookVector = this.NonFirstFrameVec();
      }
      this.preFrameVec = this.accumulatedLookVector;
      this.accumulatedLookVector = Vector2.zero;
      return accumulatedLookVector;
    }
  }
}

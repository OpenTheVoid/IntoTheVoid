// Decompiled with JetBrains decompiler
// Type: FreeRunInputComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using ControlFreak2;
using Opsive.Shared.Events;
using System;
using TPS.RunTime.Battle;
using UnityEngine;

#nullable disable
[DefaultExecutionOrder(-100)]
public class FreeRunInputComponent : MonoBehaviour
{
  [SerializeField]
  private TouchJoystick touchJoystick;
  [SerializeField]
  private RectTransform joystickHandle;
  [SerializeField]
  private GameObject fixedRun;
  [SerializeField]
  private GameObject fixedRunArrow;
  [SerializeField]
  private GameObject fixedTipObj;
  public FreeRunInputComponent.InputState joystickPosState = FreeRunInputComponent.InputState.Normal;
  private float runBtn_y;
  [SerializeField]
  private float minAngleCross = 0.52f;
  private bool joystickSwip;
  [SerializeField]
  private bool inRunning;
  private bool randomRot = true;
  private readonly string joysticSwipEventName = "JoysticPos";
  private readonly float MinUnlockDis = 20f;
  private Vector2 swipPos = Vector2.zero;
  private bool blockCurrentSwip;
  private float lastRandomAngle;

  private void Awake()
  {
    this.randomRot = true;
    this.inRunning = false;
  }

  private void OnEnable()
  {
    this.joystickPosState = FreeRunInputComponent.InputState.Normal;
    this.inRunning = false;
    Opsive.Shared.Events.EventHandler.RegisterEvent<Vector2>(this.joysticSwipEventName, new Action<Vector2>(this.JoystickPosEvent));
    Opsive.Shared.Events.EventHandler.RegisterEvent("StopRunningEvent", new Action(this.StopRunning));
    Opsive.Shared.Events.EventHandler.RegisterEvent("EnterRunningState", new Action(this.EnterRunState));
    Opsive.Shared.Events.EventHandler.RegisterEvent("ExitRunningState", new Action(this.ExitRunState));
    Opsive.Shared.Events.EventHandler.RegisterEvent("ReleaseRunJoystickPosState", new Action(this.ReleaseJoystickPosEvent));
  }

  private void JoystickPosEvent(Vector2 pos)
  {
    if (this.blockCurrentSwip)
      return;
    if (!this.joystickSwip)
      this.joystickSwip = true;
    switch (this.joystickPosState)
    {
      case FreeRunInputComponent.InputState.Normal:
        if ((double) pos.y >= (double) this.runBtn_y && this.AngleInRange())
        {
          this.SetJoystickPosState(FreeRunInputComponent.InputState.RandomRun);
          break;
        }
        this.SetJoystickPosState(FreeRunInputComponent.InputState.Normal);
        break;
      case FreeRunInputComponent.InputState.RandomRun:
        if ((double) pos.y >= (double) this.runBtn_y && this.AngleInRange())
          break;
        this.SetJoystickPosState(FreeRunInputComponent.InputState.Normal);
        break;
      case FreeRunInputComponent.InputState.LockRun:
        if (this.swipPos == Vector2.zero && pos != Vector2.zero)
        {
          this.swipPos = pos;
          this.SetJoystickPosState(FreeRunInputComponent.InputState.LockRun);
        }
        if (!(this.swipPos != Vector2.zero) || (double) Vector2.Distance(this.swipPos, pos) < (double) this.MinUnlockDis)
          break;
        this.SetJoystickPosState(FreeRunInputComponent.InputState.Normal);
        break;
    }
  }

  private bool AngleInRange()
  {
    return (double) Vector2.Dot((Vector2) (this.joystickHandle.transform.position - this.touchJoystick.transform.position).normalized, (Vector2) this.touchJoystick.transform.up) >= (double) this.minAngleCross;
  }

  private void SetJoystickPosState(FreeRunInputComponent.InputState posState)
  {
    int joystickPosState1 = (int) this.joystickPosState;
    this.joystickPosState = posState;
    int joystickPosState2 = (int) this.joystickPosState;
    if (joystickPosState1 == joystickPosState2)
      return;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<FreeRunInputComponent.InputState>("RunInputStateChange", this.joystickPosState);
  }

  private void EnterRunState()
  {
  }

  private void ExitRunState()
  {
  }

  private void ReleaseJoystickPosEvent()
  {
    this.SetJoystickPosState(FreeRunInputComponent.InputState.Normal);
  }

  private void SetRunState(bool canRunning)
  {
    int num = this.inRunning ? 1 : 0;
    this.inRunning = canRunning;
    this.fixedTipObj.CustomActive(false);
    this.touchJoystick.config.blockX = false;
    this.touchJoystick.config.blockY = false;
    if (!canRunning)
    {
      this.fixedRun.gameObject.CustomActive(false);
      this.fixedRunArrow.gameObject.CustomActive(false);
      this.inRunning = false;
    }
    else
    {
      this.inRunning = true;
      if (this.joystickPosState == FreeRunInputComponent.InputState.LockRun)
      {
        this.touchJoystick.config.blockX = true;
        this.touchJoystick.config.blockY = true;
        this.fixedTipObj.CustomActive(true);
        this.fixedRun.gameObject.CustomActive(false);
        this.fixedRunArrow.gameObject.CustomActive(false);
      }
      else
      {
        switch (this.joystickPosState)
        {
          case FreeRunInputComponent.InputState.RandomRun:
          case FreeRunInputComponent.InputState.CtrlRun:
            this.fixedRun.gameObject.CustomActive(true);
            this.fixedRunArrow.gameObject.CustomActive(true);
            break;
        }
      }
    }
  }

  private void Update()
  {
    if (FightDataManager.GameState < TPS.RunTime.Battle.GameState.GameFight || !(bool) (UnityEngine.Object) this.touchJoystick)
      return;
    if (this.joystickSwip && !this.touchJoystick.TouchStateWorld.PressedRaw())
    {
      if (this.joystickPosState == FreeRunInputComponent.InputState.RandomRun)
        this.SetJoystickPosState(FreeRunInputComponent.InputState.LockRun);
      else if (this.joystickPosState != FreeRunInputComponent.InputState.LockRun)
        this.SetJoystickPosState(FreeRunInputComponent.InputState.Normal);
      this.blockCurrentSwip = false;
      this.swipPos = Vector2.zero;
      this.joystickSwip = false;
    }
    this.SetJoystickPosState(this.joystickPosState);
  }

  private void StopRunning()
  {
    if (!this.inRunning && (this.joystickPosState & FreeRunInputComponent.InputState.Running) == (FreeRunInputComponent.InputState) 0)
      return;
    if (this.touchJoystick.TouchStateWorld.PressedRaw())
      this.blockCurrentSwip = true;
    this.SetJoystickPosState(FreeRunInputComponent.InputState.Normal);
  }

  private void OnDisable()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent("StopRunningEvent", new Action(this.StopRunning));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<Vector2>(this.joysticSwipEventName, new Action<Vector2>(this.JoystickPosEvent));
    Opsive.Shared.Events.EventHandler.UnregisterEvent("EnterRunningState", new Action(this.EnterRunState));
    Opsive.Shared.Events.EventHandler.UnregisterEvent("ExitRunningState", new Action(this.ExitRunState));
    Opsive.Shared.Events.EventHandler.UnregisterEvent("ReleaseRunJoystickPosState", new Action(this.ReleaseJoystickPosEvent));
  }

  private void OnDestroy()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent("StopRunningEvent", new Action(this.StopRunning));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<Vector2>(this.joysticSwipEventName, new Action<Vector2>(this.JoystickPosEvent));
    Opsive.Shared.Events.EventHandler.UnregisterEvent("EnterRunningState", new Action(this.EnterRunState));
    Opsive.Shared.Events.EventHandler.UnregisterEvent("ExitRunningState", new Action(this.ExitRunState));
    Opsive.Shared.Events.EventHandler.UnregisterEvent("ReleaseRunJoystickPosState", new Action(this.ReleaseJoystickPosEvent));
  }

  [Flags]
  public enum InputState
  {
    Normal = 1,
    RandomRun = 2,
    LockRun = 4,
    CtrlRun = 8,
    Running = CtrlRun | LockRun | RandomRun, // 0x0000000E
  }
}

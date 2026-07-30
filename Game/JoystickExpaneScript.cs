// Decompiled with JetBrains decompiler
// Type: JoystickExpaneScript
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using ControlFreak2;
using DG.Tweening;
using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Character.Abilities;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.Battle;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
[DefaultExecutionOrder(-100)]
public class JoystickExpaneScript : MonoBehaviour
{
  [SerializeField]
  private TouchJoystick touchJoystick;
  [SerializeField]
  private RectTransform joystickHandle;
  [SerializeField]
  private Button runBtn;
  [SerializeField]
  private GameObject fixedRun;
  [SerializeField]
  private GameObject fixedRunArrow;
  [SerializeField]
  private GameObject fixedTipObj;
  public JoystickExpaneScript.JoystickPosState joystickPosState = JoystickExpaneScript.JoystickPosState.Normal;
  private float runBtn_y;
  private float fixedRun_width;
  private float fixedRun_height;
  [SerializeField]
  private float minAngleCross = 0.52f;
  [SerializeField]
  [Range(10f, 90f)]
  private float lfAngle = 45f;
  [SerializeField]
  [Range(10f, 90f)]
  private float rfAngle = 45f;
  [SerializeField]
  private float translateTime = 0.2f;
  private CharacterObject m_characterObject;
  private bool joystickSwip;
  [SerializeField]
  private bool inRunning;
  private bool randomRot;
  private KeyCode runKey1;
  private KeyCode runKey2;
  private KeyCode forwardKey1;
  private KeyCode forwardKey2;
  private KeyCode backKey1;
  private KeyCode backKey2;
  private KeyCode leftKey1;
  private KeyCode leftKey2;
  private KeyCode rightKey1;
  private KeyCode rightKey2;
  private bool pressedCtrlKey;
  private string joysticSwipEventName = "JoysticPos";
  private JoystickExpaneScript.PCRunDirType pcDirType;
  private Tweener translateTweener;
  private AnimatorMonitor m_animatorMonitor;
  private SkillAbility[] skillAbilities;
  private readonly float MinUnlockDis = 20f;
  private Vector2 swipPos = Vector2.zero;
  private bool blockCurrentSwip;
  private float lastDelX;
  private float lastRandomAngle;

  public CharacterObject characterObject
  {
    get
    {
      SelfObject beObject = Singleton<CharacterManager>.instance.Character?.beObject;
      if (!(bool) (UnityEngine.Object) beObject)
        this.m_characterObject = (CharacterObject) null;
      else if (beObject != this.m_characterObject)
      {
        this.m_characterObject = (CharacterObject) beObject;
        this.skillAbilities = this.m_characterObject.CharacterLocomotion.GetAbilitiesFast<SkillAbility>();
      }
      return this.m_characterObject;
    }
  }

  private AnimatorMonitor Monitor
  {
    get
    {
      CharacterObject characterObject1 = this.m_characterObject;
      CharacterObject characterObject2 = this.characterObject;
      if (!(bool) (UnityEngine.Object) characterObject2)
        this.m_animatorMonitor = (AnimatorMonitor) null;
      else if (characterObject2 != characterObject1)
        this.m_animatorMonitor = this.characterObject.AnimatorMonitor;
      return this.m_animatorMonitor;
    }
  }

  private void Awake()
  {
    this.randomRot = false;
    this.inRunning = false;
    this.pressedCtrlKey = false;
    this.runBtn_y = 10f;
    this.fixedRun_width = this.fixedRun.GetComponent<RectTransform>().rect.width;
    this.fixedRun_height = this.fixedRun.GetComponent<RectTransform>().rect.height;
    this.runBtn.onClick.AddListener((UnityAction) (() =>
    {
      if (this.joystickSwip)
        return;
      this.SetJoystickPosState(this.joystickPosState == JoystickExpaneScript.JoystickPosState.LockRun ? JoystickExpaneScript.JoystickPosState.Normal : JoystickExpaneScript.JoystickPosState.LockRun);
    }));
    this.UpdateBindBtn();
    Opsive.Shared.Events.EventHandler.RegisterEvent("UpdateBindButton", new Action(this.UpdateBindBtn));
  }

  private void OnEnable()
  {
    this.joystickPosState = JoystickExpaneScript.JoystickPosState.Normal;
    this.inRunning = false;
    this.pressedCtrlKey = false;
    this.SetRunState(false);
    Opsive.Shared.Events.EventHandler.RegisterEvent<Vector2>(this.joysticSwipEventName, new Action<Vector2>(this.JoystickPosEvent));
    Opsive.Shared.Events.EventHandler.RegisterEvent("StopRunningEvent", new Action(this.StopRunning));
  }

  private void JoystickPosEvent(Vector2 pos)
  {
    if (this.blockCurrentSwip)
      return;
    if (!this.joystickSwip)
      this.joystickSwip = true;
    switch (this.joystickPosState)
    {
      case JoystickExpaneScript.JoystickPosState.Normal:
        if ((double) pos.y >= (double) this.runBtn_y && this.AngleInRange())
        {
          this.SetJoystickPosState(JoystickExpaneScript.JoystickPosState.RandomRun);
          break;
        }
        this.SetJoystickPosState(JoystickExpaneScript.JoystickPosState.Normal);
        break;
      case JoystickExpaneScript.JoystickPosState.RandomRun:
        if ((double) pos.y >= (double) this.runBtn_y && this.AngleInRange())
          break;
        this.SetJoystickPosState(JoystickExpaneScript.JoystickPosState.Normal);
        break;
      case JoystickExpaneScript.JoystickPosState.FixedRun:
        if (this.PosInFixRun(pos))
          break;
        this.SetJoystickPosState(JoystickExpaneScript.JoystickPosState.RandomRun);
        break;
      case JoystickExpaneScript.JoystickPosState.LockRun:
        if (this.swipPos == Vector2.zero && pos != Vector2.zero)
        {
          this.swipPos = pos;
          this.SetJoystickPosState(JoystickExpaneScript.JoystickPosState.LockRun);
        }
        if (!(this.swipPos != Vector2.zero) || (double) Vector2.Distance(this.swipPos, pos) < (double) this.MinUnlockDis)
          break;
        this.joystickPosState = JoystickExpaneScript.JoystickPosState.Normal;
        this.SetJoystickPosState(JoystickExpaneScript.JoystickPosState.Normal);
        break;
    }
  }

  private bool AngleInRange()
  {
    return (double) Vector2.Dot((Vector2) (this.joystickHandle.transform.position - this.touchJoystick.transform.position).normalized, (Vector2) this.touchJoystick.transform.up) >= (double) this.minAngleCross;
  }

  private bool PosInFixRun(Vector2 vec)
  {
    Vector3 localPosition = this.fixedRun.transform.localPosition;
    float num1 = localPosition.x - this.fixedRun_width / 2f;
    float num2 = localPosition.x + this.fixedRun_width / 2f;
    float num3 = localPosition.y + this.fixedRun_height;
    float y = localPosition.y;
    return (double) vec.x >= (double) num1 && (double) vec.x <= (double) num2 && (double) vec.y <= (double) num3 && (double) vec.y >= (double) y;
  }

  private void SetJoystickPosState(JoystickExpaneScript.JoystickPosState posState)
  {
    this.joystickPosState = posState;
    bool flag = (this.joystickPosState & JoystickExpaneScript.JoystickPosState.Running) == this.joystickPosState;
    bool inAutoFire;
    bool run = this.CanChangeToRun(out inAutoFire);
    if (inAutoFire)
      this.joystickPosState = JoystickExpaneScript.JoystickPosState.Normal;
    this.SetRunState(flag & run);
  }

  private void SetRunState(bool canRunning)
  {
    if ((UnityEngine.Object) this.Monitor == (UnityEngine.Object) null)
      return;
    int num1 = this.inRunning ? 1 : 0;
    this.inRunning = canRunning;
    this.fixedTipObj.CustomActive(false);
    this.touchJoystick.config.blockX = false;
    this.touchJoystick.config.blockY = false;
    this.runBtn.gameObject.CustomActive(canRunning);
    if (!canRunning)
    {
      this.fixedRun.gameObject.CustomActive(false);
      this.fixedRunArrow.gameObject.CustomActive(false);
      this.inRunning = false;
    }
    else
    {
      this.inRunning = true;
      if (this.joystickPosState == JoystickExpaneScript.JoystickPosState.LockRun)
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
          case JoystickExpaneScript.JoystickPosState.RandomRun:
          case JoystickExpaneScript.JoystickPosState.CtrlRun:
            this.fixedRun.gameObject.CustomActive(true);
            this.fixedRunArrow.gameObject.CustomActive(true);
            break;
          default:
            if (this.joystickPosState == JoystickExpaneScript.JoystickPosState.FixedRun)
            {
              this.fixedRun.gameObject.CustomActive(true);
              this.fixedRunArrow.gameObject.CustomActive(false);
              break;
            }
            break;
        }
      }
    }
    int num2 = this.inRunning ? 1 : 0;
    if (num1 == num2)
      return;
    if (this.inRunning)
      Opsive.Shared.Events.EventHandler.ExecuteEvent<SkillIndex>("UICloseButtonMask", SkillIndex.SKill_Run);
    if (this.characterObject is SelfObject characterObject)
      characterObject.UpdateCameraRunOrWalk();
    Opsive.Shared.Events.EventHandler.ExecuteEvent(this.inRunning ? "EnterRunningState" : "ExitRunningState");
  }

  private bool CanChangeToRun(out bool inAutoFire)
  {
    bool run = true;
    inAutoFire = false;
    if (LinqExtensions.IsNullOrEmpty<SkillAbility>((IList<SkillAbility>) this.skillAbilities))
      return false;
    foreach (SkillAbility skillAbility in this.skillAbilities)
    {
      if (skillAbility != null && !skillAbility.CanStopAbility())
      {
        if (skillAbility.m_SkillIndex != SkillIndex.Skill_A4)
          run = false;
        if (skillAbility.m_SkillIndex != SkillIndex.Skill_A4 && skillAbility.m_SkillIndex != SkillIndex.Skill_AC)
        {
          this.pressedCtrlKey = false;
          break;
        }
      }
    }
    if (this.characterObject.beUnit.IsActiveState("STATE_AIM8DIR"))
      run = false;
    return run;
  }

  private void Update()
  {
    if (FightDataManager.GameState < TPS.RunTime.Battle.GameState.GameFight || !(bool) (UnityEngine.Object) this.touchJoystick || (UnityEngine.Object) this.Monitor == (UnityEngine.Object) null || !(bool) (UnityEngine.Object) this.characterObject)
      return;
    if (this.joystickSwip)
    {
      if (!this.touchJoystick.TouchStateWorld.PressedRaw())
      {
        if (this.joystickPosState == JoystickExpaneScript.JoystickPosState.RandomRun)
          this.SetJoystickPosState(JoystickExpaneScript.JoystickPosState.LockRun);
        else if (this.joystickPosState != JoystickExpaneScript.JoystickPosState.LockRun)
          this.SetJoystickPosState(JoystickExpaneScript.JoystickPosState.Normal);
        this.blockCurrentSwip = false;
        this.swipPos = Vector2.zero;
        this.joystickSwip = false;
      }
    }
    else
      this.KeyCodeBlue();
    this.SetJoystickPosState(this.joystickPosState);
    this.characterObject.AnimatorMonitor.SetInRunning(this.inRunning);
    if (this.joystickPosState != JoystickExpaneScript.JoystickPosState.CtrlRun || !this.inRunning)
      this.characterObject.CharacterLocomotion.LockedMovement = false;
    if (this.joystickPosState == JoystickExpaneScript.JoystickPosState.CtrlRun && this.inRunning)
      this.CtrlRunStateRotationCtrl();
    else if (!this.inRunning || this.joystickPosState != JoystickExpaneScript.JoystickPosState.RandomRun)
    {
      this.lastDelX = 0.0f;
      this.LockRotation(false);
    }
    else
    {
      if (this.joystickPosState != JoystickExpaneScript.JoystickPosState.RandomRun)
        return;
      this.LockRotation(true);
    }
  }

  private void LockRotation(bool isLock)
  {
    if (isLock)
      this.Monitor.SetRotationType(AnimatorMonitor.MonitorRotationType.Aim);
    else
      this.Monitor.SetRotationType(AnimatorMonitor.MonitorRotationType.Free);
  }

  private void KeyCodeBlue()
  {
    if (Input.GetKeyDown(KeyCode.P))
      this.randomRot = !this.randomRot;
    bool flag1 = this.backKey1 != KeyCode.None && CF2Input.activeRig.GetKey(this.backKey1);
    bool flag2 = this.backKey2 != KeyCode.None && CF2Input.activeRig.GetKey(this.backKey2);
    if (!this.randomRot && flag1 | flag2)
    {
      this.SetJoystickPosState(JoystickExpaneScript.JoystickPosState.Normal);
    }
    else
    {
      int num = this.runKey1 == KeyCode.None ? 0 : (CF2Input.activeRig.GetKeyDown(this.runKey1) ? 1 : 0);
      bool flag3 = this.runKey2 != KeyCode.None && CF2Input.activeRig.GetKeyDown(this.runKey2);
      if ((num | (flag3 ? 1 : 0)) != 0)
        this.pressedCtrlKey = true;
      if (!this.randomRot && ((this.forwardKey1 == KeyCode.None ? 0 : (CF2Input.activeRig.GetKeyUp(this.forwardKey1) ? 1 : 0)) | (this.forwardKey2 == KeyCode.None ? (false ? 1 : 0) : (CF2Input.activeRig.GetKeyUp(this.forwardKey2) ? 1 : 0))) != 0)
        this.pressedCtrlKey = false;
      bool flag4 = this.joystickPosState == JoystickExpaneScript.JoystickPosState.CtrlRun;
      bool flag5 = this.forwardKey1 != KeyCode.None && CF2Input.activeRig.GetKey(this.forwardKey1);
      bool flag6 = this.forwardKey2 != KeyCode.None && CF2Input.activeRig.GetKey(this.forwardKey2);
      if (!this.randomRot && !flag5 && !flag6)
        this.pressedCtrlKey = false;
      bool flag7 = flag5 | flag6;
      bool pressedCtrlKey = this.pressedCtrlKey;
      bool flag8 = (num | (flag3 ? 1 : 0)) != 0;
      if (this.randomRot)
      {
        if (flag4 && (flag8 || !pressedCtrlKey))
        {
          this.pressedCtrlKey = false;
          this.SetJoystickPosState(JoystickExpaneScript.JoystickPosState.Normal);
          return;
        }
      }
      else if (flag4 && (!flag7 | flag8 || !pressedCtrlKey))
      {
        this.pressedCtrlKey = false;
        this.SetJoystickPosState(JoystickExpaneScript.JoystickPosState.Normal);
        return;
      }
      if (!(flag7 & pressedCtrlKey))
        return;
      this.SetJoystickPosState(JoystickExpaneScript.JoystickPosState.CtrlRun);
    }
  }

  private void CtrlRunStateRotationCtrl()
  {
    int num1 = this.leftKey1 == KeyCode.None ? 0 : (CF2Input.activeRig.GetKey(this.leftKey1) ? 1 : 0);
    bool flag1 = this.leftKey2 != KeyCode.None && CF2Input.activeRig.GetKey(this.leftKey2);
    bool flag2 = this.rightKey1 != KeyCode.None && CF2Input.activeRig.GetKey(this.rightKey1);
    bool flag3 = this.rightKey2 != KeyCode.None && CF2Input.activeRig.GetKey(this.rightKey2);
    int num2 = flag1 ? 1 : 0;
    bool flag4 = (num1 | num2) != 0;
    bool flag5 = flag2 | flag3;
    if (flag4 == flag5)
    {
      if (this.pcDirType == JoystickExpaneScript.PCRunDirType.FW)
        return;
      this.pcDirType = JoystickExpaneScript.PCRunDirType.FW;
      this.LockRotation(true);
    }
    else if (flag4 && this.pcDirType != JoystickExpaneScript.PCRunDirType.LF)
    {
      this.pcDirType = JoystickExpaneScript.PCRunDirType.LF;
      this.LockRotation(true);
    }
    else
    {
      if (!flag5 || this.pcDirType == JoystickExpaneScript.PCRunDirType.RF)
        return;
      this.pcDirType = JoystickExpaneScript.PCRunDirType.RF;
      this.LockRotation(true);
    }
  }

  private void StopRunning()
  {
    if (!this.inRunning && (this.joystickPosState & JoystickExpaneScript.JoystickPosState.Running) == (JoystickExpaneScript.JoystickPosState) 0)
      return;
    if (this.touchJoystick.TouchStateWorld.PressedRaw())
      this.blockCurrentSwip = true;
    this.SetJoystickPosState(JoystickExpaneScript.JoystickPosState.Normal);
    this.pressedCtrlKey = false;
  }

  private void UpdateBindBtn()
  {
    this.runKey1 = this.GetKeyboardSetting(SkillConfig.CustomKeyboardType.Run, 1);
    this.runKey2 = this.GetKeyboardSetting(SkillConfig.CustomKeyboardType.Run, 2);
    this.forwardKey1 = this.GetKeyboardSetting(SkillConfig.CustomKeyboardType.Forward, 1);
    this.forwardKey2 = this.GetKeyboardSetting(SkillConfig.CustomKeyboardType.Forward, 2);
    this.backKey1 = this.GetKeyboardSetting(SkillConfig.CustomKeyboardType.Back, 1);
    this.backKey2 = this.GetKeyboardSetting(SkillConfig.CustomKeyboardType.Back, 2);
    this.leftKey1 = this.GetKeyboardSetting(SkillConfig.CustomKeyboardType.Left, 1);
    this.leftKey2 = this.GetKeyboardSetting(SkillConfig.CustomKeyboardType.Left, 2);
    this.rightKey1 = this.GetKeyboardSetting(SkillConfig.CustomKeyboardType.Right, 1);
    this.rightKey2 = this.GetKeyboardSetting(SkillConfig.CustomKeyboardType.Right, 2);
  }

  private KeyCode GetKeyboardSetting(SkillConfig.CustomKeyboardType customKeyboardType, int index)
  {
    GameSettingKeyboard.KeyboardSetData data;
    if (!Singleton<GameSettingManager>.instance.TryGetKeyboardSetting(customKeyboardType, out data))
      return KeyCode.None;
    return index != 1 ? data.key2 : data.key1;
  }

  private void OnDisable()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent("StopRunningEvent", new Action(this.StopRunning));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<Vector2>(this.joysticSwipEventName, new Action<Vector2>(this.JoystickPosEvent));
  }

  private void OnDestroy()
  {
    this.runBtn.onClick.RemoveAllListeners();
    Opsive.Shared.Events.EventHandler.UnregisterEvent("UpdateBindButton", new Action(this.UpdateBindBtn));
    Opsive.Shared.Events.EventHandler.UnregisterEvent("StopRunningEvent", new Action(this.StopRunning));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<Vector2>(this.joysticSwipEventName, new Action<Vector2>(this.JoystickPosEvent));
    Tweener translateTweener = this.translateTweener;
    if (translateTweener != null)
      TweenExtensions.Kill((Tween) translateTweener);
    this.translateTweener = (Tweener) null;
  }

  [Flags]
  public enum JoystickPosState
  {
    Normal = 1,
    RandomRun = 2,
    FixedRun = 4,
    LockRun = 8,
    CtrlRun = 16, // 0x00000010
    Running = CtrlRun | LockRun | FixedRun | RandomRun, // 0x0000001E
  }

  private enum PCRunDirType
  {
    FW,
    LF,
    RF,
  }
}

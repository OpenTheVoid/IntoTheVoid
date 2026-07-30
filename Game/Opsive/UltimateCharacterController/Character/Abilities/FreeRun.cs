// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.Abilities.FreeRun
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using ControlFreak2;
using DG.Tweening;
using Opsive.Shared.Events;
using Opsive.Shared.Game;
using System;
using TPS.RunTime;
using Unity.Mathematics;
using UnityEngine;



#nullable disable
namespace Opsive.UltimateCharacterController.Character.Abilities;

[DefaultInputName("FreeRun")]
[DefaultStartType(Ability.AbilityStartType.Automatic)]
[DefaultStopType(Ability.AbilityStopType.Automatic)]
[DefaultAbilityIndex(1)]
[DefaultUseRootMotionPosition(Ability.AbilityBoolOverride.False)]
[DefaultUseRootMotionRotation(Ability.AbilityBoolOverride.False)]
public class FreeRun : Ability
{
  private SpeedChange m_SpeedChange;
  [SerializeField]
  private KeyCode m_LeftKey1;
  [SerializeField]
  private KeyCode m_LeftKey2;
  [SerializeField]
  private KeyCode m_RightKey1;
  [SerializeField]
  private KeyCode m_RightKey2;
  private FreeRun.PCRunDirType m_PCDirType;
  private FreeRunInputComponent.InputState m_InputState = FreeRunInputComponent.InputState.Normal;
  [SerializeField]
  private float m_MinAngleCross = 0.52f;
  [SerializeField]
  [Range(10f, 90f)]
  private float m_LFAngle = 30f;
  [SerializeField]
  private float m_TranslateTime = 0.2f;
  private UltimateCharacterLocomotionHandler m_Handler;
  private Tweener m_TranslateTweener;
  private bool releaseInput;
  private bool isRandomRot;

  private SpeedChange SpeedChange
  {
    get
    {
      if (this.m_SpeedChange == null)
        this.m_SpeedChange = this.m_CharacterLocomotion.GetAbility<SpeedChange>();
      return this.m_SpeedChange;
    }
  }

  public override bool IgnorePriority => true;

  public override bool IsConcurrent => true;

  public override void Awake()
  {
    base.Awake();
    this.isRandomRot = true;
    GameSettingKeyboard.KeyboardSetData data1;
    if (Singleton<GameSettingManager>.instance.TryGetKeyboardSetting(SkillConfig.CustomKeyboardType.Left, out data1))
    {
      this.m_LeftKey1 = data1.key1;
      this.m_LeftKey2 = data1.key2;
    }
    GameSettingKeyboard.KeyboardSetData data2;
    if (Singleton<GameSettingManager>.instance.TryGetKeyboardSetting(SkillConfig.CustomKeyboardType.Right, out data2))
    {
      this.m_RightKey1 = data2.key1;
      this.m_RightKey2 = data2.key2;
    }
    this.m_MinAngleCross = 0.52f;
    this.m_LFAngle = 30f;
    this.m_TranslateTime = 0.2f;
    this.m_Handler = GameObjectExtensions.GetCachedComponent<UltimateCharacterLocomotionHandler>(this.m_GameObject);
    Opsive.Shared.Events.EventHandler.RegisterEvent<FreeRunInputComponent.InputState>("RunInputStateChange", new Action<FreeRunInputComponent.InputState>(this.InputChangeEvent));
    Opsive.Shared.Events.EventHandler.RegisterEvent<bool>("ChangRunRandomRot", new Action<bool>(this.ChangeRandomRotEvent));
  }

  public override bool CanStartAbility() => this.CanRun() && base.CanStartAbility();

  protected override void AbilityStarted()
  {
    this.releaseInput = false;
    if (this.m_characterObject is SelfObject characterObject)
      characterObject.ResetRunOrWalkCamera(CameraOffsetType.Run);
    this.m_characterObject.AnimatorMonitor.SetInRunning(true);
    this.m_characterObject.AnimatorMonitor.SetInBrake(false);
    Vector3 deltaRotation = this.m_CharacterLocomotion.DeltaRotation;
    if ((double) math.abs(deltaRotation.y) > 146.0)
      this.m_characterObject.AnimatorMonitor.SetRunBackward(true, deltaRotation.y);
    Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this.m_characterObject, "EnterRunningState");
    Opsive.Shared.Events.EventHandler.ExecuteEvent("EnterRunningState");
    base.AbilityStarted();
  }

  public override bool CanStopAbility()
  {
    if (this.m_AnimatorMonitor.GetRotationType() != AnimatorMonitor.MonitorRotationType.Free)
      return true;
    if (this.m_AnimatorMonitor.HasStatus(BlockModify.LockFly))
      return (double) this.m_CharacterLocomotion.RawInputVector.magnitude == 0.0;
    return this.m_CharacterLocomotion.Grounded && (double) this.m_CharacterLocomotion.RawInputVector.magnitude == 0.0;
  }

  public override void WillBeStopByOtherAbility(Ability ability)
  {
    if (!(ability is SkillAbility skillAbility) || skillAbility.m_SkillIndex == SkillIndex.Skill_A4 || skillAbility.m_SkillIndex == SkillIndex.Skill_AC || skillAbility.m_SkillIndex == SkillIndex.Skill_T1 || skillAbility.m_SkillIndex == SkillIndex.Skill_T2)
      return;
    this.releaseInput = true;
  }

  protected override void AbilityStopped(bool force)
  {
    if (Singleton<CameraManager>.instance.CameraOffsetType == CameraOffsetType.Run && this.m_characterObject is SelfObject characterObject)
      characterObject.ResetRunOrWalkCamera(CameraOffsetType.Walk);
    this.m_characterObject.AnimatorMonitor.SetInRunning(false);
    this.m_characterObject.CharacterLocomotion.LockedMovement = false;
    if (this.releaseInput)
      Opsive.Shared.Events.EventHandler.ExecuteEvent("ReleaseRunJoystickPosState");
    Opsive.Shared.Events.EventHandler.ExecuteEvent((object) this.m_characterObject, "ExitRunningState");
    Opsive.Shared.Events.EventHandler.ExecuteEvent("ExitRunningState");
    base.AbilityStopped(force);
  }

  public override void Update()
  {
    Vector3 deltaRotation = this.m_CharacterLocomotion.DeltaRotation;
    if ((double) math.abs(deltaRotation.y) > 146.0)
      this.m_characterObject.AnimatorMonitor.SetRunBackward(true, deltaRotation.y);
    if (this.m_InputState != FreeRunInputComponent.InputState.CtrlRun)
      this.m_characterObject.CharacterLocomotion.LockedMovement = false;
    if (this.m_InputState == FreeRunInputComponent.InputState.CtrlRun)
      this.CtrlRunStateRotationCtrl();
    base.Update();
  }

  public override void OnDestroy()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<FreeRunInputComponent.InputState>("RunInputStateChange", new Action<FreeRunInputComponent.InputState>(this.InputChangeEvent));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<bool>("ChangRunRandomRot", new Action<bool>(this.ChangeRandomRotEvent));
    Tweener translateTweener = this.m_TranslateTweener;
    if (translateTweener != null)
      TweenExtensions.Kill((Tween) translateTweener);
    this.m_TranslateTweener = (Tweener) null;
    base.OnDestroy();
  }

  private void InputChangeEvent(FreeRunInputComponent.InputState posState)
  {
    this.m_InputState = posState;
  }

  private void ChangeRandomRotEvent(bool randomRot) => this.isRandomRot = randomRot;

  private bool CanRun()
  {
    return this.m_AnimatorMonitor.GetRotationType() == AnimatorMonitor.MonitorRotationType.Free && this.SpeedChange != null && (!((UnityEngine.Object) this.m_characterObject != (UnityEngine.Object) null) || this.m_characterObject.beUnit == null || !this.m_characterObject.beUnit.HasState(StateFlag.BlockInputMove)) && (double) this.m_CharacterLocomotion.InputVector.magnitude != 0.0;
  }

  private void CtrlRunStateRotationCtrl()
  {
    int num1 = this.m_LeftKey1 == KeyCode.None ? 0 : (CF2Input.activeRig.GetKey(this.m_LeftKey1) ? 1 : 0);
    bool flag1 = this.m_LeftKey2 != KeyCode.None && CF2Input.activeRig.GetKey(this.m_LeftKey2);
    bool flag2 = this.m_RightKey1 != KeyCode.None && CF2Input.activeRig.GetKey(this.m_RightKey1);
    bool flag3 = this.m_RightKey2 != KeyCode.None && CF2Input.activeRig.GetKey(this.m_RightKey2);
    int num2 = flag1 ? 1 : 0;
    bool flag4 = (num1 | num2) != 0;
    bool flag5 = flag2 | flag3;
    if (flag4 == flag5)
    {
      if (this.m_PCDirType == FreeRun.PCRunDirType.FW)
        return;
      this.m_PCDirType = FreeRun.PCRunDirType.FW;
      this.LockMovementDir();
    }
    else if (flag4 && this.m_PCDirType != FreeRun.PCRunDirType.LF)
    {
      this.m_PCDirType = FreeRun.PCRunDirType.LF;
      this.LockMovementDir();
    }
    else
    {
      if (!flag5 || this.m_PCDirType == FreeRun.PCRunDirType.RF)
        return;
      this.m_PCDirType = FreeRun.PCRunDirType.RF;
      this.LockMovementDir();
    }
  }

  private void LockMovementDir()
  {
    if (this.isRandomRot)
      return;
    Tweener translateTweener = this.m_TranslateTweener;
    if (translateTweener != null)
      TweenExtensions.Kill((Tween) translateTweener);
    this.m_TranslateTweener = (Tweener) null;
    float v = Mathf.Abs(Mathf.Cos(this.m_LFAngle * ((float) Math.PI / 180f)));
    float num1 = Mathf.Abs(Mathf.Sin(this.m_LFAngle * ((float) Math.PI / 180f)));
    float horizontalMovement = this.m_characterObject.CharacterLocomotionHandler.HorizontalMovement;
    float forwardMovement = this.m_characterObject.CharacterLocomotionHandler.ForwardMovement;
    float from = 0.0f;
    if ((double) forwardMovement != 0.0)
      from = horizontalMovement / forwardMovement * v;
    this.m_characterObject.CharacterLocomotion.LockedMovement = true;
    bool lockedMovement = this.m_characterObject.CharacterLocomotion.LockedMovement;
    float to = this.m_PCDirType != FreeRun.PCRunDirType.LF ? (this.m_PCDirType != FreeRun.PCRunDirType.RF ? 0.0f : num1) : -num1;
    if ((double) to == 0.0 && !lockedMovement)
      return;
    this.m_TranslateTweener = TweenSettingsExtensions.OnComplete<Tweener>(DOVirtual.Float(from, to, this.m_TranslateTime, (TweenCallback<float>) (num =>
    {
      this.m_characterObject.CharacterLocomotion.LockedMovement = true;
      this.m_characterObject.CharacterLocomotion.LockForwardMovement = v;
      this.m_characterObject.CharacterLocomotion.LockHorizontalMovement = num;
    })), (TweenCallback) (() =>
    {
      if (this.m_PCDirType != FreeRun.PCRunDirType.FW)
        return;
      this.m_characterObject.CharacterLocomotion.LockedMovement = false;
    }));
    TweenExtensions.Restart((Tween) this.m_TranslateTweener);
  }

  private enum PCRunDirType
  {
    FW,
    LF,
    RF,
  }
}

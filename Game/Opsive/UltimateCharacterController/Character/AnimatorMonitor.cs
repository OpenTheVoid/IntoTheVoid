// Decompiled with JetBrains decompiler
// Type: Opsive.UltimateCharacterController.Character.AnimatorMonitor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.StateSystem;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.GameEvent;
using TPS.RunTime.Skill;
using TPSFramework;
using UnityEngine;
using UnityEngine.Animations;



#nullable disable
namespace Opsive.UltimateCharacterController.Character;

public class AnimatorMonitor : StateBehavior
{
  private const float EPSILON = 0.001f;
  private const float DEFAULT_BLEND_IN_TIME = 0.2f;
  private const float DEFAULT_BLEND_OUT_TIME = 0.3f;
  public AnimationLayerMixerPlayable mCombatMixer;
  [SerializeField]
  [HideInInspector]
  protected float m_HorizontalMovementDampingTime;
  [SerializeField]
  [HideInInspector]
  protected float m_ForwardMovementDampingTime;
  [SerializeField]
  [HideInInspector]
  protected float m_PitchDampingTime = 0.1f;
  [SerializeField]
  [HideInInspector]
  protected float m_YawDampingTime;
  [SerializeField]
  [HideInInspector]
  protected float m_CombatMixerDampingTime = 0.1f;
  [SerializeField]
  private float m_HorizontalMovement;
  [SerializeField]
  private float m_ForwardMovement;
  [SerializeField]
  private float m_deltaYR;
  [SerializeField]
  private float m_BeHitHorizontal;
  [SerializeField]
  private float m_BeHitForward;
  public AnimatorMonitor.AnimatorState animatorFlag;
  public AnimatorMonitor.AnimatorStateExtended animatorFlagExtended;
  [SerializeField]
  private int m_AbilityIndex;
  public BeUnit BeUnit;
  private AnimStateController _animStateController;
  private AnimatorMonitor.MonitorRotationType _monitorRotationType;
  private Dictionary<int, AnimatorMonitor.SkillAnim> _runningSkillData;
  private float _timeScale;
  private float m_HitWeight = 0.1f;
  private float _forwardDampVel;
  private float _horizontalDampVel;
  private Vector3 _lookDirection;
  private int _moveIndex;
  private int _brakeIndex;
  private ResurgenceState _resurgenceIndex;
  private Animator m_Animator;
  private Dictionary<string, AnimationClip> m_Clips;
  private int m_Height;
  private float m_Pitch;
  private float m_Speed;
  private float m_AnimYaw;
  private float m_Yaw;
  private float _rootOffsetAngle;
  private HashSet<int> _skillList;
  protected float moveSpdMult = 1f;
  protected float runSpdMult = 1f;
  private int _defaultFrameID;
  private float _animYawMagnitude;
  private AnimatorMonitor.FaceDirection _currentFaceDirection;
  private HashSet<SkillStopData> _stopSkillData;
  private float _cachedTimeScale = 1f;
  private float _lastTimeScaleValue;
  private bool _lastIgnoreTimeScale;
  private float _lastGlobalTimeScale = 1f;
  private AnimatorIKManager _ikManager;
  private int _ownerId;
  public AnimatorMonitor.AnimatorState blockAnimatorFlag;
  private BlockModify _blockModify;
  public Queue<PoseData> PoseStateQueue = new Queue<PoseData>();
  public PoseData CurPoseData;
  private bool LockForwardMovement;
  private bool LockHorizontalMovement;
  private AnimatorMonitor.EDeadType _deadType;
  private int _jumpIndex;
  private AnimatorMonitor.HitStateEnum _hitStateEnum;
  private int _poseIndex;
  private SkillAnimationHandler _shareSkillAnimationHandler;
  private Vector2 _aimPos;

  public bool Visible { get; set; }

  public AnimatorMonitor.State m_State { get; set; }

  private AnimatorMonitor.LayerState _LayerState { get; set; } = AnimatorMonitor.LayerState.Base;

  public AnimatorMonitor.LayerState m_LayerState
  {
    get => this._LayerState;
    set => this._LayerState = value;
  }

  public Animator Animator
  {
    get => this.m_Animator;
    private set => this.m_Animator = value;
  }

  public bool IsDefaultFrameID { get; set; } = true;

  public int BrakeIndex
  {
    get => this._brakeIndex;
    set => this._brakeIndex = value;
  }

  public int MoveIndex
  {
    get => this._moveIndex;
    set => this._moveIndex = value;
  }

  public float AnimYawMagnitude
  {
    get => this._animYawMagnitude;
    set => this._animYawMagnitude = value;
  }

  public ResurgenceState ResurgenceIndex
  {
    get => this._resurgenceIndex;
    set => this._resurgenceIndex = value;
  }

  public AnimatorMonitor.FaceDirection CurrentFaceDirection
  {
    get => this._currentFaceDirection;
    set => this._currentFaceDirection = value;
  }

  public float AnimYaw
  {
    get => this.m_AnimYaw;
    set => this.m_AnimYaw = value;
  }

  public int FrameID { get; set; }

  public int WeaponID { get; set; }

  public void SetFrameID(int frameID, bool isDefaultFrameID)
  {
    this.FrameID = frameID;
    this.IsDefaultFrameID = isDefaultFrameID;
  }

  public void SetWeaponID(int weaponID) => this.WeaponID = weaponID;

  public float ExtraRootOffsetAngle
  {
    get
    {
      return (UnityEngine.Object) this._animStateController != (UnityEngine.Object) null ? this._animStateController.ExtraRootOffsetAngle : 0.0f;
    }
  }

  public float RootOffsetAngle
  {
    get
    {
      float num = 0.0f;
      if ((UnityEngine.Object) this._animStateController != (UnityEngine.Object) null)
        num = this._animStateController.ExtraRootOffsetAngle;
      return this._rootOffsetAngle + num;
    }
    set => this._rootOffsetAngle = value;
  }

  public int CombatIndex { get; set; }

  public int AbilityIntData { get; private set; }

  public virtual float MoveSpdMult
  {
    get => this.moveSpdMult * this._timeScale;
    set => this.moveSpdMult = value;
  }

  public virtual float RunSpdMult
  {
    get => this.runSpdMult * this._timeScale;
    set => this.runSpdMult = value;
  }

  public Dictionary<int, AnimatorMonitor.SkillAnim> RunningSkillData
  {
    get
    {
      if (this._runningSkillData == null)
        this._runningSkillData = new Dictionary<int, AnimatorMonitor.SkillAnim>();
      return this._runningSkillData;
    }
  }

  public bool IsRunningSkill { get; set; }

  public HashSet<SkillStopData> StopSkillData
  {
    get
    {
      if (this._stopSkillData == null)
        this._stopSkillData = new HashSet<SkillStopData>();
      return this._stopSkillData;
    }
  }

  public void ClearStopSkillData()
  {
    foreach (SkillStopData data in this._stopSkillData)
      this.ReturnSkillStopDataToPool(data);
    this._stopSkillData?.Clear();
  }

  public virtual float TimeScale
  {
    get
    {
      float animatorTimeScale = GameGlobalManager.GlobalAnimatorTimeScale;
      BeUnit beUnit1 = this.BeUnit;
      int num;
      if ((beUnit1 != null ? (beUnit1.IgnoreGlobalTimeScale ? 1 : 0) : 0) == 0)
      {
        BeUnit beUnit2 = this.BeUnit;
        num = beUnit2 != null ? (beUnit2.IgnoreAnimatorTimeScale ? 1 : 0) : 0;
      }
      else
        num = 1;
      bool flag = num != 0;
      if ((double) this._timeScale != (double) this._lastTimeScaleValue || flag != this._lastIgnoreTimeScale || (double) animatorTimeScale != (double) this._lastGlobalTimeScale)
      {
        this._lastTimeScaleValue = this._timeScale;
        this._lastIgnoreTimeScale = flag;
        this._lastGlobalTimeScale = animatorTimeScale;
        this._cachedTimeScale = this._timeScale * (flag ? 1f : animatorTimeScale);
      }
      return this._cachedTimeScale;
    }
    set => this._timeScale = value;
  }

  public bool AnimatorEnabled
  {
    get => (UnityEngine.Object) this.m_Animator != (UnityEngine.Object) null && this.m_Animator.enabled;
  }

  public float BeHitHorizontal => this.m_BeHitHorizontal;

  public float BeHitForward => this.m_BeHitForward;

  public float DeltaYRot => this.m_deltaYR;

  public float HorizontalMovement => this.m_HorizontalMovement;

  public float Yaw => this.m_Yaw;

  public float ForwardMovement => this.m_ForwardMovement;

  public float HorizontalMovementInSkill { get; private set; }

  public float ForwardMovementInSkill { get; private set; }

  public float HitWeight => this.m_HitWeight;

  public int AbilityInteractData { get; private set; }

  public float AbilityFloatData { get; private set; }

  public AnimatorMonitor.IKMask ikMask
  {
    get => this.IKManager.ikMask;
    set => this.IKManager.ikMask = value;
  }

  public AnimatorMonitor.IKTargetType IKTarget
  {
    get => this.IKManager.IKTarget;
    set => this.IKManager.IKTarget = value;
  }

  public float RotateDamp
  {
    get => this.IKManager.RotateDamp;
    set => this.IKManager.RotateDamp = value;
  }

  public LayerMask IKLayerMask
  {
    get => this.IKManager.IKLayerMask;
    set => this.IKManager.IKLayerMask = value;
  }

  public float IkIgnoreDistance
  {
    get => this.IKManager.IkIgnoreDistance;
    set => this.IKManager.IkIgnoreDistance = value;
  }

  public IKSettingBase vfxIKData
  {
    get => this.IKManager.vfxIKData;
    set => this.IKManager.vfxIKData = value;
  }

  public bool VfxIKValid
  {
    get => this.IKManager.VfxIKValid;
    set => this.IKManager.VfxIKValid = value;
  }

  public bool inSkillLogicIkTrack
  {
    get => this.IKManager.inSkillLogicIkTrack;
    set => this.IKManager.inSkillLogicIkTrack = value;
  }

  public float skillLogicIKBlendInTime
  {
    get => this.IKManager.skillLogicIKBlendInTime;
    set => this.IKManager.skillLogicIKBlendInTime = value;
  }

  public float skillLogicIKBlendOutTime
  {
    get => this.IKManager.skillLogicIKBlendOutTime;
    set => this.IKManager.skillLogicIKBlendOutTime = value;
  }

  public float IKMaxAngleSpd
  {
    get => this.IKManager.IKMaxAngleSpd;
    set => this.IKManager.IKMaxAngleSpd = value;
  }

  public float PoleTargetWeight
  {
    get => this.IKManager.PoleTargetWeight;
    set => this.IKManager.PoleTargetWeight = value;
  }

  public AnimatorMonitor.IKPriority iKPriority
  {
    get => this.IKManager.iKPriority;
    set => this.IKManager.iKPriority = value;
  }

  public AnimatorIKManager IKManager
  {
    get
    {
      if (this._ikManager == null)
        this._ikManager = new AnimatorIKManager(this);
      return this._ikManager;
    }
  }

  protected override void Awake()
  {
    this._runningSkillData = new Dictionary<int, AnimatorMonitor.SkillAnim>();
    this._stopSkillData = new HashSet<SkillStopData>();
    this.m_Animator = GameObjectExtensions.GetCachedComponent<Animator>(this.gameObject);
    this._animStateController = GameObjectExtensions.GetCachedComponent<AnimStateController>(this.gameObject);
    this._ikManager = new AnimatorIKManager(this);
    this.m_State = AnimatorMonitor.State.Combat;
    this.m_LayerState = AnimatorMonitor.LayerState.Base;
    this.IsDefaultFrameID = true;
    this.PoleTargetWeight = 0.0f;
    if ((UnityEngine.Object) GameEntry.Procedure != (UnityEngine.Object) null && GameEntry.Procedure.CurrentProcedure != null && GameEntry.Procedure.CurrentProcedure is ProcedureCity)
      this.m_State = AnimatorMonitor.State.City;
    Opsive.Shared.Events.EventHandler.RegisterEvent<Dictionary<ModelPart, string>>((object) this.gameObject, "ChangeNpcAction", new Action<Dictionary<ModelPart, string>>(this.SetPartAnimation));
  }

  private void SetPartAnimation(Dictionary<ModelPart, string> param)
  {
    foreach (KeyValuePair<ModelPart, string> keyValuePair in param)
    {
      if (!keyValuePair.Value.StringIsNull())
      {
        if (keyValuePair.Value == "Exit")
        {
          this.ExitPost();
          break;
        }
        if (keyValuePair.Key == ModelPart.Body)
          this.SetPoseState(PoseState.Body, keyValuePair.Value);
        else if (keyValuePair.Key == ModelPart.Facial)
          this.SetPoseState(PoseState.Facial, keyValuePair.Value);
        else if (keyValuePair.Key == ModelPart.Mouth)
          this.SetPoseState(PoseState.Mouth, keyValuePair.Value);
      }
    }
  }

  public void ReloadRuntime() => this._shareSkillAnimationHandler = (SkillAnimationHandler) null;

  public void Exit()
  {
    this._runningSkillData.Clear();
    this.SetAnimatorIdle();
  }

  private void OnDestroy()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<Dictionary<ModelPart, string>>((object) this.gameObject, "ChangeNpcAction", new Action<Dictionary<ModelPart, string>>(this.SetPartAnimation));
    this.m_Clips?.Clear();
    this.m_Clips = (Dictionary<string, AnimationClip>) null;
    this._shareSkillAnimationHandler?.Shutdown();
    this._shareSkillAnimationHandler = (SkillAnimationHandler) null;
    this._ikManager = (AnimatorIKManager) null;
    this._runningSkillData = (Dictionary<int, AnimatorMonitor.SkillAnim>) null;
    this._stopSkillData = (HashSet<SkillStopData>) null;
  }

  public void SetState(AnimatorMonitor.State state) => this.m_State = state;

  public void SetClips(int ownerId, AnimationClip[] clips)
  {
    this._ownerId = ownerId;
    if (clips == null)
    {
      LogManager.LogError($"id:{this._ownerId} name: {this.gameObject.name} SetClips AnimClips == null");
    }
    else
    {
      this.m_Clips = new Dictionary<string, AnimationClip>();
      foreach (AnimationClip clip in clips)
      {
        if (!((UnityEngine.Object) clip == (UnityEngine.Object) null))
          this.m_Clips[clip.name] = clip;
      }
    }
  }

  public void AddClips(AnimationClip[] clips)
  {
    if (clips == null)
    {
      LogManager.LogError($"id:{this._ownerId} name: {this.gameObject.name} AddClips AnimClips == null");
    }
    else
    {
      foreach (AnimationClip clip in clips)
      {
        if (!((UnityEngine.Object) clip == (UnityEngine.Object) null))
          this.m_Clips[clip.name] = clip;
      }
    }
  }

  public AnimationClip GetClip(string clipName)
  {
    AnimationClip animationClip;
    return string.IsNullOrEmpty(clipName) || this.m_Clips == null || !this.m_Clips.TryGetValue(clipName, out animationClip) || !((UnityEngine.Object) animationClip != (UnityEngine.Object) null) ? AnimStateController.PLACEHOLDER_CLIP : animationClip;
  }

  public void OnAttachBeUnit(BeUnit beUnit)
  {
    this.BeUnit = beUnit;
    this.TimeScale = 1f;
    this.InitSkill(beUnit);
  }

  private void InitSkill(BeUnit beUnit) => this._skillList = beUnit.GetAllSkillID();

  public bool HasSkill(int skillID) => this._skillList == null || this._skillList.Contains(skillID);

  public void ExpandSkill(int skillID) => this._skillList?.Add(skillID);

  private AnimatorMonitor.SkillAnim GetSkillAnimFromPool() => AnimatorMonitor.SkillAnim.Acquire();

  private void ReturnSkillAnimToPool(AnimatorMonitor.SkillAnim data)
  {
    if (data == null)
      return;
    ((IReference) data).Release();
  }

  private SkillStopData GetSkillStopDataFromPool() => SkillStopData.Acquire();

  private void ReturnSkillStopDataToPool(SkillStopData data)
  {
    if (data == null)
      return;
    ((IReference) data).Release();
  }

  public void StartSkillAnim(int skillId, SkillIndex skillIndex, SkillFrameData frameData)
  {
    if (skillId == 0)
    {
      LogManager.LogError($"[StartSkillAnim] error skillId:{skillId}");
    }
    else
    {
      this.IsRunningSkill = true;
      this.HorizontalMovementInSkill = this.m_HorizontalMovement;
      this.ForwardMovementInSkill = this.m_ForwardMovement;
      AnimatorMonitor.SkillAnim skillAnimFromPool;
      if (!this._runningSkillData.TryGetValue(skillId, out skillAnimFromPool))
      {
        skillAnimFromPool = this.GetSkillAnimFromPool();
        this._runningSkillData[skillId] = skillAnimFromPool;
      }
      skillAnimFromPool.SkillIndex = skillIndex;
      skillAnimFromPool.FrameData = frameData;
    }
  }

  public void ForceUpdate()
  {
    if (!(bool) (UnityEngine.Object) this._animStateController)
      return;
    this._animStateController.ForceUpdate();
  }

  public void UpdateSkillAnim(int skillID, int skillGroupIndex, SkillFrameData frameData)
  {
    if (this._runningSkillData == null)
      return;
    if (!this._runningSkillData.ContainsKey(skillID))
      this.StartSkillAnim(skillID, SkillIndex.Skill_N, frameData);
    this._UpdateSkillAnim(skillID, skillGroupIndex, frameData);
  }

  private void _UpdateSkillAnim(int skillID, int skillGroupIndex, SkillFrameData frameData)
  {
    if (this._runningSkillData == null)
      return;
    this._runningSkillData[skillID].GroupIndex = skillGroupIndex;
    this._runningSkillData[skillID].FrameData = frameData;
  }

  public void StopSkill(int skillId, float fadeout)
  {
    if (this._runningSkillData == null)
      return;
    AnimatorMonitor.SkillAnim data;
    if (this._runningSkillData.TryGetValue(skillId, out data))
    {
      this._runningSkillData.Remove(skillId);
      this.ReturnSkillAnimToPool(data);
      SkillStopData stopDataFromPool = this.GetSkillStopDataFromPool();
      stopDataFromPool.SkillID = skillId;
      stopDataFromPool.FadeOutTime = fadeout;
      this._stopSkillData.Add(stopDataFromPool);
    }
    if (this._runningSkillData.Count != 0)
      return;
    this.IsRunningSkill = false;
  }

  public BlockModify BlockModify => this._blockModify;

  public bool HasStatus(BlockModify status) => (this._blockModify & status) != 0;

  public void AddStatus(BlockModify status) => this._blockModify |= status;

  public void RemoveStatus(BlockModify status) => this._blockModify &= ~status;

  public bool ResetBlockFlag()
  {
    this.blockAnimatorFlag = AnimatorMonitor.AnimatorState.None;
    return true;
  }

  public bool BlockAddAnimatorState(AnimatorMonitor.AnimatorState state)
  {
    if ((this.blockAnimatorFlag & state) == state)
      return false;
    this.blockAnimatorFlag |= state & ~this.blockAnimatorFlag;
    return true;
  }

  protected bool BlockRemoveAnimatorState(AnimatorMonitor.AnimatorState state)
  {
    AnimatorMonitor.AnimatorState animatorState = this.blockAnimatorFlag & state;
    if (animatorState == AnimatorMonitor.AnimatorState.None)
      return false;
    this.blockAnimatorFlag &= ~animatorState;
    return true;
  }

  public AnimatorMonitor.MonitorRotationType GetRotationType() => this._monitorRotationType;

  public void SetRotationType(
    AnimatorMonitor.MonitorRotationType monitorRotationType,
    Vector3 forward)
  {
    if (this.HasStatus(BlockModify.BlockSetMonitorRotationType))
      return;
    this.SetRotationType(monitorRotationType);
    this._lookDirection = forward;
  }

  public void SetLeftRightSwitchMode(bool leftRightSwitchMode)
  {
    if (this.BeUnit == null || (UnityEngine.Object) this.BeUnit.beObject == (UnityEngine.Object) null || !(this.BeUnit.beObject is CharacterObject beObject))
      return;
    beObject.CharacterLocomotion.LeftRightSwitchMode = leftRightSwitchMode;
  }

  public Vector3 GetLookDirection() => this._lookDirection;

  public void SetRotationType(
    AnimatorMonitor.MonitorRotationType monitorRotationType)
  {
    if ((this._monitorRotationType == AnimatorMonitor.MonitorRotationType.FixedDir || this._monitorRotationType == AnimatorMonitor.MonitorRotationType.ContinueFixedDir) && monitorRotationType == AnimatorMonitor.MonitorRotationType.Aim)
      return;
    this._monitorRotationType = monitorRotationType;
  }

  public bool AddAnimatorState(AnimatorMonitor.AnimatorState state)
  {
    if (this.HasStatus(BlockModify.BlockAddState) || this.HasStatus(BlockModify.BlockAddSpecialAnim) && (this.blockAnimatorFlag & state) != AnimatorMonitor.AnimatorState.None)
      return false;
    if (state.HasFlag((Enum) AnimatorMonitor.AnimatorState.InCombat))
    {
      state &= AnimatorMonitor.AnimatorState.InSpawning | AnimatorMonitor.AnimatorState.InDead | AnimatorMonitor.AnimatorState.InMoving | AnimatorMonitor.AnimatorState.InLanding | AnimatorMonitor.AnimatorState.InJump | AnimatorMonitor.AnimatorState.InFall | AnimatorMonitor.AnimatorState.InAim | AnimatorMonitor.AnimatorState.InBrake | AnimatorMonitor.AnimatorState.InHitRecover | AnimatorMonitor.AnimatorState.Invulnerable | AnimatorMonitor.AnimatorState.IsCombatHit | AnimatorMonitor.AnimatorState.IsHit | AnimatorMonitor.AnimatorState.InMoveStart | AnimatorMonitor.AnimatorState.InStun | AnimatorMonitor.AnimatorState.InFalter | AnimatorMonitor.AnimatorState.InLeftTurn | AnimatorMonitor.AnimatorState.InRightTurn | AnimatorMonitor.AnimatorState.Interact | AnimatorMonitor.AnimatorState.IsFocus | AnimatorMonitor.AnimatorState.InRunning | AnimatorMonitor.AnimatorState.InFly | AnimatorMonitor.AnimatorState.DashBrake | AnimatorMonitor.AnimatorState.RunBackwards | AnimatorMonitor.AnimatorState.Dash | AnimatorMonitor.AnimatorState.HitState | AnimatorMonitor.AnimatorState.Wheel | AnimatorMonitor.AnimatorState.LeftRunBackwards | AnimatorMonitor.AnimatorState.Resurgence | AnimatorMonitor.AnimatorState.Pose1 | AnimatorMonitor.AnimatorState.Combat2 | AnimatorMonitor.AnimatorState.CombatDashBrake;
      this.SetInCombat(true);
    }
    return state == AnimatorMonitor.AnimatorState.None || this._AddAnimatorState(state);
  }

  public void AddAnimatorStateExtended(AnimatorMonitor.AnimatorStateExtended state)
  {
    if ((this.animatorFlagExtended & state) == state)
      return;
    this.animatorFlagExtended |= state & ~this.animatorFlagExtended;
  }

  public bool RemoveAnimatorState(AnimatorMonitor.AnimatorState state)
  {
    if (this.HasStatus(BlockModify.BlockRemoveState) || this.HasStatus(BlockModify.BlockRemoveSpecialAnim) && (this.blockAnimatorFlag & state) != AnimatorMonitor.AnimatorState.None)
      return false;
    if (state.HasFlag((Enum) AnimatorMonitor.AnimatorState.InCombat))
    {
      state &= AnimatorMonitor.AnimatorState.InSpawning | AnimatorMonitor.AnimatorState.InDead | AnimatorMonitor.AnimatorState.InMoving | AnimatorMonitor.AnimatorState.InLanding | AnimatorMonitor.AnimatorState.InJump | AnimatorMonitor.AnimatorState.InFall | AnimatorMonitor.AnimatorState.InAim | AnimatorMonitor.AnimatorState.InBrake | AnimatorMonitor.AnimatorState.InHitRecover | AnimatorMonitor.AnimatorState.Invulnerable | AnimatorMonitor.AnimatorState.IsCombatHit | AnimatorMonitor.AnimatorState.IsHit | AnimatorMonitor.AnimatorState.InMoveStart | AnimatorMonitor.AnimatorState.InStun | AnimatorMonitor.AnimatorState.InFalter | AnimatorMonitor.AnimatorState.InLeftTurn | AnimatorMonitor.AnimatorState.InRightTurn | AnimatorMonitor.AnimatorState.Interact | AnimatorMonitor.AnimatorState.IsFocus | AnimatorMonitor.AnimatorState.InRunning | AnimatorMonitor.AnimatorState.InFly | AnimatorMonitor.AnimatorState.DashBrake | AnimatorMonitor.AnimatorState.RunBackwards | AnimatorMonitor.AnimatorState.Dash | AnimatorMonitor.AnimatorState.HitState | AnimatorMonitor.AnimatorState.Wheel | AnimatorMonitor.AnimatorState.LeftRunBackwards | AnimatorMonitor.AnimatorState.Resurgence | AnimatorMonitor.AnimatorState.Pose1 | AnimatorMonitor.AnimatorState.Combat2 | AnimatorMonitor.AnimatorState.CombatDashBrake;
      this.SetInCombat(false);
    }
    return state == AnimatorMonitor.AnimatorState.None || this._RemoveAnimatorState(state);
  }

  public void RemoveAnimatorStateExtended(AnimatorMonitor.AnimatorStateExtended state)
  {
    AnimatorMonitor.AnimatorStateExtended animatorStateExtended = this.animatorFlagExtended & state;
    if (animatorStateExtended == AnimatorMonitor.AnimatorStateExtended.None)
      return;
    this.animatorFlagExtended &= ~animatorStateExtended;
  }

  protected bool _AddAnimatorState(AnimatorMonitor.AnimatorState state)
  {
    if ((this.animatorFlag & state) == state)
      return false;
    this.animatorFlag |= state & ~this.animatorFlag;
    this._OnAddAnimatorState(state);
    return true;
  }

  protected virtual void _OnAddAnimatorState(AnimatorMonitor.AnimatorState state)
  {
  }

  protected bool _RemoveAnimatorState(AnimatorMonitor.AnimatorState state)
  {
    AnimatorMonitor.AnimatorState animatorState = this.animatorFlag & state;
    if (animatorState == AnimatorMonitor.AnimatorState.None)
      return false;
    this.animatorFlag &= ~animatorState;
    return true;
  }

  public bool HasFlag(AnimatorMonitor.AnimatorState state) => (this.animatorFlag & state) == state;

  public bool HasExFlag(AnimatorMonitor.AnimatorStateExtended state)
  {
    return (this.animatorFlagExtended & state) == state;
  }

  public bool HasAnyFlag(params AnimatorMonitor.AnimatorState[] flags)
  {
    if (flags == null || flags.Length == 0)
      throw new ArgumentException("至少需要提供一个标志进行检查");
    foreach (AnimatorMonitor.AnimatorState flag in flags)
    {
      if (this.HasFlag(flag))
        return true;
    }
    return false;
  }

  public void SetAnimSpeed(
    AnimGraph_StateSelector.CharacterAnimationState state,
    float speedMult)
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<float>((object) this.gameObject, state.ToString(), speedMult);
  }

  public void ExitPost()
  {
    this.CurPoseData = (PoseData) null;
    if (!LevelManager.InCity)
      return;
    this.SetPoseState(PoseState.EyeBlink, "ENeutral");
  }

  public bool GetPoseState()
  {
    if (this.PoseStateQueue.Count > 0)
    {
      PoseData poseData = this.PoseStateQueue.Dequeue();
      if (poseData != null)
      {
        if (this.CurPoseData != null)
          this.ReturnPoseDataToPool(this.CurPoseData);
        this.CurPoseData = poseData;
        return true;
      }
    }
    return false;
  }

  private PoseData GetPoseDataFromPool() => PoseData.Acquire();

  private void ReturnPoseDataToPool(PoseData data)
  {
    if (data == null)
      return;
    ((IReference) data).Release();
  }

  public bool SetPoseState(PoseState state, string condition)
  {
    PoseData poseDataFromPool = this.GetPoseDataFromPool();
    poseDataFromPool.PoseState = state;
    poseDataFromPool.PoseCondition = condition;
    this.PoseStateQueue.Enqueue(poseDataFromPool);
    return true;
  }

  public bool IsInTransition(int layerIndex)
  {
    return !((UnityEngine.Object) this.m_Animator == (UnityEngine.Object) null) && this.m_Animator.IsInTransition(layerIndex);
  }

  public bool SetBeHitHorizontalMovementParameter(float value, float timeScale)
  {
    int num = (double) this.m_BeHitHorizontal != (double) value ? 1 : 0;
    if (num == 0)
      return num != 0;
    this.m_BeHitHorizontal = Mathf.SmoothDamp(this.m_BeHitHorizontal, value, ref this._horizontalDampVel, this.m_HorizontalMovementDampingTime);
    if ((double) Mathf.Abs(this.m_BeHitHorizontal) >= 1.0 / 1000.0)
      return num != 0;
    this.m_BeHitHorizontal = 0.0f;
    return num != 0;
  }

  public bool SetBeHitForwardMovementParameter(float value, float timeScale)
  {
    int num = (double) this.m_BeHitForward != (double) value ? 1 : 0;
    if (num == 0)
      return num != 0;
    this.m_BeHitForward = Mathf.SmoothDamp(this.m_BeHitForward, value, ref this._forwardDampVel, this.m_ForwardMovementDampingTime);
    if ((double) Mathf.Abs(this.m_BeHitForward) >= 1.0 / 1000.0)
      return num != 0;
    this.m_BeHitForward = 0.0f;
    return num != 0;
  }

  public void SetDeltaYRot(float value) => this.SetDeltaYRotParameter(value);

  public virtual bool SetDeltaYRotParameter(float value)
  {
    int num = (double) this.m_deltaYR != (double) value ? 1 : 0;
    if (num == 0)
      return num != 0;
    this.m_deltaYR = value;
    return num != 0;
  }

  public void SetHorizontalMovementParameter(float value, float timeScale = 1f)
  {
    this.SetHorizontalMovementParameter(value, timeScale, this.m_HorizontalMovementDampingTime);
  }

  public virtual bool SetHorizontalMovementParameter(
    float value,
    float timeScale,
    float dampingTime)
  {
    if (this.LockHorizontalMovement)
    {
      this.m_HorizontalMovement = 0.0f;
      return true;
    }
    int num = (double) this.m_HorizontalMovement != (double) value ? 1 : 0;
    if (num == 0)
      return num != 0;
    this.m_HorizontalMovement = Mathf.SmoothDamp(this.m_HorizontalMovement, value, ref this._horizontalDampVel, dampingTime);
    if ((double) Mathf.Abs(this.m_HorizontalMovement) >= 1.0 / 1000.0)
      return num != 0;
    this.m_HorizontalMovement = 0.0f;
    return num != 0;
  }

  public void SetForwardMovementParameter(float value, float timeScale = 1f)
  {
    this.SetForwardMovementParameter(value, timeScale, this.m_ForwardMovementDampingTime);
  }

  public void SetForwardLock(bool lockForwardMovement)
  {
    this.LockForwardMovement = lockForwardMovement;
  }

  public void SetHorizontalLock(bool lockHorizontalMovement)
  {
    this.LockHorizontalMovement = lockHorizontalMovement;
  }

  public virtual bool SetForwardMovementParameter(float value, float timeScale, float dampingTime)
  {
    if (this.LockForwardMovement)
    {
      this.m_ForwardMovement = 0.0f;
      return true;
    }
    int num = (double) this.m_ForwardMovement != (double) value ? 1 : 0;
    if (num == 0)
      return num != 0;
    this.m_ForwardMovement = Mathf.SmoothDamp(this.m_ForwardMovement, value, ref this._forwardDampVel, dampingTime);
    if ((double) Mathf.Abs(this.m_ForwardMovement) >= 1.0 / 1000.0)
      return num != 0;
    this.m_ForwardMovement = 0.0f;
    return num != 0;
  }

  public virtual bool SetPitchParameter(float value, float timeScale, float dampingTime)
  {
    int num = (double) this.m_Pitch != (double) value ? 1 : 0;
    if (num == 0)
      return num != 0;
    this.m_Pitch = value;
    return num != 0;
  }

  public void SetYawParameter(float value, float timeScale)
  {
    this.SetYawParameter(value, timeScale, this.m_YawDampingTime);
  }

  public virtual bool SetYawParameter(float value, float timeScale, float dampingTime)
  {
    int num = (double) this.m_Yaw != (double) value ? 1 : 0;
    if (num == 0)
      return num != 0;
    this.m_Yaw = value;
    return num != 0;
  }

  public void SetSpeedParameter(float value, float timeScale)
  {
    this.SetSpeedParameter(value, timeScale, 0.0f);
  }

  public virtual bool SetSpeedParameter(float value, float timeScale, float dampingTime)
  {
    int num = (double) this.m_Speed != (double) value ? 1 : 0;
    if (num == 0)
      return num != 0;
    this.m_Speed = value;
    return num != 0;
  }

  public virtual bool SetHeightParameter(int value)
  {
    int num = this.m_Height != value ? 1 : 0;
    if (num == 0)
      return num != 0;
    this.m_Height = value;
    return num != 0;
  }

  public virtual bool SetAbilityIndexParameter(int value)
  {
    int num = this.m_AbilityIndex != value ? 1 : 0;
    if (num == 0)
      return num != 0;
    this.m_AbilityIndex = value;
    return num != 0;
  }

  public virtual bool SetAbilityIntDataParameter(int value)
  {
    int num = this.AbilityIntData != value ? 1 : 0;
    if (num == 0)
      return num != 0;
    this.AbilityIntData = value;
    return num != 0;
  }

  public void SetAbilityFloatDataParameter(float value, float timeScale)
  {
    this.SetAbilityFloatDataParameter(value, timeScale, 0.0f);
  }

  public virtual bool SetAbilityFloatDataParameter(float value, float timeScale, float dampingTime)
  {
    int num = (double) this.AbilityFloatData != (double) value ? 1 : 0;
    if (num == 0)
      return num != 0;
    this.AbilityFloatData = value;
    return num != 0;
  }

  public void EnableAnimator(bool enable) => this.m_Animator.enabled = enable;

  public void ResetCullingMode() => this.m_Animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;

  public bool SetAnimatorState(AnimatorMonitor.AnimatorState type, bool state, int useData = 0)
  {
    switch (type)
    {
      case AnimatorMonitor.AnimatorState.InSpawning:
        return this.SetSpawning(state);
      case AnimatorMonitor.AnimatorState.InDead:
        return this.SetDead(state);
      case AnimatorMonitor.AnimatorState.InMoving:
        return this.SetMovingParameter(state);
      case AnimatorMonitor.AnimatorState.InLanding:
        return this.SetFallLand(state);
      case AnimatorMonitor.AnimatorState.InJump:
        return this.SetJump(state);
      case AnimatorMonitor.AnimatorState.InFall:
        return this.SetFall(state);
      case AnimatorMonitor.AnimatorState.InCombat:
        return this.SetInCombat(state);
      case AnimatorMonitor.AnimatorState.InAim:
        return this.SetInAim(state);
      case AnimatorMonitor.AnimatorState.InBrake:
        return this.SetInBrake(state);
      case AnimatorMonitor.AnimatorState.InHitRecover:
        return this.SetHitRecover(state);
      case AnimatorMonitor.AnimatorState.Invulnerable:
        return this.SetInvulnerable(state);
      case AnimatorMonitor.AnimatorState.IsCombatHit:
        return this.SetHit(state, true);
      case AnimatorMonitor.AnimatorState.IsHit:
        return this.SetHit(state);
      case AnimatorMonitor.AnimatorState.InMoveStart:
        return this.SetInMoveStart(state);
      case AnimatorMonitor.AnimatorState.InStun:
        return this.SetStun(state);
      case AnimatorMonitor.AnimatorState.InFalter:
        return this.SetOnFalter(state);
      case AnimatorMonitor.AnimatorState.InLeftTurn:
        return this.SetLeftTurn(state);
      case AnimatorMonitor.AnimatorState.InRightTurn:
        return this.SetRightTurn(state);
      case AnimatorMonitor.AnimatorState.Interact:
        return this.SetInteract(state, useData);
      case AnimatorMonitor.AnimatorState.InRunning:
        return this.SetInRunning(state);
      case AnimatorMonitor.AnimatorState.Wheel:
        return this.SetPoseWheel(state, useData);
      case AnimatorMonitor.AnimatorState.Pose1:
        return this.SetPose1(state, useData);
      default:
        LogManager.LogError($"{type} 暂无实现！！！！");
        LogManager.LogError($"{type} 暂无实现！！！！");
        return false;
    }
  }

  public bool ToNormal()
  {
    AnimatorMonitor.AnimatorState animatorState = AnimatorMonitor.AnimatorState.None;
    if (this.HasFlag(AnimatorMonitor.AnimatorState.Pose1))
      animatorState |= AnimatorMonitor.AnimatorState.Pose1;
    if (this.HasFlag(AnimatorMonitor.AnimatorState.InStun))
      animatorState |= AnimatorMonitor.AnimatorState.InStun;
    this.animatorFlag = animatorState;
    return true;
  }

  public bool SetAnimatorIdle()
  {
    AnimatorMonitor.AnimatorState animatorState = AnimatorMonitor.AnimatorState.None;
    if (this.HasFlag(AnimatorMonitor.AnimatorState.Pose1))
      animatorState |= AnimatorMonitor.AnimatorState.Pose1;
    if (this.HasFlag(AnimatorMonitor.AnimatorState.Pose1))
      animatorState |= AnimatorMonitor.AnimatorState.Wheel;
    if (this.HasFlag(AnimatorMonitor.AnimatorState.InStun))
      animatorState |= AnimatorMonitor.AnimatorState.InStun;
    if (this.HasFlag(AnimatorMonitor.AnimatorState.Resurgence))
      animatorState |= AnimatorMonitor.AnimatorState.Resurgence;
    this.animatorFlag = animatorState;
    return true;
  }

  public bool SetSpawning(bool spawning)
  {
    return !spawning ? this._RemoveAnimatorState(AnimatorMonitor.AnimatorState.InSpawning) : this._AddAnimatorState(AnimatorMonitor.AnimatorState.InSpawning);
  }

  public AnimatorMonitor.EDeadType DeadType => this._deadType;

  public void OnDead(AnimatorMonitor.EDeadType deadType = AnimatorMonitor.EDeadType.Normal)
  {
    this._runningSkillData.Clear();
    this._deadType = deadType;
    this.animatorFlag = AnimatorMonitor.AnimatorState.InDead;
    this.SetDead(true);
  }

  public bool SetDead(bool inDead)
  {
    if (inDead)
      this.SetInCombat(false);
    return !inDead ? this._RemoveAnimatorState(AnimatorMonitor.AnimatorState.InDead) : this._AddAnimatorState(AnimatorMonitor.AnimatorState.InDead);
  }

  public virtual bool SetMovingParameter(bool inMoving)
  {
    int num = inMoving ? (this._AddAnimatorState(AnimatorMonitor.AnimatorState.InMoving) ? 1 : 0) : (this._RemoveAnimatorState(AnimatorMonitor.AnimatorState.InMoving) ? 1 : 0);
    if ((num & (inMoving ? 1 : 0)) == 0)
      return num != 0;
    this.SetInMoveStart(true);
    return num != 0;
  }

  public bool SetInBrake(bool inBrake, int index = 0)
  {
    this._brakeIndex = index;
    return !inBrake ? this._RemoveAnimatorState(AnimatorMonitor.AnimatorState.InBrake) : this._AddAnimatorState(AnimatorMonitor.AnimatorState.InBrake);
  }

  public bool SetFallLand(bool land)
  {
    return !land ? this._RemoveAnimatorState(AnimatorMonitor.AnimatorState.InLanding) : this._AddAnimatorState(AnimatorMonitor.AnimatorState.InLanding);
  }

  public bool resetJump { get; set; }

  public int JumpIndex => this._jumpIndex;

  public bool DoubleJump => this._jumpIndex == 1;

  public bool SetJump(bool jump, int jumpIndex = -1)
  {
    if (this.HasFlag(AnimatorMonitor.AnimatorState.InBrake))
      this.SetMovingParameter(false);
    this.resetJump = this._jumpIndex != jumpIndex;
    if (this.resetJump)
      this._jumpIndex = jumpIndex;
    return !jump ? this._RemoveAnimatorState(AnimatorMonitor.AnimatorState.InJump) : this._AddAnimatorState(AnimatorMonitor.AnimatorState.InJump);
  }

  public bool SetFly(bool fly)
  {
    return !fly ? this._RemoveAnimatorState(AnimatorMonitor.AnimatorState.InFly) : this._AddAnimatorState(AnimatorMonitor.AnimatorState.InFly);
  }

  public bool SetFall(bool fall)
  {
    return !fall ? this._RemoveAnimatorState(AnimatorMonitor.AnimatorState.InFall) : this._AddAnimatorState(AnimatorMonitor.AnimatorState.InFall);
  }

  public bool OnGround()
  {
    return this.BeUnit != null && !((UnityEngine.Object) this.BeUnit.beObject == (UnityEngine.Object) null) && this.BeUnit.beObject is CharacterObject beObject && beObject.IsOnGround;
  }

  public bool SetDashInCombatOrNot(bool dash)
  {
    return this.GetRotationType() != AnimatorMonitor.MonitorRotationType.Free || this.SetDash(dash);
  }

  public bool SetCombatDashBrake(bool dashBrake)
  {
    return !dashBrake ? this._RemoveAnimatorState(AnimatorMonitor.AnimatorState.CombatDashBrake) : this._AddAnimatorState(AnimatorMonitor.AnimatorState.CombatDashBrake);
  }

  public bool SetInCombat(bool value, float combatMixerDampingTime = 0.1f)
  {
    if (this.HasFlag(AnimatorMonitor.AnimatorState.InDead))
    {
      this._RemoveAnimatorState(AnimatorMonitor.AnimatorState.InCombat);
      return false;
    }
    int num = value ? (this._AddAnimatorState(AnimatorMonitor.AnimatorState.InCombat) ? 1 : 0) : (this._RemoveAnimatorState(AnimatorMonitor.AnimatorState.InCombat) ? 1 : 0);
    if (num == 0)
      return num != 0;
    if (!this.HasFlag(AnimatorMonitor.AnimatorState.InCombat))
      this.IKTarget = AnimatorMonitor.IKTargetType.None;
    this.m_CombatMixerDampingTime = combatMixerDampingTime;
    return num != 0;
  }

  public bool SetHit(bool hit, bool isCombat = false, float hitWeight = 1f)
  {
    if (hit)
      this.m_HitWeight = hitWeight;
    return isCombat ? (!hit ? this._RemoveAnimatorState(AnimatorMonitor.AnimatorState.IsCombatHit) : this._AddAnimatorState(AnimatorMonitor.AnimatorState.IsCombatHit)) : (!hit ? this._RemoveAnimatorState(AnimatorMonitor.AnimatorState.IsHit) : this._AddAnimatorState(AnimatorMonitor.AnimatorState.IsHit));
  }

  public AnimatorMonitor.HitStateEnum HitState => this._hitStateEnum;

  public bool SetHitFly(bool hit, AnimatorMonitor.HitStateEnum hitStateEnum = AnimatorMonitor.HitStateEnum.HitFly)
  {
    this._hitStateEnum = hitStateEnum;
    return !hit ? this._RemoveAnimatorState(AnimatorMonitor.AnimatorState.HitState) : this._AddAnimatorState(AnimatorMonitor.AnimatorState.HitState);
  }

  public bool SetHitFall(bool hit, AnimatorMonitor.HitStateEnum hitStateEnum = AnimatorMonitor.HitStateEnum.HitFall)
  {
    this._hitStateEnum = hitStateEnum;
    return !hit ? this._RemoveAnimatorState(AnimatorMonitor.AnimatorState.HitState) : this._AddAnimatorState(AnimatorMonitor.AnimatorState.HitState);
  }

  public bool SetHitCollapse(bool hit, AnimatorMonitor.HitStateEnum hitStateEnum = AnimatorMonitor.HitStateEnum.HitCollapse)
  {
    this._hitStateEnum = hitStateEnum;
    return !hit ? this._RemoveAnimatorState(AnimatorMonitor.AnimatorState.HitState) : this._AddAnimatorState(AnimatorMonitor.AnimatorState.HitState);
  }

  public bool SetHitReset(bool hit, AnimatorMonitor.HitStateEnum hitStateEnum = AnimatorMonitor.HitStateEnum.HitReset)
  {
    this._hitStateEnum = hitStateEnum;
    return !hit ? this._RemoveAnimatorState(AnimatorMonitor.AnimatorState.HitState) : this._AddAnimatorState(AnimatorMonitor.AnimatorState.HitState);
  }

  public bool SetResurgence(bool resurgence, ResurgenceState index = ResurgenceState.None)
  {
    this.ResurgenceIndex = index;
    return !resurgence ? this._RemoveAnimatorState(AnimatorMonitor.AnimatorState.Resurgence) : this._AddAnimatorState(AnimatorMonitor.AnimatorState.Resurgence);
  }

  public bool SetOnFalter(bool falter)
  {
    return !falter ? this._RemoveAnimatorState(AnimatorMonitor.AnimatorState.InFalter) : this._AddAnimatorState(AnimatorMonitor.AnimatorState.InFalter);
  }

  public bool SetLeftTurn(bool leftTurn)
  {
    return !leftTurn ? this._RemoveAnimatorState(AnimatorMonitor.AnimatorState.InLeftTurn) : this._AddAnimatorState(AnimatorMonitor.AnimatorState.InLeftTurn);
  }

  public bool SetRightTurn(bool rightTurn)
  {
    return !rightTurn ? this._RemoveAnimatorState(AnimatorMonitor.AnimatorState.InRightTurn) : this._AddAnimatorState(AnimatorMonitor.AnimatorState.InRightTurn);
  }

  public bool SetInteract(bool interact, int interactData)
  {
    this.AbilityInteractData = interactData;
    return !interact ? this._RemoveAnimatorState(AnimatorMonitor.AnimatorState.Interact) : this._AddAnimatorState(AnimatorMonitor.AnimatorState.Interact);
  }

  public virtual bool SetInRunning(bool running)
  {
    int num = running ? (this._AddAnimatorState(AnimatorMonitor.AnimatorState.InRunning) ? 1 : 0) : (this._RemoveAnimatorState(AnimatorMonitor.AnimatorState.InRunning) ? 1 : 0);
    if (num == 0)
      return num != 0;
    this.SetInMoveStart(true);
    return num != 0;
  }

  public int PoseIndex => this._poseIndex;

  public virtual bool SetPose1(bool pose1, int poseIndex = 0)
  {
    bool flag = pose1 ? this._AddAnimatorState(AnimatorMonitor.AnimatorState.Pose1) : this._RemoveAnimatorState(AnimatorMonitor.AnimatorState.Pose1);
    if (this._poseIndex != poseIndex)
    {
      this._poseIndex = poseIndex;
      flag = true;
    }
    return flag;
  }

  public int PoseIndex_Wheel { get; private set; }

  public virtual bool SetPoseWheel(bool bAdd, int poseIndex = 0)
  {
    bool flag = bAdd ? this._AddAnimatorState(AnimatorMonitor.AnimatorState.Wheel) : this._RemoveAnimatorState(AnimatorMonitor.AnimatorState.Wheel);
    if (this.PoseIndex_Wheel != poseIndex)
    {
      this.PoseIndex_Wheel = poseIndex;
      flag = true;
    }
    return flag;
  }

  public bool SetRunBackward(bool runBack, float delatY)
  {
    if (runBack)
    {
      if (this.HasFlag(AnimatorMonitor.AnimatorState.InJump) || this.HasFlag(AnimatorMonitor.AnimatorState.InFall))
        return false;
      if (this._AddAnimatorState((double) delatY >= 0.0 ? AnimatorMonitor.AnimatorState.RunBackwards : AnimatorMonitor.AnimatorState.LeftRunBackwards))
        this.RemoveAnimatorState((double) delatY >= 0.0 ? AnimatorMonitor.AnimatorState.LeftRunBackwards : AnimatorMonitor.AnimatorState.RunBackwards);
    }
    else
      this._RemoveAnimatorState((double) delatY >= 0.0 ? AnimatorMonitor.AnimatorState.RunBackwards : AnimatorMonitor.AnimatorState.LeftRunBackwards);
    return true;
  }

  public bool SetIsFocus(bool focus)
  {
    return !focus ? this._RemoveAnimatorState(AnimatorMonitor.AnimatorState.IsFocus) : this._AddAnimatorState(AnimatorMonitor.AnimatorState.IsFocus);
  }

  public bool SetStun(bool stun)
  {
    return !stun ? this._RemoveAnimatorState(AnimatorMonitor.AnimatorState.InStun) : this._AddAnimatorState(AnimatorMonitor.AnimatorState.InStun);
  }

  public bool SetHitRecover(bool hitRecover)
  {
    return !hitRecover ? this._RemoveAnimatorState(AnimatorMonitor.AnimatorState.InHitRecover) : this._AddAnimatorState(AnimatorMonitor.AnimatorState.InHitRecover);
  }

  public bool SetInvulnerable(bool invul)
  {
    return !invul ? this._RemoveAnimatorState(AnimatorMonitor.AnimatorState.Invulnerable) : this._AddAnimatorState(AnimatorMonitor.AnimatorState.Invulnerable);
  }

  public bool SetInAim(bool aim)
  {
    return !aim ? this._RemoveAnimatorState(AnimatorMonitor.AnimatorState.InAim) : this._AddAnimatorState(AnimatorMonitor.AnimatorState.InAim);
  }

  public bool SetInMoveStart(bool specialAim)
  {
    if (specialAim)
      this.SetPoseWheel(false);
    return !specialAim ? this._RemoveAnimatorState(AnimatorMonitor.AnimatorState.InMoveStart) : this._AddAnimatorState(AnimatorMonitor.AnimatorState.InMoveStart);
  }

  public bool SetDash(bool dash)
  {
    return !dash ? this._RemoveAnimatorState(AnimatorMonitor.AnimatorState.Dash) : this._AddAnimatorState(AnimatorMonitor.AnimatorState.Dash);
  }

  public bool SetDashBrake(bool dash)
  {
    return !dash ? this._RemoveAnimatorState(AnimatorMonitor.AnimatorState.DashBrake) : this._AddAnimatorState(AnimatorMonitor.AnimatorState.DashBrake);
  }

  public SkillAnimationHandler GetSharedSkillAnimationHandle(
    AnimatorMonitor animMonitor,
    AnimationLayerMixerPlayable mixer,
    SkillVisualDefinition[] skillVisualDefs)
  {
    if (this._shareSkillAnimationHandler == null)
      this._shareSkillAnimationHandler = new SkillAnimationHandler(animMonitor, mixer, skillVisualDefs);
    return this._shareSkillAnimationHandler;
  }

  public void RefreshAimIkPoint(string gunPoint, string gunTail)
  {
    if (this.BeUnit == null || (UnityEngine.Object) this.BeUnit.beObject == (UnityEngine.Object) null || !(this.BeUnit.beObject is CharacterObject beObject))
      return;
    beObject.RefreshAimIkPoint(gunPoint, gunTail);
  }

  public Vector2 AimPos => this._aimPos;

  public void SetAimPose(Vector2 aimPos) => this._aimPos = aimPos;

  public enum FaceDirection
  {
    Idle,
    Left,
    Right,
  }

  [Flags]
  public enum AnimatorState
  {
    None = 0,
    InSpawning = 1,
    InDead = 2,
    InMoving = 4,
    InLanding = 8,
    InJump = 16, // 0x00000010
    InFall = 32, // 0x00000020
    InCombat = 64, // 0x00000040
    InAim = 128, // 0x00000080
    InBrake = 256, // 0x00000100
    InHitRecover = 512, // 0x00000200
    Invulnerable = 1024, // 0x00000400
    IsCombatHit = 2048, // 0x00000800
    IsHit = 4096, // 0x00001000
    InMoveStart = 8192, // 0x00002000
    InStun = 16384, // 0x00004000
    InFalter = 32768, // 0x00008000
    InLeftTurn = 65536, // 0x00010000
    InRightTurn = 131072, // 0x00020000
    Interact = 262144, // 0x00040000
    IsFocus = 524288, // 0x00080000
    InRunning = 1048576, // 0x00100000
    InFly = 2097152, // 0x00200000
    DashBrake = 4194304, // 0x00400000
    RunBackwards = 8388608, // 0x00800000
    Dash = 16777216, // 0x01000000
    HitState = 33554432, // 0x02000000
    Wheel = 67108864, // 0x04000000
    LeftRunBackwards = 134217728, // 0x08000000
    Resurgence = 268435456, // 0x10000000
    Pose1 = 536870912, // 0x20000000
    Combat2 = 1073741824, // 0x40000000
    CombatDashBrake = -2147483648, // 0x80000000
  }

  [Flags]
  public enum AnimatorStateExtended
  {
    None = 0,
    FlyDown = 1,
    FlyUp = 2,
  }

  public enum IKMask
  {
    None = 0,
    NoAim = 1,
    LockTarget = 2,
    Crosshair = 3,
    SmartAim = 3,
    FixedPos = 4,
  }

  public enum IKPriority
  {
    Normal,
    Skill,
    Important,
    Vitally,
  }

  [Serializable]
  public enum State
  {
    Combat,
    City,
  }

  [Serializable]
  public enum LayerState
  {
    None,
    Base,
    State1,
    State2,
    Rider,
    Flight,
  }

  public enum IKTargetType
  {
    None = 0,
    LockTarget = 10, // 0x0000000A
    Crosshair = 20, // 0x00000014
    SmartAim = 21, // 0x00000015
    FixedPos = 30, // 0x0000001E
  }

  public enum MonitorRotationType
  {
    Free,
    Aim,
    FixedDir,
    ContinueFixedDir,
    Fly,
  }

  public class SkillAnim : IReference
  {
    public SkillFrameData FrameData;
    public int GroupIndex;
    public bool IsAdditive;
    public SkillIndex SkillIndex;
    public AvatarMask SkillMask;

    public static AnimatorMonitor.SkillAnim Acquire()
    {
      return ReferencePool.Acquire<AnimatorMonitor.SkillAnim>();
    }

    public void Clear()
    {
      this.SkillIndex = SkillIndex.Skill_N;
      this.GroupIndex = 0;
    }
  }

  [Flags]
  public enum EDeadType
  {
    Normal = 0,
    Falter = 1,
    SpecialInAir = 2,
  }

  public enum HitStateEnum
  {
    None,
    HitFly,
    HitFall,
    HitCollapse,
    HitReset,
  }
}

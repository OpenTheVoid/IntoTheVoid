// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.AnimGraph_Move8Dir
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Utility;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

#nullable disable
namespace TPS.RunTime;

[Serializable]
public class AnimGraph_Move8Dir : AnimGraphState
{
  [HideInInspector]
  public int _AimBaseGroupPlaceholder;
  public float Focus_allAimSpeed;
  public BlendSpaceNode[] Focus_AimBlendSpaceNodes;
  public float Focus_allJumpSpeed;
  public BlendSpaceNode[] Focus_JumpBlendSpaceNodes;
  public float Focus_allDoubleJumpSpeed;
  public BlendSpaceNode[] Focus_DoubleJumpBlendSpaceNodes;
  public float Focus_allFallSpeed;
  public BlendSpaceNode[] Focus_FallBlendSpaceNodes;
  [HideInInspector]
  public int _CombatBaseGroupPlaceholder;
  public float allJumpSpeed;
  public BlendSpaceNode[] jumpBlendSpaceNodes;
  public BlendSpaceNode[] doubleJumpBlendSpaceNodes;
  public float allFallSpeed;
  public BlendSpaceNode[] fallBlendSpaceNodes;
  public float allNoAimSpeed;
  public BlendSpaceNode[] NoAimBlendSpaceNodes;
  public float allAimSpeed;
  public BlendSpaceNode[] AimBlendSpaceNodes;
  public float flySpeed;
  public int flyAdditive;
  public BlendSpaceNode[] FlyBlendSpaceNodes;
  public float flyAimSpeed;
  public int flyAimAdditive;
  public BlendSpaceNode[] FlyAimBlendSpaceNodes;
  public float combat2Speed;
  public int combat2Additive;
  public BlendSpaceNode[] Combat2BlendSpaceNodes;
  public RootCrctPosToggle[] RootCrctPosToggleArray;
  [HideInInspector]
  public int _FusionGroupPlaceholder;
  public float radio = 1f;
  public float animMovePlaySpeed = 1f;
  public GunPoint[] AimGunPointBlendSpaceNodes;
  public AnimGraph_Move8Dir.Move8DirTransition[] CombatTransitions;
  public Dictionary<AnimGraph_Move8Dir.Move8DirType, float> radioDic;

  private void ResetRootCrctPos()
  {
    this.RootCrctPosToggleArray = new RootCrctPosToggle[8];
    this.RootCrctPosToggleArray[0] = new RootCrctPosToggle()
    {
      Enable = false,
      stRootCrctPos = new Vector2(-1f, 0.0f),
      endRootCrctPos = new Vector2(-1f, 1f)
    };
    this.RootCrctPosToggleArray[1] = new RootCrctPosToggle()
    {
      Enable = false,
      stRootCrctPos = new Vector2(-1f, 1f),
      endRootCrctPos = new Vector2(0.0f, 1f)
    };
    this.RootCrctPosToggleArray[2] = new RootCrctPosToggle()
    {
      Enable = false,
      stRootCrctPos = new Vector2(0.0f, 1f),
      endRootCrctPos = new Vector2(1f, 1f)
    };
    this.RootCrctPosToggleArray[3] = new RootCrctPosToggle()
    {
      Enable = false,
      stRootCrctPos = new Vector2(1f, 1f),
      endRootCrctPos = new Vector2(1f, 0.0f)
    };
    this.RootCrctPosToggleArray[4] = new RootCrctPosToggle()
    {
      Enable = false,
      stRootCrctPos = new Vector2(1f, 0.0f),
      endRootCrctPos = new Vector2(1f, -1f)
    };
    this.RootCrctPosToggleArray[5] = new RootCrctPosToggle()
    {
      Enable = false,
      stRootCrctPos = new Vector2(1f, -1f),
      endRootCrctPos = new Vector2(0.0f, -1f)
    };
    this.RootCrctPosToggleArray[6] = new RootCrctPosToggle()
    {
      Enable = false,
      stRootCrctPos = new Vector2(0.0f, -1f),
      endRootCrctPos = new Vector2(-1f, -1f)
    };
    this.RootCrctPosToggleArray[7] = new RootCrctPosToggle()
    {
      Enable = false,
      stRootCrctPos = new Vector2(-1f, -1f),
      endRootCrctPos = new Vector2(-1f, 0.0f)
    };
  }

  public override IAnimGraphInstance CreateInstance(
    IAnimGraphInstance creatorInstance,
    AnimatorMonitor monitor,
    PlayableGraph playableGraph)
  {
    return (IAnimGraphInstance) new AnimGraph_Move8Dir.Instance(creatorInstance, monitor, playableGraph, this);
  }

  private void changeJumpAllData()
  {
    for (int index = 0; index < 9; ++index)
      this.jumpBlendSpaceNodes[index].speed = this.allJumpSpeed;
  }

  private void changeFallAllData()
  {
    for (int index = 0; index < 9; ++index)
      this.fallBlendSpaceNodes[index].speed = this.allFallSpeed;
  }

  private void changeNoAimAllData()
  {
    for (int index = 0; index < 9; ++index)
      this.NoAimBlendSpaceNodes[index].speed = this.allNoAimSpeed;
  }

  private void changeAimAllData()
  {
    for (int index = 0; index < 9; ++index)
      this.AimBlendSpaceNodes[index].speed = this.allAimSpeed;
  }

  private void changeFlyAllData()
  {
    for (int index = 0; index < 9; ++index)
      this.FlyBlendSpaceNodes[index].speed = this.flySpeed;
  }

  private void changecombat2AllData()
  {
    for (int index = 0; index < 9; ++index)
      this.Combat2BlendSpaceNodes[index].speed = this.flySpeed;
  }

  private void changeFlyAimAllData()
  {
    for (int index = 0; index < 9; ++index)
      this.FlyAimBlendSpaceNodes[index].speed = this.flyAimSpeed;
  }

  public override string[] GetAnimClipPaths()
  {
    if (this.NoAimBlendSpaceNodes == null)
      return new string[0];
    List<string> list = ((IEnumerable<BlendSpaceNode>) this.NoAimBlendSpaceNodes).Select<BlendSpaceNode, string>((Func<BlendSpaceNode, string>) (node => node.clipName)).ToList<string>();
    if (this.Focus_AimBlendSpaceNodes != null)
      list.AddRange(((IEnumerable<BlendSpaceNode>) this.Focus_AimBlendSpaceNodes).Select<BlendSpaceNode, string>((Func<BlendSpaceNode, string>) (node => node.clipName)));
    if (this.Focus_JumpBlendSpaceNodes != null)
      list.AddRange(((IEnumerable<BlendSpaceNode>) this.Focus_JumpBlendSpaceNodes).Select<BlendSpaceNode, string>((Func<BlendSpaceNode, string>) (node => node.clipName)));
    if (this.Focus_DoubleJumpBlendSpaceNodes != null)
      list.AddRange(((IEnumerable<BlendSpaceNode>) this.Focus_DoubleJumpBlendSpaceNodes).Select<BlendSpaceNode, string>((Func<BlendSpaceNode, string>) (node => node.clipName)));
    if (this.Focus_FallBlendSpaceNodes != null)
      list.AddRange(((IEnumerable<BlendSpaceNode>) this.Focus_FallBlendSpaceNodes).Select<BlendSpaceNode, string>((Func<BlendSpaceNode, string>) (node => node.clipName)));
    if (this.jumpBlendSpaceNodes != null)
      list.AddRange(((IEnumerable<BlendSpaceNode>) this.jumpBlendSpaceNodes).Select<BlendSpaceNode, string>((Func<BlendSpaceNode, string>) (node => node.clipName)));
    if (this.doubleJumpBlendSpaceNodes != null)
      list.AddRange(((IEnumerable<BlendSpaceNode>) this.doubleJumpBlendSpaceNodes).Select<BlendSpaceNode, string>((Func<BlendSpaceNode, string>) (node => node.clipName)));
    if (this.fallBlendSpaceNodes != null)
      list.AddRange(((IEnumerable<BlendSpaceNode>) this.fallBlendSpaceNodes).Select<BlendSpaceNode, string>((Func<BlendSpaceNode, string>) (node => node.clipName)));
    if (this.AimBlendSpaceNodes != null)
      list.AddRange(((IEnumerable<BlendSpaceNode>) this.AimBlendSpaceNodes).Select<BlendSpaceNode, string>((Func<BlendSpaceNode, string>) (node => node.clipName)));
    if (this.FlyBlendSpaceNodes != null)
      list.AddRange(((IEnumerable<BlendSpaceNode>) this.FlyBlendSpaceNodes).Select<BlendSpaceNode, string>((Func<BlendSpaceNode, string>) (node => node.clipName)));
    if (this.FlyAimBlendSpaceNodes != null)
      list.AddRange(((IEnumerable<BlendSpaceNode>) this.FlyAimBlendSpaceNodes).Select<BlendSpaceNode, string>((Func<BlendSpaceNode, string>) (node => node.clipName)));
    if (this.Combat2BlendSpaceNodes != null)
      list.AddRange(((IEnumerable<BlendSpaceNode>) this.Combat2BlendSpaceNodes).Select<BlendSpaceNode, string>((Func<BlendSpaceNode, string>) (node => node.clipName)));
    return list.ToArray();
  }

  public enum Move8DirType
  {
    NoAim,
    Jump,
    Fall,
    Aim,
    Fly,
    FlyAim,
    Combat2,
    FocusAim,
    FocusJump,
    FocusFall,
    DoubleJump,
    FocusDoubleJump,
    Nums,
  }

  public struct Move8DirTransition(
    AnimGraph_Move8Dir.Move8DirType source,
    AnimGraph_Move8Dir.Move8DirType destination,
    float duration)
  {
    public AnimGraph_Move8Dir.Move8DirType source = source;
    public AnimGraph_Move8Dir.Move8DirType destination = destination;
    public float duration = duration;
  }

  private class Instance : IAnimGraphInstance
  {
    bool IAnimGraphInstance.Check() => true;

    float IAnimGraphInstance. GetClipTime() => 0.0f;

    void IAnimGraphInstance.Enter() => this.SetTime(0.0f);

    void IAnimGraphInstance.OnChange()
    {
    }

    void IAnimGraphInstance.SetUseOld(bool active)
    {
    }


    private readonly float default8DirTDuration = 0.2f;
    private readonly float defaultMoveSpeed;
    private readonly UltimateCharacterLocomotion m_CharacterLocomotion;
    private readonly AnimatorMonitor m_Monitor;
    private readonly Dictionary<AnimGraph_Move8Dir.Move8DirType, Dictionary<AnimGraph_Move8Dir.Move8DirType, float>> m8DirTransDict;
    private readonly int[] mAdditiveStates;
    private readonly AnimationLayerMixerPlayable mCombatMixer;
    private readonly IAnimGraphInstance mCreator;
    private readonly AnimationMixerPlayable mMoveMixer;
    private readonly SimpleTransition<AnimationMixerPlayable> mStateTransition;
    private readonly float overThreshold = 15f;
    private readonly int port;
    private readonly RootCrctPosToggle[] RootCrctPosToggleArray;
    private float currentAngleBlendVel;
    private Vector2 currentBlendVel;
    private Vector2 currentPosition;
    private AnimGraph_Move8Dir.Move8DirType currentState;
    private AnimGraph_Move8Dir.Move8DirType lastState;
    private float curYaw;
    private float curMagnitude;
    private float InterTransDur;
    private bool lastIncombat;
    private bool curIncombat;
    private BlendTreeEntry[] mBlendTreeEntries;
    private SkillAnimationHandler mSkillAnimationHandler;
    private readonly float normalRadio;
    private float radio;
    private readonly Dictionary<AnimGraph_Move8Dir.Move8DirType, float> radioDic;
    private bool useOld;
    private bool lastUseOld;

    public Instance(
      IAnimGraphInstance creatorInstance,
      AnimatorMonitor monitor,
      PlayableGraph graph,
      AnimGraph_Move8Dir settings)
    {
      this.RootCrctPosToggleArray = settings.RootCrctPosToggleArray;
      if (this.RootCrctPosToggleArray != null)
      {
        foreach (RootCrctPosToggle rootCrctPosToggle in this.RootCrctPosToggleArray)
          rootCrctPosToggle.Cal();
      }
      this.mCreator = creatorInstance;
      this.m_Monitor = monitor;
      if (this.m_Monitor.BeUnit is CharacterUnit beUnit)
      {
        CharacterObject beObject = beUnit.beObject;
        if ((UnityEngine.Object) beObject != (UnityEngine.Object) null)
          this.m_CharacterLocomotion = beObject.CharacterLocomotion;
      }
      this.defaultMoveSpeed = settings.animMovePlaySpeed;
      this.currentState = AnimGraph_Move8Dir.Move8DirType.NoAim;
      this.lastState = this.currentState;
      this.mCombatMixer = monitor.mCombatMixer;
      this.mMoveMixer = AnimationMixerPlayable.Create(graph, 0, true);
      this.mAdditiveStates = new int[12];
      List<int> stateTransitionPorts = new List<int>();
      this.normalRadio = (double) settings.radio == 0.0 ? 1f : settings.radio;
      this.radioDic = settings.radioDic;
      this.InitMove8Dir(monitor, graph, settings, stateTransitionPorts);
      this.mStateTransition = new SimpleTransition<AnimationMixerPlayable>(this.mMoveMixer, stateTransitionPorts.ToArray());
      this.m8DirTransDict = new Dictionary<AnimGraph_Move8Dir.Move8DirType, Dictionary<AnimGraph_Move8Dir.Move8DirType, float>>();
      if (settings.CombatTransitions != null)
      {
        foreach (AnimGraph_Move8Dir.Move8DirTransition combatTransition in settings.CombatTransitions)
        {
          if (!this.m8DirTransDict.ContainsKey(combatTransition.source))
            this.m8DirTransDict.Add(combatTransition.source, new Dictionary<AnimGraph_Move8Dir.Move8DirType, float>());
          if (!this.m8DirTransDict[combatTransition.source].ContainsKey(combatTransition.destination))
            this.m8DirTransDict[combatTransition.source].Add(combatTransition.destination, combatTransition.duration);
        }
      }
      this.InitSkill(monitor);
    }

    public SkillVisualDefinition[] GetSkillVisuals() => this.mCreator.GetSkillVisuals();

    public void Pause()
    {
    }

    public void Resume()
    {
    }

    public void SetSpeed(float speedMult)
    {
      PlayableExtensions.SetSpeed<AnimationMixerPlayable>(this.mMoveMixer, (double) this.defaultMoveSpeed * (double) speedMult);
    }

    public bool Completed() => throw new NotImplementedException();

    public void Shutdown() => this.mSkillAnimationHandler?.Shutdown();

    public void SetPlayableInput(int portId, Playable playable, int playablePort)
    {
      throw new NotImplementedException();
    }

    public void GetPlayableOutput(int portId, ref Playable playable, ref int playablePort)
    {
      playable = (Playable) this.mMoveMixer;
      playablePort = 0;
    }

    public void SetTime(float time)
    {
      PlayableExtensions.SetTime<AnimationMixerPlayable>(this.mMoveMixer, (double) time);
    }

    public void Update(float deltaTime)
    {
      this.Update8Dir(deltaTime);
      this.UpdateSkill();
      this.lastState = this.currentState;
    }

    public void SetUseOld(bool active) => this.useOld = active;

    private void InitMove8Dir(
      AnimatorMonitor monitor,
      PlayableGraph graph,
      AnimGraph_Move8Dir settings,
      List<int> stateTransitionPorts)
    {
      this.mBlendTreeEntries = new BlendTreeEntry[12];
      int index1 = 0;
      if (!LinqExtensions.IsNullOrEmpty<BlendSpaceNode>((IList<BlendSpaceNode>) settings.NoAimBlendSpaceNodes))
      {
        this.mBlendTreeEntries[index1].controller = new BlendTree2dSimpleDirectional(monitor, graph, settings.NoAimBlendSpaceNodes);
        this.mBlendTreeEntries[index1].port = PlayableExtensions.AddInput<AnimationMixerPlayable, Playable>(this.mMoveMixer, this.mBlendTreeEntries[index1].controller.GetRootPlayable(), 0, 1f);
        stateTransitionPorts.Add(this.mBlendTreeEntries[index1].port);
      }
      if (!LinqExtensions.IsNullOrEmpty<BlendSpaceNode>((IList<BlendSpaceNode>) settings.jumpBlendSpaceNodes))
      {
        int index2 = 1;
        this.mBlendTreeEntries[index2].controller = new BlendTree2dSimpleDirectional(monitor, graph, settings.jumpBlendSpaceNodes);
        this.mBlendTreeEntries[index2].port = PlayableExtensions.AddInput<AnimationMixerPlayable, Playable>(this.mMoveMixer, this.mBlendTreeEntries[index2].controller.GetRootPlayable(), 0, 1f);
        stateTransitionPorts.Add(this.mBlendTreeEntries[index2].port);
      }
      if (!LinqExtensions.IsNullOrEmpty<BlendSpaceNode>((IList<BlendSpaceNode>) settings.fallBlendSpaceNodes))
      {
        int index3 = 2;
        this.mBlendTreeEntries[index3].controller = new BlendTree2dSimpleDirectional(monitor, graph, settings.fallBlendSpaceNodes);
        this.mBlendTreeEntries[index3].port = PlayableExtensions.AddInput<AnimationMixerPlayable, Playable>(this.mMoveMixer, this.mBlendTreeEntries[index3].controller.GetRootPlayable(), 0, 1f);
        stateTransitionPorts.Add(this.mBlendTreeEntries[index3].port);
      }
      if (!LinqExtensions.IsNullOrEmpty<BlendSpaceNode>((IList<BlendSpaceNode>) settings.AimBlendSpaceNodes))
      {
        int index4 = 3;
        this.mBlendTreeEntries[index4].controller = new BlendTree2dSimpleDirectional(monitor, graph, settings.AimBlendSpaceNodes);
        this.mBlendTreeEntries[index4].port = PlayableExtensions.AddInput<AnimationMixerPlayable, Playable>(this.mMoveMixer, this.mBlendTreeEntries[index4].controller.GetRootPlayable(), 0, 1f);
        stateTransitionPorts.Add(this.mBlendTreeEntries[index4].port);
        if (!LinqExtensions.IsNullOrEmpty<GunPoint>((IList<GunPoint>) settings.AimGunPointBlendSpaceNodes))
          this.mBlendTreeEntries[index4].controller.SetGunPoint(settings.AimGunPointBlendSpaceNodes);
      }
      if (!LinqExtensions.IsNullOrEmpty<BlendSpaceNode>((IList<BlendSpaceNode>) settings.FlyBlendSpaceNodes))
      {
        int index5 = 4;
        this.mBlendTreeEntries[index5].controller = new BlendTree2dSimpleDirectional(monitor, graph, settings.FlyBlendSpaceNodes);
        this.mBlendTreeEntries[index5].port = PlayableExtensions.AddInput<AnimationMixerPlayable, Playable>(this.mMoveMixer, this.mBlendTreeEntries[index5].controller.GetRootPlayable(), 0, 1f);
        stateTransitionPorts.Add(this.mBlendTreeEntries[index5].port);
        this.mAdditiveStates[index5] = settings.flyAdditive;
      }
      if (!LinqExtensions.IsNullOrEmpty<BlendSpaceNode>((IList<BlendSpaceNode>) settings.FlyAimBlendSpaceNodes))
      {
        int index6 = 5;
        this.mBlendTreeEntries[index6].controller = new BlendTree2dSimpleDirectional(monitor, graph, settings.FlyAimBlendSpaceNodes);
        this.mBlendTreeEntries[index6].port = PlayableExtensions.AddInput<AnimationMixerPlayable, Playable>(this.mMoveMixer, this.mBlendTreeEntries[index6].controller.GetRootPlayable(), 0, 1f);
        stateTransitionPorts.Add(this.mBlendTreeEntries[index6].port);
        this.mAdditiveStates[index6] = settings.flyAimAdditive;
      }
      if (!LinqExtensions.IsNullOrEmpty<BlendSpaceNode>((IList<BlendSpaceNode>) settings.Combat2BlendSpaceNodes))
      {
        int index7 = 6;
        this.mBlendTreeEntries[index7].controller = new BlendTree2dSimpleDirectional(monitor, graph, settings.Combat2BlendSpaceNodes);
        this.mBlendTreeEntries[index7].port = PlayableExtensions.AddInput<AnimationMixerPlayable, Playable>(this.mMoveMixer, this.mBlendTreeEntries[index7].controller.GetRootPlayable(), 0, 1f);
        stateTransitionPorts.Add(this.mBlendTreeEntries[index7].port);
        this.mAdditiveStates[index7] = settings.combat2Additive;
      }
      if (!LinqExtensions.IsNullOrEmpty<BlendSpaceNode>((IList<BlendSpaceNode>) settings.Focus_AimBlendSpaceNodes))
      {
        int index8 = 7;
        this.mBlendTreeEntries[index8].controller = new BlendTree2dSimpleDirectional(monitor, graph, settings.Focus_AimBlendSpaceNodes);
        this.mBlendTreeEntries[index8].port = PlayableExtensions.AddInput<AnimationMixerPlayable, Playable>(this.mMoveMixer, this.mBlendTreeEntries[index8].controller.GetRootPlayable(), 0, 1f);
        stateTransitionPorts.Add(this.mBlendTreeEntries[index8].port);
      }
      if (!LinqExtensions.IsNullOrEmpty<BlendSpaceNode>((IList<BlendSpaceNode>) settings.Focus_JumpBlendSpaceNodes))
      {
        int index9 = 8;
        this.mBlendTreeEntries[index9].controller = new BlendTree2dSimpleDirectional(monitor, graph, settings.Focus_JumpBlendSpaceNodes);
        this.mBlendTreeEntries[index9].port = PlayableExtensions.AddInput<AnimationMixerPlayable, Playable>(this.mMoveMixer, this.mBlendTreeEntries[index9].controller.GetRootPlayable(), 0, 1f);
        stateTransitionPorts.Add(this.mBlendTreeEntries[index9].port);
      }
      if (!LinqExtensions.IsNullOrEmpty<BlendSpaceNode>((IList<BlendSpaceNode>) settings.Focus_FallBlendSpaceNodes))
      {
        int index10 = 9;
        this.mBlendTreeEntries[index10].controller = new BlendTree2dSimpleDirectional(monitor, graph, settings.Focus_FallBlendSpaceNodes);
        this.mBlendTreeEntries[index10].port = PlayableExtensions.AddInput<AnimationMixerPlayable, Playable>(this.mMoveMixer, this.mBlendTreeEntries[index10].controller.GetRootPlayable(), 0, 1f);
        stateTransitionPorts.Add(this.mBlendTreeEntries[index10].port);
      }
      if (!LinqExtensions.IsNullOrEmpty<BlendSpaceNode>((IList<BlendSpaceNode>) settings.doubleJumpBlendSpaceNodes))
      {
        int index11 = 10;
        this.mBlendTreeEntries[index11].controller = new BlendTree2dSimpleDirectional(monitor, graph, settings.doubleJumpBlendSpaceNodes);
        this.mBlendTreeEntries[index11].port = PlayableExtensions.AddInput<AnimationMixerPlayable, Playable>(this.mMoveMixer, this.mBlendTreeEntries[index11].controller.GetRootPlayable(), 0, 1f);
        stateTransitionPorts.Add(this.mBlendTreeEntries[index11].port);
      }
      if (LinqExtensions.IsNullOrEmpty<BlendSpaceNode>((IList<BlendSpaceNode>) settings.Focus_DoubleJumpBlendSpaceNodes))
        return;
      int index12 = 11;
      this.mBlendTreeEntries[index12].controller = new BlendTree2dSimpleDirectional(monitor, graph, settings.Focus_DoubleJumpBlendSpaceNodes);
      this.mBlendTreeEntries[index12].port = PlayableExtensions.AddInput<AnimationMixerPlayable, Playable>(this.mMoveMixer, this.mBlendTreeEntries[index12].controller.GetRootPlayable(), 0, 1f);
      stateTransitionPorts.Add(this.mBlendTreeEntries[index12].port);
    }

    private void InitSkill(AnimatorMonitor monitor)
    {
      SkillVisualDefinition[] skillVisuals = this.GetSkillVisuals();
      if (skillVisuals == null)
        Debug.LogError((object) (monitor.gameObject.name + " 技能动画配置缺失"));
      this.mSkillAnimationHandler = monitor.GetSharedSkillAnimationHandle(monitor, this.mCombatMixer, skillVisuals);
    }

    private float GetTransDuration(
      AnimGraph_Move8Dir.Move8DirType lastState,
      AnimGraph_Move8Dir.Move8DirType curState)
    {
      return this.m8DirTransDict == null || !this.m8DirTransDict.ContainsKey(lastState) || !this.m8DirTransDict[lastState].ContainsKey(curState) ? this.default8DirTDuration : this.m8DirTransDict[lastState][curState];
    }

    private void Update8Dir(float deltaTime)
    {
      if (this.useOld)
        this.Update8DirOld(deltaTime, this.useOld != this.lastUseOld);
      else
        this.Update8DirYaw(deltaTime);
      this.lastUseOld = this.useOld;
    }

    private void Update8DirOld(float deltaTime, bool forceSnap = false)
    {
      Vector2 vector2 = new Vector2(this.m_Monitor.HorizontalMovement, this.m_Monitor.ForwardMovement);
      float angle = Vector2.SignedAngle(vector2, new Vector2(1f, 0.0f));
      if ((double) angle <= 0.0)
        angle += 360f;
      Vector2 v = this.IgnoreSmallAngle(vector2, angle);
      float num1 = Mathf.Lerp(0.02f, 0.2f, Mathf.Clamp01((this.currentPosition - v).magnitude / 2f));
      Vector2 target = v.Rotate(this.m_Monitor.ExtraRootOffsetAngle);
      this.curIncombat = this.m_Monitor.HasFlag(AnimatorMonitor.AnimatorState.InCombat);
      if (this.m_Monitor.HasFlag(AnimatorMonitor.AnimatorState.IsHit) && this.curIncombat)
        this.currentState = AnimGraph_Move8Dir.Move8DirType.Aim;
      else if (this.m_Monitor.HasFlag(AnimatorMonitor.AnimatorState.InFly))
        this.InFly();
      else if (this.m_Monitor.HasFlag(AnimatorMonitor.AnimatorState.InJump) && this.curIncombat)
        this.InJump();
      else if (this.m_Monitor.HasFlag(AnimatorMonitor.AnimatorState.InFall) && this.curIncombat)
        this.InFall();
      else if (this.m_Monitor.HasFlag(AnimatorMonitor.AnimatorState.InAim))
        this.InAim();
      else
        this.currentState = !this.m_Monitor.HasFlag(AnimatorMonitor.AnimatorState.InCombat) ? (!this.m_Monitor.HasFlag(AnimatorMonitor.AnimatorState.Combat2) ? AnimGraph_Move8Dir.Move8DirType.NoAim : AnimGraph_Move8Dir.Move8DirType.Combat2) : AnimGraph_Move8Dir.Move8DirType.NoAim;
      if (this.currentState != this.lastState)
      {
        this.InterTransDur = this.GetTransDuration(this.lastState, this.currentState);
        if (this.mBlendTreeEntries[(int) this.currentState].controller != null)
          this.mBlendTreeEntries[(int) this.currentState].controller.SetTime(0.0f);
      }
      float num2;
      this.radio = this.radioDic == null || !this.radioDic.TryGetValue(this.currentState, out num2) ? this.normalRadio : num2;
      this.currentPosition = this.lastIncombat != this.curIncombat | forceSnap ? target : Vector2.SmoothDamp(this.currentPosition, target, ref this.currentBlendVel, this.radio * num1);
      this.lastIncombat = this.curIncombat;
      if (this.mBlendTreeEntries[(int) this.currentState].controller != null)
      {
        this.mBlendTreeEntries[(int) this.currentState].controller.footIk = true;
        double num3 = (double) this.mBlendTreeEntries[(int) this.currentState].controller.SetBlendPosition(this.currentPosition);
      }
      this.mStateTransition.Update(this.mBlendTreeEntries[(int) this.currentState].port, (double) this.InterTransDur > 0.0 ? 1f / this.InterTransDur : 1f / deltaTime, deltaTime);
    }

    private void InFly()
    {
      if (this.m_Monitor.HasFlag(AnimatorMonitor.AnimatorState.InAim))
      {
        this.currentState = AnimGraph_Move8Dir.Move8DirType.FlyAim;
        if (this.mBlendTreeEntries[5].controller != null)
          return;
        this.currentState = AnimGraph_Move8Dir.Move8DirType.Fly;
      }
      else
        this.currentState = AnimGraph_Move8Dir.Move8DirType.Fly;
    }

    private void Update8DirYaw(float deltaTime)
    {
      this.curIncombat = this.m_Monitor.HasFlag(AnimatorMonitor.AnimatorState.InCombat);
      if (this.m_Monitor.HasFlag(AnimatorMonitor.AnimatorState.IsHit) && this.curIncombat)
        this.currentState = AnimGraph_Move8Dir.Move8DirType.Aim;
      else if (this.m_Monitor.HasFlag(AnimatorMonitor.AnimatorState.Combat2))
        this.Combat2();
      else if (this.m_Monitor.HasFlag(AnimatorMonitor.AnimatorState.InFly))
        this.InFly();
      else if (this.m_Monitor.HasFlag(AnimatorMonitor.AnimatorState.InJump) && this.curIncombat)
        this.InJump();
      else if (this.m_Monitor.HasFlag(AnimatorMonitor.AnimatorState.InFall))
      {
        if (!this.m_Monitor.HasStatus(BlockModify.LockFly))
          this.InFall();
      }
      else if (this.m_Monitor.HasFlag(AnimatorMonitor.AnimatorState.InAim))
        this.InAim();
      else
        this.currentState = !this.m_Monitor.HasFlag(AnimatorMonitor.AnimatorState.InCombat) ? AnimGraph_Move8Dir.Move8DirType.NoAim : AnimGraph_Move8Dir.Move8DirType.Aim;
      if (this.currentState != this.lastState)
      {
        this.InterTransDur = this.GetTransDuration(this.lastState, this.currentState);
        if (this.mBlendTreeEntries[(int) this.currentState].controller != null)
          this.mBlendTreeEntries[(int) this.currentState].controller.SetTime(0.0f);
      }
      float num1;
      this.radio = this.radioDic == null || !this.radioDic.TryGetValue(this.currentState, out num1) ? this.normalRadio : num1;
      float num2 = (float) (-(double) this.m_Monitor.AnimYaw + 90.0);
      if ((UnityEngine.Object) this.m_CharacterLocomotion != (UnityEngine.Object) null && this.m_CharacterLocomotion.LookSource != null)
        num2 = (float) (-(double) MathUtility.InverseTransformQuaternion(this.m_CharacterLocomotion.LookSource.Transform.rotation.normalized, this.m_Monitor.gameObject.transform.rotation).eulerAngles.y + 90.0);
      this.curYaw = num2;
      this.curYaw %= 360f;
      float num3 = MathUtility.ClampInnerAngle(this.curYaw);
      float num4 = 10f;
      if ((double) num3 <= (double) num4 - 90.0 && (double) num3 >= -90.0 - (double) num4)
      {
        if (this.m_Monitor.CurrentFaceDirection == AnimatorMonitor.FaceDirection.Left)
          num3 = -90f - num4;
        if (this.m_Monitor.CurrentFaceDirection == AnimatorMonitor.FaceDirection.Right)
          num3 = num4 - 90f;
      }
      float f = num3 * ((float) Math.PI / 180f);
      float x;
      float y;
      if ((double) num3 >= -45.0 && (double) num3 < 45.0)
      {
        x = 1f;
        float num5 = x / Mathf.Cos(f);
        y = Mathf.Sin(f) * num5;
      }
      else if ((double) num3 >= 135.0 || (double) num3 < -135.0)
      {
        x = -1f;
        float num6 = x / Mathf.Cos(f);
        y = Mathf.Sin(f) * num6;
      }
      else if ((double) num3 >= 45.0 && (double) num3 < 135.0)
      {
        y = 1f;
        float num7 = y / Mathf.Sin(f);
        x = Mathf.Cos(f) * num7;
      }
      else
      {
        y = -1f;
        x = (double) num3 <= -100.0 || (double) num3 >= -80.0 ? ((double) num3 < -90.0 ? -1f : 1f) : (this.m_Monitor.CurrentFaceDirection != AnimatorMonitor.FaceDirection.Left ? 1f : -1f);
      }
      Vector2 vector2_1 = new Vector2(x, y);
      this.lastIncombat = this.curIncombat;
      this.curMagnitude = Mathf.Lerp(this.curMagnitude, this.m_Monitor.AnimYawMagnitude, Time.timeScale * 0.15f);
      Vector2 vector2_2 = vector2_1 * this.curMagnitude;
      if ((UnityEngine.Object) this.m_Monitor != (UnityEngine.Object) null)
        this.m_Monitor.SetAimPose(vector2_2);
      this.currentPosition = vector2_2;
      if (this.mBlendTreeEntries[(int) this.currentState].controller != null)
      {
        this.mBlendTreeEntries[(int) this.currentState].controller.footIk = true;
        double num8 = (double) this.mBlendTreeEntries[(int) this.currentState].controller.SetBlendPosition(vector2_2);
      }
      this.mStateTransition.Update(this.mBlendTreeEntries[(int) this.currentState].port, (double) this.InterTransDur > 0.0 ? 1f / this.InterTransDur : 1f / deltaTime, deltaTime);
    }

    private void Combat2()
    {
      if (this.mBlendTreeEntries[6].controller == null)
        return;
      this.currentState = AnimGraph_Move8Dir.Move8DirType.Combat2;
    }

    private void InAim()
    {
      if (this.mBlendTreeEntries[7].controller != null && this.m_Monitor.HasFlag(AnimatorMonitor.AnimatorState.IsFocus))
        this.currentState = AnimGraph_Move8Dir.Move8DirType.FocusAim;
      else
        this.currentState = AnimGraph_Move8Dir.Move8DirType.Aim;
    }

    private void InFall()
    {
      if (this.mBlendTreeEntries[9].controller != null && this.m_Monitor.HasFlag(AnimatorMonitor.AnimatorState.IsFocus))
      {
        if (this.currentState == AnimGraph_Move8Dir.Move8DirType.FocusFall && this.mBlendTreeEntries[(int) this.currentState].controller != null && this.mBlendTreeEntries[(int) this.currentState].controller.Completed(0) && this.m_Monitor.OnGround())
          this.m_Monitor.SetFall(false);
        this.currentState = AnimGraph_Move8Dir.Move8DirType.FocusFall;
      }
      else
      {
        if (this.currentState == AnimGraph_Move8Dir.Move8DirType.Fall && this.mBlendTreeEntries[(int) this.currentState].controller != null && this.mBlendTreeEntries[(int) this.currentState].controller.Completed(this.mBlendTreeEntries[(int) this.currentState].port) && this.m_Monitor.OnGround())
          this.m_Monitor.SetFall(false);
        this.currentState = AnimGraph_Move8Dir.Move8DirType.Fall;
      }
    }

    private void InJump()
    {
      int index1 = 10;
      bool flag = this.mBlendTreeEntries[index1].controller != null;
      if (this.mBlendTreeEntries[8].controller != null & this.m_Monitor.HasFlag(AnimatorMonitor.AnimatorState.IsFocus))
      {
        if (flag && this.m_Monitor.DoubleJump)
        {
          int index2 = 11;
          if (this.m_Monitor.resetJump)
          {
            this.mBlendTreeEntries[index2].controller.SetTime(0.0f);
            this.m_Monitor.resetJump = false;
          }
          else
          {
            if (this.mBlendTreeEntries[index2].controller.Completed(0))
            {
              this.m_Monitor.SetJump(false);
              if (!this.m_Monitor.OnGround())
                this.m_Monitor.SetFall(true);
            }
            this.currentState = AnimGraph_Move8Dir.Move8DirType.FocusDoubleJump;
          }
        }
        else
        {
          if (this.currentState == AnimGraph_Move8Dir.Move8DirType.FocusJump && this.mBlendTreeEntries[(int) this.currentState].controller != null)
          {
            if (this.m_Monitor.resetJump)
            {
              this.mBlendTreeEntries[(int) this.currentState].controller.SetTime(0.0f);
              this.m_Monitor.resetJump = false;
            }
            if (this.mBlendTreeEntries[(int) this.currentState].controller.Completed(0))
            {
              this.m_Monitor.SetJump(false);
              if (!this.m_Monitor.OnGround())
                this.m_Monitor.SetFall(true);
            }
          }
          this.currentState = AnimGraph_Move8Dir.Move8DirType.FocusJump;
        }
      }
      else
      {
        switch (this.currentState)
        {
          case AnimGraph_Move8Dir.Move8DirType.Jump:
          case AnimGraph_Move8Dir.Move8DirType.DoubleJump:
            if (this.mBlendTreeEntries[(int) this.currentState].controller != null)
            {
              if (flag && this.m_Monitor.DoubleJump)
              {
                if (this.m_Monitor.resetJump)
                {
                  this.mBlendTreeEntries[index1].controller.SetTime(0.0f);
                  this.m_Monitor.resetJump = false;
                  return;
                }
                if (this.mBlendTreeEntries[index1].controller.Completed(0))
                {
                  this.m_Monitor.SetJump(false);
                  if (!this.m_Monitor.OnGround())
                    this.m_Monitor.SetFall(true);
                }
                this.currentState = AnimGraph_Move8Dir.Move8DirType.DoubleJump;
                return;
              }
              if (this.m_Monitor.resetJump)
              {
                this.mBlendTreeEntries[(int) this.currentState].controller.SetTime(0.0f);
                this.m_Monitor.resetJump = false;
                return;
              }
              if (this.mBlendTreeEntries[(int) this.currentState].controller.Completed(this.mBlendTreeEntries[(int) this.currentState].port))
              {
                this.m_Monitor.SetJump(false);
                if (!this.m_Monitor.OnGround())
                {
                  this.m_Monitor.SetFall(true);
                  break;
                }
                break;
              }
              break;
            }
            break;
        }
        this.currentState = AnimGraph_Move8Dir.Move8DirType.Jump;
      }
    }

    private Vector2 IgnoreSmallAngle(Vector2 position, float angle)
    {
      if (0.0 < (double) angle && (double) angle < (double) this.overThreshold)
        position = new Vector2(1f, 0.0f);
      else if ((double) this.overThreshold < (double) angle && (double) angle < 45.0)
        position = new Vector2(1f, -1f);
      else if (180.0 > (double) angle && (double) angle > 180.0 - (double) this.overThreshold)
        position = new Vector2(-1f, 0.0f);
      else if (180.0 - (double) this.overThreshold > (double) angle && (double) angle > 135.0)
        position = new Vector2(-1f, -1f);
      if (this.RootCrctPosToggleArray != null)
      {
        for (int index = 0; index < this.RootCrctPosToggleArray.Length; ++index)
        {
          RootCrctPosToggle rootCrctPosToggle = this.RootCrctPosToggleArray[index];
          if (rootCrctPosToggle.Enable)
          {
            float endRtCrctAngle = rootCrctPosToggle.endRtCrctAngle;
            float midRtCrctAngle = rootCrctPosToggle.midRtCrctAngle;
            float startRtCrctAngle = rootCrctPosToggle.startRtCrctAngle;
            Vector2 endRootCrctPos = rootCrctPosToggle.endRootCrctPos;
            Vector2 stRootCrctPos = rootCrctPosToggle.stRootCrctPos;
            if ((double) angle < (double) endRtCrctAngle && (double) angle > (double) midRtCrctAngle)
            {
              position = endRootCrctPos;
              this.m_Monitor.RootOffsetAngle = angle - endRtCrctAngle;
            }
            else if ((double) angle < (double) midRtCrctAngle && (double) angle > (double) startRtCrctAngle)
            {
              position = stRootCrctPos;
              this.m_Monitor.RootOffsetAngle = angle - startRtCrctAngle;
            }
            else
              this.m_Monitor.RootOffsetAngle = 0.0f;
          }
        }
      }
      return position;
    }

    private void UpdateSkill()
    {
      this.mSkillAnimationHandler.SetSkillLayerAdditive(0);
      if (this.mAdditiveStates[(int) this.currentState] != 0)
        this.mSkillAnimationHandler.SetSkillLayerAdditive(this.mAdditiveStates[(int) this.currentState]);
      this.mSkillAnimationHandler?.UpdateSkill();
    }
  }
}

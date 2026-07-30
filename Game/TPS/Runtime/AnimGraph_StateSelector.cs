// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.AnimGraph_StateSelector
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.RunTime.GameEvent;
using UnityEngine.Animations;
using UnityEngine.Playables;

#nullable disable
namespace TPS.RunTime;

public class AnimGraph_StateSelector : AnimGraphState
{
  public CityPoseLayer[] CityPoses;
  public AnimGraph_StateSelector.ControllerDefinition[] controllers;
  public AnimGraph_StateSelector.ControllerDefinition[] FlightDefs;
  public AnimGraph_StateSelector.ControllerDefinition[] RiderDefs;
  public AnimGraph_StateSelector.ControllerDefinition[] State1Controllers;
  public AnimGraph_StateSelector.ControllerDefinition[] State2Controllers;

  public override IAnimGraphInstance CreateInstance(
    IAnimGraphInstance creatorInstance,
    AnimatorMonitor monitor,
    PlayableGraph graph)
  {
    if (!(monitor is PlayerAnimatorMonitor))
      return (IAnimGraphInstance) new AnimGraph_StateSelector.AIInstance(creatorInstance, monitor, graph, this);
    return monitor.m_State == AnimatorMonitor.State.City ? (IAnimGraphInstance) null : (IAnimGraphInstance) new AnimGraph_StateSelector.PlayerInstance(creatorInstance, monitor, graph, this);
  }

  public override string[] GetAnimClipPaths()
  {
    List<string> pathList = new List<string>();
    this.AddPathsFromControllers(this.controllers, pathList);
    this.AddPathsFromControllers(this.State1Controllers, pathList);
    this.AddPathsFromControllers(this.State2Controllers, pathList);
    this.AddPathsFromControllers(this.RiderDefs, pathList);
    this.AddPathsFromControllers(this.FlightDefs, pathList);
    if (this.CityPoses != null)
    {
      foreach (CityPoseLayer cityPose1 in this.CityPoses)
      {
        if (cityPose1 != null)
        {
          foreach (ICityPose cityPose2 in cityPose1.CityPoses)
          {
            if (cityPose2.template != null)
              pathList.AddRange((IEnumerable<string>) cityPose2.template.GetAnimClipPaths());
          }
        }
      }
    }
    return pathList.ToArray();
  }

  private void AddPathsFromControllers(
    AnimGraph_StateSelector.ControllerDefinition[] controllerDefs,
    List<string> pathList)
  {
    if (controllerDefs == null)
      return;
    foreach (AnimGraph_StateSelector.ControllerDefinition controllerDef in controllerDefs)
    {
      if (controllerDef?.template != null)
        pathList.AddRange((IEnumerable<string>) controllerDef.template.GetAnimClipPaths());
    }
  }

  public enum CharacterAnimationState
  {
    Idle = 0,
    Run = 10, // 0x0000000A
    Run2 = 11, // 0x0000000B
    Brake = 15, // 0x0000000F
    MoveBrake = 16, // 0x00000010
    Jump = 20, // 0x00000014
    DoubleJump = 21, // 0x00000015
    Fall = 30, // 0x0000001E
    FallLand = 31, // 0x0000001F
    FocusLand = 32, // 0x00000020
    FlyUp = 35, // 0x00000023
    FlyDown = 36, // 0x00000024
    Dead = 40, // 0x00000028
    Dead2 = 41, // 0x00000029
    Dead3 = 42, // 0x0000002A
    Combat = 50, // 0x00000032
    HitRecover = 70, // 0x00000046
    Spawn = 80, // 0x00000050
    Stun = 90, // 0x0000005A
    Falter = 100, // 0x00000064
    LeftTurn = 110, // 0x0000006E
    RightTurn = 120, // 0x00000078
    Interact1 = 200, // 0x000000C8
    Interact2 = 201, // 0x000000C9
    Interact3 = 202, // 0x000000CA
    Interact4 = 203, // 0x000000CB
    Interact5 = 204, // 0x000000CC
    Interact6 = 205, // 0x000000CD
    RunBackwards = 207, // 0x000000CF
    Dash = 208, // 0x000000D0
    DashBrake = 209, // 0x000000D1
    LeftRunBackwards = 210, // 0x000000D2
    MoveStart = 300, // 0x0000012C
    Pose1 = 400, // 0x00000190
    Pose2 = 401, // 0x00000191
    Pose3 = 402, // 0x00000192
    Pose4 = 403, // 0x00000193
    Pose5 = 404, // 0x00000194
    Pose6 = 405, // 0x00000195
    HitFly = 500, // 0x000001F4
    HitFall = 501, // 0x000001F5
    HitCollapse = 502, // 0x000001F6
    HitReset = 503, // 0x000001F7
    Resurgence = 600, // 0x00000258
    ResurgenceEnd = 601, // 0x00000259
    WheelPose1 = 700, // 0x000002BC
    WheelPose2 = 701, // 0x000002BD
    WheelPose3 = 702, // 0x000002BE
    WheelPose4 = 703, // 0x000002BF
    WheelPose5 = 704, // 0x000002C0
    WheelPose6 = 705, // 0x000002C1
    None = 999, // 0x000003E7
  }

  [Serializable]
  public struct TransitionDefinition
  {
    public AnimGraph_StateSelector.CharacterAnimationState sourceState;
    public float transtionTime;
  }

  public class ControllerDefinition
  {
    public AnimGraph_StateSelector.CharacterAnimationState animationState;
    public AnimGraph_StateSelector.TransitionDefinition[] customTransitions;
    public AnimGraphState template;
    public float transitionTime;
    public float FadeOut = 0.08f;

    public void ResetTime(float time)
    {
      this.transitionTime = time;
      this.FadeOut = time;
    }

    public virtual AnimGraph_StateSelector.ControllerDefinition Clone()
    {
      AnimGraph_StateSelector.ControllerDefinition controllerDefinition = (AnimGraph_StateSelector.ControllerDefinition) this.MemberwiseClone();
      if (this.customTransitions != null)
        controllerDefinition.customTransitions = (AnimGraph_StateSelector.TransitionDefinition[]) this.customTransitions.Clone();
      return controllerDefinition;
    }
  }

  public class RunControllerDefinition : AnimGraph_StateSelector.ControllerDefinition
  {
    public bool useCustomRunSpd;
    public float customRunSpdMult = 1f;

    public AnimGraph_StateSelector.RunControllerDefinition Clone()
    {
      return (AnimGraph_StateSelector.RunControllerDefinition) base.Clone();
    }
  }

  protected class PlayerInstance : IAnimGraphInstance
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


    public static AnimGraph_StateSelector.CharacterAnimationState[] array = (AnimGraph_StateSelector.CharacterAnimationState[]) Enum.GetValues(typeof (AnimGraph_StateSelector.CharacterAnimationState));
    protected AnimatorMonitor.LayerState _lastLayerState;
    protected int _lastPort;
    protected Dictionary<AnimGraph_StateSelector.CharacterAnimationState, AnimGraph_StateSelector.PlayerInstance.AnimationControllerEntry> baseDefDic;
    protected float combatFadeIn;
    protected float combatFadeOut;
    protected float rider_CombatTransitionTime;
    protected float flight_CombatTransitionTime;
    protected AnimGraph_StateSelector.CharacterAnimationState curAnim = AnimGraph_StateSelector.CharacterAnimationState.None;
    protected float curCombatMixerWeight;
    protected float curCombatMixerSwitchVelocity;
    protected int currentAbilityIntData;
    protected PoseData currentPoseState;
    protected float curStateMixer;
    protected float curStateixerSwitchVelocity;
    protected Dictionary<AnimGraph_StateSelector.CharacterAnimationState, AnimGraph_StateSelector.PlayerInstance.AnimationControllerEntry> flightDefs;
    protected AnimationLayerMixerPlayable grandMixer;
    protected ListTransition<AnimationMixerPlayable> m_BaseTranstion;
    protected PlayableGraph m_graph;
    protected AnimatorMonitor m_monitor;
    protected AnimGraph_StateSelector m_settings;
    protected Dictionary<AnimatorMonitor.LayerState, AnimGraph_StateSelector.PlayerInstance.StateLayer> m_StateLayerDic;
    protected IAnimGraphInstance mCreator;
    protected int move8DirPort;
    protected int riderMove8DirPort;
    protected int flightMove8DirPort;
    protected AnimationMixerPlayable MoveMixer;
    protected ListTransition<AnimationMixerPlayable> moveTransition;
    protected Dictionary<PoseState, AnimGraph_StateSelector.PlayerInstance.PoseAnimationControllerEntry> poseAnimState;
    protected string PoseCondition;
    protected Dictionary<int, AnimationMixerPlayable> PoseLayer;
    protected AnimGraph_StateSelector.CharacterAnimationState previousAnimationState = AnimGraph_StateSelector.CharacterAnimationState.None;
    protected PoseData previousPoseState;
    protected Dictionary<AnimGraph_StateSelector.CharacterAnimationState, AnimGraph_StateSelector.PlayerInstance.AnimationControllerEntry> riderDefDic;
    protected AnimationMixerPlayable runJumpMixer;
    protected int runJumpPort;

    public PlayerInstance()
    {
    }

    public PlayerInstance(
      IAnimGraphInstance creatorInstance,
      AnimatorMonitor monitor,
      PlayableGraph graph,
      AnimGraph_StateSelector settings)
    {
      this.mCreator = creatorInstance;
      this.m_settings = settings;
      this.m_graph = graph;
      this.m_monitor = monitor;
      this.grandMixer = AnimationLayerMixerPlayable.Create(this.m_graph);
      monitor.mCombatMixer = this.grandMixer;
      this.MoveMixer = AnimationMixerPlayable.Create(this.m_graph, 0, true);
      this.moveTransition = new ListTransition<AnimationMixerPlayable>(this.MoveMixer);
      PlayableExtensions.AddInput<AnimationLayerMixerPlayable, AnimationMixerPlayable>(this.grandMixer, this.MoveMixer, 0, 1f);
      this.runJumpMixer = AnimationMixerPlayable.Create(this.m_graph, 0, true);
      this.runJumpPort = PlayableExtensions.AddInput<AnimationMixerPlayable, AnimationMixerPlayable>(this.MoveMixer, this.runJumpMixer, 0, 1f);
      this.moveTransition.AddPort(this.runJumpPort);
      this._lastLayerState = this.m_monitor.m_LayerState;
      this.AddBaseLayer(creatorInstance);
      this.AddPoseLayer(creatorInstance);
      this.AddStateLayer(creatorInstance);
      this.AddRiderLayer(creatorInstance);
      this.AddFlightLayer(creatorInstance);
      switch (this.m_monitor.m_LayerState)
      {
        case AnimatorMonitor.LayerState.Base:
        case AnimatorMonitor.LayerState.Rider:
        case AnimatorMonitor.LayerState.Flight:
          this._lastPort = this.runJumpPort;
          break;
        case AnimatorMonitor.LayerState.State1:
        case AnimatorMonitor.LayerState.State2:
          AnimGraph_StateSelector.PlayerInstance.StateLayer stateLayer;
          if (!this.m_StateLayerDic.TryGetValue(this.m_monitor.m_LayerState, out stateLayer))
            break;
          this._lastPort = stateLayer.port;
          break;
      }
    }

    public void Resume()
    {
    }

    public SkillVisualDefinition[] GetSkillVisuals() => this.mCreator.GetSkillVisuals();

    public void Shutdown()
    {
      if (this.baseDefDic != null)
      {
        foreach (AnimGraph_StateSelector.PlayerInstance.AnimationControllerEntry animationControllerEntry in this.baseDefDic.Values)
          animationControllerEntry.controller?.Shutdown();
        this.baseDefDic.Clear();
      }
      if (this.riderDefDic != null)
      {
        foreach (AnimGraph_StateSelector.PlayerInstance.AnimationControllerEntry animationControllerEntry in this.riderDefDic.Values)
          animationControllerEntry.controller?.Shutdown();
        this.riderDefDic.Clear();
      }
      if (this.flightDefs != null)
      {
        foreach (AnimGraph_StateSelector.PlayerInstance.AnimationControllerEntry animationControllerEntry in this.flightDefs.Values)
          animationControllerEntry.controller?.Shutdown();
        this.flightDefs.Clear();
      }
      if (this.m_StateLayerDic != null)
      {
        foreach (AnimGraph_StateSelector.PlayerInstance.StateLayer stateLayer in this.m_StateLayerDic.Values)
        {
          foreach (AnimGraph_StateSelector.PlayerInstance.AnimationControllerEntry animationControllerEntry in stateLayer.stateDefDic.Values)
            animationControllerEntry.controller?.Shutdown();
          stateLayer.stateDefDic.Clear();
        }
        this.m_StateLayerDic.Clear();
      }
      if (this.poseAnimState != null)
      {
        foreach (AnimGraph_StateSelector.PlayerInstance.PoseAnimationControllerEntry animationControllerEntry in this.poseAnimState.Values)
          animationControllerEntry.controller?.Shutdown();
        this.poseAnimState.Clear();
      }
      if (PlayableExtensions.IsValid<AnimationLayerMixerPlayable>(this.grandMixer))
        PlayableExtensions.Destroy<AnimationLayerMixerPlayable>(this.grandMixer);
      if (PlayableExtensions.IsValid<AnimationMixerPlayable>(this.MoveMixer))
        PlayableExtensions.Destroy<AnimationMixerPlayable>(this.MoveMixer);
      if (!PlayableExtensions.IsValid<AnimationMixerPlayable>(this.runJumpMixer))
        return;
      PlayableExtensions.Destroy<AnimationMixerPlayable>(this.runJumpMixer);
    }

    public void SetTime(float time)
    {
      PlayableExtensions.SetTime<AnimationLayerMixerPlayable>(this.grandMixer, (double) time);
    }

    public void SetPlayableInput(int portId, Playable playable, int playablePort)
    {
    }

    public void GetPlayableOutput(int index, ref Playable playable, ref int playablePort)
    {
      playable = (Playable) this.grandMixer;
      playablePort = 0;
    }

    public bool Completed()
    {
      LogManager.LogError("未实现!!!!");
      return false;
    }

    public void Pause()
    {
    }

    public void SetSpeed(float speed)
    {
    }

    public virtual void Update(float deltaTime)
    {
      Dictionary<AnimGraph_StateSelector.CharacterAnimationState, AnimGraph_StateSelector.PlayerInstance.AnimationControllerEntry> defDic = (Dictionary<AnimGraph_StateSelector.CharacterAnimationState, AnimGraph_StateSelector.PlayerInstance.AnimationControllerEntry>) null;
      int baseMovePort = 0;
      ListTransition<AnimationMixerPlayable> transition = (ListTransition<AnimationMixerPlayable>) null;
      float damping = this.combatFadeIn;
      AnimatorMonitor.LayerState mLayerState = this.m_monitor.m_LayerState;
      bool flag1 = this.m_monitor.HasFlag(AnimatorMonitor.AnimatorState.InCombat);
      bool flag2 = !LinqExtensions.IsNullOrEmpty<AnimGraph_StateSelector.ControllerDefinition>((IList<AnimGraph_StateSelector.ControllerDefinition>) this.m_settings.RiderDefs) && (this.m_settings.RiderDefs.Length != 1 || this.m_settings.RiderDefs[0] != null);
      bool flag3 = !LinqExtensions.IsNullOrEmpty<AnimGraph_StateSelector.ControllerDefinition>((IList<AnimGraph_StateSelector.ControllerDefinition>) this.m_settings.FlightDefs) && (this.m_settings.FlightDefs.Length != 1 || this.m_settings.FlightDefs[0] != null);
      switch (mLayerState)
      {
        case AnimatorMonitor.LayerState.Base:
          defDic = this.baseDefDic;
          baseMovePort = this.runJumpPort;
          transition = this.m_BaseTranstion;
          damping = this.combatFadeOut;
          if (flag1)
          {
            baseMovePort = this.move8DirPort;
            break;
          }
          break;
        case AnimatorMonitor.LayerState.State1:
        case AnimatorMonitor.LayerState.State2:
          AnimGraph_StateSelector.PlayerInstance.StateLayer stateLayer;
          if (this.m_StateLayerDic.TryGetValue(mLayerState, out stateLayer))
          {
            defDic = stateLayer.stateDefDic;
            baseMovePort = stateLayer.port;
            transition = stateLayer.stateTranstion;
            break;
          }
          break;
        case AnimatorMonitor.LayerState.Rider:
          if (!flag2)
          {
            defDic = this.baseDefDic;
            baseMovePort = this.runJumpPort;
            transition = this.m_BaseTranstion;
            break;
          }
          defDic = this.riderDefDic;
          baseMovePort = this.runJumpPort;
          transition = this.m_BaseTranstion;
          damping = this.rider_CombatTransitionTime;
          if (flag1)
          {
            baseMovePort = this.riderMove8DirPort;
            break;
          }
          break;
        case AnimatorMonitor.LayerState.Flight:
          if (!flag3)
          {
            defDic = this.baseDefDic;
            baseMovePort = this.runJumpPort;
            transition = this.m_BaseTranstion;
            break;
          }
          defDic = this.flightDefs;
          baseMovePort = this.runJumpPort;
          transition = this.m_BaseTranstion;
          damping = this.rider_CombatTransitionTime;
          if (flag1)
          {
            baseMovePort = this.flightMove8DirPort;
            break;
          }
          break;
      }
      if (this.m_monitor.m_LayerState != this._lastLayerState)
      {
        this.curAnim = AnimGraph_StateSelector.CharacterAnimationState.Idle;
        if (this.UpdateStateMixer(baseMovePort, deltaTime))
        {
          this._lastLayerState = this.m_monitor.m_LayerState;
          this._lastPort = baseMovePort;
        }
      }
      else
        this.UpdateGrandMixer(baseMovePort, damping, deltaTime);
      if (this.baseDefDic.Count == 0)
        return;
      this.UpdateBaseState(deltaTime, defDic, transition);
      this.UpdateCombat(deltaTime, defDic);
      this.UpdateStateSpeed(defDic);
      this.UpdateRotateSpeed(defDic);
      this.UpdatePose(deltaTime);
    }

    private void AddRiderLayer(IAnimGraphInstance creatorInstance)
    {
      if (this.m_settings.RiderDefs == null)
        return;
      this.riderDefDic = new Dictionary<AnimGraph_StateSelector.CharacterAnimationState, AnimGraph_StateSelector.PlayerInstance.AnimationControllerEntry>();
      Dictionary<IAnimGraphInstance, Dictionary<AnimGraph_StateSelector.CharacterAnimationState, float>> transitionTimes1 = new Dictionary<IAnimGraphInstance, Dictionary<AnimGraph_StateSelector.CharacterAnimationState, float>>();
      List<int> intList = new List<int>();
      for (int index = 0; index < this.m_settings.RiderDefs.Length; ++index)
      {
        AnimGraph_StateSelector.ControllerDefinition riderDef = this.m_settings.RiderDefs[index];
        if (riderDef?.template != null)
        {
          IAnimGraphInstance instance = riderDef.template.CreateInstance(creatorInstance, this.m_monitor, this.m_graph);
          Playable playable = Playable.Null;
          int playablePort = 0;
          instance.GetPlayableOutput(0, ref playable, ref playablePort);
          int port;
          if (riderDef.animationState == AnimGraph_StateSelector.CharacterAnimationState.Combat)
          {
            port = PlayableExtensions.AddInput<AnimationMixerPlayable, Playable>(this.MoveMixer, playable, 0);
            this.moveTransition.AddPort(port);
            this.riderMove8DirPort = port;
            this.rider_CombatTransitionTime = riderDef.transitionTime;
          }
          else
          {
            port = PlayableExtensions.AddInput<AnimationMixerPlayable, Playable>(this.runJumpMixer, playable, playablePort);
            this.m_BaseTranstion.AddPort(port);
          }
          if (!intList.Contains(port))
            intList.Add(port);
          AnimGraph_StateSelector.PlayerInstance.InitTransitionTime(riderDef, transitionTimes1, instance);
          AnimGraph_StateSelector.CharacterAnimationState animationState = riderDef.animationState;
          if (!this.riderDefDic.ContainsKey(animationState))
          {
            Dictionary<AnimGraph_StateSelector.CharacterAnimationState, float> transitionTimes2;
            transitionTimes1.TryGetValue(instance, out transitionTimes2);
            AnimGraph_StateSelector.PlayerInstance.AnimationControllerEntry animationControllerEntry = AnimGraph_StateSelector.PlayerInstance.CreateAnimationControllerEntry(riderDef, instance, port, transitionTimes2);
            this.riderDefDic.Add(animationState, animationControllerEntry);
          }
        }
      }
    }

    private void AddFlightLayer(IAnimGraphInstance creatorInstance)
    {
      if (this.m_settings.FlightDefs == null)
        return;
      this.flightDefs = new Dictionary<AnimGraph_StateSelector.CharacterAnimationState, AnimGraph_StateSelector.PlayerInstance.AnimationControllerEntry>();
      Dictionary<IAnimGraphInstance, Dictionary<AnimGraph_StateSelector.CharacterAnimationState, float>> transitionTimes1 = new Dictionary<IAnimGraphInstance, Dictionary<AnimGraph_StateSelector.CharacterAnimationState, float>>();
      List<int> intList = new List<int>();
      for (int index = 0; index < this.m_settings.FlightDefs.Length; ++index)
      {
        AnimGraph_StateSelector.ControllerDefinition flightDef = this.m_settings.FlightDefs[index];
        if (flightDef?.template != null)
        {
          IAnimGraphInstance instance = flightDef.template.CreateInstance(creatorInstance, this.m_monitor, this.m_graph);
          Playable playable = Playable.Null;
          int playablePort = 0;
          instance.GetPlayableOutput(0, ref playable, ref playablePort);
          int port;
          if (flightDef.animationState == AnimGraph_StateSelector.CharacterAnimationState.Combat)
          {
            port = PlayableExtensions.AddInput<AnimationMixerPlayable, Playable>(this.MoveMixer, playable, 0);
            this.moveTransition.AddPort(port);
            this.flightMove8DirPort = port;
            this.flight_CombatTransitionTime = flightDef.transitionTime;
          }
          else
          {
            port = PlayableExtensions.AddInput<AnimationMixerPlayable, Playable>(this.runJumpMixer, playable, playablePort);
            this.m_BaseTranstion.AddPort(port);
          }
          if (!intList.Contains(port))
            intList.Add(port);
          AnimGraph_StateSelector.PlayerInstance.InitTransitionTime(flightDef, transitionTimes1, instance);
          AnimGraph_StateSelector.CharacterAnimationState animationState = flightDef.animationState;
          if (!this.flightDefs.ContainsKey(animationState))
          {
            Dictionary<AnimGraph_StateSelector.CharacterAnimationState, float> transitionTimes2;
            transitionTimes1.TryGetValue(instance, out transitionTimes2);
            AnimGraph_StateSelector.PlayerInstance.AnimationControllerEntry animationControllerEntry = AnimGraph_StateSelector.PlayerInstance.CreateAnimationControllerEntry(flightDef, instance, port, transitionTimes2);
            this.flightDefs.Add(animationState, animationControllerEntry);
          }
        }
      }
    }

    private void AddBaseLayer(IAnimGraphInstance creatorInstance)
    {
      this.baseDefDic = new Dictionary<AnimGraph_StateSelector.CharacterAnimationState, AnimGraph_StateSelector.PlayerInstance.AnimationControllerEntry>();
      Dictionary<IAnimGraphInstance, Dictionary<AnimGraph_StateSelector.CharacterAnimationState, float>> transitionTimes1 = new Dictionary<IAnimGraphInstance, Dictionary<AnimGraph_StateSelector.CharacterAnimationState, float>>();
      List<int> ports = new List<int>();
      for (int index = 0; index < this.m_settings.controllers.Length; ++index)
      {
        AnimGraph_StateSelector.ControllerDefinition controller = this.m_settings.controllers[index];
        if (controller?.template != null)
        {
          IAnimGraphInstance instance = controller.template.CreateInstance(creatorInstance, this.m_monitor, this.m_graph);
          Playable playable = Playable.Null;
          int playablePort = 0;
          instance.GetPlayableOutput(0, ref playable, ref playablePort);
          int port;
          if (controller.animationState == AnimGraph_StateSelector.CharacterAnimationState.Combat)
          {
            port = PlayableExtensions.AddInput<AnimationMixerPlayable, Playable>(this.MoveMixer, playable, 0);
            this.moveTransition.AddPort(port);
            this.move8DirPort = port;
            this.combatFadeIn = controller.transitionTime;
            this.combatFadeOut = controller.FadeOut;
          }
          else
            port = controller.animationState != AnimGraph_StateSelector.CharacterAnimationState.Idle ? PlayableExtensions.AddInput<AnimationMixerPlayable, Playable>(this.runJumpMixer, playable, playablePort) : PlayableExtensions.AddInput<AnimationMixerPlayable, Playable>(this.runJumpMixer, playable, playablePort, 1f);
          if (!ports.Contains(port))
            ports.Add(port);
          AnimGraph_StateSelector.PlayerInstance.InitTransitionTime(controller, transitionTimes1, instance);
          AnimGraph_StateSelector.CharacterAnimationState animationState = controller.animationState;
          if (!this.baseDefDic.ContainsKey(animationState))
          {
            Dictionary<AnimGraph_StateSelector.CharacterAnimationState, float> transitionTimes2;
            transitionTimes1.TryGetValue(instance, out transitionTimes2);
            AnimGraph_StateSelector.PlayerInstance.AnimationControllerEntry animationControllerEntry = AnimGraph_StateSelector.PlayerInstance.CreateAnimationControllerEntry(controller, instance, port, transitionTimes2);
            this.baseDefDic.Add(animationState, animationControllerEntry);
          }
        }
      }
      this.m_BaseTranstion = new ListTransition<AnimationMixerPlayable>(this.runJumpMixer, ports);
    }

    protected static void InitTransitionTime(
      AnimGraph_StateSelector.ControllerDefinition controllerDef,
      Dictionary<IAnimGraphInstance, Dictionary<AnimGraph_StateSelector.CharacterAnimationState, float>> transitionTimes,
      IAnimGraphInstance controller)
    {
      if (controllerDef.customTransitions == null || controllerDef.customTransitions.Length == 0)
        return;
      Dictionary<AnimGraph_StateSelector.CharacterAnimationState, float> dictionary = new Dictionary<AnimGraph_StateSelector.CharacterAnimationState, float>();
      for (int index = 0; index < controllerDef.customTransitions.Length; ++index)
      {
        AnimGraph_StateSelector.CharacterAnimationState sourceState = controllerDef.customTransitions[index].sourceState;
        float transtionTime = controllerDef.customTransitions[index].transtionTime;
        dictionary[sourceState] = transtionTime;
      }
      transitionTimes.Add(controller, dictionary);
    }

    protected static AnimGraph_StateSelector.PlayerInstance.AnimationControllerEntry CreateAnimationControllerEntry(
      AnimGraph_StateSelector.ControllerDefinition controllerDef,
      IAnimGraphInstance controller,
      int port,
      Dictionary<AnimGraph_StateSelector.CharacterAnimationState, float> transitionTimes)
    {
      AnimGraph_StateSelector.PlayerInstance.AnimationControllerEntry animationControllerEntry = new AnimGraph_StateSelector.PlayerInstance.AnimationControllerEntry()
      {
        controller = controller,
        port = port,
        transitionTimes = transitionTimes,
        transitionTime = controllerDef.transitionTime
      };
      if (controllerDef is AnimGraph_StateSelector.RunControllerDefinition controllerDefinition)
      {
        animationControllerEntry.useCustomRunSpd = controllerDefinition.useCustomRunSpd;
        animationControllerEntry.customRunSpdMult = controllerDefinition.customRunSpdMult;
      }
      return animationControllerEntry;
    }

    protected virtual bool UpdatePose(float deltaTime)
    {
      if (this.poseAnimState == null)
        return false;
      PoseData poseState = this.GetPoseState();
      if (poseState == null)
      {
        foreach (KeyValuePair<PoseState, AnimGraph_StateSelector.PlayerInstance.PoseAnimationControllerEntry> keyValuePair in this.poseAnimState)
        {
          PlayableExtensions.SetInputWeight<AnimationLayerMixerPlayable>(this.grandMixer, keyValuePair.Value.port, 0.0f);
          keyValuePair.Value.controller.Shutdown();
        }
        return false;
      }
      AnimGraph_StateSelector.PlayerInstance.PoseAnimationControllerEntry animationControllerEntry1;
      bool flag = this.poseAnimState.TryGetValue(poseState.PoseState, out animationControllerEntry1);
      if (!flag)
        animationControllerEntry1.controller?.SetSpeed(this.m_monitor.TimeScale);
      if (poseState != this.currentPoseState)
      {
        if (!flag)
          return true;
        this.previousPoseState = this.currentPoseState;
        if (this.previousPoseState == null)
        {
          this.currentPoseState = poseState;
          ((PoseSelect) animationControllerEntry1.controller)?.SetCondition(poseState.PoseCondition);
          animationControllerEntry1.controller?.Enter();
        }
        else
        {
          AnimGraph_StateSelector.PlayerInstance.PoseAnimationControllerEntry animationControllerEntry2;
          IAnimGraphInstance controller1 = this.poseAnimState.TryGetValue(this.previousPoseState.PoseState, out animationControllerEntry2) ? animationControllerEntry2.controller : (IAnimGraphInstance) null;
          IAnimGraphInstance controller2 = animationControllerEntry1.controller;
          this.currentPoseState = poseState;
          IAnimGraphInstance animGraphInstance = controller1;
          if (controller2 != animGraphInstance)
            this.previousPoseState = this.previousPoseState.PoseState == PoseState.None ? this.currentPoseState : this.previousPoseState;
          ((PoseSelect) animationControllerEntry1.controller)?.SetCondition(poseState.PoseCondition);
          animationControllerEntry1.controller?.Enter();
        }
      }
      else if (poseState.PoseCondition != this.PoseCondition)
      {
        ((PoseSelect) animationControllerEntry1.controller)?.SetCondition(poseState.PoseCondition);
        animationControllerEntry1.controller?.Enter();
        this.PoseCondition = poseState.PoseCondition;
      }
      if (this.currentPoseState.PoseState == PoseState.None)
        return false;
      ((PoseSelect) animationControllerEntry1.controller)?.SetCondition(poseState.PoseCondition);
      PlayableExtensions.SetInputWeight<AnimationLayerMixerPlayable>(this.grandMixer, this.poseAnimState[poseState.PoseState].port, 1f);
      foreach (KeyValuePair<PoseState, AnimGraph_StateSelector.PlayerInstance.PoseAnimationControllerEntry> keyValuePair in this.poseAnimState)
        keyValuePair.Value.controller.Update(deltaTime);
      return false;
    }

    protected virtual bool UpdateBaseState(
      float deltaTime,
      Dictionary<AnimGraph_StateSelector.CharacterAnimationState, AnimGraph_StateSelector.PlayerInstance.AnimationControllerEntry> defDic,
      ListTransition<AnimationMixerPlayable> transition)
    {
      if (defDic == null || defDic.Count == 0)
        return false;
      AnimGraph_StateSelector.CharacterAnimationState animState = this.GetAnimState(defDic);
      AnimGraph_StateSelector.PlayerInstance.AnimationControllerEntry animationControllerEntry1;
      bool flag = defDic.TryGetValue(animState, out animationControllerEntry1);
      if (flag)
        animationControllerEntry1.controller?.SetSpeed(this.m_monitor.TimeScale);
      if (animState != this.curAnim)
      {
        if (!flag)
          return true;
        AnimGraph_StateSelector.CharacterAnimationState curAnim = this.curAnim;
        AnimGraph_StateSelector.PlayerInstance.AnimationControllerEntry animationControllerEntry2;
        IAnimGraphInstance controller1 = defDic.TryGetValue(curAnim, out animationControllerEntry2) ? animationControllerEntry2.controller : (IAnimGraphInstance) null;
        IAnimGraphInstance controller2 = animationControllerEntry1.controller;
        controller1?.OnChange();
        this.curAnim = animState;
        IAnimGraphInstance animGraphInstance = controller1;
        if (controller2 != animGraphInstance)
          this.previousAnimationState = this.previousAnimationState == AnimGraph_StateSelector.CharacterAnimationState.None ? this.curAnim : curAnim;
        animationControllerEntry1.controller?.Enter();
      }
      else if (this.m_monitor.AbilityIntData != this.currentAbilityIntData)
      {
        animationControllerEntry1.controller?.Enter();
        this.currentAbilityIntData = this.m_monitor.AbilityIntData;
      }
      AnimGraph_StateSelector.PlayerInstance.AnimationControllerEntry animationControllerEntry3;
      if (!defDic.TryGetValue(this.curAnim, out animationControllerEntry3))
        return false;
      float num1;
      float num2 = animationControllerEntry3.transitionTimes == null ? animationControllerEntry3.transitionTime : (animationControllerEntry3.transitionTimes.TryGetValue(this.previousAnimationState, out num1) ? num1 : animationControllerEntry3.transitionTime);
      float blendVelocity = (double) num2 > 0.0 ? 1f / num2 : 1f / deltaTime;
      transition.Update(defDic[this.curAnim].port, blendVelocity, deltaTime);
      animationControllerEntry1.controller?.Update(deltaTime);
      return false;
    }

    private void UpdateCombat(
      float deltaTime,
      Dictionary<AnimGraph_StateSelector.CharacterAnimationState, AnimGraph_StateSelector.PlayerInstance.AnimationControllerEntry> defDic)
    {
      AnimGraph_StateSelector.PlayerInstance.AnimationControllerEntry animationControllerEntry;
      if (defDic == null || !defDic.TryGetValue(AnimGraph_StateSelector.CharacterAnimationState.Combat, out animationControllerEntry))
        return;
      animationControllerEntry.controller?.SetUseOld(this.m_monitor.GetRotationType() == AnimatorMonitor.MonitorRotationType.Aim);
      animationControllerEntry.controller?.Update(deltaTime);
      animationControllerEntry.controller?.SetSpeed(this.m_monitor.MoveSpdMult);
    }

    protected virtual void UpdateRotateSpeed(
      Dictionary<AnimGraph_StateSelector.CharacterAnimationState, AnimGraph_StateSelector.PlayerInstance.AnimationControllerEntry> defDic)
    {
    }

    protected virtual void UpdateStateSpeed(
      Dictionary<AnimGraph_StateSelector.CharacterAnimationState, AnimGraph_StateSelector.PlayerInstance.AnimationControllerEntry> defDic)
    {
      PlayableExtensions.SetSpeed<AnimationLayerMixerPlayable>(this.grandMixer, (double) this.m_monitor.TimeScale);
      if (defDic.ContainsKey(AnimGraph_StateSelector.CharacterAnimationState.Run))
      {
        float num = (double) this.m_monitor.RunSpdMult > 0.0 ? this.m_monitor.RunSpdMult : 1f;
        AnimGraph_StateSelector.PlayerInstance.AnimationControllerEntry animationControllerEntry;
        if (defDic.TryGetValue(AnimGraph_StateSelector.CharacterAnimationState.Run, out animationControllerEntry) && animationControllerEntry.useCustomRunSpd)
          num = animationControllerEntry.customRunSpdMult;
        defDic[AnimGraph_StateSelector.CharacterAnimationState.Run].controller.SetSpeed(num * this.m_monitor.TimeScale);
      }
      if (!defDic.ContainsKey(AnimGraph_StateSelector.CharacterAnimationState.Run2))
        return;
      float num1 = (double) this.m_monitor.RunSpdMult > 0.0 ? this.m_monitor.RunSpdMult : 1f;
      AnimGraph_StateSelector.PlayerInstance.AnimationControllerEntry animationControllerEntry1;
      if (defDic.TryGetValue(AnimGraph_StateSelector.CharacterAnimationState.Run2, out animationControllerEntry1) && animationControllerEntry1.useCustomRunSpd)
        num1 = animationControllerEntry1.customRunSpdMult;
      defDic[AnimGraph_StateSelector.CharacterAnimationState.Run2].controller.SetSpeed(num1 * this.m_monitor.TimeScale);
    }

    protected virtual bool UpdateStateMixer(int baseMovePort, float deltaTime)
    {
      this.moveTransition.Update(baseMovePort, 0.2f / deltaTime, deltaTime);
      return (double) PlayableExtensions.GetInputWeight<AnimationMixerPlayable>(this.MoveMixer, baseMovePort) >= 0.99000000953674316;
    }

    protected virtual void UpdateGrandMixer(int baseMovePort, float damping, float deltaTime)
    {
      this.moveTransition.Update(baseMovePort, damping / deltaTime, deltaTime);
    }

    protected virtual PoseData GetPoseState()
    {
      this.m_monitor.GetPoseState();
      return this.m_monitor.CurPoseData;
    }

    protected virtual AnimGraph_StateSelector.CharacterAnimationState GetAnimState(
      Dictionary<AnimGraph_StateSelector.CharacterAnimationState, AnimGraph_StateSelector.PlayerInstance.AnimationControllerEntry> defDic)
    {
      if (this.m_monitor.HasFlag(AnimatorMonitor.AnimatorState.InDead))
      {
        AnimGraph_StateSelector.CharacterAnimationState animState = AnimGraph_StateSelector.CharacterAnimationState.Dead;
        if ((this.m_monitor.DeadType & AnimatorMonitor.EDeadType.Falter) != AnimatorMonitor.EDeadType.Normal && defDic.ContainsKey(AnimGraph_StateSelector.CharacterAnimationState.Dead2))
          animState = AnimGraph_StateSelector.CharacterAnimationState.Dead2;
        if ((this.m_monitor.DeadType & AnimatorMonitor.EDeadType.SpecialInAir) != AnimatorMonitor.EDeadType.Normal && defDic.ContainsKey(AnimGraph_StateSelector.CharacterAnimationState.Dead3))
          animState = AnimGraph_StateSelector.CharacterAnimationState.Dead3;
        return animState;
      }
      if (this.m_monitor.HasFlag(AnimatorMonitor.AnimatorState.InSpawning))
        return AnimGraph_StateSelector.CharacterAnimationState.Spawn;
      if (this.m_monitor.HasFlag(AnimatorMonitor.AnimatorState.InStun))
        return AnimGraph_StateSelector.CharacterAnimationState.Stun;
      if (this.m_monitor.HasFlag(AnimatorMonitor.AnimatorState.InLeftTurn))
        return AnimGraph_StateSelector.CharacterAnimationState.LeftTurn;
      if (this.m_monitor.HasFlag(AnimatorMonitor.AnimatorState.InRightTurn))
        return AnimGraph_StateSelector.CharacterAnimationState.RightTurn;
      AnimGraph_StateSelector.PlayerInstance.AnimationControllerEntry animationControllerEntry1;
      if (this.m_monitor.HasFlag(AnimatorMonitor.AnimatorState.InFalter) && defDic.TryGetValue(AnimGraph_StateSelector.CharacterAnimationState.Falter, out animationControllerEntry1))
      {
        if (this.curAnim != AnimGraph_StateSelector.CharacterAnimationState.Falter || !animationControllerEntry1.controller.Completed())
          return AnimGraph_StateSelector.CharacterAnimationState.Falter;
        this.m_monitor.SetOnFalter(false);
      }
      if (this.m_monitor.HasFlag(AnimatorMonitor.AnimatorState.Dash))
      {
        AnimGraph_StateSelector.PlayerInstance.AnimationControllerEntry animationControllerEntry2;
        if (!defDic.TryGetValue(AnimGraph_StateSelector.CharacterAnimationState.Dash, out animationControllerEntry2))
          this.m_monitor.SetDash(false);
        else if (this.curAnim == AnimGraph_StateSelector.CharacterAnimationState.Dash && animationControllerEntry2.controller.Completed())
        {
          this.m_monitor.SetDash(false);
        }
        else
        {
          this.BlockRunBack();
          this.BlockBrake();
          return AnimGraph_StateSelector.CharacterAnimationState.Dash;
        }
      }
      if (this.m_monitor.HasExFlag(AnimatorMonitor.AnimatorStateExtended.FlyUp) && defDic.TryGetValue(AnimGraph_StateSelector.CharacterAnimationState.FlyUp, out AnimGraph_StateSelector.PlayerInstance.AnimationControllerEntry _))
        return AnimGraph_StateSelector.CharacterAnimationState.FlyUp;
      if (this.m_monitor.HasExFlag(AnimatorMonitor.AnimatorStateExtended.FlyDown) && defDic.TryGetValue(AnimGraph_StateSelector.CharacterAnimationState.FlyDown, out AnimGraph_StateSelector.PlayerInstance.AnimationControllerEntry _))
        return AnimGraph_StateSelector.CharacterAnimationState.FlyDown;
      if (this.m_monitor.HasFlag(AnimatorMonitor.AnimatorState.InJump))
      {
        AnimGraph_StateSelector.PlayerInstance.AnimationControllerEntry animationControllerEntry3;
        if (!defDic.TryGetValue(AnimGraph_StateSelector.CharacterAnimationState.Jump, out animationControllerEntry3))
          return AnimGraph_StateSelector.CharacterAnimationState.Idle;
        this.BlockRunBack();
        this.BlockBrake();
        this.BlockDashBrake();
        this.BlockMoveStart();
        if (this.m_monitor.DoubleJump)
        {
          AnimGraph_StateSelector.PlayerInstance.AnimationControllerEntry animationControllerEntry4;
          if (!defDic.TryGetValue(AnimGraph_StateSelector.CharacterAnimationState.DoubleJump, out animationControllerEntry4))
          {
            if (this.curAnim == AnimGraph_StateSelector.CharacterAnimationState.Jump && animationControllerEntry3.controller.Completed())
            {
              this.m_monitor.SetJump(false);
              if (!this.m_monitor.OnGround())
                this.m_monitor.SetFall(true);
            }
            this.m_monitor.SetJump(true, 0);
            animationControllerEntry3.controller.Enter();
            return AnimGraph_StateSelector.CharacterAnimationState.Jump;
          }
          if (this.curAnim == AnimGraph_StateSelector.CharacterAnimationState.DoubleJump && animationControllerEntry4.controller.Completed())
          {
            this.m_monitor.SetJump(false);
            if (!this.m_monitor.OnGround())
              this.m_monitor.SetFall(true);
          }
          return AnimGraph_StateSelector.CharacterAnimationState.DoubleJump;
        }
        if (this.curAnim == AnimGraph_StateSelector.CharacterAnimationState.Jump && animationControllerEntry3.controller.Completed())
        {
          this.m_monitor.SetJump(false);
          if (!this.m_monitor.OnGround())
            this.m_monitor.SetFall(true);
        }
        return AnimGraph_StateSelector.CharacterAnimationState.Jump;
      }
      if (this.m_monitor.HasFlag(AnimatorMonitor.AnimatorState.InFall) && !this.m_monitor.HasStatus(BlockModify.LockFly))
      {
        this.BlockRunBack();
        this.BlockBrake();
        this.BlockDashBrake();
        this.BlockMoveStart();
        return AnimGraph_StateSelector.CharacterAnimationState.Fall;
      }
      if (this.m_monitor.HasFlag(AnimatorMonitor.AnimatorState.RunBackwards))
      {
        AnimGraph_StateSelector.PlayerInstance.AnimationControllerEntry animationControllerEntry5;
        if (!defDic.TryGetValue(AnimGraph_StateSelector.CharacterAnimationState.RunBackwards, out animationControllerEntry5))
        {
          this.m_monitor.SetRunBackward(false, 180f);
        }
        else
        {
          this.m_monitor.SetInMoveStart(false);
          if (this.curAnim != AnimGraph_StateSelector.CharacterAnimationState.RunBackwards || !animationControllerEntry5.controller.Completed())
            return AnimGraph_StateSelector.CharacterAnimationState.RunBackwards;
          this.m_monitor.SetRunBackward(false, 180f);
        }
      }
      if (this.m_monitor.HasFlag(AnimatorMonitor.AnimatorState.LeftRunBackwards))
      {
        AnimGraph_StateSelector.PlayerInstance.AnimationControllerEntry animationControllerEntry6;
        if (!defDic.TryGetValue(AnimGraph_StateSelector.CharacterAnimationState.LeftRunBackwards, out animationControllerEntry6))
        {
          this.m_monitor.SetRunBackward(false, -180f);
        }
        else
        {
          this.m_monitor.SetInMoveStart(false);
          if (this.curAnim != AnimGraph_StateSelector.CharacterAnimationState.LeftRunBackwards || !animationControllerEntry6.controller.Completed())
            return AnimGraph_StateSelector.CharacterAnimationState.LeftRunBackwards;
          this.m_monitor.SetRunBackward(false, -180f);
        }
      }
      if (this.m_monitor.HasFlag(AnimatorMonitor.AnimatorState.InBrake))
      {
        if (this.m_monitor.HasFlag(AnimatorMonitor.AnimatorState.InCombat))
          this.BlockBrake();
        AnimGraph_StateSelector.CharacterAnimationState key = AnimGraph_StateSelector.CharacterAnimationState.Brake;
        if (this.m_monitor.BrakeIndex == 1)
        {
          key = AnimGraph_StateSelector.CharacterAnimationState.MoveBrake;
          if (!defDic.ContainsKey(key))
            key = AnimGraph_StateSelector.CharacterAnimationState.Brake;
        }
        AnimGraph_StateSelector.PlayerInstance.AnimationControllerEntry animationControllerEntry7;
        if (!defDic.TryGetValue(key, out animationControllerEntry7))
          this.BlockBrake();
        else if (this.curAnim == key && animationControllerEntry7.controller.Completed())
        {
          this.m_monitor.SetInBrake(false);
        }
        else
        {
          this.BlockDashBrake();
          this.BlockMoveStart();
          return key;
        }
      }
      if (this.m_monitor.HasFlag(AnimatorMonitor.AnimatorState.DashBrake))
      {
        if (this.m_monitor.HasFlag(AnimatorMonitor.AnimatorState.InCombat))
          this.BlockDashBrake();
        AnimGraph_StateSelector.PlayerInstance.AnimationControllerEntry animationControllerEntry8;
        if (!defDic.TryGetValue(AnimGraph_StateSelector.CharacterAnimationState.DashBrake, out animationControllerEntry8))
          this.BlockDashBrake();
        else if (this.curAnim == AnimGraph_StateSelector.CharacterAnimationState.DashBrake && animationControllerEntry8.controller.Completed())
        {
          this.m_monitor.SetDashBrake(false);
        }
        else
        {
          this.BlockBrake();
          this.BlockMoveStart();
          return AnimGraph_StateSelector.CharacterAnimationState.DashBrake;
        }
      }
      if (this.m_monitor.HasFlag(AnimatorMonitor.AnimatorState.Interact))
      {
        switch (this.m_monitor.AbilityInteractData)
        {
          case 1:
            return AnimGraph_StateSelector.CharacterAnimationState.Interact1;
          case 2:
            return AnimGraph_StateSelector.CharacterAnimationState.Interact2;
          case 3:
            return AnimGraph_StateSelector.CharacterAnimationState.Interact3;
          case 4:
            return AnimGraph_StateSelector.CharacterAnimationState.Interact4;
          case 5:
            return AnimGraph_StateSelector.CharacterAnimationState.Interact5;
          case 6:
            return AnimGraph_StateSelector.CharacterAnimationState.Interact6;
        }
      }
      AnimGraph_StateSelector.CharacterAnimationState moveState;
      if (!this.GetMoveState(out moveState))
        return AnimGraph_StateSelector.CharacterAnimationState.Idle;
      this.BlockBrake();
      this.BlockDashBrake();
      return moveState;
    }

    private bool GetMoveState(
      out AnimGraph_StateSelector.CharacterAnimationState moveState)
    {
      moveState = AnimGraph_StateSelector.CharacterAnimationState.Run;
      if (this.m_monitor.HasFlag(AnimatorMonitor.AnimatorState.InMoveStart))
      {
        if (this.curAnim == AnimGraph_StateSelector.CharacterAnimationState.Dash)
        {
          this.m_monitor.SetInMoveStart(false);
          return true;
        }
        AnimGraph_StateSelector.PlayerInstance.AnimationControllerEntry animationControllerEntry;
        if (this.baseDefDic.TryGetValue(AnimGraph_StateSelector.CharacterAnimationState.MoveStart, out animationControllerEntry))
        {
          if (this.curAnim != AnimGraph_StateSelector.CharacterAnimationState.MoveStart)
            animationControllerEntry.controller.SetTime(0.0f);
          if (animationControllerEntry.controller.Completed())
            this.m_monitor.SetInMoveStart(false);
          else
            moveState = AnimGraph_StateSelector.CharacterAnimationState.MoveStart;
        }
        else
          this.m_monitor.SetInMoveStart(false);
        return true;
      }
      if (!this.m_monitor.HasFlag(AnimatorMonitor.AnimatorState.InRunning) && !this.m_monitor.HasFlag(AnimatorMonitor.AnimatorState.InMoving))
        return false;
      moveState = this.m_monitor.MoveIndex == 0 ? AnimGraph_StateSelector.CharacterAnimationState.Run : AnimGraph_StateSelector.CharacterAnimationState.Run2;
      return true;
    }

    protected void BlockRunBack()
    {
      this.m_monitor.SetRunBackward(false, 180f);
      this.m_monitor.SetRunBackward(false, -180f);
    }

    protected void BlockBrake() => this.m_monitor.SetInBrake(false);

    protected void BlockDashBrake() => this.m_monitor.SetDashBrake(false);

    protected void BlockMoveStart() => this.m_monitor.SetInMoveStart(false);

    protected void AddPoseLayer(IAnimGraphInstance creatorInstance)
    {
      if (this.m_settings.CityPoses == null)
        return;
      List<int> intList = new List<int>();
      Dictionary<int, Dictionary<PoseState, float>> transitionTimes = new Dictionary<int, Dictionary<PoseState, float>>();
      this.poseAnimState = new Dictionary<PoseState, AnimGraph_StateSelector.PlayerInstance.PoseAnimationControllerEntry>();
      this.PoseLayer = new Dictionary<int, AnimationMixerPlayable>();
      foreach (CityPoseLayer cityPose1 in this.m_settings.CityPoses)
      {
        AnimationMixerPlayable animationMixerPlayable = AnimationMixerPlayable.Create(this.m_graph);
        int num = PlayableExtensions.AddInput<AnimationLayerMixerPlayable, AnimationMixerPlayable>(this.grandMixer, animationMixerPlayable, 0);
        this.PoseLayer[num] = animationMixerPlayable;
        if (!intList.Contains(num))
          intList.Add(num);
        PoseSelect poseSelect = new PoseSelect(creatorInstance, this.m_monitor, this.m_graph);
        PoseState animationState = cityPose1.animationState;
        List<PoseAnimationStateEntry> animationStateEntryList = new List<PoseAnimationStateEntry>();
        foreach (ICityPose cityPose2 in cityPose1.CityPoses)
        {
          if (cityPose2?.template != null)
          {
            PoseAnimationStateEntry animationStateEntry = new PoseAnimationStateEntry();
            IAnimGraphInstance instance = cityPose2.template.CreateInstance(creatorInstance, this.m_monitor, this.m_graph);
            Playable playable = Playable.Null;
            int playablePort = 0;
            instance.GetPlayableOutput(0, ref playable, ref playablePort);
            animationStateEntry.port = PlayableExtensions.AddInput<AnimationMixerPlayable, Playable>(animationMixerPlayable, playable, playablePort, 1f);
            animationStateEntry.PoseIndex = cityPose2.PoseIndex;
            animationStateEntry.controller = instance;
            animationStateEntry.transitionTime = cityPose2.transitionTime;
            animationStateEntryList.Add(animationStateEntry);
          }
        }
        poseSelect.Init(animationMixerPlayable, animationStateEntryList.ToArray());
        AnimGraph_StateSelector.PlayerInstance.InitPoseTransitionTime(cityPose1, transitionTimes, num);
        if (!this.poseAnimState.ContainsKey(animationState))
        {
          AnimGraph_StateSelector.PlayerInstance.PoseAnimationControllerEntry animationControllerEntry = new AnimGraph_StateSelector.PlayerInstance.PoseAnimationControllerEntry()
          {
            port = num,
            controller = (IAnimGraphInstance) poseSelect,
            transitionTimes = transitionTimes[num]
          };
          this.poseAnimState.Add(animationState, animationControllerEntry);
        }
      }
    }

    protected void AddStateLayer(IAnimGraphInstance creatorInstance)
    {
      this.m_StateLayerDic = new Dictionary<AnimatorMonitor.LayerState, AnimGraph_StateSelector.PlayerInstance.StateLayer>();
      if (this.m_settings.State1Controllers != null && this.m_settings.State1Controllers.Length != 0)
      {
        AnimGraph_StateSelector.PlayerInstance.StateLayer stateLayer = new AnimGraph_StateSelector.PlayerInstance.StateLayer();
        stateLayer.Init(this.m_graph, this.MoveMixer, this.m_monitor, this.m_settings.State1Controllers);
        this.moveTransition.AddPort(stateLayer.AddStateLayer(creatorInstance));
        this.m_StateLayerDic[AnimatorMonitor.LayerState.State1] = stateLayer;
      }
      if (this.m_settings.State2Controllers == null || this.m_settings.State2Controllers.Length == 0)
        return;
      AnimGraph_StateSelector.PlayerInstance.StateLayer stateLayer1 = new AnimGraph_StateSelector.PlayerInstance.StateLayer();
      stateLayer1.Init(this.m_graph, this.MoveMixer, this.m_monitor, this.m_settings.State2Controllers);
      this.moveTransition.AddPort(stateLayer1.AddStateLayer(creatorInstance));
      this.m_StateLayerDic[AnimatorMonitor.LayerState.State2] = stateLayer1;
    }

    protected static void InitPoseTransitionTime(
      CityPoseLayer controllerDef,
      Dictionary<int, Dictionary<PoseState, float>> transitionTimes,
      int port)
    {
      Dictionary<PoseState, float> dictionary = new Dictionary<PoseState, float>();
      foreach (AnimGraph_StateSelector.CharacterAnimationState key in AnimGraph_StateSelector.PlayerInstance.array)
        dictionary[(PoseState) key] = controllerDef.transitionTime;
      if (controllerDef.customTransitions != null)
      {
        for (int index = 0; index < controllerDef.customTransitions.Length; ++index)
        {
          PoseState sourceState = controllerDef.customTransitions[index].sourceState;
          float transtionTime = controllerDef.customTransitions[index].transtionTime;
          dictionary[sourceState] = transtionTime;
        }
      }
      transitionTimes.Add(port, dictionary);
    }

    public struct AnimationControllerEntry
    {
      public IAnimGraphInstance controller;
      public int port;
      public Dictionary<AnimGraph_StateSelector.CharacterAnimationState, float> transitionTimes;
      public float transitionTime;
      public bool useCustomRunSpd;
      public float customRunSpdMult;
    }

    protected struct PoseAnimationControllerEntry
    {
      public IAnimGraphInstance controller;
      public int port;
      public Dictionary<PoseState, float> transitionTimes;
    }

    public class StateLayer
    {
      protected AnimationMixerPlayable _mixer;
      protected PlayableGraph m_Graph;
      protected AnimatorMonitor m_Monitor;
      public AnimGraph_StateSelector.ControllerDefinition[] m_Statedefs;
      protected AnimationMixerPlayable mixer;
      public int port;
      public Dictionary<AnimGraph_StateSelector.CharacterAnimationState, AnimGraph_StateSelector.PlayerInstance.AnimationControllerEntry> stateDefDic;
      public ListTransition<AnimationMixerPlayable> stateTranstion;

      public void Init(
        PlayableGraph graph,
        AnimationMixerPlayable MoveMixer,
        AnimatorMonitor monitor,
        AnimGraph_StateSelector.ControllerDefinition[] defs)
      {
        this.m_Graph = graph;
        this._mixer = MoveMixer;
        this.m_Monitor = monitor;
        this.m_Statedefs = defs;
      }

      public int AddStateLayer(IAnimGraphInstance creatorInstance)
      {
        if (this.m_Statedefs == null || this.m_Statedefs.Length == 0)
          return -1;
        this.mixer = AnimationMixerPlayable.Create(this.m_Graph, 0, true);
        this.port = PlayableExtensions.AddInput<AnimationMixerPlayable, AnimationMixerPlayable>(this._mixer, this.mixer, 0);
        this.stateDefDic = new Dictionary<AnimGraph_StateSelector.CharacterAnimationState, AnimGraph_StateSelector.PlayerInstance.AnimationControllerEntry>();
        Dictionary<IAnimGraphInstance, Dictionary<AnimGraph_StateSelector.CharacterAnimationState, float>> transitionTimes1 = new Dictionary<IAnimGraphInstance, Dictionary<AnimGraph_StateSelector.CharacterAnimationState, float>>();
        List<int> ports = new List<int>();
        for (int index = 0; index < this.m_Statedefs.Length; ++index)
        {
          AnimGraph_StateSelector.ControllerDefinition statedef = this.m_Statedefs[index];
          if (statedef?.template != null)
          {
            IAnimGraphInstance instance = statedef.template.CreateInstance(creatorInstance, this.m_Monitor, this.m_Graph);
            Playable playable = Playable.Null;
            int playablePort = 0;
            instance.GetPlayableOutput(0, ref playable, ref playablePort);
            int port = PlayableExtensions.AddInput<AnimationMixerPlayable, Playable>(this.mixer, playable, playablePort);
            ports.Add(port);
            AnimGraph_StateSelector.PlayerInstance.InitTransitionTime(statedef, transitionTimes1, instance);
            AnimGraph_StateSelector.CharacterAnimationState animationState = statedef.animationState;
            if (!this.stateDefDic.ContainsKey(animationState))
            {
              Dictionary<AnimGraph_StateSelector.CharacterAnimationState, float> transitionTimes2;
              transitionTimes1.TryGetValue(instance, out transitionTimes2);
              AnimGraph_StateSelector.PlayerInstance.AnimationControllerEntry animationControllerEntry = AnimGraph_StateSelector.PlayerInstance.CreateAnimationControllerEntry(statedef, instance, port, transitionTimes2);
              this.stateDefDic.Add(animationState, animationControllerEntry);
            }
          }
        }
        this.stateTranstion = new ListTransition<AnimationMixerPlayable>(this.mixer, ports);
        return this.port;
      }
    }
  }

  protected class AIInstance : AnimGraph_StateSelector.PlayerInstance
  {
    private AnimGraph_StateSelector.AIInstance.MoveState curMoveState;
    private AnimGraph_StateSelector.AIInstance.MoveState lastMoveState;

    public AIInstance(
      IAnimGraphInstance creatorInstance,
      AnimatorMonitor monitor,
      PlayableGraph graph,
      AnimGraph_StateSelector settings)
    {
      this.mCreator = creatorInstance;
      this.m_settings = settings;
      this.m_graph = graph;
      this.m_monitor = monitor;
      this._lastLayerState = this.m_monitor.m_LayerState;
      switch (this.m_monitor.m_LayerState)
      {
        case AnimatorMonitor.LayerState.Base:
          this._lastPort = this.runJumpPort;
          break;
        case AnimatorMonitor.LayerState.State1:
          AnimGraph_StateSelector.PlayerInstance.StateLayer stateLayer;
          if (this.m_StateLayerDic.TryGetValue(this.m_monitor.m_LayerState, out stateLayer))
          {
            this._lastPort = stateLayer.port;
            break;
          }
          break;
      }
      this.grandMixer = AnimationLayerMixerPlayable.Create(this.m_graph);
      monitor.mCombatMixer = this.grandMixer;
      this.MoveMixer = AnimationMixerPlayable.Create(this.m_graph, 0, true);
      PlayableExtensions.AddInput<AnimationLayerMixerPlayable, AnimationMixerPlayable>(this.grandMixer, this.MoveMixer, 0, 1f);
      this.runJumpMixer = AnimationMixerPlayable.Create(this.m_graph, 0, true);
      this.runJumpPort = PlayableExtensions.AddInput<AnimationMixerPlayable, AnimationMixerPlayable>(this.MoveMixer, this.runJumpMixer, 0, 1f);
      this.baseDefDic = new Dictionary<AnimGraph_StateSelector.CharacterAnimationState, AnimGraph_StateSelector.PlayerInstance.AnimationControllerEntry>();
      Dictionary<IAnimGraphInstance, Dictionary<AnimGraph_StateSelector.CharacterAnimationState, float>> transitionTimes = new Dictionary<IAnimGraphInstance, Dictionary<AnimGraph_StateSelector.CharacterAnimationState, float>>();
      List<int> ports = new List<int>();
      foreach (AnimGraph_StateSelector.ControllerDefinition controller in this.m_settings.controllers)
      {
        if (controller?.template != null)
        {
          IAnimGraphInstance instance = controller.template.CreateInstance(creatorInstance, this.m_monitor, this.m_graph);
          Playable playable = Playable.Null;
          int playablePort = 0;
          instance.GetPlayableOutput(0, ref playable, ref playablePort);
          int num = PlayableExtensions.AddInput<AnimationMixerPlayable, Playable>(this.runJumpMixer, playable, playablePort);
          if (controller.animationState == AnimGraph_StateSelector.CharacterAnimationState.Combat)
          {
            this.move8DirPort = num;
            this.combatFadeIn = controller.transitionTime;
            this.combatFadeOut = controller.FadeOut;
          }
          if (!ports.Contains(num))
            ports.Add(num);
          AnimGraph_StateSelector.PlayerInstance.InitTransitionTime(controller, transitionTimes, instance);
          AnimGraph_StateSelector.CharacterAnimationState animationState = controller.animationState;
          if (!this.baseDefDic.ContainsKey(animationState))
          {
            Dictionary<AnimGraph_StateSelector.CharacterAnimationState, float> dictionary;
            transitionTimes.TryGetValue(instance, out dictionary);
            AnimGraph_StateSelector.PlayerInstance.AnimationControllerEntry animationControllerEntry = new AnimGraph_StateSelector.PlayerInstance.AnimationControllerEntry()
            {
              controller = instance,
              port = num,
              transitionTimes = dictionary,
              transitionTime = controller.transitionTime
            };
            if (controller is AnimGraph_StateSelector.RunControllerDefinition controllerDefinition)
            {
              animationControllerEntry.useCustomRunSpd = controllerDefinition.useCustomRunSpd;
              animationControllerEntry.customRunSpdMult = controllerDefinition.customRunSpdMult;
            }
            this.baseDefDic.Add(animationState, animationControllerEntry);
          }
        }
      }
      this.AddPoseLayer(creatorInstance);
      this.m_BaseTranstion = new ListTransition<AnimationMixerPlayable>(this.runJumpMixer, ports);
    }

    protected override bool UpdateBaseState(
      float deltaTime,
      Dictionary<AnimGraph_StateSelector.CharacterAnimationState, AnimGraph_StateSelector.PlayerInstance.AnimationControllerEntry> defDic,
      ListTransition<AnimationMixerPlayable> transition)
    {
      AnimGraph_StateSelector.CharacterAnimationState animState = this.GetAnimState(defDic);
      AnimGraph_StateSelector.PlayerInstance.AnimationControllerEntry nextState;
      bool flag = defDic.TryGetValue(animState, out nextState);
      if (flag)
        nextState.controller?.SetSpeed(this.m_monitor.TimeScale);
      if (animState != this.curAnim)
      {
        if (!flag && animState != AnimGraph_StateSelector.CharacterAnimationState.Spawn && animState != AnimGraph_StateSelector.CharacterAnimationState.Run && animState != AnimGraph_StateSelector.CharacterAnimationState.Run2 && animState != AnimGraph_StateSelector.CharacterAnimationState.MoveStart)
          return true;
        AnimGraph_StateSelector.CharacterAnimationState curAnim = this.curAnim;
        AnimGraph_StateSelector.PlayerInstance.AnimationControllerEntry animationControllerEntry;
        IAnimGraphInstance controller1 = defDic.TryGetValue(curAnim, out animationControllerEntry) ? animationControllerEntry.controller : (IAnimGraphInstance) null;
        IAnimGraphInstance controller2 = nextState.controller;
        this.curAnim = animState;
        IAnimGraphInstance animGraphInstance = controller1;
        if (controller2 != animGraphInstance)
          this.previousAnimationState = this.previousAnimationState == AnimGraph_StateSelector.CharacterAnimationState.None ? this.curAnim : curAnim;
        nextState.controller?.Enter();
      }
      else if (this.m_monitor.AbilityIntData != this.currentAbilityIntData)
      {
        nextState.controller?.Enter();
        this.currentAbilityIntData = this.m_monitor.AbilityIntData;
      }
      float num1 = 0.2f;
      AnimGraph_StateSelector.PlayerInstance.AnimationControllerEntry animationControllerEntry1;
      if (defDic.TryGetValue(this.curAnim, out animationControllerEntry1))
      {
        float num2;
        num1 = animationControllerEntry1.transitionTimes == null ? animationControllerEntry1.transitionTime : (animationControllerEntry1.transitionTimes.TryGetValue(this.previousAnimationState, out num2) ? num2 : animationControllerEntry1.transitionTime);
      }
      float blendVel = (double) num1 > 0.0 ? 1f / num1 : 1f / deltaTime;
      switch (this.curAnim)
      {
        case AnimGraph_StateSelector.CharacterAnimationState.Run:
        case AnimGraph_StateSelector.CharacterAnimationState.Run2:
          if (this.UpdateMove(deltaTime, defDic, transition, ref blendVel, ref nextState))
            return true;
          break;
      }
      AnimGraph_StateSelector.PlayerInstance.AnimationControllerEntry animationControllerEntry2;
      if (defDic.TryGetValue(this.curAnim, out animationControllerEntry2))
        transition.Update(animationControllerEntry2.port, blendVel, deltaTime);
      nextState.controller?.Update(deltaTime);
      return false;
    }

    private bool UpdateMove(
      float deltaTime,
      Dictionary<AnimGraph_StateSelector.CharacterAnimationState, AnimGraph_StateSelector.PlayerInstance.AnimationControllerEntry> defDic,
      ListTransition<AnimationMixerPlayable> transition,
      ref float blendVel,
      ref AnimGraph_StateSelector.PlayerInstance.AnimationControllerEntry nextState)
    {
      float num = 0.2f;
      AnimGraph_StateSelector.PlayerInstance.AnimationControllerEntry animationControllerEntry;
      if (defDic.TryGetValue(AnimGraph_StateSelector.CharacterAnimationState.Combat, out animationControllerEntry))
      {
        if (animationControllerEntry.transitionTimes == null)
          num = animationControllerEntry.transitionTime;
        else
          animationControllerEntry.transitionTimes.TryGetValue(this.curAnim, out num);
        blendVel = (double) num > 0.0 ? 1f / num : 1f / deltaTime;
        if (animationControllerEntry.controller.Check())
        {
          transition.Update(this.move8DirPort, blendVel, deltaTime);
          animationControllerEntry.controller?.Update(deltaTime);
          return true;
        }
        this.curAnim = AnimGraph_StateSelector.CharacterAnimationState.Idle;
        defDic.TryGetValue(AnimGraph_StateSelector.CharacterAnimationState.Idle, out nextState);
      }
      return false;
    }

    protected override void UpdateRotateSpeed(
      Dictionary<AnimGraph_StateSelector.CharacterAnimationState, AnimGraph_StateSelector.PlayerInstance.AnimationControllerEntry> defDic)
    {
      if (this.curAnim != AnimGraph_StateSelector.CharacterAnimationState.LeftTurn && this.curAnim != AnimGraph_StateSelector.CharacterAnimationState.RightTurn || !defDic.ContainsKey(this.curAnim) || !(this.m_monitor is AIAnimatorMonitor monitor))
        return;
      IAnimGraphInstance controller = defDic[this.curAnim].controller;
      Playable playable = Playable.Null;
      int playablePort = 0;
      controller.GetPlayableOutput(0, ref playable, ref playablePort);
      float speed = controller.GetClipTime() / monitor.rotateTime;
      if ((double) monitor.rotateTime < 0.0)
        speed = monitor.rotSpeedMult;
      if ((double) speed < 0.0)
        speed = 1f;
      controller.SetSpeed(speed);
    }

    protected override void UpdateStateSpeed(
      Dictionary<AnimGraph_StateSelector.CharacterAnimationState, AnimGraph_StateSelector.PlayerInstance.AnimationControllerEntry> defDic)
    {
      AnimGraph_StateSelector.PlayerInstance.AnimationControllerEntry animationControllerEntry1;
      if (this.curAnim == AnimGraph_StateSelector.CharacterAnimationState.MoveStart && defDic.TryGetValue(this.curAnim, out animationControllerEntry1))
        PlayableExtensions.SetSpeed<Playable>(PlayableExtensions.GetInput<AnimationMixerPlayable>(this.runJumpMixer, animationControllerEntry1.port), (double) this.m_monitor.MoveSpdMult * (double) this.m_monitor.TimeScale);
      switch (this.curAnim)
      {
        case AnimGraph_StateSelector.CharacterAnimationState.Run:
        case AnimGraph_StateSelector.CharacterAnimationState.Run2:
          float num = this.m_monitor.MoveSpdMult;
          AnimGraph_StateSelector.PlayerInstance.AnimationControllerEntry animationControllerEntry2;
          if (defDic.TryGetValue(this.curAnim, out animationControllerEntry2) && animationControllerEntry2.useCustomRunSpd)
            num = animationControllerEntry2.customRunSpdMult;
          PlayableExtensions.SetSpeed<Playable>(PlayableExtensions.GetInput<AnimationMixerPlayable>(this.runJumpMixer, this.move8DirPort), (double) num * (double) this.m_monitor.TimeScale);
          break;
      }
    }

    protected override void UpdateGrandMixer(int baseMovePort, float damping, float deltaTime)
    {
    }

    private bool GetMoveState(
      out AnimGraph_StateSelector.CharacterAnimationState moveState)
    {
      moveState = AnimGraph_StateSelector.CharacterAnimationState.Run;
      if (this.m_monitor.HasFlag(AnimatorMonitor.AnimatorState.InMoveStart))
      {
        AnimGraph_StateSelector.PlayerInstance.AnimationControllerEntry animationControllerEntry;
        if (this.baseDefDic.TryGetValue(AnimGraph_StateSelector.CharacterAnimationState.MoveStart, out animationControllerEntry))
        {
          if (animationControllerEntry.controller.Completed())
            this.m_monitor.SetInMoveStart(false);
          else
            moveState = AnimGraph_StateSelector.CharacterAnimationState.MoveStart;
        }
        else
          this.m_monitor.SetInMoveStart(false);
        return true;
      }
      if (this.m_monitor.HasFlag(AnimatorMonitor.AnimatorState.InRunning))
      {
        moveState = AnimGraph_StateSelector.CharacterAnimationState.Run2;
        return true;
      }
      if (!this.m_monitor.HasFlag(AnimatorMonitor.AnimatorState.InMoving))
        return false;
      moveState = AnimGraph_StateSelector.CharacterAnimationState.Run;
      return true;
    }

    protected override AnimGraph_StateSelector.CharacterAnimationState GetAnimState(
      Dictionary<AnimGraph_StateSelector.CharacterAnimationState, AnimGraph_StateSelector.PlayerInstance.AnimationControllerEntry> defDic)
    {
      if (this.m_monitor.HasFlag(AnimatorMonitor.AnimatorState.InDead))
      {
        if (this.m_monitor.HasFlag(AnimatorMonitor.AnimatorState.HitState) && this.m_monitor.HitState == AnimatorMonitor.HitStateEnum.HitCollapse)
          return AnimGraph_StateSelector.CharacterAnimationState.HitCollapse;
        AnimGraph_StateSelector.CharacterAnimationState animState = AnimGraph_StateSelector.CharacterAnimationState.Dead;
        if ((this.m_monitor.DeadType & AnimatorMonitor.EDeadType.Falter) != AnimatorMonitor.EDeadType.Normal && defDic.ContainsKey(AnimGraph_StateSelector.CharacterAnimationState.Dead2))
          animState = AnimGraph_StateSelector.CharacterAnimationState.Dead2;
        if ((this.m_monitor.DeadType & AnimatorMonitor.EDeadType.SpecialInAir) != AnimatorMonitor.EDeadType.Normal && defDic.ContainsKey(AnimGraph_StateSelector.CharacterAnimationState.Dead3))
          animState = AnimGraph_StateSelector.CharacterAnimationState.Dead3;
        return animState;
      }
      if (this.m_monitor.HasFlag(AnimatorMonitor.AnimatorState.InSpawning))
        return AnimGraph_StateSelector.CharacterAnimationState.Spawn;
      if (this.m_monitor.HasFlag(AnimatorMonitor.AnimatorState.InStun))
        return AnimGraph_StateSelector.CharacterAnimationState.Stun;
      if (!defDic.ContainsKey(AnimGraph_StateSelector.CharacterAnimationState.Resurgence))
        this.m_monitor.SetResurgence(false);
      else if (this.m_monitor.HasFlag(AnimatorMonitor.AnimatorState.Resurgence))
      {
        if (this.m_monitor.ResurgenceIndex == ResurgenceState.Complete)
        {
          AnimGraph_StateSelector.PlayerInstance.AnimationControllerEntry animationControllerEntry;
          if (this.curAnim != AnimGraph_StateSelector.CharacterAnimationState.ResurgenceEnd || defDic.TryGetValue(AnimGraph_StateSelector.CharacterAnimationState.ResurgenceEnd, out animationControllerEntry) && !animationControllerEntry.controller.Completed())
            return AnimGraph_StateSelector.CharacterAnimationState.ResurgenceEnd;
          this.m_monitor.SetResurgence(false);
        }
        return AnimGraph_StateSelector.CharacterAnimationState.Resurgence;
      }
      AnimGraph_StateSelector.PlayerInstance.AnimationControllerEntry animationControllerEntry1;
      if (this.m_monitor.HasFlag(AnimatorMonitor.AnimatorState.InFalter) && defDic.TryGetValue(AnimGraph_StateSelector.CharacterAnimationState.Falter, out animationControllerEntry1))
      {
        if (this.curAnim != AnimGraph_StateSelector.CharacterAnimationState.Falter || !animationControllerEntry1.controller.Completed())
          return AnimGraph_StateSelector.CharacterAnimationState.Falter;
        this.m_monitor.SetOnFalter(false);
      }
      if (this.m_monitor.HasFlag(AnimatorMonitor.AnimatorState.HitState))
      {
        switch (this.m_monitor.HitState)
        {
          case AnimatorMonitor.HitStateEnum.HitFly:
            return AnimGraph_StateSelector.CharacterAnimationState.HitFly;
          case AnimatorMonitor.HitStateEnum.HitFall:
            return AnimGraph_StateSelector.CharacterAnimationState.HitFall;
          case AnimatorMonitor.HitStateEnum.HitCollapse:
            return AnimGraph_StateSelector.CharacterAnimationState.HitCollapse;
          case AnimatorMonitor.HitStateEnum.HitReset:
            return AnimGraph_StateSelector.CharacterAnimationState.HitReset;
        }
      }
      if (this.m_monitor.HasFlag(AnimatorMonitor.AnimatorState.InLeftTurn))
        return AnimGraph_StateSelector.CharacterAnimationState.LeftTurn;
      if (this.m_monitor.HasFlag(AnimatorMonitor.AnimatorState.InRightTurn))
        return AnimGraph_StateSelector.CharacterAnimationState.RightTurn;
      if (this.m_monitor.HasFlag(AnimatorMonitor.AnimatorState.Dash))
      {
        if (this.curAnim != AnimGraph_StateSelector.CharacterAnimationState.Dash || !defDic[this.curAnim].controller.Completed())
          return AnimGraph_StateSelector.CharacterAnimationState.Dash;
        this.m_monitor.SetDash(false);
      }
      else if (this.m_monitor.HasFlag(AnimatorMonitor.AnimatorState.InBrake))
      {
        if (this.m_monitor.HasFlag(AnimatorMonitor.AnimatorState.InJump))
          this.m_monitor.SetInBrake(false);
        if (this.m_monitor.HasFlag(AnimatorMonitor.AnimatorState.InFall))
          this.m_monitor.SetInBrake(false);
        if (this.curAnim != AnimGraph_StateSelector.CharacterAnimationState.Brake || !defDic[this.curAnim].controller.Completed())
          return AnimGraph_StateSelector.CharacterAnimationState.Brake;
        this.m_monitor.SetInBrake(false);
      }
      if (this.m_monitor.HasFlag(AnimatorMonitor.AnimatorState.RunBackwards))
      {
        if (this.curAnim != AnimGraph_StateSelector.CharacterAnimationState.RunBackwards || !defDic[this.curAnim].controller.Completed())
          return AnimGraph_StateSelector.CharacterAnimationState.RunBackwards;
        this.m_monitor.SetRunBackward(false, 180f);
      }
      if (this.m_monitor.HasFlag(AnimatorMonitor.AnimatorState.InLanding))
        return this.m_monitor.HasFlag(AnimatorMonitor.AnimatorState.IsFocus) && defDic.ContainsKey(AnimGraph_StateSelector.CharacterAnimationState.FocusLand) ? AnimGraph_StateSelector.CharacterAnimationState.FocusLand : AnimGraph_StateSelector.CharacterAnimationState.FallLand;
      if (this.m_monitor.HasFlag(AnimatorMonitor.AnimatorState.InJump))
        return AnimGraph_StateSelector.CharacterAnimationState.Jump;
      if (this.m_monitor.HasFlag(AnimatorMonitor.AnimatorState.InFall))
        return AnimGraph_StateSelector.CharacterAnimationState.Fall;
      if (this.m_monitor.HasFlag(AnimatorMonitor.AnimatorState.Interact))
      {
        switch (this.m_monitor.AbilityInteractData)
        {
          case 1:
            return AnimGraph_StateSelector.CharacterAnimationState.Interact1;
          case 2:
            return AnimGraph_StateSelector.CharacterAnimationState.Interact2;
          case 3:
            return AnimGraph_StateSelector.CharacterAnimationState.Interact3;
          case 4:
            return AnimGraph_StateSelector.CharacterAnimationState.Interact4;
          case 5:
            return AnimGraph_StateSelector.CharacterAnimationState.Interact5;
          case 6:
            return AnimGraph_StateSelector.CharacterAnimationState.Interact6;
        }
      }
      if (this.m_monitor.HasFlag(AnimatorMonitor.AnimatorState.Pose1) && this.m_monitor.PoseIndex != 0)
      {
        AnimGraph_StateSelector.CharacterAnimationState key = AnimGraph_StateSelector.CharacterAnimationState.Pose1;
        switch (this.m_monitor.PoseIndex)
        {
          case 1:
            key = AnimGraph_StateSelector.CharacterAnimationState.Pose1;
            break;
          case 2:
            key = AnimGraph_StateSelector.CharacterAnimationState.Pose2;
            break;
          case 3:
            key = AnimGraph_StateSelector.CharacterAnimationState.Pose3;
            break;
          case 4:
            key = AnimGraph_StateSelector.CharacterAnimationState.Pose4;
            break;
          case 5:
            key = AnimGraph_StateSelector.CharacterAnimationState.Pose5;
            break;
          case 6:
            key = AnimGraph_StateSelector.CharacterAnimationState.Pose6;
            break;
        }
        if (defDic.ContainsKey(key))
          return key;
      }
      if (this.m_monitor.HasFlag(AnimatorMonitor.AnimatorState.Wheel) && this.m_monitor.PoseIndex_Wheel != 0)
      {
        AnimGraph_StateSelector.CharacterAnimationState key = AnimGraph_StateSelector.CharacterAnimationState.WheelPose1;
        switch (this.m_monitor.PoseIndex_Wheel)
        {
          case 1:
            key = AnimGraph_StateSelector.CharacterAnimationState.WheelPose1;
            break;
          case 2:
            key = AnimGraph_StateSelector.CharacterAnimationState.WheelPose2;
            break;
          case 3:
            key = AnimGraph_StateSelector.CharacterAnimationState.WheelPose3;
            break;
          case 4:
            key = AnimGraph_StateSelector.CharacterAnimationState.WheelPose4;
            break;
          case 5:
            key = AnimGraph_StateSelector.CharacterAnimationState.WheelPose5;
            break;
          case 6:
            key = AnimGraph_StateSelector.CharacterAnimationState.WheelPose6;
            break;
        }
        AnimGraph_StateSelector.PlayerInstance.AnimationControllerEntry animationControllerEntry2;
        if (defDic.TryGetValue(key, out animationControllerEntry2))
        {
          if (this.curAnim != key || !animationControllerEntry2.controller.Completed())
            return key;
          this.m_monitor.SetPoseWheel(false);
        }
      }
      AnimGraph_StateSelector.CharacterAnimationState moveState;
      return this.GetMoveState(out moveState) ? moveState : AnimGraph_StateSelector.CharacterAnimationState.Idle;
    }

    [Flags]
    private enum MoveState
    {
      None = 0,
      MoveStart = 2,
      Run1 = 4,
      Run2 = 8,
      Run = Run2 | Run1, // 0x0000000C
    }
  }
}

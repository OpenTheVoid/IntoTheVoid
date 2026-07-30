// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.AnimGraph_SimpleStateSelector
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using System;
using System.Collections.Generic;
using UnityEngine.Animations;
using UnityEngine.Playables;

#nullable disable
namespace TPS.RunTime;

public class AnimGraph_SimpleStateSelector : AnimGraphState
{
  public AnimGraph_SimpleStateSelector.CityControllerDefinition[] controllers;
  public int[] stateSkillAdditives;

  public override IAnimGraphInstance CreateInstance(
    IAnimGraphInstance creatorInstance,
    AnimatorMonitor monitor,
    PlayableGraph graph)
  {
    if (!(monitor is PlayerAnimatorMonitor))
      return (IAnimGraphInstance) null;
    return monitor.m_State != AnimatorMonitor.State.City ? (IAnimGraphInstance) null : (IAnimGraphInstance) new AnimGraph_SimpleStateSelector.CityInstance(creatorInstance, monitor, graph, this);
  }

  public override string[] GetAnimClipPaths()
  {
    List<string> stringList = new List<string>();
    if (this.controllers != null)
    {
      foreach (AnimGraph_SimpleStateSelector.CityControllerDefinition controller in this.controllers)
      {
        if (controller != null && controller.template != null)
          stringList.AddRange((IEnumerable<string>) controller.template.GetAnimClipPaths());
      }
    }
    return stringList.ToArray();
  }

  public enum CharacterCityAnimationState
  {
    None = 0,
    Idle = 1,
    Move = 10, // 0x0000000A
    Jump = 20, // 0x00000014
    DoubleJump = 21, // 0x00000015
    Fall = 30, // 0x0000001E
    Pose1 = 40, // 0x00000028
    Pose2 = 41, // 0x00000029
    Pose3 = 42, // 0x0000002A
    Pose4 = 43, // 0x0000002B
    Pose5 = 44, // 0x0000002C
    Pose6 = 45, // 0x0000002D
    InBrake = 50, // 0x00000032
    InMoveBrake = 51, // 0x00000033
    Land = 60, // 0x0000003C
    WheelPose1 = 70, // 0x00000046
    WheelPose2 = 71, // 0x00000047
    WheelPose3 = 72, // 0x00000048
    WheelPose4 = 73, // 0x00000049
    WheelPose5 = 74, // 0x0000004A
    WheelPose6 = 75, // 0x0000004B
    Dash = 80, // 0x00000050
    DashBrake = 81, // 0x00000051
  }

  [Serializable]
  public struct TransitionDefinition
  {
    public AnimGraph_SimpleStateSelector.CharacterCityAnimationState sourceState;
    public float transtionTime;
  }

  public class CityControllerDefinition
  {
    public AnimGraph_SimpleStateSelector.CharacterCityAnimationState animationState;
    public AnimGraph_SimpleStateSelector.TransitionDefinition[] customTransitions;
    public AnimGraphState template;
    public float transitionTime;

    public AnimGraph_SimpleStateSelector.CityControllerDefinition Clone()
    {
      return (AnimGraph_SimpleStateSelector.CityControllerDefinition) this.MemberwiseClone();
    }
  }

  public class RunCityControllerDefinition : AnimGraph_SimpleStateSelector.CityControllerDefinition
  {
    public bool useCustomRunSpd;
    public float customRunSpdMult = 1f;
  }

  protected class CityInstance : IAnimGraphInstance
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


    public static Array array = Enum.GetValues(typeof (AnimGraph_SimpleStateSelector.CharacterCityAnimationState));
    protected Dictionary<AnimGraph_SimpleStateSelector.CharacterCityAnimationState, AnimGraph_SimpleStateSelector.CityInstance.AnimationControllerEntry> animStates;
    protected int currentAbilityIntData;
    protected AnimGraph_SimpleStateSelector.CharacterCityAnimationState currentAnimationState;
    protected AnimationLayerMixerPlayable grandMixer;
    protected PlayableGraph m_graph;
    protected AnimatorMonitor m_monitor;
    protected AnimGraph_SimpleStateSelector m_settings;
    protected SimpleTransition<AnimationMixerPlayable> m_StateTranstion;
    protected IAnimGraphInstance mCreator;
    protected AnimationMixerPlayable MoveMixer;
    protected AnimGraph_SimpleStateSelector.CharacterCityAnimationState previousAnimationState;
    protected AnimationMixerPlayable runJumpMixer;
    private SkillAnimationHandler mSkillAnimationHandler;

    public CityInstance(
      IAnimGraphInstance creatorInstance,
      AnimatorMonitor monitor,
      PlayableGraph graph,
      AnimGraph_SimpleStateSelector settings)
    {
      this.mCreator = creatorInstance;
      this.m_settings = settings;
      this.m_graph = graph;
      this.m_monitor = monitor;
      this.grandMixer = AnimationLayerMixerPlayable.Create(this.m_graph);
      monitor.mCombatMixer = this.grandMixer;
      this.runJumpMixer = AnimationMixerPlayable.Create(this.m_graph, 0, true);
      this.MoveMixer = AnimationMixerPlayable.Create(this.m_graph, 0, true);
      PlayableExtensions.AddInput<AnimationMixerPlayable, AnimationMixerPlayable>(this.MoveMixer, this.runJumpMixer, 0, 1f);
      PlayableExtensions.AddInput<AnimationLayerMixerPlayable, AnimationMixerPlayable>(this.grandMixer, this.MoveMixer, 0, 1f);
      this.animStates = new Dictionary<AnimGraph_SimpleStateSelector.CharacterCityAnimationState, AnimGraph_SimpleStateSelector.CityInstance.AnimationControllerEntry>();
      List<int> intList = new List<int>();
      Dictionary<IAnimGraphInstance, Dictionary<AnimGraph_SimpleStateSelector.CharacterCityAnimationState, float>> transitionTimes = new Dictionary<IAnimGraphInstance, Dictionary<AnimGraph_SimpleStateSelector.CharacterCityAnimationState, float>>();
      foreach (AnimGraph_SimpleStateSelector.CityControllerDefinition controller in this.m_settings.controllers)
      {
        if (controller?.template != null)
        {
          IAnimGraphInstance instance = controller.template.CreateInstance(creatorInstance, this.m_monitor, this.m_graph);
          Playable playable = Playable.Null;
          int playablePort = 0;
          instance.GetPlayableOutput(0, ref playable, ref playablePort);
          int num = controller.animationState != AnimGraph_SimpleStateSelector.CharacterCityAnimationState.Idle ? PlayableExtensions.AddInput<AnimationMixerPlayable, Playable>(this.runJumpMixer, playable, playablePort) : PlayableExtensions.AddInput<AnimationMixerPlayable, Playable>(this.runJumpMixer, playable, playablePort, 1f);
          if (!intList.Contains(num))
            intList.Add(num);
          AnimGraph_SimpleStateSelector.CityInstance.InitTransitionTime(controller, transitionTimes, instance);
          AnimGraph_SimpleStateSelector.CharacterCityAnimationState animationState = controller.animationState;
          if (!this.animStates.ContainsKey(animationState))
          {
            AnimGraph_SimpleStateSelector.CityInstance.AnimationControllerEntry animationControllerEntry = new AnimGraph_SimpleStateSelector.CityInstance.AnimationControllerEntry()
            {
              controller = instance,
              port = num,
              transitionTimes = transitionTimes[instance],
              transitionTime = controller.transitionTime
            };
            if (controller is AnimGraph_SimpleStateSelector.RunCityControllerDefinition controllerDefinition)
            {
              animationControllerEntry.useCustomRunSpd = controllerDefinition.useCustomRunSpd;
              animationControllerEntry.customRunSpdMult = controllerDefinition.customRunSpdMult;
            }
            this.animStates.Add(animationState, animationControllerEntry);
          }
        }
      }
      this.m_StateTranstion = new SimpleTransition<AnimationMixerPlayable>(this.runJumpMixer, intList.ToArray());
      this.InitSkill(monitor);
    }

    private void InitSkill(AnimatorMonitor monitor)
    {
      SkillVisualDefinition[] skillVisuals = this.GetSkillVisuals();
      if (skillVisuals == null)
        return;
      this.mSkillAnimationHandler = monitor.GetSharedSkillAnimationHandle(monitor, this.grandMixer, skillVisuals);
    }

    public void BindSkillAnimationHandler(SkillAnimationHandler handler)
    {
      this.mSkillAnimationHandler = handler;
    }

    public void Resume()
    {
    }

    public SkillVisualDefinition[] GetSkillVisuals() => this.mCreator.GetSkillVisuals();

    public void Shutdown()
    {
      foreach (AnimGraph_SimpleStateSelector.CharacterCityAnimationState key in this.animStates.Keys)
        this.animStates[key].controller.Shutdown();
      this.mSkillAnimationHandler?.Shutdown();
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
      if (this.animStates.Count == 0)
        return;
      this.UpdateBaseState(deltaTime, this.animStates);
      this.UpdateStateSpeed();
      if (this.mSkillAnimationHandler == null)
        return;
      this.mSkillAnimationHandler.UpdateSkill();
    }

    protected static void InitTransitionTime(
      AnimGraph_SimpleStateSelector.CityControllerDefinition controllerDef,
      Dictionary<IAnimGraphInstance, Dictionary<AnimGraph_SimpleStateSelector.CharacterCityAnimationState, float>> transitionTimes,
      IAnimGraphInstance controller)
    {
      Dictionary<AnimGraph_SimpleStateSelector.CharacterCityAnimationState, float> dictionary = new Dictionary<AnimGraph_SimpleStateSelector.CharacterCityAnimationState, float>();
      foreach (object key in AnimGraph_SimpleStateSelector.CityInstance.array)
        dictionary[(AnimGraph_SimpleStateSelector.CharacterCityAnimationState) key] = controllerDef.transitionTime;
      if (controllerDef.customTransitions != null)
      {
        for (int index = 0; index < controllerDef.customTransitions.Length; ++index)
        {
          AnimGraph_SimpleStateSelector.CharacterCityAnimationState sourceState = controllerDef.customTransitions[index].sourceState;
          float transtionTime = controllerDef.customTransitions[index].transtionTime;
          dictionary[sourceState] = transtionTime;
        }
      }
      transitionTimes.Add(controller, dictionary);
    }

    protected virtual bool UpdateBaseState(
      float deltaTime,
      Dictionary<AnimGraph_SimpleStateSelector.CharacterCityAnimationState, AnimGraph_SimpleStateSelector.CityInstance.AnimationControllerEntry> defDic)
    {
      if (defDic == null || defDic.Count == 0)
        return false;
      AnimGraph_SimpleStateSelector.CharacterCityAnimationState animState = this.GetAnimState(defDic);
      AnimGraph_SimpleStateSelector.CityInstance.AnimationControllerEntry animationControllerEntry1;
      bool flag = this.animStates.TryGetValue(animState, out animationControllerEntry1);
      if (flag)
        animationControllerEntry1.controller?.SetSpeed(this.m_monitor.TimeScale);
      if (animState != this.currentAnimationState)
      {
        if (!flag)
          return true;
        AnimGraph_SimpleStateSelector.CharacterCityAnimationState currentAnimationState = this.currentAnimationState;
        AnimGraph_SimpleStateSelector.CityInstance.AnimationControllerEntry animationControllerEntry2;
        IAnimGraphInstance controller1 = this.animStates.TryGetValue(currentAnimationState, out animationControllerEntry2) ? animationControllerEntry2.controller : (IAnimGraphInstance) null;
        IAnimGraphInstance controller2 = animationControllerEntry1.controller;
        controller1?.OnChange();
        this.currentAnimationState = animState;
        IAnimGraphInstance animGraphInstance = controller1;
        if (controller2 != animGraphInstance)
          this.previousAnimationState = this.previousAnimationState == AnimGraph_SimpleStateSelector.CharacterCityAnimationState.None ? this.currentAnimationState : currentAnimationState;
        animationControllerEntry1.controller?.Enter();
      }
      else if (this.m_monitor.AbilityIntData != this.currentAbilityIntData)
      {
        animationControllerEntry1.controller?.Enter();
        this.currentAbilityIntData = this.m_monitor.AbilityIntData;
      }
      float num = 0.2f;
      if (this.animStates[this.currentAnimationState].transitionTimes != null)
        num = this.animStates[this.currentAnimationState].transitionTimes[this.previousAnimationState];
      this.m_StateTranstion.Update(this.animStates[this.currentAnimationState].port, (double) num > 0.0 ? 1f / num : 1f / deltaTime, deltaTime);
      animationControllerEntry1.controller?.Update(deltaTime);
      return false;
    }

    protected virtual void UpdateStateSpeed()
    {
      PlayableExtensions.SetSpeed<AnimationLayerMixerPlayable>(this.grandMixer, (double) this.m_monitor.TimeScale);
      AnimGraph_SimpleStateSelector.CityInstance.AnimationControllerEntry animationControllerEntry;
      if (!this.animStates.TryGetValue(AnimGraph_SimpleStateSelector.CharacterCityAnimationState.Move, out animationControllerEntry))
        return;
      float speed = (double) this.m_monitor.MoveSpdMult > 0.0 ? this.m_monitor.MoveSpdMult : 1f;
      if (animationControllerEntry.useCustomRunSpd)
        speed = animationControllerEntry.customRunSpdMult;
      animationControllerEntry.controller.SetSpeed(speed);
    }

    protected virtual AnimGraph_SimpleStateSelector.CharacterCityAnimationState GetAnimState(
      Dictionary<AnimGraph_SimpleStateSelector.CharacterCityAnimationState, AnimGraph_SimpleStateSelector.CityInstance.AnimationControllerEntry> defDic)
    {
      if (this.m_monitor.HasFlag(AnimatorMonitor.AnimatorState.Dash))
      {
        AnimGraph_SimpleStateSelector.CityInstance.AnimationControllerEntry animationControllerEntry;
        if (!defDic.TryGetValue(AnimGraph_SimpleStateSelector.CharacterCityAnimationState.Dash, out animationControllerEntry))
          this.m_monitor.SetDash(false);
        else if (this.currentAnimationState == AnimGraph_SimpleStateSelector.CharacterCityAnimationState.Dash && animationControllerEntry.controller.Completed())
        {
          this.m_monitor.SetDash(false);
        }
        else
        {
          this.BlockBrake();
          return AnimGraph_SimpleStateSelector.CharacterCityAnimationState.Dash;
        }
      }
      if (this.m_monitor.HasFlag(AnimatorMonitor.AnimatorState.DashBrake))
      {
        if (this.m_monitor.HasFlag(AnimatorMonitor.AnimatorState.InCombat))
          this.BlockDashBrake();
        AnimGraph_SimpleStateSelector.CityInstance.AnimationControllerEntry animationControllerEntry;
        if (!defDic.TryGetValue(AnimGraph_SimpleStateSelector.CharacterCityAnimationState.DashBrake, out animationControllerEntry))
          this.BlockDashBrake();
        else if (this.currentAnimationState == AnimGraph_SimpleStateSelector.CharacterCityAnimationState.DashBrake && animationControllerEntry.controller.Completed())
        {
          this.m_monitor.SetDashBrake(false);
        }
        else
        {
          this.BlockBrake();
          this.BlockMoveStart();
          return AnimGraph_SimpleStateSelector.CharacterCityAnimationState.DashBrake;
        }
      }
      if (this.m_monitor.HasFlag(AnimatorMonitor.AnimatorState.InJump))
      {
        AnimGraph_SimpleStateSelector.CityInstance.AnimationControllerEntry animationControllerEntry1;
        if (!defDic.TryGetValue(AnimGraph_SimpleStateSelector.CharacterCityAnimationState.Jump, out animationControllerEntry1))
          return AnimGraph_SimpleStateSelector.CharacterCityAnimationState.Idle;
        this.BlockRunBack();
        this.BlockBrake();
        this.BlockDashBrake();
        this.BlockMoveStart();
        if (this.m_monitor.DoubleJump)
        {
          AnimGraph_SimpleStateSelector.CityInstance.AnimationControllerEntry animationControllerEntry2;
          if (!defDic.TryGetValue(AnimGraph_SimpleStateSelector.CharacterCityAnimationState.DoubleJump, out animationControllerEntry2))
          {
            if (this.currentAnimationState == AnimGraph_SimpleStateSelector.CharacterCityAnimationState.Jump && animationControllerEntry1.controller.Completed())
            {
              this.m_monitor.SetJump(false);
              if (!this.m_monitor.OnGround())
                this.m_monitor.SetFall(true);
            }
            this.m_monitor.SetJump(true, 0);
            animationControllerEntry1.controller.Enter();
            return AnimGraph_SimpleStateSelector.CharacterCityAnimationState.Jump;
          }
          if (this.currentAnimationState == AnimGraph_SimpleStateSelector.CharacterCityAnimationState.DoubleJump && animationControllerEntry2.controller.Completed())
          {
            this.m_monitor.SetJump(false);
            if (!this.m_monitor.OnGround())
              this.m_monitor.SetFall(true);
          }
          return AnimGraph_SimpleStateSelector.CharacterCityAnimationState.DoubleJump;
        }
        if (this.currentAnimationState == AnimGraph_SimpleStateSelector.CharacterCityAnimationState.Jump && animationControllerEntry1.controller.Completed())
        {
          this.m_monitor.SetJump(false);
          if (!this.m_monitor.OnGround())
            this.m_monitor.SetFall(true);
        }
        return AnimGraph_SimpleStateSelector.CharacterCityAnimationState.Jump;
      }
      if (this.m_monitor.HasFlag(AnimatorMonitor.AnimatorState.InFall))
      {
        this.BlockRunOrMove();
        if (this.currentAnimationState == AnimGraph_SimpleStateSelector.CharacterCityAnimationState.Fall && this.m_monitor.OnGround())
          this.m_monitor.SetFall(false);
        return AnimGraph_SimpleStateSelector.CharacterCityAnimationState.Fall;
      }
      if (this.m_monitor.HasFlag(AnimatorMonitor.AnimatorState.InLanding))
      {
        AnimGraph_SimpleStateSelector.CityInstance.AnimationControllerEntry animationControllerEntry;
        if (!this.animStates.TryGetValue(AnimGraph_SimpleStateSelector.CharacterCityAnimationState.Land, out animationControllerEntry))
          this.m_monitor.SetFallLand(false);
        else if (this.m_monitor.m_State == AnimatorMonitor.State.City)
        {
          if (this.m_monitor.HasFlag(AnimatorMonitor.AnimatorState.InRunning) || this.m_monitor.HasFlag(AnimatorMonitor.AnimatorState.InMoving))
            this.m_monitor.SetFallLand(false);
          else if (this.currentAnimationState == AnimGraph_SimpleStateSelector.CharacterCityAnimationState.Land && animationControllerEntry.controller.Completed())
          {
            this.m_monitor.SetFallLand(false);
          }
          else
          {
            this.BlockBrake();
            return AnimGraph_SimpleStateSelector.CharacterCityAnimationState.Land;
          }
        }
        else if (this.m_monitor.HasFlag(AnimatorMonitor.AnimatorState.InRunning) || this.m_monitor.HasFlag(AnimatorMonitor.AnimatorState.InMoving))
          this.m_monitor.SetFallLand(false);
        else if (this.currentAnimationState == AnimGraph_SimpleStateSelector.CharacterCityAnimationState.Land && animationControllerEntry.controller.Completed())
        {
          this.m_monitor.SetFallLand(false);
        }
        else
        {
          this.BlockBrake();
          return AnimGraph_SimpleStateSelector.CharacterCityAnimationState.Land;
        }
      }
      if (this.m_monitor.HasFlag(AnimatorMonitor.AnimatorState.InBrake))
      {
        if (this.m_monitor.HasFlag(AnimatorMonitor.AnimatorState.InCombat))
          this.BlockBrake();
        AnimGraph_SimpleStateSelector.CharacterCityAnimationState key = AnimGraph_SimpleStateSelector.CharacterCityAnimationState.InBrake;
        if (this.m_monitor.BrakeIndex == 1)
        {
          key = AnimGraph_SimpleStateSelector.CharacterCityAnimationState.InMoveBrake;
          if (!this.animStates.ContainsKey(key))
            key = AnimGraph_SimpleStateSelector.CharacterCityAnimationState.InBrake;
        }
        AnimGraph_SimpleStateSelector.CityInstance.AnimationControllerEntry animationControllerEntry;
        if (!this.animStates.TryGetValue(key, out animationControllerEntry))
          this.BlockBrake();
        else if (this.currentAnimationState == key && animationControllerEntry.controller.Completed())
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
      if (this.m_monitor.HasFlag(AnimatorMonitor.AnimatorState.Pose1) && this.m_monitor.PoseIndex != 0)
      {
        AnimGraph_SimpleStateSelector.CharacterCityAnimationState key = AnimGraph_SimpleStateSelector.CharacterCityAnimationState.Pose1;
        switch (this.m_monitor.PoseIndex)
        {
          case 1:
            key = AnimGraph_SimpleStateSelector.CharacterCityAnimationState.Pose1;
            break;
          case 2:
            key = AnimGraph_SimpleStateSelector.CharacterCityAnimationState.Pose2;
            break;
          case 3:
            key = AnimGraph_SimpleStateSelector.CharacterCityAnimationState.Pose3;
            break;
          case 4:
            key = AnimGraph_SimpleStateSelector.CharacterCityAnimationState.Pose4;
            break;
          case 5:
            key = AnimGraph_SimpleStateSelector.CharacterCityAnimationState.Pose5;
            break;
          case 6:
            key = AnimGraph_SimpleStateSelector.CharacterCityAnimationState.Pose6;
            break;
        }
        if (this.animStates.ContainsKey(key))
          return key;
      }
      if (this.m_monitor.HasFlag(AnimatorMonitor.AnimatorState.Wheel) && this.m_monitor.PoseIndex_Wheel != 0)
      {
        AnimGraph_SimpleStateSelector.CharacterCityAnimationState key = AnimGraph_SimpleStateSelector.CharacterCityAnimationState.WheelPose1;
        switch (this.m_monitor.PoseIndex_Wheel)
        {
          case 1:
            key = AnimGraph_SimpleStateSelector.CharacterCityAnimationState.WheelPose1;
            break;
          case 2:
            key = AnimGraph_SimpleStateSelector.CharacterCityAnimationState.WheelPose2;
            break;
          case 3:
            key = AnimGraph_SimpleStateSelector.CharacterCityAnimationState.WheelPose3;
            break;
          case 4:
            key = AnimGraph_SimpleStateSelector.CharacterCityAnimationState.WheelPose4;
            break;
          case 5:
            key = AnimGraph_SimpleStateSelector.CharacterCityAnimationState.WheelPose5;
            break;
          case 6:
            key = AnimGraph_SimpleStateSelector.CharacterCityAnimationState.WheelPose6;
            break;
        }
        AnimGraph_SimpleStateSelector.CityInstance.AnimationControllerEntry animationControllerEntry;
        if (this.animStates.TryGetValue(key, out animationControllerEntry))
        {
          if (this.currentAnimationState != key || !animationControllerEntry.controller.Completed())
            return key;
          this.m_monitor.SetPoseWheel(false);
        }
      }
      return this.m_monitor.HasFlag(AnimatorMonitor.AnimatorState.InRunning) || this.m_monitor.HasFlag(AnimatorMonitor.AnimatorState.InMoving) ? AnimGraph_SimpleStateSelector.CharacterCityAnimationState.Move : AnimGraph_SimpleStateSelector.CharacterCityAnimationState.Idle;
    }

    protected void BlockRunBack()
    {
      this.m_monitor.SetRunBackward(false, 180f);
      this.m_monitor.SetRunBackward(false, -180f);
    }

    protected void BlockBrake() => this.m_monitor.SetInBrake(false);

    protected void BlockDashBrake() => this.m_monitor.SetDashBrake(false);

    protected void BlockRunOrMove()
    {
      this.m_monitor.SetInRunning(false);
      this.m_monitor.SetMovingParameter(false);
    }

    protected void BlockMoveStart() => this.m_monitor.SetInMoveStart(false);

    protected struct AnimationControllerEntry
    {
      public IAnimGraphInstance controller;
      public int port;
      public float transitionTime;
      public Dictionary<AnimGraph_SimpleStateSelector.CharacterCityAnimationState, float> transitionTimes;
      public bool useCustomRunSpd;
      public float customRunSpdMult;
    }
  }
}

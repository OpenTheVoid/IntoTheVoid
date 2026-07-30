// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.AnimGraph_AdditiveAnims
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Character;
using System;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

#nullable disable
namespace TPS.RunTime;

public class AnimGraph_AdditiveAnims : AnimGraphState
{
  public AnimGraph_AdditiveAnims.AdditiveDefinition[] mAdditiveDefs;
  public AnimGraph_AdditiveAnims.AdditiveDefinition[] RiderAdditiveDefs;
  public AnimGraphState mMainState;
  [SerializeField]
  public List<AnimatorMonitor.LayerState> IgnoreLayerStates = new List<AnimatorMonitor.LayerState>();

  [SerializeField]
  public AnimatorMonitor.State State { get; set; }

  [SerializeField]
  public AnimatorMonitor.LayerState LayerState { get; set; }

  public override IAnimGraphInstance CreateInstance(
    IAnimGraphInstance creatorInstance,
    AnimatorMonitor monitor,
    PlayableGraph playableGraph)
  {
    if (monitor is PlayerAnimatorMonitor)
    {
      if (monitor.m_State != this.State)
        return (IAnimGraphInstance) null;
      if (this.LayerState != AnimatorMonitor.LayerState.None && monitor.m_LayerState != this.LayerState)
        return (IAnimGraphInstance) null;
      if (this.IgnoreLayerStates != null && this.IgnoreLayerStates.Contains(monitor.m_LayerState))
        return (IAnimGraphInstance) null;
    }
    return (IAnimGraphInstance) new AnimGraph_AdditiveAnims.Instance(creatorInstance, monitor, playableGraph, this);
  }

  public override string[] GetAnimClipPaths()
  {
    List<string> stringList = new List<string>();
    stringList.AddRange((IEnumerable<string>) this.mMainState.GetAnimClipPaths());
    foreach (AnimGraph_AdditiveAnims.AdditiveDefinition mAdditiveDef in this.mAdditiveDefs)
      stringList.AddRange((IEnumerable<string>) mAdditiveDef.template.GetAnimClipPaths());
    if (this.RiderAdditiveDefs != null)
    {
      foreach (AnimGraph_AdditiveAnims.AdditiveDefinition riderAdditiveDef in this.RiderAdditiveDefs)
        stringList.AddRange((IEnumerable<string>) riderAdditiveDef.template.GetAnimClipPaths());
    }
    return stringList.ToArray();
  }

  public enum AdditiveAnimState
  {
    Land = 0,
    Hit = 10, // 0x0000000A
    Focus = 11, // 0x0000000B
    CombatHit = 12, // 0x0000000C
    Falter = 13, // 0x0000000D
    Brake = 14, // 0x0000000E
    CombatDashBrake = 15, // 0x0000000F
    Pose1 = 100, // 0x00000064
    Wheel = 101, // 0x00000065
  }

  public class AdditiveDefinition
  {
    public float additiveWeight;
    public AnimGraph_AdditiveAnims.AdditiveAnimState animState;
    public AnimGraphState template;
    public float transitionTime = -1f;

    public AnimGraph_AdditiveAnims.AdditiveDefinition Clone()
    {
      return (AnimGraph_AdditiveAnims.AdditiveDefinition) this.MemberwiseClone();
    }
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


    private readonly Dictionary<AnimGraph_AdditiveAnims.AdditiveAnimState, AnimGraph_AdditiveAnims.Instance.AdditiveControllerDefinition> additiveControllers;
    private readonly Dictionary<AnimGraph_AdditiveAnims.AdditiveAnimState, AnimGraph_AdditiveAnims.Instance.AdditiveControllerDefinition> riderAdditiveControllers;
    private readonly IAnimGraphInstance mainStateController;
    private readonly IAnimGraphInstance mCreator;
    private readonly AnimationLayerMixerPlayable mMixer;
    private readonly AnimatorMonitor mMonitor;
    private readonly Dictionary<int, float> portWeightDic;
    private bool dirty;
    public float landVelocity;
    private AnimGraph_AdditiveAnims.Instance.AdditiveControllerDefinition _ctrlLand;
    private AnimGraph_AdditiveAnims.Instance.AdditiveControllerDefinition _ctrlHit;
    private AnimGraph_AdditiveAnims.Instance.AdditiveControllerDefinition _ctrlCombatHit;
    private AnimGraph_AdditiveAnims.Instance.AdditiveControllerDefinition _ctrlFalter;
    private AnimGraph_AdditiveAnims.Instance.AdditiveControllerDefinition _ctrlBrake;
    private AnimGraph_AdditiveAnims.Instance.AdditiveControllerDefinition _ctrlCombatDashBrake;
    private AnimGraph_AdditiveAnims.Instance.AdditiveControllerDefinition _ctrlPose1;
    private AnimGraph_AdditiveAnims.Instance.AdditiveControllerDefinition _ctrlWheel;
    private bool _hasLand;
    private bool _hasHit;
    private bool _hasCombatHit;
    private bool _hasFalter;
    private bool _hasBrake;
    private bool _hasCombatDashBrake;
    private bool _hasPose1;
    private bool _hasWheel;
    private bool _flagInLanding;
    private bool _flagIsHit;
    private bool _flagInCombat;
    private bool _flagIsCombatHit;
    private bool _flagCombatDashBrake;
    private bool _flagPose1;
    private bool _flagWheel;
    private bool _flagInBrake;
    private bool _flagInFalter;
    private AnimatorMonitor.LayerState _lastLayerState;
    private AnimGraph_AdditiveAnims.Instance.EDirtyFlag _playFlag;

    public Instance(
      IAnimGraphInstance creatorInstance,
      AnimatorMonitor monitor,
      PlayableGraph graph,
      AnimGraph_AdditiveAnims settings)
    {
      this.mCreator = creatorInstance;
      this.additiveControllers = new Dictionary<AnimGraph_AdditiveAnims.AdditiveAnimState, AnimGraph_AdditiveAnims.Instance.AdditiveControllerDefinition>();
      this.riderAdditiveControllers = new Dictionary<AnimGraph_AdditiveAnims.AdditiveAnimState, AnimGraph_AdditiveAnims.Instance.AdditiveControllerDefinition>();
      this.portWeightDic = new Dictionary<int, float>();
      this.mMonitor = monitor;
      this.mMixer = AnimationLayerMixerPlayable.Create(graph, 2);
      if (settings.mMainState == null)
        return;
      Playable playable1 = Playable.Null;
      int playablePort = 0;
      this.mainStateController = settings.mMainState.CreateInstance(creatorInstance, monitor, graph);
      if (this.mainStateController == null)
        return;
      this.mainStateController.GetPlayableOutput(0, ref playable1, ref playablePort);
      PlayableExtensions.AddInput<AnimationLayerMixerPlayable, Playable>(this.mMixer, playable1, 0, 1f);
      for (int index = 0; index < settings.mAdditiveDefs.Length; ++index)
      {
        AnimGraph_AdditiveAnims.AdditiveDefinition mAdditiveDef = settings.mAdditiveDefs[index];
        if (mAdditiveDef != null && mAdditiveDef.template != null)
        {
          IAnimGraphInstance instance = mAdditiveDef.template.CreateInstance(creatorInstance, monitor, graph);
          if (instance != null)
          {
            Playable playable2 = Playable.Null;
            playablePort = 0;
            instance.GetPlayableOutput(0, ref playable2, ref playablePort);
            int num = PlayableExtensions.AddInput<AnimationLayerMixerPlayable, Playable>(this.mMixer, playable2, 0);
            this.additiveControllers.Add(mAdditiveDef.animState, new AnimGraph_AdditiveAnims.Instance.AdditiveControllerDefinition(mAdditiveDef.animState, num, instance, mAdditiveDef.additiveWeight, mAdditiveDef.transitionTime));
            this.portWeightDic[num] = 0.0f;
            this.mMixer.SetLayerAdditive((uint) num, true);
          }
        }
      }
      if (settings.RiderAdditiveDefs != null)
      {
        for (int index = 0; index < settings.RiderAdditiveDefs.Length; ++index)
        {
          AnimGraph_AdditiveAnims.AdditiveDefinition riderAdditiveDef = settings.RiderAdditiveDefs[index];
          if (riderAdditiveDef != null && riderAdditiveDef.template != null)
          {
            IAnimGraphInstance instance = riderAdditiveDef.template.CreateInstance(creatorInstance, monitor, graph);
            if (instance != null)
            {
              Playable playable3 = Playable.Null;
              playablePort = 0;
              instance.GetPlayableOutput(0, ref playable3, ref playablePort);
              int num = PlayableExtensions.AddInput<AnimationLayerMixerPlayable, Playable>(this.mMixer, playable3, 0);
              this.riderAdditiveControllers.Add(riderAdditiveDef.animState, new AnimGraph_AdditiveAnims.Instance.AdditiveControllerDefinition(riderAdditiveDef.animState, num, instance, riderAdditiveDef.additiveWeight, riderAdditiveDef.transitionTime));
              this.portWeightDic[num] = 0.0f;
              this.mMixer.SetLayerAdditive((uint) num, true);
            }
          }
        }
      }
      this.UpdateCachedControllers();
      this._lastLayerState = monitor.m_LayerState;
      if (monitor.BeUnit == null)
        return;
      Opsive.Shared.Events.EventHandler.RegisterEvent<AnimGraph_AdditiveAnims.AdditiveAnimState, float>((object) monitor.BeUnit, "AnimGraphAdditiveSetSpeed", new Action<AnimGraph_AdditiveAnims.AdditiveAnimState, float>(this.SetPortSpeed));
    }

    public void Pause()
    {
    }

    public void Resume()
    {
    }

    public SkillVisualDefinition[] GetSkillVisuals() => this.mCreator.GetSkillVisuals();

    public void Shutdown()
    {
      if (this.mMonitor.BeUnit != null)
        Opsive.Shared.Events.EventHandler.UnregisterEvent<AnimGraph_AdditiveAnims.AdditiveAnimState, float>((object) this.mMonitor.BeUnit, "AnimGraphAdditiveSetSpeed", new Action<AnimGraph_AdditiveAnims.AdditiveAnimState, float>(this.SetPortSpeed));
      this.mainStateController?.Shutdown();
      foreach (KeyValuePair<AnimGraph_AdditiveAnims.AdditiveAnimState, AnimGraph_AdditiveAnims.Instance.AdditiveControllerDefinition> additiveController in this.additiveControllers)
        additiveController.Value.controller?.Shutdown();
      foreach (KeyValuePair<AnimGraph_AdditiveAnims.AdditiveAnimState, AnimGraph_AdditiveAnims.Instance.AdditiveControllerDefinition> additiveController in this.riderAdditiveControllers)
        additiveController.Value.controller?.Shutdown();
    }

    public void SetPlayableInput(int portId, Playable playable, int playablePort)
    {
    }

    public void GetPlayableOutput(int portId, ref Playable playable, ref int playablePort)
    {
      playable = (Playable) this.mMixer;
      playablePort = 0;
    }

    public void SetTime(float time)
    {
      PlayableExtensions.SetTime<AnimationLayerMixerPlayable>(this.mMixer, (double) time);
    }

    public void Update(float deltaTime)
    {
      if (this._lastLayerState != this.mMonitor.m_LayerState)
      {
        this.ResetAllWeights();
        this._lastLayerState = this.mMonitor.m_LayerState;
        this.UpdateCachedControllers();
      }
      this._flagInLanding = this.HasFlag(AnimatorMonitor.AnimatorState.InLanding);
      this._flagIsHit = this.HasFlag(AnimatorMonitor.AnimatorState.IsHit);
      this._flagInCombat = this.HasFlag(AnimatorMonitor.AnimatorState.InCombat);
      this._flagIsCombatHit = this.HasFlag(AnimatorMonitor.AnimatorState.IsCombatHit);
      this._flagCombatDashBrake = this.HasFlag(AnimatorMonitor.AnimatorState.CombatDashBrake);
      this._flagPose1 = this.HasFlag(AnimatorMonitor.AnimatorState.Pose1);
      this._flagWheel = this.HasFlag(AnimatorMonitor.AnimatorState.Wheel);
      this._flagInBrake = this.HasFlag(AnimatorMonitor.AnimatorState.InBrake);
      this._flagInFalter = this.HasFlag(AnimatorMonitor.AnimatorState.InFalter);
      this.UpdateAdditiveController(deltaTime);
      this.mainStateController?.Update(deltaTime);
    }

    public void SetSpeed(float speed)
    {
    }

    public bool Completed() => throw new NotImplementedException();

    public bool HasFlag(AnimGraph_AdditiveAnims.Instance.EDirtyFlag flag)
    {
      return (this._playFlag & flag) != 0;
    }

    public void AddFlag(AnimGraph_AdditiveAnims.Instance.EDirtyFlag flag) => this._playFlag |= flag;

    public void RemoveFlag(AnimGraph_AdditiveAnims.Instance.EDirtyFlag flag)
    {
      this._playFlag &= ~flag;
    }

    private void UpdateAdditiveController(float deltaTime)
    {
      if (this.additiveControllers.Count <= 0)
        return;
      this.Anim_Land();
      this.Anim_Hit();
      this.Anim_CombatHit();
      this.Anim_Falter();
      this.Anim_Brake();
      this.Anim_CombatDashBrake();
      this.Anim_Pose1(deltaTime);
      this.Anim_PoseWheel(deltaTime);
    }

    private void Anim_Land() => this._Anim_Land();

    private void Anim_Pose1(float deltaTime)
    {
      if (!this._hasPose1)
        return;
      AnimGraph_AdditiveAnims.Instance.AdditiveControllerDefinition ctrlPose1 = this._ctrlPose1;
      if (this._flagPose1)
      {
        this.AddFlag(AnimGraph_AdditiveAnims.Instance.EDirtyFlag.Pose1);
        ctrlPose1.controller.Update(deltaTime);
        this.SetInputWeight(ctrlPose1.port, ctrlPose1.weight);
      }
      else
      {
        if (!this.HasFlag(AnimGraph_AdditiveAnims.Instance.EDirtyFlag.Pose1))
          return;
        this.RemoveFlag(AnimGraph_AdditiveAnims.Instance.EDirtyFlag.Pose1);
        ctrlPose1.controller.SetTime(0.0f);
        this.SetInputWeight(ctrlPose1.port, 0.0f);
      }
    }

    private void Anim_PoseWheel(float deltaTime)
    {
      if (!this._hasWheel)
        return;
      AnimGraph_AdditiveAnims.Instance.AdditiveControllerDefinition ctrlWheel = this._ctrlWheel;
      if (this._flagWheel)
      {
        this.AddFlag(AnimGraph_AdditiveAnims.Instance.EDirtyFlag.Wheel);
        ctrlWheel.controller.Update(deltaTime);
        this.SetInputWeight(ctrlWheel.port, ctrlWheel.weight);
      }
      else
      {
        if (!this.HasFlag(AnimGraph_AdditiveAnims.Instance.EDirtyFlag.Wheel))
          return;
        this.RemoveFlag(AnimGraph_AdditiveAnims.Instance.EDirtyFlag.Wheel);
        ctrlWheel.controller.SetTime(0.0f);
        this.SetInputWeight(ctrlWheel.port, 0.0f);
      }
    }

    private void Anim_Brake()
    {
      if (!this._hasBrake)
        return;
      AnimGraph_AdditiveAnims.Instance.AdditiveControllerDefinition ctrlBrake = this._ctrlBrake;
      if (this._flagInBrake)
      {
        if (!this.HasFlag(AnimGraph_AdditiveAnims.Instance.EDirtyFlag.Brake))
          ctrlBrake.controller.SetTime(0.0f);
        this.AddFlag(AnimGraph_AdditiveAnims.Instance.EDirtyFlag.Brake);
        this.SetInputWeight(ctrlBrake.port, ctrlBrake.weight);
      }
      else
      {
        if (!this.HasFlag(AnimGraph_AdditiveAnims.Instance.EDirtyFlag.Brake))
          return;
        ctrlBrake.controller.SetTime(0.0f);
        this.SetInputWeight(ctrlBrake.port, 0.0f);
        this.RemoveFlag(AnimGraph_AdditiveAnims.Instance.EDirtyFlag.Brake);
      }
    }

    private void Anim_Falter()
    {
      if (!this._hasFalter)
        return;
      AnimGraph_AdditiveAnims.Instance.AdditiveControllerDefinition ctrlFalter = this._ctrlFalter;
      if (this._flagInFalter)
      {
        if (this.HasFlag(AnimGraph_AdditiveAnims.Instance.EDirtyFlag.Hit))
        {
          this.SetInputWeight(ctrlFalter.port, 0.0f);
          this.RemoveFlag(AnimGraph_AdditiveAnims.Instance.EDirtyFlag.Hit);
        }
        if (!this.HasFlag(AnimGraph_AdditiveAnims.Instance.EDirtyFlag.Falter))
          ctrlFalter.controller.SetTime(0.0f);
        this.AddFlag(AnimGraph_AdditiveAnims.Instance.EDirtyFlag.Falter);
        this.SetInputWeight(ctrlFalter.port, ctrlFalter.weight);
      }
      else
      {
        if (!this.HasFlag(AnimGraph_AdditiveAnims.Instance.EDirtyFlag.Falter))
          return;
        this.RemoveFlag(AnimGraph_AdditiveAnims.Instance.EDirtyFlag.Falter);
        ctrlFalter.controller.SetTime(0.0f);
        this.SetInputWeight(ctrlFalter.port, 0.0f);
      }
    }

    private void SetInputWeight(int port, float weight)
    {
      float b;
      if (!this.portWeightDic.TryGetValue(port, out b) || Mathf.Approximately(weight, b))
        return;
      PlayableExtensions.SetInputWeight<AnimationLayerMixerPlayable>(this.mMixer, port, weight);
      this.portWeightDic[port] = weight;
    }

    private void Anim_CombatHit()
    {
      if (!this._hasCombatHit)
        return;
      AnimGraph_AdditiveAnims.Instance.AdditiveControllerDefinition ctrlCombatHit = this._ctrlCombatHit;
      if (this._flagIsCombatHit && this._flagInCombat)
      {
        this.SetInputWeight(ctrlCombatHit.port, ctrlCombatHit.weight);
        ctrlCombatHit.controller.SetTime(0.0f);
        this.mMonitor.SetHit(false, true);
        this.AddFlag(AnimGraph_AdditiveAnims.Instance.EDirtyFlag.CombatHit);
      }
      if (!this.HasFlag(AnimGraph_AdditiveAnims.Instance.EDirtyFlag.CombatHit) || !ctrlCombatHit.controller.Completed())
        return;
      this.RemoveFlag(AnimGraph_AdditiveAnims.Instance.EDirtyFlag.CombatHit);
      this.SetInputWeight(ctrlCombatHit.port, 0.0f);
    }

    private void Anim_CombatDashBrake()
    {
      if (!this._hasCombatDashBrake)
        return;
      AnimGraph_AdditiveAnims.Instance.AdditiveControllerDefinition ctrlCombatDashBrake = this._ctrlCombatDashBrake;
      if (this._flagCombatDashBrake)
      {
        this.AddFlag(AnimGraph_AdditiveAnims.Instance.EDirtyFlag.CombatDashBrake);
        this.SetInputWeight(ctrlCombatDashBrake.port, ctrlCombatDashBrake.weight);
        ctrlCombatDashBrake.controller.SetTime(0.0f);
        this.mMonitor.SetCombatDashBrake(false);
      }
      if (!this.HasFlag(AnimGraph_AdditiveAnims.Instance.EDirtyFlag.CombatDashBrake) || !ctrlCombatDashBrake.controller.Completed())
        return;
      this.RemoveFlag(AnimGraph_AdditiveAnims.Instance.EDirtyFlag.CombatDashBrake);
      this.SetInputWeight(ctrlCombatDashBrake.port, 0.0f);
    }

    private void Anim_Hit()
    {
      if (!this._hasHit)
        return;
      AnimGraph_AdditiveAnims.Instance.AdditiveControllerDefinition ctrlHit = this._ctrlHit;
      if (this._flagInFalter)
      {
        if (!this.HasFlag(AnimGraph_AdditiveAnims.Instance.EDirtyFlag.Hit))
          return;
        this.SetInputWeight(ctrlHit.port, 0.0f);
        this.RemoveFlag(AnimGraph_AdditiveAnims.Instance.EDirtyFlag.Hit);
      }
      else
      {
        if (this._flagIsHit && !this._flagInCombat)
        {
          float weight = math.min(1f, ctrlHit.weight + this.mMonitor.HitWeight);
          this.SetInputWeight(ctrlHit.port, weight);
          ctrlHit.controller.SetTime(0.0f);
          this.mMonitor.SetHit(false);
          this.AddFlag(AnimGraph_AdditiveAnims.Instance.EDirtyFlag.Hit);
        }
        if (!this.HasFlag(AnimGraph_AdditiveAnims.Instance.EDirtyFlag.Hit) || !ctrlHit.controller.Completed())
          return;
        this.SetInputWeight(ctrlHit.port, 0.0f);
        this.RemoveFlag(AnimGraph_AdditiveAnims.Instance.EDirtyFlag.Hit);
      }
    }

    private bool IsPlaying(
      AnimGraph_AdditiveAnims.AdditiveAnimState animState)
    {
      AnimGraph_AdditiveAnims.Instance.AdditiveControllerDefinition controllerDefinition;
      float num;
      return this.TryGetAdditiveAnimControl(animState, out controllerDefinition) && this.portWeightDic.TryGetValue(controllerDefinition.port, out num) && (double) num != 0.0;
    }

    private void _Anim_Land()
    {
      if (!this._hasLand)
        return;
      AnimGraph_AdditiveAnims.Instance.AdditiveControllerDefinition ctrlLand = this._ctrlLand;
      if (this._flagInLanding)
      {
        this.AddFlag(AnimGraph_AdditiveAnims.Instance.EDirtyFlag.Land);
        if ((double) ctrlLand.transitionTime != -1.0)
        {
          float num;
          if (this.portWeightDic.TryGetValue(ctrlLand.port, out num) && (double) num == 0.0)
            ctrlLand.controller.SetTime(0.0f);
          float weight = Mathf.SmoothDamp(PlayableExtensions.GetInputWeight<AnimationLayerMixerPlayable>(this.mMixer, ctrlLand.port), ctrlLand.weight, ref this.landVelocity, ctrlLand.transitionTime);
          this.SetInputWeight(ctrlLand.port, weight);
        }
        else
        {
          this.SetInputWeight(ctrlLand.port, ctrlLand.weight);
          ctrlLand.controller.SetTime(0.0f);
          this.mMonitor.SetFallLand(false);
        }
      }
      if (!this.HasFlag(AnimGraph_AdditiveAnims.Instance.EDirtyFlag.Land) || !ctrlLand.controller.Completed())
        return;
      this.SetInputWeight(ctrlLand.port, 0.0f);
      this.mMonitor.SetFallLand(false);
      this.RemoveFlag(AnimGraph_AdditiveAnims.Instance.EDirtyFlag.Land);
    }

    private void UpdateCachedControllers()
    {
      this._hasLand = this.TryGetAdditiveAnimControl(AnimGraph_AdditiveAnims.AdditiveAnimState.Land, out this._ctrlLand);
      this._hasHit = this.TryGetAdditiveAnimControl(AnimGraph_AdditiveAnims.AdditiveAnimState.Hit, out this._ctrlHit);
      this._hasCombatHit = this.TryGetAdditiveAnimControl(AnimGraph_AdditiveAnims.AdditiveAnimState.CombatHit, out this._ctrlCombatHit);
      this._hasFalter = this.TryGetAdditiveAnimControl(AnimGraph_AdditiveAnims.AdditiveAnimState.Falter, out this._ctrlFalter);
      this._hasBrake = this.TryGetAdditiveAnimControl(AnimGraph_AdditiveAnims.AdditiveAnimState.Brake, out this._ctrlBrake);
      this._hasCombatDashBrake = this.TryGetAdditiveAnimControl(AnimGraph_AdditiveAnims.AdditiveAnimState.CombatDashBrake, out this._ctrlCombatDashBrake);
      this._hasPose1 = this.TryGetAdditiveAnimControl(AnimGraph_AdditiveAnims.AdditiveAnimState.Pose1, out this._ctrlPose1);
      this._hasWheel = this.TryGetAdditiveAnimControl(AnimGraph_AdditiveAnims.AdditiveAnimState.Wheel, out this._ctrlWheel);
    }

    private void ResetAllWeights()
    {
      foreach (int port in new List<int>((IEnumerable<int>) this.portWeightDic.Keys))
        this.SetInputWeight(port, 0.0f);
    }

    private bool TryGetAdditiveAnimControl(
      AnimGraph_AdditiveAnims.AdditiveAnimState state,
      out AnimGraph_AdditiveAnims.Instance.AdditiveControllerDefinition controllerDefinition)
    {
      return this.mMonitor.m_LayerState == AnimatorMonitor.LayerState.Rider && this.riderAdditiveControllers.TryGetValue(state, out controllerDefinition) || this.additiveControllers.TryGetValue(state, out controllerDefinition);
    }

    private bool HasFlag(AnimatorMonitor.AnimatorState flag) => this.mMonitor.HasFlag(flag);

    private void SetPortSpeed(AnimGraph_AdditiveAnims.AdditiveAnimState state, float speed)
    {
      AnimGraph_AdditiveAnims.Instance.AdditiveControllerDefinition controllerDefinition;
      if (this.additiveControllers.TryGetValue(state, out controllerDefinition))
        controllerDefinition.controller.SetSpeed(speed);
      if (!this.riderAdditiveControllers.TryGetValue(state, out controllerDefinition))
        return;
      controllerDefinition.controller.SetSpeed(speed);
    }

    public enum EDirtyFlag
    {
      None = 0,
      Land = 1,
      Hit = 2,
      CombatHit = 4,
      Falter = 8,
      Brake = 16, // 0x00000010
      CombatDashBrake = 32, // 0x00000020
      Pose1 = 64, // 0x00000040
      Wheel = 128, // 0x00000080
    }

    public struct AdditiveControllerDefinition(
      AnimGraph_AdditiveAnims.AdditiveAnimState state,
      int port,
      IAnimGraphInstance controller,
      float weight,
      float transitionTime)
    {
      public AnimGraph_AdditiveAnims.AdditiveAnimState state = state;
      public readonly int port = port;
      public readonly float weight = weight;
      public readonly float transitionTime = transitionTime;
      public readonly IAnimGraphInstance controller = controller;
    }
  }
}

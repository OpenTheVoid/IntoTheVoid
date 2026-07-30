// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.MixSwitchStateNode
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Character.Abilities;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

#nullable disable
namespace TPS.RunTime;

public struct MixSwitchStateNode : ISkillNode, IWeightableNode
{
  private ISkillNode _mCurrentSkillNode;
  private ISkillNode[] _mRiderSkillNodes;
  private ISkillNode[] _mSkillNodes;
  private AnimationMixerPlayable _parent;
  private AnimationMixerPlayable _mixer;
  private SimpleTransition<AnimationMixerPlayable> _mStateTransition;
  private float _blendTimer;
  private AnimatorMonitor _monitor;
  private int _port;
  private float _blendVelocity;

  public AvatarMask SkillMask { get; set; }

  public bool IsAdditive { get; set; }

  public int Port { get; set; }

  public void Init(
    AnimationMixerPlayable mixer,
    SwitchAnimPlayableData[] apds,
    int skillId,
    AnimatorMonitor monitor,
    int totalFrames,
    float blendTimer)
  {
    this._monitor = monitor;
    this._blendTimer = blendTimer;
    this._blendVelocity = (double) this._blendTimer != 0.0 ? 1f / this._blendTimer : 999f;
    this._parent = mixer;
    this._mSkillNodes = new ISkillNode[apds.Length];
    int[] numArray = new int[apds.Length];
    this._mixer = AnimationMixerPlayable.Create(PlayableExtensions.GetGraph<AnimationMixerPlayable>(mixer));
    this._port = PlayableExtensions.AddInput<AnimationMixerPlayable, AnimationMixerPlayable>(mixer, this._mixer, 0, 1f);
    for (int index = 0; index < apds.Length; ++index)
    {
      StateBlendNode stateBlendNode = new StateBlendNode();
      stateBlendNode.Init(this._mixer, apds[index], skillId, monitor, totalFrames);
      this._mSkillNodes[index] = (ISkillNode) stateBlendNode;
      numArray[index] = stateBlendNode.Port;
    }
    this._mStateTransition = new SimpleTransition<AnimationMixerPlayable>(this._mixer, numArray);
  }

  public void Update(float frame, float clipTime)
  {
    if (this._mCurrentSkillNode == null)
      return;
    this._mStateTransition.UpdateWhenZeroReset(this._mCurrentSkillNode.Port, clipTime, this._blendVelocity);
    this._mCurrentSkillNode.Update(frame, clipTime);
    if ((Object) this._mCurrentSkillNode.SkillMask == (Object) null)
    {
      if ((double) PlayableExtensions.GetInputWeight<AnimationMixerPlayable>(this._mixer, this._mCurrentSkillNode.Port) < 1.0)
        return;
      this.SkillMask = AnimStateController.EmptyMask;
    }
    else
      this.SkillMask = this._mCurrentSkillNode.SkillMask;
  }

  public float GetAnimDuration()
  {
    ISkillNode currentSkillNode = this._mCurrentSkillNode;
    return currentSkillNode == null ? 1f : currentSkillNode.GetAnimDuration();
  }

  public void SetWeight(float weight)
  {
    PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this._parent, this._port, weight);
  }

  public ISkillNode SelectSkillNode()
  {
    this._mCurrentSkillNode = this._SelectSkillNode();
    this.IsAdditive = this._mCurrentSkillNode.IsAdditive;
    return (ISkillNode) this;
  }

  private ISkillNode _SelectSkillNode()
  {
    ISkillNode selectSkillNode1;
    if (this.SpecialLayerCheck(out selectSkillNode1))
      return selectSkillNode1;
    ISkillNode selectSkillNode2;
    return this.NormalLayerCheck(out selectSkillNode2) ? selectSkillNode2 : this._mSkillNodes[0];
  }

  private bool SpecialLayerCheck(out ISkillNode selectSkillNode)
  {
    if (this._mSkillNodes == null)
    {
      selectSkillNode = (ISkillNode) null;
      return false;
    }
    for (int index = 0; index < this._mSkillNodes.Length; ++index)
    {
      StateBlendNode stateBlendNode = this._mSkillNodes[index] is StateBlendNode ? (StateBlendNode) this._mSkillNodes[index] : new StateBlendNode();
      if (stateBlendNode.State != SwitchState.Normal)
      {
        if (stateBlendNode.LayerState == AnimatorMonitor.LayerState.None)
        {
          if (stateBlendNode.State == SwitchState.Normal)
            continue;
        }
        else if (stateBlendNode.LayerState != this._monitor.m_LayerState)
          continue;
        SwitchState state = stateBlendNode.State;
        if ((uint) state <= 40U)
        {
          if ((uint) state <= 20U)
          {
            switch (state)
            {
              case SwitchState.Idle:
                if (!this._monitor.HasFlag(AnimatorMonitor.AnimatorState.InRunning) && !this._monitor.HasFlag(AnimatorMonitor.AnimatorState.InFall) && !this._monitor.HasFlag(AnimatorMonitor.AnimatorState.InMoving) && !this._monitor.HasFlag(AnimatorMonitor.AnimatorState.InMoveStart) && !this._monitor.HasFlag(AnimatorMonitor.AnimatorState.InFly) && !this._monitor.HasFlag(AnimatorMonitor.AnimatorState.InJump) && !this._monitor.HasFlag(AnimatorMonitor.AnimatorState.Dash))
                {
                  selectSkillNode = (ISkillNode) stateBlendNode;
                  return true;
                }
                continue;
              case SwitchState.Run:
                if (this._monitor.HasFlag(AnimatorMonitor.AnimatorState.InRunning))
                {
                  selectSkillNode = (ISkillNode) stateBlendNode;
                  return true;
                }
                continue;
            }
          }
          else
          {
            switch (state)
            {
              case SwitchState.Aim:
                if (this._monitor.HasFlag(AnimatorMonitor.AnimatorState.InAim))
                {
                  selectSkillNode = (ISkillNode) stateBlendNode;
                  return true;
                }
                continue;
              case SwitchState.Combat:
                if (this._monitor.HasFlag(AnimatorMonitor.AnimatorState.InCombat))
                {
                  selectSkillNode = (ISkillNode) stateBlendNode;
                  return true;
                }
                continue;
            }
          }
        }
        else if ((uint) state <= 60U)
        {
          switch (state)
          {
            case SwitchState.Fly:
              if (this._monitor.HasFlag(AnimatorMonitor.AnimatorState.InFly))
              {
                selectSkillNode = (ISkillNode) stateBlendNode;
                return true;
              }
              continue;
            case SwitchState.Focus:
              if (this._monitor.HasFlag(AnimatorMonitor.AnimatorState.IsFocus))
              {
                selectSkillNode = (ISkillNode) stateBlendNode;
                return true;
              }
              continue;
          }
        }
        else
        {
          switch (state)
          {
            case SwitchState.FocusMove:
              if (this._monitor.HasFlag(AnimatorMonitor.AnimatorState.IsFocus) && (this._monitor.HasFlag(AnimatorMonitor.AnimatorState.InRunning) || this._monitor.HasFlag(AnimatorMonitor.AnimatorState.InMoving)))
              {
                selectSkillNode = (ISkillNode) stateBlendNode;
                return true;
              }
              continue;
            case SwitchState.NoOtherSkillIdle:
              if (!this._monitor.HasFlag(AnimatorMonitor.AnimatorState.InRunning) && !this._monitor.HasFlag(AnimatorMonitor.AnimatorState.InFall) && !this._monitor.HasFlag(AnimatorMonitor.AnimatorState.InMoving) && !this._monitor.HasFlag(AnimatorMonitor.AnimatorState.InMoveStart) && !this._monitor.HasFlag(AnimatorMonitor.AnimatorState.InFly) && !this._monitor.HasFlag(AnimatorMonitor.AnimatorState.InJump) && !this._monitor.HasFlag(AnimatorMonitor.AnimatorState.Dash))
              {
                if (!this._monitor.IsRunningSkill)
                {
                  selectSkillNode = (ISkillNode) stateBlendNode;
                  return true;
                }
                if (this._monitor.RunningSkillData.Count == 1)
                {
                  selectSkillNode = (ISkillNode) stateBlendNode;
                  return true;
                }
                continue;
              }
              continue;
            case SwitchState.NoOtherSkill:
              if (!this._monitor.IsRunningSkill)
              {
                selectSkillNode = (ISkillNode) stateBlendNode;
                return true;
              }
              if (this._monitor.RunningSkillData.Count == 1)
              {
                selectSkillNode = (ISkillNode) stateBlendNode;
                return true;
              }
              continue;
            case SwitchState.WithFire:
              if (this._monitor.RunningSkillData.Count == 1)
              {
                selectSkillNode = (ISkillNode) stateBlendNode;
                return true;
              }
              if (this._monitor.RunningSkillData.Count == 2)
              {
                SkillAbility skillAbility = this._monitor.BeUnit is CharacterUnit beUnit ? beUnit.GetSkillAbility(SkillIndex.Skill_N) : (SkillAbility) null;
                if (skillAbility != null && skillAbility.IsActive)
                {
                  selectSkillNode = (ISkillNode) stateBlendNode;
                  return true;
                }
                continue;
              }
              continue;
            case SwitchState.Combat2:
              if (this._monitor.HasFlag(AnimatorMonitor.AnimatorState.Combat2))
              {
                selectSkillNode = (ISkillNode) stateBlendNode;
                return true;
              }
              continue;
          }
        }
        LogManager.LogError($"未实现{stateBlendNode.State}");
        selectSkillNode = (ISkillNode) stateBlendNode;
        return true;
      }
    }
    selectSkillNode = (ISkillNode) null;
    return false;
  }

  private bool NormalLayerCheck(out ISkillNode selectSkillNode)
  {
    for (int index = 0; index < this._mSkillNodes.Length; ++index)
    {
      StateBlendNode stateBlendNode = this._mSkillNodes[index] is StateBlendNode ? (StateBlendNode) this._mSkillNodes[index] : new StateBlendNode();
      if ((stateBlendNode.LayerState == AnimatorMonitor.LayerState.None || stateBlendNode.LayerState == this._monitor.m_LayerState) && stateBlendNode.State == SwitchState.Normal)
      {
        selectSkillNode = (ISkillNode) stateBlendNode;
        return true;
      }
    }
    selectSkillNode = (ISkillNode) null;
    return false;
  }
}

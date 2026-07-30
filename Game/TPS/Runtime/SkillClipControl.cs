// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SkillClipControl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using Opsive.UltimateCharacterController.Input;
using System;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

#nullable disable
namespace TPS.RunTime;

public class SkillClipControl
{
  private ISkillNode[] _skillNodes;
  private AnimationMixerPlayable _mixer;
  private ISkillNode _currentNode;
  private ISkillNode _lastNode;
  private readonly SkillAnimationDefinition.ClipSelectionMethod _selectionMethod;
  private readonly AnimatorMonitor _monitor;
  private readonly float _loopSpeed;
  private readonly bool _loop;
  private int _clipIndex;
  private float _combatMixerWeight;
  private float _combatMixerSwitchVelocity;
  private float _blendTimer;
  private UltimateCharacterLocomotion _locomotion;
  private PlayerInput _playerInput;
  private int _playCount = -1;
  private float[] _nodeWeights;
  private int _skillID;

  public int ClipBlendIn { get; set; }

  public int ClipBlendOut { get; set; }

  public int ClipStartFrame { get; set; }

  public int ClipTotalFrame { get; set; }

  public int ClipEndFrame => this.ClipStartFrame + this.ClipTotalFrame;

  public SkillClipControl(
    int skillId,
    SkillAnimationDefinition animDef,
    AnimationMixerPlayable parentMixer,
    AnimatorMonitor monitor)
  {
    this._monitor = monitor;
    this._skillID = skillId;
    this._loopSpeed = Mathf.Max(animDef.LoopSpeed, 0.0f);
    this._loop = animDef.Loop;
    this._blendTimer = animDef.BlendTimer;
    this._selectionMethod = animDef.SelectionMehod;
    this._mixer = parentMixer;
    if (this._selectionMethod == SkillAnimationDefinition.ClipSelectionMethod.CreatorRealTime8Dir)
    {
      UltimateCharacterLocomotionHandler component = monitor.BeUnit?.OriginalCreator?.beObject?.GetComponent<UltimateCharacterLocomotionHandler>();
      if ((UnityEngine.Object) component != (UnityEngine.Object) null)
        this._playerInput = component.getPlayerInput;
    }
    else
      this.InitializeComponents(monitor.gameObject);
    this.InitializeClipProperties(animDef);
    this.InitializeSkillNodes(skillId, animDef, parentMixer);
  }

  private void InitializeComponents(GameObject target)
  {
    this._locomotion = target.GetComponent<UltimateCharacterLocomotion>();
    UltimateCharacterLocomotionHandler component = target.GetComponent<UltimateCharacterLocomotionHandler>();
    if (!((UnityEngine.Object) component != (UnityEngine.Object) null))
      return;
    this._playerInput = component.getPlayerInput;
  }

  private void InitializeClipProperties(SkillAnimationDefinition animDef)
  {
    this.ClipStartFrame = animDef.StartFrame;
    this.ClipTotalFrame = animDef.TotalFrame;
    this.ClipBlendIn = animDef.BlendIn;
    this.ClipBlendOut = animDef.BlendOut;
  }

  private void InitializeSkillNodes(
    int skillId,
    SkillAnimationDefinition animDef,
    AnimationMixerPlayable parentMixer)
  {
    (this._skillNodes, this._currentNode) = new SkillNodeCreator(parentMixer, this._monitor, skillId, animDef.TotalFrame, this._blendTimer).CreateNodes(animDef, this._selectionMethod);
    if (this._skillNodes == null)
      return;
    this._nodeWeights = new float[this._skillNodes.Length];
    Array.Fill<float>(this._nodeWeights, -1f);
  }

  public void UpdateClip(
    float skillFrame,
    int playCount,
    bool setParentWeight,
    ref SkillClipLogicNode clipNode)
  {
    if (!this.IsFrameInRange(skillFrame))
    {
      this.HandleOutOfRange(playCount);
    }
    else
    {
      this.UpdateCurrentNode(playCount);
      this.UpdateAnimationState(skillFrame, setParentWeight, ref clipNode);
    }
  }

  private bool IsFrameInRange(float skillFrame)
  {
    return (double) skillFrame >= (double) this.ClipStartFrame && (double) skillFrame <= (double) this.ClipEndFrame;
  }

  private void HandleOutOfRange(int playCount) => this.SetWeight(0.0f);

  private void UpdateCurrentNode(int playCount)
  {
    if (this.ShouldResetPlayCount())
    {
      if (playCount == this._playCount)
        return;
      this._playCount = playCount;
      this._currentNode = this.SelectSkillNode();
    }
    else
    {
      this._playCount = playCount;
      this._currentNode = this.SelectSkillNode();
    }
  }

  private bool ShouldResetPlayCount()
  {
    bool flag;
    switch (this._selectionMethod)
    {
      case SkillAnimationDefinition.ClipSelectionMethod.Sequential:
      case SkillAnimationDefinition.ClipSelectionMethod.Random:
      case SkillAnimationDefinition.ClipSelectionMethod.Input8Dir:
      case SkillAnimationDefinition.ClipSelectionMethod.RealTime8Dir:
      case SkillAnimationDefinition.ClipSelectionMethod.CharacterRealTime8Dir:
      case SkillAnimationDefinition.ClipSelectionMethod.RawSwitchState:
      case SkillAnimationDefinition.ClipSelectionMethod.CreatorRealTime8Dir:
        flag = true;
        break;
      default:
        flag = false;
        break;
    }
    return flag;
  }

  private void UpdateAnimationState(
    float skillFrame,
    bool setParentWeight,
    ref SkillClipLogicNode clipNode)
  {
    float clipFrame = skillFrame - (float) this.ClipStartFrame;
    float blendWeight = this.CalculateBlendWeight();
    float clipWeight = this.CalculateClipWeight(clipFrame) * blendWeight;
    this.UpdateNodeTimers(clipFrame);
    this.UpdateClipNode(ref clipNode, clipWeight, setParentWeight);
  }

  private float CalculateBlendWeight()
  {
    float blendWeight;
    switch (this._selectionMethod)
    {
      case SkillAnimationDefinition.ClipSelectionMethod.RealTime8Dir:
        blendWeight = (this._currentNode is BlendMixNode ? (BlendMixNode) this._currentNode : new BlendMixNode()).TryStartRealTime8Dir(ref this._currentNode);
        break;
      case SkillAnimationDefinition.ClipSelectionMethod.MoveState:
        blendWeight = this.CalculateMoveStateBlend();
        break;
      default:
        blendWeight = 1f;
        break;
    }
    return blendWeight;
  }

  private float CalculateMoveStateBlend()
  {
    int? port1 = this._lastNode?.Port;
    int port2 = this._currentNode.Port;
    if (!((port1 ?? default) == port2 & port1.HasValue))
    {
      this._combatMixerWeight = 0.0f;
      this._lastNode = this._currentNode;
    }
    return (double) this._blendTimer <= 0.0 ? 1f : Mathf.SmoothDamp(this._combatMixerWeight, 1f, ref this._combatMixerSwitchVelocity, this._blendTimer);
  }

  private ISkillNode SelectSkillNode()
  {
    ISkillNode skillNode;
    switch (this._selectionMethod)
    {
      case SkillAnimationDefinition.ClipSelectionMethod.Sequential:
        skillNode = this.SelectSequentialNode();
        break;
      case SkillAnimationDefinition.ClipSelectionMethod.Random:
        skillNode = this.SelectRandomNode();
        break;
      case SkillAnimationDefinition.ClipSelectionMethod.Input8Dir:
        UltimateCharacterLocomotion locomotion = this._locomotion;
        skillNode = this.Select8DirNode(locomotion != null ? locomotion.RawInputVector : Vector2.zero);
        break;
      case SkillAnimationDefinition.ClipSelectionMethod.RealTime8Dir:
        skillNode = this.Select8DirNode(this.GetPlayerInputVector());
        break;
      case SkillAnimationDefinition.ClipSelectionMethod.CharacterRealTime8Dir:
        skillNode = this.Select8DirNode(this.GetCharacterInputVector());
        break;
      case SkillAnimationDefinition.ClipSelectionMethod.MoveState:
        skillNode = this.SelectMoveStateNode();
        break;
      case SkillAnimationDefinition.ClipSelectionMethod.FocusState:
        skillNode = this.SelectFocusStateNode();
        break;
      case SkillAnimationDefinition.ClipSelectionMethod.CreatorRealTime8Dir:
        skillNode = this.Select8DirNode(this.GetCreatorInputVector());
        break;
      default:
        skillNode = this.HandleSpecialSelectionMethods();
        break;
    }
    return skillNode;
  }

  private ISkillNode HandleSpecialSelectionMethods()
  {
    switch (this._selectionMethod)
    {
      case SkillAnimationDefinition.ClipSelectionMethod.SwitchState:
        return (this._currentNode is MixSwitchStateNode ? (MixSwitchStateNode) this._currentNode : new MixSwitchStateNode()).SelectSkillNode() ?? this._currentNode;
      case SkillAnimationDefinition.ClipSelectionMethod.RawSwitchState:
        return (this._currentNode is BlendMixNode ? (BlendMixNode) this._currentNode : new BlendMixNode()).SelectSkillNode() ?? this._currentNode;
      case SkillAnimationDefinition.ClipSelectionMethod.SkillSwitchState:
        return (this._currentNode is MixSwitchBySkillIDNode ? (MixSwitchBySkillIDNode) this._currentNode : new MixSwitchBySkillIDNode()).SelectSkillNode() ?? this._currentNode;
      case SkillAnimationDefinition.ClipSelectionMethod.FocusSwitchState:
        return (this._currentNode is FocusSwitchBySkillIDNode ? (FocusSwitchBySkillIDNode) this._currentNode : new FocusSwitchBySkillIDNode()).SelectSkillNode() ?? this._currentNode;
      default:
        throw new InvalidOperationException("无效的动画选择方法");
    }
  }

  private ISkillNode SelectRandomNode()
  {
    return this._skillNodes[UnityEngine.Random.Range(0, this._skillNodes.Length)];
  }

  private ISkillNode SelectSequentialNode()
  {
    this._clipIndex = (this._clipIndex + 1) % this._skillNodes.Length;
    return this._skillNodes[this._clipIndex];
  }

  private ISkillNode Select8DirNode(Vector2 input)
  {
    if ((double) input.magnitude >= 1.0 / 1000.0)
      return this._skillNodes[Mathf.RoundToInt((float) (8.0 * (double) Mathf.Atan2(input.y, input.x) / 6.2831854820251465 + 8.0)) % 8];
    ISkillNode[] skillNodes = this._skillNodes;
    return skillNodes[skillNodes.Length - 1];
  }

  private ISkillNode SelectMoveStateNode()
  {
    if ((double) this.GetPlayerInputVector().magnitude < 1.0 / 1000.0 && !this.HasMovementStates())
      return this._skillNodes[0];
    ISkillNode[] skillNodes = this._skillNodes;
    return skillNodes[skillNodes.Length - 1];
  }

  private bool HasMovementStates()
  {
    return this._monitor.HasAnyFlag(AnimatorMonitor.AnimatorState.InJump, AnimatorMonitor.AnimatorState.InFall, AnimatorMonitor.AnimatorState.Dash, AnimatorMonitor.AnimatorState.InBrake);
  }

  private ISkillNode SelectFocusStateNode()
  {
    if (!this._monitor.HasFlag(AnimatorMonitor.AnimatorState.IsFocus))
      return this._skillNodes[0];
    ISkillNode[] skillNodes = this._skillNodes;
    return skillNodes[skillNodes.Length - 1];
  }

  private Vector2 GetPlayerInputVector()
  {
    return new Vector2(this._playerInput.GetAxis("Horizontal"), this._playerInput.GetAxis("Vertical"));
  }

  private Vector2 GetCharacterInputVector()
  {
    if (!(this._monitor.BeUnit is CharacterUnit))
    {
      LogManager.LogError($"[{this._monitor.BeUnit}] 类型不允许使用 CharacterRealTime8Dir skillID: {this._skillID}");
      return Vector2.zero;
    }
    if (!((UnityEngine.Object) this._playerInput == (UnityEngine.Object) null))
      return new Vector2(this._playerInput.GetAxis("Horizontal"), this._playerInput.GetAxis("Vertical"));
    LogManager.LogError($"_playerInput = null. skillID: {this._skillID}");
    return Vector2.zero;
  }

  private Vector2 GetCreatorInputVector()
  {
    if (!(this._monitor.BeUnit is CharacterUnit))
    {
      LogManager.LogError($"[{this._monitor.BeUnit}] 类型不允许使用 CharacterRealTime8Dir skillID: {this._skillID}");
      return Vector2.zero;
    }
    if (!((UnityEngine.Object) this._playerInput == (UnityEngine.Object) null))
      return new Vector2(this._playerInput.GetAxis("Horizontal"), this._playerInput.GetAxis("Vertical"));
    LogManager.LogError($"_playerInput = null. skillID: {this._skillID}");
    return Vector2.zero;
  }

  private float CalculateClipWeight(float clipFrame)
  {
    if ((double) clipFrame < (double) this.ClipBlendIn)
      return clipFrame / (float) this.ClipBlendIn;
    if (this.ClipBlendOut != 0)
    {
      if ((double) clipFrame >= (double) (this.ClipTotalFrame - this.ClipBlendOut))
        return (float) (1.0 - ((double) clipFrame - (double) (this.ClipTotalFrame - this.ClipBlendOut)) / (double) this.ClipBlendOut);
    }
    else if ((double) clipFrame >= (double) (this.ClipTotalFrame - this.ClipBlendOut))
      return 0.0f;
    return 1f;
  }

  private void UpdateNodeTimers(float clipFrame)
  {
    float nodeTime = this.CalculateNodeTime(clipFrame);
    this._currentNode.Update(clipFrame, nodeTime);
  }

  private float CalculateNodeTime(float clipFrame)
  {
    float num = clipFrame / 30f * this._loopSpeed;
    return !this._loop ? clipFrame * this._currentNode.GetAnimDuration() / (float) this.ClipTotalFrame : num;
  }

  private void UpdateClipNode(
    ref SkillClipLogicNode clipNode,
    float clipWeight,
    bool setParentWeight)
  {
    this.SetWeight(setParentWeight ? 1f : clipWeight);
    clipNode.Configure(clipWeight, this._currentNode.IsAdditive, this.GetCurrentMask(), this.ClipBlendIn, this.ClipBlendOut);
  }

  private AvatarMask GetCurrentMask()
  {
    AvatarMask skillMask;
    switch (this._currentNode)
    {
      case MixSwitchStateNode mixSwitchStateNode:
        skillMask = mixSwitchStateNode.SkillMask;
        break;
      case MixSwitchBySkillIDNode switchBySkillIdNode1:
        skillMask = switchBySkillIdNode1.SkillMask;
        break;
      case FocusSwitchBySkillIDNode switchBySkillIdNode2:
        skillMask = switchBySkillIdNode2.SkillMask;
        break;
      default:
        skillMask = this._currentNode.SkillMask;
        break;
    }
    return skillMask;
  }

  public void SetWeight(float weight)
  {
    if (this._currentNode is IWeightableNode currentNode)
      currentNode.SetWeight(weight);
    else
      this.UpdateMixerWeights(weight);
  }

  private void UpdateMixerWeights(float targetWeight)
  {
    if (this._skillNodes == null)
      return;
    for (int index = 0; index < this._skillNodes.Length; ++index)
    {
      ISkillNode skillNode = this._skillNodes[index];
      float weight = skillNode.Port == this._currentNode.Port ? targetWeight : 0.0f;
      if ((double) Math.Abs(this._nodeWeights[index] - weight) > 1.4012984643248171E-45)
      {
        PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this._mixer, skillNode.Port, weight);
        this._nodeWeights[index] = weight;
      }
    }
  }
}

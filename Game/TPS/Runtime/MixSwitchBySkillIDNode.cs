// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.MixSwitchBySkillIDNode
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

#nullable disable
namespace TPS.RunTime;

public struct MixSwitchBySkillIDNode : ISkillNode, IWeightableNode
{
  private ISkillNode _mCurrentSkillNode;
  private AnimationMixerPlayable _parent;
  private AnimationMixerPlayable _mixer;
  private SimpleTransition<AnimationMixerPlayable> _mStateTransition;
  private float _blendTimer;
  private AnimatorMonitor _monitor;
  private int _port;
  private float _blendVelocity;
  private SwitchBySkillIDNode[] _mNodes;

  public AvatarMask SkillMask { get; set; }

  public bool IsAdditive { get; set; }

  public int Port { get; set; }

  public void Init(
    AnimationMixerPlayable mixer,
    SkillSwitchAnimPlayableData[] apds,
    int skillId,
    AnimatorMonitor monitor,
    int totalFrames,
    float blendTimer)
  {
    this._monitor = monitor;
    this._blendTimer = blendTimer;
    this._blendVelocity = (double) this._blendTimer == 0.0 ? 999f : 1f / this._blendTimer;
    this._parent = mixer;
    this._mixer = AnimationMixerPlayable.Create(PlayableExtensions.GetGraph<AnimationMixerPlayable>(mixer));
    this._port = PlayableExtensions.AddInput<AnimationMixerPlayable, AnimationMixerPlayable>(mixer, this._mixer, 0, 1f);
    this._mNodes = new SwitchBySkillIDNode[apds.Length];
    int[] numArray = new int[apds.Length];
    for (int index = 0; index < apds.Length; ++index)
    {
      SwitchBySkillIDNode switchBySkillIdNode = new SwitchBySkillIDNode();
      switchBySkillIdNode.Init(this._mixer, apds[index], skillId, monitor, totalFrames);
      this._mNodes[index] = switchBySkillIdNode;
      numArray[index] = switchBySkillIdNode.Port;
    }
    this._mStateTransition = new SimpleTransition<AnimationMixerPlayable>(this._mixer, numArray);
  }

  public void Update(float frame, float clipTime)
  {
    if (this._mCurrentSkillNode == null)
      return;
    this._mStateTransition.UpdateWhenZeroReset(this._mCurrentSkillNode.Port, clipTime, this._blendVelocity);
    this._mCurrentSkillNode.Update(frame, clipTime);
    this.UpdateMask();
  }

  private void UpdateMask()
  {
    if ((Object) this._mCurrentSkillNode.SkillMask == (Object) null)
    {
      if ((double) PlayableExtensions.GetInputWeight<AnimationMixerPlayable>(this._mixer, this._mCurrentSkillNode.Port) >= 1.0)
        this.SkillMask = AnimStateController.EmptyMask;
    }
    else
      this.SkillMask = this._mCurrentSkillNode.SkillMask;
    this.IsAdditive = this._mCurrentSkillNode.IsAdditive;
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
    foreach (SwitchBySkillIDNode mNode in this._mNodes)
    {
      if (this._monitor.RunningSkillData.ContainsKey(mNode.SkillID))
        return (ISkillNode) mNode;
    }
    return (ISkillNode) this._mNodes[0];
  }
}

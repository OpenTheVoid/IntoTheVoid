// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.AnimGraph_Move1DBlender
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using FIMSpace;
using Opsive.UltimateCharacterController.Character;
using System;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

#nullable disable
namespace TPS.RunTime;

[Serializable]
public class AnimGraph_Move1DBlender : AnimGraphState
{
  public AnimGraph_Move1DBlender.BlenderCondition Condition;
  public Blend1DNode[] blendSpaceNodes;
  public float transitionTime = 0.2f;
  public float animMovePlaySpeed = 1f;

  public override IAnimGraphInstance CreateInstance(
    IAnimGraphInstance creatorInstace,
    AnimatorMonitor monitor,
    PlayableGraph playableGraph)
  {
    return (IAnimGraphInstance) new AnimGraph_Move1DBlender.Instance(creatorInstace, monitor, playableGraph, this);
  }

  public override string[] GetAnimClipPaths()
  {
    List<string> stringList = new List<string>();
    foreach (Blend1DNode blendSpaceNode in this.blendSpaceNodes)
      stringList.Add(blendSpaceNode.clipName);
    return stringList.ToArray();
  }

  public enum BlenderCondition
  {
    HorizontalMovement,
    ForwardMovement,
    HOrF,
    None,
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

    private readonly AnimationMixerPlayable blendMixer;
    private readonly float defaultMoveSpeed;
    private readonly IAnimGraphInstance mCreator;
    private readonly AnimatorMonitor mMonitor;
    private float curCombatMixerSwitchVelocity;
    private float curCombatMixerWeight;
    private readonly AnimGraph_Move1DBlender mSettings;
    public readonly Blend1DNode[] nodes;

    public Instance(
      IAnimGraphInstance creatorInstance,
      AnimatorMonitor monitor,
      PlayableGraph graph,
      AnimGraph_Move1DBlender settings)
    {
      this.mCreator = creatorInstance;
      this.mMonitor = monitor;
      this.defaultMoveSpeed = settings.animMovePlaySpeed;
      this.mSettings = settings;
      this.blendMixer = AnimationMixerPlayable.Create(graph, 0, true);
      if (settings.blendSpaceNodes == null)
        return;
      this.nodes = new Blend1DNode[settings.blendSpaceNodes.Length];
      for (int index = 0; index < settings.blendSpaceNodes.Length; ++index)
      {
        Blend1DNode blendSpaceNode = settings.blendSpaceNodes[index];
        AnimationClip clip = monitor.GetClip(blendSpaceNode.clipName);
        AnimationClipPlayable animationClipPlayable = AnimationClipPlayable.Create(graph, clip);
        blendSpaceNode.InitPlayable(animationClipPlayable);
        PlayableExtensions.SetSpeed<AnimationClipPlayable>(animationClipPlayable, (double) blendSpaceNode.speed);
        PlayableExtensions.SetDuration<AnimationClipPlayable>(animationClipPlayable, Math.Floor((double) clip.length * 100.0) / 100.0);
        PlayableExtensions.AddInput<AnimationMixerPlayable, AnimationClipPlayable>(this.blendMixer, animationClipPlayable, 0);
        this.nodes[index] = blendSpaceNode;
      }
    }

    public void SetSpeed(float speedMult)
    {
      PlayableExtensions.SetSpeed<AnimationMixerPlayable>(this.blendMixer, (double) this.defaultMoveSpeed * (double) speedMult);
    }

    public bool Completed()
    {
      if (this.nodes == null)
        return true;
      if ((double) PlayableExtensions.GetInputWeight<AnimationMixerPlayable>(this.blendMixer, 0) == 1.0)
        return this.nodes[0].IsDone();
      return (double) PlayableExtensions.GetInputWeight<AnimationMixerPlayable>(this.blendMixer, 1) == 1.0 && this.nodes[1].IsDone();
    }

    public void Enter()
    {
      foreach (Blend1DNode node in this.nodes)
        node.Enter();
      PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this.blendMixer, 0, 0.0f);
      PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this.blendMixer, 1, 0.0f);
      this.SetTime(0.0f);
      this.UpdateBlendWeight(0.0f);
    }

    public void Shutdown()
    {
    }

    public void SetPlayableInput(int portId, Playable playable, int playablePort)
    {
      throw new NotImplementedException();
    }

    public void GetPlayableOutput(int portId, ref Playable playable, ref int playablePort)
    {
      playable = (Playable) this.blendMixer;
      playablePort = 0;
    }

    public void SetTime(float time)
    {
      PlayableExtensions.SetTime<AnimationMixerPlayable>(this.blendMixer, (double) time);
      foreach (Blend1DNode node in this.nodes)
        node.SetTime(time);
    }

    public void Pause()
    {
    }

    public void Resume()
    {
    }

    public SkillVisualDefinition[] GetSkillVisuals() => (SkillVisualDefinition[]) null;

    public void Update(float deltaTime)
    {
      if (!PlayableExtensions.IsValid<AnimationMixerPlayable>(this.blendMixer))
        return;
      Blend1DNode[] blendSpaceNodes = this.mSettings.blendSpaceNodes;
      if (blendSpaceNodes == null || blendSpaceNodes.Length <= 1)
        return;
      for (int index = 0; index < blendSpaceNodes.Length; ++index)
        blendSpaceNodes[index].Update();
      this.UpdateBlendWeight(this.mSettings.transitionTime);
    }

    private void UpdateBlendWeight(float damping)
    {
      float num = 0.0f;
      if (this.mSettings.Condition == AnimGraph_Move1DBlender.BlenderCondition.ForwardMovement)
        num = this.mMonitor.ForwardMovement;
      else if (this.mSettings.Condition == AnimGraph_Move1DBlender.BlenderCondition.HorizontalMovement)
        num = this.mMonitor.HorizontalMovement;
      else if (this.mSettings.Condition == AnimGraph_Move1DBlender.BlenderCondition.HOrF)
      {
        num = 0.0f;
        if ((double) math.abs(this.mMonitor.ForwardMovement) > 0.0)
          num = 1f;
        if ((double) math.abs(this.mMonitor.HorizontalMovement) > 0.0)
          num = 1f;
      }
      else if (this.mSettings.Condition == AnimGraph_Move1DBlender.BlenderCondition.None)
      {
        num = 0.0f;
        if ((double) math.abs(this.mMonitor.ForwardMovement) == 0.0)
          num = 1f;
        if ((double) math.abs(this.mMonitor.HorizontalMovement) == 0.0)
          num = 1f;
      }
      float target = math.clamp(num.FAbs(), 0.0f, 1f);
      this.curCombatMixerWeight = (double) damping != 0.0 ? Mathf.SmoothDamp(PlayableExtensions.GetInputWeight<AnimationMixerPlayable>(this.blendMixer, 1), target, ref this.curCombatMixerSwitchVelocity, damping) : target;
      PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this.blendMixer, 0, 1f - this.curCombatMixerWeight);
      PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this.blendMixer, 1, this.curCombatMixerWeight);
    }
  }
}

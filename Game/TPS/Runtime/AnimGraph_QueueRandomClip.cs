// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.AnimGraph_QueueRandomClip
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

#nullable disable
namespace TPS.RunTime;

[Serializable]
public class AnimGraph_QueueRandomClip : AnimGraphState
{
  public float animPlaySpeed = 1f;
  public QueueRandomClipBlendNode[] queueClipNodes;
  public bool BackToIdle;

  public override IAnimGraphInstance CreateInstance(
    IAnimGraphInstance creatorInstance,
    AnimatorMonitor monitor,
    PlayableGraph playableGraph)
  {
    return (IAnimGraphInstance) new AnimGraph_QueueRandomClip.GraphInstance(creatorInstance, monitor, playableGraph, this);
  }

  public override string[] GetAnimClipPaths()
  {
    List<string> stringList = new List<string>();
    foreach (QueueRandomClipBlendNode queueClipNode in this.queueClipNodes)
      stringList.Add(queueClipNode.clipName);
    return stringList.ToArray();
  }

  public class GraphInstance : IAnimGraphInstance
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
    private readonly float defaultSpeed;
    private readonly IAnimGraphInstance m_Creator;
    private readonly AnimatorMonitor m_Monitor;
    private readonly AnimGraph_QueueRandomClip m_Settings;
    private readonly float[] translateTimes;
    private int curIndex;
    private Playable curPlayable;
    private float nextMixerWeight;
    private float nextMixedVelocity;
    private Playable nextPlayable;
    private bool _backToIdle;
    private IClipNode[] _clipNodes;
    private IClipNode _curNode;

    public GraphInstance(
      IAnimGraphInstance creatorInstance,
      AnimatorMonitor monitor,
      PlayableGraph graph,
      AnimGraph_QueueRandomClip settings)
    {
      this.m_Settings = settings;
      this.m_Creator = creatorInstance;
      this.m_Monitor = monitor;
      this.curIndex = 0;
      this.defaultSpeed = settings.animPlaySpeed;
      QueueRandomClipBlendNode[] queueClipNodes = settings.queueClipNodes;
      if (LinqExtensions.IsNullOrEmpty<QueueRandomClipBlendNode>((IList<QueueRandomClipBlendNode>) queueClipNodes) || queueClipNodes.Length <= 1)
      {
        LogManager.LogError($"@策划 AnimGraph_QueueClip 动画配置有问题 monitor={monitor.name} ");
      }
      else
      {
        this._backToIdle = settings.BackToIdle;
        this.blendMixer = AnimationMixerPlayable.Create(graph, 0, true);
        int length = queueClipNodes.Length;
        this.translateTimes = new float[length];
        this._clipNodes = new IClipNode[length];
        for (int index = 0; index < queueClipNodes.Length; ++index)
        {
          IClipNode clipNode = queueClipNodes[index].Instance(monitor, graph, this.blendMixer);
          this._clipNodes[index] = clipNode;
          this.translateTimes[index] = clipNode.Node.translateTime;
        }
      }
    }

    public void OnChange() => this._curNode?.RecycleEffectOnComplete();

    public SkillVisualDefinition[] GetSkillVisuals() => this.m_Creator.GetSkillVisuals();

    public void SetSpeed(float speedMult)
    {
      PlayableExtensions.SetSpeed<AnimationMixerPlayable>(this.blendMixer, (double) this.defaultSpeed * (double) speedMult);
    }

    public void SetTime(float time)
    {
      PlayableExtensions.SetTime<AnimationMixerPlayable>(this.blendMixer, (double) time);
    }

    public void Shutdown()
    {
      QueueRandomClipBlendNode[] queueClipNodes = this.m_Settings.queueClipNodes;
      if (LinqExtensions.IsNullOrEmpty<QueueRandomClipBlendNode>((IList<QueueRandomClipBlendNode>) queueClipNodes) || queueClipNodes.Length <= 1)
        return;
      this.ResetNodesWeight((QueueClipBlendNode[]) queueClipNodes);
    }

    public bool Completed()
    {
      return PlayableExtensions.IsDone<Playable>(PlayableExtensions.GetInput<AnimationMixerPlayable>(this.blendMixer, this.m_Settings.queueClipNodes.Length - 1));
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

    public void Pause() => PlayableExtensions.Pause<AnimationMixerPlayable>(this.blendMixer);

    public void Resume() => PlayableExtensions.Play<AnimationMixerPlayable>(this.blendMixer);

    public void Enter()
    {
      this.SetTime(0.0f);
      this.Shutdown();
    }

    public void Update(float deltaTime)
    {
      if (!PlayableExtensions.IsValid<AnimationMixerPlayable>(this.blendMixer))
        return;
      if (!this.m_Monitor.Visible)
        this._curNode.RecycleEffectOnComplete();
      IClipNode[] clipNodes = this._clipNodes;
      if (LinqExtensions.IsNullOrEmpty<IClipNode>((IList<IClipNode>) clipNodes) || clipNodes.Length <= 1)
        return;
      this._curNode = clipNodes[this.curIndex];
      if (!this._curNode.Node.blendToNext)
      {
        if (this._curNode.IsDone())
        {
          this._curNode.Pause();
          this._curNode.RecycleEffectOnComplete();
          PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this.blendMixer, this.curIndex, 0.0f);
          this.curIndex = this.GetCurIndex(this.curIndex, 0, clipNodes.Length);
          this._curNode = clipNodes[this.curIndex];
          this._curNode.SetTime(0.0f);
        }
        this._curNode.Play();
        PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this.blendMixer, this.curIndex, 1f);
      }
      else
      {
        double duration = this._curNode.GetDuration();
        float translateTime = this._curNode.Node.translateTime;
        if (duration < (double) translateTime)
        {
          this.BlendClip(clipNodes);
        }
        else
        {
          double time = this._curNode.GetTime();
          if (duration - time < (double) translateTime)
          {
            this.BlendClip(clipNodes);
          }
          else
          {
            this._curNode.Play();
            PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this.blendMixer, this.curIndex, 1f);
            this.nextMixerWeight = 0.0f;
          }
        }
      }
    }

    private void ResetNodesWeight(QueueClipBlendNode[] nodes)
    {
      this.curIndex = 0;
      this.nextMixerWeight = 0.0f;
      for (int index = 0; index < nodes.Length; ++index)
      {
        PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this.blendMixer, index, 0.0f);
        PlayableExtensions.SetTime<Playable>(PlayableExtensions.GetInput<AnimationMixerPlayable>(this.blendMixer, index), 0.0);
        PlayableExtensions.SetDone<Playable>(PlayableExtensions.GetInput<AnimationMixerPlayable>(this.blendMixer, index), false);
        PlayableExtensions.Pause<Playable>(PlayableExtensions.GetInput<AnimationMixerPlayable>(this.blendMixer, index));
      }
    }

    private int GetCurIndex(int index, int min, int max)
    {
      int curIndex = UnityEngine.Random.Range(min, max);
      while (max > 1 && curIndex == index)
        curIndex = UnityEngine.Random.Range(min, max);
      return curIndex;
    }

    private void BlendClip(IClipNode[] nodes)
    {
      int num = this.curIndex + 1;
      if (num >= nodes.Length)
        num = 0;
      if (this._backToIdle && this.curIndex != 0)
        num = 0;
      if ((double) Mathf.Abs(1f - this.nextMixerWeight) <= 0.0099999997764825821)
      {
        PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this.blendMixer, this.curIndex, 0.0f);
        PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this.blendMixer, num, 1f);
        this._curNode.RecycleEffectOnComplete();
        this.curIndex = num;
        this.nextMixerWeight = 0.0f;
      }
      else
      {
        if ((double) this.nextMixerWeight == 0.0 && PlayableExtensions.IsDone<Playable>(PlayableExtensions.GetInput<AnimationMixerPlayable>(this.blendMixer, num)))
          PlayableExtensions.SetTime<Playable>(PlayableExtensions.GetInput<AnimationMixerPlayable>(this.blendMixer, num), 0.0);
        this.nextMixerWeight = Mathf.SmoothDamp(PlayableExtensions.GetInputWeight<AnimationMixerPlayable>(this.blendMixer, num), 1f, ref this.nextMixedVelocity, nodes[this.curIndex].Node.translateTime);
        PlayableExtensions.Play<Playable>(PlayableExtensions.GetInput<AnimationMixerPlayable>(this.blendMixer, this.curIndex));
        PlayableExtensions.Play<Playable>(PlayableExtensions.GetInput<AnimationMixerPlayable>(this.blendMixer, num));
        PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this.blendMixer, this.curIndex, 1f - this.nextMixerWeight);
        PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this.blendMixer, num, this.nextMixerWeight);
      }
    }
  }
}

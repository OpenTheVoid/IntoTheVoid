// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.QueueClipBlendNode
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using TPSFramework;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

#nullable disable
namespace TPS.RunTime;

public class QueueClipBlendNode
{
  public bool blendToNext;
  public string clipName;
  public ClipEffectNode[] EffectNodes;
  public bool loop;
  public double speed = 1.0;
  public float translateTime;
  public int StartWeight;

  public virtual IClipNode Instance(
    AnimatorMonitor monitor,
    PlayableGraph graph,
    AnimationMixerPlayable mixer)
  {
    return (IClipNode) new QueueClipBlendNode.GraphInstance(monitor, graph, mixer, this);
  }

  public class GraphInstance : IClipNode
  {
    protected AnimationMixerPlayable _mixer;
    protected AnimationClipPlayable _playable;
    private AnimatorMonitor _monitor;
    private EffectData[] _effectDatas;
    protected QueueClipBlendNode _node;

    QueueClipBlendNode IClipNode.Node
    {
      get => this._node;
      set => this._node = value;
    }

    public GraphInstance(
      AnimatorMonitor monitor,
      PlayableGraph graph,
      AnimationMixerPlayable mixer,
      QueueClipBlendNode node)
    {
      this._node = node;
      this._mixer = mixer;
      AnimationClip clip = monitor.GetClip(node.clipName);
      this._playable = AnimationClipPlayable.Create(graph, clip);
      PlayableExtensions.SetSpeed<AnimationClipPlayable>(this._playable, node.speed);
      this.SetDuration(clip.length);
      this.InitMixer(this._mixer);
      this.InitPlayable(this._playable);
      this.InitMonitor(monitor);
      PlayableExtensions.AddInput<AnimationMixerPlayable, AnimationClipPlayable>(this._mixer, this._playable, 0, (float) node.StartWeight);
    }

    public void InitMixer(AnimationMixerPlayable mixer) => this._mixer = mixer;

    public virtual void SetDuration(float duration)
    {
      if (this._node.loop)
        return;
      PlayableExtensions.SetDuration<AnimationClipPlayable>(this._playable, (double) duration);
    }

    public void InitPlayable(AnimationClipPlayable playable) => this._playable = playable;

    public void InitMonitor(AnimatorMonitor monitor) => this._monitor = monitor;

    public virtual bool IsDone()
    {
      return PlayableExtensions.IsDone<AnimationClipPlayable>(this._playable);
    }

    public void RecycleEffectOnComplete()
    {
      if (this._effectDatas == null)
        return;
      foreach (EffectData effectData in this._effectDatas)
        Singleton<EffectManager>.GetInstance().RecycleEffect(effectData);
    }

    public void Pause()
    {
      if (this._effectDatas != null)
      {
        foreach (EffectData effectData in this._effectDatas)
          Singleton<EffectManager>.GetInstance().RecycleEffect(effectData);
      }
      PlayableExtensions.Pause<AnimationClipPlayable>(this._playable);
    }

    public double GetDuration()
    {
      return PlayableExtensions.GetDuration<AnimationClipPlayable>(this._playable);
    }

    public double GetTime() => PlayableExtensions.GetTime<AnimationClipPlayable>(this._playable);

    public void Play()
    {
      PlayableExtensions.Play<AnimationClipPlayable>(this._playable);
      if (this._node.EffectNodes == null)
        return;
      int length = this._node.EffectNodes.Length;
      this._effectDatas = new EffectData[length];
      for (int index = 0; index < length; ++index)
        this._effectDatas[index] = this._node.EffectNodes[index].TakeEffect(this._monitor);
    }

    public void SetTime(float timer)
    {
      PlayableExtensions.SetTime<AnimationClipPlayable>(this._playable, (double) timer);
    }
  }
}

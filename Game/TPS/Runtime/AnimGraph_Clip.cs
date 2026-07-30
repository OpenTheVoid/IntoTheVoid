// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.AnimGraph_Clip
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

#nullable disable
namespace TPS.RunTime;

[Serializable]
public class AnimGraph_Clip : AnimGraphState
{
  public string clipName;
  public double speed = 1.0;
  public bool loop;

  public override IAnimGraphInstance CreateInstance(
    IAnimGraphInstance creatorInstance,
    AnimatorMonitor monitor,
    PlayableGraph playableGraph)
  {
    return (IAnimGraphInstance) new AnimGraph_Clip.GraphInstance(creatorInstance, monitor, playableGraph, this);
  }

  public override string[] GetAnimClipPaths()
  {
    return new List<string>() { this.clipName }.ToArray();
  }

  private class GraphInstance : IAnimGraphInstance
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


    private readonly double defaultSpeed;
    private readonly AnimationClipPlayable m_animPlayable;
    private readonly IAnimGraphInstance mCreator;
    private readonly double _duration;
    private AnimationClip clip;
    private readonly bool loop;

    public GraphInstance(
      IAnimGraphInstance creatorInstance,
      AnimatorMonitor monitor,
      PlayableGraph graph,
      AnimGraph_Clip settings)
    {
      this.mCreator = creatorInstance;
      this.clip = monitor.GetClip(settings.clipName);
      this.defaultSpeed = settings.speed;
      this.m_animPlayable = AnimationClipPlayable.Create(graph, this.clip);
      PlayableExtensions.SetSpeed<AnimationClipPlayable>(this.m_animPlayable, this.defaultSpeed);
      PlayableExtensions.SetDuration<AnimationClipPlayable>(this.m_animPlayable, (double) this.clip.length);
      this.loop = settings.loop;
      this._duration = PlayableExtensions.GetDuration<AnimationClipPlayable>(this.m_animPlayable);
    }

    public SkillVisualDefinition[] GetSkillVisuals() => this.mCreator.GetSkillVisuals();

    public void SetSpeed(float speed)
    {
      PlayableExtensions.SetSpeed<AnimationClipPlayable>(this.m_animPlayable, this.defaultSpeed * (double) speed);
    }

    public void Enter()
    {
      if (this.defaultSpeed == -1.0)
        this.SetTime(this.clip.length);
      else
        this.SetTime(0.0f);
    }

    public void SetTime(float time)
    {
      if ((double) time < this._duration)
        PlayableExtensions.SetDone<AnimationClipPlayable>(this.m_animPlayable, false);
      PlayableExtensions.SetTime<AnimationClipPlayable>(this.m_animPlayable, (double) time);
    }

    public void Shutdown() => this.clip = (AnimationClip) null;

    public bool Completed()
    {
      return !PlayableExtensions.IsValid<AnimationClipPlayable>(this.m_animPlayable) || this.clip.isLooping || PlayableExtensions.IsDone<AnimationClipPlayable>(this.m_animPlayable);
    }

    public void SetPlayableInput(int portId, Playable playable, int playablePort)
    {
      throw new NotImplementedException();
    }

    public void GetPlayableOutput(int portId, ref Playable playable, ref int playablePort)
    {
      playable = (Playable) this.m_animPlayable;
      playablePort = 0;
    }

    public void Pause() => PlayableExtensions.Pause<AnimationClipPlayable>(this.m_animPlayable);

    public void Resume() => PlayableExtensions.Play<AnimationClipPlayable>(this.m_animPlayable);

    public float GetClipTime() => !((UnityEngine.Object) this.clip != (UnityEngine.Object) null) ? 0.0f : this.clip.length;

    public void Update(float deltaTime)
    {
      if (!this.loop || PlayableExtensions.GetTime<AnimationClipPlayable>(this.m_animPlayable) < this._duration)
        return;
      PlayableExtensions.SetTime<AnimationClipPlayable>(this.m_animPlayable, 0.0);
    }

    public float GetTime() => !((UnityEngine.Object) this.clip != (UnityEngine.Object) null) ? 0.0f : this.clip.length;
  }
}

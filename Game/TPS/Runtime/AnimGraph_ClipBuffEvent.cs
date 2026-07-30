// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.AnimGraph_ClipBuffEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Character;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

#nullable disable
namespace TPS.RunTime;

[Serializable]
public class AnimGraph_ClipBuffEvent : AnimGraphState
{
  public string clipName;
  public double speed = 1.0;
  public bool loop;
  public List<AnimGraph_ClipBuffEvent.BuffEventData> events = new List<AnimGraph_ClipBuffEvent.BuffEventData>();

  public override IAnimGraphInstance CreateInstance(
    IAnimGraphInstance creatorInstance,
    AnimatorMonitor monitor,
    PlayableGraph playableGraph)
  {
    return (IAnimGraphInstance) new AnimGraph_ClipBuffEvent.GraphInstance(creatorInstance, monitor, playableGraph, this);
  }

  public override string[] GetAnimClipPaths()
  {
    return new List<string>() { this.clipName }.ToArray();
  }

  [Serializable]
  public struct BuffEventData
  {
    [Tooltip("触发事件的帧数")]
    public int frame;
    [Tooltip("触发的事件类型")]
    public BuffAnimationEventType eventType;
    [Tooltip("动画类型")]
    public int AnimtionType;
    [Tooltip("动画事件序号")]
    public int Index;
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
    private readonly List<AnimGraph_ClipBuffEvent.BuffEventData> _events;
    private readonly HashSet<int> _triggeredIndices = new HashSet<int>();
    private float _previousTime;
    private readonly AnimatorMonitor _monitor;
    private readonly List<(Playable, int)> _parentPath = new List<(Playable, int)>();

    public GraphInstance(
      IAnimGraphInstance creatorInstance,
      AnimatorMonitor monitor,
      PlayableGraph graph,
      AnimGraph_ClipBuffEvent settings)
    {
      this.mCreator = creatorInstance;
      this.clip = monitor.GetClip(settings.clipName);
      this.defaultSpeed = settings.speed;
      this.m_animPlayable = AnimationClipPlayable.Create(graph, this.clip);
      PlayableExtensions.SetSpeed<AnimationClipPlayable>(this.m_animPlayable, this.defaultSpeed);
      PlayableExtensions.SetDuration<AnimationClipPlayable>(this.m_animPlayable, (double) this.clip.length);
      this.loop = settings.loop;
      this._events = settings.events;
      this._monitor = monitor;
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
      this._previousTime = (float) PlayableExtensions.GetTime<AnimationClipPlayable>(this.m_animPlayable);
      this._triggeredIndices.Clear();
    }

    public void SetTime(float time)
    {
      if ((double) time < this._duration)
        PlayableExtensions.SetDone<AnimationClipPlayable>(this.m_animPlayable, false);
      PlayableExtensions.SetTime<AnimationClipPlayable>(this.m_animPlayable, (double) time);
      this._previousTime = time;
    }

    public void Shutdown() => this.clip = (AnimationClip) null;

    public bool Completed()
    {
      return this.clip.isLooping || PlayableExtensions.IsDone<AnimationClipPlayable>(this.m_animPlayable);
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

    public float GetClipTime() => this.clip.length;

    public void Update(float deltaTime)
    {
      float num1 = (float) PlayableExtensions.GetTime<AnimationClipPlayable>(this.m_animPlayable);
      if ((double) this.GetEffectiveWeight() <= 1.0 / 1000.0)
      {
        this._previousTime = num1;
      }
      else
      {
        if (this.loop && (double) num1 >= this._duration)
        {
          PlayableExtensions.SetTime<AnimationClipPlayable>(this.m_animPlayable, 0.0);
          num1 = 0.0f;
          this._triggeredIndices.Clear();
          this._previousTime = 0.0f;
        }
        if (this._events != null && (UnityEngine.Object) this.clip != (UnityEngine.Object) null)
        {
          for (int index = 0; index < this._events.Count; ++index)
          {
            if (!this._triggeredIndices.Contains(index))
            {
              AnimGraph_ClipBuffEvent.BuffEventData data = this._events[index];
              float num2 = (float) data.frame / this.clip.frameRate;
              if ((double) num1 >= (double) num2 && (double) this._previousTime < (double) num2)
              {
                this.TriggerEvent(data);
                this._triggeredIndices.Add(index);
              }
            }
          }
        }
        this._previousTime = num1;
      }
    }

    private void TriggerEvent(AnimGraph_ClipBuffEvent.BuffEventData data)
    {
      switch (data.eventType)
      {
        case BuffAnimationEventType.None:
          break;
        case BuffAnimationEventType.BuffAnimationEvent1:
        case BuffAnimationEventType.BuffAnimationEvent2:
        case BuffAnimationEventType.BuffAnimationEvent3:
        case BuffAnimationEventType.BuffAnimationEvent4:
        case BuffAnimationEventType.BuffAnimationEvent5:
        case BuffAnimationEventType.BuffAnimationEvent6:
        case BuffAnimationEventType.BuffAnimationEvent7:
        case BuffAnimationEventType.BuffAnimationEvent8:
        case BuffAnimationEventType.BuffAnimationEvent9:
          Opsive.Shared.Events.EventHandler.ExecuteEvent<int, int>((object) this._monitor.BeUnit, "BuffAnimationEvent", data.AnimtionType, data.Index);
          break;
        default:
          LogManager.LogError($"未实现类型： {data.eventType}");
          break;
      }
    }

    private float GetEffectiveWeight()
    {
      if (!this.ValidatePath())
        this.RebuildPath();
      float effectiveWeight = 1f;
      for (int index = 0; index < this._parentPath.Count; ++index)
      {
        (Playable playable, int inputIndex) = this._parentPath[index];
        if (!PlayableExtensions.IsValid<Playable>(playable))
          return 0.0f;
        effectiveWeight *= PlayableExtensions.GetInputWeight<Playable>(playable, inputIndex);
        if ((double) effectiveWeight <= 1.0 / 1000.0)
          return 0.0f;
      }
      return effectiveWeight;
    }

    private bool ValidatePath()
    {
      if (this._parentPath.Count == 0)
        return false;
      PlayableHandle handle = this.m_animPlayable.GetHandle();
      for (int index = 0; index < this._parentPath.Count; ++index)
      {
        (Playable playable, int inputPort) = this._parentPath[index];
        if (!PlayableExtensions.IsValid<Playable>(playable) || inputPort >= PlayableExtensions.GetInputCount<Playable>(playable))
          return false;
        Playable input = PlayableExtensions.GetInput<Playable>(playable, inputPort);
        if (!PlayableExtensions.IsValid<Playable>(input) || !input.GetHandle().Equals(handle))
          return false;
        handle = playable.GetHandle();
      }
      Playable playable1 = this._parentPath[this._parentPath.Count - 1].Item1;
      return PlayableExtensions.GetOutputCount<Playable>(playable1) <= 0 || !PlayableExtensions.IsValid<Playable>(PlayableExtensions.GetOutput<Playable>(playable1, 0));
    }

    private void RebuildPath()
    {
      this._parentPath.Clear();
      if (!PlayableExtensions.IsValid<AnimationClipPlayable>(this.m_animPlayable))
        return;
      Playable playable = (Playable) this.m_animPlayable;
      Playable output;
      for (int index = 0; PlayableExtensions.IsValid<Playable>(playable) && PlayableExtensions.GetOutputCount<Playable>(playable) > 0 && index++ < 32 /*0x20*/; playable = output)
      {
        output = PlayableExtensions.GetOutput<Playable>(playable, 0);
        if (!PlayableExtensions.IsValid<Playable>(output))
          break;
        int num = -1;
        int inputCount = PlayableExtensions.GetInputCount<Playable>(output);
        for (int inputPort = 0; inputPort < inputCount; ++inputPort)
        {
          Playable input = PlayableExtensions.GetInput<Playable>(output, inputPort);
          if (PlayableExtensions.IsValid<Playable>(input) && input.GetHandle().Equals(playable.GetHandle()))
          {
            num = inputPort;
            break;
          }
        }
        if (num == -1)
          break;
        this._parentPath.Add((output, num));
      }
    }

    public float GetTime() => this.clip.length;
  }
}

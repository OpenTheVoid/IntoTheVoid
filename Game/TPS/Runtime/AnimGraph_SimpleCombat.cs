// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.AnimGraph_SimpleCombat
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
public class AnimGraph_SimpleCombat : AnimGraphState
{
  public string clipPath;
  public string clipName;

  public override IAnimGraphInstance CreateInstance(
    IAnimGraphInstance creatorInstance,
    AnimatorMonitor monitor,
    PlayableGraph playableGraph)
  {
    return (IAnimGraphInstance) new AnimGraph_SimpleCombat.Instance(creatorInstance, monitor, playableGraph, this);
  }

  public override string[] GetAnimClipPaths()
  {
    return new List<string>() { this.clipName }.ToArray();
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


    private readonly AnimationLayerMixerPlayable mCombatMixer;
    private readonly IAnimGraphInstance mCreator;
    private readonly AnimatorMonitor mMonitor;
    private readonly AnimationMixerPlayable mMoveMixer;
    private readonly SkillAnimationHandler mSkillAnimationHandler;
    private readonly Vector2[] positions = new Vector2[8]
    {
      new Vector2(1f, 0.0f),
      new Vector2(1f, 1f),
      new Vector2(0.0f, 1f),
      new Vector2(-1f, 1f),
      new Vector2(-1f, 0.0f),
      new Vector2(-1f, -1f),
      new Vector2(0.0f, -1f),
      new Vector2(1f, -1f)
    };
    private Vector2 currentBlendVel;
    private Vector2 currentPosition;
    private AnimGraph_SimpleCombat mSettings;
    private SimpleTransition<AnimationMixerPlayable> mStateTransition;
    private int skillMixerPort;

    public Instance(
      IAnimGraphInstance creatorInstance,
      AnimatorMonitor monitor,
      PlayableGraph graph,
      AnimGraph_SimpleCombat settings)
    {
      this.mCreator = creatorInstance;
      this.mMonitor = monitor;
      this.mCombatMixer = this.mMonitor.mCombatMixer;
      AnimationClip clip = monitor.GetClip(settings.clipName);
      this.mMoveMixer = AnimationMixerPlayable.Create(graph, 1, true);
      PlayableExtensions.AddInput<AnimationMixerPlayable, AnimationClipPlayable>(this.mMoveMixer, AnimationClipPlayable.Create(graph, clip), 0, 1f);
      SkillVisualDefinition[] skillVisuals = this.GetSkillVisuals();
      if (skillVisuals == null)
        Debug.LogError((object) (monitor.gameObject.name + " 技能动画配置缺失"));
      else
        this.mSkillAnimationHandler = new SkillAnimationHandler(monitor, this.mCombatMixer, skillVisuals);
    }

    public void Resume() => throw new NotImplementedException();

    public SkillVisualDefinition[] GetSkillVisuals() => this.mCreator.GetSkillVisuals();

    public void SetSpeed(float speedMult)
    {
      PlayableExtensions.SetSpeed<AnimationMixerPlayable>(this.mMoveMixer, (double) speedMult);
      PlayableExtensions.SetSpeed<AnimationLayerMixerPlayable>(this.mCombatMixer, (double) speedMult);
    }

    public bool Completed() => throw new NotImplementedException();

    public void Pause() => throw new NotImplementedException();

    public void Shutdown() => this.mSkillAnimationHandler?.Shutdown();

    public void SetPlayableInput(int portId, Playable playable, int playablePort)
    {
      throw new NotImplementedException();
    }

    public void GetPlayableOutput(int portId, ref Playable playable, ref int playablePort)
    {
      playable = (Playable) this.mMoveMixer;
      playablePort = 0;
    }

    public void SetTime(float time)
    {
      PlayableExtensions.SetTime<AnimationLayerMixerPlayable>(this.mCombatMixer, (double) time);
    }

    public void Update(float deltaTime)
    {
      Vector2 target = new Vector2(this.mMonitor.HorizontalMovement, this.mMonitor.ForwardMovement);
      if ((double) target.magnitude > 0.89999997615814209)
        target = this.positions[((int) Mathf.Round(Mathf.Atan2(target.y, target.x) / 0.7853982f) + 8) % 8];
      this.currentPosition = Vector2.SmoothDamp(this.currentPosition, target, ref this.currentBlendVel, 0.1f);
      this.mSkillAnimationHandler?.UpdateSkill();
    }
  }
}

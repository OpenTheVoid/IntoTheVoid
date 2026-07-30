// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.AnimGraph_Move4Dir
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
public class AnimGraph_Move4Dir : AnimGraphState
{
  public BlendSpaceNode[] blendSpaceNodes;
  public float animMovePlaySpeed = 1f;

  public override IAnimGraphInstance CreateInstance(
    IAnimGraphInstance creatorInstace,
    AnimatorMonitor monitor,
    PlayableGraph playableGraph)
  {
    return (IAnimGraphInstance) new AnimGraph_Move4Dir.Instance(creatorInstace, monitor, playableGraph, this);
  }

  public override string[] GetAnimClipPaths()
  {
    List<string> stringList = new List<string>();
    foreach (BlendSpaceNode blendSpaceNode in this.blendSpaceNodes)
      stringList.Add(blendSpaceNode.clipName);
    return stringList.ToArray();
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


    private Vector2 currentBlendVel;
    private Vector2 currentPosition;
    private readonly float defaultMoveSpeed;
    private readonly AnimGraph_Move4Dir.BlendTreeEntry[] mBlendTreeEntries;
    private readonly AnimationLayerMixerPlayable mCombatMixer;
    private readonly IAnimGraphInstance mCreator;
    private readonly AnimatorMonitor mMonitor;
    private readonly AnimationMixerPlayable mMoveMixer;
    private AnimGraph_Move4Dir mSettings;
    private readonly SkillAnimationHandler mSkillAnimationHandler;
    private readonly AnimationLayerMixerPlayable mSkillMixer;
    private readonly SimpleTransition<AnimationMixerPlayable> mStateTransition;
    private readonly float overThreshold = 15f;
    private Vector2[] positions = new Vector2[8]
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
    private int skillMixerPort;

    public Instance(
      IAnimGraphInstance creatorInstance,
      AnimatorMonitor monitor,
      PlayableGraph graph,
      AnimGraph_Move4Dir settings)
    {
      this.mCreator = creatorInstance;
      this.mMonitor = monitor;
      this.defaultMoveSpeed = settings.animMovePlaySpeed;
      this.mCombatMixer = AnimationLayerMixerPlayable.Create(graph);
      this.mMoveMixer = AnimationMixerPlayable.Create(graph, 0, true);
      this.mSkillMixer = AnimationLayerMixerPlayable.Create(graph);
      PlayableExtensions.AddInput<AnimationLayerMixerPlayable, AnimationMixerPlayable>(this.mCombatMixer, this.mMoveMixer, 0, 1f);
      this.skillMixerPort = PlayableExtensions.AddInput<AnimationLayerMixerPlayable, AnimationLayerMixerPlayable>(this.mCombatMixer, this.mSkillMixer, 0, 1f);
      this.mBlendTreeEntries = new AnimGraph_Move4Dir.BlendTreeEntry[1];
      List<int> intList = new List<int>();
      if (settings.blendSpaceNodes != null)
      {
        this.mBlendTreeEntries[0].controller = new BlendTree2dSimpleDirectional(monitor, graph, settings.blendSpaceNodes);
        this.mBlendTreeEntries[0].port = PlayableExtensions.AddInput<AnimationMixerPlayable, Playable>(this.mMoveMixer, this.mBlendTreeEntries[0].controller.GetRootPlayable(), 0, 1f);
        intList.Add(this.mBlendTreeEntries[0].port);
      }
      this.mStateTransition = new SimpleTransition<AnimationMixerPlayable>(this.mMoveMixer, intList.ToArray());
      SkillVisualDefinition[] skillVisuals = this.GetSkillVisuals();
      if (skillVisuals == null)
        Debug.LogError((object) (monitor.gameObject.name + " 技能动画配置缺失"));
      else
        this.mSkillAnimationHandler = new SkillAnimationHandler(monitor, this.mSkillMixer, skillVisuals);
    }

    public SkillVisualDefinition[] GetSkillVisuals() => this.mCreator.GetSkillVisuals();

    public void SetSpeed(float speedMult)
    {
      PlayableExtensions.SetSpeed<AnimationMixerPlayable>(this.mMoveMixer, (double) this.defaultMoveSpeed * (double) speedMult);
    }

    public bool Completed() => throw new NotImplementedException();

    public void Shutdown() => this.mSkillAnimationHandler?.Shutdown();

    public void SetPlayableInput(int portId, Playable playable, int playablePort)
    {
      throw new NotImplementedException();
    }

    public void GetPlayableOutput(int portId, ref Playable playable, ref int playablePort)
    {
      playable = (Playable) this.mCombatMixer;
      playablePort = 0;
    }

    public void SetTime(float time)
    {
      PlayableExtensions.SetTime<AnimationLayerMixerPlayable>(this.mCombatMixer, (double) time);
    }

    public void Pause()
    {
    }

    public void Resume()
    {
    }

    public void Update(float deltaTime)
    {
      Vector2 vector2 = new Vector2(this.mMonitor.HorizontalMovement, this.mMonitor.ForwardMovement);
      float num1 = Vector2.SignedAngle(vector2, new Vector2(1f, 0.0f));
      if (0.0 < (double) num1 && (double) num1 < (double) this.overThreshold)
        vector2 = new Vector2(1f, 0.0f);
      else if ((double) this.overThreshold < (double) num1 && (double) num1 < 45.0)
        vector2 = new Vector2(1f, -1f);
      else if (180.0 > (double) num1 && (double) num1 > 180.0 - (double) this.overThreshold)
        vector2 = new Vector2(-1f, 0.0f);
      else if (180.0 - (double) this.overThreshold > (double) num1 && (double) num1 > 135.0)
        vector2 = new Vector2(-1f, -1f);
      float num2 = Mathf.InverseLerp(0.0f, 2f, (this.currentPosition - vector2).magnitude);
      this.currentPosition = Vector2.SmoothDamp(this.currentPosition, vector2, ref this.currentBlendVel, num2 * 0.3f);
      for (int index = 0; index < this.mBlendTreeEntries.Length; ++index)
      {
        double num3 = (double) this.mBlendTreeEntries[index].controller.SetBlendPosition(this.currentPosition);
        this.mBlendTreeEntries[index].controller.footIk = true;
      }
      this.mStateTransition.Update(this.mBlendTreeEntries[0].port, 5f, deltaTime);
      this.mSkillAnimationHandler?.UpdateSkill();
    }
  }

  private struct BlendTreeEntry
  {
    public BlendTree2dSimpleDirectional controller;
    public int port;
  }
}

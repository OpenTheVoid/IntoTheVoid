// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.AnimGraph_Falter8DirSimple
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
public class AnimGraph_Falter8DirSimple : AnimGraphState
{
  public BlendSpaceNode[] falterBlendSpaceNodes;
  public float animFalterPlaySpeed = 1f;

  public override IAnimGraphInstance CreateInstance(
    IAnimGraphInstance creatorInstace,
    AnimatorMonitor monitor,
    PlayableGraph playableGraph)
  {
    return (IAnimGraphInstance) new AnimGraph_Falter8DirSimple.Instance(creatorInstace, monitor, playableGraph, this);
  }

  public override string[] GetAnimClipPaths()
  {
    List<string> stringList = new List<string>();
    foreach (BlendSpaceNode falterBlendSpaceNode in this.falterBlendSpaceNodes)
      stringList.Add(falterBlendSpaceNode.clipName);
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
    private readonly AnimationMixerPlayable falterMixer;
    private readonly AnimGraph_Falter8DirSimple.BlendTreeEntry[] mBlendTreeEntries;
    private readonly IAnimGraphInstance mCreator;
    private readonly AnimatorMonitor mMonitor;
    private AnimGraph_Move8DirSimple mSettings;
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

    public Instance(
      IAnimGraphInstance creatorInstance,
      AnimatorMonitor monitor,
      PlayableGraph graph,
      AnimGraph_Falter8DirSimple settings)
    {
      this.mCreator = creatorInstance;
      this.mMonitor = monitor;
      this.defaultMoveSpeed = settings.animFalterPlaySpeed;
      this.falterMixer = AnimationMixerPlayable.Create(graph, 0, true);
      this.mBlendTreeEntries = new AnimGraph_Falter8DirSimple.BlendTreeEntry[1];
      List<int> intList = new List<int>();
      if (settings.falterBlendSpaceNodes != null)
      {
        this.mBlendTreeEntries[0].controller = new BlendTree2dSimpleDirectional(monitor, graph, settings.falterBlendSpaceNodes);
        this.mBlendTreeEntries[0].port = PlayableExtensions.AddInput<AnimationMixerPlayable, Playable>(this.falterMixer, this.mBlendTreeEntries[0].controller.GetRootPlayable(), 0, 1f);
        intList.Add(this.mBlendTreeEntries[0].port);
      }
      this.mStateTransition = new SimpleTransition<AnimationMixerPlayable>(this.falterMixer, intList.ToArray());
    }

    public SkillVisualDefinition[] GetSkillVisuals() => this.mCreator.GetSkillVisuals();

    public void SetSpeed(float speedMult)
    {
      PlayableExtensions.SetSpeed<AnimationMixerPlayable>(this.falterMixer, (double) this.defaultMoveSpeed * (double) speedMult);
    }

    public bool Completed() => throw new NotImplementedException();

    public void Shutdown()
    {
    }

    public void SetPlayableInput(int portId, Playable playable, int playablePort)
    {
      throw new NotImplementedException();
    }

    public void GetPlayableOutput(int portId, ref Playable playable, ref int playablePort)
    {
      playable = (Playable) this.falterMixer;
      playablePort = 0;
    }

    public void SetTime(float time)
    {
      PlayableExtensions.SetTime<AnimationMixerPlayable>(this.falterMixer, (double) time);
      foreach (AnimGraph_Falter8DirSimple.BlendTreeEntry mBlendTreeEntry in this.mBlendTreeEntries)
        PlayableExtensions.SetTime<Playable>(mBlendTreeEntry.controller.GetRootPlayable(), (double) time);
    }

    public void Pause()
    {
    }

    public void Resume()
    {
    }

    public void Update(float deltaTime)
    {
      Vector2 vector2 = new Vector2(this.mMonitor.BeHitHorizontal, this.mMonitor.BeHitForward);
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
      this.currentPosition = Vector2.SmoothDamp(this.currentPosition, vector2, ref this.currentBlendVel, num2 * 0.1f);
      for (int index = 0; index < this.mBlendTreeEntries.Length; ++index)
      {
        if (this.mBlendTreeEntries[index].controller != null)
        {
          double num3 = (double) this.mBlendTreeEntries[index].controller.SetBlendPosition(this.currentPosition);
          this.mBlendTreeEntries[index].controller.footIk = true;
        }
      }
      this.mStateTransition.Update(this.mBlendTreeEntries[0].port, 5f, deltaTime);
    }
  }

  private struct BlendTreeEntry
  {
    public BlendTree2dSimpleDirectional controller;
    public int port;
  }
}

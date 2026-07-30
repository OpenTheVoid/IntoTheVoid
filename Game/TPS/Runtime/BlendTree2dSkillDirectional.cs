// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.BlendTree2dSkillDirectional
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using System;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

#nullable disable
namespace TPS.RunTime;

public class BlendTree2dSkillDirectional
{
  private Vector2 _lastPosition = Vector2.positiveInfinity;
  private AnimatorMonitor _monitor;
  public bool footIk;
  public bool lastFootIk;
  private float m_BlendedClipLength;
  private readonly AnimationClipPlayable[] m_Clips;
  private readonly AnimationMixerPlayable m_Mixer;
  private readonly SkillBlendAnimPlayableData[] m_Nodes;
  private readonly Vector2[] m_Positions;
  private float[] m_Weights;
  public float masterSpeed;
  private float[] Weights;

  public BlendTree2dSkillDirectional(
    AnimatorMonitor monitor,
    PlayableGraph graph,
    SkillBlendAnimPlayableData[] nodes)
  {
    this.m_Nodes = nodes;
    this._monitor = monitor;
    int length = this.m_Nodes.Length;
    this.m_Positions = new Vector2[length];
    this.m_Clips = new AnimationClipPlayable[length];
    this.m_Weights = new float[length];
    this.m_Mixer = AnimationMixerPlayable.Create(graph, length);
    PlayableExtensions.SetPropagateSetTime<AnimationMixerPlayable>(this.m_Mixer, true);
    for (int inputIndex = 0; inputIndex < length; ++inputIndex)
    {
      SkillBlendAnimPlayableData node = this.m_Nodes[inputIndex];
      AnimationClip clip = monitor.GetClip(node.clipName);
      AnimationClipPlayable animationClipPlayable = AnimationClipPlayable.Create(graph, clip);
      PlayableExtensions.SetDuration<AnimationClipPlayable>(animationClipPlayable, (double) clip.length);
      PlayableExtensions.Play<AnimationClipPlayable>(animationClipPlayable);
      node.clipLength = clip.length;
      node.speed = 1f;
      PlayableExtensions.ConnectInput<AnimationMixerPlayable, AnimationClipPlayable>(this.m_Mixer, inputIndex, animationClipPlayable, 0);
      this.m_Clips[inputIndex] = animationClipPlayable;
      this.m_Nodes[inputIndex] = node;
    }
    this.masterSpeed = 1f;
    double num = (double) this.SetBlendPosition(new Vector2(0.0f, 0.0f));
  }

  public void Update()
  {
    foreach (AnimationClipPlayable clip in this.m_Clips)
    {
      if (PlayableExtensions.IsDone<AnimationClipPlayable>(clip))
      {
        PlayableExtensions.SetDone<AnimationClipPlayable>(clip, false);
        PlayableExtensions.SetTime<AnimationClipPlayable>(clip, 0.0);
        PlayableExtensions.Play<AnimationClipPlayable>(clip);
      }
    }
  }

  public void SetWeight(float weight)
  {
  }

  public float SetBlendPosition(Vector2 position, bool updateGraph = true)
  {
    if (this._lastPosition == position)
      return 0.0f;
    this._lastPosition = position;
    int length = this.m_Nodes.Length;
    for (int index = 0; index < length; ++index)
      this.m_Positions[index] = this.m_Nodes[index].position;
    BlendTree2dSkillDirectional.CalculateWeights(this.m_Positions, ref this.m_Weights, position);
    this.m_BlendedClipLength = 0.0f;
    for (int index = 0; index < length; ++index)
    {
      SkillBlendAnimPlayableData node = this.m_Nodes[index];
      float weight = this.m_Weights[index];
      this.m_Nodes[index] = node;
      this.m_BlendedClipLength += node.clipLength / node.speed * weight;
    }
    this.m_BlendedClipLength /= this.masterSpeed;
    if (updateGraph)
      this.UpdateGraph(length);
    return this.m_BlendedClipLength;
  }

  public void UpdateGraph(int count)
  {
    for (int inputIndex = 0; inputIndex < count; ++inputIndex)
    {
      float weight = this.m_Weights[inputIndex];
      if ((double) Math.Abs(PlayableExtensions.GetInputWeight<AnimationMixerPlayable>(this.m_Mixer, inputIndex) - weight) > 1.0 / 1000.0)
        PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this.m_Mixer, inputIndex, weight);
      float num = this.m_Nodes[inputIndex].clipLength / this.m_BlendedClipLength;
      if (Math.Abs(PlayableExtensions.GetSpeed<AnimationClipPlayable>(this.m_Clips[inputIndex]) - (double) num) > 0.0099999997764825821)
        PlayableExtensions.SetSpeed<AnimationClipPlayable>(this.m_Clips[inputIndex], (double) num);
      if (this.footIk != this.lastFootIk)
      {
        this.m_Clips[inputIndex].SetApplyFootIK(this.footIk);
        this.lastFootIk = this.footIk;
      }
    }
  }

  public void SetPhase(float phase)
  {
    for (int index = 0; index < this.m_Clips.Length; ++index)
      PlayableExtensions.SetTime<AnimationClipPlayable>(this.m_Clips[index], (double) phase * (double) this.m_Clips[index].GetAnimationClip().length);
  }

  public void SetTime(float time)
  {
    for (int index = 0; index < this.m_Clips.Length; ++index)
      PlayableExtensions.SetTime<AnimationClipPlayable>(this.m_Clips[index], (double) time);
  }

  private static void CalculateWeights(
    Vector2[] positionArray,
    ref float[] weightArray,
    Vector2 blendParam)
  {
    int length = positionArray.Length;
    for (int index = 0; index < weightArray.Length; ++index)
      weightArray[index] = 0.0f;
    if (length < 2)
    {
      if (length != 1)
        return;
      weightArray[0] = 1f;
    }
    else
    {
      Vector2 rhs = new Vector2(blendParam.x, blendParam.y);
      if (rhs == new Vector2(0.0f, 0.0f))
      {
        for (int index = 0; index < length; ++index)
        {
          if (positionArray[index] == Vector2.zero)
          {
            weightArray[index] = 1f;
            return;
          }
        }
        float num = 1f / (float) length;
        for (int index = 0; index < length; ++index)
          weightArray[index] = num;
      }
      else
      {
        int index1 = -1;
        int index2 = -1;
        int index3 = -1;
        float num1 = -100000f;
        float num2 = -100000f;
        for (int index4 = 0; index4 < length; ++index4)
        {
          if (positionArray[index4] == Vector2.zero)
          {
            if (index3 >= 0)
              return;
            index3 = index4;
          }
          else
          {
            Vector2 normalized = positionArray[index4].normalized;
            float num3 = Vector2.Dot(normalized, rhs);
            if ((double) normalized.x * (double) rhs.y - (double) normalized.y * (double) rhs.x > 0.0)
            {
              if ((double) num3 > (double) num2)
              {
                num2 = num3;
                index1 = index4;
              }
            }
            else if ((double) num3 > (double) num1)
            {
              num1 = num3;
              index2 = index4;
            }
          }
        }
        float num4;
        if (index1 < 0 || index2 < 0)
        {
          num4 = 1f;
        }
        else
        {
          Vector2 position1 = positionArray[index1];
          Vector2 position2 = positionArray[index2];
          float num5 = (float) ((double) position2.y * (double) position1.x - (double) position2.x * (double) position1.y);
          float num6 = (float) ((double) position2.y * (double) blendParam.x - (double) position2.x * (double) blendParam.y) / num5;
          float num7 = (float) ((double) position1.x * (double) blendParam.y - (double) position1.y * (double) blendParam.x) / num5;
          num4 = 1f - num6 - num7;
          if ((double) num4 < 0.0)
          {
            num4 = 0.0f;
            float num8 = num6 + num7;
            num6 /= num8;
            num7 /= num8;
          }
          else if ((double) num4 > 1.0)
          {
            num4 = 1f;
            num6 = 0.0f;
            num7 = 0.0f;
          }
          weightArray[index1] = num6;
          weightArray[index2] = num7;
        }
        if (index3 >= 0)
        {
          weightArray[index3] = num4;
        }
        else
        {
          float num9 = 1f / (float) length;
          for (int index5 = 0; index5 < length; ++index5)
            weightArray[index5] += num9 * num4;
        }
      }
    }
  }

  public Playable GetRootPlayable() => (Playable) this.m_Mixer;
}

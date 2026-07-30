// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.BlendTree2dSimpleDirectional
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

public class BlendTree2dSimpleDirectional
{
  private GunPoint[] _gunPoints;
  private Vector2 _lastPosition = Vector2.positiveInfinity;
  private readonly AnimatorMonitor _monitor;
  public bool footIk;
  public bool lastFootIk;
  private float m_BlendedClipLength;
  private readonly AnimationClipPlayable[] m_Clips;
  private readonly AnimationMixerPlayable m_Mixer;
  private readonly BlendSpaceNode[] m_Nodes;
  private readonly Vector2[] m_Positions;
  private readonly float[] m_Speeds;
  private float[] m_Weights;
  public float masterSpeed;
  private EPoint point;
  private bool _weightsChanged;
  private Vector2 _cachedBlendPosition = Vector2.zero;
  private readonly Vector2[] _normalizedPositions;

  public BlendTree2dSimpleDirectional(
    AnimatorMonitor monitor,
    PlayableGraph graph,
    BlendSpaceNode[] nodes)
  {
    this.m_Nodes = nodes;
    this._monitor = monitor;
    int length = this.m_Nodes.Length;
    this.m_Positions = new Vector2[length];
    this.m_Clips = new AnimationClipPlayable[length];
    this.m_Weights = new float[length];
    this.m_Speeds = new float[length];
    this._normalizedPositions = new Vector2[length];
    this.m_Mixer = AnimationMixerPlayable.Create(graph, length);
    PlayableExtensions.SetPropagateSetTime<AnimationMixerPlayable>(this.m_Mixer, true);
    for (int inputIndex = 0; inputIndex < length; ++inputIndex)
    {
      BlendSpaceNode node = this.m_Nodes[inputIndex];
      AnimationClip clip = monitor.GetClip(node.clipName);
      AnimationClipPlayable animationClipPlayable = AnimationClipPlayable.Create(graph, clip);
      node.clipLength = clip.length;
      PlayableExtensions.Play<AnimationClipPlayable>(animationClipPlayable);
      PlayableExtensions.ConnectInput<AnimationMixerPlayable, AnimationClipPlayable>(this.m_Mixer, inputIndex, animationClipPlayable, 0);
      this.m_Clips[inputIndex] = animationClipPlayable;
      this.m_Speeds[inputIndex] = (float) PlayableExtensions.GetSpeed<AnimationClipPlayable>(animationClipPlayable);
      this.m_Nodes[inputIndex] = node;
      this._normalizedPositions[inputIndex] = (double) node.position.sqrMagnitude <= 9.9999997473787516E-05 ? Vector2.zero : node.position.normalized;
    }
    this.masterSpeed = 1f;
    double num = (double) this.SetBlendPosition(new Vector2(0.0f, 0.0f));
  }

  public void SetGunPoint(GunPoint[] gunPoints) => this._gunPoints = gunPoints;

  public float SetBlendPosition(Vector2 position, bool updateGraph = true)
  {
    if ((double) Vector2.SqrMagnitude(this._lastPosition - position) < 9.9999997473787516E-05)
      return this.m_BlendedClipLength;
    this._lastPosition = position;
    this._cachedBlendPosition = position;
    int length = this.m_Nodes.Length;
    for (int index = 0; index < length; ++index)
      this.m_Positions[index] = this.m_Nodes[index].position;
    this.CalculateWeightsOptimized(ref this.m_Weights, position);
    this._weightsChanged = true;
    if (this._weightsChanged)
    {
      float num = 0.0f;
      for (int index = 0; index < length; ++index)
      {
        BlendSpaceNode node = this.m_Nodes[index];
        node.weight = this.m_Weights[index];
        this.m_Nodes[index] = node;
        float weight = this.m_Weights[index];
        if ((double) weight > 1.0 / 1000.0)
          num += node.clipLength / node.speed * weight;
      }
      if ((double) num > 0.0)
      {
        this.m_BlendedClipLength = num / this.masterSpeed;
      }
      else
      {
        Debug.LogWarning((object) "blendedClipLength must be more than 0");
        this.m_BlendedClipLength = 0.1f;
      }
    }
    if (updateGraph && this._weightsChanged)
    {
      this.UpdateGraph();
      this._weightsChanged = false;
    }
    this.UpdateGunPoint(position);
    return this.m_BlendedClipLength;
  }

  private void UpdateGunPoint(Vector2 position)
  {
    if (this._gunPoints == null || this._gunPoints.Length == 0)
      return;
    EPoint epoint = (double) position.x < 0.0 ? EPoint.Three : EPoint.Four;
    if (epoint == this.point)
      return;
    this.point = epoint;
    foreach (GunPoint gunPoint in this._gunPoints)
    {
      if (gunPoint.PointType == this.point)
      {
        this._monitor?.RefreshAimIkPoint(gunPoint.gunPoint, gunPoint.gunTail);
        break;
      }
    }
  }

  public void UpdateGraph()
  {
    int length = this.m_Clips.Length;
    for (int inputIndex = 0; inputIndex < length; ++inputIndex)
    {
      float weight = this.m_Weights[inputIndex];
      if ((double) Math.Abs(PlayableExtensions.GetInputWeight<AnimationMixerPlayable>(this.m_Mixer, inputIndex) - weight) > 1.0 / 1000.0)
        PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this.m_Mixer, inputIndex, weight);
      float num = this.m_Nodes[inputIndex].clipLength / this.m_BlendedClipLength;
      if ((double) Math.Abs(this.m_Speeds[inputIndex] - num) > 0.01)
      {
        PlayableExtensions.SetSpeed<AnimationClipPlayable>(this.m_Clips[inputIndex], (double) num);
        this.m_Speeds[inputIndex] = num;
      }
      if (this.footIk != this.lastFootIk)
        this.m_Clips[inputIndex].SetApplyFootIK(this.footIk);
    }
    this.lastFootIk = this.footIk;
  }

  private void CalculateWeightsOptimized(ref float[] weightArray, Vector2 blendParam)
  {
    int length = this.m_Positions.Length;
    if (length == 1)
      weightArray[0] = 1f;
    else if ((double) blendParam.sqrMagnitude < 9.9999997473787516E-05)
    {
      this.HandleCenterPosition(ref weightArray, length);
    }
    else
    {
      for (int index = 0; index < length; ++index)
        weightArray[index] = 0.0f;
      int indexA = -1;
      int indexB = -1;
      int indexCenter = -1;
      float num1 = float.MinValue;
      float num2 = float.MinValue;
      if ((double) blendParam.sqrMagnitude > 9.9999997473787516E-05)
      {
        Vector2 normalized = blendParam.normalized;
        for (int index = 0; index < length; ++index)
        {
          if ((double) this.m_Positions[index].sqrMagnitude < 9.9999997473787516E-05)
          {
            if (indexCenter < 0)
              indexCenter = index;
          }
          else
          {
            Vector2 lhs = this._normalizedPositions[index];
            if (lhs == Vector2.zero && (double) this.m_Positions[index].sqrMagnitude > 9.9999997473787516E-05)
            {
              lhs = this.m_Positions[index].normalized;
              this._normalizedPositions[index] = lhs;
            }
            float num3 = Vector2.Dot(lhs, normalized);
            if ((double) lhs.x * (double) normalized.y - (double) lhs.y * (double) normalized.x > 0.0)
            {
              if ((double) num3 > (double) num2)
              {
                num2 = num3;
                indexA = index;
              }
            }
            else if ((double) num3 > (double) num1)
            {
              num1 = num3;
              indexB = index;
            }
          }
        }
        this.CalculateFinalWeights(ref weightArray, indexA, indexB, indexCenter, length, blendParam);
      }
      else
      {
        Vector2 zero = Vector2.zero;
        this.HandleCenterPosition(ref weightArray, length);
      }
    }
  }

  private void HandleCenterPosition(ref float[] weightArray, int count)
  {
    for (int index1 = 0; index1 < count; ++index1)
    {
      if ((double) this.m_Positions[index1].sqrMagnitude < 9.9999997473787516E-05)
      {
        for (int index2 = 0; index2 < count; ++index2)
          weightArray[index2] = index2 == index1 ? 1f : 0.0f;
        return;
      }
    }
    float num = 1f / (float) count;
    for (int index = 0; index < count; ++index)
      weightArray[index] = num;
  }

  private void CalculateFinalWeights(
    ref float[] weightArray,
    int indexA,
    int indexB,
    int indexCenter,
    int count,
    Vector2 blendParam)
  {
    float num1;
    if (indexA < 0 || indexB < 0)
    {
      num1 = 1f;
    }
    else
    {
      Vector2 position1 = this.m_Positions[indexA];
      Vector2 position2 = this.m_Positions[indexB];
      float num2 = (float) ((double) position2.y * (double) position1.x - (double) position2.x * (double) position1.y);
      if ((double) Math.Abs(num2) < 9.9999997473787516E-05)
      {
        num1 = 1f;
      }
      else
      {
        float num3 = (float) ((double) position2.y * (double) blendParam.x - (double) position2.x * (double) blendParam.y) / num2;
        float num4 = (float) ((double) position1.x * (double) blendParam.y - (double) position1.y * (double) blendParam.x) / num2;
        num1 = 1f - num3 - num4;
        if ((double) num1 < 0.0)
        {
          num1 = 0.0f;
          float num5 = num3 + num4;
          if ((double) num5 > 9.9999997473787516E-05)
          {
            num3 /= num5;
            num4 /= num5;
          }
          else
          {
            num3 = 0.5f;
            num4 = 0.5f;
          }
        }
        else if ((double) num1 > 1.0)
        {
          num1 = 1f;
          num3 = 0.0f;
          num4 = 0.0f;
        }
        weightArray[indexA] = num3;
        weightArray[indexB] = num4;
      }
    }
    if (indexCenter >= 0)
    {
      weightArray[indexCenter] = num1;
    }
    else
    {
      if ((double) num1 <= 9.9999997473787516E-05)
        return;
      float num6 = num1 / (float) count;
      for (int index = 0; index < count; ++index)
        weightArray[index] += num6;
    }
  }

  public bool Completed(int port)
  {
    return PlayableExtensions.GetTime<AnimationClipPlayable>(this.m_Clips[port]) >= (double) this.m_Nodes[port].clipLength;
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

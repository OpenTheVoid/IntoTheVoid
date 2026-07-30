// Decompiled with JetBrains decompiler
// Type: MyTimeline.ParentConstraintMixerBehaviour
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

#nullable disable
namespace MyTimeline;

public class ParentConstraintMixerBehaviour : PlayableBehaviour
{
  private ParentConstraint m_TrackBinding;
  private bool m_FirstFrameHappened;
  private bool m_TrackBindingInitialized;
  private static readonly Vector3 VectorZero = Vector3.zero;
  private const int PARAM_CHANGED_ACTIVE = 1;
  private const int PARAM_CHANGED_LOCKED = 2;
  private const int PARAM_CHANGED_TRANSLATION_AXIS = 4;
  private const int PARAM_CHANGED_ROTATION_AXIS = 8;
  private const int PARAM_CHANGED_SOURCES = 16 /*0x10*/;
  private const int PARAM_CHANGED_OFFSETS = 32 /*0x20*/;
  private const int PARAM_CHANGED_NUMERIC = 64 /*0x40*/;
  private int m_LastFrameCount = -1;
  private int m_ChangedFlags;
  private List<ConstraintSource> _selectedSources;
  private List<Vector3> _selectedPositionOffset;
  private List<Vector3> _selectedRotationOffset;

  private void InitializeTrackBinding(object playerData)
  {
    if (this.m_TrackBindingInitialized)
      return;
    this.m_TrackBinding = playerData as ParentConstraint;
    if ((Object) this.m_TrackBinding == (Object) null)
      return;
    this._selectedSources = new List<ConstraintSource>();
    this._selectedPositionOffset = new List<Vector3>();
    this._selectedRotationOffset = new List<Vector3>();
    this.m_TrackBindingInitialized = true;
  }

  public override void OnGraphStart(Playable playable)
  {
    this.m_FirstFrameHappened = false;
    this.m_TrackBindingInitialized = false;
    this.m_LastFrameCount = -1;
    this.m_ChangedFlags = 0;
  }

  public override void ProcessFrame(Playable playable, FrameData info, object playerData)
  {
    this.InitializeTrackBinding(playerData);
    if ((Object) this.m_TrackBinding == (Object) null)
      return;
    int frameCount = Time.frameCount;
    if (this.m_LastFrameCount == frameCount)
      return;
    this.m_LastFrameCount = frameCount;
    this.m_ChangedFlags = 0;
    int inputCount = PlayableExtensions.GetInputCount<Playable>(playable);
    switch (inputCount)
    {
      case 0:
        return;
      case 1:
        if ((double) PlayableExtensions.GetInputWeight<Playable>(playable, 0) > 0.99000000953674316)
        {
          this.ApplySingleClipParameters(((ScriptPlayable<ParentConstraintPlayableBehaviour>) PlayableExtensions.GetInput<Playable>(playable, 0)).GetBehaviour());
          if (this.m_FirstFrameHappened)
            return;
          this.m_FirstFrameHappened = true;
          return;
        }
        break;
    }
    bool flag1 = this.m_TrackBinding.enabled;
    bool locked = this.m_TrackBinding.locked;
    bool flag2 = (this.m_TrackBinding.translationAxis & UnityEngine.Animations.Axis.X) != 0;
    bool flag3 = (this.m_TrackBinding.translationAxis & UnityEngine.Animations.Axis.Y) != 0;
    bool flag4 = (this.m_TrackBinding.translationAxis & UnityEngine.Animations.Axis.Z) != 0;
    bool flag5 = (this.m_TrackBinding.rotationAxis & UnityEngine.Animations.Axis.X) != 0;
    bool flag6 = (this.m_TrackBinding.rotationAxis & UnityEngine.Animations.Axis.Y) != 0;
    bool flag7 = (this.m_TrackBinding.rotationAxis & UnityEngine.Animations.Axis.Z) != 0;
    this._selectedSources?.Clear();
    this._selectedPositionOffset?.Clear();
    this._selectedRotationOffset?.Clear();
    float num1 = 0.0f;
    Vector3 vectorZero1 = ParentConstraintMixerBehaviour.VectorZero;
    Vector3 vectorZero2 = ParentConstraintMixerBehaviour.VectorZero;
    float num2 = 0.0f;
    int num3 = 0;
    for (int index = 0; index < inputCount; ++index)
    {
      float inputWeight = PlayableExtensions.GetInputWeight<Playable>(playable, index);
      if ((double) inputWeight > 1.0 / 1000.0)
      {
        ParentConstraintPlayableBehaviour behaviour = ((ScriptPlayable<ParentConstraintPlayableBehaviour>) PlayableExtensions.GetInput<Playable>(playable, index)).GetBehaviour();
        if ((double) inputWeight > (double) num2)
        {
          num2 = inputWeight;
          if (flag1 != behaviour.active)
          {
            flag1 = behaviour.active;
            this.m_ChangedFlags |= 1;
          }
          if (locked != behaviour.locked)
          {
            locked = behaviour.locked;
            this.m_ChangedFlags |= 2;
          }
          bool freezePositionX = behaviour.freezePositionX;
          bool freezePositionY = behaviour.freezePositionY;
          bool freezePositionZ = behaviour.freezePositionZ;
          bool freezeRotationX = behaviour.freezeRotationX;
          bool freezeRotationY = behaviour.freezeRotationY;
          bool freezeRotationZ = behaviour.freezeRotationZ;
          if (flag2 != freezePositionX || flag3 != freezePositionY || flag4 != freezePositionZ)
          {
            flag2 = freezePositionX;
            flag3 = freezePositionY;
            flag4 = freezePositionZ;
            this.m_ChangedFlags |= 4;
          }
          if (flag5 != freezeRotationX || flag6 != freezeRotationY || flag7 != freezeRotationZ)
          {
            flag5 = freezeRotationX;
            flag6 = freezeRotationY;
            flag7 = freezeRotationZ;
            this.m_ChangedFlags |= 8;
          }
          List<ConstraintSource> constraintSources = behaviour.GetConstraintSources();
          List<Vector3> translationOffsets = behaviour.GetTranslationOffsets();
          List<Vector3> rotationOffsets = behaviour.GetRotationOffsets();
          if (!this.AreSourcesEqual(this._selectedSources, constraintSources))
          {
            this._selectedSources = constraintSources;
            this.m_ChangedFlags |= 16 /*0x10*/;
          }
          if (!this.AreOffsetsEqual(this._selectedPositionOffset, translationOffsets) || !this.AreOffsetsEqual(this._selectedRotationOffset, rotationOffsets))
          {
            this._selectedPositionOffset = translationOffsets;
            this._selectedRotationOffset = rotationOffsets;
            this.m_ChangedFlags |= 32 /*0x20*/;
          }
        }
        num1 += behaviour.weight * inputWeight;
        vectorZero1.x += behaviour.translationAtRest.x * inputWeight;
        vectorZero1.y += behaviour.translationAtRest.y * inputWeight;
        vectorZero1.z += behaviour.translationAtRest.z * inputWeight;
        vectorZero2.x += behaviour.rotationAtRest.x * inputWeight;
        vectorZero2.y += behaviour.rotationAtRest.y * inputWeight;
        vectorZero2.z += behaviour.rotationAtRest.z * inputWeight;
        ++num3;
        this.m_ChangedFlags |= 64 /*0x40*/;
      }
    }
    if ((double) num2 > 0.0)
    {
      if ((this.m_ChangedFlags & 1) != 0)
        this.m_TrackBinding.enabled = flag1;
      if ((this.m_ChangedFlags & 2) != 0)
        this.m_TrackBinding.locked = locked;
      if ((this.m_ChangedFlags & 4) != 0)
      {
        UnityEngine.Animations.Axis axis = UnityEngine.Animations.Axis.None;
        if (flag2)
          axis |= UnityEngine.Animations.Axis.X;
        if (flag3)
          axis |= UnityEngine.Animations.Axis.Y;
        if (flag4)
          axis |= UnityEngine.Animations.Axis.Z;
        this.m_TrackBinding.translationAxis = axis;
      }
      if ((this.m_ChangedFlags & 8) != 0)
      {
        UnityEngine.Animations.Axis axis = UnityEngine.Animations.Axis.None;
        if (flag5)
          axis |= UnityEngine.Animations.Axis.X;
        if (flag6)
          axis |= UnityEngine.Animations.Axis.Y;
        if (flag7)
          axis |= UnityEngine.Animations.Axis.Z;
        this.m_TrackBinding.rotationAxis = axis;
      }
      if ((this.m_ChangedFlags & 16 /*0x10*/) != 0 && this._selectedSources != null && this._selectedSources.Count > 0)
        this.m_TrackBinding.SetSources(this._selectedSources);
      if ((this.m_ChangedFlags & 32 /*0x20*/) != 0)
      {
        if (this._selectedPositionOffset != null && this._selectedPositionOffset.Count > 0 && this._selectedSources != null && this._selectedSources.Count > 0)
        {
          int num4 = Mathf.Min(this._selectedPositionOffset.Count, this._selectedSources.Count);
          for (int index = 0; index < num4; ++index)
            this.m_TrackBinding.SetTranslationOffset(index, this._selectedPositionOffset[index]);
        }
        if (this._selectedRotationOffset != null && this._selectedRotationOffset.Count > 0 && this._selectedSources != null && this._selectedSources.Count > 0)
        {
          int num5 = Mathf.Min(this._selectedRotationOffset.Count, this._selectedSources.Count);
          for (int index = 0; index < num5; ++index)
            this.m_TrackBinding.SetRotationOffset(index, this._selectedRotationOffset[index]);
        }
      }
    }
    if (num3 > 0 && (this.m_ChangedFlags & 64 /*0x40*/) != 0)
    {
      this.m_TrackBinding.weight = num1;
      this.m_TrackBinding.translationAtRest = vectorZero1;
      this.m_TrackBinding.rotationAtRest = vectorZero2;
    }
    if (this.m_FirstFrameHappened)
      return;
    this.m_FirstFrameHappened = true;
  }

  private void ApplySingleClipParameters(ParentConstraintPlayableBehaviour input)
  {
    if (this.m_TrackBinding.enabled != input.active)
      this.m_TrackBinding.enabled = input.active;
    if (this.m_TrackBinding.locked != input.locked)
      this.m_TrackBinding.locked = input.locked;
    UnityEngine.Animations.Axis axis1 = UnityEngine.Animations.Axis.None;
    if (input.freezePositionX)
      axis1 |= UnityEngine.Animations.Axis.X;
    if (input.freezePositionY)
      axis1 |= UnityEngine.Animations.Axis.Y;
    if (input.freezePositionZ)
      axis1 |= UnityEngine.Animations.Axis.Z;
    if (this.m_TrackBinding.translationAxis != axis1)
      this.m_TrackBinding.translationAxis = axis1;
    UnityEngine.Animations.Axis axis2 = UnityEngine.Animations.Axis.None;
    if (input.freezeRotationX)
      axis2 |= UnityEngine.Animations.Axis.X;
    if (input.freezeRotationY)
      axis2 |= UnityEngine.Animations.Axis.Y;
    if (input.freezeRotationZ)
      axis2 |= UnityEngine.Animations.Axis.Z;
    if (this.m_TrackBinding.rotationAxis != axis2)
      this.m_TrackBinding.rotationAxis = axis2;
    List<ConstraintSource> constraintSources = input.GetConstraintSources();
    if (constraintSources != null && constraintSources.Count > 0 && !this.AreSourcesEqual(constraintSources, this.GetCurrentSources()))
    {
      this.m_TrackBinding.SetSources(constraintSources);
      List<Vector3> translationOffsets = input.GetTranslationOffsets();
      List<Vector3> rotationOffsets = input.GetRotationOffsets();
      if (translationOffsets != null && translationOffsets.Count > 0)
      {
        int num = Mathf.Min(translationOffsets.Count, constraintSources.Count);
        for (int index = 0; index < num; ++index)
          this.m_TrackBinding.SetTranslationOffset(index, translationOffsets[index]);
      }
      if (rotationOffsets != null && rotationOffsets.Count > 0)
      {
        int num = Mathf.Min(rotationOffsets.Count, constraintSources.Count);
        for (int index = 0; index < num; ++index)
          this.m_TrackBinding.SetRotationOffset(index, rotationOffsets[index]);
      }
    }
    if ((double) Mathf.Abs(this.m_TrackBinding.weight - input.weight) > 1.0 / 1000.0)
      this.m_TrackBinding.weight = input.weight;
    if ((double) Vector3.SqrMagnitude(this.m_TrackBinding.translationAtRest - input.translationAtRest) > 1.0 / 1000.0)
      this.m_TrackBinding.translationAtRest = input.translationAtRest;
    if ((double) Vector3.SqrMagnitude(this.m_TrackBinding.rotationAtRest - input.rotationAtRest) <= 1.0 / 1000.0)
      return;
    this.m_TrackBinding.rotationAtRest = input.rotationAtRest;
  }

  private List<ConstraintSource> GetCurrentSources()
  {
    List<ConstraintSource> currentSources = new List<ConstraintSource>();
    for (int index = 0; index < this.m_TrackBinding.sourceCount; ++index)
      currentSources.Add(this.m_TrackBinding.GetSource(index));
    return currentSources;
  }

  private bool AreSourcesEqual(List<ConstraintSource> list1, List<ConstraintSource> list2)
  {
    if (list1 == list2)
      return true;
    if (list1 == null || list2 == null || list1.Count != list2.Count)
      return false;
    for (int index = 0; index < list1.Count; ++index)
    {
      ConstraintSource constraintSource = list1[index];
      Transform sourceTransform1 = constraintSource.sourceTransform;
      constraintSource = list2[index];
      Transform sourceTransform2 = constraintSource.sourceTransform;
      if (!((Object) sourceTransform1 != (Object) sourceTransform2))
      {
        constraintSource = list1[index];
        double weight1 = (double) constraintSource.weight;
        constraintSource = list2[index];
        double weight2 = (double) constraintSource.weight;
        if ((double) Mathf.Abs((float) (weight1 - weight2)) <= 1.0 / 1000.0)
          continue;
      }
      return false;
    }
    return true;
  }

  private bool AreOffsetsEqual(List<Vector3> list1, List<Vector3> list2)
  {
    if (list1 == list2)
      return true;
    if (list1 == null || list2 == null || list1.Count != list2.Count)
      return false;
    for (int index = 0; index < list1.Count; ++index)
    {
      if ((double) Vector3.SqrMagnitude(list1[index] - list2[index]) > 1.0 / 1000.0)
        return false;
    }
    return true;
  }

  public override void OnPlayableDestroy(Playable playable)
  {
    if ((Object) this.m_TrackBinding == (Object) null || !this.m_TrackBindingInitialized)
      return;
    this.m_FirstFrameHappened = false;
    this.m_TrackBindingInitialized = false;
    this.m_LastFrameCount = -1;
    this.m_ChangedFlags = 0;
  }
}

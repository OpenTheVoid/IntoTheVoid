// Decompiled with JetBrains decompiler
// Type: MyTimeline.DynamicBoneMixerBehaviour
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

#nullable disable
namespace MyTimeline;

public class DynamicBoneMixerBehaviour : PlayableBehaviour
{
  private DynamicBone m_TrackBinding;
  private bool m_FirstFrameHappened;
  private bool m_TrackBindingInitialized;
  private static readonly Vector3 VectorZero = Vector3.zero;
  private const int PARAM_CHANGED_ROOT = 1;
  private const int PARAM_CHANGED_ROOTS = 2;
  private const int PARAM_CHANGED_COLLIDERS = 4;
  private const int PARAM_CHANGED_EXCLUSIONS = 8;
  private const int PARAM_CHANGED_REFERENCE = 16 /*0x10*/;
  private const int PARAM_CHANGED_CURVES = 32 /*0x20*/;
  private const int PARAM_CHANGED_NUMERIC = 64 /*0x40*/;
  private int m_LastFrameCount = -1;
  private int m_ChangedFlags;

  private void InitializeTrackBinding(object playerData)
  {
    if (this.m_TrackBindingInitialized)
      return;
    this.m_TrackBinding = playerData as DynamicBone;
    if ((Object) this.m_TrackBinding == (Object) null)
      return;
    this.m_TrackBindingInitialized = true;
  }

  public override void OnGraphStart(Playable playable)
  {
    this.m_FirstFrameHappened = false;
    this.m_TrackBindingInitialized = false;
  }

  public override void ProcessFrame(Playable playable, FrameData info, object playerData)
  {
    this.InitializeTrackBinding(playerData);
    if ((Object) this.m_TrackBinding == (Object) null)
      return;
    if (!this.m_FirstFrameHappened)
      this.m_FirstFrameHappened = true;
    int inputCount = PlayableExtensions.GetInputCount<Playable>(playable);
    if (inputCount == 0)
      return;
    int frameCount = Time.frameCount;
    if (this.m_LastFrameCount == frameCount)
      return;
    this.m_LastFrameCount = frameCount;
    this.m_ChangedFlags = 0;
    if (inputCount == 1 && (double) PlayableExtensions.GetInputWeight<Playable>(playable, 0) > 0.99000000953674316)
    {
      this.ApplySingleClipParameters(((ScriptPlayable<DynamicBonePlayableBehaviour>) PlayableExtensions.GetInput<Playable>(playable, 0)).GetBehaviour());
    }
    else
    {
      Transform transform1 = this.m_TrackBinding.m_Root;
      List<Transform> list1_1 = this.m_TrackBinding.m_Roots;
      DynamicBone.UpdateMode updateMode = this.m_TrackBinding.m_UpdateMode;
      AnimationCurve dampingDistrib = this.m_TrackBinding.m_DampingDistrib;
      AnimationCurve elasticityDistrib = this.m_TrackBinding.m_ElasticityDistrib;
      AnimationCurve stiffnessDistrib = this.m_TrackBinding.m_StiffnessDistrib;
      AnimationCurve inertDistrib = this.m_TrackBinding.m_InertDistrib;
      AnimationCurve frictionDistrib = this.m_TrackBinding.m_FrictionDistrib;
      AnimationCurve radiusDistrib = this.m_TrackBinding.m_RadiusDistrib;
      List<DynamicBoneColliderBase> list1_2 = this.m_TrackBinding.m_Colliders;
      List<Transform> list1_3 = this.m_TrackBinding.m_Exclusions;
      DynamicBone.FreezeAxis freezeAxis = this.m_TrackBinding.m_FreezeAxis;
      bool distantDisable = this.m_TrackBinding.m_DistantDisable;
      Transform transform2 = this.m_TrackBinding.m_ReferenceObject;
      bool resetOnEnable = this.m_TrackBinding.ResetOnEnable;
      float num1 = 0.0f;
      float num2 = 0.0f;
      float num3 = 0.0f;
      float num4 = 0.0f;
      float num5 = 0.0f;
      float num6 = 0.0f;
      float num7 = 0.0f;
      float num8 = 0.0f;
      float num9 = 0.0f;
      float num10 = 0.0f;
      Vector3 vectorZero1 = DynamicBoneMixerBehaviour.VectorZero;
      Vector3 vectorZero2 = DynamicBoneMixerBehaviour.VectorZero;
      Vector3 vectorZero3 = DynamicBoneMixerBehaviour.VectorZero;
      float num11 = 0.0f;
      int num12 = 0;
      for (int index = 0; index < inputCount; ++index)
      {
        float inputWeight = PlayableExtensions.GetInputWeight<Playable>(playable, index);
        if ((double) inputWeight > 1.0 / 1000.0)
        {
          DynamicBonePlayableBehaviour behaviour = ((ScriptPlayable<DynamicBonePlayableBehaviour>) PlayableExtensions.GetInput<Playable>(playable, index)).GetBehaviour();
          if ((double) inputWeight > (double) num11)
          {
            num11 = inputWeight;
            Transform rootTransform = behaviour.GetRootTransform();
            if ((Object) rootTransform != (Object) transform1)
            {
              transform1 = rootTransform;
              this.m_ChangedFlags |= 1;
            }
            List<Transform> rootsList = behaviour.GetRootsList();
            if (!DynamicBoneMixerBehaviour.AreListsEqual<Transform>(list1_1, rootsList))
            {
              list1_1 = rootsList;
              this.m_ChangedFlags |= 2;
            }
            if (updateMode != behaviour.updateMode)
            {
              updateMode = behaviour.updateMode;
              this.m_ChangedFlags |= 64 /*0x40*/;
            }
            if (!DynamicBoneMixerBehaviour.AreCurvesEqual(dampingDistrib, behaviour.dampingDistrib) || !DynamicBoneMixerBehaviour.AreCurvesEqual(elasticityDistrib, behaviour.elasticityDistrib) || !DynamicBoneMixerBehaviour.AreCurvesEqual(stiffnessDistrib, behaviour.stiffnessDistrib) || !DynamicBoneMixerBehaviour.AreCurvesEqual(inertDistrib, behaviour.inertDistrib) || !DynamicBoneMixerBehaviour.AreCurvesEqual(frictionDistrib, behaviour.frictionDistrib) || !DynamicBoneMixerBehaviour.AreCurvesEqual(radiusDistrib, behaviour.radiusDistrib))
            {
              dampingDistrib = behaviour.dampingDistrib;
              elasticityDistrib = behaviour.elasticityDistrib;
              stiffnessDistrib = behaviour.stiffnessDistrib;
              inertDistrib = behaviour.inertDistrib;
              frictionDistrib = behaviour.frictionDistrib;
              radiusDistrib = behaviour.radiusDistrib;
              this.m_ChangedFlags |= 32 /*0x20*/;
            }
            List<DynamicBoneColliderBase> colliderList = behaviour.GetColliderList();
            if (!DynamicBoneMixerBehaviour.AreListsEqual<DynamicBoneColliderBase>(list1_2, colliderList))
            {
              list1_2 = colliderList;
              this.m_ChangedFlags |= 4;
            }
            List<Transform> exclusionList = behaviour.GetExclusionList();
            if (!DynamicBoneMixerBehaviour.AreListsEqual<Transform>(list1_3, exclusionList))
            {
              list1_3 = exclusionList;
              this.m_ChangedFlags |= 8;
            }
            if (freezeAxis != behaviour.freezeAxis)
            {
              freezeAxis = behaviour.freezeAxis;
              this.m_ChangedFlags |= 64 /*0x40*/;
            }
            if (distantDisable != behaviour.distantDisable)
            {
              distantDisable = behaviour.distantDisable;
              this.m_ChangedFlags |= 64 /*0x40*/;
            }
            Transform referenceObject = behaviour.referenceObject;
            if ((Object) referenceObject != (Object) transform2)
            {
              transform2 = referenceObject;
              this.m_ChangedFlags |= 16 /*0x10*/;
            }
            if (resetOnEnable != behaviour.resetOnEnable)
            {
              resetOnEnable = behaviour.resetOnEnable;
              this.m_ChangedFlags |= 64 /*0x40*/;
            }
          }
          num1 += behaviour.updateRate * inputWeight;
          num2 += behaviour.damping * inputWeight;
          num3 += behaviour.elasticity * inputWeight;
          num4 += behaviour.stiffness * inputWeight;
          num5 += behaviour.inert * inputWeight;
          num6 += behaviour.friction * inputWeight;
          num7 += behaviour.radius * inputWeight;
          num8 += behaviour.endLength * inputWeight;
          vectorZero1.x += behaviour.endOffset.x * inputWeight;
          vectorZero1.y += behaviour.endOffset.y * inputWeight;
          vectorZero1.z += behaviour.endOffset.z * inputWeight;
          vectorZero2.x += behaviour.gravity.x * inputWeight;
          vectorZero2.y += behaviour.gravity.y * inputWeight;
          vectorZero2.z += behaviour.gravity.z * inputWeight;
          vectorZero3.x += behaviour.force.x * inputWeight;
          vectorZero3.y += behaviour.force.y * inputWeight;
          vectorZero3.z += behaviour.force.z * inputWeight;
          num9 += behaviour.blendWeight * inputWeight;
          num10 += behaviour.distanceToObject * inputWeight;
          ++num12;
          this.m_ChangedFlags |= 64 /*0x40*/;
        }
      }
      if ((double) num11 > 0.0)
      {
        if ((this.m_ChangedFlags & 1) != 0 && (Object) transform1 != (Object) null)
          this.m_TrackBinding.m_Root = transform1;
        if ((this.m_ChangedFlags & 16 /*0x10*/) != 0 && (Object) transform2 != (Object) null)
          this.m_TrackBinding.m_ReferenceObject = transform2;
        if ((this.m_ChangedFlags & 2) != 0 && list1_1 != null && list1_1.Count > 0)
          this.m_TrackBinding.m_Roots = list1_1;
        if ((this.m_ChangedFlags & 4) != 0 && list1_2 != null && list1_2.Count > 0)
          this.m_TrackBinding.m_Colliders = list1_2;
        if ((this.m_ChangedFlags & 8) != 0 && list1_3 != null && list1_3.Count > 0)
          this.m_TrackBinding.m_Exclusions = list1_3;
        if ((this.m_ChangedFlags & 32 /*0x20*/) != 0)
        {
          this.m_TrackBinding.m_DampingDistrib = dampingDistrib;
          this.m_TrackBinding.m_ElasticityDistrib = elasticityDistrib;
          this.m_TrackBinding.m_StiffnessDistrib = stiffnessDistrib;
          this.m_TrackBinding.m_InertDistrib = inertDistrib;
          this.m_TrackBinding.m_FrictionDistrib = frictionDistrib;
          this.m_TrackBinding.m_RadiusDistrib = radiusDistrib;
        }
        if ((this.m_ChangedFlags & 64 /*0x40*/) != 0)
        {
          this.m_TrackBinding.m_UpdateMode = updateMode;
          this.m_TrackBinding.m_FreezeAxis = freezeAxis;
          this.m_TrackBinding.m_DistantDisable = distantDisable;
          this.m_TrackBinding.ResetOnEnable = resetOnEnable;
        }
      }
      if (num12 <= 0 || (this.m_ChangedFlags & 64 /*0x40*/) == 0)
        return;
      this.m_TrackBinding.m_UpdateRate = num1;
      this.m_TrackBinding.m_Damping = num2;
      this.m_TrackBinding.m_Elasticity = num3;
      this.m_TrackBinding.m_Stiffness = num4;
      this.m_TrackBinding.m_Inert = num5;
      this.m_TrackBinding.m_Friction = num6;
      this.m_TrackBinding.m_Radius = num7;
      this.m_TrackBinding.m_EndLength = num8;
      this.m_TrackBinding.m_EndOffset = vectorZero1;
      this.m_TrackBinding.m_Gravity = vectorZero2;
      this.m_TrackBinding.m_Force = vectorZero3;
      this.m_TrackBinding.m_BlendWeight = num9;
      this.m_TrackBinding.m_DistanceToObject = num10;
      this.m_TrackBinding.UpdateParameters();
    }
  }

  private void ApplySingleClipParameters(DynamicBonePlayableBehaviour input)
  {
    bool flag = false;
    if ((Object) this.m_TrackBinding.m_Root != (Object) input.GetRootTransform())
    {
      this.m_TrackBinding.m_Root = input.GetRootTransform();
      flag = true;
    }
    this.m_TrackBinding.m_Roots = input.GetRootsList();
    this.m_TrackBinding.m_UpdateRate = input.updateRate;
    this.m_TrackBinding.m_UpdateMode = input.updateMode;
    this.m_TrackBinding.m_Damping = input.damping;
    this.m_TrackBinding.m_DampingDistrib = input.dampingDistrib;
    this.m_TrackBinding.m_Elasticity = input.elasticity;
    this.m_TrackBinding.m_ElasticityDistrib = input.elasticityDistrib;
    this.m_TrackBinding.m_Stiffness = input.stiffness;
    this.m_TrackBinding.m_StiffnessDistrib = input.stiffnessDistrib;
    this.m_TrackBinding.m_Inert = input.inert;
    this.m_TrackBinding.m_InertDistrib = input.inertDistrib;
    this.m_TrackBinding.m_Friction = input.friction;
    this.m_TrackBinding.m_FrictionDistrib = input.frictionDistrib;
    this.m_TrackBinding.m_Radius = input.radius;
    this.m_TrackBinding.m_RadiusDistrib = input.radiusDistrib;
    this.m_TrackBinding.m_EndLength = input.endLength;
    this.m_TrackBinding.m_EndOffset = input.endOffset;
    this.m_TrackBinding.m_Gravity = input.gravity;
    this.m_TrackBinding.m_Force = input.force;
    this.m_TrackBinding.m_BlendWeight = input.blendWeight;
    this.m_TrackBinding.m_Colliders = input.GetColliderList();
    this.m_TrackBinding.m_Exclusions = input.GetExclusionList();
    this.m_TrackBinding.m_FreezeAxis = input.freezeAxis;
    this.m_TrackBinding.m_DistantDisable = input.distantDisable;
    this.m_TrackBinding.m_ReferenceObject = input.referenceObject;
    this.m_TrackBinding.m_DistanceToObject = input.distanceToObject;
    this.m_TrackBinding.ResetOnEnable = input.resetOnEnable;
    if (!flag)
      return;
    this.m_TrackBinding.UpdateParameters();
  }

  private static bool AreListsEqual<T>(List<T> list1, List<T> list2)
  {
    if (list1 == list2)
      return true;
    if (list1 == null || list2 == null || list1.Count != list2.Count)
      return false;
    for (int index = 0; index < list1.Count; ++index)
    {
      if (!object.Equals((object) list1[index], (object) list2[index]))
        return false;
    }
    return true;
  }

  private static bool AreCurvesEqual(AnimationCurve curve1, AnimationCurve curve2)
  {
    if (curve1.Equals(curve2))
      return true;
    return curve1 != null && curve2 != null && curve1.keys.Length == curve2.keys.Length;
  }
}

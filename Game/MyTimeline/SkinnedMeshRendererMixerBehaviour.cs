// Decompiled with JetBrains decompiler
// Type: MyTimeline.SkinnedMeshRendererMixerBehaviour
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering;

#nullable disable
namespace MyTimeline;

public class SkinnedMeshRendererMixerBehaviour : PlayableBehaviour
{
  private SkinnedMeshRenderer m_TrackBinding;
  private bool m_FirstFrameHappened;
  private bool m_TrackBindingInitialized;
  private List<Material> m_LoadedMaterials = new List<Material>();
  private const int PARAM_CHANGED_QUALITY = 1;
  private const int PARAM_CHANGED_OFFSCREEN = 2;
  private const int PARAM_CHANGED_ROOTBONE = 4;
  private const int PARAM_CHANGED_SHADOW = 8;
  private const int PARAM_CHANGED_LIGHTPROBE = 16 /*0x10*/;
  private const int PARAM_CHANGED_OCCLUSION = 32 /*0x20*/;
  private const int PARAM_CHANGED_RENDERLAYER = 64 /*0x40*/;
  private const int PARAM_CHANGED_MATERIALS = 128 /*0x80*/;
  private int m_LastFrameCount = -1;
  private int m_ChangedFlags;
  private List<Material> _selectedMaterials;

  private void InitializeTrackBinding(object playerData)
  {
    if (this.m_TrackBindingInitialized)
      return;
    this.m_TrackBinding = playerData as SkinnedMeshRenderer;
    if ((Object) this.m_TrackBinding == (Object) null)
      return;
    this._selectedMaterials = new List<Material>();
    this.m_TrackBindingInitialized = true;
  }

  public override void OnGraphStart(Playable playable)
  {
    this.m_FirstFrameHappened = false;
    this.m_TrackBindingInitialized = false;
    this.m_LoadedMaterials.Clear();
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
          this.ApplySingleClipParameters(((ScriptPlayable<SkinnedMeshRendererPlayableBehaviour>) PlayableExtensions.GetInput<Playable>(playable, 0)).GetBehaviour());
          if (this.m_FirstFrameHappened)
            return;
          this.m_FirstFrameHappened = true;
          return;
        }
        break;
    }
    SkinQuality skinQuality = this.m_TrackBinding.quality;
    bool updateWhenOffscreen = this.m_TrackBinding.updateWhenOffscreen;
    Transform transform1 = this.m_TrackBinding.rootBone;
    ShadowCastingMode shadowCastingMode = this.m_TrackBinding.shadowCastingMode;
    bool staticShadowCaster = this.m_TrackBinding.staticShadowCaster;
    LightProbeUsage lightProbeUsage = this.m_TrackBinding.lightProbeUsage;
    Transform transform2 = this.m_TrackBinding.probeAnchor;
    bool flag = this.m_TrackBinding.allowOcclusionWhenDynamic;
    uint renderingLayerMask = this.m_TrackBinding.renderingLayerMask;
    this._selectedMaterials?.Clear();
    float num1 = 0.0f;
    int num2 = 0;
    for (int index = 0; index < inputCount; ++index)
    {
      float inputWeight = PlayableExtensions.GetInputWeight<Playable>(playable, index);
      if ((double) inputWeight > 1.0 / 1000.0)
      {
        SkinnedMeshRendererPlayableBehaviour behaviour = ((ScriptPlayable<SkinnedMeshRendererPlayableBehaviour>) PlayableExtensions.GetInput<Playable>(playable, index)).GetBehaviour();
        if ((double) inputWeight > (double) num1)
        {
          num1 = inputWeight;
          if (skinQuality != behaviour.skinQuality)
          {
            skinQuality = behaviour.skinQuality;
            this.m_ChangedFlags |= 1;
          }
          if (updateWhenOffscreen != behaviour.updateWhenOffscreen)
          {
            updateWhenOffscreen = behaviour.updateWhenOffscreen;
            this.m_ChangedFlags |= 2;
          }
          if (shadowCastingMode != behaviour.shadowCastingMode || staticShadowCaster != behaviour.staticShadowCaster)
          {
            shadowCastingMode = behaviour.shadowCastingMode;
            staticShadowCaster = behaviour.staticShadowCaster;
            this.m_ChangedFlags |= 8;
          }
          if (lightProbeUsage != behaviour.lightProbeUsage)
          {
            lightProbeUsage = behaviour.lightProbeUsage;
            this.m_ChangedFlags |= 16 /*0x10*/;
          }
          if (flag != behaviour.dynamicOcclusion)
          {
            flag = behaviour.dynamicOcclusion;
            this.m_ChangedFlags |= 32 /*0x20*/;
          }
          if ((int) renderingLayerMask != (int) behaviour.renderingLayerMask)
          {
            renderingLayerMask = behaviour.renderingLayerMask;
            this.m_ChangedFlags |= 64 /*0x40*/;
          }
          Transform rootBoneTransform = behaviour.GetRootBoneTransform();
          if ((Object) transform1 != (Object) rootBoneTransform)
          {
            transform1 = rootBoneTransform;
            this.m_ChangedFlags |= 4;
          }
          Transform probeAnchorTransform = behaviour.GetProbeAnchorTransform();
          if ((Object) transform2 != (Object) probeAnchorTransform)
          {
            transform2 = probeAnchorTransform;
            this.m_ChangedFlags |= 16 /*0x10*/;
          }
        }
        ++num2;
      }
    }
    if ((double) num1 > 0.0)
    {
      if ((this.m_ChangedFlags & 1) != 0)
        this.m_TrackBinding.quality = skinQuality;
      if ((this.m_ChangedFlags & 2) != 0)
        this.m_TrackBinding.updateWhenOffscreen = updateWhenOffscreen;
      if ((this.m_ChangedFlags & 4) != 0 && (Object) transform1 != (Object) null)
        this.m_TrackBinding.rootBone = transform1;
      if ((this.m_ChangedFlags & 8) != 0)
      {
        this.m_TrackBinding.shadowCastingMode = shadowCastingMode;
        this.m_TrackBinding.staticShadowCaster = staticShadowCaster;
      }
      if ((this.m_ChangedFlags & 16 /*0x10*/) != 0)
      {
        this.m_TrackBinding.lightProbeUsage = lightProbeUsage;
        this.m_TrackBinding.probeAnchor = transform2;
      }
      if ((this.m_ChangedFlags & 32 /*0x20*/) != 0)
        this.m_TrackBinding.allowOcclusionWhenDynamic = flag;
      if ((this.m_ChangedFlags & 64 /*0x40*/) != 0)
        this.m_TrackBinding.renderingLayerMask = renderingLayerMask;
    }
    if (this.m_FirstFrameHappened)
      return;
    this.m_FirstFrameHappened = true;
  }

  private void ApplySingleClipParameters(SkinnedMeshRendererPlayableBehaviour input)
  {
    if (this.m_TrackBinding.quality != input.skinQuality)
      this.m_TrackBinding.quality = input.skinQuality;
    if (this.m_TrackBinding.updateWhenOffscreen != input.updateWhenOffscreen)
      this.m_TrackBinding.updateWhenOffscreen = input.updateWhenOffscreen;
    if (this.m_TrackBinding.shadowCastingMode != input.shadowCastingMode)
      this.m_TrackBinding.shadowCastingMode = input.shadowCastingMode;
    if (this.m_TrackBinding.staticShadowCaster != input.staticShadowCaster)
      this.m_TrackBinding.staticShadowCaster = input.staticShadowCaster;
    if (this.m_TrackBinding.lightProbeUsage != input.lightProbeUsage)
      this.m_TrackBinding.lightProbeUsage = input.lightProbeUsage;
    if (this.m_TrackBinding.allowOcclusionWhenDynamic != input.dynamicOcclusion)
      this.m_TrackBinding.allowOcclusionWhenDynamic = input.dynamicOcclusion;
    if ((int) this.m_TrackBinding.renderingLayerMask != (int) input.renderingLayerMask)
      this.m_TrackBinding.renderingLayerMask = input.renderingLayerMask;
    Transform rootBoneTransform = input.GetRootBoneTransform();
    if ((Object) rootBoneTransform != (Object) null && (Object) this.m_TrackBinding.rootBone != (Object) rootBoneTransform)
      this.m_TrackBinding.rootBone = rootBoneTransform;
    Transform probeAnchorTransform = input.GetProbeAnchorTransform();
    if ((Object) probeAnchorTransform != (Object) null && (Object) this.m_TrackBinding.probeAnchor != (Object) probeAnchorTransform)
      this.m_TrackBinding.probeAnchor = probeAnchorTransform;
    List<Material> materials = input.GetMaterials();
    if (materials == null || materials.Count <= 0)
      return;
    this.m_TrackBinding.materials = materials.ToArray();
  }

  private bool AreMaterialsEqual(List<Material> list1, List<Material> list2)
  {
    if (list1 == list2)
      return true;
    if (list1 == null || list2 == null || list1.Count != list2.Count)
      return false;
    for (int index = 0; index < list1.Count; ++index)
    {
      if ((Object) list1[index] != (Object) list2[index])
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

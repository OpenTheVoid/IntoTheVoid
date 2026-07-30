// Decompiled with JetBrains decompiler
// Type: PostProcessEffectManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;
using TPS.RunTime;
using TPS.RunTime.GameEvent;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

#nullable disable
public class PostProcessEffectManager
{
  private Dictionary<string, PostProcessEffectManager.VolumeEffectData> m_ManagedVolumes = new Dictionary<string, PostProcessEffectManager.VolumeEffectData>();
  private PriorityDataStructure<PriorityFloat> m_ColorLookupManager;
  private PriorityDataStructure<PriorityTexture> m_TextureManager;
  private PriorityDataStructure<PriorityVector4Int> m_RadialBlurManager;
  private PriorityDataStructure<PriorityFloat> m_ChromaticAberrationManager;
  private PriorityDataStructure<PriorityFloat> m_MotionBlurManager;
  private PriorityDataStructure<PriorityVector3> m_DepthOfFieldManager;
  private PriorityDataStructure<PriorityVector4> m_LiftManager;
  private PriorityDataStructure<PriorityVector4> m_GammaManager;
  private PriorityDataStructure<PriorityVector4> m_GainManager;
  private PriorityDataStructure<PriorityHalfTone> m_HalfToneManager;
  private PriorityDataStructure<PriorityFloat> m_BloomManager;
  private PriorityDataStructure<PriorityFloat> m_VignetteManager;
  private PriorityDataStructure<PriorityFloat> m_LensDistortionManager;
  private PriorityDataStructure<PriorityVector4> m_ColorAdjustmentsManager;
  private readonly HashSet<PostProcessEffectManager.EffectType> m_DirtyEffects = new HashSet<PostProcessEffectManager.EffectType>();
  private bool m_IsInitialized;
  private PostProcessingLevel m_CurrentLevel = PostProcessingLevel.High;
  private Action m_UpdateActions;
  private float m_LastUpdateTime;
  private const float UPDATE_INTERVAL = 0.016f;
  private Texture oldTexture;
  private List<PostProcessEffectManager.CrossDoorEffectState> m_ActiveCrossDoorEffects = new List<PostProcessEffectManager.CrossDoorEffectState>();

  private string GenerateUniqueKey(int volumeId, Volume volume)
  {
    return $"{volumeId}_{volume.GetInstanceID()}";
  }

  public event Action<PostProcessingLevel> OnQualityLevelChanged;

  public void Initialize()
  {
    if (this.m_IsInitialized)
      return;
    this.InitializePriorityManagers();
    this.InitializeUpdateActions();
    this.m_IsInitialized = true;
  }

  public void AddVolume(int volumeId, Volume volume)
  {
    if ((UnityEngine.Object) volume == (UnityEngine.Object) null)
    {
      LogManager.LogError($"添加Volume失败：参数无效 volumeId={volumeId}, volume={volume}");
    }
    else
    {
      string uniqueKey = this.GenerateUniqueKey(volumeId, volume);
      this.m_ManagedVolumes.ContainsKey(uniqueKey);
      PostProcessEffectManager.VolumeEffectData volumeData = new PostProcessEffectManager.VolumeEffectData(volumeId, volume);
      this.m_ManagedVolumes[uniqueKey] = volumeData;
      this.InitializeVolumeEffectComponents(volumeData);
      this.ApplyQualitySettingsToVolume(volumeData, this.m_CurrentLevel);
    }
  }

  public void RemoveVolume(int volumeId, Volume volume)
  {
    string uniqueKey = this.GenerateUniqueKey(volumeId, volume);
    PostProcessEffectManager.VolumeEffectData volumeData;
    if (!this.m_ManagedVolumes.TryGetValue(uniqueKey, out volumeData))
      return;
    this.RestoreVolumeConfiguration(volumeData);
    this.m_ManagedVolumes.Remove(uniqueKey);
  }

  public void SetPostProcessingLevelForAllVolumes(PostProcessingLevel level)
  {
    if (this.m_CurrentLevel == level)
      return;
    int currentLevel = (int) this.m_CurrentLevel;
    this.m_CurrentLevel = level;
    foreach (PostProcessEffectManager.VolumeEffectData volumeData in this.m_ManagedVolumes.Values)
      this.ApplyQualitySettingsToVolume(volumeData, level);
    this.MarkAllEffectsDirty();
    Action<PostProcessingLevel> qualityLevelChanged = this.OnQualityLevelChanged;
    if (qualityLevelChanged == null)
      return;
    qualityLevelChanged(level);
  }

  private void ApplyQualitySettingsToVolume(
    PostProcessEffectManager.VolumeEffectData volumeData,
    PostProcessingLevel level)
  {
    if ((UnityEngine.Object) volumeData?.volume?.profile == (UnityEngine.Object) null)
      return;
    if (!volumeData.hasBackup)
      this.BackupVolumeConfiguration(volumeData);
    switch (level)
    {
      case PostProcessingLevel.Low:
        this.ApplyLowQualitySettingsToVolume(volumeData);
        break;
      case PostProcessingLevel.Middle:
        this.ApplyMidQualitySettingsToVolume(volumeData);
        break;
      case PostProcessingLevel.High:
        this.RestoreVolumeConfiguration(volumeData);
        break;
    }
  }

  private void BackupVolumeConfiguration(
    PostProcessEffectManager.VolumeEffectData volumeData)
  {
    if (volumeData.hasBackup)
      return;
    volumeData.originalActiveStates.Clear();
    volumeData.originalValues.Clear();
    foreach (KeyValuePair<PostProcessEffectManager.EffectType, VolumeComponent> effectComponent in volumeData.effectComponents)
    {
      PostProcessEffectManager.EffectType key = effectComponent.Key;
      VolumeComponent volumeComponent = effectComponent.Value;
      if ((UnityEngine.Object) volumeComponent != (UnityEngine.Object) null)
        volumeData.originalActiveStates[key] = volumeComponent.active;
    }
    volumeData.hasBackup = true;
  }

  private void ApplyLowQualitySettingsToVolume(
    PostProcessEffectManager.VolumeEffectData volumeData)
  {
    this.SetVolumeEffectActive(volumeData, PostProcessEffectManager.EffectType.ColorLookup, false);
    this.SetVolumeEffectActive(volumeData, PostProcessEffectManager.EffectType.RadialBlur, false);
    this.SetVolumeEffectActive(volumeData, PostProcessEffectManager.EffectType.MotionBlur, false);
    this.SetVolumeEffectActive(volumeData, PostProcessEffectManager.EffectType.ChromaticAberration, false);
    this.SetVolumeEffectActive(volumeData, PostProcessEffectManager.EffectType.DepthOfField, false);
    this.SetVolumeEffectActive(volumeData, PostProcessEffectManager.EffectType.HalfTone, false);
    this.SetVolumeEffectActive(volumeData, PostProcessEffectManager.EffectType.Bloom, false);
    this.SetVolumeEffectActive(volumeData, PostProcessEffectManager.EffectType.LensDistortion, false);
    this.SetVolumeEffectActive(volumeData, PostProcessEffectManager.EffectType.ColorAdjustments, false);
    this.SetVolumeEffectActive(volumeData, PostProcessEffectManager.EffectType.Vignette, false);
    this.SetVolumeEffectActive(volumeData, PostProcessEffectManager.EffectType.LiftGammaGain, false);
  }

  private void ApplyMidQualitySettingsToVolume(
    PostProcessEffectManager.VolumeEffectData volumeData)
  {
    this.RestoreVolumeConfiguration(volumeData);
    this.SetVolumeEffectActive(volumeData, PostProcessEffectManager.EffectType.RadialBlur, false);
    this.SetVolumeEffectActive(volumeData, PostProcessEffectManager.EffectType.MotionBlur, false);
    this.SetVolumeEffectActive(volumeData, PostProcessEffectManager.EffectType.DepthOfField, false);
  }

  private void RestoreVolumeConfiguration(
    PostProcessEffectManager.VolumeEffectData volumeData)
  {
    if (!volumeData.hasBackup)
      return;
    foreach (KeyValuePair<PostProcessEffectManager.EffectType, bool> originalActiveState in volumeData.originalActiveStates)
    {
      PostProcessEffectManager.EffectType key = originalActiveState.Key;
      bool active = originalActiveState.Value;
      this.SetVolumeEffectActive(volumeData, key, active);
    }
  }

  private void SetVolumeEffectActive(
    PostProcessEffectManager.VolumeEffectData volumeData,
    PostProcessEffectManager.EffectType effectType,
    bool active)
  {
    VolumeComponent volumeComponent;
    if (!volumeData.effectComponents.TryGetValue(effectType, out volumeComponent) || !((UnityEngine.Object) volumeComponent != (UnityEngine.Object) null))
      return;
    volumeComponent.active = active;
  }

  private void InitializeVolumeEffectComponents(
    PostProcessEffectManager.VolumeEffectData volumeData)
  {
    if ((UnityEngine.Object) volumeData?.volume?.profile == (UnityEngine.Object) null)
      return;
    volumeData.effectComponents.Clear();
    volumeData.effectComponents[PostProcessEffectManager.EffectType.ColorLookup] = (VolumeComponent) this.TryGetOrAddVolumeComponent<ColorLookup>(volumeData.volume);
    volumeData.effectComponents[PostProcessEffectManager.EffectType.RadialBlur] = (VolumeComponent) this.TryGetOrAddVolumeComponent<RadialBlur>(volumeData.volume);
    volumeData.effectComponents[PostProcessEffectManager.EffectType.MotionBlur] = (VolumeComponent) this.TryGetOrAddVolumeComponent<MotionBlur>(volumeData.volume);
    volumeData.effectComponents[PostProcessEffectManager.EffectType.ChromaticAberration] = (VolumeComponent) this.TryGetOrAddVolumeComponent<ChromaticAberration>(volumeData.volume);
    volumeData.effectComponents[PostProcessEffectManager.EffectType.DepthOfField] = (VolumeComponent) this.TryGetOrAddVolumeComponent<DepthOfField>(volumeData.volume);
    volumeData.effectComponents[PostProcessEffectManager.EffectType.LiftGammaGain] = (VolumeComponent) this.TryGetOrAddVolumeComponent<LiftGammaGain>(volumeData.volume);
    volumeData.effectComponents[PostProcessEffectManager.EffectType.HalfTone] = (VolumeComponent) this.TryGetOrAddVolumeComponent<HalfTone>(volumeData.volume);
    volumeData.effectComponents[PostProcessEffectManager.EffectType.Tonemapping] = (VolumeComponent) this.TryGetOrAddVolumeComponent<Tonemapping>(volumeData.volume);
    volumeData.effectComponents[PostProcessEffectManager.EffectType.ShadowsMidtonesHighlights] = (VolumeComponent) this.TryGetOrAddVolumeComponent<ShadowsMidtonesHighlights>(volumeData.volume);
    volumeData.effectComponents[PostProcessEffectManager.EffectType.Bloom] = (VolumeComponent) this.TryGetOrAddVolumeComponent<Bloom>(volumeData.volume);
    volumeData.effectComponents[PostProcessEffectManager.EffectType.Vignette] = (VolumeComponent) this.TryGetOrAddVolumeComponent<Vignette>(volumeData.volume);
    volumeData.effectComponents[PostProcessEffectManager.EffectType.LensDistortion] = (VolumeComponent) this.TryGetOrAddVolumeComponent<LensDistortion>(volumeData.volume);
    volumeData.effectComponents[PostProcessEffectManager.EffectType.ColorAdjustments] = (VolumeComponent) this.TryGetOrAddVolumeComponent<ColorAdjustments>(volumeData.volume);
  }

  private T TryGetOrAddVolumeComponent<T>(Volume volume) where T : VolumeComponent, new()
  {
    if ((UnityEngine.Object) volume?.profile == (UnityEngine.Object) null)
      return default (T);
    T component;
    volume.profile.TryGet<T>(out component);
    if ((UnityEngine.Object) component == (UnityEngine.Object) null)
      component = volume.profile.Add<T>();
    return component;
  }

  public void AutoDiscoverVolumes()
  {
    foreach (VolumeFollowCamera volumeFollowCamera in UnityEngine.Object.FindObjectsByType<VolumeFollowCamera>(FindObjectsSortMode.None))
    {
      Volume volume = volumeFollowCamera.Volume;
      if ((UnityEngine.Object) volume != (UnityEngine.Object) null)
        this.AddVolume(volumeFollowCamera.VolumeId, volume);
    }
  }

  public T GetVolumeEffectComponent<T>(
    string volumeId,
    PostProcessEffectManager.EffectType effectType)
    where T : VolumeComponent
  {
    PostProcessEffectManager.VolumeEffectData volumeEffectData;
    VolumeComponent volumeComponent;
    return this.m_ManagedVolumes.TryGetValue(volumeId, out volumeEffectData) && volumeEffectData.effectComponents.TryGetValue(effectType, out volumeComponent) ? volumeComponent as T : default (T);
  }

  public List<string> GetManagedVolumeIds()
  {
    return new List<string>((IEnumerable<string>) this.m_ManagedVolumes.Keys);
  }

  public bool HasManagedVolume(string volumeId) => this.m_ManagedVolumes.ContainsKey(volumeId);

  public void SetPostProcessingLevel(PostProcessingLevel level)
  {
    this.SetPostProcessingLevelForAllVolumes(level);
  }

  public void UpdateDirtyEffects()
  {
    if (!this.m_IsInitialized)
      return;
    float unscaledTime = Time.unscaledTime;
    if ((double) unscaledTime - (double) this.m_LastUpdateTime < 0.016000000759959221)
      return;
    this.m_LastUpdateTime = unscaledTime;
    this.UpdateCrossDoorEffects();
    Action updateActions = this.m_UpdateActions;
    if (updateActions != null)
      updateActions();
    this.m_DirtyEffects.Clear();
  }

  public void UpdateAllEffects()
  {
    this.MarkAllEffectsDirty();
    this.UpdateDirtyEffects();
  }

  public void AddColorLookup(PriorityFloat data) => this.m_ColorLookupManager?.Add(data);

  public void RemoveColorLookup(PriorityFloat data)
  {
    this.m_ColorLookupManager?.Remove(data);
    this.MarkEffectDirty(PostProcessEffectManager.EffectType.ColorLookup);
  }

  public void AddTexture(PriorityTexture data) => this.m_TextureManager?.Add(data);

  public void RemoveTexture(PriorityTexture data) => this.m_TextureManager?.Remove(data);

  public void AddRadialBlur(PriorityVector4Int data) => this.m_RadialBlurManager?.Add(data);

  public void RemoveRadialBlur(PriorityVector4Int data)
  {
    this.m_RadialBlurManager?.Remove(data);
    this.MarkEffectDirty(PostProcessEffectManager.EffectType.RadialBlur);
  }

  public void AddMotionBlur(PriorityFloat data) => this.m_MotionBlurManager?.Add(data);

  public void RemoveMotionBlur(PriorityFloat data)
  {
    this.m_MotionBlurManager?.Remove(data);
    this.MarkEffectDirty(PostProcessEffectManager.EffectType.MotionBlur);
  }

  public void AddChromaticAberration(PriorityFloat data)
  {
    this.m_ChromaticAberrationManager?.Add(data);
  }

  public void RemoveChromaticAberration(PriorityFloat data)
  {
    this.m_ChromaticAberrationManager?.Remove(data);
    this.MarkEffectDirty(PostProcessEffectManager.EffectType.ChromaticAberration);
  }

  public void AddDepthOfField(PriorityVector3 data) => this.m_DepthOfFieldManager?.Add(data);

  public void RemoveDepthOfField(PriorityVector3 data)
  {
    this.m_DepthOfFieldManager?.Remove(data);
    this.MarkEffectDirty(PostProcessEffectManager.EffectType.DepthOfField);
  }

  public void AddLiftGammaGain(PriorityVector4 data) => this.m_LiftManager?.Add(data);

  public void RemoveLiftGammaGain(PriorityVector4 data)
  {
    this.m_LiftManager?.Remove(data);
    this.MarkEffectDirty(PostProcessEffectManager.EffectType.LiftGammaGain);
  }

  public void AddHalfTone(PriorityHalfTone data) => this.m_HalfToneManager?.Add(data);

  public void RemoveHalfTone(PriorityHalfTone data)
  {
    this.m_HalfToneManager?.Remove(data);
    this.MarkEffectDirty(PostProcessEffectManager.EffectType.HalfTone);
  }

  private void InitializePriorityManagers()
  {
    this.m_ColorLookupManager = new PriorityDataStructure<PriorityFloat>();
    this.m_TextureManager = new PriorityDataStructure<PriorityTexture>();
    this.m_RadialBlurManager = new PriorityDataStructure<PriorityVector4Int>();
    this.m_ChromaticAberrationManager = new PriorityDataStructure<PriorityFloat>();
    this.m_MotionBlurManager = new PriorityDataStructure<PriorityFloat>();
    this.m_DepthOfFieldManager = new PriorityDataStructure<PriorityVector3>();
    this.m_LiftManager = new PriorityDataStructure<PriorityVector4>();
    this.m_GammaManager = new PriorityDataStructure<PriorityVector4>();
    this.m_GainManager = new PriorityDataStructure<PriorityVector4>();
    this.m_HalfToneManager = new PriorityDataStructure<PriorityHalfTone>();
  }

  private void InitializeUpdateActions()
  {
    this.m_UpdateActions += new Action(this.UpdateColorLookup);
    this.m_UpdateActions += new Action(this.UpdateTexture);
    this.m_UpdateActions += new Action(this.UpdateRadialBlur);
    this.m_UpdateActions += new Action(this.UpdateMotionBlur);
    this.m_UpdateActions += new Action(this.UpdateChromaticAberration);
    this.m_UpdateActions += new Action(this.UpdateDepthOfField);
    this.m_UpdateActions += new Action(this.UpdateLiftGammaGain);
    this.m_UpdateActions += new Action(this.UpdateHalfTone);
  }

  private void MarkEffectDirty(PostProcessEffectManager.EffectType effectType)
  {
    this.m_DirtyEffects.Add(effectType);
  }

  private void MarkAllEffectsDirty()
  {
    foreach (PostProcessEffectManager.EffectType effectType in Enum.GetValues(typeof (PostProcessEffectManager.EffectType)))
      this.m_DirtyEffects.Add(effectType);
  }

  private void UpdateColorLookup()
  {
    PriorityFloat topPriorityData = this.m_ColorLookupManager.GetTopPriorityData();
    if (topPriorityData == null)
    {
      if (this.m_DirtyEffects.Count <= 0 || !this.m_DirtyEffects.Remove(PostProcessEffectManager.EffectType.ColorLookup))
        return;
      foreach (PostProcessEffectManager.VolumeEffectData volumeEffectData in this.m_ManagedVolumes.Values)
      {
        ColorLookup valueOrDefault = CollectionExtensions.GetValueOrDefault<PostProcessEffectManager.EffectType, VolumeComponent>((IReadOnlyDictionary<PostProcessEffectManager.EffectType, VolumeComponent>) volumeEffectData.effectComponents, PostProcessEffectManager.EffectType.ColorLookup) as ColorLookup;
        if (!((UnityEngine.Object) valueOrDefault == (UnityEngine.Object) null))
        {
          valueOrDefault.active = false;
          valueOrDefault.contribution.overrideState = false;
        }
      }
    }
    else
    {
      foreach (PostProcessEffectManager.VolumeEffectData volumeEffectData in this.m_ManagedVolumes.Values)
      {
        ColorLookup valueOrDefault = CollectionExtensions.GetValueOrDefault<PostProcessEffectManager.EffectType, VolumeComponent>((IReadOnlyDictionary<PostProcessEffectManager.EffectType, VolumeComponent>) volumeEffectData.effectComponents, PostProcessEffectManager.EffectType.ColorLookup) as ColorLookup;
        if (!((UnityEngine.Object) valueOrDefault == (UnityEngine.Object) null))
        {
          if (this.m_CurrentLevel == PostProcessingLevel.Low)
          {
            valueOrDefault.active = false;
          }
          else
          {
            valueOrDefault.active = true;
            valueOrDefault.contribution.overrideState = true;
            valueOrDefault.contribution.value = topPriorityData.value;
          }
        }
      }
    }
  }

  private void UpdateTexture()
  {
    if (this.m_CurrentLevel == PostProcessingLevel.Low)
      return;
    PriorityTexture topPriorityData = this.m_TextureManager.GetTopPriorityData();
    if (topPriorityData == null)
      return;
    Texture texture = topPriorityData.value;
    if (!((UnityEngine.Object) this.oldTexture != (UnityEngine.Object) texture))
      return;
    foreach (PostProcessEffectManager.VolumeEffectData volumeEffectData in this.m_ManagedVolumes.Values)
    {
      ColorLookup valueOrDefault = CollectionExtensions.GetValueOrDefault<PostProcessEffectManager.EffectType, VolumeComponent>((IReadOnlyDictionary<PostProcessEffectManager.EffectType, VolumeComponent>) volumeEffectData.effectComponents, PostProcessEffectManager.EffectType.ColorLookup) as ColorLookup;
      if ((UnityEngine.Object) valueOrDefault != (UnityEngine.Object) null)
      {
        VolumeParameter<Texture> parameter = new VolumeParameter<Texture>()
        {
          value = texture
        };
        valueOrDefault.texture.SetValue((VolumeParameter) parameter);
      }
    }
    this.oldTexture = texture;
  }

  private void UpdateRadialBlur()
  {
    PriorityVector4Int topPriorityData = this.m_RadialBlurManager.GetTopPriorityData();
    if (topPriorityData == null)
    {
      if (this.m_DirtyEffects.Count <= 0 || !this.m_DirtyEffects.Remove(PostProcessEffectManager.EffectType.RadialBlur))
        return;
      foreach (PostProcessEffectManager.VolumeEffectData volumeEffectData in this.m_ManagedVolumes.Values)
      {
        RadialBlur valueOrDefault = CollectionExtensions.GetValueOrDefault<PostProcessEffectManager.EffectType, VolumeComponent>((IReadOnlyDictionary<PostProcessEffectManager.EffectType, VolumeComponent>) volumeEffectData.effectComponents, PostProcessEffectManager.EffectType.RadialBlur) as RadialBlur;
        if (!((UnityEngine.Object) valueOrDefault == (UnityEngine.Object) null))
          this.SetRadialBlurInactive(valueOrDefault);
      }
    }
    else
    {
      foreach (PostProcessEffectManager.VolumeEffectData volumeEffectData in this.m_ManagedVolumes.Values)
      {
        RadialBlur valueOrDefault = CollectionExtensions.GetValueOrDefault<PostProcessEffectManager.EffectType, VolumeComponent>((IReadOnlyDictionary<PostProcessEffectManager.EffectType, VolumeComponent>) volumeEffectData.effectComponents, PostProcessEffectManager.EffectType.RadialBlur) as RadialBlur;
        if (!((UnityEngine.Object) valueOrDefault == (UnityEngine.Object) null))
        {
          switch (this.m_CurrentLevel)
          {
            case PostProcessingLevel.Low:
            case PostProcessingLevel.Middle:
              this.SetRadialBlurInactive(valueOrDefault);
              continue;
            default:
              valueOrDefault.active = true;
              valueOrDefault.radialCenterX.overrideState = true;
              valueOrDefault.radialCenterY.overrideState = true;
              valueOrDefault.blurRadius.overrideState = true;
              valueOrDefault.blurRange.overrideState = true;
              valueOrDefault.loopStep.overrideState = true;
              valueOrDefault.radialCenterX.value = topPriorityData.value1.x;
              valueOrDefault.radialCenterY.value = topPriorityData.value1.y;
              valueOrDefault.blurRadius.value = topPriorityData.value1.z;
              valueOrDefault.blurRange.value = topPriorityData.value1.w;
              valueOrDefault.loopStep.value = topPriorityData.value2;
              continue;
          }
        }
      }
    }
  }

  private void SetRadialBlurInactive(RadialBlur radialBlur)
  {
    if ((UnityEngine.Object) radialBlur == (UnityEngine.Object) null)
      return;
    radialBlur.active = false;
    radialBlur.radialCenterX.overrideState = false;
    radialBlur.radialCenterY.overrideState = false;
    radialBlur.blurRadius.overrideState = false;
    radialBlur.blurRange.overrideState = false;
    radialBlur.loopStep.overrideState = false;
    radialBlur.radialCenterX.value = 0.0f;
    radialBlur.radialCenterY.value = 0.0f;
    radialBlur.blurRadius.value = 0.0f;
    radialBlur.blurRange.value = 0.0f;
    radialBlur.loopStep.value = 0;
  }

  private void UpdateMotionBlur()
  {
    PriorityFloat topPriorityData = this.m_MotionBlurManager.GetTopPriorityData();
    if (topPriorityData == null)
    {
      if (this.m_DirtyEffects.Count <= 0 || !this.m_DirtyEffects.Remove(PostProcessEffectManager.EffectType.MotionBlur))
        return;
      foreach (PostProcessEffectManager.VolumeEffectData volumeEffectData in this.m_ManagedVolumes.Values)
      {
        MotionBlur valueOrDefault = CollectionExtensions.GetValueOrDefault<PostProcessEffectManager.EffectType, VolumeComponent>((IReadOnlyDictionary<PostProcessEffectManager.EffectType, VolumeComponent>) volumeEffectData.effectComponents, PostProcessEffectManager.EffectType.MotionBlur) as MotionBlur;
        if (!((UnityEngine.Object) valueOrDefault == (UnityEngine.Object) null))
        {
          valueOrDefault.active = false;
          valueOrDefault.intensity.overrideState = false;
          valueOrDefault.intensity.value = 0.0f;
        }
      }
    }
    else
    {
      foreach (PostProcessEffectManager.VolumeEffectData volumeEffectData in this.m_ManagedVolumes.Values)
      {
        MotionBlur valueOrDefault = CollectionExtensions.GetValueOrDefault<PostProcessEffectManager.EffectType, VolumeComponent>((IReadOnlyDictionary<PostProcessEffectManager.EffectType, VolumeComponent>) volumeEffectData.effectComponents, PostProcessEffectManager.EffectType.MotionBlur) as MotionBlur;
        if (!((UnityEngine.Object) valueOrDefault == (UnityEngine.Object) null))
        {
          if (this.m_CurrentLevel == PostProcessingLevel.Low)
          {
            valueOrDefault.active = false;
            valueOrDefault.intensity.overrideState = false;
            valueOrDefault.intensity.value = 0.0f;
          }
          else
          {
            valueOrDefault.active = true;
            valueOrDefault.intensity.overrideState = true;
            valueOrDefault.intensity.value = topPriorityData.value;
          }
        }
      }
    }
  }

  private void UpdateChromaticAberration()
  {
    PriorityFloat topPriorityData = this.m_ChromaticAberrationManager.GetTopPriorityData();
    if (topPriorityData == null)
    {
      if (this.m_DirtyEffects.Count <= 0 || !this.m_DirtyEffects.Remove(PostProcessEffectManager.EffectType.ChromaticAberration))
        return;
      foreach (PostProcessEffectManager.VolumeEffectData volumeEffectData in this.m_ManagedVolumes.Values)
      {
        ChromaticAberration valueOrDefault = CollectionExtensions.GetValueOrDefault<PostProcessEffectManager.EffectType, VolumeComponent>((IReadOnlyDictionary<PostProcessEffectManager.EffectType, VolumeComponent>) volumeEffectData.effectComponents, PostProcessEffectManager.EffectType.ChromaticAberration) as ChromaticAberration;
        if (!((UnityEngine.Object) valueOrDefault == (UnityEngine.Object) null))
        {
          valueOrDefault.active = false;
          valueOrDefault.intensity.overrideState = false;
          valueOrDefault.intensity.value = 0.0f;
        }
      }
    }
    else
    {
      foreach (PostProcessEffectManager.VolumeEffectData volumeEffectData in this.m_ManagedVolumes.Values)
      {
        ChromaticAberration valueOrDefault = CollectionExtensions.GetValueOrDefault<PostProcessEffectManager.EffectType, VolumeComponent>((IReadOnlyDictionary<PostProcessEffectManager.EffectType, VolumeComponent>) volumeEffectData.effectComponents, PostProcessEffectManager.EffectType.ChromaticAberration) as ChromaticAberration;
        if (!((UnityEngine.Object) valueOrDefault == (UnityEngine.Object) null))
        {
          if (this.m_CurrentLevel == PostProcessingLevel.Low)
          {
            valueOrDefault.active = false;
            valueOrDefault.intensity.overrideState = false;
            valueOrDefault.intensity.value = 0.0f;
          }
          else
          {
            valueOrDefault.active = true;
            valueOrDefault.intensity.overrideState = true;
            valueOrDefault.intensity.value = topPriorityData.value;
          }
        }
      }
    }
  }

  private void UpdateDepthOfField()
  {
    PriorityVector3 topPriorityData = this.m_DepthOfFieldManager.GetTopPriorityData();
    if (topPriorityData == null)
    {
      if (this.m_DirtyEffects.Count <= 0 || !this.m_DirtyEffects.Remove(PostProcessEffectManager.EffectType.DepthOfField))
        return;
      foreach (PostProcessEffectManager.VolumeEffectData volumeEffectData in this.m_ManagedVolumes.Values)
      {
        DepthOfField valueOrDefault = CollectionExtensions.GetValueOrDefault<PostProcessEffectManager.EffectType, VolumeComponent>((IReadOnlyDictionary<PostProcessEffectManager.EffectType, VolumeComponent>) volumeEffectData.effectComponents, PostProcessEffectManager.EffectType.DepthOfField) as DepthOfField;
        if (!((UnityEngine.Object) valueOrDefault == (UnityEngine.Object) null))
        {
          valueOrDefault.active = false;
          valueOrDefault.focusDistance.overrideState = false;
          valueOrDefault.aperture.overrideState = false;
          valueOrDefault.focalLength.overrideState = false;
        }
      }
    }
    else
    {
      foreach (PostProcessEffectManager.VolumeEffectData volumeEffectData in this.m_ManagedVolumes.Values)
      {
        DepthOfField valueOrDefault = CollectionExtensions.GetValueOrDefault<PostProcessEffectManager.EffectType, VolumeComponent>((IReadOnlyDictionary<PostProcessEffectManager.EffectType, VolumeComponent>) volumeEffectData.effectComponents, PostProcessEffectManager.EffectType.DepthOfField) as DepthOfField;
        if (!((UnityEngine.Object) valueOrDefault == (UnityEngine.Object) null))
        {
          if (this.m_CurrentLevel == PostProcessingLevel.Low)
          {
            valueOrDefault.active = false;
            valueOrDefault.focusDistance.overrideState = false;
            valueOrDefault.aperture.overrideState = false;
            valueOrDefault.focalLength.overrideState = false;
          }
          else
          {
            valueOrDefault.active = true;
            valueOrDefault.focusDistance.overrideState = true;
            valueOrDefault.aperture.overrideState = true;
            valueOrDefault.focalLength.overrideState = true;
            valueOrDefault.focusDistance.value = topPriorityData.value.x;
            valueOrDefault.aperture.value = topPriorityData.value.y;
            valueOrDefault.focalLength.value = topPriorityData.value.z;
          }
        }
      }
    }
  }

  private void UpdateLiftGammaGain()
  {
    PriorityVector4 topPriorityData = this.m_LiftManager.GetTopPriorityData();
    if (topPriorityData == null)
    {
      if (this.m_DirtyEffects.Count <= 0 || !this.m_DirtyEffects.Remove(PostProcessEffectManager.EffectType.LiftGammaGain))
        return;
      foreach (PostProcessEffectManager.VolumeEffectData volumeEffectData in this.m_ManagedVolumes.Values)
      {
        LiftGammaGain valueOrDefault = CollectionExtensions.GetValueOrDefault<PostProcessEffectManager.EffectType, VolumeComponent>((IReadOnlyDictionary<PostProcessEffectManager.EffectType, VolumeComponent>) volumeEffectData.effectComponents, PostProcessEffectManager.EffectType.LiftGammaGain) as LiftGammaGain;
        if (!((UnityEngine.Object) valueOrDefault == (UnityEngine.Object) null))
          valueOrDefault.lift.overrideState = false;
      }
    }
    else
    {
      foreach (PostProcessEffectManager.VolumeEffectData volumeEffectData in this.m_ManagedVolumes.Values)
      {
        LiftGammaGain valueOrDefault = CollectionExtensions.GetValueOrDefault<PostProcessEffectManager.EffectType, VolumeComponent>((IReadOnlyDictionary<PostProcessEffectManager.EffectType, VolumeComponent>) volumeEffectData.effectComponents, PostProcessEffectManager.EffectType.LiftGammaGain) as LiftGammaGain;
        if (!((UnityEngine.Object) valueOrDefault == (UnityEngine.Object) null))
        {
          valueOrDefault.lift.overrideState = true;
          valueOrDefault.lift.value = topPriorityData.value;
        }
      }
    }
  }

  private void UpdateHalfTone()
  {
    if (this.m_HalfToneManager.GetTopPriorityData() == null)
    {
      if (this.m_DirtyEffects.Count <= 0 || !this.m_DirtyEffects.Remove(PostProcessEffectManager.EffectType.HalfTone))
        return;
      foreach (PostProcessEffectManager.VolumeEffectData volumeEffectData in this.m_ManagedVolumes.Values)
      {
        HalfTone valueOrDefault = CollectionExtensions.GetValueOrDefault<PostProcessEffectManager.EffectType, VolumeComponent>((IReadOnlyDictionary<PostProcessEffectManager.EffectType, VolumeComponent>) volumeEffectData.effectComponents, PostProcessEffectManager.EffectType.HalfTone) as HalfTone;
        if (!((UnityEngine.Object) valueOrDefault == (UnityEngine.Object) null))
          valueOrDefault.active = false;
      }
    }
    else
    {
      foreach (PostProcessEffectManager.VolumeEffectData volumeEffectData in this.m_ManagedVolumes.Values)
      {
        HalfTone valueOrDefault = CollectionExtensions.GetValueOrDefault<PostProcessEffectManager.EffectType, VolumeComponent>((IReadOnlyDictionary<PostProcessEffectManager.EffectType, VolumeComponent>) volumeEffectData.effectComponents, PostProcessEffectManager.EffectType.HalfTone) as HalfTone;
        if (!((UnityEngine.Object) valueOrDefault == (UnityEngine.Object) null))
        {
          if (this.m_CurrentLevel == PostProcessingLevel.Low)
            valueOrDefault.active = false;
          else
            valueOrDefault.active = true;
        }
      }
    }
  }

  private void UpdateTonemapping()
  {
    foreach (PostProcessEffectManager.VolumeEffectData volumeEffectData in this.m_ManagedVolumes.Values)
    {
      Tonemapping valueOrDefault = CollectionExtensions.GetValueOrDefault<PostProcessEffectManager.EffectType, VolumeComponent>((IReadOnlyDictionary<PostProcessEffectManager.EffectType, VolumeComponent>) volumeEffectData.effectComponents, PostProcessEffectManager.EffectType.Tonemapping) as Tonemapping;
      if ((UnityEngine.Object) valueOrDefault != (UnityEngine.Object) null)
        valueOrDefault.active = true;
    }
  }

  private void UpdateShadowsMidtonesHighlights()
  {
    foreach (PostProcessEffectManager.VolumeEffectData volumeEffectData in this.m_ManagedVolumes.Values)
    {
      ShadowsMidtonesHighlights valueOrDefault = CollectionExtensions.GetValueOrDefault<PostProcessEffectManager.EffectType, VolumeComponent>((IReadOnlyDictionary<PostProcessEffectManager.EffectType, VolumeComponent>) volumeEffectData.effectComponents, PostProcessEffectManager.EffectType.ShadowsMidtonesHighlights) as ShadowsMidtonesHighlights;
      if ((UnityEngine.Object) valueOrDefault != (UnityEngine.Object) null)
        valueOrDefault.active = true;
    }
  }

  public void Dispose()
  {
    foreach (PostProcessEffectManager.VolumeEffectData volumeData in this.m_ManagedVolumes.Values)
      this.RestoreVolumeConfiguration(volumeData);
    this.m_ManagedVolumes.Clear();
    this.m_DirtyEffects.Clear();
    this.m_UpdateActions = (Action) null;
    this.m_IsInitialized = false;
  }

  public void EnterCrossDoor(string volumeId = null, float intensity = 1f, float duration = 1f)
  {
    if (!this.m_IsInitialized)
      LogManager.LogError("PostProcessEffectManager未初始化，无法执行EnterCrossDoor");
    else if ((double) intensity < 0.0 || (double) duration <= 0.0)
    {
      LogManager.LogError($"EnterCrossDoor参数无效：intensity={intensity}, duration={duration}");
    }
    else
    {
      if (string.IsNullOrEmpty(volumeId))
      {
        if (this.m_ManagedVolumes.ContainsKey("DefaultVolume"))
          volumeId = "DefaultVolume";
        else if (this.m_ManagedVolumes.Count > 0)
        {
          volumeId = this.m_ManagedVolumes.Keys.First<string>();
        }
        else
        {
          LogManager.LogError("没有可用的Volume来执行EnterCrossDoor效果");
          return;
        }
      }
      PostProcessEffectManager.VolumeEffectData volumeEffectData;
      if (!this.m_ManagedVolumes.TryGetValue(volumeId, out volumeEffectData))
      {
        LogManager.LogError($"Volume {volumeId} 不存在，无法执行EnterCrossDoor效果");
      }
      else
      {
        ChromaticAberration valueOrDefault = CollectionExtensions.GetValueOrDefault<PostProcessEffectManager.EffectType, VolumeComponent>((IReadOnlyDictionary<PostProcessEffectManager.EffectType, VolumeComponent>) volumeEffectData.effectComponents, PostProcessEffectManager.EffectType.ChromaticAberration) as ChromaticAberration;
        if ((UnityEngine.Object) valueOrDefault == (UnityEngine.Object) null)
        {
          LogManager.LogError($"Volume {volumeId} 中没有ChromaticAberration组件");
        }
        else
        {
          try
          {
            bool active = valueOrDefault.active;
            float intensity1 = valueOrDefault.intensity.value;
            valueOrDefault.active = true;
            valueOrDefault.intensity.value = intensity;
            this.MarkEffectDirty(PostProcessEffectManager.EffectType.ChromaticAberration);
            this.m_ActiveCrossDoorEffects.Add(new PostProcessEffectManager.CrossDoorEffectState(volumeId, active, intensity1, duration));
          }
          catch (Exception ex)
          {
            LogManager.LogError("执行EnterCrossDoor时发生错误：" + ex.Message);
          }
        }
      }
    }
  }

  public void EnterCrossDoor() => this.EnterCrossDoor((string) null, 1f, 1f);

  private void UpdateCrossDoorEffects()
  {
    if (this.m_ActiveCrossDoorEffects.Count == 0)
      return;
    float unscaledTime = Time.unscaledTime;
    for (int index = this.m_ActiveCrossDoorEffects.Count - 1; index >= 0; --index)
    {
      PostProcessEffectManager.CrossDoorEffectState activeCrossDoorEffect = this.m_ActiveCrossDoorEffects[index];
      if ((double) unscaledTime >= (double) activeCrossDoorEffect.endTime)
      {
        PostProcessEffectManager.VolumeEffectData volumeEffectData;
        if (this.m_ManagedVolumes.TryGetValue(activeCrossDoorEffect.volumeId, out volumeEffectData))
        {
          ChromaticAberration valueOrDefault = CollectionExtensions.GetValueOrDefault<PostProcessEffectManager.EffectType, VolumeComponent>((IReadOnlyDictionary<PostProcessEffectManager.EffectType, VolumeComponent>) volumeEffectData.effectComponents, PostProcessEffectManager.EffectType.ChromaticAberration) as ChromaticAberration;
          if ((UnityEngine.Object) valueOrDefault != (UnityEngine.Object) null)
          {
            valueOrDefault.active = activeCrossDoorEffect.originalActive;
            valueOrDefault.intensity.value = activeCrossDoorEffect.originalIntensity;
            this.MarkEffectDirty(PostProcessEffectManager.EffectType.ChromaticAberration);
          }
        }
        this.m_ActiveCrossDoorEffects.RemoveAt(index);
      }
    }
  }

  [Serializable]
  public class VolumeEffectData
  {
    public Volume volume;
    public int instanceId;
    public Dictionary<PostProcessEffectManager.EffectType, VolumeComponent> effectComponents;
    public Dictionary<PostProcessEffectManager.EffectType, bool> originalActiveStates;
    public Dictionary<PostProcessEffectManager.EffectType, object> originalValues;
    public bool hasBackup;

    public VolumeEffectData(int id, Volume vol)
    {
      this.volume = vol;
      this.instanceId = vol.GetInstanceID();
      this.effectComponents = new Dictionary<PostProcessEffectManager.EffectType, VolumeComponent>();
      this.originalActiveStates = new Dictionary<PostProcessEffectManager.EffectType, bool>();
      this.originalValues = new Dictionary<PostProcessEffectManager.EffectType, object>();
      this.hasBackup = false;
    }
  }

  public enum EffectType
  {
    ColorLookup,
    Texture,
    RadialBlur,
    MotionBlur,
    ChromaticAberration,
    DepthOfField,
    LiftGammaGain,
    HalfTone,
    Tonemapping,
    ShadowsMidtonesHighlights,
    Bloom,
    Vignette,
    LensDistortion,
    ColorAdjustments,
  }

  private class CrossDoorEffectState
  {
    public string volumeId;
    public bool originalActive;
    public float originalIntensity;
    public float endTime;
    public bool isActive;

    public CrossDoorEffectState(string id, bool active, float intensity, float duration)
    {
      this.volumeId = id;
      this.originalActive = active;
      this.originalIntensity = intensity;
      this.endTime = Time.unscaledTime + duration;
      this.isActive = true;
    }
  }
}

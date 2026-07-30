// Decompiled with JetBrains decompiler
// Type: VolumeManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.RunTime;
using TPS.RunTime.Battle;
using TPS.RunTime.GameEvent;
using TPSData;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

#nullable disable
public class VolumeManager : Singleton<VolumeManager>
{
  public static int Uid;
  private PostProcessEffectManager m_EffectManager;
  private Dictionary<int, VolumeManager.VolumeConfig> m_VolumeConfigs;
  private int m_ActiveVolumeUniqueId;
  private int m_MainVolumeUniqueId;
  private Volume _postProcessVolume;
  public Action<int, int> OnVolumeChanged;
  public Action<int, VolumeManager.VolumeConfig> OnVolumeRegistered;
  public Action<PostProcessingLevel> OnPostProcessingLevelChanged;

  public static int GetUid => VolumeManager.Uid++;

  public void Take(int resID)
  {
    ResourceManager.LoadScriptObject<VolumeAsset>(AssetPathUtility.GetVolumeScriptableObjectAsset(resID), (CallBack<VolumeAsset>) (assetConfig => assetConfig.Invoke()));
  }

  public void Revert(int resID)
  {
    ResourceManager.LoadScriptObject<VolumeAsset>(AssetPathUtility.GetVolumeScriptableObjectAsset(resID), (CallBack<VolumeAsset>) (assetConfig => assetConfig.ForceRevert()));
  }

  public PostProcessingLevel LevelSetting { get; private set; } = PostProcessingLevel.High;

  public Volume PostProcessVolume => this._postProcessVolume;

  public VolumeManager.VolumeConfig CurrentVolumeConfig
  {
    get
    {
      return !this.HasVolume(this.m_ActiveVolumeUniqueId) ? (VolumeManager.VolumeConfig) null : this.m_VolumeConfigs[this.m_ActiveVolumeUniqueId];
    }
  }

  public override void Init()
  {
    base.Init();
    this.m_VolumeConfigs = new Dictionary<int, VolumeManager.VolumeConfig>();
    this.m_ActiveVolumeUniqueId = 0;
    this.m_MainVolumeUniqueId = 0;
    this.m_EffectManager = new PostProcessEffectManager();
    this.m_EffectManager.Initialize();
    GameGlobalManager.s_OnApplicationLateUpdate += new Action<float>(this.Update);
    Opsive.Shared.Events.EventHandler.RegisterEvent<GameState>("GameStateChange", new Action<GameState>(this.InitVolumes));
  }

  public override void UnInit()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<GameState>("GameStateChange", new Action<GameState>(this.InitVolumes));
    GameGlobalManager.s_OnApplicationLateUpdate -= new Action<float>(this.Update);
    this.m_EffectManager?.Dispose();
    this.m_EffectManager = (PostProcessEffectManager) null;
    this.m_VolumeConfigs?.Clear();
    this.m_VolumeConfigs = (Dictionary<int, VolumeManager.VolumeConfig>) null;
    this.m_ActiveVolumeUniqueId = 0;
    this._postProcessVolume = (Volume) null;
  }

  private void Update(float deltaTime) => this.m_EffectManager?.UpdateDirtyEffects();

  private void InitVolumes(GameState gameState)
  {
    if (gameState != GameState.GameFight)
      return;
    VolumeFollowCamera[] objectsByType = UnityEngine.Object.FindObjectsByType<VolumeFollowCamera>(FindObjectsSortMode.None);
    if (objectsByType == null || objectsByType.Length == 0)
      return;
    this.ClearAllVolumes();
    foreach (VolumeFollowCamera volumeFollowCamera in objectsByType)
    {
      Volume component = volumeFollowCamera.GetComponent<Volume>();
      if ((UnityEngine.Object) component != (UnityEngine.Object) null && volumeFollowCamera.volumeType == VolumeFollowCamera.VolumeType.MainVolume)
        this.m_MainVolumeUniqueId = this.RegisterVolume(volumeFollowCamera.VolumeId, component);
    }
    if (this.HasVolume(this.m_MainVolumeUniqueId))
    {
      this.SwitchToVolume(this.m_MainVolumeUniqueId);
    }
    else
    {
      if (this.m_VolumeConfigs.Count <= 0)
        return;
      this.SwitchToVolume(this.m_VolumeConfigs.Keys.First<int>());
    }
  }

  public int RegisterVolume(
    int volumeId,
    Volume volume,
    PostProcessingLevel level = PostProcessingLevel.High,
    float priority = 1f)
  {
    if ((UnityEngine.Object) volume == (UnityEngine.Object) null)
    {
      LogManager.LogError($"注册Volume失败：volume为空，volumeId={volumeId}");
      return 0;
    }
    if (this.m_VolumeConfigs.ContainsKey(volumeId))
      return volumeId;
    if ((UnityEngine.Object) volume.profile == (UnityEngine.Object) null)
    {
      LogManager.LogError($"注册Volume失败：volume.profile为空，volumeId={volumeId}");
      return 0;
    }
    VolumeManager.VolumeConfig volumeConfig = new VolumeManager.VolumeConfig()
    {
      uniqueId = volumeId,
      volume = volume,
      level = level,
      isActive = false,
      priority = priority
    };
    volumeConfig.SaveOriginalStates();
    volume.priority = priority;
    this.m_VolumeConfigs[volumeId] = volumeConfig;
    this.m_EffectManager?.AddVolume(volumeId, volume);
    Action<int, VolumeManager.VolumeConfig> volumeRegistered = this.OnVolumeRegistered;
    if (volumeRegistered != null)
      volumeRegistered(volumeId, volumeConfig);
    return volumeId;
  }

  public void UnregisterVolume(int uniqueId)
  {
    if (!this.HasVolume(uniqueId))
      return;
    VolumeManager.VolumeConfig volumeConfig = this.m_VolumeConfigs[uniqueId];
    if (this.m_ActiveVolumeUniqueId == uniqueId)
    {
      int mainVolumeUniqueId = this.m_MainVolumeUniqueId;
      if (this.HasVolume(mainVolumeUniqueId) && mainVolumeUniqueId != uniqueId)
      {
        this.SwitchToVolume(mainVolumeUniqueId);
      }
      else
      {
        int availableVolumeId = this.GetFirstAvailableVolumeId(uniqueId);
        if (availableVolumeId != 0)
          this.SwitchToVolume(availableVolumeId);
        else
          this.DeactivateCurrentVolume();
      }
    }
    volumeConfig.RestoreOriginalStates();
    this.m_EffectManager?.RemoveVolume(uniqueId, volumeConfig.volume);
    this.m_VolumeConfigs.Remove(uniqueId);
  }

  public void SwitchToVolume(int uniqueId, float transitionDuration = 0.0f)
  {
    if (!this.HasVolume(uniqueId))
      return;
    int activeVolumeUniqueId = this.m_ActiveVolumeUniqueId;
    VolumeManager.VolumeConfig volumeConfig = this.m_VolumeConfigs[uniqueId];
    if (activeVolumeUniqueId != 0 && this.HasVolume(activeVolumeUniqueId))
      this.DeactivateVolume(this.m_VolumeConfigs[activeVolumeUniqueId]);
    this.ActivateVolume(volumeConfig, transitionDuration);
    this.m_ActiveVolumeUniqueId = uniqueId;
    this._postProcessVolume = volumeConfig.volume;
    Action<int, int> onVolumeChanged = this.OnVolumeChanged;
    if (onVolumeChanged == null)
      return;
    onVolumeChanged(activeVolumeUniqueId, uniqueId);
  }

  private void ActivateVolume(VolumeManager.VolumeConfig config, float transitionDuration = 0.0f)
  {
    if (config == null)
      return;
    config.isActive = true;
    config.volume.enabled = true;
    if ((double) transitionDuration > 0.0)
      this.StartVolumeTransition(config, transitionDuration);
    else
      config.volume.weight = 1f;
  }

  private void DeactivateVolume(VolumeManager.VolumeConfig config)
  {
    if (config == null)
      return;
    config.isActive = false;
    config.volume.weight = 0.0f;
  }

  private void DeactivateCurrentVolume()
  {
    if (this.m_ActiveVolumeUniqueId != 0 && this.HasVolume(this.m_ActiveVolumeUniqueId))
      this.DeactivateVolume(this.m_VolumeConfigs[this.m_ActiveVolumeUniqueId]);
    this.m_ActiveVolumeUniqueId = 0;
    this._postProcessVolume = (Volume) null;
  }

  private void ClearAllVolumes()
  {
    if (this.m_VolumeConfigs == null)
      return;
    foreach (VolumeManager.VolumeConfig volumeConfig in this.m_VolumeConfigs.Values)
      volumeConfig.RestoreOriginalStates();
    this.m_VolumeConfigs.Clear();
    this.DeactivateCurrentVolume();
  }

  private void StartVolumeTransition(VolumeManager.VolumeConfig targetConfig, float duration)
  {
    Timing.RunCoroutine(this.VolumeTransitionCoroutine(targetConfig, duration));
  }

  private IEnumerator<float> VolumeTransitionCoroutine(
    VolumeManager.VolumeConfig targetConfig,
    float duration)
  {
    float elapsed = 0.0f;
    float startWeight = targetConfig.volume.weight;
    while ((double) elapsed < (double) duration)
    {
      elapsed += Time.deltaTime;
      targetConfig.volume.weight = Mathf.Lerp(startWeight, 1f, elapsed / duration);
      yield return float.NegativeInfinity;
    }
    targetConfig.volume.weight = 1f;
  }

  public void SetPostProcessingLevel(PostProcessingLevel level)
  {
    if (this.LevelSetting == level)
      return;
    this.LevelSetting = level;
    this.m_EffectManager?.SetPostProcessingLevelForAllVolumes(level);
    foreach (VolumeManager.VolumeConfig volumeConfig in this.m_VolumeConfigs.Values)
      volumeConfig.level = level;
    Action<PostProcessingLevel> processingLevelChanged = this.OnPostProcessingLevelChanged;
    if (processingLevelChanged == null)
      return;
    processingLevelChanged(level);
  }

  public int GetCurrentVolumeUniqueId() => this.m_ActiveVolumeUniqueId;

  public List<int> GetRegisteredVolumeUniqueIds()
  {
    return new List<int>((IEnumerable<int>) this.m_VolumeConfigs.Keys);
  }

  public bool HasVolume(int uniqueId)
  {
    return uniqueId != 0 && this.m_VolumeConfigs.ContainsKey(uniqueId);
  }

  public VolumeManager.VolumeConfig GetVolumeConfig(int uniqueId)
  {
    return !this.HasVolume(uniqueId) ? (VolumeManager.VolumeConfig) null : this.m_VolumeConfigs[uniqueId];
  }

  private int GetFirstAvailableVolumeId(int excludeId = 0)
  {
    foreach (int key in this.m_VolumeConfigs.Keys)
    {
      if (key != excludeId)
        return key;
    }
    return 0;
  }

  public void AddColorLookup(PriorityFloat data) => this.m_EffectManager?.AddColorLookup(data);

  public void RemoveColorLookup(PriorityFloat data)
  {
    this.m_EffectManager?.RemoveColorLookup(data);
  }

  public void AddTexture(PriorityTexture data) => this.m_EffectManager?.AddTexture(data);

  public void RemoveTexture(PriorityTexture data) => this.m_EffectManager?.RemoveTexture(data);

  public void AddRadialBlur(PriorityVector4Int data) => this.m_EffectManager?.AddRadialBlur(data);

  public void RemoveRadialBlur(PriorityVector4Int data)
  {
    this.m_EffectManager?.RemoveRadialBlur(data);
  }

  public void AddMotionBlur(PriorityFloat data) => this.m_EffectManager?.AddMotionBlur(data);

  public void RemoveMotionBlur(PriorityFloat data) => this.m_EffectManager?.RemoveMotionBlur(data);

  public void AddChromaticAberration(PriorityFloat data)
  {
    this.m_EffectManager?.AddChromaticAberration(data);
  }

  public void RemoveChromaticAberration(PriorityFloat data)
  {
    this.m_EffectManager?.RemoveChromaticAberration(data);
  }

  public void AddDepthOfField(PriorityVector3 data) => this.m_EffectManager?.AddDepthOfField(data);

  public void RemoveDepthOfField(PriorityVector3 data)
  {
    this.m_EffectManager?.RemoveDepthOfField(data);
  }

  public void AddLiftGammaGain(PriorityVector4 data)
  {
    this.m_EffectManager?.AddLiftGammaGain(data);
  }

  public void RemoveLiftGammaGain(PriorityVector4 data)
  {
    this.m_EffectManager?.RemoveLiftGammaGain(data);
  }

  public void AddHalfTone(PriorityHalfTone data) => this.m_EffectManager?.AddHalfTone(data);

  public void RemoveHalfTone(PriorityHalfTone data) => this.m_EffectManager?.RemoveHalfTone(data);

  public void EnterCrossDoor() => this.m_EffectManager?.EnterCrossDoor();

  public bool HasEffectComponent<T>() where T : VolumeComponent
  {
    return this.HasVolume(this.m_ActiveVolumeUniqueId) && (this.m_VolumeConfigs[this.m_ActiveVolumeUniqueId].volume?.profile?.Has<T>() ?? default);
  }

  public T GetEffectComponent<T>() where T : VolumeComponent
  {
    if (!this.HasVolume(this.m_ActiveVolumeUniqueId))
      return default (T);
    T component = default (T);
    Volume volume = this.m_VolumeConfigs[this.m_ActiveVolumeUniqueId].volume;
    int num;
    if (volume == null)
    {
      num = 0;
    }
    else
    {
      bool? nullable = volume.profile?.TryGet<T>(out component);
      bool flag = true;
      num = nullable ?? default == flag & nullable.HasValue ? 1 : 0;
    }
    return num != 0 ? component : default (T);
  }

  public T AddEffectComponent<T>() where T : VolumeComponent, new()
  {
    if (!this.HasVolume(this.m_ActiveVolumeUniqueId))
      return default (T);
    VolumeManager.VolumeConfig volumeConfig = this.m_VolumeConfigs[this.m_ActiveVolumeUniqueId];
    if ((UnityEngine.Object) volumeConfig.volume?.profile == (UnityEngine.Object) null)
      return default (T);
    T component;
    return volumeConfig.volume.profile.TryGet<T>(out component) ? component : volumeConfig.volume.profile.Add<T>();
  }

  public bool HasEffectComponent<T>(int volumeId) where T : VolumeComponent
  {
    return this.HasVolume(volumeId) && (this.m_VolumeConfigs[volumeId].volume?.profile?.Has<T>() ?? default);
  }

  public T GetEffectComponent<T>(int volumeId) where T : VolumeComponent
  {
    if (!this.HasVolume(volumeId))
      return default (T);
    T component = default (T);
    Volume volume = this.m_VolumeConfigs[volumeId].volume;
    int num;
    if (volume == null)
    {
      num = 0;
    }
    else
    {
      bool? nullable = volume.profile?.TryGet<T>(out component);
      bool flag = true;
      num = nullable ?? default == flag & nullable.HasValue ? 1 : 0;
    }
    return num != 0 ? component : default (T);
  }

  [Serializable]
  public class VolumeConfig
  {
    public int uniqueId;
    public Volume volume;
    public PostProcessingLevel level;
    public Dictionary<string, bool> originalStates;
    public Dictionary<string, object> originalValues;
    public bool isActive;
    public float priority = 1f;

    public void SaveOriginalStates()
    {
      if ((UnityEngine.Object) this.volume?.profile == (UnityEngine.Object) null)
        return;
      this.originalStates = new Dictionary<string, bool>();
      this.originalValues = new Dictionary<string, object>();
      foreach (VolumeComponent component in this.volume.profile.components)
      {
        string name = component.GetType().Name;
        this.originalStates[name] = component.active;
        this.SaveComponentOriginalValues(component, name);
        if (component is LensDistortion lensDistortion)
        {
          component.active = false;
          lensDistortion.intensity.value = 0.0f;
        }
      }
    }

    public void RestoreOriginalStates()
    {
      if ((UnityEngine.Object) this.volume?.profile == (UnityEngine.Object) null || this.originalStates == null)
        return;
      foreach (VolumeComponent component in this.volume.profile.components)
      {
        string name = component.GetType().Name;
        if (this.originalStates.ContainsKey(name))
          component.active = this.originalStates[name];
        this.RestoreComponentOriginalValues(component, name);
      }
    }

    private void SaveComponentOriginalValues(VolumeComponent component, string componentType)
    {
      switch (component)
      {
        case Tonemapping tonemapping:
          this.originalValues[componentType + "_mode"] = (object) tonemapping.mode.value;
          break;
        case ColorLookup colorLookup:
          this.originalValues[componentType + "_contribution"] = (object) colorLookup.contribution.value;
          this.originalValues[componentType + "_texture"] = (object) colorLookup.texture.value;
          break;
        case LiftGammaGain liftGammaGain:
          this.originalValues[componentType + "_lift"] = (object) liftGammaGain.lift.value;
          this.originalValues[componentType + "_gamma"] = (object) liftGammaGain.gamma.value;
          this.originalValues[componentType + "_gain"] = (object) liftGammaGain.gain.value;
          break;
        case LensDistortion lensDistortion:
          this.originalValues[componentType + "_intensity"] = (object) lensDistortion.intensity.value;
          break;
      }
    }

    private void RestoreComponentOriginalValues(VolumeComponent component, string componentType)
    {
      switch (component)
      {
        case Tonemapping tonemapping:
          object obj1;
          if (!this.originalValues.TryGetValue(componentType + "_mode", out obj1))
            break;
          tonemapping.mode.value = (TonemappingMode) obj1;
          break;
        case ColorLookup colorLookup:
          object obj2;
          if (this.originalValues.TryGetValue(componentType + "_contribution", out obj2))
            colorLookup.contribution.value = (float) obj2;
          object obj3;
          if (!this.originalValues.TryGetValue(componentType + "_texture", out obj3))
            break;
          colorLookup.texture.value = (Texture) obj3;
          break;
        case LiftGammaGain liftGammaGain:
          object obj4;
          if (this.originalValues.TryGetValue(componentType + "_lift", out obj4))
            liftGammaGain.lift.value = (Vector4) obj4;
          object obj5;
          if (this.originalValues.TryGetValue(componentType + "_gamma", out obj5))
            liftGammaGain.gamma.value = (Vector4) obj5;
          object obj6;
          if (!this.originalValues.TryGetValue(componentType + "_gain", out obj6))
            break;
          liftGammaGain.gain.value = (Vector4) obj6;
          break;
        case LensDistortion lensDistortion:
          object obj7;
          if (!this.originalValues.TryGetValue(componentType + "_intensity", out obj7))
            break;
          lensDistortion.intensity.value = (float) obj7;
          break;
      }
    }
  }
}

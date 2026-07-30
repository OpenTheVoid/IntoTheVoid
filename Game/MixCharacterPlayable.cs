// Decompiled with JetBrains decompiler
// Type: MixCharacterPlayable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;
using XLua;

#nullable disable
[LuaCallCSharp(GenFlag.No)]
public class MixCharacterPlayable
{
  private Animator _animator;
  private PlayableGraph _playableGraph;
  private AnimationPlayableOutput _playableOutput;
  private AnimationMixerPlayable _mixerPlayable;
  private Dictionary<string, AnimationClipPlayable> _clipPlayables = new Dictionary<string, AnimationClipPlayable>();
  private Dictionary<string, AnimationClip> _loadedClips = new Dictionary<string, AnimationClip>();
  private Dictionary<string, object> _parameters = new Dictionary<string, object>();
  private Dictionary<string, AnimationMixerPlayable> _layers = new Dictionary<string, AnimationMixerPlayable>();
  private Dictionary<string, LayerConfig> _layerConfigs = new Dictionary<string, LayerConfig>();
  private Dictionary<string, string> _layerCurrentStates = new Dictionary<string, string>();
  private List<MixCharacterPlayable.LayerTransitionData> _activeTransitions = new List<MixCharacterPlayable.LayerTransitionData>();
  private MixAnimationConfig _config;
  private string _currentState;
  private bool _isInitialized;
  public const string BaseLayer = "Base Layer";

  public bool IsPlaying
  {
    get
    {
      return PlayableExtensions.IsValid<AnimationMixerPlayable>(this._mixerPlayable) && this._playableGraph.IsPlaying();
    }
  }

  public bool IsInitialized => this._isInitialized;

  public string CurrentState => this._currentState;

  public event Action<string> OnStateChanged;

  public event Action<string, string> OnTransitionStarted;

  public event Action OnAllClipsLoaded;

  public event Action<string> OnClipLoadError;

  public MixCharacterPlayable(Animator animator, string playableName = null)
  {
    this._animator = animator;
    this.Initialize(playableName);
  }

  private void Initialize(string playableName = null)
  {
    if ((UnityEngine.Object) this._animator == (UnityEngine.Object) null)
    {
      this.LogError("MixCharacterPlayable: Animator is null");
    }
    else
    {
      try
      {
        this._playableGraph = PlayableGraph.Create(playableName ?? "MixCharacterAnimation_" + this._animator.gameObject.name);
        this._playableOutput = AnimationPlayableOutput.Create(this._playableGraph, "Animation", this._animator);
        this._mixerPlayable = AnimationMixerPlayable.Create(this._playableGraph);
        PlayableOutputExtensions.SetSourcePlayable<AnimationPlayableOutput, AnimationMixerPlayable>(this._playableOutput, this._mixerPlayable);
        this._playableGraph.SetTimeUpdateMode(DirectorUpdateMode.GameTime);
        this._isInitialized = true;
      }
      catch (Exception ex)
      {
        this.LogError("MixCharacterPlayable initialization failed: " + ex.Message);
        this._isInitialized = false;
      }
    }
  }

  public void LoadConfiguration(
    int resID,
    MixAnimationConfig config,
    bool preserveState = false,
    Action switchEndCallback = null)
  {
    if (!this._isInitialized)
    {
      this.LogError("MixCharacterPlayable not initialized");
      if (switchEndCallback == null)
        return;
      switchEndCallback();
    }
    else
    {
      MixCharacterPlayable.AnimationStateSnapshot snapshot = (MixCharacterPlayable.AnimationStateSnapshot) null;
      if (preserveState && this._config != null)
        snapshot = this.SaveCurrentState();
      this._config = config;
      this._config.resid = resID;
      if (!preserveState)
      {
        this._parameters.Clear();
        this._layerCurrentStates.Clear();
        this._activeTransitions.Clear();
      }
      if (string.IsNullOrEmpty(config.defaultState))
        config.defaultState = "Character";
      if (config.layers != null)
      {
        foreach (LayerConfig layer in config.layers)
        {
          if (!preserveState || !this._layerCurrentStates.ContainsKey(layer.name))
            this._layerCurrentStates[layer.name] = layer.defaultState ?? config.defaultState;
        }
      }
      this.SetupMultiLayerArchitecture(config, switchEndCallback);
      if (!preserveState || snapshot == null)
        return;
      this.RestoreState(snapshot);
    }
  }

  private void CleanupExistingResources()
  {
    if (PlayableExtensions.IsValid<AnimationMixerPlayable>(this._mixerPlayable))
    {
      for (int inputPort = 0; inputPort < PlayableExtensions.GetInputCount<AnimationMixerPlayable>(this._mixerPlayable); ++inputPort)
        this._playableGraph.Disconnect<AnimationMixerPlayable>(this._mixerPlayable, inputPort);
    }
    foreach (AnimationMixerPlayable animationMixerPlayable in this._layers.Values)
    {
      if (PlayableExtensions.IsValid<AnimationMixerPlayable>(animationMixerPlayable))
      {
        for (int inputPort = 0; inputPort < PlayableExtensions.GetInputCount<AnimationMixerPlayable>(animationMixerPlayable); ++inputPort)
          this._playableGraph.Disconnect<AnimationMixerPlayable>(animationMixerPlayable, inputPort);
        PlayableExtensions.Destroy<AnimationMixerPlayable>(animationMixerPlayable);
      }
    }
    foreach (AnimationClipPlayable playable in this._clipPlayables.Values)
    {
      if (PlayableExtensions.IsValid<AnimationClipPlayable>(playable))
        PlayableExtensions.Destroy<AnimationClipPlayable>(playable);
    }
    foreach (AnimationClip asset in this._loadedClips.Values)
    {
      if ((UnityEngine.Object) asset != (UnityEngine.Object) null)
        ResourceManager.UnloadAsset((object) asset);
    }
    this._layers.Clear();
    this._layerConfigs.Clear();
    this._clipPlayables.Clear();
    this._loadedClips.Clear();
    this._layerCurrentStates.Clear();
    this._activeTransitions.Clear();
  }

  private void SetupMultiLayerArchitecture(MixAnimationConfig config, Action switchEndCallback)
  {
    if (config.layers == null || config.layers.Count == 0)
    {
      this.LogError("No layers configured for multi-layer architecture");
      if (switchEndCallback == null)
        return;
      switchEndCallback();
    }
    else
    {
      this.CleanupExistingResources();
      if (this._playableGraph.IsValid())
        this._playableGraph.Destroy();
      this._playableGraph = PlayableGraph.Create($"MixCharacterAnimation_{config.resid}_{this._animator.gameObject.name}");
      this._playableOutput = AnimationPlayableOutput.Create(this._playableGraph, "Animation", this._animator);
      this._mixerPlayable = AnimationMixerPlayable.Create(this._playableGraph);
      PlayableOutputExtensions.SetSourcePlayable<AnimationPlayableOutput, AnimationMixerPlayable>(this._playableOutput, this._mixerPlayable);
      this._playableGraph.SetTimeUpdateMode(DirectorUpdateMode.GameTime);
      PlayableExtensions.SetInputCount<AnimationMixerPlayable>(this._mixerPlayable, config.layers.Count);
      for (int index = 0; index < config.layers.Count; ++index)
      {
        LayerConfig layer = config.layers[index];
        layer.layerIndex = index;
        AnimationMixerPlayable animationMixerPlayable = AnimationMixerPlayable.Create(this._playableGraph, layer.states.Count + 1);
        this._layers[layer.name] = animationMixerPlayable;
        this._layerConfigs[layer.name] = layer;
        this._playableGraph.Connect<AnimationMixerPlayable, AnimationMixerPlayable>(AnimationMixerPlayable.Create(this._playableGraph), 0, animationMixerPlayable, layer.states.Count);
        this._playableGraph.Connect<AnimationMixerPlayable, AnimationMixerPlayable>(animationMixerPlayable, 0, this._mixerPlayable, index);
        if (layer.name == "Base Layer")
          PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this._mixerPlayable, index, 1f);
        else
          PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this._mixerPlayable, index, layer.defaultWeight);
      }
      this.LoadAllAnimationClipsForLayers(switchEndCallback);
    }
  }

  private void LoadAllAnimationClipsForLayers(Action switchEndCallback)
  {
    int totalClips = this._config.layers.Sum<LayerConfig>((Func<LayerConfig, int>) (layer => layer.states.Count));
    int loadedCount = 0;
    if (this._config.layers == null || this._config.layers.Count == 0)
    {
      Action action = switchEndCallback;
      if (action == null)
        return;
      action();
    }
    else
    {
      foreach (LayerConfig layer in this._config.layers)
      {
        LayerConfig layerConfig = layer;
        for (int index = 0; index < layerConfig.states.Count; ++index)
        {
          AnimationStateConfig state = layerConfig.states[index];
          int stateIndex = index;
          ResourceManager.LoadAsset<AnimationClip>(state.animationPath, (CallBack<AnimationClip>) (clip =>
          {
            this.OnClipLoadedForLayer(layerConfig.name, state.stateName, clip, stateIndex, state.speed);
            ++loadedCount;
            if (loadedCount < totalClips)
              return;
            this.OnAllClipsLoadComplete();
            Action action = switchEndCallback;
            if (action == null)
              return;
            action();
          }), (CallBack) (() =>
          {
            Action<string> onClipLoadError = this.OnClipLoadError;
            if (onClipLoadError != null)
              onClipLoadError(state.animationPath);
            ++loadedCount;
            if (loadedCount < totalClips)
              return;
            this.OnAllClipsLoadComplete();
            Action action = switchEndCallback;
            if (action == null)
              return;
            action();
          }));
        }
      }
    }
  }

  private void OnClipLoadedForLayer(
    string layerName,
    string stateName,
    AnimationClip clip,
    int stateIndex,
    float speed)
  {
    if ((UnityEngine.Object) clip == (UnityEngine.Object) null)
      return;
    this._loadedClips[stateName] = clip;
    AnimationClipPlayable animationClipPlayable = AnimationClipPlayable.Create(this._playableGraph, clip);
    this._clipPlayables[$"{layerName}_{stateName}"] = animationClipPlayable;
    PlayableExtensions.SetDuration<AnimationClipPlayable>(animationClipPlayable, (double) clip.length);
    PlayableExtensions.SetTime<AnimationClipPlayable>(animationClipPlayable, 0.0);
    PlayableExtensions.SetSpeed<AnimationClipPlayable>(animationClipPlayable, (double) speed);
    AnimationMixerPlayable animationMixerPlayable;
    if (!this._layers.TryGetValue(layerName, out animationMixerPlayable))
      return;
    if (PlayableExtensions.IsValid<Playable>(PlayableExtensions.GetInput<AnimationMixerPlayable>(animationMixerPlayable, stateIndex)))
      this._playableGraph.Disconnect<AnimationMixerPlayable>(animationMixerPlayable, stateIndex);
    this._playableGraph.Connect<AnimationClipPlayable, AnimationMixerPlayable>(animationClipPlayable, 0, animationMixerPlayable, stateIndex);
    float weight = 0.0f;
    bool flag = false;
    string str = !string.IsNullOrEmpty(this._config.defaultState) ? this._config.defaultState : "Character";
    if (layerName == "Base Layer" && stateName == str)
    {
      weight = 1f;
      flag = true;
    }
    PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(animationMixerPlayable, stateIndex, weight);
    if (flag)
      PlayableExtensions.Play<AnimationClipPlayable>(animationClipPlayable);
    this.Log($"Animation clip loaded for layer '{layerName}': {stateName} at index {stateIndex}, weight: {weight}");
  }

  private void OnAllClipsLoadComplete()
  {
    string stateName1 = !string.IsNullOrEmpty(this._config.defaultState) ? this._config.defaultState : "CharStats";
    if (this._clipPlayables.ContainsKey("Base Layer_" + stateName1))
    {
      this.SetStateInLayer("Base Layer", stateName1, true);
      this._currentState = stateName1;
      this.Log("Default state set to: " + stateName1);
    }
    else
    {
      this.LogError($"Default state '{stateName1}' not found in loaded clips");
      LayerConfig layerConfig = this._layerConfigs["Base Layer"];
      if (layerConfig.states.Count > 0)
      {
        string stateName2 = layerConfig.states[0].stateName;
        this.SetStateInLayer("Base Layer", stateName2, true);
        this._currentState = stateName2;
        this.Log("Fallback: Set first available state: " + stateName2);
      }
    }
    Action onAllClipsLoaded = this.OnAllClipsLoaded;
    if (onAllClipsLoaded != null)
      onAllClipsLoaded();
    this.Play();
  }

  public void SetCameraParameter(string parameterName, object value)
  {
    object valueOrDefault = CollectionExtensions.GetValueOrDefault<string, object>((IReadOnlyDictionary<string, object>) this._parameters, parameterName);
    this.Log($"[ANIMATION_DEBUG] 相机参数设置 - Name: {parameterName}, value: {valueOrDefault} -》 {value}");
    this.SetParameter(parameterName, value);
  }

  public void SetParameter(string parameterName, object value)
  {
    object valueOrDefault = CollectionExtensions.GetValueOrDefault<string, object>((IReadOnlyDictionary<string, object>) this._parameters, parameterName);
    if (valueOrDefault == null || value == valueOrDefault)
    {
      this._parameters[parameterName] = value;
    }
    else
    {
      this._parameters[parameterName] = value;
      this.Log($"[ANIMATION_DEBUG] 参数设置 - Name: {parameterName}, value: {valueOrDefault} -》 {value}");
      switch (parameterName)
      {
        case "status":
          this.HandleStatusParameter(value);
          break;
        case "StatsID":
          this.HandleStatsIdParameter(value);
          break;
        default:
          if (this.IsExpressionParameter(parameterName))
          {
            this.HandleExpressionParameter(parameterName, value);
            break;
          }
          break;
      }
      foreach (LayerConfig layerConfig in this._layerConfigs.Values)
      {
        if (layerConfig.layerParameters != null && layerConfig.layerParameters.ContainsKey(parameterName))
        {
          layerConfig.layerParameters[parameterName] = value;
          this.OnLayerParameterChanged(layerConfig.name, parameterName, value);
        }
      }
    }
  }

  private void HandleStatusParameter(object value)
  {
    this.SetParameter("StatsID", (object) this.ConvertStatusToStatsId(value));
  }

  private void HandleStatsIdParameter(object value)
  {
    switch (value)
    {
      case int statsId:
label_7:
        string stateName = this.ConvertStatsIdToStateName(statsId);
        if (string.IsNullOrEmpty(stateName) || !(stateName != this._currentState))
          break;
        this.SetStateInLayer("Base Layer", stateName);
        break;
      case long num1:
        if (num1 >= (long) int.MinValue && num1 <= (long) int.MaxValue)
        {
          statsId = (int) num1;
          goto label_7;
        }
        this.LogError($"StatsID value {num1} is out of int range");
        break;
      case float num2:
        statsId = (int) num2;
        goto label_7;
      case double num3:
        statsId = (int) num3;
        goto label_7;
      default:
        this.LogError($"Unsupported StatsID parameter type: {value?.GetType()}");
        break;
    }
  }

  private void HandleBlinkParameter(object value)
  {
    if (!(value is bool flag))
      return;
    this.SetLayerWeight("EyeBlink", flag ? 1f : 0.0f);
  }

  private bool IsExpressionParameter(string parameterName)
  {
    return parameterName.Contains("Expression") || parameterName.Contains("Emotion") || parameterName.Contains("Face");
  }

  private void HandleExpressionParameter(string parameterName, object value)
  {
  }

  private int ConvertStatusToStatsId(object value)
  {
    switch (value)
    {
      case int statsId:
        return statsId;
      case string s:
        int result;
        if (int.TryParse(s, out result))
          return result;
        break;
    }
    return 0;
  }

  private string ConvertStatsIdToStateName(int statsId)
  {
    if (this._config == null || this._config.layers == null)
    {
      this.LogError("Animation config not loaded");
      return "CharStats";
    }
    foreach (LayerConfig layer in this._config.layers)
    {
      if (layer.transitions != null)
      {
        foreach (AnimationTransitionConfig transition in layer.transitions)
        {
          if (!(transition.fromStateName != this._currentState) && transition.conditions != null)
          {
            bool flag = false;
            foreach (AnimationConditionConfig condition in transition.conditions)
            {
              if (condition.parameter == "StatsID" && condition.mode == 6 && (double) Math.Abs((float) statsId - condition.threshold) < 1.0 / 1000.0)
              {
                flag = true;
                break;
              }
            }
            if (flag)
            {
              this.Log($"[ConvertStatsIdToStateName] Found transition: {this._currentState} -> {transition.toStateName} for statsId {statsId}");
              return transition.toStateName;
            }
          }
        }
      }
    }
    string stateName = !string.IsNullOrEmpty(this._config.defaultState) ? this._config.defaultState : "CharStats";
    this.LogWarning($"No state mapping found for statsId {statsId}, using default state: {stateName}");
    return stateName;
  }

  private void OnLayerParameterChanged(string layerName, string parameterName, object value)
  {
  }

  public void SetState(string stateName, bool immediate = false)
  {
    this.SetStateInLayer("Base Layer", stateName, immediate);
  }

  public void SetStateInLayer(string layerName, string stateName, bool immediate = false)
  {
    if (!this._layers.TryGetValue(layerName, out AnimationMixerPlayable _))
    {
      this.LogError("Layer not found: " + layerName);
    }
    else
    {
      LayerConfig layerConfig = this._layerConfigs[layerName];
      if (layerConfig.states.FirstOrDefault<AnimationStateConfig>((Func<AnimationStateConfig, bool>) (s => s.stateName == stateName)) == null)
      {
        this.LogError($"[ANIMATION_DEBUG] State '{stateName}' not found in layer '{layerName}' - Available states: {string.Join(", ", layerConfig.states.Select<AnimationStateConfig, string>((Func<AnimationStateConfig, string>) (s => s.stateName)))}");
      }
      else
      {
        string previousState = CollectionExtensions.GetValueOrDefault<string, string>((IReadOnlyDictionary<string, string>) this._layerCurrentStates, layerName);
        this._layerCurrentStates[layerName] = stateName;
        if (immediate)
        {
          this.SetLayerStateImmediate(layerName, stateName);
        }
        else
        {
          List<AnimationTransitionConfig> transitions = layerConfig.transitions;
          AnimationTransitionConfig transition = transitions != null ? transitions.FirstOrDefault<AnimationTransitionConfig>((Func<AnimationTransitionConfig, bool>) (t => t.fromStateName == previousState && t.toStateName == stateName)) : (AnimationTransitionConfig) null;
          if (transition != null)
          {
            if (this.IsLayerTransitioning(layerName))
              this.RemoveLayerTransitions(layerName);
            this.StartLayerTransitionWithBlend(layerName, stateName, transition);
          }
          else
          {
            AnimationTransitionConfig intermediateTransition = this.FindIntermediateTransition(layerConfig, previousState, stateName);
            if (intermediateTransition != null)
            {
              if (this.IsLayerTransitioning(layerName))
                this.RemoveLayerTransitions(layerName);
              this.StartLayerTransitionWithBlend(layerName, intermediateTransition.toStateName, intermediateTransition);
            }
            else
            {
              this.LogWarning($"[ANIMATION_DEBUG] No transition found from '{previousState}' to '{stateName}' in layer '{layerName}' - Using immediate transition");
              if (stateName == previousState)
              {
                this.EnsureStateLooping(layerName, stateName);
                return;
              }
              this.SetLayerStateImmediate(layerName, stateName);
            }
          }
        }
        if (!(layerName == "Base Layer"))
          return;
        this._currentState = stateName;
        Action<string> onStateChanged = this.OnStateChanged;
        if (onStateChanged == null)
          return;
        onStateChanged(stateName);
      }
    }
  }

  public void Log(string msg)
  {
  }

  public void LogWarning(string msg)
  {
  }

  public void LogError(string msg) => LogManager.LogError(msg);

  private AnimationTransitionConfig FindIntermediateTransition(
    LayerConfig layerConfig,
    string fromState,
    string targetState)
  {
    if (layerConfig.transitions == null)
      return (AnimationTransitionConfig) null;
    foreach (AnimationTransitionConfig transition1 in layerConfig.transitions)
    {
      AnimationTransitionConfig transition = transition1;
      if (transition.fromStateName == fromState)
      {
        foreach (AnimationTransitionConfig transitionConfig in layerConfig.transitions.Where<AnimationTransitionConfig>((Func<AnimationTransitionConfig, bool>) (t => t.fromStateName == transition.toStateName)))
        {
          if (transitionConfig.toStateName == targetState || transitionConfig.conditions == null || transitionConfig.conditions.Count == 0)
            return transition;
        }
      }
    }
    return (AnimationTransitionConfig) null;
  }

  private void EnsureStateLooping(string layerName, string stateName)
  {
    AnimationClipPlayable playable;
    if (!this._clipPlayables.TryGetValue($"{layerName}_{stateName}", out playable))
      return;
    PlayableExtensions.SetDone<AnimationClipPlayable>(playable, false);
    if (PlayableExtensions.GetTime<AnimationClipPlayable>(playable) >= PlayableExtensions.GetDuration<AnimationClipPlayable>(playable))
      PlayableExtensions.SetTime<AnimationClipPlayable>(playable, 0.0);
    if (PlayableExtensions.GetPlayState<AnimationClipPlayable>(playable) == PlayState.Playing)
      return;
    PlayableExtensions.Play<AnimationClipPlayable>(playable);
  }

  private int GetLayerStateIndex(string layerName, string stateName)
  {
    LayerConfig layerConfig;
    if (!this._layerConfigs.TryGetValue(layerName, out layerConfig))
      return -1;
    for (int index = 0; index < layerConfig.states.Count; ++index)
    {
      if (layerConfig.states[index].stateName == stateName)
        return index;
    }
    return -1;
  }

  private void RemoveLayerTransitions(string layerName)
  {
    this._activeTransitions.RemoveAll((Predicate<MixCharacterPlayable.LayerTransitionData>) (t => t.layerName == layerName));
  }

  public void SetLayerWeight(string layerName, float weight)
  {
    LayerConfig layerConfig;
    if (this._layerConfigs.TryGetValue(layerName, out layerConfig))
      PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(this._mixerPlayable, layerConfig.layerIndex, weight);
    else
      this.LogWarning($"Layer '{layerName}' not found");
  }

  public object GetParameter(string parameterName)
  {
    return CollectionExtensions.GetValueOrDefault<string, object>((IReadOnlyDictionary<string, object>) this._parameters, parameterName);
  }

  public bool IsLayerTransitioning(string layerName)
  {
    return this._activeTransitions.Any<MixCharacterPlayable.LayerTransitionData>((Func<MixCharacterPlayable.LayerTransitionData, bool>) (t => t.layerName == layerName));
  }

  public string GetLayerCurrentState(string layerName)
  {
    return CollectionExtensions.GetValueOrDefault<string, string>((IReadOnlyDictionary<string, string>) this._layerCurrentStates, layerName, "");
  }

  public void StopLayerTransitions(string layerName) => this.RemoveLayerTransitions(layerName);

  public void ResetDefaultState()
  {
    string defaultState = this._config.defaultState;
    if (this._clipPlayables.ContainsKey("Base Layer_" + defaultState))
    {
      this.SetStateInLayer("Base Layer", defaultState, true);
      this._currentState = defaultState;
    }
    else
      this.LogError($"Cannot force set state '{defaultState}' - not found in clips");
  }

  public void ForceSetDefaultState(string stateName = null)
  {
    string stateName1 = stateName ?? "Character";
    if (this._clipPlayables.ContainsKey("Base Layer_" + stateName1))
    {
      this.SetStateInLayer("Base Layer", stateName1, true);
      this._currentState = stateName1;
      Action<string> onStateChanged = this.OnStateChanged;
      if (onStateChanged == null)
        return;
      onStateChanged(stateName1);
    }
    else
      this.LogError($"Cannot force set state '{stateName1}' - not found in clips");
  }

  public void Update()
  {
    if (!this._isInitialized)
      return;
    this.CheckTransitions();
    this.UpdateLayerTransitions();
    this.NormalizeAllActiveWeights("Base Layer");
    this.MaintainAnimationLooping("Base Layer");
    this.ValidateLayerWeights("Base Layer");
  }

  private void ClearInactiveStateWeights(string layerName)
  {
    AnimationMixerPlayable playable;
    if (!this._layers.TryGetValue(layerName, out playable))
      return;
    string valueOrDefault = CollectionExtensions.GetValueOrDefault<string, string>((IReadOnlyDictionary<string, string>) this._layerCurrentStates, layerName);
    int layerStateIndex = this.GetLayerStateIndex(layerName, valueOrDefault);
    for (int inputIndex = 0; inputIndex < PlayableExtensions.GetInputCount<AnimationMixerPlayable>(playable); ++inputIndex)
    {
      if (inputIndex != layerStateIndex)
        PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(playable, inputIndex, 0.0f);
    }
  }

  private void NormalizeAllActiveWeights(string layerName)
  {
    AnimationMixerPlayable playable;
    if (!this._layers.TryGetValue(layerName, out playable))
      return;
    float num = 0.0f;
    List<int> intList = new List<int>();
    for (int inputIndex = 0; inputIndex < PlayableExtensions.GetInputCount<AnimationMixerPlayable>(playable); ++inputIndex)
    {
      float inputWeight = PlayableExtensions.GetInputWeight<AnimationMixerPlayable>(playable, inputIndex);
      if ((double) inputWeight > 1.0 / 1000.0)
      {
        num += inputWeight;
        intList.Add(inputIndex);
      }
    }
    if ((double) num <= 1.0 / 1000.0 || intList.Count <= 0)
      return;
    foreach (int inputIndex in intList)
    {
      float inputWeight = PlayableExtensions.GetInputWeight<AnimationMixerPlayable>(playable, inputIndex);
      PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(playable, inputIndex, inputWeight / num);
    }
  }

  private void UpdateLayerTransitions()
  {
    for (int index = this._activeTransitions.Count - 1; index >= 0; --index)
    {
      MixCharacterPlayable.LayerTransitionData activeTransition = this._activeTransitions[index];
      activeTransition.elapsedTime += Time.deltaTime;
      float t = Mathf.Clamp01(activeTransition.elapsedTime / activeTransition.duration);
      AnimationMixerPlayable playable1;
      if (!this._layers.TryGetValue(activeTransition.layerName, out playable1))
      {
        this._activeTransitions.RemoveAt(index);
      }
      else
      {
        float num1 = Mathf.Lerp(activeTransition.initialFromWeight, 0.0f, t);
        float num2 = Mathf.Lerp(activeTransition.initialToWeight, 1f, t);
        LayerConfig layerConfig = this._layerConfigs[activeTransition.layerName];
        AnimationStateConfig animationStateConfig1 = layerConfig.states.ElementAtOrDefault<AnimationStateConfig>(activeTransition.fromStateIndex);
        AnimationStateConfig animationStateConfig2 = layerConfig.states.ElementAtOrDefault<AnimationStateConfig>(activeTransition.toStateIndex);
        float num3 = num1 + num2;
        float weight1;
        float weight2;
        if ((double) num3 > 1.0 / 1000.0)
        {
          weight1 = num1 / num3;
          weight2 = num2 / num3;
        }
        else
        {
          weight1 = 0.0f;
          weight2 = 1f;
        }
        this.Log($"[Animation] 状态切换ing!!! --》  from{activeTransition.fromStateIndex} -> to {activeTransition.toStateIndex} toWeight: {weight2} fromWeight = {weight1}");
        if (activeTransition.fromStateIndex >= 0)
        {
          PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(playable1, activeTransition.fromStateIndex, weight1);
          AnimationClipPlayable playable2;
          if (animationStateConfig1 != null && this._clipPlayables.TryGetValue($"{activeTransition.layerName}_{animationStateConfig1.stateName}", out playable2))
            PlayableExtensions.SetSpeed<AnimationClipPlayable>(playable2, (double) animationStateConfig1.speed);
        }
        if (activeTransition.toStateIndex >= 0)
        {
          PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(playable1, activeTransition.toStateIndex, weight2);
          AnimationClipPlayable playable3;
          if (animationStateConfig2 != null && this._clipPlayables.TryGetValue($"{activeTransition.layerName}_{animationStateConfig2.stateName}", out playable3))
            PlayableExtensions.SetSpeed<AnimationClipPlayable>(playable3, (double) animationStateConfig2.speed);
        }
        if ((double) t >= 1.0)
        {
          this.Log($"[Animation] 状态切换过渡完成处理--》  from{activeTransition.fromStateIndex} -> to {activeTransition.toStateIndex} toWeight: {1} fromWeight = {(ValueType) 0.0f}");
          if (activeTransition.fromStateIndex >= 0)
            PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(playable1, activeTransition.fromStateIndex, 0.0f);
          if (activeTransition.toStateIndex >= 0)
            PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(playable1, activeTransition.toStateIndex, 1f);
          for (int inputIndex = 0; inputIndex < PlayableExtensions.GetInputCount<AnimationMixerPlayable>(playable1); ++inputIndex)
          {
            if (inputIndex != activeTransition.toStateIndex)
              PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(playable1, inputIndex, 0.0f);
          }
          this._activeTransitions.RemoveAt(index);
          this.Log("[ANIMATION] Transition completed: " + activeTransition.layerName);
        }
      }
    }
  }

  private void ValidateLayerWeights(string layerName)
  {
    AnimationMixerPlayable playable;
    if (!this._layers.TryGetValue(layerName, out playable))
      return;
    float num1 = 0.0f;
    int num2 = 0;
    for (int inputIndex = 0; inputIndex < PlayableExtensions.GetInputCount<AnimationMixerPlayable>(playable); ++inputIndex)
    {
      float inputWeight = PlayableExtensions.GetInputWeight<AnimationMixerPlayable>(playable, inputIndex);
      num1 += inputWeight;
      if ((double) inputWeight > 0.0099999997764825821)
        ++num2;
    }
    if (num2 <= 1 || this.IsLayerTransitioning(layerName))
      return;
    this.LogWarning($"Layer '{layerName}' has {num2} active states with total weight {num1} - this may cause blending issues");
    string valueOrDefault = CollectionExtensions.GetValueOrDefault<string, string>((IReadOnlyDictionary<string, string>) this._layerCurrentStates, layerName);
    if (string.IsNullOrEmpty(valueOrDefault))
      return;
    this.SetLayerStateImmediate(layerName, valueOrDefault);
  }

  private void MaintainAnimationLooping(string layerName)
  {
    if (this.IsLayerTransitioning(layerName))
      return;
    string currentState = CollectionExtensions.GetValueOrDefault<string, string>((IReadOnlyDictionary<string, string>) this._layerCurrentStates, layerName);
    AnimationClipPlayable playable;
    if (string.IsNullOrEmpty(currentState) || !this._clipPlayables.TryGetValue($"{layerName}_{currentState}", out playable))
      return;
    double time = PlayableExtensions.GetTime<AnimationClipPlayable>(playable);
    double duration = PlayableExtensions.GetDuration<AnimationClipPlayable>(playable);
    double num = duration;
    if (time < num)
      return;
    bool flag = false;
    LayerConfig layerConfig;
    if (this._layerConfigs.TryGetValue(layerName, out layerConfig))
    {
      AnimationStateConfig animationStateConfig = layerConfig.states.FirstOrDefault<AnimationStateConfig>((Func<AnimationStateConfig, bool>) (s => s.stateName == currentState));
      flag = animationStateConfig != null && animationStateConfig.isLoop;
    }
    if (flag)
    {
      PlayableExtensions.SetTime<AnimationClipPlayable>(playable, 0.0);
    }
    else
    {
      PlayableExtensions.SetTime<AnimationClipPlayable>(playable, duration);
      PlayableExtensions.Pause<AnimationClipPlayable>(playable);
    }
  }

  private void StartLayerTransitionWithBlend(
    string layerName,
    string toStateName,
    AnimationTransitionConfig transition)
  {
    AnimationMixerPlayable playable1;
    if (!this._layers.TryGetValue(layerName, out playable1))
    {
      this.LogError("Layer not found: " + layerName);
    }
    else
    {
      string valueOrDefault = CollectionExtensions.GetValueOrDefault<string, string>((IReadOnlyDictionary<string, string>) this._layerCurrentStates, layerName);
      int layerStateIndex1 = this.GetLayerStateIndex(layerName, valueOrDefault);
      int layerStateIndex2 = this.GetLayerStateIndex(layerName, toStateName);
      if (layerStateIndex2 == -1)
      {
        this.LogError($"Target state '{toStateName}' not found in layer '{layerName}'");
      }
      else
      {
        this.RemoveLayerTransitions(layerName);
        AnimationClipPlayable playable2;
        if (this._clipPlayables.TryGetValue($"{layerName}_{toStateName}", out playable2))
        {
          this.Log($"[Animation] StartLayerTransitionWithBlend 状态切换 --》state: {valueOrDefault} -> {toStateName} index:{layerStateIndex1} -> {layerStateIndex2}");
          double num = 0.0;
          if ((double) transition.offset != 0.0)
          {
            double duration = PlayableExtensions.GetDuration<AnimationClipPlayable>(playable2);
            num = (double) transition.offset <= 0.0 ? Math.Max(duration + (double) transition.offset * duration, 0.0) : Math.Min((double) transition.offset * duration, duration);
          }
          else
          {
            double duration = PlayableExtensions.GetDuration<AnimationClipPlayable>(playable2);
            if (duration > 0.1)
              num = Math.Min(0.05, duration * 0.01);
          }
          PlayableExtensions.SetTime<AnimationClipPlayable>(playable2, num);
          PlayableExtensions.SetDone<AnimationClipPlayable>(playable2, false);
          PlayableExtensions.Play<AnimationClipPlayable>(playable2);
        }
        float num1 = layerStateIndex1 >= 0 ? PlayableExtensions.GetInputWeight<AnimationMixerPlayable>(playable1, layerStateIndex1) : 1f;
        float a = transition.transitionDuration;
        AnimationClipPlayable playable3;
        if (!transition.hasFixedDuration && layerStateIndex1 >= 0 && this._clipPlayables.TryGetValue($"{layerName}_{valueOrDefault}", out playable3))
        {
          double duration = PlayableExtensions.GetDuration<AnimationClipPlayable>(playable3);
          a = transition.transitionDuration * (float) duration;
        }
        MixCharacterPlayable.LayerTransitionData layerTransitionData = new MixCharacterPlayable.LayerTransitionData()
        {
          layerName = layerName,
          fromStateIndex = layerStateIndex1,
          toStateIndex = layerStateIndex2,
          duration = Mathf.Max(a, 0.01f),
          elapsedTime = 0.0f,
          initialFromWeight = num1,
          initialToWeight = 0.0f
        };
        this.Log($"【Animation】 添加过渡 state :{valueOrDefault} -》 {toStateName} idnex {layerStateIndex1} -》 {layerStateIndex2}  duration:{a} currentFromWeight：{num1} ");
        this._activeTransitions.Add(layerTransitionData);
        this._layerCurrentStates[layerName] = toStateName;
      }
    }
  }

  private void SetLayerStateImmediate(string layerName, string stateName)
  {
    AnimationMixerPlayable playable1;
    if (!this._layers.TryGetValue(layerName, out playable1))
    {
      this.LogError("Layer not found: " + layerName);
    }
    else
    {
      this.Log("[Animation] 状态切换 --》 清空权重 stateName: " + stateName);
      for (int inputIndex = 0; inputIndex < PlayableExtensions.GetInputCount<AnimationMixerPlayable>(playable1); ++inputIndex)
        PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(playable1, inputIndex, 0.0f);
      int layerStateIndex = this.GetLayerStateIndex(layerName, stateName);
      if (layerStateIndex >= 0)
      {
        this.Log($"[Animation] 状态切换 --》  stateName: {stateName}  targetStateIndex: {layerStateIndex} weight = 1");
        PlayableExtensions.SetInputWeight<AnimationMixerPlayable>(playable1, layerStateIndex, 1f);
        AnimationClipPlayable playable2;
        if (this._clipPlayables.TryGetValue($"{layerName}_{stateName}", out playable2))
        {
          PlayableExtensions.SetTime<AnimationClipPlayable>(playable2, 0.0);
          AnimationStateConfig animationStateConfig = this._layerConfigs[layerName].states.FirstOrDefault<AnimationStateConfig>((Func<AnimationStateConfig, bool>) (s => s.stateName == stateName));
          if (animationStateConfig != null)
            PlayableExtensions.SetSpeed<AnimationClipPlayable>(playable2, (double) animationStateConfig.speed);
          PlayableExtensions.Play<AnimationClipPlayable>(playable2);
        }
      }
      this.RemoveLayerTransitions(layerName);
    }
  }

  private bool CheckTransitions()
  {
    foreach (LayerConfig layerConfig in this._layerConfigs.Values)
    {
      if (layerConfig.transitions != null)
      {
        string valueOrDefault = CollectionExtensions.GetValueOrDefault<string, string>((IReadOnlyDictionary<string, string>) this._layerCurrentStates, layerConfig.name);
        if (!string.IsNullOrEmpty(valueOrDefault) && !this.IsLayerTransitioning(layerConfig.name))
        {
          foreach (AnimationTransitionConfig transition in layerConfig.transitions)
          {
            if (!(transition.fromStateName != valueOrDefault) && this.ShouldTransition(transition))
            {
              AnimationClipPlayable playable1;
              if (transition.hasExitTime && this._clipPlayables.TryGetValue($"{layerConfig.name}_{valueOrDefault}", out playable1))
              {
                double time = PlayableExtensions.GetTime<AnimationClipPlayable>(playable1);
                double duration = PlayableExtensions.GetDuration<AnimationClipPlayable>(playable1);
                double num = duration > 0.0 ? time / duration : 1.0;
                double exitTime = (double) transition.exitTime;
                if ((double) transition.exitTime < 1.0)
                {
                  if (num % 1.0 < exitTime)
                    continue;
                }
                else if (num < exitTime)
                  continue;
              }
              if (transition.toStateName == valueOrDefault)
              {
                AnimationClipPlayable playable2;
                if (this._clipPlayables.TryGetValue($"{layerConfig.name}_{valueOrDefault}", out playable2))
                  PlayableExtensions.SetTime<AnimationClipPlayable>(playable2, 0.0);
              }
              else
                this.StartLayerTransitionWithBlend(layerConfig.name, transition.toStateName, transition);
              return true;
            }
          }
        }
      }
    }
    return true;
  }

  private string GetStateNameByIndex(string layerName, int stateIndex)
  {
    LayerConfig layerConfig;
    return !this._layerConfigs.TryGetValue(layerName, out layerConfig) || stateIndex < 0 || stateIndex >= layerConfig.states.Count ? "" : layerConfig.states[stateIndex].stateName;
  }

  private bool ShouldTransition(AnimationTransitionConfig transition)
  {
    if (transition.conditions == null || transition.conditions.Count == 0)
      return true;
    foreach (AnimationConditionConfig condition in transition.conditions)
    {
      object obj;
      if (!this._parameters.TryGetValue(condition.parameter, out obj))
      {
        this.LogWarning($"[ANIMATION_DEBUG] Parameter '{condition.parameter}' not found for transition condition");
        return false;
      }
      if (!this.EvaluateCondition(condition, obj))
        return false;
    }
    this.Log($"[ANIMATION_DEBUG] All conditions passed for transition {transition.fromStateName} -> {transition.toStateName}");
    return true;
  }

  private bool EvaluateCondition(AnimationConditionConfig condition, object value)
  {
    if (value == null)
      return false;
    switch (condition.mode)
    {
      case 1:
        return Convert.ToBoolean(value);
      case 2:
        return !Convert.ToBoolean(value);
      case 3:
        return (double) Convert.ToSingle(value) > (double) condition.threshold;
      case 4:
        return (double) Convert.ToSingle(value) < (double) condition.threshold;
      case 6:
        return (double) Math.Abs(Convert.ToSingle(value) - condition.threshold) < 1.0 / 1000.0;
      case 7:
        return (double) Math.Abs(Convert.ToSingle(value) - condition.threshold) >= 1.0 / 1000.0;
      default:
        return value.ToString() == condition.threshold.ToString();
    }
  }

  public void Play()
  {
    if (!this._playableGraph.IsValid())
      return;
    this._playableGraph.Play();
  }

  public void Stop()
  {
    if (!this._playableGraph.IsValid())
      return;
    this._playableGraph.Stop();
  }

  public void OnDestroy()
  {
    this.CleanupExistingResources();
    if (this._playableGraph.IsValid())
      this._playableGraph.Destroy();
    this._parameters.Clear();
    this._isInitialized = false;
  }

  public MixCharacterPlayable.AnimationStateSnapshot SaveCurrentState()
  {
    return new MixCharacterPlayable.AnimationStateSnapshot()
    {
      parameters = new Dictionary<string, object>((IDictionary<string, object>) this._parameters),
      currentState = this._currentState,
      layerCurrentStates = new Dictionary<string, string>((IDictionary<string, string>) this._layerCurrentStates),
      activeTransitions = new List<MixCharacterPlayable.LayerTransitionData>((IEnumerable<MixCharacterPlayable.LayerTransitionData>) this._activeTransitions)
    };
  }

  public void RestoreState(
    MixCharacterPlayable.AnimationStateSnapshot snapshot,
    bool preserveParameters = true)
  {
    if (preserveParameters && snapshot.parameters != null)
    {
      foreach (KeyValuePair<string, object> parameter in snapshot.parameters)
        this._parameters[parameter.Key] = parameter.Value;
    }
    if (string.IsNullOrEmpty(snapshot.currentState))
      return;
    this._currentState = snapshot.currentState;
  }

  public class LayerTransitionData
  {
    public string layerName;
    public int fromStateIndex;
    public int toStateIndex;
    public float duration;
    public float elapsedTime;
    public float initialFromWeight;
    public float initialToWeight;

    public float NormalizedTime => Mathf.Clamp01(this.elapsedTime / this.duration);
  }

  public class AnimationStateSnapshot
  {
    public Dictionary<string, object> parameters;
    public string currentState;
    public Dictionary<string, string> layerCurrentStates;
    public List<MixCharacterPlayable.LayerTransitionData> activeTransitions;
  }
}

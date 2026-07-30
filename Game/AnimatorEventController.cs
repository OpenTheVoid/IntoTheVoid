// Decompiled with JetBrains decompiler
// Type: AnimatorEventController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using AK.Wwise;
using MyInk;
using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
public class AnimatorEventController : MonoBehaviour
{
  private static readonly int AnimStateIndex = Animator.StringToHash(nameof (AnimStateIndex));
  private static readonly int MTalk = Animator.StringToHash(nameof (MTalk));
  private const string MouthLayerName = "Mouth";
  private const string NPC002ShowName = "NPC002Show";
  private const float RTPCDivisor = 48f;
  [SerializeField]
  private Transform NPCGroup;
  [SerializeField]
  private RTPC WwiseTypeRTPCProperty;
  [SerializeField]
  private int Offset;
  private string _talkingName;
  private float _lastRTPCValue;
  private Dictionary<string, int> _mouthLayerIndices;
  private Dictionary<string, Animator> _animatorDictionary;
  private Dictionary<Animator, bool> _animatorHasMTalk;
  private Dictionary<Animator, bool> _animatorHasAnimStateIndex;

  private void Start() => this.InitializeComponent();

  private void Update() => this.UpdateAnimLayerWeight();

  private void OnDestroy()
  {
  }

  private void InitializeComponent()
  {
    this.RegisterEvents();
    this.InitializeDictionaries();
    this.CacheAnimatorData();
  }

  private void InitializeDictionaries()
  {
    this._animatorDictionary = new Dictionary<string, Animator>(8);
    this._mouthLayerIndices = new Dictionary<string, int>(8);
    this._animatorHasMTalk = new Dictionary<Animator, bool>(8);
    this._animatorHasAnimStateIndex = new Dictionary<Animator, bool>(8);
  }

  private void CacheAnimatorData()
  {
    if (!(bool) (UnityEngine.Object) this.NPCGroup)
      return;
    foreach (Animator componentsInChild in this.NPCGroup.GetComponentsInChildren<Animator>(true))
    {
      if ((bool) (UnityEngine.Object) componentsInChild.runtimeAnimatorController)
      {
        componentsInChild.cullingMode = AnimatorCullingMode.AlwaysAnimate;
        string name = componentsInChild.gameObject.name;
        this._animatorDictionary.TryAdd(name, componentsInChild);
        this.CacheMouthLayerIndex(componentsInChild, name);
        this.CacheAnimatorParameters(componentsInChild);
      }
    }
  }

  private void CacheMouthLayerIndex(Animator animator, string gameObjectName)
  {
    int layerIndex = animator.GetLayerIndex("Mouth");
    if (layerIndex < 0)
      return;
    this._mouthLayerIndices.TryAdd(gameObjectName, layerIndex);
  }

  private void CacheAnimatorParameters(Animator animator)
  {
    this._animatorHasMTalk[animator] = AnimatorEventController.HasParameter(animator, AnimatorEventController.MTalk);
    this._animatorHasAnimStateIndex[animator] = AnimatorEventController.HasParameter(animator, AnimatorEventController.AnimStateIndex);
  }

  private void RegisterEvents()
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent<string[]>("DialogueChangeAnimStateEvent", new Action<string[]>(this.SetAnimState));
    Opsive.Shared.Events.EventHandler.RegisterEvent<string[]>("DialogueChangeIDEvent", new Action<string[]>(this.SetTalkAnimState));
    Opsive.Shared.Events.EventHandler.RegisterEvent("DialogueStopVoiceEvent", new Action(this.StopTalkAnimState));
  }

  private void UnregisterEvents()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<string[]>("DialogueChangeAnimStateEvent", new Action<string[]>(this.SetAnimState));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<string[]>("DialogueChangeIDEvent", new Action<string[]>(this.SetTalkAnimState));
    Opsive.Shared.Events.EventHandler.UnregisterEvent("DialogueStopVoiceEvent", new Action(this.StopTalkAnimState));
  }

  private void UpdateAnimLayerWeight()
  {
    if (!this.IsValidForWeightUpdate())
      return;
    float globalValue = this.WwiseTypeRTPCProperty.GetGlobalValue();
    if (this.ShouldSkipWeightUpdate(globalValue))
      return;
    this._lastRTPCValue = globalValue;
    this.ApplyLayerWeights(this.CalculateWeightValue(globalValue));
  }

  private bool IsValidForWeightUpdate()
  {
    if (this.WwiseTypeRTPCProperty != null)
    {
      Dictionary<string, Animator> animatorDictionary = this._animatorDictionary;
      // ISSUE: explicit non-virtual call
      if ((animatorDictionary != null ? ((animatorDictionary.Count) > 0 ? 1 : 0) : 0) != 0)
      {
        Dictionary<string, int> mouthLayerIndices = this._mouthLayerIndices;
        // ISSUE: explicit non-virtual call
        return mouthLayerIndices != null && (mouthLayerIndices.Count) > 0;
      }
    }
    return false;
  }

  private bool ShouldSkipWeightUpdate(float rtpcValue)
  {
    return Mathf.Approximately(rtpcValue, this._lastRTPCValue) && !string.IsNullOrEmpty(this._talkingName);
  }

  private float CalculateWeightValue(float rtpcValue)
  {
    return Mathf.Max((float) (((double) rtpcValue + (double) this.Offset) / 48.0), 0.0f);
  }

  private void ApplyLayerWeights(float weightValue)
  {
    foreach (KeyValuePair<string, int> mouthLayerIndex in this._mouthLayerIndices)
    {
      string str1;
      int num1;
      mouthLayerIndex.Deconstruct(out str1, out num1);
      string str2 = str1;
      int num2 = num1;
      if (!this.IsDogShow(str2))
      {
        Animator animator = this._animatorDictionary[str2];
        float num3 = this.IsTalkingAnimator(str2) ? weightValue : 1f;
        int layerIndex = num2;
        double weight = (double) num3;
        animator.SetLayerWeight(layerIndex, (float) weight);
      }
    }
  }

  private bool IsDogShow(string animatorName)
  {
    return string.Equals(animatorName, "NPC002Show", StringComparison.Ordinal);
  }

  private bool IsTalkingAnimator(string animatorName)
  {
    return string.Equals(animatorName, this._talkingName, StringComparison.Ordinal);
  }

  private void SetAnimState(string[] tags)
  {
    if (!AnimatorEventController.IsValidTagArray(tags))
      return;
    foreach (string tag in tags)
      this.ProcessAnimStateTag(tag);
  }

  private void ProcessAnimStateTag(string tagName)
  {
    if (string.IsNullOrEmpty(tagName))
      return;
    string[] splitTag = tagName.Split(':', StringSplitOptions.None);
    string name;
    Animator animator;
    int animIndex;
    if (!AnimatorEventController.IsValidSplitTag(splitTag, tagName) || !AnimatorEventController.GetNameByID(splitTag[0].Trim(), out name) || !this.TryGetValidAnimator(name, out animator) || !AnimatorEventController.TryParseAnimIndex(splitTag[1], out animIndex))
      return;
    this.SetAnimatorInteger(animator, animIndex);
  }

  private static bool IsValidSplitTag(string[] splitTag, string originalTag)
  {
    if (splitTag.Length == 2)
      return true;
    LogManager.LogError("@ink AnimState Tag分隔符出错，当前使用Tag=" + originalTag);
    return false;
  }

  private static bool TryParseAnimIndex(string indexString, out int animIndex)
  {
    return int.TryParse(indexString.Trim(), out animIndex);
  }

  private void SetAnimatorInteger(Animator animator, int animIndex)
  {
    bool flag;
    if (!(this._animatorHasAnimStateIndex.TryGetValue(animator, out flag) & flag))
      return;
    animator.SetInteger(AnimatorEventController.AnimStateIndex, animIndex);
  }

  private void SetTalkAnimState(string[] tags)
  {
    string name;
    if (!this.IsValidTalkTags(tags) || !AnimatorEventController.GetNameByID(tags[1].Trim(), out name))
      return;
    this.ResetAllTalkStates();
    this.SetCurrentTalkingCharacter(name);
  }

  private bool IsValidTalkTags(string[] tags)
  {
    return tags != null && tags.Length >= 2 && !string.IsNullOrEmpty(tags[1]);
  }

  private void ResetAllTalkStates()
  {
    foreach (KeyValuePair<string, Animator> animator1 in this._animatorDictionary)
    {
      Animator animator2 = animator1.Value;
      string key = animator1.Key;
      this.ResetTalkBool(animator2);
      this.ResetDogShowLayer(animator2, key);
    }
  }

  private void ResetTalkBool(Animator animator)
  {
    if (!this.CanSetBool(animator))
      return;
    animator.SetBool(AnimatorEventController.MTalk, false);
  }

  private void ResetDogShowLayer(Animator animator, string animatorName)
  {
    int layerIndex;
    if (!this.IsDogShow(animatorName) || !this._mouthLayerIndices.TryGetValue(animatorName, out layerIndex) || !(bool) (UnityEngine.Object) animator)
      return;
    animator.SetLayerWeight(layerIndex, 0.0f);
  }

  private void SetCurrentTalkingCharacter(string prefabName)
  {
    Animator animator;
    if (!this.TryGetValidAnimator(prefabName, out animator))
      return;
    this.SetTalkingBool(animator);
    this.SetSpecialLayerWeight(animator, prefabName);
    this._talkingName = prefabName;
  }

  private void SetTalkingBool(Animator animator)
  {
    if (!this.CanSetBool(animator))
      return;
    animator.SetBool(AnimatorEventController.MTalk, true);
  }

  private void SetSpecialLayerWeight(Animator animator, string prefabName)
  {
    int layerIndex;
    if (!this.IsDogShow(prefabName) || !this._mouthLayerIndices.TryGetValue(prefabName, out layerIndex) || !(bool) (UnityEngine.Object) animator)
      return;
    animator.SetLayerWeight(layerIndex, 1f);
  }

  private void StopTalkAnimState()
  {
    if (this._animatorDictionary == null)
      return;
    foreach (KeyValuePair<string, Animator> animator1 in this._animatorDictionary)
    {
      Animator animator2 = animator1.Value;
      if (this.CanSetBool(animator2))
        animator2.SetBool(AnimatorEventController.MTalk, false);
    }
    this._talkingName = (string) null;
  }

  private static bool IsValidTagArray(string[] tags) => tags != null && tags.Length > 0;

  private bool TryGetValidAnimator(string prefabName, out Animator animator)
  {
    return this._animatorDictionary.TryGetValue(prefabName, out animator) && (bool) (UnityEngine.Object) animator;
  }

  private bool CanSetBool(Animator animator)
  {
    bool flag = false;
    return ((!(bool) (UnityEngine.Object) animator ? 0 : (this._animatorHasMTalk.TryGetValue(animator, out flag) ? 1 : 0)) & (flag ? 1 : 0)) != 0;
  }

  private static bool GetNameByID(string tag, out string name)
  {
    name = string.Empty;
    if (string.IsNullOrEmpty(tag))
      return false;
    string s;
    MonoSingleton<DialogueManager>.Instance.GetVariableState(tag, out s);
    int result;
    if (string.IsNullOrEmpty(s) || !int.TryParse(s, out result) || result == 0)
      return false;
    NpcSht npcSht = Singleton<ExcelDataLoader>.instance.Get<NpcSht>(result);
    int? prefabShow = npcSht?.PrefabShow;
    if (!prefabShow.HasValue || (prefabShow ?? default) == 0)
      return false;
    string empty = string.Empty;
    ResourceSheetMananger.GetPath(npcSht.PrefabShow, ref empty);
    return !string.IsNullOrEmpty(empty) && AnimatorEventController.TryExtractNameFromPath(empty, out name);
  }

  private static bool TryExtractNameFromPath(string assetName, out string name)
  {
    int num = assetName.LastIndexOf('/');
    if (num >= 0 && num < assetName.Length - 1)
    {
      name = assetName.Substring(num + 1);
      return true;
    }
    name = string.Empty;
    return false;
  }

  private static bool HasParameter(Animator animator, int parameterHash)
  {
    if ((UnityEngine.Object) animator?.runtimeAnimatorController == (UnityEngine.Object) null)
      return false;
    try
    {
      foreach (AnimatorControllerParameter parameter in animator.parameters)
      {
        if (parameter.nameHash == parameterHash)
          return true;
      }
    }
    catch (Exception ex)
    {
      return false;
    }
    return false;
  }

  public void Exit()
  {
    this.UnregisterEvents();
    this.ClearDictionaries();
    this._talkingName = (string) null;
  }

  private void ClearDictionaries()
  {
    this._animatorDictionary?.Clear();
    this._animatorDictionary = (Dictionary<string, Animator>) null;
    this._mouthLayerIndices?.Clear();
    this._mouthLayerIndices = (Dictionary<string, int>) null;
    this._animatorHasMTalk?.Clear();
    this._animatorHasMTalk = (Dictionary<Animator, bool>) null;
    this._animatorHasAnimStateIndex?.Clear();
    this._animatorHasAnimStateIndex = (Dictionary<Animator, bool>) null;
  }
}

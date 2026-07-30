// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SkillAnimationHandler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using System.Collections.Generic;
using TPS.RunTime.Skill;
using TPSData;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

#nullable disable
namespace TPS.RunTime;

public class SkillAnimationHandler
{
  private readonly AnimatorMonitor _mAnimMonitor;
  private readonly Dictionary<int, Dictionary<int, SkillAnimationBase>> _mSkillControls;
  private readonly Dictionary<int, Dictionary<int, int>> _mSkillPortControls;
  private readonly Dictionary<int, Dictionary<int, float>> _mSkillWeightControls;
  private int _additiveState;
  private float _fadeOutIn;
  private SkillClipLogicNode _skillClipLogicNode;
  private readonly Dictionary<int, SkillVisualDefinition> backUpSkillVisualDefinitions;
  private int curSkillGroupIndex;
  private int curSkillId;
  private readonly List<SkillAnimationBase> fadeOutSkillAnimationBases = new List<SkillAnimationBase>();
  private AnimationLayerMixerPlayable mCombatMixer;
  private AnimationLayerMixerPlayable mSkillMixer;

  public SkillAnimationHandler(
    AnimatorMonitor animMonitor,
    AnimationLayerMixerPlayable mixer,
    SkillVisualDefinition[] skillVisualDefs)
  {
    this._skillClipLogicNode = new SkillClipLogicNode();
    if (skillVisualDefs == null)
    {
      LogManager.LogError("动画配置错误: skillVisualDefs == null!");
    }
    else
    {
      this._mAnimMonitor = animMonitor;
      this.mCombatMixer = mixer;
      this._mSkillPortControls = new Dictionary<int, Dictionary<int, int>>();
      this._mSkillWeightControls = new Dictionary<int, Dictionary<int, float>>();
      this._mSkillControls = new Dictionary<int, Dictionary<int, SkillAnimationBase>>();
      this.backUpSkillVisualDefinitions = new Dictionary<int, SkillVisualDefinition>();
      animMonitor.VfxIKValid = false;
      foreach (SkillVisualDefinition skillVisualDef in skillVisualDefs)
      {
        if ((Object) skillVisualDef == (Object) null)
        {
          if (Application.isPlaying)
            LogManager.LogError($"角色 iD:{animMonitor.BeUnit.ExcelID} 对应技能配置丢失, @注意:请在技能编辑器下重新保存上传,或是某个技能配置忘记提交");
        }
        else
        {
          this.backUpSkillVisualDefinitions[skillVisualDef.SkillId] = skillVisualDef;
          if (!this._mSkillControls.ContainsKey(skillVisualDef.SkillId) && (!Application.isPlaying || animMonitor.HasSkill(skillVisualDef.SkillId)))
          {
            Dictionary<int, SkillAnimationBase> dictionary = new Dictionary<int, SkillAnimationBase>();
            this._mSkillControls.Add(skillVisualDef.SkillId, dictionary);
            this.CreateSkillAnimationBase(animMonitor, this, skillVisualDef, dictionary, 0);
            this.CreateSkillChild(animMonitor, this, skillVisualDef, dictionary);
          }
        }
      }
    }
  }

  public AnimationLayerMixerPlayable CombatMixer => this.mCombatMixer;

  private void CreateSkillChild(
    AnimatorMonitor animMonitor,
    SkillAnimationHandler handle,
    SkillVisualDefinition def,
    Dictionary<int, SkillAnimationBase> dic)
  {
    if (def.ChildSkillVisualDefinitions == null)
      return;
    int num1 = def.ChildSkillVisualDefinitions.Count;
    AllSkillSht allSkillSht = Singleton<ExcelDataLoader>.GetInstance().Get<AllSkillSht>(def.SkillId);
    if (allSkillSht != null && allSkillSht.ChildAnimationValue < num1)
      num1 = allSkillSht.ChildAnimationValue;
    for (int index = 0; index < num1; ++index)
    {
      int num2 = index + 1;
      SkillVisualDefinition visualDefinition = def.ChildSkillVisualDefinitions[num2];
      if (!((Object) visualDefinition == (Object) null))
      {
        if ((Object) visualDefinition == (Object) null)
          Debug.LogError((object) (def.SkillId.ToString() + "skillVisualDef == null"));
        else
          this.CreateSkillAnimationBase(animMonitor, handle, visualDefinition, dic, num2);
      }
    }
  }

  private void CreateSkillAnimationBase(
    AnimatorMonitor animMonitor,
    SkillAnimationHandler handle,
    SkillVisualDefinition skillVisualDef,
    Dictionary<int, SkillAnimationBase> dic1,
    int groupIndex)
  {
    SkillAnimationBase skillAnimationBase = new SkillAnimationBase(animMonitor, handle, skillVisualDef, groupIndex);
    dic1.Add(groupIndex, skillAnimationBase);
    (int key, int num) = skillAnimationBase.GetSkillIDAndPort();
    if (!this._mSkillPortControls.ContainsKey(key))
    {
      Dictionary<int, int> dictionary = new Dictionary<int, int>()
      {
        {
          groupIndex,
          num
        }
      };
      this._mSkillPortControls.Add(key, dictionary);
    }
    else if (!this._mSkillPortControls[key].ContainsKey(groupIndex))
      this._mSkillPortControls[key].Add(groupIndex, num);
    if (!this._mSkillWeightControls.ContainsKey(key))
    {
      Dictionary<int, float> dictionary = new Dictionary<int, float>()
      {
        {
          groupIndex,
          0.0f
        }
      };
      this._mSkillWeightControls.Add(key, dictionary);
    }
    else
    {
      if (this._mSkillWeightControls[key].ContainsKey(groupIndex))
        return;
      this._mSkillWeightControls[key].Add(groupIndex, 0.0f);
    }
  }

  private int GetPortBySkillID(int skillID, int groupIndex)
  {
    return this._mSkillPortControls.ContainsKey(skillID) && this._mSkillPortControls[skillID].ContainsKey(groupIndex) ? this._mSkillPortControls[skillID][groupIndex] : -1;
  }

  private float GetWeightBySkillID(int skillID, int groupIndex)
  {
    return this._mSkillWeightControls.ContainsKey(skillID) && this._mSkillWeightControls[skillID].ContainsKey(groupIndex) ? this._mSkillWeightControls[skillID][groupIndex] : -1f;
  }

  private void UpdateWeightBySkillID(int skillID, int groupIndex, float weight)
  {
    if (!this._mSkillWeightControls.ContainsKey(skillID) || !this._mSkillWeightControls[skillID].ContainsKey(groupIndex))
      return;
    this._mSkillWeightControls[skillID][groupIndex] = weight;
  }

  public void SetLayerMaskFromAvatarMask(
    int skillID,
    int groupIndex,
    SkillClipLogicNode skillClipLogicNode)
  {
    if ((Object) skillClipLogicNode.SkillMask != (Object) null)
    {
      int portBySkillId = this.GetPortBySkillID(skillID, groupIndex);
      if (portBySkillId == -1)
        return;
      this.mCombatMixer.SetLayerMaskFromAvatarMask((uint) portBySkillId, skillClipLogicNode.SkillMask);
    }
    else
    {
      int portBySkillId = this.GetPortBySkillID(skillID, groupIndex);
      if (portBySkillId == -1)
        return;
      this.mCombatMixer.SetLayerMaskFromAvatarMask((uint) portBySkillId, AnimStateController.EmptyMask);
    }
  }

  public void SetLayerMaskFromAvatarMask(int skillID, int groupIndex, AvatarMask mask)
  {
    if (!((Object) mask != (Object) null))
      return;
    int portBySkillId = this.GetPortBySkillID(skillID, groupIndex);
    if (portBySkillId == -1)
      return;
    this.mCombatMixer.SetLayerMaskFromAvatarMask((uint) portBySkillId, mask);
  }

  public void SetLayerAdditive(int skillID, int groupIndex, SkillClipLogicNode skillClipLogicNode)
  {
    int portBySkillId = this.GetPortBySkillID(skillID, groupIndex);
    if (portBySkillId == -1)
      return;
    this.mCombatMixer.SetLayerAdditive((uint) portBySkillId, skillClipLogicNode.IsAdditive);
  }

  public void SetLayerAdditive(int skillID, int groupIndex, bool isAdditive)
  {
    int portBySkillId = this.GetPortBySkillID(skillID, groupIndex);
    if (portBySkillId == -1)
      return;
    this.mCombatMixer.SetLayerAdditive((uint) portBySkillId, isAdditive);
  }

  public void SetInputWeight(int skillID, int groupIndex, SkillClipLogicNode skillClipLogicNode)
  {
    int portBySkillId = this.GetPortBySkillID(skillID, groupIndex);
    if (portBySkillId == -1)
      return;
    float clipWeight = skillClipLogicNode.ClipWeight;
    float weightBySkillId = this.GetWeightBySkillID(skillID, groupIndex);
    if (Mathf.Approximately(clipWeight, weightBySkillId))
      return;
    PlayableExtensions.SetInputWeight<AnimationLayerMixerPlayable>(this.mCombatMixer, portBySkillId, clipWeight);
    this.UpdateWeightBySkillID(skillID, groupIndex, clipWeight);
  }

  public void SetInputWeight(int skillID, int groupIndex, float weight)
  {
    int portBySkillId = this.GetPortBySkillID(skillID, groupIndex);
    if (portBySkillId == -1 || Mathf.Approximately(this.GetWeightBySkillID(skillID, groupIndex), weight))
      return;
    PlayableExtensions.SetInputWeight<AnimationLayerMixerPlayable>(this.mCombatMixer, portBySkillId, weight);
    this.UpdateWeightBySkillID(skillID, groupIndex, weight);
  }

  private void UpdateSkill(
    int skillId,
    int skillGroupIndex,
    SkillFrameData frameData,
    ref SkillClipLogicNode skillClipLogicNode)
  {
    Dictionary<int, SkillAnimationBase> dictionary1;
    if (this._mSkillControls.TryGetValue(skillId, out dictionary1))
    {
      foreach (KeyValuePair<int, SkillAnimationBase> keyValuePair in dictionary1)
      {
        if (keyValuePair.Key == skillGroupIndex)
          keyValuePair.Value.Update(frameData, ref skillClipLogicNode);
        else
          keyValuePair.Value.Stop();
      }
    }
    else
    {
      if (Application.isPlaying && !this._mAnimMonitor.HasSkill(skillId) || !this.backUpSkillVisualDefinitions.ContainsKey(skillId))
        return;
      Dictionary<int, SkillAnimationBase> dictionary2 = new Dictionary<int, SkillAnimationBase>();
      this._mSkillControls.Add(skillId, dictionary2);
      this.CreateSkillAnimationBase(this._mAnimMonitor, this, this.backUpSkillVisualDefinitions[skillId], dictionary2, 0);
      this.CreateSkillChild(this._mAnimMonitor, this, this.backUpSkillVisualDefinitions[skillId], dictionary2);
      foreach (KeyValuePair<int, SkillAnimationBase> keyValuePair in dictionary2)
      {
        keyValuePair.Value.Stop();
        if (keyValuePair.Key == skillGroupIndex)
          keyValuePair.Value.Update(frameData, ref skillClipLogicNode);
      }
    }
  }

  public void SetSkillLayerAdditive(int additive) => this._additiveState = additive;

  public void UpdateSkill()
  {
    if (this._skillClipLogicNode == null)
      this._skillClipLogicNode = new SkillClipLogicNode();
    this._skillClipLogicNode.Reset();
    foreach (KeyValuePair<int, AnimatorMonitor.SkillAnim> keyValuePair in this._mAnimMonitor.RunningSkillData)
    {
      this._skillClipLogicNode.Reset();
      int key = keyValuePair.Key;
      AnimatorMonitor.SkillAnim skillAnim = keyValuePair.Value;
      int groupIndex = skillAnim.GroupIndex;
      SkillIndex skillIndex = skillAnim.SkillIndex;
      this.UpdateSkill(key, groupIndex, skillAnim.FrameData, ref this._skillClipLogicNode);
      this.SetLayerMaskFromAvatarMask(key, groupIndex, this._skillClipLogicNode);
      this.SetInputWeight(key, groupIndex, this._skillClipLogicNode);
      this.SetLayerAdditive(key, groupIndex, this._skillClipLogicNode);
      if (this._additiveState == 3)
      {
        if (skillIndex == SkillIndex.Skill_A5)
          this.SetLayerAdditive(key, groupIndex, skillIndex != SkillIndex.Skill_A5);
        else
          this.SetLayerAdditive(key, groupIndex, skillIndex != SkillIndex.Skill_AC);
      }
      else if (this._additiveState != 0)
        this.SetLayerAdditive(key, groupIndex, this._additiveState == 1);
    }
    this._fadeOutIn = this._skillClipLogicNode.FadeInTime;
    foreach (SkillStopData skillStopData in this._mAnimMonitor.StopSkillData)
    {
      Dictionary<int, SkillAnimationBase> dictionary;
      if (this._mSkillControls.TryGetValue(skillStopData.SkillID, out dictionary))
      {
        foreach (KeyValuePair<int, SkillAnimationBase> keyValuePair in dictionary)
        {
          float fadeOutTime = skillStopData.FadeOutTime;
          if ((double) fadeOutTime <= 0.0)
            fadeOutTime = this._fadeOutIn * Time.deltaTime;
          keyValuePair.Value.Stop(fadeOutTime);
          if ((double) fadeOutTime > 0.0)
            this.fadeOutSkillAnimationBases.Add(keyValuePair.Value);
        }
      }
    }
    this._mAnimMonitor.ClearStopSkillData();
    for (int index = this.fadeOutSkillAnimationBases.Count - 1; index >= 0; --index)
    {
      SkillAnimationBase skillAnimationBase = this.fadeOutSkillAnimationBases[index];
      if (skillAnimationBase.IsFadeOutEnd())
      {
        skillAnimationBase.Reset();
        this.fadeOutSkillAnimationBases.RemoveAt(index);
      }
      else
        skillAnimationBase.FadeOut();
    }
  }

  public void Shutdown()
  {
    if (this._mSkillControls != null)
    {
      foreach (KeyValuePair<int, Dictionary<int, SkillAnimationBase>> mSkillControl in this._mSkillControls)
      {
        if (mSkillControl.Value != null)
        {
          foreach (KeyValuePair<int, SkillAnimationBase> keyValuePair in mSkillControl.Value)
            keyValuePair.Value?.Shutdown();
          mSkillControl.Value.Clear();
        }
      }
      this._mSkillControls.Clear();
    }
    if (this._mSkillPortControls != null)
    {
      foreach (KeyValuePair<int, Dictionary<int, int>> skillPortControl in this._mSkillPortControls)
        skillPortControl.Value?.Clear();
      this._mSkillPortControls.Clear();
    }
    if (this._mSkillWeightControls != null)
    {
      foreach (KeyValuePair<int, Dictionary<int, float>> skillWeightControl in this._mSkillWeightControls)
        skillWeightControl.Value?.Clear();
      this._mSkillWeightControls.Clear();
    }
    this.backUpSkillVisualDefinitions?.Clear();
    this.fadeOutSkillAnimationBases?.Clear();
    if (PlayableExtensions.IsValid<AnimationLayerMixerPlayable>(this.mCombatMixer))
      PlayableExtensions.Destroy<AnimationLayerMixerPlayable>(this.mCombatMixer);
    if (PlayableExtensions.IsValid<AnimationLayerMixerPlayable>(this.mSkillMixer))
      PlayableExtensions.Destroy<AnimationLayerMixerPlayable>(this.mSkillMixer);
    this._skillClipLogicNode = (SkillClipLogicNode) null;
    this.mCombatMixer = new AnimationLayerMixerPlayable();
    this.mSkillMixer = new AnimationLayerMixerPlayable();
    this._additiveState = 0;
    this._fadeOutIn = 0.0f;
    this.curSkillGroupIndex = 0;
    this.curSkillId = 0;
  }
}

// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SkillAnimationBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Character;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TPS.RunTime.Skill;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

#nullable disable
namespace TPS.RunTime;

public class SkillAnimationBase
{
  private readonly int _groupIndex;
  private readonly SkillAnimationHandler _handler;
  private readonly AnimatorMonitor _mMonitor;
  private readonly int _port = -1;
  private readonly int _skillId;
  private readonly int _totalFrame;
  private float _curWeight;
  private float _fadeOutDuration;
  private float _fadeOutTime;
  private bool _inFrameUpdate;
  private bool _isFadeOut;
  private SkillClipControl[] _mClipControls;
  private float _mixerSwitchVelocity;
  private float _mixerWeight;
  private int _mPlayCount;
  private Dictionary<int, EffectComponent[]> _mVFXDict;
  private Dictionary<int, IKSettingBase> _mVfxIKDict;
  private VfxPreviewClip[] _mVfxPreviewDict;
  private bool _skillRestarting;
  private int lastProcessedStartFrame = -1;
  private int lastProcessedEndFrame = -1;

  public SkillAnimationBase(
    AnimatorMonitor animMonitor,
    SkillAnimationHandler handle,
    SkillVisualDefinition skillVisualDefs,
    int groupIndex)
  {
    if ((UnityEngine.Object) skillVisualDefs == (UnityEngine.Object) null)
    {
      LogManager.LogError("@策划 skillVisualDefs == null!!  animMonitorName" + animMonitor.name);
    }
    else
    {
      this._skillId = skillVisualDefs.SkillId;
      this._groupIndex = groupIndex;
      this._totalFrame = (int) skillVisualDefs.TotalFrames;
      this._mMonitor = animMonitor;
      this._handler = handle;
      this._curWeight = 0.0f;
      this.InitSkillVfx(animMonitor, skillVisualDefs);
      this.InitPreviewVfx(animMonitor, skillVisualDefs);
      this.InitIKVfx(animMonitor, skillVisualDefs);
      if (skillVisualDefs.AnimDefSet != null)
      {
        this._mClipControls = new SkillClipControl[skillVisualDefs.AnimDefSet.Length];
        AnimationMixerPlayable animationMixerPlayable = AnimationMixerPlayable.Create(PlayableExtensions.GetGraph<AnimationLayerMixerPlayable>(this._handler.CombatMixer), 0, true);
        this._port = PlayableExtensions.AddInput<AnimationLayerMixerPlayable, AnimationMixerPlayable>(this._handler.CombatMixer, animationMixerPlayable, 0);
        for (int index = 0; index < skillVisualDefs.AnimDefSet.Length; ++index)
        {
          SkillAnimationDefinition animDef = skillVisualDefs.AnimDefSet[index];
          if (animDef != null)
          {
            SkillClipControl skillClipControl = new SkillClipControl(skillVisualDefs.SkillId, animDef, animationMixerPlayable, animMonitor);
            this._mClipControls[index] = skillClipControl;
          }
        }
      }
      else
      {
        LogManager.LogError($"skillVisualDefs.AnimDefSet == null! {animMonitor.name}{skillVisualDefs.SkillId.ToString()}");
        this._mClipControls = new SkillClipControl[0];
      }
    }
  }

  public (int, int) GetSkillIDAndPort() => (this._skillId, this._port);

  private void InitSkillVfx(AnimatorMonitor animMonitor, SkillVisualDefinition skillVisualDefs)
  {
    if (skillVisualDefs.SkillVfxDef != null && skillVisualDefs.SkillVfxDef.VfxDict != null)
      this._mVFXDict = skillVisualDefs.SkillVfxDef.VfxDict;
    if (this._mVFXDict != null)
    {
      foreach (KeyValuePair<int, EffectComponent[]> keyValuePair in this._mVFXDict)
      {
        if (keyValuePair.Value != null)
        {
          foreach (EffectComponent effectComponent in keyValuePair.Value)
          {
            if (effectComponent == null)
            {
              LogManager.LogError($"@策划 SkillAnimationBase id:{this._skillId} 存在空effectComponent");
            }
            else
            {
              effectComponent.SkillID = skillVisualDefs.SkillId;
              effectComponent.Enter(animMonitor.gameObject);
            }
          }
        }
      }
    }
    if ((UnityEngine.Object) this._mMonitor == (UnityEngine.Object) null || this._mMonitor.BeUnit == null)
      return;
    Opsive.Shared.Events.EventHandler.RegisterEvent<SkillUnitBase>((object) animMonitor.BeUnit, "OnSkillComplete", new Action<SkillUnitBase>(this.Complete));
  }

  public void Shutdown()
  {
    this._mClipControls = (SkillClipControl[]) null;
    if ((UnityEngine.Object) this._mMonitor == (UnityEngine.Object) null || this._mMonitor.BeUnit == null)
      return;
    Opsive.Shared.Events.EventHandler.UnregisterEvent<SkillUnitBase>((object) this._mMonitor.BeUnit, "OnSkillComplete", new Action<SkillUnitBase>(this.Complete));
    if (this._mVFXDict == null)
      return;
    foreach (KeyValuePair<int, EffectComponent[]> keyValuePair in this._mVFXDict)
    {
      if (keyValuePair.Value != null)
      {
        foreach (EffectComponent effectComponent in keyValuePair.Value)
        {
          if (effectComponent == null)
            LogManager.LogError($"@策划 SkillAnimationBase id:{this._skillId} 存在空effectComponent");
          else
            effectComponent.Exit(this._mMonitor.gameObject);
        }
      }
    }
  }

  public void Complete(SkillUnitBase skillUnitBase)
  {
    if (this._mVFXDict == null)
      return;
    foreach (KeyValuePair<int, EffectComponent[]> keyValuePair in this._mVFXDict)
    {
      if (keyValuePair.Value != null)
      {
        foreach (EffectComponent effectComponent in keyValuePair.Value)
        {
          if (effectComponent == null)
            LogManager.LogError($"@策划 SkillAnimationBase id:{this._skillId} 存在空effectComponent");
          else if (effectComponent.SkillID == skillUnitBase.ExcelID && !((UnityEngine.Object) this._mMonitor == (UnityEngine.Object) null) && !((UnityEngine.Object) this._mMonitor.gameObject == (UnityEngine.Object) null))
            effectComponent.OnSkillEnd(this._mMonitor.gameObject, skillUnitBase);
        }
      }
    }
  }

  private void InitPreviewVfx(AnimatorMonitor animMonitor, SkillVisualDefinition skillVisualDefs)
  {
    if (skillVisualDefs.SkillVfxDef != null && skillVisualDefs.SkillVfxDef.VfxPreviewArray != null)
      this._mVfxPreviewDict = skillVisualDefs.SkillVfxDef.VfxPreviewArray;
    if (this._mVfxPreviewDict == null)
      return;
    foreach (VfxPreviewClip vfxPreviewClip in this._mVfxPreviewDict)
      vfxPreviewClip.Init(animMonitor.gameObject);
  }

  private void InitIKVfx(AnimatorMonitor animMonitor, SkillVisualDefinition skillVisualDefs)
  {
    if (skillVisualDefs.SkillVfxDef == null)
      return;
    Dictionary<int, IKSettingBase> vfxIkDict = skillVisualDefs.SkillVfxDef.VfxIKDict;
    // ISSUE: explicit non-virtual call
    if ((vfxIkDict != null ? ((vfxIkDict.Count) > 0 ? 1 : 0) : 0) == 0)
      return;
    this._mVfxIKDict = skillVisualDefs.SkillVfxDef.VfxIKDict;
    animMonitor.VfxIKValid = true;
  }

  public void Update(SkillFrameData frameData, ref SkillClipLogicNode clipNode)
  {
    this.Update((double) frameData.fFrame < (double) frameData.fLastFrame, frameData.fLastFrame);
    this.UpdateSkill(frameData, ref clipNode);
  }

  public void Update(bool restarting, float fLastFrame)
  {
    this._skillRestarting = restarting;
    if ((double) fLastFrame < 0.0)
    {
      this._mPlayCount = this._skillRestarting ? this._mPlayCount + 1 : 0;
      this._mPlayCount = UnityEngine.Random.Range(int.MinValue, int.MaxValue);
    }
    if (this._port == -1)
      return;
    this.SetInputWeight(1f);
  }

  protected virtual void UpdateSkill(SkillFrameData frameData, ref SkillClipLogicNode clipNode)
  {
    clipNode.ClipWeight = 0.0f;
    int iFrame = frameData.iFrame;
    float fFrame = frameData.fFrame;
    int iLastFrame = frameData.iLastFrame;
    float fSpeed = frameData.fSpeed;
    SkillClipControl[] mClipControls = this._mClipControls;
    int length = mClipControls.Length;
    float num1 = length > 0 ? (float) mClipControls[0].ClipBlendIn : 0.0f;
    float num2 = length > 0 ? (float) mClipControls[length - 1].ClipBlendOut : 0.0f;
    bool flag1 = (double) iFrame <= (double) num1;
    bool flag2 = (double) iFrame >= (double) this._totalFrame - (double) num2;
    bool setParentWeight = flag1 | flag2;
    for (int index = 0; index < length; ++index)
      mClipControls[index].UpdateClip(fFrame, this._mPlayCount, setParentWeight, ref clipNode);
    if (this._skillRestarting & flag1)
      clipNode.ClipWeight = 1f;
    this.UpdateVfxikType(this._mMonitor, iLastFrame, iFrame);
    this.UpdateVFXByFrame(this._mMonitor, iLastFrame, iFrame, fSpeed);
    this.UpdateIKByFrame(this._mMonitor, iLastFrame, iFrame);
  }

  public void FadeOut()
  {
    if (this._port == -1)
      return;
    if ((double) this._fadeOutTime >= 0.0)
    {
      this._mixerWeight *= this._fadeOutTime / this._fadeOutDuration;
      if ((double) this._mixerWeight <= 0.0)
      {
        this._mixerWeight = 0.0f;
        this._isFadeOut = false;
      }
      this._fadeOutTime -= Time.deltaTime;
      this.SetInputWeight(this._mixerWeight);
    }
    else
      this.SetInputWeight(0.0f);
  }

  public bool IsFadeOutEnd()
  {
    return !this._isFadeOut || (double) this._fadeOutTime <= 0.0 || (double) this._curWeight <= 0.0;
  }

  public void Reset() => this.SetInputWeight(0.0f);

  [MethodImpl((MethodImplOptions) 256 /*0x0100*/)]
  public void SetInputWeight(float weight)
  {
    if ((double) this._curWeight == (double) weight)
      return;
    this._curWeight = weight;
    this._handler.SetInputWeight(this._skillId, this._groupIndex, this._curWeight);
  }

  public void Stop(float fadeOutTime = 0.0f)
  {
    if (this._port != -1)
    {
      if ((double) fadeOutTime <= 0.0)
      {
        this._mixerWeight = 0.0f;
        this.SetInputWeight(this._mixerWeight);
        if (this._mClipControls != null)
        {
          for (int index = 0; index < this._mClipControls.Length; ++index)
            this._mClipControls[index].SetWeight(0.0f);
        }
      }
      else
      {
        if (this._isFadeOut)
          return;
        this._isFadeOut = true;
        this._fadeOutDuration = fadeOutTime;
        this._fadeOutTime = fadeOutTime;
        this._mixerWeight = 1f;
      }
    }
    if (this._port != -1)
      this._handler.CombatMixer.SetLayerMaskFromAvatarMask((uint) this._port, AnimStateController.EmptyMask);
    if (this._port == -1)
      return;
    this._handler.CombatMixer.SetLayerAdditive((uint) this._port, false);
  }

  private void UpdateVfxikType(AnimatorMonitor monitor, int lastFrame, int iFrame)
  {
    for (int key = lastFrame >= 0 ? lastFrame + 1 : 0; key <= iFrame; ++key)
    {
      IKSettingBase ikSettingBase;
      if (this._mVfxIKDict != null && this._mVfxIKDict.TryGetValue(key, out ikSettingBase))
        monitor.vfxIKData = ikSettingBase;
    }
  }

  protected void UpdateVFXByFrame(AnimatorMonitor monitor, int lastFrame, int iFrame, float speed = 1f)
  {
    if ((UnityEngine.Object) monitor.gameObject == (UnityEngine.Object) null || lastFrame >= 0 && lastFrame >= iFrame)
      return;
    int num = lastFrame >= 0 ? lastFrame + 1 : 0;
    if (num == this.lastProcessedStartFrame && iFrame == this.lastProcessedEndFrame)
      return;
    this.lastProcessedStartFrame = num;
    this.lastProcessedEndFrame = iFrame;
    for (int key = num; key <= iFrame; ++key)
    {
      EffectComponent[] effectComponentArray;
      if (this._mVFXDict.TryGetValue(key, out effectComponentArray) && effectComponentArray != null)
      {
        for (int index = 0; index < effectComponentArray.Length; ++index)
        {
          EffectComponent effectComponent = effectComponentArray[index];
          if (effectComponent == null)
            LogManager.LogError($"技能{this._skillId} 在第{key}帧VFX数据丢失");
          else if (effectComponent.CanStart(monitor.gameObject))
            effectComponent.TakeEffect(monitor.gameObject, speed);
        }
      }
    }
  }

  protected void UpdateVFXPreviewByFrame(int lastFrame)
  {
    if (this._mVfxPreviewDict == null)
      return;
    int curFrame = lastFrame >= 0 ? lastFrame + 1 : 0;
    foreach (VfxPreviewClip vfxPreviewClip in this._mVfxPreviewDict)
      vfxPreviewClip.Update(curFrame);
  }

  protected void UpdateIKByFrame(AnimatorMonitor monitor, int lastFrame, int iFrame)
  {
    if (this._mVfxIKDict == null)
    {
      if (monitor.BeUnit is CharacterUnit)
      {
        monitor.IKTarget = AnimatorMonitor.IKTargetType.Crosshair;
        monitor.IKLayerMask = (LayerMask) 0;
      }
      else
        monitor.inSkillLogicIkTrack = false;
    }
    else
    {
      this._inFrameUpdate = false;
      int num = lastFrame >= 0 ? lastFrame + 1 : 0;
      if (num - iFrame == 1)
      {
        IKSettingBase ikSettingBase;
        if (this._mVfxIKDict.TryGetValue(iFrame, out ikSettingBase) && ikSettingBase != null)
          ikSettingBase.Update(monitor);
      }
      else
      {
        for (int key = num; key <= iFrame; ++key)
        {
          IKSettingBase ikSettingBase;
          if (this._mVfxIKDict.TryGetValue(key, out ikSettingBase))
          {
            this._inFrameUpdate = true;
            ikSettingBase?.Update(monitor);
          }
        }
      }
      if (!this._inFrameUpdate && num <= iFrame)
        monitor.inSkillLogicIkTrack = false;
      this._inFrameUpdate = false;
    }
  }
}

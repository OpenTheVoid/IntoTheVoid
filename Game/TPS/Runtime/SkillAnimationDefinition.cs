// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SkillAnimationDefinition
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

[Serializable]
public class SkillAnimationDefinition
{
  [SerializeField]
  private int blendIn;
  [SerializeField]
  private int blendOut;
  [SerializeField]
  private int startFrame;
  [SerializeField]
  private int totalFrame;
  [SerializeField]
  private SkillAnimationDefinition.ClipSelectionMethod selectionMehod;
  [SerializeField]
  private AnimPlayableData[] data;
  [SerializeField]
  private SkillBlendAnimPlayableData[] blendData;
  [SerializeField]
  private AnimPlayableData[] moveStateData;
  [SerializeField]
  private AnimPlayableData[] focusStateData;
  [SerializeField]
  private SwitchAnimPlayableData[] switchAnimStateData;
  [SerializeField]
  private SkillSwitchAnimPlayableData[] skillSwitchAnimStateData;
  [SerializeField]
  private FocusSkillBlendAnimPlayableData focusSwitchAnimStateData;
  [SerializeField]
  private bool loop;
  [SerializeField]
  private float loopSpeed = 1f;
  [SerializeField]
  private float blendTimer;

  public void Clear()
  {
    AnimPlayableData[] data = this.data;
    if (data != null && data.Length == 0)
      this.data = (AnimPlayableData[]) null;
    SkillBlendAnimPlayableData[] blendData = this.blendData;
    if (blendData != null && blendData.Length == 0)
      this.blendData = (SkillBlendAnimPlayableData[]) null;
    AnimPlayableData[] moveStateData = this.moveStateData;
    if (moveStateData != null && moveStateData.Length == 0)
      this.moveStateData = (AnimPlayableData[]) null;
    AnimPlayableData[] focusStateData = this.focusStateData;
    if (focusStateData != null && focusStateData.Length == 0)
      this.focusStateData = (AnimPlayableData[]) null;
    SwitchAnimPlayableData[] switchAnimStateData1 = this.switchAnimStateData;
    if (switchAnimStateData1 != null && switchAnimStateData1.Length == 0)
      this.switchAnimStateData = (SwitchAnimPlayableData[]) null;
    SkillSwitchAnimPlayableData[] switchAnimStateData2 = this.skillSwitchAnimStateData;
    if (switchAnimStateData2 == null || switchAnimStateData2.Length != 0)
      return;
    this.skillSwitchAnimStateData = (SkillSwitchAnimPlayableData[]) null;
  }

  public int BlendIn
  {
    get => this.blendIn;
    set => this.blendIn = value;
  }

  public int BlendOut
  {
    get => this.blendOut;
    set => this.blendOut = value;
  }

  public int StartFrame
  {
    get => this.startFrame;
    set => this.startFrame = value;
  }

  public int TotalFrame
  {
    get => this.totalFrame;
    set => this.totalFrame = value;
  }

  public int EndFrame => this.startFrame + this.totalFrame;

  public SkillAnimationDefinition.ClipSelectionMethod SelectionMehod
  {
    get => this.selectionMehod;
    set => this.selectionMehod = value;
  }

  public AnimPlayableData[] Data => this.data;

  public SkillBlendAnimPlayableData[] BlendData => this.blendData;

  public AnimPlayableData[] MoveStateData => this.moveStateData;

  public AnimPlayableData[] FocusStateData => this.focusStateData;

  public SwitchAnimPlayableData[] SwitchAnimStateData => this.switchAnimStateData;

  public SkillSwitchAnimPlayableData[] SkillSwitchAnimStateData => this.skillSwitchAnimStateData;

  public FocusSkillBlendAnimPlayableData FocusSwitchAnimStateData => this.focusSwitchAnimStateData;

  public bool Loop
  {
    get => this.loop;
    set => this.loop = value;
  }

  public float LoopSpeed
  {
    get => this.loopSpeed;
    set => this.loopSpeed = value;
  }

  public float BlendTimer
  {
    get => this.blendTimer;
    set => this.blendTimer = value;
  }

  private void SaveSwitchAnimStateData()
  {
    SwitchAnimPlayableData[] switchAnimStateData = this.switchAnimStateData;
    LinqExtensions.Sort<SwitchAnimPlayableData>((IList<SwitchAnimPlayableData>) switchAnimStateData, (Comparison<SwitchAnimPlayableData>) ((a, b) => a.StateCondition < b.StateCondition ? 1 : -1));
    this.switchAnimStateData = switchAnimStateData;
  }

  public bool HasClip(string clipName)
  {
    switch (this.SelectionMehod)
    {
      case SkillAnimationDefinition.ClipSelectionMethod.RealTime8Dir:
        if (this.BlendData != null && ((IEnumerable<SkillBlendAnimPlayableData>) this.BlendData).Where<SkillBlendAnimPlayableData>((Func<SkillBlendAnimPlayableData, bool>) (data => data != null)).Any<SkillBlendAnimPlayableData>((Func<SkillBlendAnimPlayableData, bool>) (data => clipName == data.clipName)))
          return true;
        break;
      case SkillAnimationDefinition.ClipSelectionMethod.MoveState:
        if (this.MoveStateData != null && ((IEnumerable<AnimPlayableData>) this.MoveStateData).Where<AnimPlayableData>((Func<AnimPlayableData, bool>) (data => data != null)).Any<AnimPlayableData>((Func<AnimPlayableData, bool>) (data => clipName == data.clipName)))
          return true;
        break;
      case SkillAnimationDefinition.ClipSelectionMethod.FocusState:
        if (this.FocusStateData != null && ((IEnumerable<AnimPlayableData>) this.FocusStateData).Where<AnimPlayableData>((Func<AnimPlayableData, bool>) (data => data != null)).Any<AnimPlayableData>((Func<AnimPlayableData, bool>) (data => clipName == data.clipName)))
          return true;
        break;
      case SkillAnimationDefinition.ClipSelectionMethod.SwitchState:
        if (this.SwitchAnimStateData != null && ((IEnumerable<SwitchAnimPlayableData>) this.SwitchAnimStateData).Where<SwitchAnimPlayableData>((Func<SwitchAnimPlayableData, bool>) (data => data != null)).Any<SwitchAnimPlayableData>((Func<SwitchAnimPlayableData, bool>) (data => clipName == data.clipName)))
          return true;
        break;
      case SkillAnimationDefinition.ClipSelectionMethod.RawSwitchState:
        if (this.BlendData != null && ((IEnumerable<SkillBlendAnimPlayableData>) this.BlendData).Where<SkillBlendAnimPlayableData>((Func<SkillBlendAnimPlayableData, bool>) (data => data != null)).Any<SkillBlendAnimPlayableData>((Func<SkillBlendAnimPlayableData, bool>) (data => clipName == data.clipName)))
          return true;
        break;
      case SkillAnimationDefinition.ClipSelectionMethod.SkillSwitchState:
        if (this.SkillSwitchAnimStateData != null && ((IEnumerable<SkillSwitchAnimPlayableData>) this.SkillSwitchAnimStateData).Where<SkillSwitchAnimPlayableData>((Func<SkillSwitchAnimPlayableData, bool>) (data => data != null)).Any<SkillSwitchAnimPlayableData>((Func<SkillSwitchAnimPlayableData, bool>) (data => clipName == data.clipName)))
          return true;
        break;
      case SkillAnimationDefinition.ClipSelectionMethod.FocusSwitchState:
        if (this.FocusSwitchAnimStateData != null && (this.FocusSwitchAnimStateData.Normal != null && ((IEnumerable<SkillBlendAnimPlayableData>) this.FocusSwitchAnimStateData.Normal).Where<SkillBlendAnimPlayableData>((Func<SkillBlendAnimPlayableData, bool>) (data => data != null)).Any<SkillBlendAnimPlayableData>((Func<SkillBlendAnimPlayableData, bool>) (data => clipName == data.clipName)) || this.FocusSwitchAnimStateData.Focus != null && ((IEnumerable<SkillBlendAnimPlayableData>) this.FocusSwitchAnimStateData.Focus).Where<SkillBlendAnimPlayableData>((Func<SkillBlendAnimPlayableData, bool>) (data => data != null)).Any<SkillBlendAnimPlayableData>((Func<SkillBlendAnimPlayableData, bool>) (data => clipName == data.clipName))))
          return true;
        break;
      default:
        if (this.Data != null && ((IEnumerable<AnimPlayableData>) this.Data).Where<AnimPlayableData>((Func<AnimPlayableData, bool>) (data => data != null)).Any<AnimPlayableData>((Func<AnimPlayableData, bool>) (data => clipName == data.clipName)))
          return true;
        break;
    }
    return false;
  }

  public string GetClipInfo()
  {
    string clipInfo = string.Empty;
    switch (this.SelectionMehod)
    {
      case SkillAnimationDefinition.ClipSelectionMethod.RealTime8Dir:
        if (this.BlendData != null)
        {
          foreach (SkillBlendAnimPlayableData animPlayableData in this.BlendData)
          {
            if (animPlayableData != null)
              clipInfo = clipInfo + (animPlayableData.clipName == null ? "<color=red>No Clip</color>" : animPlayableData.clipName) + ((UnityEngine.Object) animPlayableData.mask == (UnityEngine.Object) null ? " No Mask" : " " + animPlayableData.mask.name);
          }
          break;
        }
        break;
      case SkillAnimationDefinition.ClipSelectionMethod.MoveState:
        if (this.MoveStateData != null)
        {
          foreach (AnimPlayableData animPlayableData in this.MoveStateData)
          {
            if (animPlayableData != null)
              clipInfo = clipInfo + (animPlayableData.clipName == null ? "<color=red>No Clip</color>" : animPlayableData.clipName) + ((UnityEngine.Object) animPlayableData.mask == (UnityEngine.Object) null ? " No Mask" : " " + animPlayableData.mask.name);
          }
          break;
        }
        break;
      case SkillAnimationDefinition.ClipSelectionMethod.FocusState:
        if (this.FocusStateData != null)
        {
          foreach (AnimPlayableData animPlayableData in this.FocusStateData)
          {
            if (animPlayableData != null)
              clipInfo = clipInfo + (animPlayableData.clipName == null ? "<color=red>No Clip</color>" : animPlayableData.clipName) + ((UnityEngine.Object) animPlayableData.mask == (UnityEngine.Object) null ? " No Mask" : " " + animPlayableData.mask.name);
          }
          break;
        }
        break;
      case SkillAnimationDefinition.ClipSelectionMethod.SwitchState:
        if (this.SwitchAnimStateData != null)
        {
          foreach (SwitchAnimPlayableData animPlayableData in this.SwitchAnimStateData)
          {
            if (animPlayableData != null)
              clipInfo = clipInfo + (animPlayableData.clipName == null ? "<color=red>No Clip</color>" : animPlayableData.clipName) + ((UnityEngine.Object) animPlayableData.mask == (UnityEngine.Object) null ? " No Mask" : " " + animPlayableData.mask.name);
          }
          break;
        }
        break;
      case SkillAnimationDefinition.ClipSelectionMethod.RawSwitchState:
        if (this.BlendData != null)
        {
          foreach (SkillBlendAnimPlayableData animPlayableData in this.BlendData)
          {
            if (animPlayableData != null)
              clipInfo = clipInfo + (animPlayableData.clipName == null ? "<color=red>No Clip</color>" : animPlayableData.clipName) + ((UnityEngine.Object) animPlayableData.mask == (UnityEngine.Object) null ? " No Mask" : " " + animPlayableData.mask.name);
          }
          break;
        }
        break;
      case SkillAnimationDefinition.ClipSelectionMethod.SkillSwitchState:
        if (this.SkillSwitchAnimStateData != null)
        {
          foreach (SkillSwitchAnimPlayableData animPlayableData in this.SkillSwitchAnimStateData)
          {
            if (animPlayableData != null)
              clipInfo = clipInfo + (animPlayableData.clipName == null ? "<color=red>No Clip</color>" : animPlayableData.clipName) + ((UnityEngine.Object) animPlayableData.mask == (UnityEngine.Object) null ? " No Mask" : " " + animPlayableData.mask.name);
          }
          break;
        }
        break;
      case SkillAnimationDefinition.ClipSelectionMethod.FocusSwitchState:
        if (this.FocusSwitchAnimStateData != null)
        {
          if (this.FocusSwitchAnimStateData.Normal != null)
          {
            foreach (SkillBlendAnimPlayableData animPlayableData in this.FocusSwitchAnimStateData.Normal)
            {
              if (animPlayableData != null)
                clipInfo = clipInfo + (animPlayableData.clipName == null ? "<color=red>No Clip</color>" : animPlayableData.clipName) + ((UnityEngine.Object) animPlayableData.mask == (UnityEngine.Object) null ? " No Mask" : " " + animPlayableData.mask.name);
            }
          }
          if (this.FocusSwitchAnimStateData.Focus != null)
          {
            foreach (SkillBlendAnimPlayableData focu in this.FocusSwitchAnimStateData.Focus)
            {
              if (focu != null)
                clipInfo = clipInfo + (focu.clipName == null ? "<color=red>No Clip</color>" : focu.clipName) + ((UnityEngine.Object) focu.mask == (UnityEngine.Object) null ? " No Mask" : " " + focu.mask.name);
            }
            break;
          }
          break;
        }
        break;
      default:
        if (this.Data != null)
        {
          foreach (AnimPlayableData animPlayableData in this.Data)
          {
            if (animPlayableData != null)
              clipInfo = clipInfo + (animPlayableData.clipName == null ? "<color=red>No Clip</color>" : animPlayableData.clipName) + ((UnityEngine.Object) animPlayableData.mask == (UnityEngine.Object) null ? " No Mask" : " " + animPlayableData.mask.name);
          }
          break;
        }
        break;
    }
    return clipInfo;
  }

  public enum ClipSelectionMethod
  {
    Sequential,
    Random,
    Input8Dir,
    RealTime8Dir,
    CharacterRealTime8Dir,
    MoveState,
    FocusState,
    SwitchState,
    RawSwitchState,
    SkillSwitchState,
    FocusSwitchState,
    CreatorRealTime8Dir,
  }
}

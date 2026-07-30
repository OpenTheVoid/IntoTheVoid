// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SkillVisualDefinition
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.OdinInspector;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class SkillVisualDefinition : SerializedScriptableObject
{
  [SerializeField]
  private int skillId;
  [SerializeField]
  private ushort totalFrames;
  [SerializeField]
  private ushort logicEndFrame;
  [SerializeField]
  private ushort restartFrame;
  [SerializeField]
  private SkillFxDefinition skillFx;
  [SerializeField]
  private SkillMotionDefinition[] skillMotion;
  [SerializeField]
  private SkillControlDefinition skillControl;
  [SerializeField]
  private SkillAnimationDefinition[] animDefSet;
  [SerializeField]
  private Dictionary<int, float[]> blendWeights;
  [SerializeField]
  private Dictionary<int, SkillVisualDefinition> childSkillVisualDefinitions;

  public Dictionary<int, SkillVisualDefinition> ChildSkillVisualDefinitions
  {
    get => this.childSkillVisualDefinitions;
    set => this.childSkillVisualDefinitions = value;
  }

  public Dictionary<int, float[]> BlendWeights
  {
    get => this.blendWeights;
    set => this.blendWeights = value;
  }

  public SkillAnimationDefinition[] AnimDefSet
  {
    get => this.animDefSet;
    set => this.animDefSet = value;
  }

  public SkillFxDefinition SkillVfxDef
  {
    get => this.skillFx;
    set => this.skillFx = value;
  }

  public SkillMotionDefinition[] SkillMotionDef => this.skillMotion;

  public SkillControlDefinition SkillControlDef
  {
    get => this.skillControl;
    set => this.skillControl = value;
  }

  public ushort TotalFrames
  {
    get => this.totalFrames;
    set => this.totalFrames = value;
  }

  public ushort LogicEndFrame
  {
    get => this.logicEndFrame;
    set => this.logicEndFrame = value;
  }

  public ushort RestartFrame
  {
    get => this.restartFrame;
    set => this.restartFrame = value;
  }

  public int SkillId
  {
    get => this.skillId;
    set => this.skillId = value;
  }

  public FrameMotionData GetFrameMotionData(int targetFrame)
  {
    if (this.skillMotion == null)
      return (FrameMotionData) null;
    for (int index = 0; index < this.skillMotion.Length; ++index)
    {
      SkillMotionDefinition motionDefinition = this.skillMotion[index];
      if (motionDefinition != null && targetFrame >= motionDefinition.StarFrame && targetFrame <= motionDefinition.EndFrame)
        return motionDefinition.GetFrameMotionData(targetFrame);
    }
    return (FrameMotionData) null;
  }

  public void InitSkillMotion(int motionWindowLength)
  {
    this.skillMotion = new SkillMotionDefinition[motionWindowLength];
  }

  public void SaveSkillMotionDef(int index, SkillMotionDefinition skillMotionDef)
  {
    this.skillMotion[index] = skillMotionDef;
  }

  public bool HasChild(int index)
  {
    return this.childSkillVisualDefinitions != null && this.childSkillVisualDefinitions.ContainsKey(index);
  }

  public SkillVisualDefinition GetChild(int index)
  {
    if (this.childSkillVisualDefinitions == null)
      return (SkillVisualDefinition) null;
    return !this.childSkillVisualDefinitions.ContainsKey(index) ? (SkillVisualDefinition) null : this.childSkillVisualDefinitions[index];
  }

  public string[] GetAnimClipPaths()
  {
    List<string> stringList = new List<string>();
    for (int index1 = 0; index1 < this.animDefSet.Length; ++index1)
    {
      SkillAnimationDefinition animDef = this.animDefSet[index1];
      if (animDef.SelectionMehod == SkillAnimationDefinition.ClipSelectionMethod.RealTime8Dir)
      {
        for (int index2 = 0; index2 < animDef.BlendData.Length; ++index2)
          stringList.Add(animDef.BlendData[index2].clipName);
      }
      else if (animDef.SelectionMehod == SkillAnimationDefinition.ClipSelectionMethod.MoveState)
      {
        for (int index3 = 0; index3 < animDef.MoveStateData.Length; ++index3)
          stringList.Add(animDef.MoveStateData[index3].clipName);
      }
      else if (animDef.SelectionMehod == SkillAnimationDefinition.ClipSelectionMethod.FocusState)
      {
        for (int index4 = 0; index4 < animDef.FocusStateData.Length; ++index4)
          stringList.Add(animDef.FocusStateData[index4].clipName);
      }
      else if (animDef.SelectionMehod == SkillAnimationDefinition.ClipSelectionMethod.SwitchState)
      {
        for (int index5 = 0; index5 < animDef.SwitchAnimStateData.Length; ++index5)
          stringList.Add(animDef.SwitchAnimStateData[index5].clipName);
      }
      else if (animDef.SelectionMehod == SkillAnimationDefinition.ClipSelectionMethod.RawSwitchState)
      {
        for (int index6 = 0; index6 < animDef.BlendData.Length; ++index6)
          stringList.Add(animDef.BlendData[index6].clipName);
      }
      else if (animDef.SelectionMehod == SkillAnimationDefinition.ClipSelectionMethod.SkillSwitchState)
      {
        for (int index7 = 0; index7 < animDef.SkillSwitchAnimStateData.Length; ++index7)
          stringList.Add(animDef.SkillSwitchAnimStateData[index7].clipName);
      }
      else
      {
        for (int index8 = 0; index8 < animDef.Data.Length; ++index8)
          stringList.Add(animDef.Data[index8].clipName);
      }
    }
    return stringList.ToArray();
  }

  public void AddAndSetChild(int index, SkillVisualDefinition child)
  {
    if (this.childSkillVisualDefinitions == null)
      this.childSkillVisualDefinitions = new Dictionary<int, SkillVisualDefinition>();
    this.childSkillVisualDefinitions[index] = child;
  }
}

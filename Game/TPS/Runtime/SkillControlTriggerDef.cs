// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SkillControlTriggerDef
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPS.RunTime.Skill;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public struct SkillControlTriggerDef
{
  [HideInInspector]
  public SkillControlTriggerType triggerType;
  public int intervalFrames;
  private static Dictionary<SkillControlTriggerType, SkillFrameSnapshot.InputStatus> TypeDic = new Dictionary<SkillControlTriggerType, SkillFrameSnapshot.InputStatus>()
  {
    {
      SkillControlTriggerType.ButtonDownEvent,
      SkillFrameSnapshot.InputStatus.ButtonDownEvent
    },
    {
      SkillControlTriggerType.ButtonUpEvent,
      SkillFrameSnapshot.InputStatus.ButtonUpEvent
    },
    {
      SkillControlTriggerType.ButtonDownState,
      SkillFrameSnapshot.InputStatus.ButtonDownState
    },
    {
      SkillControlTriggerType.ButtonUpState,
      SkillFrameSnapshot.InputStatus.ButtonUpState
    },
    {
      SkillControlTriggerType.DoublePress,
      SkillFrameSnapshot.InputStatus.DoublePress
    },
    {
      SkillControlTriggerType.RealButtonUpState,
      SkillFrameSnapshot.InputStatus.RealButtonUpState
    },
    {
      SkillControlTriggerType.RealButtonDownState,
      SkillFrameSnapshot.InputStatus.RealButtonDownState
    }
  };

  private bool IsInterval() => (this.triggerType & SkillControlTriggerType.Interval) != 0;

  public bool CanTrigger(SkillFrameSnapshot.InputStatus input, int frame)
  {
    return this.FrameInputTrigger(input, frame);
  }

  private bool FrameInputTrigger(SkillFrameSnapshot.InputStatus input, int frame)
  {
    if (this.triggerType == SkillControlTriggerType.None)
      return true;
    foreach (KeyValuePair<SkillControlTriggerType, SkillFrameSnapshot.InputStatus> keyValuePair in SkillControlTriggerDef.TypeDic)
    {
      if ((this.triggerType & keyValuePair.Key) != SkillControlTriggerType.None && (input & keyValuePair.Value) != SkillFrameSnapshot.InputStatus.None)
        return true;
    }
    return (this.triggerType & SkillControlTriggerType.Interval) != SkillControlTriggerType.None && frame % this.intervalFrames <= 0;
  }
}

// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SkillControlComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character.Abilities;
using System;
using TPS.RunTime.GameEvent;
using TPS.RunTime.Skill;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

[Serializable]
public abstract class SkillControlComponent
{
  [HideInInspector]
  public int StartFrame;
  [HideInInspector]
  public int TotalFrame;
  [HideInInspector]
  public string ShowName;
  public bool TriggerOnSameFrameReEnter;
  [HideInInspector]
  public SkillControlTriggerDef triggerDef;
  public ISkillControlCondition triggerCondition;
  private const SkillControlTriggerType targetFlags = SkillControlTriggerType.ButtonDownEvent | SkillControlTriggerType.ButtonUpState;

  public void ModifyName(string name) => this.ShowName = name;

  public abstract void Update(
    SkillUnitBase skillUnit,
    int curFrame,
    SkillFrameSnapshot snapshot,
    ref bool skillStopped,
    bool reEnter);

  public virtual void Stop(SkillUnitBase skillUnit, int curFrame)
  {
  }

  public virtual bool ShouldBlockAbilityStart(SkillAbility startingAbility) => false;

  public virtual bool ShouldStopActiveAbility(SkillAbility activeAbility) => false;

  public virtual bool ShouldBeInterruptedByActiveAbility(SkillAbility activeAbility) => false;

  private bool WithinRange(int curFrame)
  {
    return curFrame >= this.StartFrame && curFrame <= this.StartFrame + this.TotalFrame;
  }

  protected bool IsStartFrame(int curFrame) => curFrame == this.StartFrame;

  protected bool IsEndFrame(int curFrame) => curFrame == this.StartFrame + this.TotalFrame;

  protected bool CanTrigger(
    SkillUnitBase skillUnit,
    int curFrame,
    SkillFrameSnapshot snapshot,
    bool reEnter)
  {
    if (this.triggerDef.triggerType.HasFlag((Enum) (SkillControlTriggerType.ButtonDownEvent | SkillControlTriggerType.ButtonUpState)))
    {
      ChargeType chargeType = Singleton<SkillManager>.GetInstance().ChargeType;
      switch (chargeType)
      {
        case ChargeType.LongPress:
          snapshot.inputStatus &= ~SkillFrameSnapshot.InputStatus.ButtonDownEvent;
          break;
        case ChargeType.Click:
          snapshot.inputStatus &= ~SkillFrameSnapshot.InputStatus.ButtonUpState;
          break;
        default:
          LogManager.LogError($"SkillControlComponent：未实现类型{chargeType}");
          break;
      }
    }
    return (!reEnter || this.TriggerOnSameFrameReEnter) && this.WithinRange(curFrame) && this.triggerDef.CanTrigger(snapshot.inputStatus, curFrame - this.StartFrame) && (this.triggerCondition == null || this.triggerCondition.CanTrigger(skillUnit));
  }
}

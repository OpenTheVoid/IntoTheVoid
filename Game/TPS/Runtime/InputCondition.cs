// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.InputCondition
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime.Skill;

#nullable disable
namespace TPS.RunTime;

public class InputCondition : ISkillControlCondition
{
  public SkillControlTriggerType triggerType;

  public bool CanTrigger(SkillUnitBase skillUnit)
  {
    switch (this.triggerType)
    {
      case SkillControlTriggerType.ButtonDownEvent:
        return skillUnit.mPlayerInput.GetButtonDown(skillUnit.InputName);
      case SkillControlTriggerType.ButtonUpEvent:
        return skillUnit.mPlayerInput.GetButtonUp(skillUnit.InputName);
      case SkillControlTriggerType.ButtonDownState:
        return skillUnit.mPlayerInput.GetButton(skillUnit.InputName);
      case SkillControlTriggerType.ButtonUpState:
        return !skillUnit.mPlayerInput.GetButton(skillUnit.InputName);
      default:
        return true;
    }
  }
}

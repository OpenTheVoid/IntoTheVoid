// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.InputTriggerCondition
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character.Abilities;
using TPS.RunTime.Skill;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class InputTriggerCondition : ISkillControlCondition
{
  public SkillIndex inputType;
  public SkillControlTriggerType triggerType;

  public bool CanTrigger(SkillUnitBase skillUnit)
  {
    if (!(skillUnit.OriginalCreator is CharacterUnit originalCreator))
      return false;
    string inputName = originalCreator.GetSkillAbility(this.inputType)?.InputNames[0];
    if (this.inputType == SkillIndex.Skill_Jump && (Object) originalCreator.beObject != (Object) null)
      inputName = originalCreator.beObject.CharacterLocomotion.GetAbility<Jump>()?.InputNames[0];
    if (inputName == null)
      return false;
    bool flag = false;
    switch (this.triggerType)
    {
      case SkillControlTriggerType.ButtonDownEvent:
        flag = skillUnit.mPlayerInput.GetButtonDown(inputName);
        break;
      case SkillControlTriggerType.ButtonUpEvent:
        flag = skillUnit.mPlayerInput.GetButtonUp(inputName);
        break;
      case SkillControlTriggerType.ButtonDownState:
        flag = skillUnit.mPlayerInput.GetButton(inputName);
        break;
      case SkillControlTriggerType.ButtonUpState:
        flag = !skillUnit.mPlayerInput.GetButton(inputName);
        break;
    }
    return flag;
  }
}

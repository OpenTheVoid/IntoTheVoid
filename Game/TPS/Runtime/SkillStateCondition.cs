// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SkillStateCondition
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character.Abilities;
using TPS.RunTime.Skill;

#nullable disable
namespace TPS.RunTime;

public class SkillStateCondition : ISkillControlCondition
{
  public SkillIndex OtherSkill;
  public SkillState SkillState;

  public bool CanTrigger(SkillUnitBase skillUnit)
  {
    if (skillUnit.OriginCreate is CharacterUnit originCreate)
    {
      SkillAbility skillAbility = originCreate.GetSkillAbility(this.OtherSkill);
      if (skillAbility != null)
        return this.SkillState == skillAbility.GetSkillState();
    }
    return false;
  }
}

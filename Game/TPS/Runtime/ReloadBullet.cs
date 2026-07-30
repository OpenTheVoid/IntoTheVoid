// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.ReloadBullet
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime.Skill;

#nullable disable
namespace TPS.RunTime;

public class ReloadBullet : SkillControlComponent
{
  public override void Update(
    SkillUnitBase skillUnit,
    int curFrame,
    SkillFrameSnapshot snapShot,
    ref bool skillStopped,
    bool reEnter)
  {
    if (!this.CanTrigger(skillUnit, curFrame, snapShot, reEnter) || !(skillUnit.OriginalCreator is CharacterUnit originalCreator))
      return;
    originalCreator.GetSkillAbility(SkillIndex.Skill_N).StopAbility(true);
    originalCreator.GetSkillAbility(SkillIndex.Skill_AC).StartAbility();
    skillStopped = true;
  }
}

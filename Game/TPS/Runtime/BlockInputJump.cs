// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.BlockInputJump
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime.Skill;

#nullable disable
namespace TPS.RunTime;

public class BlockInputJump : SkillControlComponent
{
  public override void Update(
    SkillUnitBase skillUnit,
    int curFrame,
    SkillFrameSnapshot snapShot,
    ref bool skillStopped,
    bool reEnter)
  {
    if (skillUnit == null)
      return;
    if (this.IsStartFrame(curFrame))
      skillUnit.AddFlag(SkillFlag.SkillBlockJump);
    if (!this.IsEndFrame(curFrame))
      return;
    skillUnit.RemoveFlag(SkillFlag.SkillBlockJump);
  }

  public override void Stop(SkillUnitBase skillUnit, int curFrame)
  {
    skillUnit.RemoveFlag(SkillFlag.SkillBlockJump);
  }
}

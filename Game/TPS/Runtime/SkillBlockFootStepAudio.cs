// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SkillBlockFootStepAudio
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime.Skill;

#nullable disable
namespace TPS.RunTime;

public class SkillBlockFootStepAudio : SkillControlComponent
{
  public override void Update(
    SkillUnitBase skillUnit,
    int curFrame,
    SkillFrameSnapshot snapshot,
    ref bool skillStopped,
    bool reEnter)
  {
    if (this.IsStartFrame(curFrame))
      skillUnit.AddFlag(SkillFlag.SkillBlockFootStepAudio);
    if (!this.IsEndFrame(curFrame))
      return;
    skillUnit.RemoveFlag(SkillFlag.SkillBlockFootStepAudio);
  }

  public override void Stop(SkillUnitBase skillUnit, int curFrame)
  {
    skillUnit.RemoveFlag(SkillFlag.SkillBlockFootStepAudio);
  }
}

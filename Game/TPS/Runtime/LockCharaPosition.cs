// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.LockCharaPosition
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime.Skill;

#nullable disable
namespace TPS.RunTime;

public class LockCharaPosition : SkillControlComponent
{
  public bool LockX;
  public bool LockY;
  public bool LockZ;

  public override void Update(
    SkillUnitBase skillUnit,
    int curFrame,
    SkillFrameSnapshot snapShot,
    ref bool skillStopped,
    bool reEnter)
  {
    if (!(skillUnit.OriginalCreator is CharacterUnit originalCreator))
      return;
    if (this.IsStartFrame(curFrame))
    {
      originalCreator.LockX = this.LockX;
      originalCreator.LockY = this.LockY;
      originalCreator.LockZ = this.LockZ;
    }
    if (!this.IsEndFrame(curFrame))
      return;
    originalCreator.LockX = false;
    originalCreator.LockY = false;
    originalCreator.LockZ = false;
  }

  public override void Stop(SkillUnitBase skillUnit, int curFrame)
  {
    if (!(skillUnit.OriginalCreator is CharacterUnit originalCreator))
      return;
    originalCreator.LockX = false;
    originalCreator.LockY = false;
    originalCreator.LockZ = false;
  }
}

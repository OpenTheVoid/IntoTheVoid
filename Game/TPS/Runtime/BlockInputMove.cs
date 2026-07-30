// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.BlockInputMove
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime.Skill;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

[Tooltip("默认是初帧加状态,尾帧移除")]
public class BlockInputMove : SkillControlComponent
{
  public override void Update(
    SkillUnitBase skillUnit,
    int curFrame,
    SkillFrameSnapshot snapShot,
    ref bool skillStopped,
    bool reEnter)
  {
    if (this.IsStartFrame(curFrame))
      skillUnit.AddFlag(SkillFlag.SkillBlockInputMove);
    if (!this.IsEndFrame(curFrame))
      return;
    skillUnit.RemoveFlag(SkillFlag.SkillBlockInputMove);
  }

  public override void Stop(SkillUnitBase skillUnit, int curFrame)
  {
    skillUnit.RemoveFlag(SkillFlag.SkillBlockInputMove);
  }
}

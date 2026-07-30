// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SetFookIkEnable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime.Skill;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class SetFookIkEnable : SkillControlComponent
{
  public bool footIKEnable;

  public override void Update(
    SkillUnitBase skillUnit,
    int curFrame,
    SkillFrameSnapshot snapShot,
    ref bool skillStopped,
    bool reEnter)
  {
    if (!this.CanTrigger(skillUnit, curFrame, snapShot, reEnter))
      return;
    AnimStateController animStateController = skillUnit.OriginalCreator?.beObject.AnimStateController;
    if (!(bool) (Object) animStateController)
      return;
    animStateController.footIK.enabled = this.footIKEnable;
  }
}

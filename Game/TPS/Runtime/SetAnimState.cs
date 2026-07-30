// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SetAnimState
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character;
using TPS.RunTime.Skill;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class SetAnimState : SkillControlComponent
{
  public BlockModify blockModify;
  public AnimatorMonitor.AnimatorState blockState;
  public AnimatorMonitor.AnimatorState state;
  public bool Remove;
  public bool ForceUpdate;
  public bool StopRevert;
  public bool leftRightSwitchMode;
  public bool Focus;
  public AnimatorMonitor.MonitorRotationType monitorRotationType;
  public Vector3 forward;

  public override void Update(
    SkillUnitBase skillUnit,
    int curFrame,
    SkillFrameSnapshot snapShot,
    ref bool skillStopped,
    bool reEnter)
  {
    if (!this.CanTrigger(skillUnit, curFrame, snapShot, reEnter))
      return;
    skillUnit.OriginalCreator.beObject.AnimatorMonitor.AddStatus(this.blockModify);
    if (this.blockModify == BlockModify.ResetBlockSpecialAnim)
      skillUnit.OriginalCreator.beObject.AnimatorMonitor.ResetBlockFlag();
    else if (this.blockModify == BlockModify.BlockAddSpecialAnim || this.blockModify == BlockModify.BlockRemoveSpecialAnim)
      skillUnit.OriginalCreator.beObject.AnimatorMonitor.BlockAddAnimatorState(this.blockState);
    if (this.Remove)
      skillUnit.OriginalCreator.beObject.AnimatorMonitor.RemoveAnimatorState(this.state);
    else
      skillUnit.OriginalCreator.beObject.AnimatorMonitor.AddAnimatorState(this.state);
    skillUnit.OriginalCreator.beObject.AnimatorMonitor.SetRotationType(this.monitorRotationType, this.forward);
    skillUnit.OriginalCreator.beObject.AnimatorMonitor.SetLeftRightSwitchMode(this.leftRightSwitchMode);
    skillUnit.OriginalCreator.beObject.AnimatorMonitor.SetIsFocus(this.Focus);
    if (!this.ForceUpdate)
      return;
    skillUnit.OriginalCreator.beObject.AnimatorMonitor.ForceUpdate();
  }

  public override void Stop(SkillUnitBase skillUnit, int curFrame)
  {
    if (this.blockModify != BlockModify.None)
      skillUnit.OriginalCreator.beObject.AnimatorMonitor.ResetBlockFlag();
    if (!this.StopRevert)
      return;
    if (this.Remove)
      skillUnit.OriginalCreator.beObject.AnimatorMonitor.AddAnimatorState(this.state);
    else
      skillUnit.OriginalCreator.beObject.AnimatorMonitor.RemoveAnimatorState(this.state);
  }
}

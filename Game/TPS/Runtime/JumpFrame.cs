// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.JumpFrame
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.OdinInspector;
using System.Collections;
using TPS.RunTime.Skill;

#nullable disable
namespace TPS.RunTime;

public class JumpFrame : SkillControlComponent
{
  public int Index;
  public int targetFrame;
  public bool DontRevertRecover;
  public bool AutoFire;
  public bool DontResetFlag;

  public IEnumerable DropDown()
  {
    ValueDropdownList<int> valueDropdownList = new ValueDropdownList<int>();
    for (int index = 0; index < 20; ++index)
      valueDropdownList.Add("Index" + index.ToString(), index);
    return (IEnumerable) valueDropdownList;
  }

  public override void Update(
    SkillUnitBase skillUnit,
    int curFrame,
    SkillFrameSnapshot snapShot,
    ref bool skillStopped,
    bool reEnter)
  {
    if (this.AutoFire && skillUnit.OriginalCreator.HasState(StateFlag.AutoFire))
    {
      snapShot.SetIndex(this.Index);
      snapShot.targetFrame = this.targetFrame;
      snapShot.DontRevertRecover = this.DontRevertRecover;
      snapShot.DontResetFlag = this.DontResetFlag;
    }
    else
    {
      if (!this.CanTrigger(skillUnit, curFrame, snapShot, reEnter))
        return;
      snapShot.SetIndex(this.Index);
      snapShot.targetFrame = this.targetFrame;
      snapShot.DontRevertRecover = this.DontRevertRecover;
      snapShot.DontResetFlag = this.DontResetFlag;
    }
  }
}

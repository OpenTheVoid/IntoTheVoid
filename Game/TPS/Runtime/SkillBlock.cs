// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SkillBlock
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character.Abilities;
using System.Collections.Generic;
using System.Linq;
using TPS.RunTime.Skill;

#nullable disable
namespace TPS.RunTime;

public class SkillBlock : SkillControlComponent
{
  public TPSData.SkillAnimationType[] SkillAnimationType;

  public override void Update(
    SkillUnitBase skillUnit,
    int curFrame,
    SkillFrameSnapshot snapshot,
    ref bool skillStopped,
    bool reEnter)
  {
  }

  public override bool ShouldBlockAbilityStart(SkillAbility startingAbility)
  {
    return ((IEnumerable<TPSData.SkillAnimationType>) this.SkillAnimationType).Contains<TPSData.SkillAnimationType>(startingAbility.Priority);
  }
}

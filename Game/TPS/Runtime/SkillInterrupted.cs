// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SkillInterrupted
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.UltimateCharacterController.Character.Abilities;
using System.Collections.Generic;
using System.Linq;
using TPS.RunTime.Skill;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class SkillInterrupted : SkillControlComponent
{
  public bool UpdateCheckActiveSkill;
  public TPSData.SkillAnimationType[] SkillAnimationType;
  public float fadeOutTimer;

  public override void Update(
    SkillUnitBase skillUnit,
    int curFrame,
    SkillFrameSnapshot snapshot,
    ref bool skillStopped,
    bool reEnter)
  {
    if (!this.UpdateCheckActiveSkill || !(skillUnit.OriginCreate is CharacterUnit originCreate))
      return;
    foreach (SkillAbility skillAbility in originCreate.GetSkillAbilities())
    {
      if (skillAbility.IsActive && skillAbility != originCreate.GetSkillAbility(skillUnit.RuntimeType) && ((IEnumerable<TPSData.SkillAnimationType>) this.SkillAnimationType).Contains<TPSData.SkillAnimationType>(skillAbility.Priority))
      {
        if ((double) this.fadeOutTimer > 0.0 && (Object) originCreate.beObject != (Object) null)
          originCreate.beObject.StopSkill(skillUnit.ExcelID, this.fadeOutTimer);
        originCreate.TryStopSkillAbility(skillUnit.RuntimeType, true);
        SkillDebugLogger.LogInterrupted(skillAbility, skillUnit, $"Interrupted by active ability priority={skillAbility.Priority}");
        skillStopped = true;
      }
    }
  }

  public override bool ShouldBeInterruptedByActiveAbility(SkillAbility startingAbility)
  {
    if (!((IEnumerable<TPSData.SkillAnimationType>) this.SkillAnimationType).Contains<TPSData.SkillAnimationType>(startingAbility.Priority))
      return false;
    if (SkillDebugLogger.Enabled)
      Debug.Log((object) $"[SkillDebug] ShouldBeInterruptedByActiveAbility by {startingAbility.Priority} source={nameof (SkillInterrupted)}");
    return true;
  }
}

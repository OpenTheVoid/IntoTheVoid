// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Component.SkillRunningEditorCond
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using System;
using TPS.RunTime;
using TPS.RunTime.Skill;
using TPSData;

#nullable disable
namespace CODEROR.Scripts.Battle.Component;

public class SkillRunningEditorCond : EditorShowCond
{
  public SkillIndex SkillIndex;
  public float DelayTime;
  private SkillUnitBase skillUnit;
  private CoroutineHandle handle;
  private bool last;

  public override void Init(BeUnit beUnit)
  {
    base.Init(beUnit);
    if (this.m_BeUnit == null)
      return;
    int skillIdIndexByIndex = Singleton<SkillManager>.instance.GetSkillIDIndexByIndex(this.SkillIndex);
    Singleton<SkillManager>.GetInstance().TryGetSkill(skillIdIndexByIndex, this.m_BeUnit, out this.skillUnit);
    this.last = false;
  }

  public override void UnInit()
  {
    base.UnInit();
    Timing.KillCoroutines(this.handle);
    this.skillUnit = (SkillUnitBase) null;
  }

  protected override bool _invoke()
  {
    if (this.skillUnit == null)
      return false;
    bool skillRunning = this.skillUnit.SkillRunning;
    if (((this.Reverse ? 0 : (!this.last ? 1 : 0)) & (skillRunning ? 1 : 0)) != 0)
    {
      float num = this.SkillIndex == SkillIndex.Skill_AC ? this.m_BeUnit.GetAttrValue(AttributeType.ReloadTime, AttributeStateType.Final, false) : this.DelayTime;
      if ((double) num > 0.0)
      {
        this.last = true;
        Timing.KillCoroutines(this.handle);
        this.handle = Timing.CallDelayed(num / 1000f, (Action) (() => this.last = false));
      }
    }
    return skillRunning || this.last;
  }
}

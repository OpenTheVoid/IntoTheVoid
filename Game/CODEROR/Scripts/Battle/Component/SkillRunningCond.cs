// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Component.SkillRunningCond
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPS.RunTime.Skill;

#nullable disable
namespace CODEROR.Scripts.Battle.Component;

public class SkillRunningCond : ShowCond
{
  public SkillIndex SkillIndex;
  private SkillUnitBase skillUnit;

  public override void SafeSetReferenceID(int uid)
  {
  }

  public override ShowCond Copy()
  {
    SkillRunningCond skillRunningCond = ReferencePool.Acquire<SkillRunningCond>();
    skillRunningCond.SkillIndex = this.SkillIndex;
    return (ShowCond) skillRunningCond;
  }

  public override void Clear()
  {
  }

  public override void Init(BeUnit beUnit)
  {
    base.Init(beUnit);
    if (this.m_BeUnit == null)
      return;
    int skillIdIndexByIndex = Singleton<SkillManager>.instance.GetSkillIDIndexByIndex(this.SkillIndex);
    Singleton<SkillManager>.GetInstance().TryGetSkill(skillIdIndexByIndex, this.m_BeUnit, out this.skillUnit);
  }

  protected override bool _invoke() => this.skillUnit != null && this.skillUnit.SkillRunning;
}

// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.AISkillAct
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using TPS.RunTime;
using TPS.RunTime.Skill;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("释放技能组件")]
[TaskCategory("RORCustom/技能释放组件")]
public class AISkillAct : Action
{
  [Header("技能Index")]
  public SharedInt m_Index = (SharedInt) 0;
  private BeAIObject beAiObject;
  private SkillUnitBase m_skillUnit;
  private bool startSkill;

  public override void OnStart()
  {
    this.beAiObject = this.GetComponent<BeAIObject>();
    this.m_skillUnit = this.beAiObject.beUnit.GetSkillUnit(this.m_Index.Value);
    this.startSkill = true;
  }

  public override TaskStatus OnUpdate()
  {
    if (!(bool) (Object) this.beAiObject || this.beAiObject.beUnit.Invalid())
      return TaskStatus.Failure;
    if (this.m_skillUnit == null)
      return TaskStatus.Success;
    if (this.startSkill)
    {
      this.startSkill = false;
      this.beAiObject.beUnit.SetStateMachine("STATE_AIM8DIR");
      this.m_skillUnit.StartSkill();
    }
    if (this.beAiObject.beUnit.HasState(StateFlag.InterruptSkills) || !this.m_skillUnit.SkillRunning)
    {
      Opsive.Shared.Events.EventHandler.ExecuteEvent("AgentSkillEnd");
      return TaskStatus.Success;
    }
    if (this.m_skillUnit.LogicEndFrame >= this.m_skillUnit.TotalFrames || !this.m_skillUnit.LogicEnd)
      return TaskStatus.Running;
    Opsive.Shared.Events.EventHandler.ExecuteEvent("AgentSkillEnd");
    return TaskStatus.Success;
  }

  public override void OnEnd() => this.beAiObject = (BeAIObject) null;

  public override void OnReset()
  {
    base.OnReset();
    this.beAiObject = (BeAIObject) null;
    this.m_skillUnit = (SkillUnitBase) null;
    this.startSkill = false;
  }
}

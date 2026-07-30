// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.AgentSkill
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using TPS.RunTime;
using TPS.RunTime.Skill;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskCategory("Attack")]
[TaskDescription("怪物技能组件")]
public class AgentSkill : Action
{
  [Tooltip("技能ID")]
  public SharedInt index = (SharedInt) 0;
  [Tooltip("技能组序号")]
  public SharedInt SkillGroupIndex = (SharedInt) 0;
  [Tooltip("怪物是否可以link")]
  public bool m_canLink;
  [Tooltip("需要消耗的脆弱技能token数量")]
  public SharedInt consumeWeakToken;
  [Tooltip("如果检测到InterruptSkills flag是否立即移除该flag")]
  public bool rmvInterruptSkill = true;
  [Tooltip("技能速率倍数")]
  public SharedFloat SkillMult = (SharedFloat) 1f;
  [Tooltip("目标")]
  public SharedGameObject Target;
  [Tooltip("目标死亡是否停止技能")]
  public SharedBool TargetDeadStopSkill;
  [Tooltip("是否需要释放CDToken")]
  public SharedBool NeedReleaseToken = (SharedBool) true;
  public bool DontStopOnStart;
  protected SkillUnitBase m_SkillUnit;
  private BeAIObject m_BeObj;
  private BeAIUnit m_BeUnit;
  private bool m_IsStartSkill;
  private AIConfigData m_AiConfig;
  private bool m_HadAddToken;
  private BeUnit _targetBeUnit;

  public override void OnStart()
  {
    this.m_BeObj = this.gameObject.GetComponent<BeAIObject>();
    if ((bool) (Object) this.m_BeObj)
      this.m_BeUnit = this.m_BeObj.beUnit;
    this.m_AiConfig = this.m_BeUnit?.aiData?.aiConfig;
    if (this.m_AiConfig != null)
      this.m_AiConfig.canLink = this.m_canLink;
    this.m_SkillUnit = this.m_BeUnit?.GetSkillUnit(this.index.Value);
    this.m_SkillUnit?.SetSpeed(this.SkillMult.Value);
    this.m_IsStartSkill = true;
    this.m_HadAddToken = false;
    if (this.Target != null && (bool) (Object) this.Target.Value)
      this._targetBeUnit = this.Target.Value.TryGetBeUnit();
    if (!this.rmvInterruptSkill)
      return;
    this.m_BeUnit.RemoveState(StateFlag.InterruptSkills);
  }

  public override TaskStatus OnUpdate()
  {
    if (this.m_SkillUnit == null)
      return TaskStatus.Success;
    if (this.m_BeUnit is EnemyUnit beUnit && !this.m_HadAddToken)
    {
      int num = this.consumeWeakToken.Value;
      if (num > 0)
      {
        if (!Singleton<WeakTokenManager>.instance.TokenIsEnough(num))
        {
          this.m_HadAddToken = false;
          return TaskStatus.Failure;
        }
        if (Singleton<WeakTokenManager>.instance.AddWeakTokenToEmy(beUnit, num))
          this.m_HadAddToken = true;
      }
    }
    if (this.TargetDeadStopSkill != null && this.TargetDeadStopSkill.Value && this._targetBeUnit != null && (this._targetBeUnit.IsDead || this._targetBeUnit.isDestroyed))
    {
      Opsive.Shared.Events.EventHandler.ExecuteEvent("AgentSkillEnd");
      this.m_SkillUnit.SkillInterrupt();
      return TaskStatus.Success;
    }
    if (this.m_BeUnit.HasState(StateFlag.BeHitState) && !this.m_SkillUnit.SkillRunning)
    {
      Opsive.Shared.Events.EventHandler.ExecuteEvent("AgentSkillEnd");
      return TaskStatus.Success;
    }
    if (this.m_IsStartSkill)
    {
      if (this.m_BeUnit.HasState(StateFlag.BlockSkill) || this.m_BeUnit.HasState(StateFlag.SkillSilence))
        return TaskStatus.Failure;
      this.m_IsStartSkill = false;
      this.m_BeUnit.SetStateMachine("STATE_AIM8DIR");
      if (!this.DontStopOnStart)
        this.m_SkillUnit.StopSkill();
      SkillUnitBase skillUnit = this.m_SkillUnit;
      SharedInt skillGroupIndex = this.SkillGroupIndex;
      int index = skillGroupIndex != null ? skillGroupIndex.Value : 0;
      skillUnit.StartSkillSwitchGroupIndex(index);
    }
    if (this.m_BeUnit.HasState(StateFlag.InterruptSkills) || this.m_BeUnit.HasState(StateFlag.Resurgence) || !this.m_SkillUnit.SkillRunning)
    {
      Opsive.Shared.Events.EventHandler.ExecuteEvent("AgentSkillEnd");
      this.m_SkillUnit.SkillInterrupt();
      if (this.rmvInterruptSkill)
        this.m_BeUnit.RemoveState(StateFlag.InterruptSkills);
      return TaskStatus.Success;
    }
    if (this.m_SkillUnit.LogicEndFrame <= this.m_SkillUnit.TotalFrames && this.m_SkillUnit.LogicEnd)
    {
      Opsive.Shared.Events.EventHandler.ExecuteEvent("AgentSkillEnd");
      return TaskStatus.Success;
    }
    this.m_BeUnit.SetStateMachine("STATE_AIM8DIR");
    return TaskStatus.Running;
  }

  public override void OnEnd()
  {
    base.OnEnd();
    if (this.m_AiConfig != null)
      this.m_AiConfig.canLink = true;
    int num = this.consumeWeakToken.Value;
    if (this.m_BeUnit is EnemyUnit beUnit)
    {
      if (this.m_HadAddToken)
        Singleton<WeakTokenManager>.instance.GiveBackWeakToken(beUnit, num);
      SharedBool needReleaseToken = this.NeedReleaseToken;
      if ((needReleaseToken != null ? (needReleaseToken.Value ? 1 : 0) : 0) != 0)
        Singleton<NormalTokenManager>.instance.GiveBackEnemyToken(beUnit);
    }
    this.m_HadAddToken = false;
  }

  public override void OnReset()
  {
    base.OnReset();
    this.m_SkillUnit = (SkillUnitBase) null;
    this.m_BeObj = (BeAIObject) null;
    this.m_BeUnit = (BeAIUnit) null;
    this.m_IsStartSkill = false;
    this.m_AiConfig = (AIConfigData) null;
    this.m_HadAddToken = false;
    this._targetBeUnit = (BeUnit) null;
  }
}

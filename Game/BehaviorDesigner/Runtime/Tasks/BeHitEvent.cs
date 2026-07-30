// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.BeHitEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using TPS.RunTime;
using TPS.RunTime.Skill;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("被攻击事件")]
[TaskCategory("RORCustom/Event")]
[TaskIcon("{SkinColor}HasReceivedEventIcon.png")]
public class BeHitEvent : Conditional
{
  public int m_SkillID;
  public SkillIndex m_SkillType;
  private EnemyUnit m_EnemyUnit;
  private bool m_BeHited;
  private bool registered;

  public override void OnStart()
  {
    this.m_EnemyUnit = this.Owner.GetComponent<EnemyObject>().beUnit;
    if (this.registered)
      return;
    Opsive.Shared.Events.EventHandler.RegisterEvent((object) this.m_EnemyUnit, "OnHit", new System.Action(this.OnHitEvent));
    this.registered = true;
  }

  public override TaskStatus OnUpdate()
  {
    return !this.m_BeHited ? TaskStatus.Failure : TaskStatus.Success;
  }

  public override void OnEnd() => this.m_BeHited = false;

  public override void OnBehaviorComplete()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent((object) this.m_EnemyUnit, "OnHit", new System.Action(this.OnHitEvent));
    this.m_BeHited = false;
    this.registered = false;
  }

  public override void OnReset()
  {
    base.OnReset();
    this.m_BeHited = false;
    this.m_EnemyUnit = (EnemyUnit) null;
    this.registered = false;
  }

  private void OnHitEvent() => this.m_BeHited = this.CheckCondition();

  private bool CheckCondition()
  {
    DamageProcessInfo lastDamageInfo = this.m_EnemyUnit.LastDamageInfo;
    if (!(lastDamageInfo?.originalSkillOrBuff is SkillUnitBase originalSkillOrBuff) || this.m_SkillID != 0 && originalSkillOrBuff.ExcelID != this.m_SkillID)
      return false;
    return this.m_SkillType == SkillIndex.Null || !(lastDamageInfo.Attacker is CharacterUnit) || Singleton<CharacterManager>.instance.Character.GetSkillTypeByID(originalSkillOrBuff.ExcelID) == this.m_SkillType;
  }
}

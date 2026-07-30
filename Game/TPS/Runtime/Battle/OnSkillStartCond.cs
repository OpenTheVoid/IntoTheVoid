// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.OnSkillStartCond
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime.Skill;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Battle;

public class OnSkillStartCond : ConditionBase
{
  public OnSkillStartCond.CondTargetType m_TargetType;
  public EnmType m_EnmType;
  public SkillIndex m_SkillType;
  public SharedPInt m_SkillID;
  public OnSkillStartCond.Type type;

  public override void OnAwake(int uid)
  {
    base.OnAwake(uid);
    this.m_SkillID?.SafeSetReferenceID(uid);
  }

  public override void Clear()
  {
    SharedPInt skillId = this.m_SkillID;
    if (skillId == null)
      return;
    ((IReference) skillId).Release();
  }

  public override IConditionComponent Copy()
  {
    OnSkillStartCond onSkillStartCond = ReferencePool.Acquire<OnSkillStartCond>();
    onSkillStartCond.m_SkillType = this.m_SkillType;
    onSkillStartCond.m_SkillID = this.m_SkillID?.Copy();
    onSkillStartCond.type = this.type;
    onSkillStartCond.m_TargetType = this.m_TargetType;
    onSkillStartCond.m_EnmType = this.m_EnmType;
    return (IConditionComponent) onSkillStartCond;
  }

  public override bool OnCondition()
  {
    if (!(this.beUnit is BuffUnit beUnit))
    {
      Debug.LogError((object) $"@策划: Buff专用的条件配到了其他的组件中使用: ID: {this.beUnit.ExcelID}");
      return true;
    }
    SkillUnitBase skill = (SkillUnitBase) null;
    switch (this.type)
    {
      case OnSkillStartCond.Type.OnSkillStart:
        EventParams.SkillUnitCache skillUnitCache1;
        if (!beUnit.TryGetEventArg<EventParams.SkillUnitCache>(BuffTriggerEventType.OnSkillStart, out skillUnitCache1))
        {
          Debug.LogError((object) $"@策划: OnSkillStart 专用的条件配置错误, ID: {this.beUnit.ExcelID}");
          return true;
        }
        skill = skillUnitCache1.Skill;
        break;
      case OnSkillStartCond.Type.OnSkillComplete:
        EventParams.SkillUnitCache skillUnitCache2;
        if (!beUnit.TryGetEventArg<EventParams.SkillUnitCache>(BuffTriggerEventType.OnSkillComplete, out skillUnitCache2))
        {
          Debug.LogError((object) $"@策划: OnSkillComplete 专用的条件配置错误, ID: {this.beUnit.ExcelID}");
          return true;
        }
        skill = skillUnitCache2.Skill;
        break;
      case OnSkillStartCond.Type.OnSkillEnergyCost:
        EventParams.SkillUnitCache skillUnitCache3;
        if (!beUnit.TryGetEventArg<EventParams.SkillUnitCache>(BuffTriggerEventType.OnSkillEnergyCost, out skillUnitCache3))
        {
          Debug.LogError((object) $"@策划: OnSkillEnergyCost 专用的条件配置错误, ID: {this.beUnit.ExcelID}");
          return true;
        }
        skill = skillUnitCache3.Skill;
        break;
    }
    bool flag = this.AssertSkillType(skill) && this.AssertSkillID(skill);
    if (this.m_TargetType == OnSkillStartCond.CondTargetType.Enemy)
      flag = flag && this.AssertEmyType(skill);
    return flag;
  }

  private bool AssertSkillID(SkillUnitBase skill)
  {
    return this.m_SkillID == null || this.m_SkillID.Value == skill.ExcelID;
  }

  private bool AssertSkillType(SkillUnitBase skill)
  {
    return this.m_SkillType == SkillIndex.Null || skill.RuntimeType == this.m_SkillType;
  }

  private bool AssertEmyType(SkillUnitBase skill)
  {
    if (this.m_TargetType != OnSkillStartCond.CondTargetType.Enemy)
      return true;
    if (!(skill.OriginalCreator is EnemyUnit originalCreator))
      return false;
    EnmType enmType = originalCreator.EnemyLevelSht.EnmType;
    return this.m_EnmType == EnmType.Null || this.m_EnmType == EnmType.MaxCount || this.m_EnmType == enmType;
  }

  public enum CondTargetType
  {
    Character,
    Enemy,
    InteractUnit,
  }

  public enum Type
  {
    OnSkillStart,
    OnSkillComplete,
    OnSkillEnergyCost,
  }
}

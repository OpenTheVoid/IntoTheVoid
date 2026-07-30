// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.OnSkillCreateEntityBeforeCond
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPS.RunTime.Skill;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Battle;

public class OnSkillCreateEntityBeforeCond : ConditionBase
{
  public SkillIndex m_SkillType;
  public SharedPInt m_SkillID;
  public OnSkillCreateEntityBeforeCond.Type type;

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
    OnSkillCreateEntityBeforeCond entityBeforeCond = ReferencePool.Acquire<OnSkillCreateEntityBeforeCond>();
    entityBeforeCond.m_SkillType = this.m_SkillType;
    entityBeforeCond.m_SkillID = this.m_SkillID?.Copy();
    entityBeforeCond.type = this.type;
    return (IConditionComponent) entityBeforeCond;
  }

  public override bool OnCondition()
  {
    if (!(this.beUnit is BuffUnit beUnit))
    {
      Debug.LogError((object) $"@策划: Buff专用的条件配到了其他的组件中使用: ID: {this.beUnit.ExcelID}");
      return true;
    }
    SkillUnitBase skill;
    switch (this.type)
    {
      case OnSkillCreateEntityBeforeCond.Type.OnSkillCreateEntityBefore:
        EventParams.SkillUnitCache skillUnitCache1;
        if (!beUnit.TryGetEventArg<EventParams.SkillUnitCache>(BuffTriggerEventType.OnSkillCreateEntityBefore, out skillUnitCache1))
        {
          Debug.LogError((object) $"@策划: OnSkillStart 专用的条件配置错误, ID: {this.beUnit.ExcelID}");
          return true;
        }
        skill = skillUnitCache1.Skill;
        break;
      case OnSkillCreateEntityBeforeCond.Type.OnOnSkillCreateEntityAfter:
        EventParams.SkillUnitCache skillUnitCache2;
        if (!beUnit.TryGetEventArg<EventParams.SkillUnitCache>(BuffTriggerEventType.OnSkillCreateEntityAfter, out skillUnitCache2))
        {
          Debug.LogError((object) $"@策划: OnSkillStart 专用的条件配置错误, ID: {this.beUnit.ExcelID}");
          return true;
        }
        skill = skillUnitCache2.Skill;
        break;
      default:
        throw new ArgumentOutOfRangeException();
    }
    return this.AssertSkillType(beUnit, skill) && this.AssertSkillID(skill);
  }

  private bool AssertSkillID(SkillUnitBase skill)
  {
    return this.m_SkillID == null || this.m_SkillID.Value == skill.ExcelID;
  }

  private bool AssertSkillType(BuffUnit buffUnit, SkillUnitBase skill)
  {
    if (this.m_SkillType == SkillIndex.Null)
      return true;
    SelfUnit character = Singleton<CharacterManager>.instance.Character;
    return skill.ExcelID == character.GetSkillID(this.m_SkillType);
  }

  public enum Type
  {
    OnSkillCreateEntityBefore,
    OnOnSkillCreateEntityAfter,
  }
}

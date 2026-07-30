// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.OnBeforeCreateEntitiesCond
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPS.RunTime.Skill;

#nullable disable
namespace TPS.RunTime.Battle;

public class OnBeforeCreateEntitiesCond : ConditionBase
{
  public SharedPInt m_SkillID;
  public SkillIndex m_SkillType;

  public override void OnAwake(int UID) => this.m_SkillID?.SafeSetReferenceID(UID);

  public override void Clear()
  {
    SharedPInt skillId = this.m_SkillID;
    if (skillId == null)
      return;
    ((IReference) skillId).Release();
  }

  public override IConditionComponent Copy()
  {
    OnBeforeCreateEntitiesCond createEntitiesCond = ReferencePool.Acquire<OnBeforeCreateEntitiesCond>();
    createEntitiesCond.m_SkillID = this.m_SkillID?.Copy();
    createEntitiesCond.m_SkillType = this.m_SkillType;
    return (IConditionComponent) createEntitiesCond;
  }

  public override bool OnCondition()
  {
    if (!(this.beUnit is BuffUnit beUnit))
      return false;
    EventParams.OnBeforeCreateEntities beforeCreateEntities;
    if (!beUnit.TryGetEventArg<EventParams.OnBeforeCreateEntities>(BuffTriggerEventType.OnBeforeCreateEntities, out beforeCreateEntities))
    {
      LogManager.UnitLogError(this.beUnit, $"@策划 获取{(Enum) BuffTriggerEventType.OnBeforeCreateEntities}参数失败，请检查配置");
      return false;
    }
    EntityMetaInfo info = beforeCreateEntities.Info;
    SharedPInt skillId1 = this.m_SkillID;
    int num1;
    if (skillId1 == null)
    {
      num1 = 0;
    }
    else
    {
      int num2 = skillId1.Value;
      num1 = 1;
    }
    if (num1 != 0 || this.m_SkillType != SkillIndex.Null)
    {
      if (!(info.Creator is SkillUnitBase creator))
        return false;
      SharedPInt skillId2 = this.m_SkillID;
      int num3 = skillId2 != null ? skillId2.Value : 0;
      if (num3 != 0 && creator.ExcelID != num3 || this.m_SkillType != SkillIndex.Null && info.Caster is CharacterUnit caster && caster.GetSkillTypeByID(creator.ExcelID) != this.m_SkillType)
        return false;
    }
    return true;
  }
}

// Decompiled with JetBrains decompiler
// Type: EntityCreateInfoModifier
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPS.RunTime.Battle;
using TPS.RunTime.Skill;

#nullable disable
public class EntityCreateInfoModifier : BuffComponentBase
{
  public EntityCreateInfoModifier.InternalCondition m_Condition = new EntityCreateInfoModifier.InternalCondition();
  public SharedPFloat m_AddNumber;
  private bool m_Register;

  public override void OnAwake(int uid)
  {
    this.m_Condition?.SafeSetReferenceID(uid);
    this.m_AddNumber?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    EntityCreateInfoModifier createInfoModifier = ReferencePool.Acquire<EntityCreateInfoModifier>();
    createInfoModifier.m_Condition = this.m_Condition?.Copy();
    createInfoModifier.m_AddNumber = this.m_AddNumber?.Copy();
    return (IComponent) createInfoModifier;
  }

  public override void Clear()
  {
    this.m_Condition?.Release();
    SharedPFloat addNumber = this.m_AddNumber;
    if (addNumber == null)
      return;
    ((IReference) addNumber).Release();
  }

  public override bool OnEnter()
  {
    if (this.m_Register)
      return true;
    this.m_Register = true;
    this.m_BuffTarget.AddBeforeCreateEntityModifier(new ActionRef<EntityMetaInfo, EntityComposer>(this.ChangeEntityCreateInfo));
    return true;
  }

  public override bool OnExit()
  {
    if (!this.m_Register)
      return true;
    this.m_Register = false;
    this.m_BuffTarget.RemoveBeforeCreateEntityModifier(new ActionRef<EntityMetaInfo, EntityComposer>(this.ChangeEntityCreateInfo));
    return true;
  }

  private void ChangeEntityCreateInfo(ref EntityMetaInfo info, ref EntityComposer composer)
  {
    if (!this.CheckCondition(info, composer))
      return;
    EntityComposer entityComposer = composer;
    int count = entityComposer.m_Count;
    SharedPFloat addNumber = this.m_AddNumber;
    int num = addNumber != null ? (int) addNumber.Value : 0;
    entityComposer.m_Count = count + num;
  }

  private bool CheckCondition(EntityMetaInfo info, EntityComposer composer)
  {
    SharedPInt skillId1 = this.m_Condition.m_SkillID;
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
    if (num1 != 0 || this.m_Condition.m_SkillType != SkillIndex.Null)
    {
      if (!(info.Creator is SkillUnitBase creator))
        return false;
      SharedPInt skillId2 = this.m_Condition.m_SkillID;
      int num3 = skillId2 != null ? skillId2.Value : 0;
      if (num3 != 0 && creator.ExcelID != num3 || this.m_Condition.m_SkillType != SkillIndex.Null && info.Caster is CharacterUnit caster && caster.GetSkillTypeByID(creator.ExcelID) != this.m_Condition.m_SkillType)
        return false;
    }
    return true;
  }

  public class InternalCondition
  {
    public SharedPInt m_SkillID;
    public SkillIndex m_SkillType;

    public void SafeSetReferenceID(int uid) => this.m_SkillID?.SafeSetReferenceID(uid);

    public EntityCreateInfoModifier.InternalCondition Copy()
    {
      return new EntityCreateInfoModifier.InternalCondition()
      {
        m_SkillID = this.m_SkillID?.Copy(),
        m_SkillType = this.m_SkillType
      };
    }

    public void Release()
    {
      SharedPInt skillId = this.m_SkillID;
      if (skillId == null)
        return;
      ((IReference) skillId).Release();
    }
  }
}

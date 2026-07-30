// Decompiled with JetBrains decompiler
// Type: ReduceCurSkillCDComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPS.RunTime;
using TPS.RunTime.Skill;

#nullable disable
public class ReduceCurSkillCDComponent : BuffComponentBase
{
  public SharedPBeUnit target;
  public SpecifySkillType type;
  public SpecifyCalType calType;
  public SharedPInt skillID;
  public SkillIndex skillIndex;
  public SharedPFloat cdReduceValue;

  public override void OnAwake(int uid)
  {
    this.target?.SafeSetReferenceID(uid);
    this.skillID?.SafeSetReferenceID(uid);
    this.cdReduceValue?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    ReduceCurSkillCDComponent skillCdComponent = ReferencePool.Acquire<ReduceCurSkillCDComponent>();
    skillCdComponent.target = this.target?.Copy();
    skillCdComponent.type = this.type;
    skillCdComponent.calType = this.calType;
    skillCdComponent.skillID = this.skillID?.Copy();
    skillCdComponent.skillIndex = this.skillIndex;
    skillCdComponent.cdReduceValue = this.cdReduceValue?.Copy();
    return (IComponent) skillCdComponent;
  }

  public override void Clear()
  {
    SharedPBeUnit target = this.target;
    if (target != null)
      ((IReference) target).Release();
    SharedPInt skillId = this.skillID;
    if (skillId != null)
      ((IReference) skillId).Release();
    SharedPFloat cdReduceValue = this.cdReduceValue;
    if (cdReduceValue == null)
      return;
    ((IReference) cdReduceValue).Release();
  }

  public override bool OnEnter()
  {
    BeUnit mBuffTarget = this.m_BuffTarget;
    if (this.target?.Value != null)
      mBuffTarget = this.target.Value;
    int num = 0;
    switch (this.type)
    {
      case SpecifySkillType.SpecifyType:
        if (mBuffTarget is CharacterUnit characterUnit)
        {
          num = characterUnit.GetSkillID(this.skillIndex);
          break;
        }
        break;
      case SpecifySkillType.SpecifyID:
        SharedPInt skillId = this.skillID;
        num = skillId != null ? skillId.Value : 0;
        break;
      default:
        throw new ArgumentOutOfRangeException();
    }
    if (num == 0 || mBuffTarget == null)
      return false;
    SkillUnitBase outSkillUnit;
    if (Singleton<SkillManager>.GetInstance().TryGetSkill(num, mBuffTarget, out outSkillUnit) && !outSkillUnit.HasStatus(SkillStatus.InCooling))
      return true;
    switch (this.calType)
    {
      case SpecifyCalType.Multi:
        mBuffTarget.AddSkillAttrValue(num, SkillAttr.AttrType.SubtractCoolDownPercent, this.cdReduceValue.Value);
        break;
      case SpecifyCalType.Add:
        mBuffTarget.AddSkillAttrValue(num, SkillAttr.AttrType.SubtractCoolDown, this.cdReduceValue.Value);
        break;
      case SpecifyCalType.Subtract:
        mBuffTarget.AddSkillAttrValue(num, SkillAttr.AttrType.SubtractCoolDown, -this.cdReduceValue.Value);
        break;
      case SpecifyCalType.Divide:
        LogManager.LogError("暂不支持除法!!!!");
        break;
      default:
        LogManager.LogError($"未实现{this.calType}");
        break;
    }
    return true;
  }
}

// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.CondProbability
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime.Skill;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Battle;

public class CondProbability : CondFloatCheckerBase
{
  public SharedPFloat m_Value;
  public SharedPBool TriggerFix;
  public SharedPBool m_TriggerRate;
  public SharedPBool OnHitTriggerFix;
  public SharedPBool OnHitOtherTriggerFix;

  public override bool IsStateless => true;

  public override void EditorInit()
  {
    this.m_Value = SharedPFloat.Acquire();
    this.TriggerFix = SharedPBool.Acquire();
    this.m_TriggerRate = SharedPBool.Acquire();
  }

  public override IConditionComponent Copy() => (IConditionComponent) this;

  protected override float GetCheckerFloatValue(BaseUnit unit) => Random.Range(0.0f, 1f);

  protected override float GetCheckerFloatTarget(int uid) => this._CheckerFloatTarget(uid);

  protected override CondFloatCheckerBase.Operator CheckerOperator
  {
    get => CondFloatCheckerBase.Operator.小于等于;
  }

  private float _CheckerFloatTarget(int uid)
  {
    SharedPFloat sharedPfloat = this.m_Value;
    float result = sharedPfloat != null ? sharedPfloat.GetValue(uid) : 0.0f;
    SharedPBool triggerFix = this.TriggerFix;
    if ((triggerFix != null ? (triggerFix.GetValue(uid) ? 1 : 0) : 0) != 0)
    {
      switch (this.beUnit)
      {
        case EntityUnit beEntity:
          SkillUnitBase skillUnit1;
          if (Singleton<ContextManager>.instance.TryGetSkillData(beEntity, out skillUnit1))
          {
            result = CondProbability.CalTrigger(skillUnit1, result);
            break;
          }
          break;
        case BuffUnit beBuff:
          SkillUnitBase skillUnit2;
          if (Singleton<ContextManager>.instance.BuffTryGetSkillData(beBuff, out skillUnit2))
          {
            result = CondProbability.CalTrigger(skillUnit2, result);
            break;
          }
          break;
        case SkillUnitBase beSkill:
          result = CondProbability.CalTrigger(beSkill, result);
          break;
      }
    }
    SharedPBool onHitTriggerFix = this.OnHitTriggerFix;
    EventParams.DamageInfoCache damageInfoCache1;
    if ((onHitTriggerFix != null ? (onHitTriggerFix.GetValue(uid) ? 1 : 0) : 0) != 0 && this.beUnit is BuffUnit beUnit1 && beUnit1.TryGetEventArg<EventParams.DamageInfoCache>(BuffTriggerEventType.OnHit, out damageInfoCache1) && damageInfoCache1.DamageProcessInfo != null && damageInfoCache1.DamageProcessInfo.originalSkillOrBuff is SkillUnitBase originalSkillOrBuff1)
    {
      if (!(damageInfoCache1.DamageProcessInfo.Attacker is CharacterUnit attacker))
        return result * originalSkillOrBuff1.TriggerFix;
      FormulaCalculate.finalProperty.TriggerFix = (double) originalSkillOrBuff1.TriggerFix;
      FormulaCalculate.finalProperty.Luck = (double) attacker.GetAttrValue(AttributeType.Luck, AttributeStateType.Final, false);
      result *= (float) FormulaCalculate.finalProperty.GetValue();
      SharedPBool triggerRate = this.m_TriggerRate;
      if ((triggerRate != null ? (triggerRate.GetValue(uid) ? 1 : 0) : 0) != 0)
      {
        float attrValue = attacker.GetAttrValue(AttributeType.TriggerRate, AttributeStateType.Final, false);
        return result * attrValue;
      }
    }
    SharedPBool hitOtherTriggerFix = this.OnHitOtherTriggerFix;
    EventParams.DamageInfoCache damageInfoCache2;
    if ((hitOtherTriggerFix != null ? (hitOtherTriggerFix.GetValue(uid) ? 1 : 0) : 0) != 0 && this.beUnit is BuffUnit beUnit2 && beUnit2.TryGetEventArg<EventParams.DamageInfoCache>(BuffTriggerEventType.OnHitOther, out damageInfoCache2))
    {
      DamageProcessInfo damageProcessInfo = damageInfoCache2.DamageProcessInfo;
      if (damageProcessInfo != null)
      {
        if (!(damageProcessInfo.Attacker is CharacterUnit attacker))
          return result * (damageProcessInfo.originalSkillOrBuff is SkillUnitBase originalSkillOrBuff2 ? originalSkillOrBuff2.TriggerFix : 0.0f);
        FormulaCalculate.finalProperty.TriggerFix = damageProcessInfo.originalSkillOrBuff is SkillUnitBase originalSkillOrBuff3 ? (double) originalSkillOrBuff3.TriggerFix : 1.0;
        FormulaCalculate.finalProperty.Luck = (double) attacker.GetAttrValue(AttributeType.Luck, AttributeStateType.Final, false);
        result *= (float) FormulaCalculate.finalProperty.GetValue();
        SharedPBool triggerRate = this.m_TriggerRate;
        if ((triggerRate != null ? (triggerRate.GetValue(uid) ? 1 : 0) : 0) != 0)
        {
          float attrValue = attacker.GetAttrValue(AttributeType.TriggerRate, AttributeStateType.Final, false);
          return result * attrValue;
        }
      }
    }
    SharedPBool triggerRate1 = this.m_TriggerRate;
    if ((triggerRate1 != null ? (triggerRate1.GetValue(uid) ? 1 : 0) : 0) != 0)
    {
      switch (this.beUnit)
      {
        case EntityUnit entityUnit:
          result *= entityUnit.OriginalCreator.GetAttrValue(AttributeType.TriggerRate, AttributeStateType.Final, false);
          break;
        case BuffUnit buffUnit:
          result *= buffUnit.Target.GetBeUnit().GetAttrValue(AttributeType.TriggerRate, AttributeStateType.Final, false);
          break;
        case SkillUnitBase skillUnitBase:
          result *= skillUnitBase.OriginalCreator.GetAttrValue(AttributeType.TriggerRate, AttributeStateType.Final, false);
          break;
      }
    }
    return result;
  }

  protected static float CalTrigger(SkillUnitBase beSkill, float result)
  {
    if (beSkill.OriginalCreator is CharacterUnit originalCreator)
    {
      FormulaCalculate.finalProperty.TriggerFix = (double) beSkill.TriggerFix;
      FormulaCalculate.finalProperty.Luck = (double) originalCreator.GetAttrValue(AttributeType.Luck, AttributeStateType.Final, false);
      result *= (float) FormulaCalculate.finalProperty.GetValue();
    }
    else
      result *= beSkill.TriggerFix;
    return result;
  }
}

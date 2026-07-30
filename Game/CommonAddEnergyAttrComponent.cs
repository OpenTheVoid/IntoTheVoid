// Decompiled with JetBrains decompiler
// Type: CommonAddEnergyAttrComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.Battle;
using TPS.RunTime.Skill;
using TPSData;

#nullable disable
public class CommonAddEnergyAttrComponent : CommonComponentBase
{
  public SharedPBeUnit BeUnit;
  public SharedPBeUnitList BeUnitList;
  public SharedPFloat Reply;
  public SharedPBool SkillEnergyCostshijian;
  public SharedPBool Negative;

  public override void EditorInit()
  {
    this.BeUnit = SharedPBeUnit.Acquire();
    this.BeUnitList = SharedPBeUnitList.Acquire();
    this.Reply = SharedPFloat.Acquire();
    this.SkillEnergyCostshijian = SharedPBool.Acquire();
    this.Negative = SharedPBool.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.Reply?.SafeSetReferenceID(uid);
    this.BeUnit?.SafeSetReferenceID(uid);
    this.BeUnitList?.SafeSetReferenceID(uid);
    this.SkillEnergyCostshijian?.SafeSetReferenceID(uid);
    this.Negative?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonAddEnergyAttrComponent energyAttrComponent = ReferencePool.Acquire<CommonAddEnergyAttrComponent>();
    energyAttrComponent.Reply = this.Reply?.Copy();
    energyAttrComponent.BeUnit = this.BeUnit?.Copy();
    energyAttrComponent.BeUnitList = this.BeUnitList?.Copy();
    energyAttrComponent.SkillEnergyCostshijian = this.SkillEnergyCostshijian?.Copy();
    energyAttrComponent.Negative = this.Negative?.Copy();
    return (IComponent) energyAttrComponent;
  }

  public override void Clear()
  {
    SharedPFloat reply = this.Reply;
    if (reply != null)
      ((IReference) reply).Release();
    SharedPBeUnit beUnit = this.BeUnit;
    if (beUnit != null)
      ((IReference) beUnit).Release();
    SharedPBeUnitList beUnitList = this.BeUnitList;
    if (beUnitList != null)
      ((IReference) beUnitList).Release();
    SharedPBool energyCostshijian = this.SkillEnergyCostshijian;
    if (energyCostshijian != null)
      ((IReference) energyCostshijian).Release();
    SharedPBool negative = this.Negative;
    if (negative == null)
      return;
    ((IReference) negative).Release();
  }

  public override bool OnEnter()
  {
    TPS.RunTime.BeUnit beUnit = this.BeUnit?.GetValue() ?? this.Owner;
    LevelSht levelSht = Singleton<LevelManager>.instance.levelSht;
    float EnergyFix = levelSht != null ? levelSht.EnergyFix : 1f;
    SharedPBool energyCostshijian = this.SkillEnergyCostshijian;
    bool flag = energyCostshijian != null && energyCostshijian.GetValue();
    SharedPFloat reply = this.Reply;
    float EnergyGain = reply != null ? reply.Value : 0.0f;
    SharedPBool negative = this.Negative;
    if ((negative != null ? (negative.Value ? 1 : 0) : 0) != 0)
      EnergyGain *= -1f;
    if (this.BeUnitList?.Value == null)
    {
      if (beUnit == null)
      {
        LogManager.LogError("@策划 【通用回复能量组件】BeUnit目标null,请查看配置!");
        return false;
      }
      if (beUnit is EntityUnit)
        return false;
      if ((double) EnergyGain > 0.0)
      {
        float energyGainAct = FormulaCalculate.GetEnergyGainAct(EnergyGain, beUnit.GetAttrValue(AttributeType.EnergyGainFix, AttributeStateType.Final, false), EnergyFix);
        beUnit.AddAttrValue(AttributeType.CurEnergy, energyGainAct);
      }
      else
      {
        beUnit.AddAttrValue(AttributeType.CurEnergy, EnergyGain);
        if (flag)
          this.SendOnSkillEnergyCost(beUnit, -this.Reply.Value);
      }
    }
    else
    {
      if ((double) EnergyGain == 0.0)
        return true;
      foreach (TPS.RunTime.BeUnit buffTarget in this.GetBuffTargets())
      {
        if (buffTarget != null && !(buffTarget is EntityUnit))
        {
          if ((double) EnergyGain > 0.0)
          {
            float energyGainAct = FormulaCalculate.GetEnergyGainAct(EnergyGain, buffTarget.GetAttrValue(AttributeType.EnergyGainFix, AttributeStateType.Final, false), EnergyFix);
            buffTarget.AddAttrValue(AttributeType.CurEnergy, energyGainAct);
          }
          else
          {
            buffTarget.AddAttrValue(AttributeType.CurEnergy, EnergyGain);
            if (flag)
              this.SendOnSkillEnergyCost(beUnit, -this.Reply.Value);
          }
        }
      }
    }
    return true;
  }

  private IEnumerable<TPS.RunTime.BeUnit> GetBuffTargets()
  {
    if (this.BeUnitList?.Value != null)
    {
      foreach (TPS.RunTime.BeUnit buffTarget in this.BeUnitList.Value)
        yield return buffTarget;
    }
  }

  public override bool OnExit() => true;

  private void SendOnSkillEnergyCost(TPS.RunTime.BeUnit beUnit, float costvalue)
  {
    switch (this.Type)
    {
      case ComponentType.Entity:
        SkillUnitBase skillUnit1;
        Singleton<ContextManager>.instance.TryGetSkillData((EntityUnit) this.Self, out skillUnit1);
        Opsive.Shared.Events.EventHandler.ExecuteEvent<SkillUnitBase, float>((object) beUnit, "OnSkillEnergyCost", skillUnit1, costvalue);
        break;
      case ComponentType.SKill:
        Opsive.Shared.Events.EventHandler.ExecuteEvent<SkillUnitBase, float>((object) beUnit, "OnSkillEnergyCost", Singleton<SkillManager>.GetInstance().GetUnit(this.UID), costvalue);
        break;
      case ComponentType.Buff:
        SkillUnitBase skillUnit2;
        Singleton<ContextManager>.instance.BuffTryGetSkillData((BuffUnit) this.Self, out skillUnit2);
        Opsive.Shared.Events.EventHandler.ExecuteEvent<SkillUnitBase, float>((object) beUnit, "OnSkillEnergyCost", skillUnit2, costvalue);
        break;
    }
  }
}

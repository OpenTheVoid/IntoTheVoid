// Decompiled with JetBrains decompiler
// Type: CommonCostShieldComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using TPS.RunTime;

#nullable disable
public class CommonCostShieldComponent : CommonComponentBase
{
  public SharedPBeUnit BeUnit;
  public SharedPBeUnitList BeUnitList;
  public SharedPInt BuffID;
  public SharedPInt CostValue;
  public SharedPInt CostMaxValue;

  public override void EditorInit()
  {
    this.BeUnit = SharedPBeUnit.Acquire();
    this.CostValue = SharedPInt.Acquire();
    this.CostMaxValue = SharedPInt.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.BeUnit?.SafeSetReferenceID(uid);
    this.BeUnitList?.SafeSetReferenceID(uid);
    this.BuffID?.SafeSetReferenceID(uid);
    this.CostValue?.SafeSetReferenceID(uid);
    this.CostMaxValue?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonCostShieldComponent costShieldComponent = ReferencePool.Acquire<CommonCostShieldComponent>();
    costShieldComponent.BeUnit = this.BeUnit?.Copy();
    costShieldComponent.BeUnitList = this.BeUnitList?.Copy();
    costShieldComponent.BuffID = this.BuffID?.Copy();
    costShieldComponent.CostValue = this.CostValue?.Copy();
    costShieldComponent.CostMaxValue = this.CostMaxValue?.Copy();
    return (IComponent) costShieldComponent;
  }

  public override void Clear()
  {
    SharedPBeUnit beUnit = this.BeUnit;
    if (beUnit != null)
      ((IReference) beUnit).Release();
    SharedPBeUnitList beUnitList = this.BeUnitList;
    if (beUnitList != null)
      ((IReference) beUnitList).Release();
    SharedPInt buffId = this.BuffID;
    if (buffId != null)
      ((IReference) buffId).Release();
    SharedPInt costValue = this.CostValue;
    if (costValue != null)
      ((IReference) costValue).Release();
    SharedPInt costMaxValue = this.CostMaxValue;
    if (costMaxValue == null)
      return;
    ((IReference) costMaxValue).Release();
  }

  public override bool OnEnter()
  {
    foreach (TPS.RunTime.BeUnit beUnit in this.GetShieldOwner())
    {
      if (beUnit != null)
      {
        SharedPInt costValue = this.CostValue;
        int damage1 = costValue != null ? costValue.GetValue() : 0;
        SharedPInt costMaxValue = this.CostMaxValue;
        int damage2 = costMaxValue != null ? costMaxValue.GetValue() : 0;
        if (this.BuffID == null)
        {
          if (damage1 != 0)
            Singleton<ShieldManager>.instance.CostShield(beUnit, (float) damage1);
          if (damage2 != 0)
            Singleton<ShieldManager>.instance.CostMaxShield(beUnit, (float) damage2);
        }
        else
        {
          int buffID = this.BuffID.GetValue();
          BuffUnit buff = Singleton<BuffManager>.instance.GetBuff((IBuffTarget) beUnit, buffID);
          if (damage1 != 0)
            Singleton<ShieldManager>.instance.CostShield(beUnit, (float) damage1, buff);
          if (damage2 != 0)
            Singleton<ShieldManager>.instance.CostMaxShield(beUnit, (float) damage2, buff);
        }
      }
    }
    return true;
  }

  public override bool OnExit() => true;

  private IEnumerable<TPS.RunTime.BeUnit> GetShieldOwner()
  {
    if (this.BeUnit?.Value != null)
      yield return this.BeUnit.Value;
    if (this.BeUnitList?.Value != null)
    {
      foreach (TPS.RunTime.BeUnit beUnit in this.BeUnitList.Value)
        yield return beUnit;
    }
  }
}

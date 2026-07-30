// Decompiled with JetBrains decompiler
// Type: CommonGetUnitByRuleComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using TPS.RunTime;

using Utility = TPS.RunTime.Utility;

#nullable disable
public class CommonGetUnitByRuleComponent : CommonComponentBase
{
  public CommonGetUnitByRuleComponent.Rule m_RuleType;
  public SharedPBeUnit R_BeUnit;
  public SharedPBeUnitList R_BeUnitList;
  private BeUnit _beUnit;

  public override void EditorInit()
  {
    this.R_BeUnit = SharedPBeUnit.Acquire();
    this.R_BeUnitList = SharedPBeUnitList.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.R_BeUnit?.SafeSetReferenceID(uid);
    this.R_BeUnitList?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonGetUnitByRuleComponent unitByRuleComponent = ReferencePool.Acquire<CommonGetUnitByRuleComponent>();
    unitByRuleComponent.m_RuleType = this.m_RuleType;
    unitByRuleComponent.R_BeUnit = this.R_BeUnit?.Copy();
    unitByRuleComponent.R_BeUnitList = this.R_BeUnitList?.Copy();
    return (IComponent) unitByRuleComponent;
  }

  public override void Clear()
  {
    SharedPBeUnit rBeUnit = this.R_BeUnit;
    if (rBeUnit != null)
      ((IReference) rBeUnit).Release();
    SharedPBeUnitList rBeUnitList = this.R_BeUnitList;
    if (rBeUnitList == null)
      return;
    ((IReference) rBeUnitList).Release();
  }

  public override bool OnEnter()
  {
    List<BeUnit> list = new List<BeUnit>();
    this._beUnit = !(this.Self is BuffUnit self) ? this.Caster : self.Target.GetBeUnit();
    switch (this.m_RuleType)
    {
      case CommonGetUnitByRuleComponent.Rule.Afk炮台同类:
        Utility.GetUnitListBySameAllUnitAfkGroup(list, this._beUnit);
        this.R_BeUnitList.SetValue(list);
        break;
      case CommonGetUnitByRuleComponent.Rule.所有Afk炮台:
        Utility.GetUnitListByAllAfkTower(list);
        this.R_BeUnitList.SetValue(list);
        break;
    }
    if (list.Count > 0)
      this.R_BeUnit?.SetValue(list[0]);
    return true;
  }

  public enum Rule : byte
  {
    Afk炮台同类,
    所有Afk炮台,
  }
}

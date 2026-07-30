// Decompiled with JetBrains decompiler
// Type: CommonGetUnitByIDComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using TPS.RunTime;

using Utility = TPS.RunTime.Utility;

#nullable disable
public class CommonGetUnitByIDComponent : CommonComponentBase
{
  public SharedPInt m_TargetExcelID;
  public SharedPBool ReverseFind;
  public SharedPBool CreateByMySelf;
  public SharedPBool IsLevelID;
  public SharedPBeUnit R_BeUnit;
  public SharedPBeUnitList R_BeUnitList;

  public override void EditorInit()
  {
    this.m_TargetExcelID = SharedPInt.Acquire();
    this.R_BeUnit = SharedPBeUnit.Acquire();
    this.R_BeUnitList = SharedPBeUnitList.Acquire();
    this.CreateByMySelf = SharedPBool.Acquire();
    this.ReverseFind = SharedPBool.Acquire();
    this.IsLevelID = SharedPBool.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.m_TargetExcelID?.SafeSetReferenceID(uid);
    this.R_BeUnit?.SafeSetReferenceID(uid);
    this.R_BeUnitList?.SafeSetReferenceID(uid);
    this.IsLevelID?.SafeSetReferenceID(uid);
    this.ReverseFind?.SafeSetReferenceID(uid);
    this.CreateByMySelf?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonGetUnitByIDComponent unitByIdComponent = ReferencePool.Acquire<CommonGetUnitByIDComponent>();
    unitByIdComponent.m_TargetExcelID = this.m_TargetExcelID?.Copy();
    unitByIdComponent.R_BeUnit = this.R_BeUnit?.Copy();
    unitByIdComponent.R_BeUnitList = this.R_BeUnitList?.Copy();
    unitByIdComponent.IsLevelID = this.IsLevelID?.Copy();
    unitByIdComponent.ReverseFind = this.ReverseFind?.Copy();
    unitByIdComponent.CreateByMySelf = this.CreateByMySelf?.Copy();
    return (IComponent) unitByIdComponent;
  }

  public override void Clear()
  {
    SharedPInt targetExcelId = this.m_TargetExcelID;
    if (targetExcelId != null)
      ((IReference) targetExcelId).Release();
    SharedPBeUnit rBeUnit = this.R_BeUnit;
    if (rBeUnit != null)
      ((IReference) rBeUnit).Release();
    SharedPBeUnitList rBeUnitList = this.R_BeUnitList;
    if (rBeUnitList != null)
      ((IReference) rBeUnitList).Release();
    SharedPBool isLevelId = this.IsLevelID;
    if (isLevelId != null)
      ((IReference) isLevelId).Release();
    SharedPBool reverseFind = this.ReverseFind;
    if (reverseFind != null)
      ((IReference) reverseFind).Release();
    SharedPBool createByMySelf = this.CreateByMySelf;
    if (createByMySelf == null)
      return;
    ((IReference) createByMySelf).Release();
  }

  public override bool OnEnter()
  {
    SharedPInt targetExcelId = this.m_TargetExcelID;
    int num1 = targetExcelId != null ? targetExcelId.GetValue() : 0;
    if (num1 == 0)
      return false;
    SharedPBool isLevelId = this.IsLevelID;
    bool flag1 = isLevelId != null && isLevelId.Value;
    SharedPBool reverseFind = this.ReverseFind;
    bool flag2 = reverseFind != null && reverseFind.Value;
    if (this.R_BeUnitList != null)
    {
      List<BeUnit> beUnitList1 = new List<BeUnit>();
      if (flag1)
      {
        SharedPBeUnitList rBeUnitList = this.R_BeUnitList;
        List<BeUnit> beUnit = beUnitList1;
        int levelID = num1;
        SharedPBool createByMySelf = this.CreateByMySelf;
        BeUnitQueryFilter filter = BeUnitQueryFilter.Filter(createByMySelf != null && createByMySelf.Value, this.Caster);
        List<BeUnit> beUnitList2 = Utility.GetUnitListByLevelIDInAllUnit(beUnit, levelID, filter) ? beUnitList1 : (List<BeUnit>) null;
        rBeUnitList.SetValue(beUnitList2);
      }
      else
      {
        SharedPBeUnitList rBeUnitList = this.R_BeUnitList;
        List<BeUnit> list = beUnitList1;
        int excelID = num1;
        SharedPBool createByMySelf = this.CreateByMySelf;
        BeUnitQueryFilter filter = BeUnitQueryFilter.Filter(createByMySelf != null && createByMySelf.Value, this.Caster);
        List<BeUnit> beUnitList3 = Utility.GetUnitListByExcelIDInAllUnit(list, excelID, filter) ? beUnitList1 : (List<BeUnit>) null;
        rBeUnitList.SetValue(beUnitList3);
      }
    }
    SharedPBeUnit rBeUnit = this.R_BeUnit;
    if (rBeUnit != null)
    {
      BeUnit beUnit;
      if (!flag1)
      {
        int excelID = num1;
        BeUnit caster = this.Caster;
        int num2 = flag2 ? 1 : 0;
        SharedPBool createByMySelf = this.CreateByMySelf;
        int num3 = createByMySelf != null ? (createByMySelf.Value ? 1 : 0) : 0;
        BeUnitQueryFilter filter = BeUnitQueryFilter.Filter(caster, num2 != 0, num3 != 0);
        beUnit = Utility.GetUnitByExcelIDInAllUnit(excelID, filter);
      }
      else
      {
        int levelID = num1;
        BeUnit caster = this.Caster;
        int num4 = flag2 ? 1 : 0;
        SharedPBool createByMySelf = this.CreateByMySelf;
        int num5 = createByMySelf != null ? (createByMySelf.Value ? 1 : 0) : 0;
        BeUnitQueryFilter filter = BeUnitQueryFilter.Filter(caster, num4 != 0, num5 != 0);
        beUnit = Utility.GetUnitByLevelIDInAllUnit(levelID, filter);
      }
      rBeUnit.SetValue(beUnit);
    }
    return true;
  }
}

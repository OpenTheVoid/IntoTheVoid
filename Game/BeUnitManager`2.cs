// Decompiled with JetBrains decompiler
// Type: BeUnitManager`2
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPS.RunTime;

#nullable disable
public class BeUnitManager<T1, T2> : BaseUnitManager<T1, T2>
  where T1 : BeUnit
  where T2 : class, new()
{
  private List<BeUnit> _allBeUnit;

  public bool GetBeUnitListByExcelID(List<BeUnit> list, int excelID, BeUnitQueryFilter filter)
  {
    bool unitListByExcelId = false;
    for (int index = 0; index < this.AllUnit.Count; ++index)
    {
      T1 unit = this.AllUnit[index];
      if (unit.ExcelID == excelID && filter.Matches((BeUnit) unit))
      {
        unitListByExcelId = true;
        list.Add((BeUnit) unit);
      }
    }
    return unitListByExcelId;
  }

  public List<BeUnit> GetBeUnitListByExcelID(int excelID, bool ignoreDead)
  {
    List<BeUnit> unitListByExcelId = new List<BeUnit>();
    for (int index = 0; index < this.AllUnit.Count; ++index)
    {
      T1 obj = this.AllUnit[index];
      if (obj.ExcelID == excelID)
      {
        if (ignoreDead)
        {
          if (!obj.IsDead && obj.isReadyInit)
            unitListByExcelId.Add((BeUnit) this.AllUnit[index]);
        }
        else
          unitListByExcelId.Add((BeUnit) this.AllUnit[index]);
      }
    }
    return unitListByExcelId;
  }

  public override void Init()
  {
    this._allBeUnit = new List<BeUnit>();
    base.Init();
  }

  protected override void OnExit()
  {
    this.RemoveUpdateEvent();
    this.RemoveAllUnit();
    this.ClearAll();
    this.DataBaseGroup?.Unload();
  }

  protected override void AddUnit(T1 unit)
  {
    base.AddUnit(unit);
    this._allBeUnit.Add((BeUnit) unit);
  }

  public override void RemoveUnit(T1 unit)
  {
    this._allBeUnit.Remove((BeUnit) unit);
    base.RemoveUnit(unit);
  }

  protected override void Clear()
  {
    this._allBeUnit?.Clear();
    base.Clear();
  }

  public IReadOnlyList<BeUnit> GetAllUnitAsBeUnit() => (IReadOnlyList<BeUnit>) this._allBeUnit;
}

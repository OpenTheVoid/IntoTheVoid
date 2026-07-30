// Decompiled with JetBrains decompiler
// Type: BaseUnitManager`2
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.Battle;

#nullable disable
public class BaseUnitManager<T1, T2> : BattleSingletonBase<T2>
  where T1 : BaseUnit
  where T2 : class, new()
{
  protected List<T1> AllUnit;
  protected Dictionary<int, T1> BeUnitDic;
  protected Dictionary<int, List<T1>> BeUnitDicByExcelID;
  private List<float> m_DeadTimer;
  private List<int> m_DeadUnit;
  protected List<int> m_DestroyUnit;
  private List<float> m_DestroyTimer;
  private List<T1> m_ReleaseList;
  protected ScriptableObjectGroup<int, DDataBase> DataBaseGroup;
  private bool updateEvent;

  public override void Init()
  {
    this.BeUnitDic = new Dictionary<int, T1>();
    this.AllUnit = new List<T1>();
    this.BeUnitDicByExcelID = new Dictionary<int, List<T1>>();
    this.m_DeadUnit = new List<int>();
    this.m_DeadTimer = new List<float>();
    this.m_DestroyUnit = new List<int>();
    this.m_DestroyTimer = new List<float>();
    this.m_ReleaseList = new List<T1>();
    base.Init();
  }

  public override void OnEnter() => this.AddUpdateEvent();

  protected void AddUpdateEvent()
  {
    if (this.updateEvent)
      return;
    this.updateEvent = true;
    this.AddEvent();
  }

  protected virtual void AddEvent()
  {
    GameGlobalManager.s_OnApplicationUpdate += new Action<float>(this.Update);
    GameGlobalManager.s_OnApplicationLateUpdate += new Action<float>(this.LateUpdate);
  }

  protected void RemoveUpdateEvent()
  {
    if (!this.updateEvent)
      return;
    this.RemoveEvent();
    this.updateEvent = false;
  }

  protected virtual void RemoveEvent()
  {
    GameGlobalManager.s_OnApplicationUpdate -= new Action<float>(this.Update);
    GameGlobalManager.s_OnApplicationLateUpdate -= new Action<float>(this.LateUpdate);
  }

  protected override void OnExit()
  {
    this.RemoveUpdateEvent();
    this.RemoveAllUnit();
    this.ClearAll();
    this.DataBaseGroup?.Unload();
  }

  protected virtual void RemoveAllUnit()
  {
    if (this.AllUnit == null)
      return;
    for (int index = this.AllUnit.Count - 1; index >= 0; --index)
      this.Remove(this.AllUnit[index]);
  }

  public override void UnInit()
  {
    this.ClearAllAndSetNull();
    base.UnInit();
  }

  protected virtual TK Create<TK>(int excelID) where TK : T1, new()
  {
    TK data = new TK();
    this.InitData<TK>(excelID, data);
    return data;
  }

  protected void InitData<TK>(int excelID, TK data) where TK : T1, new()
  {
    data.ExcelID = excelID;
    data.UID = GlobalConfig.GetUid();
    this.AddUnit((T1) data);
  }

  protected virtual void AddUnit(T1 unit)
  {
    this.BeUnitDic[unit.UID] = unit;
    this.AllUnit.Add(unit);
    List<T1> objList1;
    if (this.BeUnitDicByExcelID.TryGetValue(unit.ExcelID, out objList1))
    {
      objList1.Add(unit);
    }
    else
    {
      List<T1> objList2 = new List<T1>() { unit };
      this.BeUnitDicByExcelID[unit.ExcelID] = objList2;
    }
  }

  public virtual void RemoveUnit(T1 unit)
  {
    if (this.AllUnit.Contains(unit))
      this.AllUnit.Remove(unit);
    List<T1> objList;
    if (this.BeUnitDicByExcelID.TryGetValue(unit.ExcelID, out objList))
      objList.Remove(unit);
    this.BeUnitDic.Remove(unit.UID);
  }

  protected void ClearAllAndSetNull()
  {
    this.ClearAll();
    this.AllUnit = (List<T1>) null;
    this.BeUnitDic = (Dictionary<int, T1>) null;
    this.BeUnitDicByExcelID = (Dictionary<int, List<T1>>) null;
    this.m_DeadTimer = (List<float>) null;
    this.m_DeadUnit = (List<int>) null;
    this.m_DestroyUnit = (List<int>) null;
    this.m_DestroyTimer = (List<float>) null;
    this.m_ReleaseList = (List<T1>) null;
  }

  protected void ClearAll()
  {
    this.Clear();
    this.ClearOther();
  }

  protected virtual void Clear()
  {
    this.AllUnit?.Clear();
    this.BeUnitDic?.Clear();
    this.BeUnitDicByExcelID?.Clear();
  }

  protected virtual void ClearOther()
  {
    this.m_DeadUnit?.Clear();
    this.m_DeadTimer?.Clear();
    this.m_DestroyUnit?.Clear();
    this.m_DestroyTimer?.Clear();
    this.m_ReleaseList?.Clear();
  }

  public T1 GetUnit(int uid)
  {
    return CollectionExtensions.GetValueOrDefault<int, T1>((IReadOnlyDictionary<int, T1>) this.BeUnitDic, uid);
  }

  public virtual T1 GetUnitByExcelID(int excelID, bool reverse = false)
  {
    List<T1> objList;
    if (!this.BeUnitDicByExcelID.TryGetValue(excelID, out objList))
      return default (T1);
    if (objList.Count > 0)
    {
      if (reverse)
      {
        int index = objList.Count - 1;
        if (index >= 0)
          return objList[index];
      }
      else
      {
        int index = 0;
        if (index < objList.Count)
          return objList[index];
      }
    }
    return default (T1);
  }

  public T1 GetUnitByExcelID(int excelID, BeUnitQueryFilter filter)
  {
    List<T1> objList;
    if (!this.BeUnitDicByExcelID.TryGetValue(excelID, out objList))
      return default (T1);
    if (objList.Count > 0)
    {
      if (filter.Reverse)
      {
        for (int index = objList.Count - 1; index >= 0; --index)
        {
          T1 unitByExcelId = objList[index];
          if (unitByExcelId is BeUnit unit && filter.Matches(unit))
            return unitByExcelId;
        }
      }
      else
      {
        for (int index = 0; index < objList.Count; ++index)
        {
          T1 unitByExcelId = objList[index];
          if (unitByExcelId is BeUnit unit && filter.Matches(unit))
            return unitByExcelId;
        }
      }
    }
    return default (T1);
  }

  public T1 GetUnitByCreator(int excelID, BeUnit creator)
  {
    if (creator == null)
      return default (T1);
    List<T1> objList;
    if (this.BeUnitDicByExcelID.TryGetValue(excelID, out objList))
    {
      foreach (T1 unitByCreator in objList)
      {
        if (unitByCreator.OriginalCreator == creator)
          return unitByCreator;
      }
    }
    return default (T1);
  }

  public int GetUnitListCountByExcelID(int excelID)
  {
    int listCountByExcelId = 0;
    List<T1> objList;
    if (this.BeUnitDicByExcelID.TryGetValue(excelID, out objList))
      listCountByExcelId = objList.Count;
    return listCountByExcelId;
  }

  public List<T1> GetUnitListByExcelID(int excelID)
  {
    return CollectionExtensions.GetValueOrDefault<int, List<T1>>((IReadOnlyDictionary<int, List<T1>>) this.BeUnitDicByExcelID, excelID);
  }

  public void ClearAllUnit() => this.AllUnit?.Clear();

  public IReadOnlyList<T1> GetAllUnit() => (IReadOnlyList<T1>) this.AllUnit;

  public List<int> GetDeadUnit() => this.m_DeadUnit;

  public List<float> GetDeadUnitTimer() => this.m_DeadTimer;

  public List<int> GetDestroyUnit() => this.m_DestroyUnit;

  public List<float> GetDestroyUnitTimer() => this.m_DestroyTimer;

  public List<T1> GetReleaseList() => this.m_ReleaseList;

  public Dictionary<int, T1> GetAllUnitDic() => this.BeUnitDic;

  protected virtual void LogicUpdate(float timer)
  {
    timer *= GameGlobalManager.GlobalTimeScale;
    if (this.AllUnit == null)
      return;
    for (int index = 0; index < this.AllUnit.Count; ++index)
    {
      T1 obj = this.AllUnit[index];
      if ((object) obj != null && obj.isReadyInit)
        obj.LogicUpdate(timer);
    }
  }

  protected virtual void Update(float timer)
  {
    if (this.AllUnit == null)
      return;
    for (int index = 0; index < this.AllUnit.Count; ++index)
    {
      T1 obj = this.AllUnit[index];
      if ((object) obj != null && obj.isReadyInit)
        obj.Update(timer);
    }
  }

  protected virtual void Remove(T1 beUnit)
  {
    if ((object) beUnit == null)
      return;
    beUnit.OnDestroy();
    this.RemoveUnit(beUnit);
  }

  protected virtual void LateUpdate(float timer)
  {
    if (this.AllUnit == null)
      return;
    this.BeUnitLateUpdate(timer);
    this.DataBaseGroup?.Update();
  }

  protected virtual void LateUpdateEnd(float timer)
  {
  }

  private void BeUnitLateUpdate(float timer)
  {
    for (int index = 0; index < this.AllUnit.Count; ++index)
    {
      T1 obj = this.AllUnit[index];
      if ((object) obj != null && obj.isReadyInit)
        obj.LateUpdate(timer);
    }
  }

  public IEnumerable<T1> EnumerateAllUnits() => (IEnumerable<T1>) this.AllUnit;

  public int AllUnitsCount() => this.AllUnit.Count;
}

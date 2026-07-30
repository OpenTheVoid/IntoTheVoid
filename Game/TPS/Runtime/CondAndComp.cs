// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.CondAndComp
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Pool;
using System;
using Unity.Profiling;

#nullable disable
namespace TPS.RunTime;

public class CondAndComp : IPoolable
{
  private static readonly ProfilerMarker s_PreparePerfMarker2 = new ProfilerMarker("NewCondAndComp.Copy");
  private int _ownerUID;
  private ConditionsChecker condtion;
  private static readonly ProfilerMarker s_PreparePerfMarker = new ProfilerMarker("NewComponentInvoke");

  private CondAndComp OriginCondAndComp { get; set; }

  private bool m_initFunc { get; set; }

  public static CondAndComp Acquire() => DataHelper.GetCondAndComp();

  public static void Release(CondAndComp condAndComp)
  {
    if (condAndComp == null)
      return;
    DataHelper.ReleaseCondAndComp(condAndComp);
  }

  public void OnSpawn()
  {
    this.m_initFunc = false;
    this.index = 0;
    this.count = 0;
    this.condtion = (ConditionsChecker) null;
    this.FuncList = (IComponent[]) null;
  }

  public void OnDespawn() => this.Clear();

  public void OnDestroy()
  {
  }

  public bool IsInPool { get; set; }

  public CondAndComp Copy()
  {
    using (CondAndComp.s_PreparePerfMarker2.Auto())
    {
      CondAndComp condAndComp = CondAndComp.Acquire();
      condAndComp.m_initFunc = false;
      condAndComp.index = this.index;
      condAndComp.OriginCondAndComp = this;
      condAndComp.condtion = this.condtion?.Copy();
      condAndComp.FuncList = (IComponent[]) null;
      condAndComp.count = this.count;
      return condAndComp;
    }
  }

  public void OnConditionAwake(int uid, BaseUnit beUnit) => this.condtion?.OnAwake(uid, beUnit);

  public void OnFuncAwake(int uid, int excelID, ComponentType type)
  {
    this._ownerUID = uid;
    for (int index = 0; index < this.FuncList.Length; ++index)
    {
      IComponent func = this.FuncList[index];
      if (func != null)
      {
        func.Type = type;
        func.UID = uid;
        func.OwnerExcelID = excelID;
        if (!func.IsStateless)
          func.OnAwake(uid);
      }
    }
    this.m_initFunc = true;
  }

  public void OnExit()
  {
    if (this.FuncList == null)
      return;
    for (int index = 0; index < this.FuncList.Length; ++index)
    {
      IComponent func = this.FuncList[index];
      if (func != null)
      {
        if (func.IsStateless)
        {
          if (this._ownerUID != 0)
            func.OnRuntimeExit(this._ownerUID);
        }
        else if (func.UID != 0)
          func.OnExit();
      }
    }
  }

  public IComponent[] FuncList { get; private set; }

  private int count { get; set; }

  private int index { get; set; }

  public void Init(ConditionsChecker cond, int funcCount)
  {
    this.condtion = cond;
    this.FuncList = GameFramework.Pool.ArrayPool<IComponent>.Shared.Rent(funcCount);
    this.count = funcCount;
    this.index = 0;
  }

  public void Add(IComponent func)
  {
    this.FuncList[this.index] = func;
    ++this.index;
  }

  public bool InvokeOnEnter(BaseUnit baseUnit, ComponentType type)
  {
    if (this.condtion == null || !this.condtion.Invoke(baseUnit))
      return false;
    if (!this.m_initFunc)
    {
      this.CopyFunc();
      this.OnFuncAwake(baseUnit.UID, baseUnit.ExcelID, type);
    }
    if (this.FuncList != null)
    {
      using (CondAndComp.s_PreparePerfMarker.Auto())
      {
        for (int index = 0; index < this.count; ++index)
        {
          if (baseUnit.isDestroyed)
            return false;
          IComponent func = this.FuncList[index];
          if (func != null)
          {
            if (func.IsStateless)
              func.OnEnter(baseUnit);
            else
              func.OnEnter();
          }
        }
      }
    }
    return true;
  }

  public bool InvokeOnEnter(BaseUnit baseUnit, ComponentType type, Action<bool> onComplete)
  {
    if (this.condtion != null && this.condtion.Invoke(baseUnit))
    {
      if (!this.m_initFunc)
      {
        this.CopyFunc();
        this.OnFuncAwake(baseUnit.UID, baseUnit.ExcelID, type);
      }
      if (this.FuncList != null)
      {
        using (CondAndComp.s_PreparePerfMarker.Auto())
        {
          for (int index = 0; index < this.FuncList.Length; ++index)
          {
            IComponent func = this.FuncList[index];
            if (func != null)
            {
              if (func.IsStateless)
                func.OnEnter(baseUnit);
              else
                func.OnEnter();
            }
          }
        }
      }
      if (onComplete != null)
        onComplete(true);
    }
    else if (onComplete != null)
      onComplete(false);
    return true;
  }

  private void CopyFunc()
  {
    this.FuncList = GameFramework.Pool.ArrayPool<IComponent>.Shared.Rent(this.count);
    for (int index = 0; index < this.count; ++index)
    {
      IComponent func = this.OriginCondAndComp.FuncList[index];
      this.FuncList[index] = func == null ? (IComponent) null : (!func.IsStateless ? func.Copy() : func);
    }
  }

  public void Clear()
  {
    this.condtion?.Release();
    this.condtion = (ConditionsChecker) null;
    if (this.FuncList != null)
    {
      for (int index = 0; index < this.FuncList.Length; ++index)
      {
        IComponent func = this.FuncList[index];
        if (func != null)
        {
          if (!func.IsStateless)
            ((IReference) func).Release();
          this.FuncList[index] = (IComponent) null;
        }
      }
      GameFramework.Pool.ArrayPool<IComponent>.Shared.Return(this.FuncList, true);
      this.FuncList = (IComponent[]) null;
    }
    this.count = 0;
    this.index = 0;
    this.m_initFunc = false;
    this.OriginCondAndComp = (CondAndComp) null;
  }
}

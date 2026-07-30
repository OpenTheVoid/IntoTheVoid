// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.ContextManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using TPS.RunTime.Skill;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Battle;

public class ContextManager : BattleSingletonBase<ContextManager>
{
  private Dictionary<int, ContextData> _allContextDic;
  private Dictionary<int, float> _lastAccessTimeDic;
  private float _lastCleanupTime;
  private const float CLEANUP_INTERVAL = 30f;
  private const float MAX_UNUSED_TIME = 10f;
  private Dictionary<int, int> _referenceCountDic;

  public override void Init()
  {
    this._allContextDic = new Dictionary<int, ContextData>();
    this._lastAccessTimeDic = new Dictionary<int, float>();
    this._referenceCountDic = new Dictionary<int, int>();
    this._lastCleanupTime = Time.realtimeSinceStartup;
  }

  public override void OnEnter()
  {
    this._allContextDic.Clear();
    this._lastAccessTimeDic.Clear();
    this._referenceCountDic.Clear();
    this._lastCleanupTime = Time.realtimeSinceStartup;
  }

  protected override void OnExit()
  {
    foreach (KeyValuePair<int, ContextData> keyValuePair in this._allContextDic)
      ((IReference) keyValuePair.Value).Release();
    this._allContextDic?.Clear();
    this._lastAccessTimeDic?.Clear();
    this._referenceCountDic?.Clear();
  }

  private void IncrementReferenceCount(int uid)
  {
    int num;
    if (!this._referenceCountDic.TryGetValue(uid, out num))
      num = 0;
    this._referenceCountDic[uid] = num + 1;
  }

  private void DecrementReferenceCount(int uid)
  {
    int num;
    if (!this._referenceCountDic.TryGetValue(uid, out num) || num <= 0)
      return;
    this._referenceCountDic[uid] = num - 1;
  }

  public void Update()
  {
    float realtimeSinceStartup = Time.realtimeSinceStartup;
    if ((double) realtimeSinceStartup - (double) this._lastCleanupTime <= 30.0)
      return;
    this.CleanupUnusedContextData();
    this._lastCleanupTime = realtimeSinceStartup;
  }

  private void CleanupUnusedContextData()
  {
    float realtimeSinceStartup = Time.realtimeSinceStartup;
    List<int> intList = new List<int>();
    foreach (KeyValuePair<int, float> keyValuePair in this._lastAccessTimeDic)
    {
      int key = keyValuePair.Key;
      int num;
      ContextData reference;
      if ((double) realtimeSinceStartup - (double) keyValuePair.Value > 10.0 && this._referenceCountDic.TryGetValue(key, out num) && num <= 0 && this._allContextDic.TryGetValue(key, out reference))
      {
        ContextData previous = reference.Previous;
        ContextData next = reference.Next;
        if (previous != null && previous.Next == reference)
          previous.Next = (ContextData) null;
        if (next != null && next.Previous == reference)
          next.Previous = (ContextData) null;
        ((IReference) reference).Release();
        intList.Add(key);
        if (previous != null)
          this.DecrementReferenceCount(previous.Uid);
      }
    }
    int count = intList.Count;
    if (count <= 0)
      return;
    for (int index = 0; index < count; ++index)
    {
      int key = intList[index];
      this._allContextDic.Remove(key);
      this._lastAccessTimeDic.Remove(key);
      this._referenceCountDic.Remove(key);
    }
  }

  private void UpdateAccessTime(int uid)
  {
    this._lastAccessTimeDic[uid] = Time.realtimeSinceStartup;
  }

  public void CreateBuff(ContextType etype, BaseUnit curUnit, BaseUnit nextUnit)
  {
    if (etype == ContextType.NULL || etype == ContextType.ENVIRONMENT)
      return;
    ContextData newNode1;
    if (!this._allContextDic.TryGetValue(curUnit.UID, out newNode1))
    {
      switch (etype)
      {
        case ContextType.SKILL:
          newNode1 = (ContextData) ReferencePool.Acquire<SkillContextData>();
          break;
        case ContextType.BUFF:
          newNode1 = (ContextData) ReferencePool.Acquire<BuffContextData>();
          break;
        case ContextType.ENTITY:
          newNode1 = (ContextData) ReferencePool.Acquire<EntityContextData>();
          break;
      }
    }
    if (newNode1 == null)
      return;
    newNode1.Init(curUnit.UID);
    this.UpdateAccessTime(curUnit.UID);
    BuffContextData newNode2 = ReferencePool.Acquire<BuffContextData>();
    newNode2.Init(nextUnit.UID);
    this.UpdateAccessTime(nextUnit.UID);
    Context reference = ReferencePool.Acquire<Context>();
    reference.Append(newNode1);
    reference.Append((ContextData) newNode2);
    ((IReference) reference).Release();
    this._allContextDic[newNode1.Uid] = newNode1;
    this._allContextDic[newNode2.Uid] = (ContextData) newNode2;
    this.IncrementReferenceCount(newNode1.Uid);
    this.IncrementReferenceCount(newNode2.Uid);
  }

  public void CreateEntity(ContextType etype, BaseUnit curUnit, BaseUnit nextUnit)
  {
    if (etype == ContextType.NULL || etype == ContextType.ENVIRONMENT)
      return;
    ContextData newNode1 = (ContextData) ReferencePool.Acquire<EntityContextData>();
    newNode1.Init(nextUnit.UID);
    this.UpdateAccessTime(nextUnit.UID);
    ContextData newNode2;
    if (!this._allContextDic.TryGetValue(curUnit.UID, out newNode2))
    {
      switch (etype)
      {
        case ContextType.SKILL:
          newNode2 = (ContextData) ReferencePool.Acquire<SkillContextData>();
          break;
        case ContextType.BUFF:
          newNode2 = (ContextData) ReferencePool.Acquire<BuffContextData>();
          break;
        case ContextType.ENTITY:
          newNode2 = (ContextData) ReferencePool.Acquire<EntityContextData>();
          break;
      }
    }
    if (newNode2 != null)
    {
      newNode2.Init(curUnit.UID);
      this.UpdateAccessTime(curUnit.UID);
      Context reference = ReferencePool.Acquire<Context>();
      reference.Append(newNode2);
      reference.Append(newNode1);
      ((IReference) reference).Release();
      this._allContextDic[newNode2.Uid] = newNode2;
      this.IncrementReferenceCount(newNode2.Uid);
    }
    this._allContextDic[newNode1.Uid] = newNode1;
    this.IncrementReferenceCount(newNode1.Uid);
  }

  public bool BuffTryGetSkillData(BuffUnit beBuff, out SkillUnitBase skillUnit)
  {
    BaseUnit contextUnit;
    if (this.TryGetLatestContext((BaseUnit) beBuff, ContextType.SKILL, out contextUnit))
    {
      skillUnit = (SkillUnitBase) contextUnit;
      if (contextUnit != null)
        this.UpdateAccessTime(contextUnit.UID);
      return true;
    }
    skillUnit = (SkillUnitBase) null;
    return false;
  }

  public bool TryGetSkillData(EntityUnit beEntity, out SkillUnitBase skillUnit)
  {
    BaseUnit contextUnit;
    if (this.TryGetLatestContext((BaseUnit) beEntity, ContextType.SKILL, out contextUnit))
    {
      skillUnit = (SkillUnitBase) contextUnit;
      if (contextUnit != null)
        this.UpdateAccessTime(contextUnit.UID);
      return true;
    }
    skillUnit = (SkillUnitBase) null;
    return false;
  }

  public bool TryGetRootBuff(BaseUnit unit, out BuffUnit buff)
  {
    BaseUnit contextUnit;
    if (this.TryGetRootContext(unit, ContextType.BUFF, out contextUnit))
    {
      buff = (BuffUnit) contextUnit;
      if (contextUnit != null)
        this.UpdateAccessTime(contextUnit.UID);
      return true;
    }
    buff = (BuffUnit) null;
    return false;
  }

  public IEnumerable<int> EnumerateParentExcelID(BaseUnit baseUnit)
  {
    ContextData contextData;
    if (this._allContextDic.TryGetValue(baseUnit.UID, out contextData))
    {
      for (ContextData previous = contextData.Previous; previous != null; previous = previous.Previous)
        yield return previous.GetExcelID();
    }
  }

  public void GetParentExcelIDs(BaseUnit baseUnit, List<int> results)
  {
    if (results == null)
      return;
    results.Clear();
    ContextData contextData;
    if (baseUnit == null || !this._allContextDic.TryGetValue(baseUnit.UID, out contextData))
      return;
    this.UpdateAccessTime(baseUnit.UID);
    for (ContextData previous = contextData.Previous; previous != null; previous = previous.Previous)
    {
      int excelId = previous.GetExcelID();
      if (excelId > 0)
        results.Add(excelId);
    }
  }

  private bool TryGetRootContext(
    BaseUnit baseUnit,
    ContextType contextType,
    out BaseUnit contextUnit)
  {
    contextUnit = (BaseUnit) null;
    ContextData contextData;
    if (baseUnit == null || !this._allContextDic.TryGetValue(baseUnit.UID, out contextData))
      return false;
    for (ContextData previous = contextData.Previous; previous != null; previous = previous.Previous)
    {
      if (previous.CType == contextType)
        contextUnit = previous.beUnit;
    }
    return contextUnit != null;
  }

  private bool TryGetLatestContext(
    BaseUnit baseUnit,
    ContextType contextType,
    out BaseUnit contextUnit)
  {
    contextUnit = (BaseUnit) null;
    ContextData contextData;
    if (baseUnit == null || !this._allContextDic.TryGetValue(baseUnit.UID, out contextData))
      return false;
    this.UpdateAccessTime(baseUnit.UID);
    for (ContextData previous = contextData.Previous; previous != null; previous = previous.Previous)
    {
      if (previous.CType == contextType)
      {
        contextUnit = previous.beUnit;
        return true;
      }
    }
    return false;
  }

  public void ReleaseContextData(BaseUnit baseUnit)
  {
    if (baseUnit == null)
      return;
    int uid = baseUnit.UID;
    this.DecrementReferenceCount(uid);
    this.TryReleaseRecursively(uid);
  }

  private void TryReleaseRecursively(int uid)
  {
    ContextData reference;
    int num;
    ContextData previous;
    for (; this._allContextDic.TryGetValue(uid, out reference) && (!this._referenceCountDic.TryGetValue(uid, out num) || num <= 0); uid = previous.Uid)
    {
      previous = reference.Previous;
      ContextData next = reference.Next;
      if (previous != null && previous.Next == reference)
        previous.Next = (ContextData) null;
      if (next != null && next.Previous == reference)
        next.Previous = (ContextData) null;
      this._allContextDic.Remove(uid);
      this._lastAccessTimeDic.Remove(uid);
      this._referenceCountDic.Remove(uid);
      ((IReference) reference).Release();
      if (previous == null)
        break;
      this.DecrementReferenceCount(previous.Uid);
    }
  }
}

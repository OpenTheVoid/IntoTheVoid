// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EntityEventTriggerBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace TPS.RunTime;

public class EntityEventTriggerBase : EventTriggerBase
{
  public static int EntityTriggerTypeCount => 28;

  public static int EntitySubTriggerTypeCount => 68;

  public static EntityEventTriggerBase Acquire() => DataHelper.GetEntityEventTrigger();

  public void Release() => DataHelper.ReleaseEntityEventTrigger(this);

  public bool ContainsTrigger(int excelID, int iType)
  {
    return DataEventSubscriptionManager.GetEntityTriggerSubscription(excelID, iType);
  }

  public bool ContainsSubTrigger(int excelID, int iType)
  {
    return DataEventSubscriptionManager.GetEntitySubTriggerSubscription(excelID, iType);
  }

  public void AddTriggerEvent(int excelID, int iType, CondAndComp condAndComp)
  {
    this.GetOrCreateTriggerList(iType).Add(condAndComp);
    DataEventSubscriptionManager.SetEntityTriggerSubscription(excelID, iType, true);
  }

  public void Sub_AddTriggerEvent(int excelID, int iType, CondAndComp condAndComp)
  {
    this.GetOrCreateTriggerList(iType, true).Add(condAndComp);
    DataEventSubscriptionManager.SetEntitySubTriggerSubscription(excelID, iType, true);
  }

  public bool TriggerEvent(EntityTriggerType eType, EntityUnit entityUnit)
  {
    int num = (int) eType;
    if (this.TriggerDic == null)
      return this.ProgressHelper(entityUnit, num);
    if (!this.ContainsTrigger(entityUnit.ExcelID, num))
      return false;
    FastList<CondAndComp> self;
    return !this.TriggerDic.TryGetValue(num, out self) ? this.ProgressHelper(entityUnit, num) : self.Invoke((BaseUnit) entityUnit, ComponentType.Entity);
  }

  private bool ProgressHelper(EntityUnit entityUnit, int iType, Action<bool> onInteract = null)
  {
    EventTriggerBase entityHelper = DataHelper.GetEntityHelper(entityUnit.ExcelID);
    if (entityHelper == null || !this.ContainsTrigger(entityUnit.ExcelID, iType))
      return false;
    FastList<CondAndComp> fastList = entityHelper.TriggerDic[iType];
    if (fastList.Count == 0)
      return false;
    for (int index = 0; index < fastList.Count; ++index)
    {
      CondAndComp condAndComp1 = fastList.Items[index];
      if (condAndComp1 != null)
      {
        CondAndComp condAndComp2 = condAndComp1.Copy();
        this.AddTriggerEvent(entityUnit.ExcelID, iType, condAndComp2);
        condAndComp2.OnConditionAwake(entityUnit.UID, (BaseUnit) entityUnit);
        condAndComp2.InvokeOnEnter((BaseUnit) entityUnit, ComponentType.Entity, onInteract);
      }
    }
    return true;
  }

  public bool TriggerInteractEvent(EntityUnit entityUnit, Action<bool> onInteract)
  {
    int num = 6;
    if (this.TriggerDic == null)
      return this.ProgressHelper(entityUnit, num, onInteract);
    if (!this.ContainsTrigger(entityUnit.ExcelID, num))
      return false;
    FastList<CondAndComp> fastList;
    if (!this.TriggerDic.TryGetValue(num, out fastList))
      return this.ProgressHelper(entityUnit, num, onInteract);
    fastList.Items.Invoke((BaseUnit) entityUnit, ComponentType.Entity, onInteract);
    return true;
  }

  public bool Sub_TriggerEvent(EntitySubTriggerEventType eType, EntityUnit entityUnit)
  {
    int num = (int) eType;
    if (this.SubTriggerDic == null)
      return this.ProgressSubHelper(eType, entityUnit);
    if (!this.ContainsSubTrigger(entityUnit.ExcelID, num))
      return false;
    FastList<CondAndComp> self;
    if (!this.SubTriggerDic.TryGetValue(num, out self))
      return this.ProgressSubHelper(eType, entityUnit);
    self.Invoke((BaseUnit) entityUnit, ComponentType.Entity);
    return true;
  }

  private bool ProgressSubHelper(EntitySubTriggerEventType eType, EntityUnit entityUnit)
  {
    EventTriggerBase entityHelper = DataHelper.GetEntityHelper(entityUnit.ExcelID);
    if (entityHelper == null)
      return false;
    int num = (int) eType;
    if (!this.ContainsSubTrigger(entityUnit.ExcelID, num))
      return false;
    FastList<CondAndComp> fastList = entityHelper.SubTriggerDic[num];
    if (fastList.Count == 0)
      return false;
    for (int index = 0; index < fastList.Count; ++index)
    {
      CondAndComp condAndComp1 = fastList.Items[index];
      if (condAndComp1 != null)
      {
        CondAndComp condAndComp2 = condAndComp1.Copy();
        this.Sub_AddTriggerEvent(entityUnit.ExcelID, (int) eType, condAndComp2);
        condAndComp2.OnConditionAwake(entityUnit.UID, (BaseUnit) entityUnit);
        condAndComp2.InvokeOnEnter((BaseUnit) entityUnit, ComponentType.Entity);
      }
    }
    return true;
  }

  public void UpdatePhysicFlag(EntityUnit beUnit)
  {
    EventTriggerBase entityHelper = DataHelper.GetEntityHelper(beUnit.ExcelID);
    if (entityHelper == null || entityHelper.TriggerDic == null)
      return;
    foreach (KeyValuePair<int, FastList<CondAndComp>> keyValuePair in entityHelper.TriggerDic)
    {
      if (keyValuePair.Value.Count != 0)
        this.SetUpdateFlag(beUnit, keyValuePair.Key);
    }
  }

  public void SetUpdateFlag(EntityUnit beUnit, int triggerType)
  {
    switch (triggerType)
    {
      case 1:
        beUnit.AddStatus(EntityUpdateFlag.TriggerInterval);
        beUnit.AddStatus(EntityUpdateFlag.UpdateInterval);
        break;
      case 2:
        beUnit.AddStatus(EntityUpdateFlag.TriggerEnter);
        break;
      case 4:
        beUnit.AddStatus(EntityUpdateFlag.TriggerExit);
        break;
      case 6:
        beUnit.AddStatus(EntityUpdateFlag.UpdateInteractCd);
        break;
      case 7:
        beUnit.AddStatus(EntityUpdateFlag.TriggerStay);
        break;
      case 9:
        beUnit.AddStatus(EntityUpdateFlag.TriggerEnter);
        break;
      case 10:
        beUnit.AddStatus(EntityUpdateFlag.TriggerStay);
        break;
      case 11:
        beUnit.AddStatus(EntityUpdateFlag.TriggerExit);
        break;
    }
  }

  public void ExecuteDestroyed()
  {
    if (this.TriggerDic != null)
    {
      foreach (KeyValuePair<int, FastList<CondAndComp>> keyValuePair in this.TriggerDic)
      {
        for (int index = 0; index < keyValuePair.Value.Count; ++index)
          keyValuePair.Value.Items[index].OnExit();
      }
    }
    if (this.SubTriggerDic == null)
      return;
    foreach (KeyValuePair<int, FastList<CondAndComp>> keyValuePair in this.SubTriggerDic)
    {
      for (int index = 0; index < keyValuePair.Value.Count; ++index)
        keyValuePair.Value.Items[index].OnExit();
    }
  }
}

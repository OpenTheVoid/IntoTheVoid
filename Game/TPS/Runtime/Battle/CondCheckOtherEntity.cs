// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.CondCheckOtherEntity
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Battle;

public class CondCheckOtherEntity : ConditionBase
{
  public CondCheckOtherEntity.TriggerType ETriggerType;
  public SharedPInt EntityID;

  public override bool OnCondition()
  {
    if (!(this.beUnit is EntityUnit beUnit1))
      return false;
    if (this.EntityID == null)
    {
      LogManager.UnitLogError(this.beUnit, "@策划 获取 EntityID 配置参数错误");
      return false;
    }
    if (this.ETriggerType == CondCheckOtherEntity.TriggerType.OnCollision)
    {
      EventParams.OnCollision onCollision;
      if (!beUnit1.TryGetEventArg<EventParams.OnCollision>(EntityTriggerType.OnCollision, out onCollision))
      {
        LogManager.UnitLogError(this.beUnit, "@策划 获取 EntityTriggerType.OnCollision 参数失败，请检查配置");
        return false;
      }
      bool flag = false;
      foreach (CollisionInfo collisionInfo in onCollision.CollisionCache)
      {
        if (collisionInfo.hitGameObject.TryGetBeUnit() is EntityUnit beUnit2)
          flag |= beUnit2.ExcelID == this.EntityID.Value;
      }
      return flag;
    }
    HashSet<Collider> colliderSet = new HashSet<Collider>();
    switch (this.ETriggerType)
    {
      case CondCheckOtherEntity.TriggerType.OnEnter:
        EventParams.OnTrigger onTrigger1;
        if (!beUnit1.TryGetEventArg<EventParams.OnTrigger>(EntityTriggerType.OnEnter, out onTrigger1))
        {
          LogManager.UnitLogError(this.beUnit, "@策划 获取 EntityTriggerType.OnEnter 参数失败，请检查配置");
          return false;
        }
        colliderSet = onTrigger1.CacheColliders;
        break;
      case CondCheckOtherEntity.TriggerType.OnStay:
        EventParams.OnTrigger onTrigger2;
        if (!beUnit1.TryGetEventArg<EventParams.OnTrigger>(EntityTriggerType.OnStay, out onTrigger2))
        {
          LogManager.UnitLogError(this.beUnit, "@策划 获取 EntityTriggerType.OnStay 参数失败，请检查配置");
          return false;
        }
        colliderSet = onTrigger2.CacheColliders;
        break;
      case CondCheckOtherEntity.TriggerType.OnLeave:
        EventParams.OnTrigger onTrigger3;
        if (!beUnit1.TryGetEventArg<EventParams.OnTrigger>(EntityTriggerType.OnLeave, out onTrigger3))
        {
          LogManager.UnitLogError(this.beUnit, "@策划 获取 EntityTriggerType.OnLeave 参数失败，请检查配置");
          return false;
        }
        colliderSet = onTrigger3.CacheColliders;
        break;
    }
    bool flag1 = false;
    foreach (Component component in colliderSet)
    {
      if (component.gameObject.TryGetBeUnit() is EntityUnit beUnit3)
        flag1 |= beUnit3.ExcelID == this.EntityID.Value;
    }
    return flag1;
  }

  public override void OnAwake(int uid) => this.EntityID?.SafeSetReferenceID(uid);

  public override void Clear()
  {
    SharedPInt entityId = this.EntityID;
    if (entityId == null)
      return;
    ((IReference) entityId).Release();
  }

  public override IConditionComponent Copy()
  {
    CondCheckOtherEntity checkOtherEntity = ReferencePool.Acquire<CondCheckOtherEntity>();
    checkOtherEntity.EntityID = this.EntityID?.Copy();
    checkOtherEntity.ETriggerType = this.ETriggerType;
    return (IConditionComponent) checkOtherEntity;
  }

  public enum TriggerType
  {
    OnEnter,
    OnStay,
    OnLeave,
    OnCollision,
  }
}

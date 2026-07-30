// Decompiled with JetBrains decompiler
// Type: BuffGetHitOtherUnitComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPS.RunTime;
using TPS.RunTime.Battle;
using UnityEngine;

#nullable disable
public class BuffGetHitOtherUnitComponent : BuffComponentBase
{
  public SharedPBeUnit HitUnit;
  public TPSData.PointType pointType;
  public OnHitOtherCond.TriggerEventType triggerType;
  public SharedPFloat hit_X;
  public SharedPFloat hit_Y;
  public SharedPFloat hit_Z;
  public SharedPVector3 R_Pos;

  public override void EditorInit()
  {
    this.HitUnit = SharedPBeUnit.Acquire();
    this.hit_X = SharedPFloat.Acquire();
    this.hit_Y = SharedPFloat.Acquire();
    this.hit_Z = SharedPFloat.Acquire();
    this.R_Pos = SharedPVector3.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.HitUnit?.SafeSetReferenceID(uid);
    this.hit_X?.SafeSetReferenceID(uid);
    this.hit_Y?.SafeSetReferenceID(uid);
    this.hit_Z?.SafeSetReferenceID(uid);
    this.R_Pos?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    BuffGetHitOtherUnitComponent otherUnitComponent = ReferencePool.Acquire<BuffGetHitOtherUnitComponent>();
    otherUnitComponent.triggerType = this.triggerType;
    otherUnitComponent.HitUnit = this.HitUnit?.Copy();
    otherUnitComponent.pointType = this.pointType;
    otherUnitComponent.hit_X = this.hit_X?.Copy();
    otherUnitComponent.hit_Y = this.hit_Y?.Copy();
    otherUnitComponent.hit_Z = this.hit_Z?.Copy();
    otherUnitComponent.R_Pos = this.R_Pos?.Copy();
    return (IComponent) otherUnitComponent;
  }

  public override void Clear()
  {
    SharedPBeUnit hitUnit = this.HitUnit;
    if (hitUnit != null)
      ((IReference) hitUnit).Release();
    SharedPFloat hitX = this.hit_X;
    if (hitX != null)
      ((IReference) hitX).Release();
    SharedPFloat hitY = this.hit_Y;
    if (hitY != null)
      ((IReference) hitY).Release();
    SharedPFloat hitZ = this.hit_Z;
    if (hitZ != null)
      ((IReference) hitZ).Release();
    SharedPVector3 rPos = this.R_Pos;
    if (rPos == null)
      return;
    ((IReference) rPos).Release();
  }

  public override bool OnEnter()
  {
    this.HitUnit?.SetValue((BeUnit) null);
    if (this.m_Buff == null)
    {
      LogManager.BCLogError((BuffComponentBase) this, "@策划 m_Buff为空，请检查配置");
      return false;
    }
    EventParams.DamageInfoCache damageInfoCache = new EventParams.DamageInfoCache();
    if (this.triggerType == OnHitOtherCond.TriggerEventType.OnHitOther)
    {
      if (!this.m_Buff.TryGetEventArg<EventParams.DamageInfoCache>(BuffTriggerEventType.OnHitOther, out damageInfoCache))
      {
        LogManager.BCLogError((BuffComponentBase) this, $"@策划 获取{(Enum) BuffTriggerEventType.OnHitOther}参数失败，请检查配置");
        return false;
      }
    }
    else if (this.triggerType == OnHitOtherCond.TriggerEventType.OnHitOtherBefore)
    {
      if (!this.m_Buff.TryGetEventArg<EventParams.DamageInfoCache>(BuffTriggerEventType.OnHitOtherBefore, out damageInfoCache))
      {
        LogManager.BCLogError((BuffComponentBase) this, $"@策划 获取{(Enum) BuffTriggerEventType.OnHitOtherBefore}参数失败，请检查配置");
        return false;
      }
    }
    else if (this.triggerType == OnHitOtherCond.TriggerEventType.OnHitOtherAfter)
    {
      if (!this.m_Buff.TryGetEventArg<EventParams.DamageInfoCache>(BuffTriggerEventType.OnHitOtherAfter, out damageInfoCache))
      {
        LogManager.BCLogError((BuffComponentBase) this, $"@策划 获取{(Enum) BuffTriggerEventType.OnHitOtherAfter}参数失败，请检查配置");
        return false;
      }
    }
    else if (this.triggerType == OnHitOtherCond.TriggerEventType.OnKillOtherBefore && !this.m_Buff.TryGetEventArg<EventParams.DamageInfoCache>(BuffTriggerEventType.OnKillOtherBefore, out damageInfoCache))
    {
      LogManager.BCLogError((BuffComponentBase) this, $"@策划 获取{(Enum) BuffTriggerEventType.OnKillOtherBefore}参数失败，请检查配置");
      return false;
    }
    if (damageInfoCache.DamageProcessInfo == null)
      return false;
    BeUnit receiver = damageInfoCache.DamageProcessInfo.Receiver;
    if (receiver == null || (UnityEngine.Object) receiver.beObject == (UnityEngine.Object) null)
      return false;
    this.HitUnit?.SetValue(receiver);
    Vector3 pointPos = receiver.beObject.GetPointPos(this.pointType);
    this.hit_X?.SetValue(pointPos.x);
    this.hit_Y?.SetValue(pointPos.y);
    this.hit_Z?.SetValue(pointPos.z);
    this.R_Pos?.SetValue(pointPos);
    return true;
  }
}

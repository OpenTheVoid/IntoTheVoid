// Decompiled with JetBrains decompiler
// Type: BuffTriggerInfoComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class BuffTriggerInfoComponent : BuffComponentBase
{
  public TPSData.PointType pointType;
  public SharedPFloat hit_X;
  public SharedPFloat hit_Y;
  public SharedPFloat hit_Z;

  public override void OnAwake(int uid)
  {
    this.hit_X?.SafeSetReferenceID(uid);
    this.hit_Y?.SafeSetReferenceID(uid);
    this.hit_Z?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    BuffTriggerInfoComponent triggerInfoComponent = ReferencePool.Acquire<BuffTriggerInfoComponent>();
    triggerInfoComponent.pointType = this.pointType;
    triggerInfoComponent.hit_X = this.hit_X?.Copy();
    triggerInfoComponent.hit_Y = this.hit_Y?.Copy();
    triggerInfoComponent.hit_Z = this.hit_Z?.Copy();
    return (IComponent) triggerInfoComponent;
  }

  public override void Clear()
  {
    SharedPFloat hitX = this.hit_X;
    if (hitX != null)
      ((IReference) hitX).Release();
    SharedPFloat hitY = this.hit_Y;
    if (hitY != null)
      ((IReference) hitY).Release();
    SharedPFloat hitZ = this.hit_Z;
    if (hitZ == null)
      return;
    ((IReference) hitZ).Release();
  }

  public override bool OnEnter()
  {
    EventParams.DamageInfoCache damageInfoCache;
    if (!this.m_Buff.TryGetEventArg<EventParams.DamageInfoCache>(BuffTriggerEventType.OnHitOther, out damageInfoCache))
    {
      LogManager.BCLogError((BuffComponentBase) this, $"@策划 获取{(Enum) BuffTriggerEventType.OnHitOther}参数失败，请检查配置");
      return false;
    }
    Vector3 pointPos = damageInfoCache.DamageProcessInfo.Receiver.beObject.GetPointPos(this.pointType);
    this.hit_X.SetValue(pointPos.x);
    this.hit_Y.SetValue(pointPos.y);
    this.hit_Z.SetValue(pointPos.z);
    return true;
  }
}

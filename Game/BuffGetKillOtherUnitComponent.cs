// Decompiled with JetBrains decompiler
// Type: BuffGetKillOtherUnitComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class BuffGetKillOtherUnitComponent : BuffComponentBase
{
  public SharedPBeUnit KilledUnit;
  public TPSData.PointType pointType;
  public SharedPFloat hit_X;
  public SharedPFloat hit_Y;
  public SharedPFloat hit_Z;
  public SharedPVector3 R_Pos;

  public override void EditorInit()
  {
    this.KilledUnit = SharedPBeUnit.Acquire();
    this.hit_X = SharedPFloat.Acquire();
    this.hit_Y = SharedPFloat.Acquire();
    this.hit_Z = SharedPFloat.Acquire();
    this.R_Pos = SharedPVector3.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.KilledUnit?.SafeSetReferenceID(uid);
    this.hit_X?.SafeSetReferenceID(uid);
    this.hit_Y?.SafeSetReferenceID(uid);
    this.hit_Z?.SafeSetReferenceID(uid);
    this.R_Pos?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    BuffGetKillOtherUnitComponent otherUnitComponent = ReferencePool.Acquire<BuffGetKillOtherUnitComponent>();
    otherUnitComponent.KilledUnit = this.KilledUnit?.Copy();
    otherUnitComponent.pointType = this.pointType;
    otherUnitComponent.hit_X = this.hit_X?.Copy();
    otherUnitComponent.hit_Y = this.hit_Y?.Copy();
    otherUnitComponent.hit_Z = this.hit_Z?.Copy();
    otherUnitComponent.R_Pos = this.R_Pos?.Copy();
    return (IComponent) otherUnitComponent;
  }

  public override void Clear()
  {
    SharedPBeUnit killedUnit = this.KilledUnit;
    if (killedUnit != null)
      ((IReference) killedUnit).Release();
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
    this.KilledUnit?.SetValue((BeUnit) null);
    EventParams.DamageInfoCache damageInfoCache;
    if (!this.m_Buff.TryGetEventArg<EventParams.DamageInfoCache>(BuffTriggerEventType.OnKillOther, out damageInfoCache))
    {
      LogManager.BCLogError((BuffComponentBase) this, $"@策划 获取{(Enum) BuffTriggerEventType.OnKillOther}参数失败，请检查配置");
      return false;
    }
    BeUnit receiver = damageInfoCache.DamageProcessInfo?.Receiver;
    this.KilledUnit?.SetValue(receiver);
    Vector3 vector3 = receiver != null ? receiver.beObject.GetPointPos(this.pointType) : Vector3.zero;
    this.hit_X?.SetValue(vector3.x);
    this.hit_Y?.SetValue(vector3.y);
    this.hit_Z?.SetValue(vector3.z);
    this.R_Pos?.SetValue(vector3);
    return true;
  }
}

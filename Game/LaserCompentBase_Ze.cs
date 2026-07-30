// Decompiled with JetBrains decompiler
// Type: LaserCompentBase_Ze
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using MEC;
using System;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class LaserCompentBase_Ze : EntityComponentBase
{
  public LaserCompentBase_Ze.LaserPosType m_StartPosType;
  public SharedPBeUnit m_StartUnit;
  public TPSData.PointType m_StartPoint;
  public SharedPGameObject m_StartObj;
  public SharedPVector3 m_StartVec;
  public LaserCompentBase_Ze.LaserPosType m_EndPosType;
  public SharedPBeUnit m_EndUnit;
  public TPSData.PointType m_EndPoint;
  public SharedPGameObject m_EndObj;
  public SharedPVector3 m_EndVec;
  public SharedPInt m_LineEffectID;
  public SharedPFloat m_LifeTime;
  protected bool isDone;
  protected CoroutineHandle raycastHandle;

  public override void OnAwake(int uid)
  {
    this.m_StartUnit?.SafeSetReferenceID(uid);
    this.m_StartObj?.SafeSetReferenceID(uid);
    this.m_StartVec?.SafeSetReferenceID(uid);
    this.m_EndUnit?.SafeSetReferenceID(uid);
    this.m_EndObj?.SafeSetReferenceID(uid);
    this.m_EndVec?.SafeSetReferenceID(uid);
    this.m_LineEffectID?.SafeSetReferenceID(uid);
    this.m_LifeTime?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    LaserCompentBase_Ze com = ReferencePool.Acquire<LaserCompentBase_Ze>();
    this.CopyComp(com);
    return (IComponent) com;
  }

  protected virtual void CopyComp(LaserCompentBase_Ze com)
  {
    com.m_StartUnit = this.m_StartUnit?.Copy();
    com.m_StartObj = this.m_StartObj?.Copy();
    com.m_StartVec = this.m_StartVec?.Copy();
    com.m_EndUnit = this.m_EndUnit?.Copy();
    com.m_EndObj = this.m_EndObj?.Copy();
    com.m_EndVec = this.m_EndVec?.Copy();
    com.m_LineEffectID = this.m_LineEffectID?.Copy();
    com.m_LifeTime = this.m_LifeTime?.Copy();
    com.m_StartPosType = this.m_StartPosType;
    com.m_StartPoint = this.m_StartPoint;
    com.m_EndPosType = this.m_EndPosType;
    com.m_EndPoint = this.m_EndPoint;
  }

  public override void Clear()
  {
    SharedPBeUnit startUnit = this.m_StartUnit;
    if (startUnit != null)
      ((IReference) startUnit).Release();
    SharedPGameObject startObj = this.m_StartObj;
    if (startObj != null)
      ((IReference) startObj).Release();
    SharedPVector3 startVec = this.m_StartVec;
    if (startVec != null)
      ((IReference) startVec).Release();
    SharedPBeUnit endUnit = this.m_EndUnit;
    if (endUnit != null)
      ((IReference) endUnit).Release();
    SharedPGameObject endObj = this.m_EndObj;
    if (endObj != null)
      ((IReference) endObj).Release();
    SharedPVector3 endVec = this.m_EndVec;
    if (endVec != null)
      ((IReference) endVec).Release();
    SharedPInt lineEffectId = this.m_LineEffectID;
    if (lineEffectId != null)
      ((IReference) lineEffectId).Release();
    SharedPFloat lifeTime = this.m_LifeTime;
    if (lifeTime == null)
      return;
    ((IReference) lifeTime).Release();
  }

  protected bool GetStartPos(out Vector3 vec)
  {
    vec = Vector3.zero;
    switch (this.m_StartPosType)
    {
      case LaserCompentBase_Ze.LaserPosType.DynamicUnit:
        BeObject beObject = this.m_StartUnit?.Value?.beObject;
        if (!(bool) (UnityEngine.Object) beObject)
          return false;
        vec = beObject.GetPointPos(this.m_StartPoint);
        return true;
      case LaserCompentBase_Ze.LaserPosType.DynamicObj:
        GameObject gameObject = this.m_StartObj?.Value;
        if (!(bool) (UnityEngine.Object) gameObject)
          return false;
        vec = gameObject.transform.position;
        return true;
      case LaserCompentBase_Ze.LaserPosType.DynamicPos:
        if (this.m_StartVec == null)
          return false;
        vec = this.m_StartVec.Value;
        return true;
      default:
        throw new ArgumentOutOfRangeException();
    }
  }

  protected bool GetEndPos(out Vector3 vec)
  {
    vec = Vector3.zero;
    switch (this.m_EndPosType)
    {
      case LaserCompentBase_Ze.LaserPosType.DynamicUnit:
        BeObject beObject = this.m_EndUnit?.Value?.beObject;
        if (!(bool) (UnityEngine.Object) beObject)
          return false;
        vec = beObject.GetPointPos(this.m_EndPoint);
        return true;
      case LaserCompentBase_Ze.LaserPosType.DynamicObj:
        GameObject gameObject = this.m_EndObj?.Value;
        if (!(bool) (UnityEngine.Object) gameObject)
          return false;
        vec = gameObject.transform.position;
        return true;
      case LaserCompentBase_Ze.LaserPosType.DynamicPos:
        if (this.m_EndVec == null)
          return false;
        vec = this.m_EndVec.Value;
        return true;
      default:
        throw new ArgumentOutOfRangeException();
    }
  }

  public enum LaserPosType : byte
  {
    DynamicUnit,
    DynamicObj,
    DynamicPos,
  }
}

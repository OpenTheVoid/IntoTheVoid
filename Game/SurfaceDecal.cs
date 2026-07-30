// Decompiled with JetBrains decompiler
// Type: SurfaceDecal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using MEC;
using System;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class SurfaceDecal : ILaserDecal, IDynamicReference, IDynamicCopy<ILaserDecal>, IReference
{
  public SharedPInt m_DecalID;
  public SharedPInt m_CreateInterval;
  private bool canCreateDecal = true;
  private CoroutineHandle decalHandle;

  public void SafeSetReferenceID(int uid)
  {
    this.m_DecalID?.SafeSetReferenceID(uid);
    this.m_CreateInterval?.SafeSetReferenceID(uid);
  }

  public ILaserDecal Copy()
  {
    SurfaceDecal surfaceDecal = ReferencePool.Acquire<SurfaceDecal>();
    surfaceDecal.m_DecalID = this.m_DecalID?.Copy();
    surfaceDecal.m_CreateInterval = this.m_CreateInterval?.Copy();
    return (ILaserDecal) surfaceDecal;
  }

  public void Clear()
  {
    SharedPInt decalId = this.m_DecalID;
    if (decalId != null)
      ((IReference) decalId).Release();
    SharedPInt createInterval = this.m_CreateInterval;
    if (createInterval == null)
      return;
    ((IReference) createInterval).Release();
  }

  public void CreateDecal(RaycastHit raycastHit, EntityObject entity)
  {
    if (this.m_DecalID == null || this.m_DecalID.Value <= 0 || !this.canCreateDecal)
      return;
    this.canCreateDecal = false;
    Singleton<SurfaceManager>.instance.SpawnEffect(this.m_DecalID.Value, raycastHit.point, raycastHit.normal, raycastHit.collider.gameObject, entity.gameObject, false);
    SharedPInt createInterval = this.m_CreateInterval;
    int delay = (createInterval != null ? createInterval.Value : 2000) / 1000;
    if (this.decalHandle.IsValid)
      Timing.KillCoroutines(this.decalHandle);
    this.decalHandle = Timing.CallDelayed((float) delay, (Action) (() => this.canCreateDecal = true));
  }

  public void StopDecal()
  {
  }

  public void Dispose()
  {
    this.canCreateDecal = true;
    Timing.KillCoroutines(this.decalHandle);
  }
}

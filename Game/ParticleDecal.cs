// Decompiled with JetBrains decompiler
// Type: ParticleDecal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using RootMotion;
using System.Collections.Generic;
using TPS.RunTime;
using TPSFramework;
using UnityEngine;

#nullable disable
public class ParticleDecal : ILaserDecal, IDynamicReference, IDynamicCopy<ILaserDecal>, IReference
{
  public SharedPInt m_DecalID;
  public MyLayerMask m_DecalLayer;
  public SharedPFloat Time;
  public SharedPBool IndependentLife;
  private List<SurfaceEntityData> _decalList;

  public void SafeSetReferenceID(int uid)
  {
    this.m_DecalID?.SafeSetReferenceID(uid);
    this.Time?.SafeSetReferenceID(uid);
    this.IndependentLife?.SafeSetReferenceID(uid);
  }

  public ILaserDecal Copy()
  {
    ParticleDecal particleDecal = ReferencePool.Acquire<ParticleDecal>();
    particleDecal.m_DecalID = this.m_DecalID?.Copy();
    particleDecal.m_DecalLayer = this.m_DecalLayer;
    particleDecal.Time = this.Time?.Copy();
    particleDecal.IndependentLife = this.IndependentLife?.Copy();
    return (ILaserDecal) particleDecal;
  }

  public void Clear()
  {
    SharedPInt decalId = this.m_DecalID;
    if (decalId != null)
      ((IReference) decalId).Release();
    SharedPFloat time = this.Time;
    if (time != null)
      ((IReference) time).Release();
    SharedPBool independentLife = this.IndependentLife;
    if (independentLife == null)
      return;
    ((IReference) independentLife).Release();
  }

  public bool DecalLayerSatisfy(RaycastHit hitInfo)
  {
    return !((Object) hitInfo.collider == (Object) null) && LayerMaskExtensions.Contains((LayerMask) this.m_DecalLayer.value, hitInfo.collider.gameObject.layer);
  }

  private void SpawnDecal(
    int resID,
    Vector3 position,
    Quaternion rotation,
    Vector3 scale,
    float time,
    bool independentLife)
  {
    SurfaceEntityData surfaceEntityData = TPS.RunTime.Singleton<SurfaceManager>.instance.SpawnDecal(resID, position, rotation, scale, true, time / 1000f, 1f);
    if (independentLife)
      return;
    this._decalList?.Add(surfaceEntityData);
  }

  public void CreateDecal(RaycastHit raycastHit, EntityObject entity)
  {
    if (this.m_DecalID == null || this.m_DecalID.Value <= 0)
    {
      LogManager.LogError("@策划 ParticleDecal m_DecalID==null");
    }
    else
    {
      int resID = this.m_DecalID.Value;
      if (resID <= 0)
      {
        LogManager.LogError($"@策划 ParticleDecal m_DecalID 非法ID{resID}");
      }
      else
      {
        if (this._decalList == null)
          this._decalList = new List<SurfaceEntityData>();
        if (!this.DecalLayerSatisfy(raycastHit))
          return;
        Vector3 point = raycastHit.point;
        Quaternion rotation = Quaternion.LookRotation(raycastHit.normal);
        SharedPBool independentLife = this.IndependentLife;
        int num1 = independentLife != null ? (independentLife.GetValue() ? 1 : 0) : 1;
        SharedPFloat time = this.Time;
        float num2 = time != null ? time.Value : -1f;
        Vector3 one = Vector3.one;
        SurfaceEntityData surfaceEntityData = TPS.RunTime.Singleton<SurfaceManager>.instance.SpawnDecal(resID, point, rotation, one, true, num2 / 1000f, 1f, (bool) (Object) raycastHit.collider);
        if (num1 != 0)
          return;
        this._decalList?.Add(surfaceEntityData);
      }
    }
  }

  public void StopDecal()
  {
    if (this._decalList == null)
      return;
    foreach (SurfaceEntityData decal in this._decalList)
      TPS.RunTime.Singleton<SurfaceManager>.instance.UnSpawnDecal(decal);
    this._decalList.Clear();
  }

  public void Dispose()
  {
    if (this._decalList == null)
      return;
    foreach (SurfaceEntityData decal in this._decalList)
      TPS.RunTime.Singleton<SurfaceManager>.instance.UnSpawnDecal(decal);
    this._decalList.Clear();
  }
}

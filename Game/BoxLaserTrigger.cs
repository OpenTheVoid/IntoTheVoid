// Decompiled with JetBrains decompiler
// Type: BoxLaserTrigger
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPS.RunTime.Battle;
using UnityEngine;

#nullable disable
public class BoxLaserTrigger : 
  ILaserTrigger,
  IDynamicReference,
  IDynamicCopy<ILaserTrigger>,
  IReference
{
  public SharedPVector3 m_SizeScale;
  public SharedPBool ScaleFollowZ;
  public BoxLaserTrigger.entityType m_entityID;
  private EntityUnit entityUnit;
  private BoxCollider collider;
  private int entityID = 22200091;
  private Vector3 colliderCenter = Vector3.one;
  private bool isDispose;

  public void SafeSetReferenceID(int uid)
  {
    this.m_SizeScale?.SafeSetReferenceID(uid);
    this.ScaleFollowZ?.SafeSetReferenceID(uid);
  }

  public ILaserTrigger Copy()
  {
    BoxLaserTrigger boxLaserTrigger = ReferencePool.Acquire<BoxLaserTrigger>();
    boxLaserTrigger.m_SizeScale = this.m_SizeScale?.Copy();
    boxLaserTrigger.m_entityID = this.m_entityID;
    boxLaserTrigger.ScaleFollowZ = this.ScaleFollowZ?.Copy();
    return (ILaserTrigger) boxLaserTrigger;
  }

  public void Clear()
  {
    SharedPVector3 sizeScale = this.m_SizeScale;
    if (sizeScale != null)
      ((IReference) sizeScale).Release();
    SharedPBool scaleFollowZ = this.ScaleFollowZ;
    if (scaleFollowZ == null)
      return;
    ((IReference) scaleFollowZ).Release();
  }

  public void Init() => this.isDispose = false;

  public void UpdateLaserTrigger(
    Vector3 startPos,
    Vector3 dir,
    Vector3 scale,
    Transform parent,
    BeObject caster)
  {
    if (this.isDispose)
      return;
    switch (this.m_entityID)
    {
      case BoxLaserTrigger.entityType.LaserN:
        this.entityID = 22200091;
        break;
      case BoxLaserTrigger.entityType.LaserR:
        this.entityID = 22200092;
        break;
    }
    if (this.entityUnit == null)
    {
      this.entityUnit = Singleton<EntityManager>.GetInstance().CreateEntityAsync(this.entityID, parent.transform.position, Quaternion.identity, userdata: (object) caster, callBack: this.CallBack(startPos, dir, scale, parent));
    }
    else
    {
      if (!(bool) (Object) this.entityUnit.beObject || !(bool) (Object) this.collider)
        return;
      this.SetEntity(startPos, dir, scale);
    }
  }

  private CreateBeObjectSuccessCallback CallBack(
    Vector3 startPos,
    Vector3 dir,
    Vector3 scale,
    Transform parent)
  {
    return (CreateBeObjectSuccessCallback) (beObject =>
    {
      this.collider = beObject.gameObject.SafeAddComponent<BoxCollider>();
      this.collider.enabled = true;
      this.collider.isTrigger = true;
      this.collider.size = Vector3.zero;
    });
  }

  private void SetEntity(Vector3 startPos, Vector3 dir, Vector3 scale)
  {
    this.collider.gameObject.CustomActive(true);
    this.collider.gameObject.transform.position = startPos;
    this.collider.gameObject.transform.rotation = Quaternion.LookRotation(dir);
    SharedPVector3 sizeScale = this.m_SizeScale;
    Vector3 vector3 = sizeScale != null ? sizeScale.Value : Vector3.one;
    this.colliderCenter.x = 0.0f;
    this.colliderCenter.y = 0.0f;
    SharedPBool scaleFollowZ1 = this.ScaleFollowZ;
    this.colliderCenter.z = (scaleFollowZ1 != null ? (scaleFollowZ1.Value ? 1 : 0) : 1) == 0 ? 0.0f : dir.magnitude / 2f;
    this.collider.center = this.colliderCenter;
    this.colliderCenter.x = vector3.x * scale.x;
    this.colliderCenter.y = vector3.y * scale.y;
    SharedPBool scaleFollowZ2 = this.ScaleFollowZ;
    this.colliderCenter.z = (scaleFollowZ2 != null ? (scaleFollowZ2.Value ? 1 : 0) : 1) == 0 ? vector3.z * scale.z : dir.magnitude;
    this.collider.size = this.colliderCenter;
  }

  public void Dispose()
  {
    this.entityUnit?.SetDestroyed();
    this.entityUnit = (EntityUnit) null;
  }

  public enum entityType : byte
  {
    LaserN,
    LaserR,
  }
}

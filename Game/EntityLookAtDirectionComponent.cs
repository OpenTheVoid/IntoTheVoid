// Decompiled with JetBrains decompiler
// Type: EntityLookAtDirectionComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class EntityLookAtDirectionComponent : EntityComponentBase
{
  public SharedPVector3 Direction;
  public CoordinateSpaceType coordType = CoordinateSpaceType.World;
  public EntityLookAtDirectionComponent.IOffset Offset;

  public override void OnAwake(int uid)
  {
    this.Direction?.SafeSetReferenceID(uid);
    this.Offset?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    EntityLookAtDirectionComponent directionComponent = ReferencePool.Acquire<EntityLookAtDirectionComponent>();
    directionComponent.Direction = this.Direction?.Copy();
    directionComponent.Offset = this.Offset?.Copy();
    directionComponent.coordType = this.coordType;
    return (IComponent) directionComponent;
  }

  public override void Clear()
  {
    SharedPVector3 direction = this.Direction;
    if (direction != null)
      ((IReference) direction).Release();
    EntityLookAtDirectionComponent.IOffset offset = this.Offset;
    if (offset == null)
      return;
    ((IReference) offset).Release();
  }

  public override bool OnEnter()
  {
    switch (this.coordType)
    {
      case CoordinateSpaceType.Local:
        Transform transform1 = this.m_EntityObj.transform;
        SharedPVector3 direction1 = this.Direction;
        Quaternion quaternion1 = Quaternion.LookRotation(direction1 != null ? direction1.Value : this.m_EntityObj.transform.forward);
        transform1.localRotation = quaternion1;
        break;
      case CoordinateSpaceType.World:
        Transform transform2 = this.m_EntityObj.transform;
        SharedPVector3 direction2 = this.Direction;
        Quaternion quaternion2 = Quaternion.LookRotation(direction2 != null ? direction2.Value : this.m_EntityObj.transform.forward);
        transform2.rotation = quaternion2;
        break;
    }
    this.Offset?.OffsetRotation(this.m_EntityObj);
    return base.OnEnter();
  }

  public interface IOffset : 
    IDynamicReference,
    IDynamicCopy<EntityLookAtDirectionComponent.IOffset>,
    IReference
  {
    void OffsetRotation(EntityObject entityObject);
  }

  public class WorldOffset : 
    EntityLookAtDirectionComponent.IOffset,
    IDynamicReference,
    IDynamicCopy<EntityLookAtDirectionComponent.IOffset>,
    IReference
  {
    public SharedPVector3 m_RotOffset;

    public void SafeSetReferenceID(int id) => this.m_RotOffset?.SafeSetReferenceID(id);

    public EntityLookAtDirectionComponent.IOffset Copy()
    {
      return (EntityLookAtDirectionComponent.IOffset) new EntityLookAtDirectionComponent.WorldOffset()
      {
        m_RotOffset = this.m_RotOffset?.Copy()
      };
    }

    public void OffsetRotation(EntityObject entityObject)
    {
      Transform transform = entityObject.transform;
      Vector3 eulerAngles = transform.eulerAngles;
      SharedPVector3 rotOffset = this.m_RotOffset;
      Vector3 vector3 = rotOffset != null ? rotOffset.Value : Vector3.zero;
      transform.eulerAngles = eulerAngles + vector3;
    }

    public void Clear()
    {
      SharedPVector3 rotOffset = this.m_RotOffset;
      if (rotOffset == null)
        return;
      ((IReference) rotOffset).Release();
    }
  }

  public class LocalOffset : 
    EntityLookAtDirectionComponent.IOffset,
    IDynamicReference,
    IDynamicCopy<EntityLookAtDirectionComponent.IOffset>,
    IReference
  {
    public SharedPVector3 m_RotOffset;

    public void SafeSetReferenceID(int id) => this.m_RotOffset?.SafeSetReferenceID(id);

    public EntityLookAtDirectionComponent.IOffset Copy()
    {
      return (EntityLookAtDirectionComponent.IOffset) new EntityLookAtDirectionComponent.LocalOffset()
      {
        m_RotOffset = this.m_RotOffset?.Copy()
      };
    }

    public void OffsetRotation(EntityObject entityObject)
    {
      Transform transform = entityObject.transform;
      Vector3 localEulerAngles = transform.localEulerAngles;
      SharedPVector3 rotOffset = this.m_RotOffset;
      Vector3 vector3 = rotOffset != null ? rotOffset.Value : Vector3.zero;
      transform.localEulerAngles = localEulerAngles + vector3;
    }

    public void Clear()
    {
      SharedPVector3 rotOffset = this.m_RotOffset;
      if (rotOffset == null)
        return;
      ((IReference) rotOffset).Release();
    }
  }
}

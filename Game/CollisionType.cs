// Decompiled with JetBrains decompiler
// Type: CollisionType
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPS.RunTime;
using UnityEngine;

#nullable disable
[Serializable]
public struct CollisionType
{
  public SharedPBool ControlScale;
  public ColliderType type;
  public Vector3 center;
  public SharedPVector3 dynamicCenter;
  public SharedPVector3 dynamicWorldCenter;
  public SharedPVector3 offsetRotation;
  public SharedPVector3 cylinderDirection;
  public SharedPFloat sizeX;
  public SharedPFloat sizeY;
  public SharedPFloat sizeZ;
  public SharedPFloat diameter;
  public SharedPFloat height;
  [Range(0.0f, 2f)]
  public int direction;
  public SharedPFloat innerDiameter;
  public SharedPFloat cylinderAngle;
  public SharedPFloat cylinderRadius;
  public SharedPFloat cylinderHeight;
  public SharedPFloat coneAngle;
  public SharedPFloat coneRadius;

  public float radius
  {
    get
    {
      SharedPFloat diameter = this.diameter;
      return diameter == null ? 0.0f : diameter.Value / 2f;
    }
  }

  public float innerRadius
  {
    get
    {
      SharedPFloat innerDiameter = this.innerDiameter;
      return innerDiameter == null ? 0.0f : innerDiameter.Value / 2f;
    }
  }

  public void EditorInit()
  {
    this.sizeX = SharedPFloat.Acquire();
    this.sizeY = SharedPFloat.Acquire();
    this.sizeZ = SharedPFloat.Acquire();
    this.diameter = SharedPFloat.Acquire();
    this.height = SharedPFloat.Acquire();
    this.innerDiameter = SharedPFloat.Acquire();
    this.cylinderAngle = SharedPFloat.Acquire();
    this.cylinderRadius = SharedPFloat.Acquire();
    this.cylinderHeight = SharedPFloat.Acquire();
    this.coneAngle = SharedPFloat.Acquire();
    this.coneRadius = SharedPFloat.Acquire();
  }

  public Vector3 Size => new Vector3(this.sizeX.Value, this.sizeY.Value, this.sizeZ.Value);

  public void SafeSetReferenceID(int uid)
  {
    this.sizeX?.SafeSetReferenceID(uid);
    this.sizeY?.SafeSetReferenceID(uid);
    this.sizeZ?.SafeSetReferenceID(uid);
    this.diameter?.SafeSetReferenceID(uid);
    this.height?.SafeSetReferenceID(uid);
    this.dynamicCenter?.SafeSetReferenceID(uid);
    this.dynamicWorldCenter?.SafeSetReferenceID(uid);
    this.offsetRotation?.SafeSetReferenceID(uid);
    this.cylinderDirection?.SafeSetReferenceID(uid);
    this.innerDiameter?.SafeSetReferenceID(uid);
    this.cylinderAngle?.SafeSetReferenceID(uid);
    this.cylinderRadius?.SafeSetReferenceID(uid);
    this.cylinderHeight?.SafeSetReferenceID(uid);
    this.ControlScale?.SafeSetReferenceID(uid);
    this.coneAngle?.SafeSetReferenceID(uid);
    this.coneRadius?.SafeSetReferenceID(uid);
  }

  public CollisionType Copy()
  {
    CollisionType collisionType = new CollisionType()
    {
      type = this.type,
      center = this.center,
      direction = this.direction
    } with
    {
      dynamicCenter = this.dynamicCenter?.Copy(),
      dynamicWorldCenter = this.dynamicWorldCenter?.Copy(),
      offsetRotation = this.offsetRotation?.Copy(),
      cylinderDirection = this.cylinderDirection?.Copy()
    };
    switch (this.type)
    {
      case ColliderType.BoxCollider:
        collisionType.sizeX = this.sizeX?.Copy();
        collisionType.sizeY = this.sizeY?.Copy();
        collisionType.sizeZ = this.sizeZ?.Copy();
        break;
      case ColliderType.CapsuleCollider:
        collisionType.diameter = this.diameter?.Copy();
        collisionType.height = this.height?.Copy();
        break;
      case ColliderType.SphereCollider:
        collisionType.diameter = this.diameter?.Copy();
        break;
      case ColliderType.HollowSphereCollider:
        collisionType.diameter = this.diameter?.Copy();
        collisionType.innerDiameter = this.innerDiameter?.Copy();
        break;
      case ColliderType.CylinderCollider:
        collisionType.cylinderAngle = this.cylinderAngle?.Copy();
        collisionType.cylinderRadius = this.cylinderRadius?.Copy();
        collisionType.cylinderHeight = this.cylinderHeight?.Copy();
        break;
      case ColliderType.Cone:
        collisionType.coneAngle = this.coneAngle?.Copy();
        collisionType.coneRadius = this.coneRadius?.Copy();
        break;
    }
    collisionType.ControlScale = this.ControlScale?.Copy();
    return collisionType;
  }

  public void Release()
  {
    SharedPFloat sizeX = this.sizeX;
    if (sizeX != null)
      ((IReference) sizeX).Release();
    SharedPFloat sizeY = this.sizeY;
    if (sizeY != null)
      ((IReference) sizeY).Release();
    SharedPFloat sizeZ = this.sizeZ;
    if (sizeZ != null)
      ((IReference) sizeZ).Release();
    SharedPFloat diameter = this.diameter;
    if (diameter != null)
      ((IReference) diameter).Release();
    SharedPFloat height = this.height;
    if (height != null)
      ((IReference) height).Release();
    SharedPVector3 dynamicCenter = this.dynamicCenter;
    if (dynamicCenter != null)
      ((IReference) dynamicCenter).Release();
    SharedPFloat innerDiameter = this.innerDiameter;
    if (innerDiameter != null)
      ((IReference) innerDiameter).Release();
    SharedPVector3 dynamicWorldCenter = this.dynamicWorldCenter;
    if (dynamicWorldCenter != null)
      ((IReference) dynamicWorldCenter).Release();
    SharedPVector3 offsetRotation = this.offsetRotation;
    if (offsetRotation != null)
      ((IReference) offsetRotation).Release();
    SharedPVector3 cylinderDirection = this.cylinderDirection;
    if (cylinderDirection != null)
      ((IReference) cylinderDirection).Release();
    SharedPFloat cylinderAngle = this.cylinderAngle;
    if (cylinderAngle != null)
      ((IReference) cylinderAngle).Release();
    SharedPFloat cylinderRadius = this.cylinderRadius;
    if (cylinderRadius != null)
      ((IReference) cylinderRadius).Release();
    SharedPFloat cylinderHeight = this.cylinderHeight;
    if (cylinderHeight != null)
      ((IReference) cylinderHeight).Release();
    SharedPFloat coneAngle = this.coneAngle;
    if (coneAngle != null)
      ((IReference) coneAngle).Release();
    SharedPFloat coneRadius = this.coneRadius;
    if (coneRadius != null)
      ((IReference) coneRadius).Release();
    SharedPBool controlScale = this.ControlScale;
    if (controlScale == null)
      return;
    ((IReference) controlScale).Release();
  }

  private bool AngleInputValidate(SharedPFloat angle)
  {
    return (angle == null || (double) angle.Value > 0.0) && (angle != null ? ((double) angle.Value > 360.0 ? 1 : 0) : 0) == 0;
  }

  public Vector3 GetCenter(int uid)
  {
    SharedPVector3 dynamicCenter = this.dynamicCenter;
    return dynamicCenter == null ? this.center : dynamicCenter.GetValue(uid);
  }

  public Vector3 GetSize(int uid)
  {
    return new Vector3(this.sizeX.GetValue(uid), this.sizeY.GetValue(uid), this.sizeZ.GetValue(uid));
  }

  public float GetRadius(int uid)
  {
    SharedPFloat diameter = this.diameter;
    return diameter == null ? 0.0f : diameter.GetValue(uid) / 2f;
  }

  public float GetHeight(int uid)
  {
    SharedPFloat height = this.height;
    return height == null ? 0.0f : height.GetValue(uid);
  }
}

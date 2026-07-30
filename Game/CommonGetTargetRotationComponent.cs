// Decompiled with JetBrains decompiler
// Type: CommonGetTargetRotationComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using GameFramework;
using System;
using TPS.RunTime;
using TPS.RunTime.Battle;
using UnityEngine;

using Utility = TPS.RunTime.Utility;

#nullable disable
public class CommonGetTargetRotationComponent : CommonComponentBase
{
  public CommonGetTargetRotationComponent.IGetRotation[] Func;
  public CommonGetTargetRotationComponent.IOffset PosOffset;
  public SharedPBool m_ProjectionOnGround;
  public CommonGetTargetRotationComponent.IResultVector3 R_Direction;
  [NonSerialized]
  public bool forceGetDefaultValue;

  public override void EditorInit() => this.m_ProjectionOnGround = SharedPBool.Acquire();

  public override void OnAwake(int uid)
  {
    CommonGetTargetRotationComponent.IGetRotation[] func = this.Func;
    if (func != null)
      func.SafeSetReferenceID(uid);
    this.PosOffset?.SafeSetReferenceID(uid);
    this.m_ProjectionOnGround?.SafeSetReferenceID(uid);
    this.R_Direction?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonGetTargetRotationComponent rotationComponent = ReferencePool.Acquire<CommonGetTargetRotationComponent>();
    CommonGetTargetRotationComponent.IGetRotation[] func = this.Func;
    rotationComponent.Func = func != null ? func.Copy() : (CommonGetTargetRotationComponent.IGetRotation[]) null;
    rotationComponent.PosOffset = this.PosOffset?.Copy();
    rotationComponent.m_ProjectionOnGround = this.m_ProjectionOnGround?.Copy();
    rotationComponent.R_Direction = this.R_Direction?.Copy();
    return (IComponent) rotationComponent;
  }

  public override void Clear()
  {
    CommonGetTargetRotationComponent.IGetRotation[] func = this.Func;
    if (func != null)
      func.Release();
    CommonGetTargetRotationComponent.IOffset posOffset = this.PosOffset;
    if (posOffset != null)
      ((IReference) posOffset).Release();
    SharedPBool projectionOnGround = this.m_ProjectionOnGround;
    if (projectionOnGround != null)
      ((IReference) projectionOnGround).Release();
    CommonGetTargetRotationComponent.IResultVector3 rDirection = this.R_Direction;
    if (rDirection == null)
      return;
    ((IReference) rDirection).Release();
  }

  public override bool OnEnter()
  {
    Vector3 vector3 = Vector3.zero;
    Vector3 zero = Vector3.zero;
    vector3.SetNaN();
    if (this.Func == null)
      return false;
    for (int index = 0; index < this.Func.Length; ++index)
    {
      this.forceGetDefaultValue = index == this.Func.Length - 1;
      if (this.Func[index].Invoke(this, ref vector3))
        break;
    }
    if (!vector3.IsNaN())
    {
      this.PosOffset?.OffsetRotation(this, ref vector3);
      bool? nullable = this.m_ProjectionOnGround?.Value;
      if (1 == (nullable ?? default ? 1 : 0) & nullable.HasValue && ((double) vector3.x != 0.0 || (double) vector3.y <= 0.0 || (double) vector3.z != 0.0))
        vector3 = Vector3.ProjectOnPlane(vector3, Vector3.up);
      this.R_Direction?.SetValue(vector3);
    }
    return true;
  }

  public override bool OnExit() => true;

  public interface IOffset : 
    IDynamicReference,
    IDynamicCopy<CommonGetTargetRotationComponent.IOffset>,
    IReference
  {
    void OffsetRotation(CommonGetTargetRotationComponent com, ref Vector3 resultDir);
  }

  public class WorldOffset : 
    CommonGetTargetRotationComponent.IOffset,
    IDynamicReference,
    IDynamicCopy<CommonGetTargetRotationComponent.IOffset>,
    IReference
  {
    public SharedPVector3 m_PosOffset;
    public SharedPVector3 m_RotOffset;

    public void SafeSetReferenceID(int id)
    {
      this.m_PosOffset?.SafeSetReferenceID(id);
      this.m_RotOffset?.SafeSetReferenceID(id);
    }

    public CommonGetTargetRotationComponent.IOffset Copy()
    {
      CommonGetTargetRotationComponent.WorldOffset worldOffset = ReferencePool.Acquire<CommonGetTargetRotationComponent.WorldOffset>();
      worldOffset.m_PosOffset = this.m_PosOffset?.Copy();
      worldOffset.m_RotOffset = this.m_RotOffset?.Copy();
      return (CommonGetTargetRotationComponent.IOffset) worldOffset;
    }

    public void OffsetPosition(
      CommonGetTargetRotationComponent com,
      ref Vector3 position,
      Vector3 zDir)
    {
      SharedPVector3 posOffset = this.m_PosOffset;
      Vector3 offset = posOffset != null ? posOffset.Value : Vector3.zero;
      if (zDir != Vector3.zero)
        position = Utility.OffsetPosByZDir(position, zDir, offset);
      else
        position += offset;
    }

    public void OffsetRotation(CommonGetTargetRotationComponent com, ref Vector3 resultDir)
    {
      ref Vector3 local = ref resultDir;
      SharedPVector3 rotOffset = this.m_RotOffset;
      Vector3 vector3 = Quaternion.Euler(rotOffset != null ? rotOffset.Value : Vector3.zero) * resultDir;
      local = vector3;
    }

    public void Clear()
    {
      SharedPVector3 posOffset = this.m_PosOffset;
      if (posOffset != null)
        ((IReference) posOffset).Release();
      SharedPVector3 rotOffset = this.m_RotOffset;
      if (rotOffset == null)
        return;
      ((IReference) rotOffset).Release();
    }
  }

  public class LocalOffset : 
    CommonGetTargetRotationComponent.IOffset,
    IDynamicReference,
    IDynamicCopy<CommonGetTargetRotationComponent.IOffset>,
    IReference
  {
    public SharedPVector3 m_PosOffset;
    public SharedPVector3 m_RotOffset;

    public void SafeSetReferenceID(int id)
    {
      this.m_PosOffset?.SafeSetReferenceID(id);
      this.m_RotOffset?.SafeSetReferenceID(id);
    }

    public CommonGetTargetRotationComponent.IOffset Copy()
    {
      CommonGetTargetRotationComponent.LocalOffset localOffset = ReferencePool.Acquire<CommonGetTargetRotationComponent.LocalOffset>();
      localOffset.m_PosOffset = this.m_PosOffset?.Copy();
      localOffset.m_RotOffset = this.m_RotOffset?.Copy();
      return (CommonGetTargetRotationComponent.IOffset) localOffset;
    }

    public void OffsetPosition(
      CommonGetTargetRotationComponent com,
      ref Vector3 position,
      Vector3 zDir)
    {
      Transform transform = com.Owner.beObject.transform;
      Vector3 position1 = transform.InverseTransformDirection(position);
      Vector3 direction;
      if (zDir != Vector3.zero)
      {
        Vector3 zDir1 = transform.InverseTransformDirection(zDir);
        direction = Utility.OffsetPosByZDir(position1, zDir1, this.m_PosOffset.Value);
      }
      else
        direction = position1 + this.m_PosOffset.Value;
      position = transform.TransformDirection(direction);
    }

    public void OffsetRotation(CommonGetTargetRotationComponent com, ref Vector3 resultDir)
    {
      Transform transform = com.Owner.beObject.transform;
      Vector3 vector3 = transform.InverseTransformDirection(resultDir);
      SharedPVector3 rotOffset = this.m_RotOffset;
      Vector3 direction = Quaternion.Euler(rotOffset != null ? rotOffset.Value : Vector3.zero) * vector3;
      resultDir = transform.TransformDirection(direction);
    }

    public void Clear()
    {
      SharedPVector3 posOffset = this.m_PosOffset;
      if (posOffset != null)
        ((IReference) posOffset).Release();
      SharedPVector3 rotOffset = this.m_RotOffset;
      if (rotOffset == null)
        return;
      ((IReference) rotOffset).Release();
    }
  }

  public interface IResultVector3 : 
    IDynamicReference,
    IDynamicCopy<CommonGetTargetRotationComponent.IResultVector3>,
    IReference
  {
    void SetValue(Vector3 value);

    Vector3 GetValue();
  }

  public class Vector3Type : 
    CommonGetTargetRotationComponent.IResultVector3,
    IDynamicReference,
    IDynamicCopy<CommonGetTargetRotationComponent.IResultVector3>,
    IReference
  {
    public SharedPVector3 value;

    public void SafeSetReferenceID(int id) => this.value?.SafeSetReferenceID(id);

    public CommonGetTargetRotationComponent.IResultVector3 Copy()
    {
      CommonGetTargetRotationComponent.Vector3Type vector3Type = ReferencePool.Acquire<CommonGetTargetRotationComponent.Vector3Type>();
      vector3Type.value = this.value?.Copy();
      return (CommonGetTargetRotationComponent.IResultVector3) vector3Type;
    }

    public void Clear()
    {
      SharedPVector3 reference = this.value;
      if (reference == null)
        return;
      ((IReference) reference).Release();
    }

    public void SetValue(Vector3 value) => this.value?.SetValue(value);

    public Vector3 GetValue() => this.value.Value;
  }

  public class XYZType : 
    CommonGetTargetRotationComponent.IResultVector3,
    IDynamicReference,
    IDynamicCopy<CommonGetTargetRotationComponent.IResultVector3>,
    IReference
  {
    public SharedPFloat value_X;
    public SharedPFloat value_Y;
    public SharedPFloat value_Z;

    public void SafeSetReferenceID(int id)
    {
      this.value_X?.SafeSetReferenceID(id);
      this.value_Y?.SafeSetReferenceID(id);
      this.value_Z?.SafeSetReferenceID(id);
    }

    public CommonGetTargetRotationComponent.IResultVector3 Copy()
    {
      CommonGetTargetRotationComponent.XYZType xyzType = ReferencePool.Acquire<CommonGetTargetRotationComponent.XYZType>();
      xyzType.value_X = this.value_X?.Copy();
      xyzType.value_Y = this.value_Y?.Copy();
      xyzType.value_Z = this.value_Z?.Copy();
      return (CommonGetTargetRotationComponent.IResultVector3) xyzType;
    }

    public void Clear()
    {
      SharedPFloat valueX = this.value_X;
      if (valueX != null)
        ((IReference) valueX).Release();
      SharedPFloat valueY = this.value_Y;
      if (valueY != null)
        ((IReference) valueY).Release();
      SharedPFloat valueZ = this.value_Z;
      if (valueZ == null)
        return;
      ((IReference) valueZ).Release();
    }

    public void SetValue(Vector3 value)
    {
      this.value_X?.SetValue(value.x);
      this.value_Y?.SetValue(value.y);
      this.value_Z?.SetValue(value.z);
    }

    public Vector3 GetValue()
    {
      return new Vector3(this.value_X.Value, this.value_Y.Value, this.value_Z.Value);
    }
  }

  public interface IGetRotation : 
    IDynamicReference,
    IDynamicCopy<CommonGetTargetRotationComponent.IGetRotation>,
    IReference
  {
    bool Invoke(CommonGetTargetRotationComponent com, ref Vector3 resultRot);
  }

  public class LookAtPoint : 
    CommonGetTargetRotationComponent.IGetRotation,
    IDynamicReference,
    IDynamicCopy<CommonGetTargetRotationComponent.IGetRotation>,
    IReference
  {
    public SharedPBool m_UseCustomStartPoint;
    public TargetType m_StartType;
    public TPSData.PointType m_StartPoint;
    public CommonGetTargetRotationComponent.IResultVector3 startPointPos;
    public CommonGetTargetRotationComponent.IResultVector3 pointPos;

    public void SafeSetReferenceID(int id)
    {
      this.m_UseCustomStartPoint?.SafeSetReferenceID(id);
      this.startPointPos?.SafeSetReferenceID(id);
      this.pointPos?.SafeSetReferenceID(id);
    }

    public CommonGetTargetRotationComponent.IGetRotation Copy()
    {
      CommonGetTargetRotationComponent.LookAtPoint lookAtPoint = ReferencePool.Acquire<CommonGetTargetRotationComponent.LookAtPoint>();
      lookAtPoint.m_UseCustomStartPoint = this.m_UseCustomStartPoint?.Copy();
      lookAtPoint.m_StartType = this.m_StartType;
      lookAtPoint.startPointPos = this.startPointPos?.Copy();
      lookAtPoint.m_StartPoint = this.m_StartPoint;
      lookAtPoint.pointPos = this.pointPos?.Copy();
      return (CommonGetTargetRotationComponent.IGetRotation) lookAtPoint;
    }

    public bool Invoke(CommonGetTargetRotationComponent com, ref Vector3 resultRot)
    {
      TargetType startType = this.m_StartType;
      BeUnit caster = com.Caster;
      BaseUnit self = com.Self;
      BeUnit owner = com.Owner;
      if (this.startPointPos != null)
      {
        if (this.pointPos == null)
        {
          LogManager.LogError("[朝向类的自身方向] 目标点坐标 为null !");
          return false;
        }
        Vector3 end = this.pointPos.GetValue();
        Vector3 start = this.startPointPos.GetValue();
        resultRot = end - start;
        Debug.DrawLine(start, end, Color.red, 5f, false);
        return true;
      }
      Vector3 end1 = this.pointPos.GetValue();
      SharedPBool customStartPoint = this.m_UseCustomStartPoint;
      Vector3 start1;
      if ((customStartPoint != null ? (customStartPoint.Value ? 1 : 0) : 0) != 0)
        start1 = CommonGetUnitComponent.GetUnitByType(caster, self, startType).beObject.GetPointPos(this.m_StartPoint);
      else if (owner != null && (UnityEngine.Object) owner.beObject != (UnityEngine.Object) null)
      {
        start1 = owner.beObject.GetPointPos(this.m_StartPoint);
      }
      else
      {
        LogManager.LogError("StartPoint Error owner or beObject == null !!!");
        start1 = Vector3.zero;
      }
      resultRot = end1 - start1;
      Debug.DrawLine(start1, end1, Color.red, 5f, false);
      return true;
    }

    public void Clear()
    {
      SharedPBool customStartPoint = this.m_UseCustomStartPoint;
      if (customStartPoint != null)
        ((IReference) customStartPoint).Release();
      CommonGetTargetRotationComponent.IResultVector3 startPointPos = this.startPointPos;
      if (startPointPos != null)
        ((IReference) startPointPos).Release();
      CommonGetTargetRotationComponent.IResultVector3 pointPos = this.pointPos;
      if (pointPos == null)
        return;
      ((IReference) pointPos).Release();
    }
  }

  public class LookAtTarget : 
    CommonGetTargetRotationComponent.IGetRotation,
    IDynamicReference,
    IDynamicCopy<CommonGetTargetRotationComponent.IGetRotation>,
    IReference
  {
    public SharedPBool m_UseCustomStartPoint;
    public TargetType m_StartType;
    public TPSData.PointType m_selfPoint;
    public CommonGetTargetRotationComponent.IResultVector3 startPointPos;
    public TargetType m_TargetType;
    public TPSData.PointType m_TargetPoint;
    public SharedPBeUnit m_dynamicTarget;

    public void SafeSetReferenceID(int id)
    {
      this.m_UseCustomStartPoint?.SafeSetReferenceID(id);
      this.m_dynamicTarget?.SafeSetReferenceID(id);
    }

    public CommonGetTargetRotationComponent.IGetRotation Copy()
    {
      CommonGetTargetRotationComponent.LookAtTarget lookAtTarget = ReferencePool.Acquire<CommonGetTargetRotationComponent.LookAtTarget>();
      lookAtTarget.m_UseCustomStartPoint = this.m_UseCustomStartPoint.Copy();
      lookAtTarget.m_StartType = this.m_StartType;
      lookAtTarget.m_selfPoint = this.m_selfPoint;
      lookAtTarget.startPointPos = this.startPointPos?.Copy();
      lookAtTarget.m_TargetType = this.m_TargetType;
      lookAtTarget.m_TargetPoint = this.m_TargetPoint;
      lookAtTarget.m_dynamicTarget = this.m_dynamicTarget?.Copy();
      return (CommonGetTargetRotationComponent.IGetRotation) lookAtTarget;
    }

    public bool Invoke(CommonGetTargetRotationComponent com, ref Vector3 resultRot)
    {
      TargetType targetType = this.m_TargetType;
      BeUnit caster = com.Caster;
      BaseUnit self = com.Self;
      BeUnit owner = com.Owner;
      BeUnit beUnit = this.m_dynamicTarget?.Value ?? CommonGetUnitComponent.GetUnitByType(caster, self, targetType);
      if (beUnit == null || beUnit.IsDead)
        return false;
      Vector3 pointPos = beUnit.beObject.GetPointPos(this.m_TargetPoint);
      SharedPBool customStartPoint = this.m_UseCustomStartPoint;
      Vector3 start;
      if ((customStartPoint != null ? (customStartPoint.Value ? 1 : 0) : 0) != 0)
      {
        TargetType startType = this.m_StartType;
        BeUnit unitByType = CommonGetUnitComponent.GetUnitByType(caster, self, startType);
        CommonGetTargetRotationComponent.IResultVector3 startPointPos = this.startPointPos;
        start = startPointPos != null ? startPointPos.GetValue() : (unitByType != null ? unitByType.beObject.transform.position : owner.beObject.transform.position);
      }
      else if (owner != null && (UnityEngine.Object) owner.beObject != (UnityEngine.Object) null)
      {
        CommonGetTargetRotationComponent.IResultVector3 startPointPos = this.startPointPos;
        start = startPointPos != null ? startPointPos.GetValue() : owner.beObject.transform.position;
      }
      else
      {
        LogManager.LogError("StartPoint Error owner or beObject == null !!!");
        CommonGetTargetRotationComponent.IResultVector3 startPointPos = this.startPointPos;
        start = startPointPos != null ? startPointPos.GetValue() : Vector3.zero;
      }
      resultRot = pointPos - start;
      Debug.DrawLine(start, pointPos, Color.red, 5f, false);
      return true;
    }

    public void Clear()
    {
      SharedPBool customStartPoint = this.m_UseCustomStartPoint;
      if (customStartPoint != null)
        ((IReference) customStartPoint).Release();
      CommonGetTargetRotationComponent.IResultVector3 startPointPos = this.startPointPos;
      if (startPointPos != null)
        ((IReference) startPointPos).Release();
      SharedPBeUnit dynamicTarget = this.m_dynamicTarget;
      if (dynamicTarget == null)
        return;
      ((IReference) dynamicTarget).Release();
    }
  }

  public class ByCrossHairRaycast : 
    CommonGetTargetRotationComponent.IGetRotation,
    IDynamicReference,
    IDynamicCopy<CommonGetTargetRotationComponent.IGetRotation>,
    IReference
  {
    public SharedPFloat m_Distance;
    public MyLayerMask impactLayers;
    public CommonGetTargetRotationComponent.IOffset DirOffset;
    public SharedPFloat calCrossHairRadius;
    public SharedPVector3 pos;
    public SharedPVector3 normal;
    public SharedPGameObject collider;
    public SharedPBeUnit BeUnit;
    public SharedPBool bHit;

    public void SafeSetReferenceID(int uid)
    {
      this.m_Distance?.SafeSetReferenceID(uid);
      this.DirOffset?.SafeSetReferenceID(uid);
      this.calCrossHairRadius?.SafeSetReferenceID(uid);
      this.normal?.SafeSetReferenceID(uid);
      this.collider?.SafeSetReferenceID(uid);
      this.pos?.SafeSetReferenceID(uid);
      this.BeUnit?.SafeSetReferenceID(uid);
      this.bHit?.SafeSetReferenceID(uid);
    }

    public CommonGetTargetRotationComponent.IGetRotation Copy()
    {
      CommonGetTargetRotationComponent.ByCrossHairRaycast crossHairRaycast = ReferencePool.Acquire<CommonGetTargetRotationComponent.ByCrossHairRaycast>();
      crossHairRaycast.m_Distance = this.m_Distance?.Copy();
      crossHairRaycast.impactLayers = this.impactLayers;
      crossHairRaycast.DirOffset = this.DirOffset?.Copy();
      crossHairRaycast.calCrossHairRadius = this.calCrossHairRadius?.Copy();
      crossHairRaycast.normal = this.normal?.Copy();
      crossHairRaycast.collider = this.collider?.Copy();
      crossHairRaycast.pos = this.pos?.Copy();
      crossHairRaycast.BeUnit = this.BeUnit?.Copy();
      crossHairRaycast.bHit = this.bHit?.Copy();
      return (CommonGetTargetRotationComponent.IGetRotation) crossHairRaycast;
    }

    public void Clear()
    {
      SharedPFloat distance = this.m_Distance;
      if (distance != null)
        ((IReference) distance).Release();
      CommonGetTargetRotationComponent.IOffset dirOffset = this.DirOffset;
      if (dirOffset != null)
        ((IReference) dirOffset).Release();
      SharedPFloat calCrossHairRadius = this.calCrossHairRadius;
      if (calCrossHairRadius != null)
        ((IReference) calCrossHairRadius).Release();
      SharedPVector3 normal = this.normal;
      if (normal != null)
        ((IReference) normal).Release();
      SharedPGameObject collider = this.collider;
      if (collider != null)
        ((IReference) collider).Release();
      SharedPVector3 pos = this.pos;
      if (pos != null)
        ((IReference) pos).Release();
      SharedPBeUnit beUnit = this.BeUnit;
      if (beUnit != null)
        ((IReference) beUnit).Release();
      SharedPBool bHit = this.bHit;
      if (bHit == null)
        return;
      ((IReference) bHit).Release();
    }

    public bool Invoke(CommonGetTargetRotationComponent com, ref Vector3 resultRot)
    {
      SharedPFloat calCrossHairRadius = this.calCrossHairRadius;
      double radius = calCrossHairRadius != null ? (double) calCrossHairRadius.Value : -1.0;
      Vector3 start = Utility.CameraPosition();
      Vector3 resultDir = Utility.CrossDirection((float) radius);
      if (Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle && com.Caster is CharacterUnit caster && !caster.Invalid())
        resultDir = caster.CrossDirection();
      this.DirOffset?.OffsetRotation(com, ref resultDir);
      Vector3 vector3_1 = start;
      Vector3 vector3_2 = resultDir;
      SharedPFloat distance = this.m_Distance;
      double num = distance != null ? (double) distance.Value : 1.0;
      Vector3 vector3_3 = vector3_2 * (float) num;
      Vector3 end1 = vector3_1 + vector3_3;
      RaycastHit hitInfo;
      bool flag = Physics.Linecast(start, end1, out hitInfo, (int) this.impactLayers);
      this.bHit?.SetValue(flag);
      Vector3 end2;
      if (flag)
      {
        end2 = hitInfo.point;
        resultRot = resultDir;
        this.normal?.SetValue(hitInfo.normal);
        this.collider?.SetValue(hitInfo.collider.gameObject);
        this.pos?.SetValue(hitInfo.point);
        this.BeUnit?.SetValue(hitInfo.collider.gameObject.TryGetBeUnit());
      }
      else
      {
        end2 = end1;
        resultRot = resultDir;
        this.normal?.SetValue(Vector3.zero);
        this.collider?.SetValue((GameObject) null);
        this.pos?.SetValue(new Vector3(0.0f, -9999f, 0.0f));
        this.BeUnit?.SetValue((BeUnit) null);
      }
      Debug.DrawLine(start, end2, Color.red, 5f, false);
      return true;
    }
  }
}

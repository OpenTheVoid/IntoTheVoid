// Decompiled with JetBrains decompiler
// Type: CommonGetPosAndRotationComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer.Input;
using DrawSystem;
using GameFramework;
using Sirenix.OdinInspector;
using System;
using System.Collections;
using TPS.RunTime;
using TPS.RunTime.Battle;
using TPS.RunTime.Map;
using TPS.Spawner;
using TPSData;
using Unity.Profiling;
using UnityEngine;

using Utility = TPS.RunTime.Utility;

#nullable disable
public class CommonGetPosAndRotationComponent : CommonComponentBase
{
  public CommonGetPosAndRotationComponent.IGetPosAndRotation[] Func;
  public CommonGetPosAndRotationComponent.IOffset PosOffset;
  public SharedPBool m_ProjectionOnGround;
  public CommonGetPosAndRotationComponent.IResultVector3 R_Postion;
  public CommonGetPosAndRotationComponent.IResultVector3 R_Rotation;
  private static readonly ProfilerMarker s_PreparePerfMarker = new ProfilerMarker(nameof (CommonGetPosAndRotationComponent));

  public override void EditorInit()
  {
    this.m_ProjectionOnGround = SharedPBool.Acquire();
    this.Func = new CommonGetPosAndRotationComponent.IGetPosAndRotation[0];
    this.R_Postion = (CommonGetPosAndRotationComponent.IResultVector3) new CommonGetPosAndRotationComponent.Vector3TypeRot();
    this.R_Postion.EditorInit();
    this.R_Rotation = (CommonGetPosAndRotationComponent.IResultVector3) new CommonGetPosAndRotationComponent.Vector3TypeRot();
    this.R_Rotation.EditorInit();
    this.PosOffset = (CommonGetPosAndRotationComponent.IOffset) new CommonGetPosAndRotationComponent.LocalOffset();
    this.PosOffset.EditorInit();
  }

  public override void OnAwake(int uid)
  {
    CommonGetPosAndRotationComponent.IGetPosAndRotation[] func = this.Func;
    if (func != null)
      func.SafeSetReferenceID(uid);
    this.PosOffset?.SafeSetReferenceID(uid);
    this.m_ProjectionOnGround?.SafeSetReferenceID(uid);
    this.R_Postion?.SafeSetReferenceID(uid);
    this.R_Rotation?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonGetPosAndRotationComponent rotationComponent = ReferencePool.Acquire<CommonGetPosAndRotationComponent>();
    CommonGetPosAndRotationComponent.IGetPosAndRotation[] func = this.Func;
    rotationComponent.Func = func != null ? func.Copy() : (CommonGetPosAndRotationComponent.IGetPosAndRotation[]) null;
    rotationComponent.PosOffset = this.PosOffset?.Copy();
    rotationComponent.m_ProjectionOnGround = this.m_ProjectionOnGround?.Copy();
    rotationComponent.R_Postion = this.R_Postion?.Copy();
    rotationComponent.R_Rotation = this.R_Rotation?.Copy();
    return (IComponent) rotationComponent;
  }

  public override void Clear()
  {
    CommonGetPosAndRotationComponent.IGetPosAndRotation[] func = this.Func;
    if (func != null)
      func.Release();
    CommonGetPosAndRotationComponent.IOffset posOffset = this.PosOffset;
    if (posOffset != null)
      ((IReference) posOffset).Release();
    SharedPBool projectionOnGround = this.m_ProjectionOnGround;
    if (projectionOnGround != null)
      ((IReference) projectionOnGround).Release();
    CommonGetPosAndRotationComponent.IResultVector3 rPostion = this.R_Postion;
    if (rPostion != null)
      ((IReference) rPostion).Release();
    CommonGetPosAndRotationComponent.IResultVector3 rRotation = this.R_Rotation;
    if (rRotation == null)
      return;
    ((IReference) rRotation).Release();
  }

  public override bool IsStateless => true;

  public override bool OnEnter()
  {
    this.OnEnter(this.Self);
    return true;
  }

  public override void OnEnter(BaseUnit context)
  {
    if (context == null)
      return;
    int uid = context.UID;
    using (CommonGetPosAndRotationComponent.s_PreparePerfMarker.Auto())
    {
      Vector3 zero1 = Vector3.zero;
      this.R_Postion?.SetValue(uid, zero1);
      Vector3 vector3 = Vector3.zero;
      Vector3 zero2 = Vector3.zero;
      zero1.SetNaN();
      vector3.SetNaN();
      if (this.Func == null)
        return;
      for (int index = 0; index < this.Func.Length; ++index)
      {
        bool forceGetDefaultValue = index == this.Func.Length - 1;
        if (this.Func[index] != null && this.Func[index].Invoke(this, uid, context, ref zero1, ref vector3, ref zero2, forceGetDefaultValue))
          break;
      }
      bool? nullable;
      if (!vector3.IsNaN())
      {
        this.PosOffset?.OffsetRotation(this, uid, context, ref vector3);
        nullable = this.m_ProjectionOnGround?.GetValue(uid);
        if (1 == (nullable ?? default ? 1 : 0) & nullable.HasValue && ((double) vector3.x != 0.0 || (double) vector3.y <= 0.0 || (double) vector3.z != 0.0))
          vector3 = Vector3.ProjectOnPlane(vector3, Vector3.up);
        this.R_Rotation?.SetValue(uid, vector3);
      }
      if (zero1.IsNaN())
        return;
      this.PosOffset?.OffsetPosition(this, uid, context, ref zero1, zero2);
      nullable = this.m_ProjectionOnGround?.GetValue(uid);
      if (1 == (nullable ?? default ? 1 : 0) & nullable.HasValue)
        Utility.ProjectionOnGround(ref zero1);
      this.R_Postion?.SetValue(uid, zero1);
    }
  }

  public override bool OnExit() => true;

  public static IEnumerable IGetPosAndRotation_DropDown()
  {
    ValueDropdownList<CommonGetPosAndRotationComponent.IGetPosAndRotation> valueDropdownList = new ValueDropdownList<CommonGetPosAndRotationComponent.IGetPosAndRotation>();
    foreach (System.Type type in EditorTool.GetAllChildClassByInterface(typeof (CommonGetPosAndRotationComponent.IGetPosAndRotation)))
    {
      object[] customAttributes = type.GetCustomAttributes(typeof (LabelTextAttribute), false);
      if (customAttributes.Length != 0)
      {
        object obj = customAttributes[0];
        CommonGetPosAndRotationComponent.IGetPosAndRotation instance = (CommonGetPosAndRotationComponent.IGetPosAndRotation) Activator.CreateInstance(type);
        instance.EditorInit();
        valueDropdownList.Add(((LabelTextAttribute) obj).Text, instance);
      }
      else
      {
        CommonGetPosAndRotationComponent.IGetPosAndRotation instance = (CommonGetPosAndRotationComponent.IGetPosAndRotation) Activator.CreateInstance(type);
        instance.EditorInit();
        valueDropdownList.Add(type.Name, instance);
      }
    }
    return (IEnumerable) valueDropdownList;
  }

  public interface IOffset : 
    IDynamicReference,
    IDynamicCopy<CommonGetPosAndRotationComponent.IOffset>,
    IReference,
    IDynamicEditorInit
  {
    void OffsetPosition(
      CommonGetPosAndRotationComponent com,
      int uid,
      BaseUnit context,
      ref Vector3 position,
      Vector3 zDir);

    void OffsetRotation(
      CommonGetPosAndRotationComponent com,
      int uid,
      BaseUnit context,
      ref Vector3 resultDir);
  }

  public class WorldOffset : 
    CommonGetPosAndRotationComponent.IOffset,
    IDynamicReference,
    IDynamicCopy<CommonGetPosAndRotationComponent.IOffset>,
    IReference,
    IDynamicEditorInit
  {
    public SharedPVector3 m_PosOffset;
    public SharedPVector3 m_RotOffset;

    public void EditorInit()
    {
      this.m_PosOffset = SharedPVector3.Acquire();
      this.m_RotOffset = SharedPVector3.Acquire();
    }

    public void SafeSetReferenceID(int id)
    {
      this.m_PosOffset?.SafeSetReferenceID(id);
      this.m_RotOffset?.SafeSetReferenceID(id);
    }

    public CommonGetPosAndRotationComponent.IOffset Copy()
    {
      CommonGetPosAndRotationComponent.WorldOffset worldOffset = ReferencePool.Acquire<CommonGetPosAndRotationComponent.WorldOffset>();
      worldOffset.m_PosOffset = this.m_PosOffset?.Copy();
      worldOffset.m_RotOffset = this.m_RotOffset?.Copy();
      return (CommonGetPosAndRotationComponent.IOffset) worldOffset;
    }

    public void OffsetPosition(
      CommonGetPosAndRotationComponent com,
      int uid,
      BaseUnit context,
      ref Vector3 position,
      Vector3 zDir)
    {
      SharedPVector3 posOffset = this.m_PosOffset;
      Vector3 offset = posOffset != null ? posOffset.GetValue(uid) : Vector3.zero;
      if (zDir != Vector3.zero)
        position = Utility.OffsetPosByZDir(position, zDir, offset);
      else
        position += offset;
    }

    public void OffsetRotation(
      CommonGetPosAndRotationComponent com,
      int uid,
      BaseUnit context,
      ref Vector3 resultDir)
    {
      ref Vector3 local = ref resultDir;
      SharedPVector3 rotOffset = this.m_RotOffset;
      Vector3 vector3 = Quaternion.Euler(rotOffset != null ? rotOffset.GetValue(uid) : Vector3.zero) * resultDir;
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
    CommonGetPosAndRotationComponent.IOffset,
    IDynamicReference,
    IDynamicCopy<CommonGetPosAndRotationComponent.IOffset>,
    IReference,
    IDynamicEditorInit
  {
    public SharedPVector3 m_PosOffset;
    public SharedPVector3 m_RotOffset;

    public void EditorInit()
    {
      this.m_PosOffset = SharedPVector3.Acquire();
      this.m_RotOffset = SharedPVector3.Acquire();
    }

    public void SafeSetReferenceID(int id)
    {
      this.m_PosOffset?.SafeSetReferenceID(id);
      this.m_RotOffset?.SafeSetReferenceID(id);
    }

    public CommonGetPosAndRotationComponent.IOffset Copy()
    {
      CommonGetPosAndRotationComponent.LocalOffset localOffset = ReferencePool.Acquire<CommonGetPosAndRotationComponent.LocalOffset>();
      localOffset.m_PosOffset = this.m_PosOffset?.Copy();
      localOffset.m_RotOffset = this.m_RotOffset?.Copy();
      return (CommonGetPosAndRotationComponent.IOffset) localOffset;
    }

    public void OffsetPosition(
      CommonGetPosAndRotationComponent com,
      int uid,
      BaseUnit context,
      ref Vector3 position,
      Vector3 zDir)
    {
      BeUnit ownerFromContext = CommonComponentBase.GetOwnerFromContext(context, com.Type);
      if (ownerFromContext == null || (UnityEngine.Object) ownerFromContext.beObject == (UnityEngine.Object) null)
        return;
      Transform transform = ownerFromContext.beObject.transform;
      Vector3 position1 = transform.InverseTransformDirection(position);
      Vector3 direction;
      if (zDir != Vector3.zero)
      {
        Vector3 zDir1 = transform.InverseTransformDirection(zDir);
        direction = Utility.OffsetPosByZDir(position1, zDir1, this.m_PosOffset.GetValue(uid));
      }
      else
        direction = position1 + this.m_PosOffset.GetValue(uid);
      position = transform.TransformDirection(direction);
    }

    public void OffsetRotation(
      CommonGetPosAndRotationComponent com,
      int uid,
      BaseUnit context,
      ref Vector3 resultDir)
    {
      BeUnit ownerFromContext = CommonComponentBase.GetOwnerFromContext(context, com.Type);
      if (ownerFromContext == null || (UnityEngine.Object) ownerFromContext.beObject == (UnityEngine.Object) null)
        return;
      Transform transform = ownerFromContext.beObject.transform;
      Vector3 vector3 = transform.InverseTransformDirection(resultDir);
      SharedPVector3 rotOffset = this.m_RotOffset;
      Vector3 direction = Quaternion.Euler(rotOffset != null ? rotOffset.GetValue(uid) : Vector3.zero) * vector3;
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
    IDynamicCopy<CommonGetPosAndRotationComponent.IResultVector3>,
    IReference,
    IDynamicEditorInit
  {
    void SetValue(int uid, Vector3 value);
  }

  public class Vector3TypeRot : 
    CommonGetPosAndRotationComponent.IResultVector3,
    IDynamicReference,
    IDynamicCopy<CommonGetPosAndRotationComponent.IResultVector3>,
    IReference,
    IDynamicEditorInit
  {
    public SharedPVector3 Value;

    public void EditorInit() => this.Value = SharedPVector3.Acquire();

    public void SafeSetReferenceID(int id) => this.Value?.SafeSetReferenceID(id);

    public CommonGetPosAndRotationComponent.IResultVector3 Copy()
    {
      CommonGetPosAndRotationComponent.Vector3TypeRot vector3TypeRot = ReferencePool.Acquire<CommonGetPosAndRotationComponent.Vector3TypeRot>();
      vector3TypeRot.Value = this.Value?.Copy();
      return (CommonGetPosAndRotationComponent.IResultVector3) vector3TypeRot;
    }

    public void Clear()
    {
      SharedPVector3 reference = this.Value;
      if (reference == null)
        return;
      ((IReference) reference).Release();
    }

    public void SetValue(int uid, Vector3 value) => this.Value?.SetValue(uid, value);
  }

  public class XYZTypeRot : 
    CommonGetPosAndRotationComponent.IResultVector3,
    IDynamicReference,
    IDynamicCopy<CommonGetPosAndRotationComponent.IResultVector3>,
    IReference,
    IDynamicEditorInit
  {
    public SharedPFloat Value_X;
    public SharedPFloat Value_Y;
    public SharedPFloat Value_Z;

    public void EditorInit()
    {
      this.Value_X = SharedPFloat.Acquire();
      this.Value_Y = SharedPFloat.Acquire();
      this.Value_Z = SharedPFloat.Acquire();
    }

    public void SafeSetReferenceID(int id)
    {
      this.Value_X?.SafeSetReferenceID(id);
      this.Value_Y?.SafeSetReferenceID(id);
      this.Value_Z?.SafeSetReferenceID(id);
    }

    public CommonGetPosAndRotationComponent.IResultVector3 Copy()
    {
      CommonGetPosAndRotationComponent.XYZTypeRot xyzTypeRot = ReferencePool.Acquire<CommonGetPosAndRotationComponent.XYZTypeRot>();
      xyzTypeRot.Value_X = this.Value_X?.Copy();
      xyzTypeRot.Value_Y = this.Value_Y?.Copy();
      xyzTypeRot.Value_Z = this.Value_Z?.Copy();
      return (CommonGetPosAndRotationComponent.IResultVector3) xyzTypeRot;
    }

    public void Clear()
    {
      SharedPFloat valueX = this.Value_X;
      if (valueX != null)
        ((IReference) valueX).Release();
      SharedPFloat valueY = this.Value_Y;
      if (valueY != null)
        ((IReference) valueY).Release();
      SharedPFloat valueZ = this.Value_Z;
      if (valueZ == null)
        return;
      ((IReference) valueZ).Release();
    }

    public void SetValue(int uid, Vector3 value)
    {
      this.Value_X?.SetValue(uid, value.x);
      this.Value_Y?.SetValue(uid, value.y);
      this.Value_Z?.SetValue(uid, value.z);
    }
  }

  public interface IGetPosAndRotation : 
    IDynamicReference,
    IDynamicCopy<CommonGetPosAndRotationComponent.IGetPosAndRotation>,
    IReference,
    IDynamicEditorInit
  {
    bool Invoke(
      CommonGetPosAndRotationComponent com,
      int uid,
      BaseUnit context,
      ref Vector3 resultPos,
      ref Vector3 resultRot,
      ref Vector3 zDir,
      bool forceGetDefaultValue);
  }

  public class ByGameObject : 
    CommonGetPosAndRotationComponent.IGetPosAndRotation,
    IDynamicReference,
    IDynamicCopy<CommonGetPosAndRotationComponent.IGetPosAndRotation>,
    IReference,
    IDynamicEditorInit
  {
    public SharedPGameObject DynamicGameObject;

    public void EditorInit() => this.DynamicGameObject = ReferencePool.Acquire<SharedPGameObject>();

    public void SafeSetReferenceID(int id) => this.DynamicGameObject?.SafeSetReferenceID(id);

    public CommonGetPosAndRotationComponent.IGetPosAndRotation Copy()
    {
      CommonGetPosAndRotationComponent.ByGameObject byGameObject = ReferencePool.Acquire<CommonGetPosAndRotationComponent.ByGameObject>();
      byGameObject.DynamicGameObject = this.DynamicGameObject?.Copy();
      return (CommonGetPosAndRotationComponent.IGetPosAndRotation) byGameObject;
    }

    public void Clear()
    {
      SharedPGameObject dynamicGameObject = this.DynamicGameObject;
      if (dynamicGameObject == null)
        return;
      ((IReference) dynamicGameObject).Release();
    }

    public bool Invoke(
      CommonGetPosAndRotationComponent com,
      int uid,
      BaseUnit context,
      ref Vector3 resultPos,
      ref Vector3 resultRot,
      ref Vector3 zDir,
      bool forceGetDefaultValue)
    {
      GameObject gameObject = this.DynamicGameObject?.GetValue(uid);
      if ((UnityEngine.Object) gameObject == (UnityEngine.Object) null)
        return false;
      resultPos = gameObject.transform.position;
      resultRot = gameObject.transform.localEulerAngles;
      return true;
    }
  }

  public class ByTarget : 
    CommonGetPosAndRotationComponent.IGetPosAndRotation,
    IDynamicReference,
    IDynamicCopy<CommonGetPosAndRotationComponent.IGetPosAndRotation>,
    IReference,
    IDynamicEditorInit
  {
    public TargetType m_TargetType;
    public TPSData.PointType m_TargetPoint;
    public SharedPBeUnit m_dynamicTarget;
    public CommonGetPosAndRotationComponent.IOffset DirOffset;
    public SharedPBeUnit targetUnit;
    public SharedPBool targetHave;

    public void EditorInit()
    {
      this.m_dynamicTarget = ReferencePool.Acquire<SharedPBeUnit>();
      this.targetUnit = ReferencePool.Acquire<SharedPBeUnit>();
      this.targetHave = ReferencePool.Acquire<SharedPBool>();
    }

    public void SafeSetReferenceID(int id)
    {
      this.m_dynamicTarget?.SafeSetReferenceID(id);
      this.DirOffset?.SafeSetReferenceID(id);
      this.targetUnit?.SafeSetReferenceID(id);
      this.targetHave?.SafeSetReferenceID(id);
    }

    public CommonGetPosAndRotationComponent.IGetPosAndRotation Copy()
    {
      CommonGetPosAndRotationComponent.ByTarget byTarget = ReferencePool.Acquire<CommonGetPosAndRotationComponent.ByTarget>();
      byTarget.m_TargetType = this.m_TargetType;
      byTarget.m_TargetPoint = this.m_TargetPoint;
      byTarget.m_dynamicTarget = this.m_dynamicTarget?.Copy();
      byTarget.DirOffset = this.DirOffset?.Copy();
      byTarget.targetUnit = this.targetUnit?.Copy();
      byTarget.targetHave = this.targetHave?.Copy();
      return (CommonGetPosAndRotationComponent.IGetPosAndRotation) byTarget;
    }

    public void Clear()
    {
      SharedPBeUnit dynamicTarget = this.m_dynamicTarget;
      if (dynamicTarget != null)
        ((IReference) dynamicTarget).Release();
      CommonGetPosAndRotationComponent.IOffset dirOffset = this.DirOffset;
      if (dirOffset != null)
        ((IReference) dirOffset).Release();
      SharedPBeUnit targetUnit = this.targetUnit;
      if (targetUnit != null)
        ((IReference) targetUnit).Release();
      SharedPBool targetHave = this.targetHave;
      if (targetHave == null)
        return;
      ((IReference) targetHave).Release();
    }

    public bool Invoke(
      CommonGetPosAndRotationComponent com,
      int uid,
      BaseUnit context,
      ref Vector3 resultPos,
      ref Vector3 resultRot,
      ref Vector3 zDir,
      bool forceGetDefaultValue)
    {
      TargetType targetType = this.m_TargetType;
      BeUnit casterFromContext = CommonComponentBase.GetCasterFromContext(context);
      BaseUnit self = context;
      BeUnit ownerFromContext = CommonComponentBase.GetOwnerFromContext(context, com.Type);
      BeUnit beUnit = this.m_dynamicTarget?.GetValue(uid) ?? CommonGetUnitComponent.GetUnitByType(casterFromContext, self, targetType);
      if (beUnit != null && (UnityEngine.Object) beUnit.beObject != (UnityEngine.Object) null)
      {
        resultPos = beUnit.beObject.GetPointPos(this.m_TargetPoint);
        resultRot = beUnit.beObject.transform.rotation.eulerAngles;
        this.targetUnit?.SetValue(uid, beUnit);
        if (targetType == TargetType.当前攻击目标)
          zDir = casterFromContext == null || (UnityEngine.Object) casterFromContext.beObject == (UnityEngine.Object) null ? Vector3.zero : resultPos - casterFromContext.beObject.transform.position;
        if (this.DirOffset != null)
        {
          Vector3 pointPos = ownerFromContext.beObject.GetPointPos(TPSData.PointType.origin);
          float num = Vector3.Distance(pointPos, resultPos);
          this.DirOffset?.OffsetRotation(com, uid, context, ref zDir);
          resultPos = pointPos + num * zDir.normalized;
          if (GlobalConfig.instance.drawLine)
          {
            DrawInGame.DrawPointAndHideDelayed(5f, pointPos, Color.white);
            DrawInGame.DrawPointAndHideDelayed(5f, resultPos, Color.white);
            DrawInGame.DrawLineAndHideDelayed(5f, pointPos, resultPos, Color.cyan);
          }
        }
        if (this.targetHave != null)
          this.targetHave.SetValue(uid, true);
        return true;
      }
      if (this.targetHave != null)
        this.targetHave.SetValue(uid, false);
      return false;
    }
  }

  public class LookAtTarget : 
    CommonGetPosAndRotationComponent.IGetPosAndRotation,
    IDynamicReference,
    IDynamicCopy<CommonGetPosAndRotationComponent.IGetPosAndRotation>,
    IReference,
    IDynamicEditorInit
  {
    public TPSData.PointType m_selfPoint;
    public TargetType m_TargetType;
    public TPSData.PointType m_TargetPoint;
    public SharedPBeUnit m_dynamicTarget;

    public void SafeSetReferenceID(int id) => this.m_dynamicTarget?.SafeSetReferenceID(id);

    public CommonGetPosAndRotationComponent.IGetPosAndRotation Copy()
    {
      CommonGetPosAndRotationComponent.LookAtTarget lookAtTarget = ReferencePool.Acquire<CommonGetPosAndRotationComponent.LookAtTarget>();
      lookAtTarget.m_TargetType = this.m_TargetType;
      lookAtTarget.m_TargetPoint = this.m_TargetPoint;
      lookAtTarget.m_selfPoint = this.m_selfPoint;
      lookAtTarget.m_dynamicTarget = this.m_dynamicTarget?.Copy();
      return (CommonGetPosAndRotationComponent.IGetPosAndRotation) lookAtTarget;
    }

    public bool Invoke(
      CommonGetPosAndRotationComponent com,
      int uid,
      BaseUnit context,
      ref Vector3 resultPos,
      ref Vector3 resultRot,
      ref Vector3 zDir,
      bool forceGetDefaultValue)
    {
      TargetType targetType = this.m_TargetType;
      BeUnit casterFromContext = CommonComponentBase.GetCasterFromContext(context);
      BaseUnit self = context;
      BeUnit ownerFromContext = CommonComponentBase.GetOwnerFromContext(context, com.Type);
      BeUnit beUnit = this.m_dynamicTarget?.GetValue(uid) ?? CommonGetUnitComponent.GetUnitByType(casterFromContext, self, targetType);
      if (beUnit == null || !((UnityEngine.Object) beUnit.beObject != (UnityEngine.Object) null) || beUnit.IsDead)
        return false;
      Vector3 pointPos = ownerFromContext.beObject.GetPointPos(this.m_selfPoint);
      resultPos = beUnit.beObject.GetPointPos(this.m_TargetPoint);
      resultRot = resultPos - pointPos;
      zDir = targetType == TargetType.当前攻击目标 ? resultPos - casterFromContext.beObject.transform.position : Vector3.zero;
      if (GlobalConfig.instance.drawLine)
      {
        DrawInGame.DrawPointAndHideDelayed(5f, pointPos, Color.white);
        DrawInGame.DrawPointAndHideDelayed(5f, resultPos, Color.white);
        DrawInGame.DrawLineAndHideDelayed(5f, pointPos, resultPos, Color.cyan);
      }
      return true;
    }

    public void Clear()
    {
      SharedPBeUnit dynamicTarget = this.m_dynamicTarget;
      if (dynamicTarget == null)
        return;
      ((IReference) dynamicTarget).Release();
    }

    public void EditorInit()
    {
    }
  }

  public class TargetLookAtlongDirection : 
    CommonGetPosAndRotationComponent.IGetPosAndRotation,
    IDynamicReference,
    IDynamicCopy<CommonGetPosAndRotationComponent.IGetPosAndRotation>,
    IReference,
    IDynamicEditorInit
  {
    public TargetType m_selfType;
    public TPSData.PointType m_selfPoint;
    public SharedPBeUnit m_dynamicself;
    public TargetType m_TargetType;
    public TPSData.PointType m_TargetPoint;
    public SharedPBeUnit m_dynamicTarget;
    public SharedPFloat distanceX;

    public void SafeSetReferenceID(int id)
    {
      this.m_dynamicTarget?.SafeSetReferenceID(id);
      this.distanceX?.SafeSetReferenceID(id);
    }

    public CommonGetPosAndRotationComponent.IGetPosAndRotation Copy()
    {
      CommonGetPosAndRotationComponent.TargetLookAtlongDirection lookAtlongDirection = ReferencePool.Acquire<CommonGetPosAndRotationComponent.TargetLookAtlongDirection>();
      lookAtlongDirection.m_TargetType = this.m_TargetType;
      lookAtlongDirection.m_TargetPoint = this.m_TargetPoint;
      lookAtlongDirection.m_selfPoint = this.m_selfPoint;
      lookAtlongDirection.m_selfType = this.m_selfType;
      lookAtlongDirection.distanceX = this.distanceX?.Copy();
      lookAtlongDirection.m_dynamicTarget = this.m_dynamicTarget?.Copy();
      lookAtlongDirection.m_dynamicself = this.m_dynamicself?.Copy();
      return (CommonGetPosAndRotationComponent.IGetPosAndRotation) lookAtlongDirection;
    }

    public bool Invoke(
      CommonGetPosAndRotationComponent com,
      int uid,
      BaseUnit context,
      ref Vector3 resultPos,
      ref Vector3 resultRot,
      ref Vector3 zDir,
      bool forceGetDefaultValue)
    {
      TargetType targetType = this.m_TargetType;
      TargetType selfType = this.m_selfType;
      BeUnit casterFromContext = CommonComponentBase.GetCasterFromContext(context);
      BaseUnit self = context;
      BeUnit beUnit1 = this.m_dynamicself?.GetValue(uid) ?? CommonGetUnitComponent.GetUnitByType(casterFromContext, self, selfType);
      BeUnit beUnit2 = this.m_dynamicTarget?.GetValue(uid) ?? CommonGetUnitComponent.GetUnitByType(casterFromContext, self, targetType);
      if (beUnit1 == null || !((UnityEngine.Object) beUnit1.beObject != (UnityEngine.Object) null) || beUnit1.IsDead)
        return false;
      Vector3 pointPos1 = beUnit1.beObject.GetPointPos(this.m_selfPoint);
      if (beUnit2 == null || !((UnityEngine.Object) beUnit2.beObject != (UnityEngine.Object) null) || beUnit2.IsDead)
        return false;
      Vector3 pointPos2 = beUnit2.beObject.GetPointPos(this.m_TargetPoint);
      Vector3 vector3_1 = pointPos1 - pointPos2;
      Vector3 normalized1 = vector3_1.normalized;
      vector3_1 = new Vector3(normalized1.x, 0.0f, normalized1.z);
      Vector3 normalized2 = vector3_1.normalized;
      Vector3 vector3_2 = pointPos2 + normalized2 * this.distanceX.GetValue(uid);
      resultPos = vector3_2;
      resultRot = resultPos - pointPos2;
      return true;
    }

    public void Clear()
    {
      SharedPBeUnit dynamicTarget = this.m_dynamicTarget;
      if (dynamicTarget != null)
        ((IReference) dynamicTarget).Release();
      SharedPBeUnit dynamicself = this.m_dynamicself;
      if (dynamicself != null)
        ((IReference) dynamicself).Release();
      SharedPFloat distanceX = this.distanceX;
      if (distanceX == null)
        return;
      ((IReference) distanceX).Release();
    }

    public void EditorInit()
    {
    }
  }

  public class ByRaycastDir : 
    CommonGetPosAndRotationComponent.IGetPosAndRotation,
    IDynamicReference,
    IDynamicCopy<CommonGetPosAndRotationComponent.IGetPosAndRotation>,
    IReference,
    IDynamicEditorInit
  {
    public SharedPBool m_UseCustomStartPoint;
    public TargetType m_StartType;
    public TPSData.PointType StartPointType;
    public DirectionType m_DirectionType;
    public SharedPFloat m_Distance;
    public SharedPFloat m_IgnoreDistance;
    public MyLayerMask impactLayers;
    public CommonGetPosAndRotationComponent.IOffset DirOffset;
    public SharedPVector3 normal;
    public SharedPGameObject collider;
    public SharedPBeUnit BeUnit;
    public SharedPBool bHit;
    public SharedPBeUnit startUnit;

    public void EditorInit()
    {
      this.m_UseCustomStartPoint = SharedPBool.Acquire();
      this.m_Distance = SharedPFloat.Acquire();
      this.m_IgnoreDistance = SharedPFloat.Acquire();
      this.DirOffset = (CommonGetPosAndRotationComponent.IOffset) new CommonGetPosAndRotationComponent.LocalOffset();
      this.DirOffset.EditorInit();
      this.normal = SharedPVector3.Acquire();
      this.collider = SharedPGameObject.Acquire();
      this.BeUnit = SharedPBeUnit.Acquire();
      this.bHit = SharedPBool.Acquire();
      this.startUnit = SharedPBeUnit.Acquire();
    }

    public void SafeSetReferenceID(int id)
    {
      this.m_UseCustomStartPoint?.SafeSetReferenceID(id);
      this.m_Distance?.SafeSetReferenceID(id);
      this.m_IgnoreDistance?.SafeSetReferenceID(id);
      this.DirOffset?.SafeSetReferenceID(id);
      this.normal?.SafeSetReferenceID(id);
      this.collider?.SafeSetReferenceID(id);
      this.BeUnit?.SafeSetReferenceID(id);
      this.startUnit?.SafeSetReferenceID(id);
      this.bHit?.SafeSetReferenceID(id);
    }

    public CommonGetPosAndRotationComponent.IGetPosAndRotation Copy()
    {
      CommonGetPosAndRotationComponent.ByRaycastDir byRaycastDir = ReferencePool.Acquire<CommonGetPosAndRotationComponent.ByRaycastDir>();
      byRaycastDir.m_UseCustomStartPoint = this.m_UseCustomStartPoint?.Copy();
      byRaycastDir.m_StartType = this.m_StartType;
      byRaycastDir.m_DirectionType = this.m_DirectionType;
      byRaycastDir.m_Distance = this.m_Distance?.Copy();
      byRaycastDir.m_IgnoreDistance = this.m_IgnoreDistance?.Copy();
      byRaycastDir.impactLayers = this.impactLayers;
      byRaycastDir.DirOffset = this.DirOffset?.Copy();
      byRaycastDir.StartPointType = this.StartPointType;
      byRaycastDir.normal = this.normal?.Copy();
      byRaycastDir.collider = this.collider?.Copy();
      byRaycastDir.BeUnit = this.BeUnit?.Copy();
      byRaycastDir.startUnit = this.startUnit?.Copy();
      byRaycastDir.bHit = this.bHit?.Copy();
      return (CommonGetPosAndRotationComponent.IGetPosAndRotation) byRaycastDir;
    }

    public void Clear()
    {
      SharedPBool customStartPoint = this.m_UseCustomStartPoint;
      if (customStartPoint != null)
        ((IReference) customStartPoint).Release();
      SharedPFloat distance = this.m_Distance;
      if (distance != null)
        ((IReference) distance).Release();
      SharedPFloat ignoreDistance = this.m_IgnoreDistance;
      if (ignoreDistance != null)
        ((IReference) ignoreDistance).Release();
      CommonGetPosAndRotationComponent.IOffset dirOffset = this.DirOffset;
      if (dirOffset != null)
        ((IReference) dirOffset).Release();
      SharedPVector3 normal = this.normal;
      if (normal != null)
        ((IReference) normal).Release();
      SharedPGameObject collider = this.collider;
      if (collider != null)
        ((IReference) collider).Release();
      SharedPBeUnit beUnit = this.BeUnit;
      if (beUnit != null)
        ((IReference) beUnit).Release();
      SharedPBeUnit startUnit = this.startUnit;
      if (startUnit != null)
        ((IReference) startUnit).Release();
      SharedPBool bHit = this.bHit;
      if (bHit == null)
        return;
      ((IReference) bHit).Release();
    }

    public bool Invoke(
      CommonGetPosAndRotationComponent com,
      int uid,
      BaseUnit context,
      ref Vector3 resultPos,
      ref Vector3 resultRot,
      ref Vector3 zDir,
      bool forceGetDefaultValue)
    {
      BeUnit casterFromContext = CommonComponentBase.GetCasterFromContext(context);
      BaseUnit self = context;
      DirectionType directionType = this.m_DirectionType;
      BeUnit ownerFromContext = CommonComponentBase.GetOwnerFromContext(context, com.Type);
      SharedPFloat ignoreDistance = this.m_IgnoreDistance;
      float num1 = ignoreDistance != null ? ignoreDistance.GetValue(uid) : 0.0f;
      Vector3 resultDir;
      if (!CommonDirectionChooseComponent.DirectionMapper(casterFromContext, self, directionType, forceGetDefaultValue, out resultDir, Vector3.zero))
        return false;
      this.DirOffset?.OffsetRotation(com, uid, context, ref resultDir);
      resultDir = resultDir.normalized;
      SharedPBool customStartPoint = this.m_UseCustomStartPoint;
      Vector3 vector3_1;
      if ((customStartPoint != null ? (customStartPoint.GetValue(uid) ? 1 : 0) : 0) != 0)
      {
        TargetType startType = this.m_StartType;
        BeUnit unitByType = CommonGetUnitComponent.GetUnitByType(casterFromContext, self, startType);
        this.startUnit?.SetValue(uid, unitByType ?? ownerFromContext);
        vector3_1 = unitByType != null ? unitByType.beObject.GetPointPos(this.StartPointType) : ownerFromContext.beObject.GetPointPos(this.StartPointType);
      }
      else if (ownerFromContext != null && (UnityEngine.Object) ownerFromContext.beObject != (UnityEngine.Object) null)
      {
        this.startUnit?.SetValue(uid, ownerFromContext);
        vector3_1 = ownerFromContext.beObject.GetPointPos(this.StartPointType);
      }
      else
      {
        this.startUnit?.SetValue(uid, (BeUnit) null);
        vector3_1 = Vector3.zero;
      }
      Vector3 vector3_2 = vector3_1 + num1 * resultDir;
      SharedPFloat distance = this.m_Distance;
      float num2 = distance != null ? distance.GetValue(uid) : 1f;
      Vector3 end = vector3_2 + resultDir * (num2 - ((double) num1 < (double) num2 ? num1 : 0.0f));
      RaycastHit hitInfo;
      bool flag = Physics.Linecast(vector3_2, end, out hitInfo, (int) this.impactLayers);
      this.bHit?.SetValue(uid, flag);
      if (flag)
      {
        resultPos = hitInfo.point;
        resultRot = resultDir;
        this.normal?.SetValue(uid, hitInfo.normal);
        this.collider?.SetValue(uid, hitInfo.collider.gameObject);
        BeUnit beUnit = hitInfo.collider.gameObject.TryGetBeUnit();
        this.BeUnit?.SetValue(uid, beUnit);
      }
      else
      {
        resultPos = end;
        resultRot = resultDir;
        this.normal?.SetValue(uid, Vector3.zero);
        this.collider?.SetValue(uid, (GameObject) null);
        this.BeUnit?.SetValue(uid, (BeUnit) null);
      }
      if (GlobalConfig.instance.drawLine)
      {
        DrawInGame.DrawPointAndHideDelayed(5f, vector3_2, Color.white);
        DrawInGame.DrawPointAndHideDelayed(5f, resultPos, Color.white);
        DrawInGame.DrawLineAndHideDelayed(5f, vector3_2, resultPos, Color.cyan);
      }
      zDir = Vector3.zero;
      return true;
    }

    public Vector3 GetDir() => throw new NotImplementedException();
  }

  public class ByPoint : 
    CommonGetPosAndRotationComponent.IGetPosAndRotation,
    IDynamicReference,
    IDynamicCopy<CommonGetPosAndRotationComponent.IGetPosAndRotation>,
    IReference,
    IDynamicEditorInit
  {
    public SharedPVector3 StartPos;
    public SharedPVector3 TargetPos;

    public void EditorInit()
    {
      this.StartPos = SharedPVector3.Acquire();
      this.TargetPos = SharedPVector3.Acquire();
    }

    public void SafeSetReferenceID(int uid)
    {
      this.StartPos?.SafeSetReferenceID(uid);
      this.TargetPos?.SafeSetReferenceID(uid);
    }

    public CommonGetPosAndRotationComponent.IGetPosAndRotation Copy()
    {
      CommonGetPosAndRotationComponent.ByPoint byPoint = ReferencePool.Acquire<CommonGetPosAndRotationComponent.ByPoint>();
      byPoint.StartPos = this.StartPos?.Copy();
      byPoint.TargetPos = this.TargetPos?.Copy();
      return (CommonGetPosAndRotationComponent.IGetPosAndRotation) byPoint;
    }

    public void Clear()
    {
      SharedPVector3 startPos = this.StartPos;
      if (startPos != null)
        ((IReference) startPos).Release();
      SharedPVector3 targetPos = this.TargetPos;
      if (targetPos == null)
        return;
      ((IReference) targetPos).Release();
    }

    public bool Invoke(
      CommonGetPosAndRotationComponent com,
      int uid,
      BaseUnit context,
      ref Vector3 resultPos,
      ref Vector3 resultRot,
      ref Vector3 zDir,
      bool forceGetDefaultValue)
    {
      if (this.TargetPos == null)
      {
        LogManager.LogError("[通过起点终点计算位置以及旋转] TargetPos == null");
        return false;
      }
      if (this.StartPos == null)
      {
        LogManager.LogError("[通过起点终点计算位置以及旋转] StartPos == null");
        return false;
      }
      Vector3 vector3_1 = this.TargetPos.GetValue(uid);
      Vector3 vector3_2 = this.StartPos.GetValue(uid);
      resultPos = vector3_1;
      resultRot = resultPos - vector3_2;
      zDir = Vector3.zero;
      if (GlobalConfig.instance.drawLine)
      {
        DrawInGame.DrawPointAndHideDelayed(5f, vector3_2, Color.white);
        DrawInGame.DrawPointAndHideDelayed(5f, resultPos, Color.white);
        DrawInGame.DrawLineAndHideDelayed(5f, vector3_2, resultPos, Color.cyan);
      }
      return false;
    }
  }

  public class ByCrossFireRaycast : 
    CommonGetPosAndRotationComponent.IGetPosAndRotation,
    IDynamicReference,
    IDynamicCopy<CommonGetPosAndRotationComponent.IGetPosAndRotation>,
    IReference,
    IDynamicEditorInit
  {
    public SharedPBool useAAAngle;
    public SharedPBool useAimAssist;
    public SharedPFloat m_Distance;
    public SharedPFloat m_IgnoreDistance;
    public MyLayerMask impactLayers;
    public CommonGetPosAndRotationComponent.IOffset DirOffset;
    public SharedPFloat radius;
    public SharedPVector3 pos;
    public SharedPVector3 normal;
    public SharedPGameObject collider;
    public SharedPBeUnit BeUnit;
    public SharedPBool bHit;

    public void EditorInit()
    {
      this.useAAAngle = SharedPBool.Acquire();
      this.useAimAssist = SharedPBool.Acquire();
      this.m_Distance = SharedPFloat.Acquire();
      this.m_Distance.Value = 50f;
      this.m_IgnoreDistance = SharedPFloat.Acquire();
      this.DirOffset = (CommonGetPosAndRotationComponent.IOffset) new CommonGetPosAndRotationComponent.LocalOffset();
      this.DirOffset.EditorInit();
      this.radius = SharedPFloat.Acquire();
      this.pos = SharedPVector3.Acquire();
      this.normal = SharedPVector3.Acquire();
      this.collider = SharedPGameObject.Acquire();
      this.BeUnit = SharedPBeUnit.Acquire();
      this.bHit = SharedPBool.Acquire();
    }

    public void SafeSetReferenceID(int uid)
    {
      this.useAAAngle?.SafeSetReferenceID(uid);
      this.useAimAssist?.SafeSetReferenceID(uid);
      this.m_Distance?.SafeSetReferenceID(uid);
      this.m_IgnoreDistance?.SafeSetReferenceID(uid);
      this.DirOffset?.SafeSetReferenceID(uid);
      this.radius?.SafeSetReferenceID(uid);
      this.normal?.SafeSetReferenceID(uid);
      this.collider?.SafeSetReferenceID(uid);
      this.pos?.SafeSetReferenceID(uid);
      this.BeUnit?.SafeSetReferenceID(uid);
      this.bHit?.SafeSetReferenceID(uid);
      this.impactLayers.OnChangeEnums();
    }

    public CommonGetPosAndRotationComponent.IGetPosAndRotation Copy()
    {
      CommonGetPosAndRotationComponent.ByCrossFireRaycast crossFireRaycast = ReferencePool.Acquire<CommonGetPosAndRotationComponent.ByCrossFireRaycast>();
      crossFireRaycast.useAAAngle = this.useAAAngle?.Copy();
      crossFireRaycast.useAimAssist = this.useAimAssist?.Copy();
      crossFireRaycast.m_Distance = this.m_Distance?.Copy();
      crossFireRaycast.m_IgnoreDistance = this.m_IgnoreDistance?.Copy();
      crossFireRaycast.impactLayers = this.impactLayers;
      crossFireRaycast.DirOffset = this.DirOffset?.Copy();
      crossFireRaycast.radius = this.radius?.Copy();
      crossFireRaycast.normal = this.normal?.Copy();
      crossFireRaycast.collider = this.collider?.Copy();
      crossFireRaycast.pos = this.pos?.Copy();
      crossFireRaycast.BeUnit = this.BeUnit?.Copy();
      crossFireRaycast.bHit = this.bHit?.Copy();
      return (CommonGetPosAndRotationComponent.IGetPosAndRotation) crossFireRaycast;
    }

    public void Clear()
    {
      SharedPBool useAaAngle = this.useAAAngle;
      if (useAaAngle != null)
        ((IReference) useAaAngle).Release();
      SharedPBool useAimAssist = this.useAimAssist;
      if (useAimAssist != null)
        ((IReference) useAimAssist).Release();
      SharedPFloat distance = this.m_Distance;
      if (distance != null)
        ((IReference) distance).Release();
      SharedPFloat ignoreDistance = this.m_IgnoreDistance;
      if (ignoreDistance != null)
        ((IReference) ignoreDistance).Release();
      CommonGetPosAndRotationComponent.IOffset dirOffset = this.DirOffset;
      if (dirOffset != null)
        ((IReference) dirOffset).Release();
      SharedPFloat radius = this.radius;
      if (radius != null)
        ((IReference) radius).Release();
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

    public bool Invoke(
      CommonGetPosAndRotationComponent com,
      int uid,
      BaseUnit context,
      ref Vector3 resultPos,
      ref Vector3 resultRot,
      ref Vector3 zDir,
      bool forceGetDefaultValue)
    {
      SharedPFloat radius1 = this.radius;
      float radius2 = radius1 != null ? radius1.GetValue(uid) : -1f;
      SharedPFloat ignoreDistance = this.m_IgnoreDistance;
      float num1 = ignoreDistance != null ? ignoreDistance.GetValue(uid) : 0.0f;
      BeUnit casterFromContext = CommonComponentBase.GetCasterFromContext(context);
      BeUnit beUnit1;
      if (!casterFromContext.IsNetworkedPlayer())
      {
        BeUnit originalCreator = casterFromContext.OriginalCreator;
        beUnit1 = (originalCreator != null ? (originalCreator.IsNetworkedPlayer() ? 1 : 0) : 0) != 0 ? casterFromContext.OriginalCreator : (BeUnit) null;
      }
      else
        beUnit1 = casterFromContext;
      BeUnit unit = beUnit1;
      Vector3 dir;
      Quaternion quaternion;
      Vector3 cameraPos;
      if (unit != null)
      {
        dir = unit.CrossDirection();
        quaternion = Quaternion.identity;
        cameraPos = unit.CameraPosition();
      }
      else
      {
        dir = Utility.CrossDirection(0.0f);
        Vector3 toDirection = Utility.CrossDirection(radius2);
        quaternion = Quaternion.FromToRotation(dir, toDirection);
        cameraPos = Utility.CameraPosition();
      }
      GameObject aimTarget = (GameObject) null;
      if (unit == null && (casterFromContext is CharacterUnit || casterFromContext.OriginalCreator is CharacterUnit))
      {
        SharedPBool useAimAssist = this.useAimAssist;
        if ((useAimAssist != null ? (useAimAssist.GetValue(uid) ? 1 : 0) : 0) != 0)
          Singleton<CameraManager>.GetInstance().TryGetAimAssistTarget(cameraPos, ref dir, ref aimTarget);
      }
      Vector3 vector3 = quaternion * dir;
      if (unit == null && (casterFromContext is CharacterUnit || casterFromContext.OriginalCreator is CharacterUnit))
      {
        SharedPBool useAaAngle = this.useAAAngle;
        if ((useAaAngle != null ? (useAaAngle.GetValue(uid) ? 1 : 0) : 0) != 0)
        {
          if (!(casterFromContext is CharacterUnit characterUnit))
            characterUnit = casterFromContext.OriginalCreator as CharacterUnit;
          CharacterUnit charaUnit = characterUnit;
          Singleton<CharacterManager>.GetInstance().TryGetAimAssistTarget(charaUnit, cameraPos, ref vector3, aimTarget);
        }
      }
      vector3 = vector3.normalized;
      Vector3 start = cameraPos + num1 * vector3;
      this.DirOffset?.OffsetRotation(com, uid, context, ref vector3);
      SharedPFloat distance = this.m_Distance;
      float num2 = distance != null ? distance.GetValue(uid) : 1f;
      Vector3 end = start + vector3 * (num2 - ((double) num1 < (double) num2 ? num1 : 0.0f));
      RaycastHit hitInfo;
      bool flag = Physics.Linecast(start, end, out hitInfo, (int) this.impactLayers);
      this.bHit?.SetValue(uid, flag);
      if (flag)
      {
        resultPos = hitInfo.point;
        resultRot = vector3;
        this.normal?.SetValue(uid, hitInfo.normal);
        this.collider?.SetValue(uid, hitInfo.collider.gameObject);
        this.pos?.SetValue(uid, hitInfo.point);
        BeUnit beUnit2 = hitInfo.collider.gameObject.TryGetBeUnit();
        this.BeUnit?.SetValue(uid, beUnit2);
      }
      else
      {
        resultPos = end;
        resultRot = vector3;
        this.normal?.SetValue(uid, Vector3.zero);
        this.collider?.SetValue(uid, (GameObject) null);
        this.pos?.SetValue(uid, new Vector3(0.0f, -9999f, 0.0f));
        this.BeUnit?.SetValue(uid, (BeUnit) null);
      }
      zDir = Vector3.zero;
      if (casterFromContext is PlayerUnit playerUnit)
        playerUnit.input.GetFirePosition(out resultPos, out resultRot);
      if (casterFromContext is CharacterUnit)
        VirtualInputManager.CaptureFireData(resultPos, resultRot);
      return true;
    }
  }

  public class ByCrossFireParabolaRaycast : 
    CommonGetPosAndRotationComponent.IGetPosAndRotation,
    IDynamicReference,
    IDynamicCopy<CommonGetPosAndRotationComponent.IGetPosAndRotation>,
    IReference,
    IDynamicEditorInit
  {
    public SharedPBool useAimAssist;
    public SharedPFloat m_IgnoreDistance;
    public MyLayerMask impactLayers;
    public CommonGetPosAndRotationComponent.IOffset DirOffset;
    public SharedPFloat radius;
    public SharedPVector3 pos;
    public SharedPVector3 normal;
    public SharedPGameObject collider;
    public SharedPBeUnit BeUnit;
    public SharedPBool bHit;
    public SharedPFloat Velocity;
    public SharedPFloat Gravity;
    private const float timeInterval = 0.03f;
    private const float maxPointCount = 150f;

    public void EditorInit()
    {
      this.useAimAssist = SharedPBool.Acquire();
      this.m_IgnoreDistance = SharedPFloat.Acquire();
      this.DirOffset = (CommonGetPosAndRotationComponent.IOffset) new CommonGetPosAndRotationComponent.LocalOffset();
      this.DirOffset.EditorInit();
      this.radius = SharedPFloat.Acquire();
      this.pos = SharedPVector3.Acquire();
      this.normal = SharedPVector3.Acquire();
      this.collider = SharedPGameObject.Acquire();
      this.BeUnit = SharedPBeUnit.Acquire();
      this.bHit = SharedPBool.Acquire();
      this.Velocity = SharedPFloat.Acquire();
      this.Gravity = SharedPFloat.Acquire();
      this.Gravity.Value = 9.8f;
    }

    public void SafeSetReferenceID(int uid)
    {
      this.useAimAssist?.SafeSetReferenceID(uid);
      this.m_IgnoreDistance?.SafeSetReferenceID(uid);
      this.DirOffset?.SafeSetReferenceID(uid);
      this.radius?.SafeSetReferenceID(uid);
      this.normal?.SafeSetReferenceID(uid);
      this.collider?.SafeSetReferenceID(uid);
      this.pos?.SafeSetReferenceID(uid);
      this.BeUnit?.SafeSetReferenceID(uid);
      this.bHit?.SafeSetReferenceID(uid);
      this.impactLayers.OnChangeEnums();
      this.Velocity?.SafeSetReferenceID(uid);
      this.Gravity?.SafeSetReferenceID(uid);
    }

    public CommonGetPosAndRotationComponent.IGetPosAndRotation Copy()
    {
      CommonGetPosAndRotationComponent.ByCrossFireParabolaRaycast fireParabolaRaycast = ReferencePool.Acquire<CommonGetPosAndRotationComponent.ByCrossFireParabolaRaycast>();
      fireParabolaRaycast.useAimAssist = this.useAimAssist?.Copy();
      fireParabolaRaycast.m_IgnoreDistance = this.m_IgnoreDistance?.Copy();
      fireParabolaRaycast.impactLayers = this.impactLayers;
      fireParabolaRaycast.DirOffset = this.DirOffset?.Copy();
      fireParabolaRaycast.radius = this.radius?.Copy();
      fireParabolaRaycast.normal = this.normal?.Copy();
      fireParabolaRaycast.collider = this.collider?.Copy();
      fireParabolaRaycast.pos = this.pos?.Copy();
      fireParabolaRaycast.BeUnit = this.BeUnit?.Copy();
      fireParabolaRaycast.bHit = this.bHit?.Copy();
      fireParabolaRaycast.Velocity = this.Velocity?.Copy();
      fireParabolaRaycast.Gravity = this.Gravity?.Copy();
      return (CommonGetPosAndRotationComponent.IGetPosAndRotation) fireParabolaRaycast;
    }

    public void Clear()
    {
      SharedPBool useAimAssist = this.useAimAssist;
      if (useAimAssist != null)
        ((IReference) useAimAssist).Release();
      SharedPFloat ignoreDistance = this.m_IgnoreDistance;
      if (ignoreDistance != null)
        ((IReference) ignoreDistance).Release();
      CommonGetPosAndRotationComponent.IOffset dirOffset = this.DirOffset;
      if (dirOffset != null)
        ((IReference) dirOffset).Release();
      SharedPFloat radius = this.radius;
      if (radius != null)
        ((IReference) radius).Release();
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
      if (bHit != null)
        ((IReference) bHit).Release();
      SharedPFloat velocity = this.Velocity;
      if (velocity != null)
        ((IReference) velocity).Release();
      SharedPFloat gravity = this.Gravity;
      if (gravity == null)
        return;
      ((IReference) gravity).Release();
    }

    public bool Invoke(
      CommonGetPosAndRotationComponent com,
      int uid,
      BaseUnit context,
      ref Vector3 resultPos,
      ref Vector3 resultRot,
      ref Vector3 zDir,
      bool forceGetDefaultValue)
    {
      BeUnit casterFromContext = CommonComponentBase.GetCasterFromContext(context);
      if (this.Velocity == null)
      {
        LogManager.LogError($"@策划 {casterFromContext.beObject.name} 相机为起点 准心方向的抛物线检测,初速度为空");
        return false;
      }
      SharedPFloat radius1 = this.radius;
      double radius2 = radius1 != null ? (double) radius1.GetValue(uid) : -1.0;
      SharedPFloat ignoreDistance = this.m_IgnoreDistance;
      float num1 = ignoreDistance != null ? ignoreDistance.GetValue(uid) : 0.0f;
      Vector3 fromDirection = Utility.CrossDirection();
      Vector3 toDirection = Utility.CrossDirection((float) radius2);
      Quaternion rotation = Quaternion.FromToRotation(fromDirection, toDirection);
      Vector3 vector3_1 = Utility.CameraPosition();
      if (casterFromContext.IsNetworkedPlayer())
      {
        fromDirection = casterFromContext.CrossDirection();
        rotation = Quaternion.FromToRotation(fromDirection, toDirection);
        vector3_1 = casterFromContext.CameraPosition();
      }
      else
      {
        BeUnit originalCreator = casterFromContext.OriginalCreator;
        if ((originalCreator != null ? (originalCreator.IsNetworkedPlayer() ? 1 : 0) : 0) != 0)
        {
          fromDirection = casterFromContext.OriginalCreator.CrossDirection();
          rotation = Quaternion.FromToRotation(fromDirection, toDirection);
          vector3_1 = casterFromContext.OriginalCreator.CameraPosition();
        }
      }
      Vector3 resultDir = rotation * fromDirection;
      SharedPBool useAimAssist = this.useAimAssist;
      if ((useAimAssist != null ? (useAimAssist.GetValue(uid) ? 1 : 0) : 0) != 0)
      {
        GameObject followTarget = Singleton<CharacterManager>.instance.lockTargetData?.GetFollowTarget();
        if ((UnityEngine.Object) followTarget != (UnityEngine.Object) null && !Singleton<CharacterManager>.instance.Character.HasState(StateFlag.BlockAccuracy) && casterFromContext is CharacterUnit characterUnit)
        {
          float attrValue1 = characterUnit.GetAttrValue(AttributeType.AimAssistAngle, AttributeStateType.Final, false);
          float attrValue2 = characterUnit.GetAttrValue(AttributeType.MaxAimAssistAngle, AttributeStateType.Final, false);
          Vector3 vector3_2 = followTarget.transform.position - Singleton<CameraManager>.instance.MainCamera.transform.position;
          float num2 = Mathf.Acos(Vector3.Dot(vector3_2, resultDir) / (vector3_2.magnitude * resultDir.magnitude)) * 57.29578f;
          resultDir = Quaternion.AngleAxis(Mathf.Min(new float[3]
          {
            attrValue1,
            attrValue2,
            num2
          }), Vector3.Cross(resultDir, vector3_2)) * resultDir;
        }
      }
      Vector3 vector3_3 = vector3_1 + num1 * resultDir;
      this.DirOffset?.OffsetRotation(com, uid, context, ref resultDir);
      float num3 = this.Velocity.GetValue(uid);
      Vector3 vector3_4 = resultDir * num3;
      Vector3 vector3_5 = vector3_3;
      Vector3 vector3_6 = vector3_5;
      SharedPFloat gravity = this.Gravity;
      float num4 = gravity != null ? gravity.GetValue(uid) : 9.8f;
      bool flag = false;
      for (int index = 0; (double) index < 150.0; ++index)
      {
        vector3_5 = vector3_6 + vector3_4 * 0.03f;
        RaycastHit hitInfo;
        int num5 = Physics.Linecast(vector3_6, vector3_5, out hitInfo, (int) this.impactLayers) ? 1 : 0;
        vector3_4 += num4 * Vector3.down * 0.03f;
        if (num5 == 0)
        {
          if (GlobalConfig.instance.drawLine)
          {
            DrawInGame.DrawPointAndHideDelayed(5f, vector3_6, Color.white);
            DrawInGame.DrawPointAndHideDelayed(5f, vector3_5, Color.white);
            DrawInGame.DrawLineAndHideDelayed(5f, vector3_6, vector3_5, Color.cyan);
          }
          vector3_6 = vector3_5;
        }
        else
        {
          resultPos = hitInfo.point;
          resultRot = vector3_4.normalized;
          if (GlobalConfig.instance.drawLine)
          {
            DrawInGame.DrawPointAndHideDelayed(5f, vector3_6, Color.white);
            DrawInGame.DrawPointAndHideDelayed(5f, resultPos, Color.white);
            DrawInGame.DrawLineAndHideDelayed(5f, vector3_6, resultPos, Color.cyan);
          }
          this.normal?.SetValue(uid, hitInfo.normal);
          this.collider?.SetValue(uid, hitInfo.collider.gameObject);
          this.pos?.SetValue(uid, hitInfo.point);
          BeUnit beUnit = hitInfo.collider.gameObject.TryGetBeUnit();
          this.BeUnit?.SetValue(uid, beUnit);
          this.bHit?.SetValue(uid, true);
          flag = true;
          zDir = Vector3.zero;
        }
      }
      if (!flag)
      {
        resultPos = vector3_5;
        resultRot = vector3_4.normalized;
        this.normal?.SetValue(uid, Vector3.zero);
        this.collider?.SetValue(uid, (GameObject) null);
        this.pos?.SetValue(uid, new Vector3(0.0f, -9999f, 0.0f));
        this.BeUnit?.SetValue(uid, (BeUnit) null);
        this.bHit?.SetValue(uid, false);
        zDir = Vector3.zero;
      }
      if (casterFromContext is PlayerUnit playerUnit)
        playerUnit.input.GetFirePosition(out resultPos, out resultRot);
      if (casterFromContext is CharacterUnit)
        VirtualInputManager.CaptureFireData(resultPos, resultRot);
      return true;
    }
  }

  public class ByStartPointAndTargetParabolaRaycast : 
    CommonGetPosAndRotationComponent.IGetPosAndRotation,
    IDynamicReference,
    IDynamicCopy<CommonGetPosAndRotationComponent.IGetPosAndRotation>,
    IReference,
    IDynamicEditorInit
  {
    public SharedPBool m_UseCustomStartPoint;
    public TargetType m_StartType;
    public TPSData.PointType StartPointType;
    public SharedPVector3 Dir;
    public SharedPFloat m_IgnoreDistance;
    public MyLayerMask impactLayers;
    public CommonGetPosAndRotationComponent.IOffset DirOffset;
    public SharedPVector3 pos;
    public SharedPVector3 normal;
    public SharedPGameObject collider;
    public SharedPBeUnit BeUnit;
    public SharedPBool bHit;
    public SharedPFloat Velocity;
    public SharedPFloat gravity;
    private const float timeInterval = 0.03f;
    private const float maxPointCount = 150f;

    public void EditorInit()
    {
      this.Dir = SharedPVector3.Acquire();
      this.m_IgnoreDistance = SharedPFloat.Acquire();
      this.DirOffset = (CommonGetPosAndRotationComponent.IOffset) new CommonGetPosAndRotationComponent.LocalOffset();
      this.DirOffset.EditorInit();
      this.pos = SharedPVector3.Acquire();
      this.normal = SharedPVector3.Acquire();
      this.collider = SharedPGameObject.Acquire();
      this.BeUnit = SharedPBeUnit.Acquire();
      this.bHit = SharedPBool.Acquire();
      this.Velocity = SharedPFloat.Acquire();
      this.gravity = SharedPFloat.Acquire();
      this.gravity.Value = 9.8f;
    }

    public void SafeSetReferenceID(int uid)
    {
      this.m_UseCustomStartPoint?.SafeSetReferenceID(uid);
      this.m_IgnoreDistance?.SafeSetReferenceID(uid);
      this.DirOffset?.SafeSetReferenceID(uid);
      this.Dir?.SafeSetReferenceID(uid);
      this.normal?.SafeSetReferenceID(uid);
      this.collider?.SafeSetReferenceID(uid);
      this.pos?.SafeSetReferenceID(uid);
      this.BeUnit?.SafeSetReferenceID(uid);
      this.bHit?.SafeSetReferenceID(uid);
      this.impactLayers.OnChangeEnums();
      this.Velocity?.SafeSetReferenceID(uid);
      this.gravity?.SafeSetReferenceID(uid);
    }

    public CommonGetPosAndRotationComponent.IGetPosAndRotation Copy()
    {
      CommonGetPosAndRotationComponent.ByStartPointAndTargetParabolaRaycast targetParabolaRaycast = ReferencePool.Acquire<CommonGetPosAndRotationComponent.ByStartPointAndTargetParabolaRaycast>();
      targetParabolaRaycast.m_UseCustomStartPoint = this.m_UseCustomStartPoint?.Copy();
      targetParabolaRaycast.m_IgnoreDistance = this.m_IgnoreDistance?.Copy();
      targetParabolaRaycast.impactLayers = this.impactLayers;
      targetParabolaRaycast.DirOffset = this.DirOffset?.Copy();
      targetParabolaRaycast.Dir = this.Dir?.Copy();
      targetParabolaRaycast.normal = this.normal?.Copy();
      targetParabolaRaycast.collider = this.collider?.Copy();
      targetParabolaRaycast.pos = this.pos?.Copy();
      targetParabolaRaycast.BeUnit = this.BeUnit?.Copy();
      targetParabolaRaycast.bHit = this.bHit?.Copy();
      targetParabolaRaycast.Velocity = this.Velocity?.Copy();
      targetParabolaRaycast.gravity = this.gravity?.Copy();
      targetParabolaRaycast.m_StartType = this.m_StartType;
      targetParabolaRaycast.StartPointType = this.StartPointType;
      return (CommonGetPosAndRotationComponent.IGetPosAndRotation) targetParabolaRaycast;
    }

    public void Clear()
    {
      SharedPBool customStartPoint = this.m_UseCustomStartPoint;
      if (customStartPoint != null)
        ((IReference) customStartPoint).Release();
      SharedPFloat ignoreDistance = this.m_IgnoreDistance;
      if (ignoreDistance != null)
        ((IReference) ignoreDistance).Release();
      CommonGetPosAndRotationComponent.IOffset dirOffset = this.DirOffset;
      if (dirOffset != null)
        ((IReference) dirOffset).Release();
      SharedPVector3 dir = this.Dir;
      if (dir != null)
        ((IReference) dir).Release();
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
      if (bHit != null)
        ((IReference) bHit).Release();
      SharedPFloat velocity = this.Velocity;
      if (velocity != null)
        ((IReference) velocity).Release();
      SharedPFloat gravity = this.gravity;
      if (gravity == null)
        return;
      ((IReference) gravity).Release();
    }

    public bool Invoke(
      CommonGetPosAndRotationComponent com,
      int uid,
      BaseUnit context,
      ref Vector3 resultPos,
      ref Vector3 resultRot,
      ref Vector3 zDir,
      bool forceGetDefaultValue)
    {
      BeUnit casterFromContext = CommonComponentBase.GetCasterFromContext(context);
      BaseUnit self = context;
      BeUnit ownerFromContext = CommonComponentBase.GetOwnerFromContext(context, com.Type);
      if (this.Velocity == null)
      {
        LogManager.LogError($"@策划 {casterFromContext.beObject.name} 自定义起点 动态朝向的抛物线检测,初速度为空");
        return false;
      }
      if (this.Dir == null)
      {
        LogManager.LogError($"@策划 {casterFromContext.beObject.name} 自定义起点 动态朝向的抛物线检测,动态朝向为空");
        return false;
      }
      Vector3 vector3_1 = this.Dir.GetValue(uid);
      Vector3 resultDir = new Vector3(vector3_1.x, Mathf.Abs(vector3_1.y), Mathf.Abs(vector3_1.z));
      SharedPFloat ignoreDistance = this.m_IgnoreDistance;
      float num1 = ignoreDistance != null ? ignoreDistance.GetValue(uid) : 0.0f;
      this.DirOffset?.OffsetRotation(com, uid, context, ref resultDir);
      Vector3 normalized = resultDir.normalized;
      SharedPBool customStartPoint = this.m_UseCustomStartPoint;
      Vector3 vector3_2;
      if ((customStartPoint != null ? (customStartPoint.GetValue(uid) ? 1 : 0) : 0) != 0)
      {
        TargetType startType = this.m_StartType;
        BeUnit unitByType = CommonGetUnitComponent.GetUnitByType(casterFromContext, self, startType);
        vector3_2 = unitByType != null ? unitByType.beObject.GetPointPos(this.StartPointType) : ownerFromContext.beObject.GetPointPos(this.StartPointType);
      }
      else
        vector3_2 = ownerFromContext == null || !((UnityEngine.Object) ownerFromContext.beObject != (UnityEngine.Object) null) ? Vector3.zero : ownerFromContext.beObject.GetPointPos(this.StartPointType);
      Vector3 vector3_3 = vector3_2 + num1 * normalized;
      this.DirOffset?.OffsetRotation(com, uid, context, ref resultDir);
      float num2 = this.Velocity.GetValue(uid);
      Vector3 vector3_4 = resultDir * num2;
      Vector3 vector3_5 = vector3_3;
      Vector3 vector3_6 = vector3_5;
      if (this.gravity == null)
      {
        this.gravity = new SharedPFloat();
        this.gravity.Value = 9.8f;
      }
      float num3 = this.gravity.GetValue(uid);
      for (int index = 0; (double) index < 150.0; ++index)
      {
        vector3_5 = vector3_6 + vector3_4 * 0.03f;
        RaycastHit hitInfo;
        int num4 = Physics.Linecast(vector3_6, vector3_5, out hitInfo, (int) this.impactLayers) ? 1 : 0;
        vector3_4 -= num3 * Vector3.up * 0.03f;
        if (num4 == 0)
        {
          if (GlobalConfig.instance.drawLine)
          {
            DrawInGame.DrawPointAndHideDelayed(5f, vector3_6, Color.white);
            DrawInGame.DrawPointAndHideDelayed(5f, vector3_5, Color.white);
            DrawInGame.DrawLineAndHideDelayed(5f, vector3_6, vector3_5, Color.cyan);
          }
          vector3_6 = vector3_5;
        }
        else
        {
          resultPos = hitInfo.point;
          resultRot = vector3_4.normalized;
          if (GlobalConfig.instance.drawLine)
          {
            DrawInGame.DrawPointAndHideDelayed(5f, vector3_6, Color.white);
            DrawInGame.DrawPointAndHideDelayed(5f, resultPos, Color.white);
            DrawInGame.DrawLineAndHideDelayed(5f, vector3_6, resultPos, Color.cyan);
          }
          this.normal?.SetValue(uid, hitInfo.normal);
          this.collider?.SetValue(uid, hitInfo.collider.gameObject);
          this.pos?.SetValue(uid, hitInfo.point);
          BeUnit beUnit = hitInfo.collider.gameObject.TryGetBeUnit();
          this.BeUnit?.SetValue(uid, beUnit);
          this.bHit?.SetValue(uid, true);
          zDir = Vector3.zero;
          return true;
        }
      }
      resultPos = vector3_5;
      resultRot = vector3_4.normalized;
      this.normal?.SetValue(uid, Vector3.zero);
      this.collider?.SetValue(uid, (GameObject) null);
      this.pos?.SetValue(uid, new Vector3(0.0f, -9999f, 0.0f));
      this.BeUnit?.SetValue(uid, (BeUnit) null);
      this.bHit?.SetValue(uid, false);
      zDir = Vector3.zero;
      return true;
    }
  }

  public class ByDir : 
    CommonGetPosAndRotationComponent.IGetPosAndRotation,
    IDynamicReference,
    IDynamicCopy<CommonGetPosAndRotationComponent.IGetPosAndRotation>,
    IReference,
    IDynamicEditorInit
  {
    public SharedPBool m_UseCustomStartPoint;
    public TargetType m_StartType;
    public DirectionType m_DirectionType;
    public TPSData.PointType StartPointType;
    public SharedPFloat m_Distance;
    public CommonGetPosAndRotationComponent.IOffset DirOffset;
    public SharedPBool DirInvert;
    public SharedPBeUnit startUnit;

    public void EditorInit()
    {
      this.m_UseCustomStartPoint = ReferencePool.Acquire<SharedPBool>();
      this.m_Distance = ReferencePool.Acquire<SharedPFloat>();
    }

    public void SafeSetReferenceID(int id)
    {
      this.m_UseCustomStartPoint?.SafeSetReferenceID(id);
      this.m_Distance?.SafeSetReferenceID(id);
      this.DirOffset?.SafeSetReferenceID(id);
      this.DirInvert?.SafeSetReferenceID(id);
      this.startUnit?.SafeSetReferenceID(id);
    }

    public CommonGetPosAndRotationComponent.IGetPosAndRotation Copy()
    {
      CommonGetPosAndRotationComponent.ByDir byDir = ReferencePool.Acquire<CommonGetPosAndRotationComponent.ByDir>();
      byDir.m_UseCustomStartPoint = this.m_UseCustomStartPoint?.Copy();
      byDir.m_StartType = this.m_StartType;
      byDir.m_DirectionType = this.m_DirectionType;
      byDir.StartPointType = this.StartPointType;
      byDir.m_Distance = this.m_Distance?.Copy();
      byDir.DirOffset = this.DirOffset?.Copy();
      byDir.DirInvert = this.DirInvert?.Copy();
      byDir.startUnit = this.startUnit?.Copy();
      return (CommonGetPosAndRotationComponent.IGetPosAndRotation) byDir;
    }

    public void Clear()
    {
      SharedPBool customStartPoint = this.m_UseCustomStartPoint;
      if (customStartPoint != null)
        ((IReference) customStartPoint).Release();
      SharedPFloat distance = this.m_Distance;
      if (distance != null)
        ((IReference) distance).Release();
      CommonGetPosAndRotationComponent.IOffset dirOffset = this.DirOffset;
      if (dirOffset != null)
        ((IReference) dirOffset).Release();
      SharedPBool dirInvert = this.DirInvert;
      if (dirInvert != null)
        ((IReference) dirInvert).Release();
      SharedPBeUnit startUnit = this.startUnit;
      if (startUnit == null)
        return;
      ((IReference) startUnit).Release();
    }

    public bool Invoke(
      CommonGetPosAndRotationComponent com,
      int uid,
      BaseUnit context,
      ref Vector3 resultPos,
      ref Vector3 resultRot,
      ref Vector3 zDir,
      bool forceGetDefaultValue)
    {
      BeUnit casterFromContext = CommonComponentBase.GetCasterFromContext(context);
      BaseUnit self = context;
      DirectionType directionType = this.m_DirectionType;
      BeUnit ownerFromContext = CommonComponentBase.GetOwnerFromContext(context, com.Type);
      SharedPBool customStartPoint = this.m_UseCustomStartPoint;
      BeUnit beUnit = (customStartPoint != null ? (customStartPoint.GetValue(uid) ? 1 : 0) : 0) == 0 ? ownerFromContext : CommonGetUnitComponent.GetUnitByType(casterFromContext, self, this.m_StartType);
      Vector3 vector3_1;
      if ((UnityEngine.Object) beUnit?.beObject != (UnityEngine.Object) null)
      {
        this.startUnit?.SetValue(uid, beUnit);
        vector3_1 = beUnit.beObject.GetPointPos(this.StartPointType);
      }
      else
      {
        this.startUnit?.SetValue(uid, (BeUnit) null);
        vector3_1 = Vector3.zero;
      }
      Vector3 resultDir;
      if (!CommonDirectionChooseComponent.DirectionMapper(casterFromContext, self, directionType, forceGetDefaultValue, out resultDir, vector3_1))
        return false;
      this.DirOffset?.OffsetRotation(com, uid, context, ref resultDir);
      resultDir = resultDir.normalized;
      resultRot = resultDir;
      if (this.DirInvert != null && this.DirInvert.GetValue(uid))
        resultRot = -resultDir;
      ref Vector3 local = ref resultPos;
      Vector3 vector3_2 = vector3_1;
      Vector3 vector3_3 = resultRot;
      SharedPFloat distance = this.m_Distance;
      double num = distance != null ? (double) distance.GetValue(uid) : 1.0;
      Vector3 vector3_4 = vector3_3 * (float) num;
      Vector3 vector3_5 = vector3_2 + vector3_4;
      local = vector3_5;
      if (GlobalConfig.instance.drawLine)
      {
        DrawInGame.DrawPointAndHideDelayed(5f, vector3_1, Color.white);
        DrawInGame.DrawPointAndHideDelayed(5f, resultPos, Color.white);
        DrawInGame.DrawLineAndHideDelayed(5f, vector3_1, resultPos, Color.cyan);
      }
      zDir = Vector3.zero;
      return true;
    }
  }

  public class ByArea : 
    CommonGetPosAndRotationComponent.IGetPosAndRotation,
    IDynamicReference,
    IDynamicCopy<CommonGetPosAndRotationComponent.IGetPosAndRotation>,
    IReference,
    IDynamicEditorInit
  {
    public SharedPString AreaName;

    public void EditorInit() => this.AreaName = ReferencePool.Acquire<SharedPString>();

    public void SafeSetReferenceID(int id) => this.AreaName?.SafeSetReferenceID(id);

    public CommonGetPosAndRotationComponent.IGetPosAndRotation Copy()
    {
      CommonGetPosAndRotationComponent.ByArea byArea = ReferencePool.Acquire<CommonGetPosAndRotationComponent.ByArea>();
      byArea.AreaName = this.AreaName?.Copy();
      return (CommonGetPosAndRotationComponent.IGetPosAndRotation) byArea;
    }

    public void Clear()
    {
      SharedPString areaName = this.AreaName;
      if (areaName == null)
        return;
      ((IReference) areaName).Release();
    }

    public bool Invoke(
      CommonGetPosAndRotationComponent com,
      int uid,
      BaseUnit context,
      ref Vector3 resultPos,
      ref Vector3 resultRot,
      ref Vector3 zDir,
      bool forceGetDefaultValue)
    {
      string areaName = this.AreaName?.GetValue(uid) ?? string.Empty;
      if (string.IsNullOrEmpty(areaName))
      {
        LogManager.LogError("根据Area获取位置失败!areaName 为空!");
        return false;
      }
      if (Singleton<MapManager>.instance.activeRoom == null)
      {
        LogManager.LogError("activeRoom == null!");
        return false;
      }
      Vector3 zero = Vector3.zero;
      Quaternion identity = Quaternion.identity;
      AreaCtrlInter areaCtrl = (AreaCtrlInter) Singleton<MapManager>.instance.activeRoom.areaCtrl;
      Singleton<RORSpawnManager>.instance.GetSpawnerPosByArea(areaCtrl, areaName, ref zero);
      Singleton<RORSpawnManager>.instance.GetSpawnerRotByArea(areaCtrl, areaName, ref identity);
      resultPos = zero;
      resultRot = identity.eulerAngles;
      zDir = Vector3.zero;
      return true;
    }
  }

  public class LookAtArea : 
    CommonGetPosAndRotationComponent.IGetPosAndRotation,
    IDynamicReference,
    IDynamicCopy<CommonGetPosAndRotationComponent.IGetPosAndRotation>,
    IReference,
    IDynamicEditorInit
  {
    public SharedPString AreaName;
    public TPSData.PointType selfPoint;

    public void SafeSetReferenceID(int id) => this.AreaName?.SafeSetReferenceID(id);

    public CommonGetPosAndRotationComponent.IGetPosAndRotation Copy()
    {
      CommonGetPosAndRotationComponent.LookAtArea lookAtArea = ReferencePool.Acquire<CommonGetPosAndRotationComponent.LookAtArea>();
      lookAtArea.AreaName = this.AreaName?.Copy();
      lookAtArea.selfPoint = this.selfPoint;
      return (CommonGetPosAndRotationComponent.IGetPosAndRotation) lookAtArea;
    }

    public void Clear()
    {
      SharedPString areaName = this.AreaName;
      if (areaName == null)
        return;
      ((IReference) areaName).Release();
    }

    public bool Invoke(
      CommonGetPosAndRotationComponent com,
      int uid,
      BaseUnit context,
      ref Vector3 resultPos,
      ref Vector3 resultRot,
      ref Vector3 zDir,
      bool forceGetDefaultValue)
    {
      string areaName = this.AreaName?.GetValue(uid) ?? string.Empty;
      if (string.IsNullOrEmpty(areaName))
      {
        LogManager.LogError("根据Area获取位置失败!areaName 为空!");
        return false;
      }
      if (Singleton<MapManager>.instance.activeRoom == null)
      {
        LogManager.LogError("当前activeRoom = null!");
        return false;
      }
      BeUnit ownerFromContext = CommonComponentBase.GetOwnerFromContext(context, com.Type);
      Vector3 zero = Vector3.zero;
      Quaternion identity = Quaternion.identity;
      AreaCtrlInter areaCtrl = (AreaCtrlInter) Singleton<MapManager>.instance.activeRoom.areaCtrl;
      Singleton<RORSpawnManager>.instance.GetSpawnerPosByArea(areaCtrl, areaName, ref zero);
      Singleton<RORSpawnManager>.instance.GetSpawnerRotByArea(areaCtrl, areaName, ref identity);
      resultRot = zero - ownerFromContext.beObject.GetPointPos(this.selfPoint);
      zDir = Vector3.zero;
      if (GlobalConfig.instance.drawLine)
      {
        Vector3 position = ownerFromContext.beObject.transform.position;
        DrawInGame.DrawPointAndHideDelayed(5f, position, Color.white);
        DrawInGame.DrawPointAndHideDelayed(5f, resultPos, Color.white);
        DrawInGame.DrawLineAndHideDelayed(5f, position, resultPos, Color.cyan);
      }
      return true;
    }

    public void EditorInit()
    {
    }
  }

  public class ByStartPointAndTarget : 
    CommonGetPosAndRotationComponent.IGetPosAndRotation,
    IDynamicReference,
    IDynamicCopy<CommonGetPosAndRotationComponent.IGetPosAndRotation>,
    IReference,
    IDynamicEditorInit
  {
    public TargetType m_TargetType;
    public TPSData.PointType m_TargetPoint;
    public SharedPBeUnit m_dynamicTarget;
    public SharedPBool m_UseCustomStartPoint;
    public TargetType m_StartType;
    public CommonGetPosAndRotationComponent.IOffset DirOffset;
    public SharedPVector3 R_Dir;
    public SharedPBeUnit startUnit;

    public void SafeSetReferenceID(int id)
    {
      this.m_dynamicTarget?.SafeSetReferenceID(id);
      this.m_UseCustomStartPoint?.SafeSetReferenceID(id);
      this.DirOffset?.SafeSetReferenceID(id);
      this.R_Dir?.SafeSetReferenceID(id);
      this.startUnit?.SafeSetReferenceID(id);
    }

    public CommonGetPosAndRotationComponent.IGetPosAndRotation Copy()
    {
      CommonGetPosAndRotationComponent.ByStartPointAndTarget startPointAndTarget = ReferencePool.Acquire<CommonGetPosAndRotationComponent.ByStartPointAndTarget>();
      startPointAndTarget.m_TargetType = this.m_TargetType;
      startPointAndTarget.m_TargetPoint = this.m_TargetPoint;
      startPointAndTarget.m_dynamicTarget = this.m_dynamicTarget?.Copy();
      startPointAndTarget.m_UseCustomStartPoint = this.m_UseCustomStartPoint?.Copy();
      startPointAndTarget.m_StartType = this.m_StartType;
      startPointAndTarget.DirOffset = this.DirOffset?.Copy();
      startPointAndTarget.R_Dir = this.R_Dir?.Copy();
      startPointAndTarget.startUnit = this.startUnit?.Copy();
      return (CommonGetPosAndRotationComponent.IGetPosAndRotation) startPointAndTarget;
    }

    public void Clear()
    {
      SharedPBeUnit dynamicTarget = this.m_dynamicTarget;
      if (dynamicTarget != null)
        ((IReference) dynamicTarget).Release();
      SharedPBool customStartPoint = this.m_UseCustomStartPoint;
      if (customStartPoint != null)
        ((IReference) customStartPoint).Release();
      CommonGetPosAndRotationComponent.IOffset dirOffset = this.DirOffset;
      if (dirOffset != null)
        ((IReference) dirOffset).Release();
      SharedPVector3 rDir = this.R_Dir;
      if (rDir != null)
        ((IReference) rDir).Release();
      SharedPBeUnit startUnit = this.startUnit;
      if (startUnit == null)
        return;
      ((IReference) startUnit).Release();
    }

    public bool Invoke(
      CommonGetPosAndRotationComponent com,
      int uid,
      BaseUnit context,
      ref Vector3 resultPos,
      ref Vector3 resultRot,
      ref Vector3 zDir,
      bool forceGetDefaultValue)
    {
      BeUnit casterFromContext = CommonComponentBase.GetCasterFromContext(context);
      BaseUnit self = context;
      TargetType targetType = this.m_TargetType;
      BeUnit ownerFromContext = CommonComponentBase.GetOwnerFromContext(context, com.Type);
      BeUnit beUnit = this.m_dynamicTarget?.GetValue(uid) ?? CommonGetUnitComponent.GetUnitByType(casterFromContext, self, targetType);
      if (beUnit == null || beUnit.IsDead)
        return false;
      Vector3 pointPos = beUnit.beObject.GetPointPos(this.m_TargetPoint);
      SharedPBool customStartPoint = this.m_UseCustomStartPoint;
      Vector3 vector3_1;
      if ((customStartPoint != null ? (customStartPoint.GetValue(uid) ? 1 : 0) : 0) != 0)
      {
        TargetType startType = this.m_StartType;
        BeUnit unitByType = CommonGetUnitComponent.GetUnitByType(casterFromContext, self, startType);
        this.startUnit?.SetValue(uid, unitByType ?? ownerFromContext);
        vector3_1 = unitByType != null ? unitByType.beObject.transform.position : ownerFromContext.beObject.transform.position;
      }
      else if (ownerFromContext != null && (UnityEngine.Object) ownerFromContext.beObject != (UnityEngine.Object) null)
      {
        this.startUnit?.SetValue(uid, ownerFromContext);
        vector3_1 = ownerFromContext.beObject.transform.position;
      }
      else
      {
        this.startUnit?.SetValue(uid, (BeUnit) null);
        vector3_1 = Vector3.zero;
      }
      zDir = pointPos - vector3_1;
      float magnitude = zDir.magnitude;
      this.DirOffset?.OffsetPosition(com, uid, context, ref pointPos, zDir);
      this.DirOffset?.OffsetRotation(com, uid, context, ref zDir);
      Vector3 vector3_2 = vector3_1 + zDir.normalized * magnitude;
      resultPos = vector3_2;
      resultRot = beUnit.beObject.transform.rotation.eulerAngles;
      this.R_Dir?.SetValue(uid, zDir.normalized);
      if (GlobalConfig.instance.drawLine)
      {
        DrawInGame.DrawPointAndHideDelayed(5f, vector3_1, Color.white);
        DrawInGame.DrawPointAndHideDelayed(5f, resultPos, Color.white);
        DrawInGame.DrawLineAndHideDelayed(5f, vector3_1, resultPos, Color.cyan);
      }
      return true;
    }

    public void EditorInit()
    {
    }
  }

  public class EnemyByWeakness : 
    CommonGetPosAndRotationComponent.IGetPosAndRotation,
    IDynamicReference,
    IDynamicCopy<CommonGetPosAndRotationComponent.IGetPosAndRotation>,
    IReference,
    IDynamicEditorInit
  {
    public SharedPBeUnit TargetEnemy;
    public SharedPInt PointID;

    public void SafeSetReferenceID(int id)
    {
      this.TargetEnemy?.SafeSetReferenceID(id);
      this.PointID?.SafeSetReferenceID(id);
    }

    public CommonGetPosAndRotationComponent.IGetPosAndRotation Copy()
    {
      CommonGetPosAndRotationComponent.EnemyByWeakness enemyByWeakness = ReferencePool.Acquire<CommonGetPosAndRotationComponent.EnemyByWeakness>();
      enemyByWeakness.TargetEnemy = this.TargetEnemy?.Copy();
      enemyByWeakness.PointID = this.PointID?.Copy();
      return (CommonGetPosAndRotationComponent.IGetPosAndRotation) enemyByWeakness;
    }

    public void Clear()
    {
      SharedPBeUnit targetEnemy = this.TargetEnemy;
      if (targetEnemy != null)
        ((IReference) targetEnemy).Release();
      SharedPInt pointId = this.PointID;
      if (pointId == null)
        return;
      ((IReference) pointId).Release();
    }

    public bool Invoke(
      CommonGetPosAndRotationComponent com,
      int uid,
      BaseUnit context,
      ref Vector3 resultPos,
      ref Vector3 resultRot,
      ref Vector3 zDir,
      bool forceGetDefaultValue)
    {
      BeUnit beUnit = this.TargetEnemy?.GetValue(uid);
      if (beUnit == null)
      {
        LogManager.LogError("[获取怪物弱点位置] 目标为空!");
        return false;
      }
      if (beUnit is EnemyUnit enemyUnit)
      {
        BeAttachPointUnit[] attachPoints = enemyUnit.GetAttachPoints();
        if (attachPoints == null)
          return false;
        foreach (BeAttachPointUnit beAttachPointUnit in attachPoints)
        {
          int? excelId = beAttachPointUnit?.ExcelID;
          int num = this.PointID.GetValue(uid);
          if ((excelId ?? default) == num & excelId.HasValue && !((UnityEngine.Object) beAttachPointUnit.BeHitBox == (UnityEngine.Object) null))
          {
            resultPos = beAttachPointUnit.BeHitBox.transform.position;
            resultRot = beAttachPointUnit.BeHitBox.transform.eulerAngles;
            break;
          }
        }
      }
      return true;
    }

    public void EditorInit()
    {
    }
  }

  public class EnemyByAttachFix : 
    CommonGetPosAndRotationComponent.IGetPosAndRotation,
    IDynamicReference,
    IDynamicCopy<CommonGetPosAndRotationComponent.IGetPosAndRotation>,
    IReference,
    IDynamicEditorInit
  {
    public SharedPBeUnit TargetEnemy;

    public void SafeSetReferenceID(int id) => this.TargetEnemy?.SafeSetReferenceID(id);

    public CommonGetPosAndRotationComponent.IGetPosAndRotation Copy()
    {
      CommonGetPosAndRotationComponent.EnemyByAttachFix enemyByAttachFix = ReferencePool.Acquire<CommonGetPosAndRotationComponent.EnemyByAttachFix>();
      enemyByAttachFix.TargetEnemy = this.TargetEnemy?.Copy();
      return (CommonGetPosAndRotationComponent.IGetPosAndRotation) enemyByAttachFix;
    }

    public void Clear()
    {
      SharedPBeUnit targetEnemy = this.TargetEnemy;
      if (targetEnemy == null)
        return;
      ((IReference) targetEnemy).Release();
    }

    public bool Invoke(
      CommonGetPosAndRotationComponent com,
      int uid,
      BaseUnit context,
      ref Vector3 resultPos,
      ref Vector3 resultRot,
      ref Vector3 zDir,
      bool forceGetDefaultValue)
    {
      BeUnit beUnit = this.TargetEnemy?.GetValue(uid);
      if (beUnit == null)
      {
        LogManager.LogError("[获取怪物最高倍率挂点] 目标为空!");
        return false;
      }
      if (beUnit is EnemyUnit enemyUnit)
      {
        BeAttachPointUnit[] attachPoints = enemyUnit.GetAttachPoints();
        if (attachPoints == null)
          return false;
        float num = float.MinValue;
        foreach (BeAttachPointUnit beAttachPointUnit in attachPoints)
        {
          if (!((UnityEngine.Object) beAttachPointUnit?.BeHitBox == (UnityEngine.Object) null) && (double) num < (double) beAttachPointUnit.GetAttachFix())
          {
            num = beAttachPointUnit.GetAttachFix();
            resultPos = beAttachPointUnit.BeHitBox.transform.position;
            resultRot = beAttachPointUnit.BeHitBox.transform.eulerAngles;
          }
        }
      }
      return true;
    }

    public void EditorInit()
    {
    }
  }
}

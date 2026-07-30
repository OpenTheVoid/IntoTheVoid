// Decompiled with JetBrains decompiler
// Type: CommonGetDirComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPS.RunTime.Battle;
using TPS.RunTime.Map;
using TPS.Spawner;
using Unity.Profiling;
using UnityEngine;

#nullable disable
public class CommonGetDirComponent : CommonComponentBase
{
  public CommonGetDirComponent.IGetDir[] GetDirFunc;
  public SharedPVector3 m_WorldOffset;
  public SharedPVector3 m_LocalOffset;
  public SharedPVector3 m_Offset;
  public CoordinateSpaceType coordType;
  public SharedPBool m_ProjectionOnGround;
  public SharedPVector3 R_Dir;
  private static readonly ProfilerMarker s_PreparePerfMarker = new ProfilerMarker(nameof (CommonGetDirComponent));

  public override void EditorInit()
  {
    this.m_WorldOffset = SharedPVector3.Acquire();
    this.m_LocalOffset = SharedPVector3.Acquire();
    this.m_Offset = SharedPVector3.Acquire();
    this.m_ProjectionOnGround = SharedPBool.Acquire();
    this.R_Dir = SharedPVector3.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.m_WorldOffset?.SafeSetReferenceID(uid);
    this.m_LocalOffset?.SafeSetReferenceID(uid);
    this.m_Offset?.SafeSetReferenceID(uid);
    this.m_ProjectionOnGround?.SafeSetReferenceID(uid);
    this.R_Dir?.SafeSetReferenceID(uid);
    CommonGetDirComponent.IGetDir[] getDirFunc = this.GetDirFunc;
    if (getDirFunc == null)
      return;
    getDirFunc.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonGetDirComponent commonGetDirComponent = ReferencePool.Acquire<CommonGetDirComponent>();
    commonGetDirComponent.m_WorldOffset = this.m_WorldOffset?.Copy();
    commonGetDirComponent.m_LocalOffset = this.m_LocalOffset?.Copy();
    commonGetDirComponent.m_Offset = this.m_Offset?.Copy();
    commonGetDirComponent.coordType = this.coordType;
    commonGetDirComponent.m_ProjectionOnGround = this.m_ProjectionOnGround?.Copy();
    commonGetDirComponent.R_Dir = this.R_Dir?.Copy();
    CommonGetDirComponent.IGetDir[] getDirFunc = this.GetDirFunc;
    commonGetDirComponent.GetDirFunc = getDirFunc != null ? getDirFunc.Copy() : (CommonGetDirComponent.IGetDir[]) null;
    return (IComponent) commonGetDirComponent;
  }

  public override void Clear()
  {
    SharedPVector3 worldOffset = this.m_WorldOffset;
    if (worldOffset != null)
      ((IReference) worldOffset).Release();
    SharedPVector3 localOffset = this.m_LocalOffset;
    if (localOffset != null)
      ((IReference) localOffset).Release();
    SharedPVector3 offset = this.m_Offset;
    if (offset != null)
      ((IReference) offset).Release();
    SharedPBool projectionOnGround = this.m_ProjectionOnGround;
    if (projectionOnGround != null)
      ((IReference) projectionOnGround).Release();
    SharedPVector3 rDir = this.R_Dir;
    if (rDir != null)
      ((IReference) rDir).Release();
    CommonGetDirComponent.IGetDir[] getDirFunc = this.GetDirFunc;
    if (getDirFunc == null)
      return;
    getDirFunc.Release();
  }

  public override bool OnEnter()
  {
    using (CommonGetDirComponent.s_PreparePerfMarker.Auto())
      this.Invoke();
    return true;
  }

  public override bool OnExit() => base.OnExit();

  private void Invoke()
  {
    Vector3 self1 = Vector3.zero;
    self1.SetNaN();
    this.R_Dir?.SetValue(self1);
    if (this.GetDirFunc == null)
      return;
    for (int index = 0; index < this.GetDirFunc.Length; ++index)
    {
      bool returnDefaultDir = index == this.GetDirFunc.Length - 1;
      CommonGetDirComponent.IGetDir getDir = this.GetDirFunc[index];
      if (getDir.Type == CommonGetDirComponent.GetDirType.根据方向类型)
      {
        Vector3 resultDir;
        if (CommonDirectionChooseComponent.DirectionMapper(this.Caster, this.Self, (getDir as CommonGetDirComponent.GetDirByDir).m_DirectionType, returnDefaultDir, out resultDir, Vector3.zero))
        {
          self1 = resultDir;
          break;
        }
      }
      else if (getDir.Type == CommonGetDirComponent.GetDirType.根据目标类型)
      {
        CommonGetDirComponent.GetDirByTarget getDirByTarget = getDir as CommonGetDirComponent.GetDirByTarget;
        TargetType targetType = getDirByTarget.m_TargetType;
        if (targetType == TargetType.当前攻击目标 && this.Self is EntityUnit self2)
        {
          HurtBox component = self2.targetGameObject.GetComponent<HurtBox>();
          if ((Object) component != (Object) null)
          {
            self1 = component.transform.position - this.Owner.beObject.transform.position;
            break;
          }
        }
        BeUnit unitByType = CommonGetUnitComponent.GetUnitByType(this.Caster, this.Self, targetType);
        if (unitByType != null)
        {
          TPSData.PointType targetPoint = getDirByTarget.m_TargetPoint;
          self1 = (unitByType is EntityUnit ? unitByType.beObject.transform : unitByType.beObject.GetPointGameObject(targetPoint).transform).position - this.Owner.beObject.transform.position;
          break;
        }
      }
      else if (getDir.Type == CommonGetDirComponent.GetDirType.根据Area获取位置 && getDir is CommonGetDirComponent.GetDirByArea getDirByArea)
      {
        string areaName = getDirByArea.m_AreaName?.Value ?? "";
        if (string.IsNullOrEmpty(areaName))
          LogManager.LogError("根据Area获取位置失败!areaName 为空!");
        Vector3 zero = Vector3.zero;
        Singleton<RORSpawnManager>.instance.GetSpawnerPosByArea((AreaCtrlInter) Singleton<MapManager>.instance.activeRoom.areaCtrl, areaName, ref zero);
        self1 = zero - this.Owner.beObject.transform.position;
      }
    }
    if (self1.IsNaN())
    {
      LogManager.LogError($"获取方向为空: excelId: {this.Self.ExcelID}");
    }
    else
    {
      Vector3 vector3_1 = self1.normalized;
      switch (this.coordType)
      {
        case CoordinateSpaceType.Local:
          Transform transform = this.Owner.beObject.transform;
          Vector3 vector3_2 = transform.InverseTransformDirection(vector3_1);
          SharedPVector3 offset1 = this.m_Offset;
          Vector3 vector3_3 = offset1 != null ? offset1.Value : Vector3.zero;
          vector3_1 = transform.TransformDirection(vector3_2 + vector3_3);
          break;
        case CoordinateSpaceType.World:
          Vector3 vector3_4 = vector3_1;
          SharedPVector3 offset2 = this.m_Offset;
          Vector3 vector3_5 = offset2 != null ? offset2.Value : Vector3.zero;
          vector3_1 = vector3_4 + vector3_5;
          break;
      }
      bool? nullable = this.m_ProjectionOnGround?.Value;
      if (1 == (nullable ?? default ? 1 : 0) & nullable.HasValue)
        vector3_1 = Vector3.ProjectOnPlane(vector3_1, Vector3.up);
      this.R_Dir?.SetValue(vector3_1);
    }
  }

  public interface IGetDir : 
    IDynamicReference,
    IDynamicCopy<CommonGetDirComponent.IGetDir>,
    IReference
  {
    CommonGetDirComponent.GetDirType Type { get; }
  }

  public enum GetDirType : byte
  {
    根据方向类型,
    根据目标类型,
    根据Area获取位置,
  }

  public class GetDirByDir : 
    CommonGetDirComponent.IGetDir,
    IDynamicReference,
    IDynamicCopy<CommonGetDirComponent.IGetDir>,
    IReference
  {
    public DirectionType m_DirectionType;

    public CommonGetDirComponent.GetDirType Type => CommonGetDirComponent.GetDirType.根据方向类型;

    public void SafeSetReferenceID(int id)
    {
    }

    public CommonGetDirComponent.IGetDir Copy()
    {
      CommonGetDirComponent.GetDirByDir getDirByDir = ReferencePool.Acquire<CommonGetDirComponent.GetDirByDir>();
      getDirByDir.m_DirectionType = this.m_DirectionType;
      return (CommonGetDirComponent.IGetDir) getDirByDir;
    }

    public void Clear()
    {
    }
  }

  public class GetDirByTarget : 
    CommonGetDirComponent.IGetDir,
    IDynamicReference,
    IDynamicCopy<CommonGetDirComponent.IGetDir>,
    IReference
  {
    public TargetType m_TargetType;
    public TPSData.PointType m_TargetPoint;
    public SharedPVector3 m_LocalOffset;
    public SharedPVector3 m_WorldOffset;

    public CommonGetDirComponent.GetDirType Type => CommonGetDirComponent.GetDirType.根据目标类型;

    public void SafeSetReferenceID(int id)
    {
      this.m_LocalOffset?.SafeSetReferenceID(id);
      this.m_WorldOffset?.SafeSetReferenceID(id);
    }

    public CommonGetDirComponent.IGetDir Copy()
    {
      CommonGetDirComponent.GetDirByTarget getDirByTarget = ReferencePool.Acquire<CommonGetDirComponent.GetDirByTarget>();
      getDirByTarget.m_TargetType = this.m_TargetType;
      getDirByTarget.m_TargetPoint = this.m_TargetPoint;
      getDirByTarget.m_LocalOffset = this.m_LocalOffset?.Copy();
      getDirByTarget.m_WorldOffset = this.m_WorldOffset?.Copy();
      return (CommonGetDirComponent.IGetDir) getDirByTarget;
    }

    public void Clear()
    {
      SharedPVector3 localOffset = this.m_LocalOffset;
      if (localOffset != null)
        ((IReference) localOffset).Release();
      SharedPVector3 worldOffset = this.m_WorldOffset;
      if (worldOffset == null)
        return;
      ((IReference) worldOffset).Release();
    }
  }

  public class GetDirByArea : 
    CommonGetDirComponent.IGetDir,
    IDynamicReference,
    IDynamicCopy<CommonGetDirComponent.IGetDir>,
    IReference
  {
    public SharedPString m_AreaName;

    public CommonGetDirComponent.GetDirType Type => CommonGetDirComponent.GetDirType.根据Area获取位置;

    public void SafeSetReferenceID(int id) => this.m_AreaName?.SafeSetReferenceID(id);

    public CommonGetDirComponent.IGetDir Copy()
    {
      CommonGetDirComponent.GetDirByArea getDirByArea = ReferencePool.Acquire<CommonGetDirComponent.GetDirByArea>();
      getDirByArea.m_AreaName = this.m_AreaName?.Copy();
      return (CommonGetDirComponent.IGetDir) getDirByArea;
    }

    public void Clear()
    {
      SharedPString areaName = this.m_AreaName;
      if (areaName == null)
        return;
      ((IReference) areaName).Release();
    }
  }

  public class GetDir : IDynamicReference, IDynamicCopy<CommonGetDirComponent.GetDir>, IReference
  {
    public CommonGetDirComponent.GetDirType m_Type;
    public CommonGetDirComponent.GetDirByDir m_GetDirByDir;
    public CommonGetDirComponent.GetDirByTarget m_GetDirByTarget;

    public void SafeSetReferenceID(int uid)
    {
      this.m_GetDirByDir?.SafeSetReferenceID(uid);
      this.m_GetDirByTarget?.SafeSetReferenceID(uid);
    }

    public CommonGetDirComponent.GetDir Copy()
    {
      CommonGetDirComponent.GetDir getDir = ReferencePool.Acquire<CommonGetDirComponent.GetDir>();
      getDir.m_Type = this.m_Type;
      getDir.m_GetDirByDir = (CommonGetDirComponent.GetDirByDir) this.m_GetDirByDir?.Copy();
      getDir.m_GetDirByTarget = (CommonGetDirComponent.GetDirByTarget) this.m_GetDirByTarget?.Copy();
      return getDir;
    }

    public void Clear()
    {
      CommonGetDirComponent.GetDirByDir getDirByDir = this.m_GetDirByDir;
      if (getDirByDir != null)
        ((IReference) getDirByDir).Release();
      CommonGetDirComponent.GetDirByTarget getDirByTarget = this.m_GetDirByTarget;
      if (getDirByTarget == null)
        return;
      ((IReference) getDirByTarget).Release();
    }
  }
}

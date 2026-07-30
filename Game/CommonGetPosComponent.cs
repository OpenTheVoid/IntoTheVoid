// Decompiled with JetBrains decompiler
// Type: CommonGetPosComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using TPS.RunTime.Battle;
using TPS.RunTime.Map;
using TPS.Spawner;
using UnityEngine;

using Utility = TPS.RunTime.Utility;

#nullable disable
public class CommonGetPosComponent : CommonComponentBase
{
  public CommonGetPosComponent.IGetPos[] GetPosFunc;
  public SharedPVector3 m_Offset;
  public CoordinateSpaceType coordType;
  public SharedPBool m_ProjectionOnGround;
  public SharedPVector3 R_Pos;

  public override void EditorInit()
  {
    this.GetPosFunc = new CommonGetPosComponent.IGetPos[0];
    this.m_Offset = SharedPVector3.Acquire();
    this.m_ProjectionOnGround = SharedPBool.Acquire();
    this.R_Pos = SharedPVector3.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.m_Offset?.SafeSetReferenceID(uid);
    this.m_ProjectionOnGround?.SafeSetReferenceID(uid);
    this.R_Pos?.SafeSetReferenceID(uid);
    CommonGetPosComponent.IGetPos[] getPosFunc = this.GetPosFunc;
    if (getPosFunc == null)
      return;
    getPosFunc.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonGetPosComponent commonGetPosComponent = ReferencePool.Acquire<CommonGetPosComponent>();
    commonGetPosComponent.m_Offset = this.m_Offset?.Copy();
    commonGetPosComponent.coordType = this.coordType;
    commonGetPosComponent.m_ProjectionOnGround = this.m_ProjectionOnGround?.Copy();
    commonGetPosComponent.R_Pos = this.R_Pos?.Copy();
    CommonGetPosComponent.IGetPos[] getPosFunc = this.GetPosFunc;
    commonGetPosComponent.GetPosFunc = getPosFunc != null ? getPosFunc.Copy() : (CommonGetPosComponent.IGetPos[]) null;
    return (IComponent) commonGetPosComponent;
  }

  public override void Clear()
  {
    SharedPVector3 offset = this.m_Offset;
    if (offset != null)
      ((IReference) offset).Release();
    SharedPBool projectionOnGround = this.m_ProjectionOnGround;
    if (projectionOnGround != null)
      ((IReference) projectionOnGround).Release();
    SharedPVector3 rPos = this.R_Pos;
    if (rPos != null)
      ((IReference) rPos).Release();
    CommonGetPosComponent.IGetPos[] getPosFunc = this.GetPosFunc;
    if (getPosFunc == null)
      return;
    getPosFunc.Release();
  }

  public override bool OnEnter()
  {
    this.GetPosInvoke(this.Caster, this.Self, this.Target);
    return base.OnEnter();
  }

  private void applyOffset(ref Vector3 resultPos, Vector3 zDir)
  {
    if (this.m_Offset == null)
      return;
    switch (this.coordType)
    {
      case CoordinateSpaceType.Local:
        Transform transform = this.Owner.beObject.transform;
        Vector3 position = transform.InverseTransformDirection(resultPos);
        Vector3 direction;
        if (zDir != Vector3.zero)
        {
          Vector3 zDir1 = transform.InverseTransformDirection(zDir);
          direction = Utility.OffsetPosByZDir(position, zDir1, this.m_Offset.Value);
        }
        else
          direction = position + this.m_Offset.Value;
        resultPos = transform.TransformDirection(direction);
        break;
      case CoordinateSpaceType.World:
        if (zDir != Vector3.zero)
        {
          resultPos = Utility.OffsetPosByZDir(resultPos, zDir, this.m_Offset.Value);
          break;
        }
        resultPos += this.m_Offset.Value;
        break;
    }
  }

  private void GetPosInvoke(BeUnit caster, BaseUnit self, BeUnit target)
  {
    if (caster == null || this.GetPosFunc == null)
      return;
    Vector3 self1 = Vector3.zero;
    self1.SetNaN();
    this.R_Pos?.SetValue(self1);
    BeUnit owner = CommonComponentBase.GetOwner(caster, self, target);
    for (int index = 0; index < this.GetPosFunc.Length; ++index)
    {
      bool returnDefaultDir = index == this.GetPosFunc.Length - 1;
      CommonGetPosComponent.IGetPos getPos = this.GetPosFunc[index];
      if (getPos.Type == CommonGetPosComponent.GetPosType.根据方向类型)
      {
        CommonGetPosComponent.GetPosByDir getPosByDir = getPos as CommonGetPosComponent.GetPosByDir;
        DirectionType directionType = getPosByDir.m_DirectionType;
        Vector3 resultDir;
        if (CommonDirectionChooseComponent.DirectionMapper(caster, self, directionType, returnDefaultDir, out resultDir, Vector3.zero))
        {
          resultDir = resultDir.normalized;
          SharedPBool customStartPoint = getPosByDir.m_UseCustomStartPoint;
          Vector3 vector3;
          if ((customStartPoint != null ? (customStartPoint.Value ? 1 : 0) : 0) != 0)
          {
            TargetType startType = getPosByDir.m_StartType;
            BeUnit unitByType = CommonGetUnitComponent.GetUnitByType(caster, self, startType);
            vector3 = unitByType != null ? unitByType.beObject.transform.position : owner.beObject.transform.position;
          }
          else if (owner != null && (Object) owner.beObject != (Object) null)
          {
            vector3 = owner.beObject.transform.position;
          }
          else
          {
            LogManager.LogError("StartPoint Error owner or beObject == null !!!");
            vector3 = Vector3.zero;
          }
          self1 = vector3 + resultDir * getPosByDir.m_Distance.Value;
          this.applyOffset(ref self1, Vector3.zero);
          break;
        }
      }
      else if (getPos.Type == CommonGetPosComponent.GetPosType.根据目标类型)
      {
        CommonGetPosComponent.GetPosByTarget getPosByTarget = getPos as CommonGetPosComponent.GetPosByTarget;
        TargetType targetType = getPosByTarget.m_TargetType;
        BeUnit beUnit = getPosByTarget.m_dynamicTarget?.Value ?? CommonGetUnitComponent.GetUnitByType(caster, self, targetType);
        if (beUnit != null && !beUnit.isDestroyed)
        {
          TPSData.PointType targetPoint = getPosByTarget.m_TargetPoint;
          Transform transform = beUnit is EntityUnit ? beUnit.beObject.transform : beUnit.beObject.GetPointGameObject(targetPoint).transform;
          self1 = transform.position;
          this.applyOffset(ref self1, targetType == TargetType.当前攻击目标 ? transform.position - caster.beObject.transform.position : Vector3.zero);
          break;
        }
      }
      else
      {
        if (getPos.Type == CommonGetPosComponent.GetPosType.根据Area获取位置)
        {
          SharedPString areaName = getPos is CommonGetPosComponent.GetPosByArea getPosByArea ? getPosByArea.AreaName : (SharedPString) null;
          if (string.IsNullOrEmpty(areaName?.Value))
            LogManager.LogError("根据Area获取位置失败!areaName 为空!");
          Vector3 zero = Vector3.zero;
          Singleton<RORSpawnManager>.instance.GetSpawnerPosByArea((AreaCtrlInter) Singleton<MapManager>.instance.activeRoom.areaCtrl, areaName?.Value, ref zero);
          self1 = zero;
          this.applyOffset(ref self1, Vector3.zero);
          break;
        }
        if (getPos.Type == CommonGetPosComponent.GetPosType.获取相机位置)
        {
          self1 = Singleton<CameraManager>.instance.CameraController.transform.position;
          this.applyOffset(ref self1, Vector3.zero);
          break;
        }
      }
    }
    if (self1.IsNaN())
    {
      LogManager.LogError($"获取目标位置为空: excelId: {self.ExcelID}");
    }
    else
    {
      bool? nullable = this.m_ProjectionOnGround?.Value;
      if (1 == (nullable ?? default ? 1 : 0) & nullable.HasValue && !Utility.ProjectionOnGround(ref self1))
        Debug.LogWarning((object) $"检测不到地面: ID: {self.ExcelID}, pos: {self1}");
    }
    this.R_Pos?.SetValue(self1);
  }

  public static Vector3 OffsetPos(
    BeUnit caster,
    TargetType targetType,
    Transform trans,
    Vector3 offset)
  {
    if (targetType != TargetType.当前攻击目标)
      return trans.OffsetPosByLocal(offset);
    Vector3 zDir = trans.position - caster.beObject.transform.position;
    return Utility.OffsetPosByZDir(trans.position, zDir, offset);
  }

  public interface IGetPos : 
    IDynamicParams<CommonGetPosComponent.IGetPos>,
    IDynamicReference,
    IDynamicCopy<CommonGetPosComponent.IGetPos>,
    IReference,
    IDynamicEditorInit
  {
    CommonGetPosComponent.GetPosType Type { get; }
  }

  public enum GetPosType : byte
  {
    根据方向类型,
    根据目标类型,
    根据Area获取位置,
    获取相机位置,
  }

  public class GetPosByDir : 
    CommonGetPosComponent.IGetPos,
    IDynamicParams<CommonGetPosComponent.IGetPos>,
    IDynamicReference,
    IDynamicCopy<CommonGetPosComponent.IGetPos>,
    IReference,
    IDynamicEditorInit
  {
    public SharedPBool m_UseCustomStartPoint;
    public TargetType m_StartType;
    public DirectionType m_DirectionType;
    public SharedPVector3 m_DirectionOffset;
    public SharedPFloat m_Distance;

    public CommonGetPosComponent.GetPosType Type => CommonGetPosComponent.GetPosType.根据方向类型;

    public void SafeSetReferenceID(int uid)
    {
      this.m_UseCustomStartPoint?.SafeSetReferenceID(uid);
      this.m_DirectionOffset?.SafeSetReferenceID(uid);
      this.m_Distance?.SafeSetReferenceID(uid);
    }

    CommonGetPosComponent.IGetPos IDynamicCopy<CommonGetPosComponent.IGetPos>.Copy()
    {
      return (CommonGetPosComponent.IGetPos) new CommonGetPosComponent.GetPosByDir()
      {
        m_UseCustomStartPoint = this.m_UseCustomStartPoint?.Copy(),
        m_StartType = this.m_StartType,
        m_DirectionType = this.m_DirectionType,
        m_DirectionOffset = this.m_DirectionOffset?.Copy(),
        m_Distance = this.m_Distance?.Copy()
      };
    }

    public void Clear()
    {
      SharedPBool customStartPoint = this.m_UseCustomStartPoint;
      if (customStartPoint != null)
        ((IReference) customStartPoint).Release();
      SharedPVector3 directionOffset = this.m_DirectionOffset;
      if (directionOffset != null)
        ((IReference) directionOffset).Release();
      SharedPFloat distance = this.m_Distance;
      if (distance == null)
        return;
      ((IReference) distance).Release();
    }

    public void EditorInit()
    {
    }
  }

  public class GetPosByTarget : 
    CommonGetPosComponent.IGetPos,
    IDynamicParams<CommonGetPosComponent.IGetPos>,
    IDynamicReference,
    IDynamicCopy<CommonGetPosComponent.IGetPos>,
    IReference,
    IDynamicEditorInit
  {
    public TargetType m_TargetType;
    public TPSData.PointType m_TargetPoint;
    public SharedPBeUnit m_dynamicTarget;
    public SharedPVector3 m_Offset;

    public CommonGetPosComponent.GetPosType Type => CommonGetPosComponent.GetPosType.根据目标类型;

    public void SafeSetReferenceID(int id)
    {
      this.m_Offset?.SafeSetReferenceID(id);
      this.m_dynamicTarget?.SafeSetReferenceID(id);
    }

    CommonGetPosComponent.IGetPos IDynamicCopy<CommonGetPosComponent.IGetPos>.Copy()
    {
      CommonGetPosComponent.GetPosByTarget componentIgetPosCopy = ReferencePool.Acquire<CommonGetPosComponent.GetPosByTarget>();
      componentIgetPosCopy.m_TargetType = this.m_TargetType;
      componentIgetPosCopy.m_TargetPoint = this.m_TargetPoint;
      componentIgetPosCopy.m_Offset = this.m_Offset?.Copy();
      componentIgetPosCopy.m_dynamicTarget = this.m_dynamicTarget?.Copy();
      return (CommonGetPosComponent.IGetPos) componentIgetPosCopy;
    }

    public void Clear()
    {
      SharedPBeUnit dynamicTarget = this.m_dynamicTarget;
      if (dynamicTarget != null)
        ((IReference) dynamicTarget).Release();
      SharedPVector3 offset = this.m_Offset;
      if (offset == null)
        return;
      ((IReference) offset).Release();
    }

    public void EditorInit()
    {
    }
  }

  public class GetPosByArea : 
    CommonGetPosComponent.IGetPos,
    IDynamicParams<CommonGetPosComponent.IGetPos>,
    IDynamicReference,
    IDynamicCopy<CommonGetPosComponent.IGetPos>,
    IReference,
    IDynamicEditorInit
  {
    public SharedPString AreaName;
    public SharedPVector3 m_Offset;

    public CommonGetPosComponent.GetPosType Type => CommonGetPosComponent.GetPosType.根据Area获取位置;

    public void SafeSetReferenceID(int id) => this.m_Offset?.SafeSetReferenceID(id);

    CommonGetPosComponent.IGetPos IDynamicCopy<CommonGetPosComponent.IGetPos>.Copy()
    {
      CommonGetPosComponent.GetPosByArea componentIgetPosCopy = ReferencePool.Acquire<CommonGetPosComponent.GetPosByArea>();
      componentIgetPosCopy.AreaName = this.AreaName?.Copy();
      componentIgetPosCopy.m_Offset = this.m_Offset?.Copy();
      return (CommonGetPosComponent.IGetPos) componentIgetPosCopy;
    }

    public void Clear()
    {
      SharedPString areaName = this.AreaName;
      if (areaName != null)
        ((IReference) areaName).Release();
      SharedPVector3 offset = this.m_Offset;
      if (offset == null)
        return;
      ((IReference) offset).Release();
    }

    public void EditorInit()
    {
    }
  }

  public class GetCameraPos : 
    CommonGetPosComponent.IGetPos,
    IDynamicParams<CommonGetPosComponent.IGetPos>,
    IDynamicReference,
    IDynamicCopy<CommonGetPosComponent.IGetPos>,
    IReference,
    IDynamicEditorInit
  {
    public CommonGetPosComponent.GetPosType Type => CommonGetPosComponent.GetPosType.获取相机位置;

    public void SafeSetReferenceID(int id)
    {
    }

    CommonGetPosComponent.IGetPos IDynamicCopy<CommonGetPosComponent.IGetPos>.Copy()
    {
      return (CommonGetPosComponent.IGetPos) ReferencePool.Acquire<CommonGetPosComponent.GetCameraPos>();
    }

    public void Clear()
    {
    }

    public void EditorInit()
    {
    }
  }
}

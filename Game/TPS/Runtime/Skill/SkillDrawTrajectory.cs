// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Skill.SkillDrawTrajectory
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BansheeGz.BGSpline.Components;
using BansheeGz.BGSpline.Curve;
using Opsive.Shared.Game;
using System;
using TPS.RunTime.Spline;
using TPSData;
using TPSFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Skill;

public class SkillDrawTrajectory
{
  private CommonEntityData domeData;
  private CommonEntityData trajectoryData;
  private GameObject trajectoryObj;
  private SkillUnitBase.IndicatorType indicatorType;
  private Vector3 calculatedDomePos = Vector3.zero;
  private int splineId;
  private float unitMeasure = 1f;
  private static string path = "MyFX/MyDecals/IndicatorSphereVolumn";
  private static string TrajectoryPath = "VFX/Prefab/Common/Trajectory";
  private static LayerMask mask = (LayerMask) LayerMask.GetMask(new string[1]
  {
    "MovingPlatform"
  });
  private const float timeInterval = 0.03f;
  private BGCcMath math;
  private BGCurve spline;
  private BGCcVisualizationLineRenderer line;
  private string defalutMat = "Assets/ABResources/Base/Materials/IndicatorLineMat.mat";
  private RaycastHit hitInfo;

  public void UpdateDomeInfo(Vector3 startPos, Vector3 targetPos, float scale)
  {
    if ((double) this.calculatedDomePos.magnitude > 0.0)
      targetPos = this.calculatedDomePos;
    this.SetIndicatorType(SkillUnitBase.IndicatorType.Dome);
    if (this.domeData == null)
      this.domeData = this.ShowDomeEntity(targetPos, scale);
    if (this.domeData == null || (UnityEngine.Object) this.domeData.BeObject == (UnityEngine.Object) null)
      return;
    this.domeData.BeObject.CachedTransform.position = targetPos;
    this.domeData.BeObject.CachedTransform.localScale = Vector3.one * scale;
  }

  private CommonEntityData ShowDomeEntity(Vector3 targetPos, float scale)
  {
    return EntityExtension.ShowCommonEntity(SkillDrawTrajectory.path, (TPSFramework.CreateBeObjectSuccessCallback) (entity =>
    {
      entity.CachedTransform.position = targetPos;
      entity.CachedTransform.localScale = Vector3.one * scale;
    }));
  }

  private static Vector3 GetInitVelocity(Vector3 start, Vector3 end, float angle, float gravity)
  {
    gravity = Mathf.Abs(gravity);
    if ((double) gravity < 9.9999997473787516E-05)
      return end - start;
    gravity *= -1f;
    Vector3 vector3 = end - start;
    double y1 = (double) vector3.y;
    float num1 = Mathf.Sqrt((float) ((double) vector3.x * (double) vector3.x + (double) vector3.z * (double) vector3.z));
    double num2 = (double) Mathf.Tan(angle * ((float) Math.PI / 180f)) * (double) num1;
    float num3 = Mathf.Sqrt((float) ((y1 - num2) / (double) gravity * 2.0));
    if ((double) num3 == 0.0)
      return Vector3.zero;
    double x = (double) vector3.x / (double) num3;
    float num4 = vector3.z / num3;
    double y2 = (double) vector3.y / (double) num3 - (double) gravity * (double) num3 / 2.0;
    double z = (double) num4;
    return new Vector3((float) x, (float) y2, (float) z);
  }

  public void UpdateParabolaInfo(
    Vector3 startPos,
    Vector3 targetPos,
    float angle,
    float gravity,
    float parabolaWidth)
  {
    Vector3 initVelocity = SkillDrawTrajectory.GetInitVelocity(startPos, targetPos, angle, -gravity);
    if (initVelocity.IsNaN())
      return;
    Vector3 curPoint = startPos;
    Vector3 curVel = initVelocity;
    this.SetIndicatorType(SkillUnitBase.IndicatorType.Curve);
    if (this.trajectoryData == null)
    {
      this.trajectoryData = EntityExtension.ShowCommonEntity(SkillDrawTrajectory.TrajectoryPath, (TPSFramework.CreateBeObjectSuccessCallback) (entity =>
      {
        this.trajectoryObj = entity.CachedTransform.gameObject;
        this.TryGetComponent();
        this.ResetLine(parabolaWidth);
        this.ResetMathFields();
        this.ResetSplinePoint(gravity, curPoint, ref curVel);
        this.SetIndicatorType(SkillUnitBase.IndicatorType.Curve);
      }));
    }
    else
    {
      if (!((UnityEngine.Object) this.trajectoryObj != (UnityEngine.Object) null))
        return;
      this.TryGetComponent();
      this.ResetLine(parabolaWidth);
      this.ResetSplinePoint(gravity, curPoint, ref curVel);
      this.SetIndicatorType(SkillUnitBase.IndicatorType.Curve);
    }
  }

  private void ResetMathFields() => this.math.Fields = BGCurveBaseMath.Fields.PositionAndTangent;

  private Vector3 ResetSplinePoint(float gravity, Vector3 curPoint, ref Vector3 curVel)
  {
    this.spline.Clear();
    int num = 0;
    do
    {
      this.spline.AddPoint(new BGCurvePoint(this.spline, curPoint, true));
      if (Physics.CheckSphere(curPoint, 0.1f, (int) SkillDrawTrajectory.mask))
      {
        this.calculatedDomePos = curPoint;
        break;
      }
      curPoint += 0.03f * curVel;
      curVel -= gravity * Vector3.up * 0.03f;
      ++num;
    }
    while (num < 100);
    return curPoint;
  }

  private void ResetLine(float parabolaWidth)
  {
    if (!((UnityEngine.Object) this.line != (UnityEngine.Object) null))
      return;
    this.line.UpdateAtStart = true;
    this.line.Points.Clear();
    if (!((UnityEngine.Object) this.line.LineRenderer != (UnityEngine.Object) null))
      return;
    this.line.LineRenderer.widthMultiplier = parabolaWidth;
  }

  private bool ResetMat(int materialID, string assetName = "")
  {
    if (materialID != 0)
    {
      if (ResourceSheetMananger.GetPath(materialID, ref assetName))
      {
        assetName = AssetPathUtility.GetMaterialAsset(assetName);
      }
      else
      {
        LogManager.LogError("找不到material");
        return true;
      }
    }
    ResourceManager.LoadAsset<Material>(assetName, (CallBack<Material>) (material => this.line.LineRenderer.material = material));
    return false;
  }

  private void TryGetComponent()
  {
    this.spline = GameObjectExtensions.GetCachedComponent<BGCurve>(this.trajectoryObj);
    this.math = GameObjectExtensions.GetCachedComponent<BGCcMath>(this.trajectoryObj);
    this.line = GameObjectExtensions.GetCachedComponent<BGCcVisualizationLineRenderer>(this.trajectoryObj);
  }

  public void UpdateParabolaInfo(
    Vector3 startPos,
    Vector3 targetPos,
    float angle,
    float gravity,
    float parabolaWidth,
    int materialID)
  {
    Vector3 initVelocity = SkillDrawTrajectory.GetInitVelocity(startPos, targetPos, angle, -gravity);
    if (initVelocity.IsNaN())
      return;
    Vector3 curPoint = startPos;
    Vector3 curVel = initVelocity;
    this.SetIndicatorType(SkillUnitBase.IndicatorType.Curve);
    if (this.trajectoryData == null)
    {
      this.trajectoryData = EntityExtension.ShowCommonEntity(SkillDrawTrajectory.TrajectoryPath, (TPSFramework.CreateBeObjectSuccessCallback) (entity =>
      {
        this.trajectoryObj = entity.CachedTransform.gameObject;
        this.TryGetComponent();
        this.ResetLine(parabolaWidth);
        this.ResetMat(materialID);
        this.ResetMathFields();
        this.ResetSplinePoint(gravity, curPoint, ref curVel);
        this.SetIndicatorType(SkillUnitBase.IndicatorType.Curve);
      }));
    }
    else
    {
      if (!((UnityEngine.Object) this.trajectoryObj != (UnityEngine.Object) null))
        return;
      this.TryGetComponent();
      this.ResetLine(parabolaWidth);
      this.ResetMat(materialID);
      this.ResetMathFields();
      this.ResetSplinePoint(gravity, curPoint, ref curVel);
      this.SetIndicatorType(SkillUnitBase.IndicatorType.Curve);
    }
  }

  public void UpdateTrajectoryInfo(
    int splineId,
    Vector3 startPos,
    Vector3 targetPos,
    float anchor,
    float rotZ,
    float xyScale,
    float trajWidth)
  {
    this.SetIndicatorType(SkillUnitBase.IndicatorType.Curve);
    if (this.trajectoryData == null)
    {
      this.trajectoryData = EntityExtension.ShowCommonEntity(SkillDrawTrajectory.TrajectoryPath, (TPSFramework.CreateBeObjectSuccessCallback) (entity =>
      {
        this.trajectoryObj = entity.CachedTransform.gameObject;
        this.trajectoryObj.transform.position = startPos;
        this.TryGetComponent();
        this.ResetLine(trajWidth);
        this.ResetMat(0, this.defalutMat);
        this.ResetMathFields();
        this.GetSplinePointByID(splineId);
        if (targetPos.IsNaN())
        {
          Debug.LogError((object) "SplineMoveComponent: Target Position is NaN");
        }
        else
        {
          this.CalSplinePoint(startPos, targetPos, rotZ, xyScale);
          this.SetIndicatorType(SkillUnitBase.IndicatorType.Dome);
          this.SetIndicatorType(SkillUnitBase.IndicatorType.Curve);
        }
      }));
    }
    else
    {
      if (!((UnityEngine.Object) this.trajectoryObj != (UnityEngine.Object) null))
        return;
      this.trajectoryObj.transform.position = startPos;
      this.TryGetComponent();
      this.ResetLine(trajWidth);
      this.ResetMat(0, this.defalutMat);
      this.ResetMathFields();
      this.GetSplinePointByID(splineId);
      if (targetPos.IsNaN())
      {
        Debug.LogError((object) "SplineMoveComponent: Target Position is NaN");
      }
      else
      {
        this.CalSplinePoint(startPos, targetPos, rotZ, xyScale);
        this.SetIndicatorType(SkillUnitBase.IndicatorType.Dome);
        this.SetIndicatorType(SkillUnitBase.IndicatorType.Curve);
      }
    }
  }

  private void CalSplinePoint(Vector3 startPos, Vector3 targetPos, float rotZ, float xyScale)
  {
    if (this.spline.Points == null || this.spline.Points.Length == 0)
      return;
    float z = (targetPos - startPos).magnitude / this.unitMeasure;
    this.trajectoryObj.transform.RotateAround(this.trajectoryObj.transform.position, this.trajectoryObj.transform.forward, rotZ);
    this.trajectoryObj.transform.LookAt(targetPos);
    this.trajectoryObj.transform.localScale = Vector3.one * z;
    this.trajectoryObj.transform.localScale = (this.trajectoryObj.transform.localScale * xyScale).WithZ(z);
    BGCurvePointI bgCurvePointI = this.spline.Points[0];
    for (int index = 1; index < this.spline.Points.Length; ++index)
    {
      BGCurvePointI point = this.spline.Points[index];
      Physics.SphereCast(bgCurvePointI.PositionWorld, 0.1f, point.PositionWorld - bgCurvePointI.PositionWorld, out this.hitInfo, (point.PositionWorld - bgCurvePointI.PositionWorld).magnitude);
      bgCurvePointI = point;
      if ((UnityEngine.Object) this.hitInfo.collider != (UnityEngine.Object) null)
      {
        this.calculatedDomePos = this.hitInfo.point;
        break;
      }
    }
  }

  private void GetSplinePointByID(int splineId)
  {
    if (this.splineId == splineId)
      return;
    this.spline.transform.SetPositionAndRotation(Vector3.zero, Quaternion.Euler(Vector3.zero));
    this.spline.transform.localScale = Vector3.one;
    this.spline.Clear();
    foreach (BGCurvePoint mPoint in Singleton<SplineManager>.GetInstance().GetSplineData(splineId).mPoints)
      this.spline.AddPoint(new BGCurvePoint(this.spline, mPoint.PositionLocal, mPoint.ControlType, mPoint.ControlFirstLocal, mPoint.ControlSecondLocal));
    BGCurvePointI[] points = this.spline.Points;
    this.unitMeasure = (points[points.Length - 1].PositionWorld - this.spline.Points[0].PositionWorld).magnitude;
    this.splineId = splineId;
  }

  public void UpdateTrajectoryInfo(
    int splineId,
    Vector3 startPos,
    Vector3 targetPos,
    float anchor,
    float rotZ,
    float xyScale,
    float trajWidth,
    int materialID)
  {
    this.SetIndicatorType(SkillUnitBase.IndicatorType.Curve);
    if (this.trajectoryData == null)
    {
      this.trajectoryData = EntityExtension.ShowCommonEntity(SkillDrawTrajectory.TrajectoryPath, (TPSFramework.CreateBeObjectSuccessCallback) (entity =>
      {
        this.trajectoryObj = entity.CachedTransform.gameObject;
        this.trajectoryObj.transform.position = startPos;
        this.TryGetComponent();
        this.ResetLine(trajWidth);
        this.ResetMat(materialID);
        this.ResetMathFields();
        this.GetSplinePointByID(splineId);
        if (targetPos.IsNaN())
        {
          Debug.LogError((object) "SplineMoveComponent: Target Position is NaN");
        }
        else
        {
          this.CalSplinePoint(startPos, targetPos, rotZ, xyScale);
          this.SetIndicatorType(SkillUnitBase.IndicatorType.Dome);
          this.SetIndicatorType(SkillUnitBase.IndicatorType.Curve);
        }
      }));
    }
    else
    {
      if (!((UnityEngine.Object) this.trajectoryObj != (UnityEngine.Object) null))
        return;
      this.trajectoryObj.transform.position = startPos;
      this.TryGetComponent();
      this.ResetLine(trajWidth);
      this.ResetMat(materialID);
      this.ResetMathFields();
      this.GetSplinePointByID(splineId);
      if (targetPos.IsNaN())
      {
        Debug.LogError((object) "SplineMoveComponent: Target Position is NaN");
      }
      else
      {
        this.CalSplinePoint(startPos, targetPos, rotZ, xyScale);
        this.SetIndicatorType(SkillUnitBase.IndicatorType.Dome);
        this.SetIndicatorType(SkillUnitBase.IndicatorType.Curve);
      }
    }
  }

  public void DrawTrajectory()
  {
    if ((UnityEngine.Object) this.trajectoryObj != (UnityEngine.Object) null)
    {
      this.trajectoryObj.SetActive(this.HasIndicatorType(SkillUnitBase.IndicatorType.Curve));
      this.UnsetIndicatorType(SkillUnitBase.IndicatorType.Curve);
    }
    if (this.domeData == null)
      return;
    if (this.HasIndicatorType(SkillUnitBase.IndicatorType.Dome))
    {
      this.UnsetIndicatorType(SkillUnitBase.IndicatorType.Dome);
    }
    else
    {
      EntityExtension.HideEntityWithLoading(this.domeData.Id);
      this.domeData = (CommonEntityData) null;
    }
  }

  public void Reset()
  {
    this.ResetLine(0.0f);
    this.splineId = 0;
    if ((UnityEngine.Object) this.trajectoryObj != (UnityEngine.Object) null)
    {
      if ((bool) (UnityEngine.Object) this.line)
      {
        this.line.Points?.Clear();
        this.line.LineRenderer.positionCount = 0;
      }
      this.trajectoryObj.SetActive(false);
    }
    if (this.domeData != null)
    {
      EntityExtension.HideEntityWithLoading(this.domeData.Id);
      this.domeData = (CommonEntityData) null;
    }
    if (this.trajectoryData == null)
      return;
    EntityExtension.HideEntityWithLoading(this.trajectoryData.Id);
    this.trajectoryData = (CommonEntityData) null;
  }

  private bool HasIndicatorType(SkillUnitBase.IndicatorType indType)
  {
    return (this.indicatorType & indType) == indType;
  }

  private void SetIndicatorType(SkillUnitBase.IndicatorType indType)
  {
    this.indicatorType |= indType;
  }

  private void UnsetIndicatorType(SkillUnitBase.IndicatorType indType)
  {
    this.indicatorType &= ~indType;
  }
}
